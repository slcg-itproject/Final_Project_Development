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
                  AccessControlService.HasAccess("/SLCGO_Upload.aspx") ||
                  AccessControlService.HasAccess("/SLCGO_View.aspx") ||
                  AccessControlService.HasAccess("/FormsAndDocuments_Upload.aspx") ||
                  AccessControlService.HasAccess("/FormsAndDocuments_View.aspx") ||
                  AccessControlService.HasAccess("/Memorandums_Upload.aspx") ||
                  AccessControlService.HasAccess("/Memorandums_View.aspx") ||
                  AccessControlService.HasAccess("/MinutesOfMeeting_Upload.aspx") ||
                  AccessControlService.HasAccess("/MinutesOfMeeting_View.aspx") ||
                  AccessControlService.HasAccess("/SLCG_Generals_Memos.aspx")))
            {
                WriteError(context, 403, "Access denied.");
                return;
            }

            int uploadId;
            if (!int.TryParse(context.Request.QueryString["id"], out uploadId) || uploadId <= 0)
            {
                WriteError(context, 400, "Invalid document ID.");
                return;
            }

            string relativePath = null;
            string originalFileName = null;
            var connSetting = ConfigurationManager.ConnectionStrings["CGDash"];
            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                WriteError(context, 500, "Database connection is not configured.");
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
                WriteError(context, 404, "Document record was not found.");
                return;
            }

            string[] allowedFolders = new[]
            {
                "CoastGuardGenerals",
                "DailySignals",
                "SLCGO",
                "FormsAndDocuments",
                "Memorandums",
                "MinutesOfMeeting"
            };

            string file = null;
            foreach (string folder in allowedFolders)
            {
                file = UploadStorageHelper.ResolveExistingFilePath(context.Server, relativePath, folder);
                if (!string.IsNullOrEmpty(file)) break;
            }

            if (string.IsNullOrEmpty(file) ||
                !string.Equals(Path.GetExtension(file), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                WriteError(context, 404, "Uploaded PDF file was not found on the server.");
                return;
            }

            string downloadName = string.IsNullOrWhiteSpace(originalFileName)
                ? Path.GetFileName(file)
                : Path.GetFileName(originalFileName);
            if (!downloadName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                downloadName += ".pdf";

            bool asAttachment = string.Equals(context.Request.QueryString["download"], "1", StringComparison.Ordinal);
            string disposition = asAttachment ? "attachment" : "inline";

            long fileLength = new FileInfo(file).Length;
            context.Response.BufferOutput = false;
            context.Response.ContentType = "application/pdf";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.AddHeader("X-Content-Type-Options", "nosniff");
            context.Response.AddHeader("Content-Length", fileLength.ToString(System.Globalization.CultureInfo.InvariantCulture));
            context.Response.AddHeader("Content-Disposition", disposition + "; filename=\"" + downloadName.Replace("\"", "") + "\"");
            context.Response.TransmitFile(file);
        }

        private static void WriteError(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.TrySkipIisCustomErrors = true;
            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write(message);
        }
    }
}
