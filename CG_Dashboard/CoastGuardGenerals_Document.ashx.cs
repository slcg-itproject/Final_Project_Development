using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace CG_Dashboard
{
    public sealed class CoastGuardGenerals_Document : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session == null ||
                string.IsNullOrWhiteSpace(Convert.ToString(context.Session["NIC_Number"])) ||
                !(AccessControlService.HasAccess("/CoastGuardGenerals_Upload.aspx") ||
                  AccessControlService.HasAccess("/CoastGuardGenerals_View.aspx") ||
                  AccessControlService.HasAccess("/DailySignals_View.aspx") ||
                  AccessControlService.HasAccess("/DailySignals_Upload.aspx") ||
                  AccessControlService.HasAccess("/SLCG_Generals_Memos.aspx")))
            {
                context.Response.StatusCode = 403;
                return;
            }

            int uploadId;
            if (!int.TryParse(context.Request.QueryString["id"], out uploadId) || uploadId <= 0)
            {
                context.Response.StatusCode = 400;
                return;
            }

            string relativePath = null;
            string originalFileName = null;
            var connSetting = ConfigurationManager.ConnectionStrings["CGDash"];
            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                context.Response.StatusCode = 500;
                return;
            }

            using (var connection = new SqlConnection(connSetting.ConnectionString))
            using (var command = new SqlCommand(
                "SELECT StoredRelativePath, OriginalFileName FROM dbo.SLCG_Generals_Uploads WHERE UploadID = @id",
                connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = uploadId;
                connection.Open();
                using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (reader.Read())
                    {
                        relativePath = Convert.ToString(reader["StoredRelativePath"]);
                        originalFileName = Convert.ToString(reader["OriginalFileName"]);
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(relativePath))
            {
                context.Response.StatusCode = 404;
                return;
            }

            string generalsRoot = Path.GetFullPath(context.Server.MapPath("~/Uploads/CoastGuardGenerals/"));
            string signalsRoot = Path.GetFullPath(context.Server.MapPath("~/Uploads/DailySignals/"));
            string file = Path.GetFullPath(context.Server.MapPath(relativePath));
            bool inAllowedRoot =
                file.StartsWith(generalsRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                file.StartsWith(signalsRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            if (!inAllowedRoot ||
                !File.Exists(file) ||
                !string.Equals(Path.GetExtension(file), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 404;
                return;
            }

            string downloadName = string.IsNullOrWhiteSpace(originalFileName)
                ? Path.GetFileName(file)
                : Path.GetFileName(originalFileName);
            if (!downloadName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                downloadName += ".pdf";

            bool asAttachment = string.Equals(context.Request.QueryString["download"], "1", StringComparison.Ordinal);
            string disposition = asAttachment ? "attachment" : "inline";

            context.Response.ContentType = "application/pdf";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.AddHeader("X-Content-Type-Options", "nosniff");
            context.Response.AddHeader("Content-Disposition", disposition + "; filename=\"" + downloadName.Replace("\"", "") + "\"");
            context.Response.TransmitFile(file);
        }
    }
}
