using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace CG_Dashboard
{
    public sealed class CoastGuardGenerals_Search : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();

            if (context.Session == null ||
                string.IsNullOrWhiteSpace(Convert.ToString(context.Session["NIC_Number"])) ||
                !(AccessControlService.HasAccess("/CoastGuardGenerals_View.aspx") ||
                  AccessControlService.HasAccess("/CoastGuardGenerals_Upload.aspx") ||
                  AccessControlService.HasAccess("/DailySignals_View.aspx") ||
                  AccessControlService.HasAccess("/DailySignals_Upload.aspx") ||
                  AccessControlService.HasAccess("/SLCGO_View.aspx") ||
                  AccessControlService.HasAccess("/SLCGO_Upload.aspx") ||
                  AccessControlService.HasAccess("/Memorandums_View.aspx") ||
                  AccessControlService.HasAccess("/Memorandums_Upload.aspx") ||
                  AccessControlService.HasAccess("/FormsAndDocuments_View.aspx") ||
                  AccessControlService.HasAccess("/FormsAndDocuments_Upload.aspx") ||
                  AccessControlService.HasAccess("/MinutesOfMeeting_View.aspx") ||
                  AccessControlService.HasAccess("/MinutesOfMeeting_Upload.aspx") ||
                  AccessControlService.HasAccess("/SLCG_Generals_Memos.aspx")))
            {
                context.Response.StatusCode = 403;
                context.Response.Write("{\"error\":\"Unauthorized\"}");
                return;
            }

            string query = (context.Request.QueryString["q"] ?? string.Empty).Trim();
            string rawDate = (context.Request.QueryString["date"] ?? string.Empty).Trim();
            string rawCat = (context.Request.QueryString["cat"] ?? string.Empty).Trim();
            string category = "Generals";
            if (string.Equals(rawCat, "DailySignals", StringComparison.OrdinalIgnoreCase)) category = "DailySignals";
            else if (string.Equals(rawCat, "SLCGO", StringComparison.OrdinalIgnoreCase)) category = "SLCGO";
            else if (string.Equals(rawCat, "Memorandums", StringComparison.OrdinalIgnoreCase)) category = "Memorandums";
            else if (string.Equals(rawCat, "FormsAndDocuments", StringComparison.OrdinalIgnoreCase)) category = "FormsAndDocuments";
            else if (string.Equals(rawCat, "MinutesOfMeeting", StringComparison.OrdinalIgnoreCase)) category = "MinutesOfMeeting";

            DateTime parsedDate;
            DateTime? searchDate = null;
            if (!string.IsNullOrWhiteSpace(rawDate) &&
                DateTime.TryParseExact(rawDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                searchDate = parsedDate.Date;
            }

            var items = new List<object>();
            if (!string.IsNullOrWhiteSpace(query) || searchDate.HasValue)
            {
                var setting = ConfigurationManager.ConnectionStrings["CGDash"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    context.Response.StatusCode = 500;
                    context.Response.Write("{\"error\":\"Database not configured\"}");
                    return;
                }

                const string sql = @"
                    IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NOT NULL
                    BEGIN
                        IF COL_LENGTH('dbo.SLCG_Generals_Uploads', 'DocumentSubject') IS NULL
                        BEGIN
                            ALTER TABLE dbo.SLCG_Generals_Uploads ADD DocumentSubject NVARCHAR(500) NULL;
                        END

                        SELECT TOP 50
                            UploadID,
                            DocumentDate,
                            Topic,
                            ISNULL(DocumentSubject, N'') AS DocumentSubject,
                            OriginalFileName,
                            FileSizeBytes,
                            UploadedByNIC,
                            UploadedByName,
                            UploadedUtc
                        FROM dbo.SLCG_Generals_Uploads
                        WHERE Category = @Category
                          AND (@SearchQuery IS NULL
                               OR Topic LIKE N'%' + @SearchQuery + N'%'
                               OR ISNULL(DocumentSubject, N'') LIKE N'%' + @SearchQuery + N'%'
                               OR OriginalFileName LIKE N'%' + @SearchQuery + N'%'
                               OR CONVERT(VARCHAR(10), DocumentDate, 120) LIKE '%' + @SearchQuery + '%'
                               OR ISNULL(UploadedByName, N'') LIKE N'%' + @SearchQuery + N'%'
                               OR ISNULL(UploadedByNIC, N'') LIKE N'%' + @SearchQuery + N'%')
                          AND (@SearchDate IS NULL OR DocumentDate = @SearchDate)
                        ORDER BY DocumentDate DESC, UploadID DESC;
                    END";

                using (var connection = new SqlConnection(setting.ConnectionString))
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;
                    command.Parameters.Add("@SearchQuery", SqlDbType.NVarChar, 250).Value =
                        string.IsNullOrWhiteSpace(query) ? (object)DBNull.Value : query;
                    command.Parameters.Add("@SearchDate", SqlDbType.Date).Value =
                        searchDate.HasValue ? (object)searchDate.Value : DBNull.Value;

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime docDate = Convert.ToDateTime(reader["DocumentDate"]);
                            long sizeBytes = Convert.ToInt64(reader["FileSizeBytes"]);
                            string uploadedByName = Convert.ToString(reader["UploadedByName"]);
                            string uploadedByNic = Convert.ToString(reader["UploadedByNIC"]);
                            string uploadedBy = !string.IsNullOrWhiteSpace(uploadedByName)
                                ? uploadedByName
                                : (!string.IsNullOrWhiteSpace(uploadedByNic) ? uploadedByNic : "System");

                            string localTimeStr = string.Empty;
                            if (reader["UploadedUtc"] != DBNull.Value)
                            {
                                DateTime utc = DateTime.SpecifyKind(Convert.ToDateTime(reader["UploadedUtc"]), DateTimeKind.Utc);
                                localTimeStr = utc.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                            }

                            items.Add(new
                            {
                                id = Convert.ToInt32(reader["UploadID"]),
                                date = docDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                                topic = Convert.ToString(reader["Topic"]),
                                subject = Convert.ToString(reader["DocumentSubject"]),
                                fileName = Convert.ToString(reader["OriginalFileName"]),
                                fileSize = FormatFileSize(sizeBytes),
                                uploadedBy = uploadedBy,
                                uploadedAt = localTimeStr
                            });
                        }
                    }
                }
            }

            var serializer = new JavaScriptSerializer();
            context.Response.Write(serializer.Serialize(new { results = items }));
        }

        private static string FormatFileSize(long bytes)
        {
            if (bytes < 0) return "0 KB";
            if (bytes >= 1048576)
                return (bytes / 1048576.0).ToString("0.00", CultureInfo.InvariantCulture) + " MB";
            return Math.Max(1, bytes / 1024).ToString(CultureInfo.InvariantCulture) + " KB";
        }
    }
}
