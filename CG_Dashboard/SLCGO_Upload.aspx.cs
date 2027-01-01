using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class SLCGO_Upload : Page
    {
        private static readonly object SchemaLock = new object();
        private static bool schemaVerified;

        protected bool CanDeleteDocument
        {
            get { return AccessControlService.HasFeatureGrant("/SLCGO_Delete"); }
        }

        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["CGDash"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                    throw new ConfigurationErrorsException("The CGDash database connection string is not configured.");
                return setting.ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            EnsureSchema();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                string today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtUploadDate.Text = today;
                txtTopic.Text = "SLCGO " + today;

                BindLatestFive();
                ClearSearchResults();
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            DateTime documentDate;
            if (!DateTime.TryParseExact(
                    (txtUploadDate.Text ?? string.Empty).Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out documentDate))
            {
                ShowAlert("Please select a valid upload date.", false);
                return;
            }

            string topic = (txtTopic.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(topic))
            {
                topic = "SLCGO " + documentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            if (topic.Length > 250)
            {
                topic = topic.Substring(0, 250);
            }

            string subject = (txtSubject.Text ?? string.Empty).Trim();
            if (subject.Length > 500)
            {
                subject = subject.Substring(0, 500);
            }

            if (!fuPdfFile.HasFile || fuPdfFile.PostedFile == null || fuPdfFile.PostedFile.ContentLength <= 0)
            {
                ShowAlert("Please choose a PDF file to upload.", false);
                return;
            }

            string originalFileName = Path.GetFileName(fuPdfFile.FileName ?? string.Empty);
            if (!string.Equals(Path.GetExtension(originalFileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                ShowAlert("Only PDF (.pdf) files are allowed.", false);
                return;
            }

            if (!HasPdfSignature(fuPdfFile.PostedFile.InputStream))
            {
                ShowAlert("The selected file does not appear to be a valid PDF document.", false);
                return;
            }

            string folderRelative = string.Format(
                CultureInfo.InvariantCulture,
                "~/Uploads/SLCGO/{0:yyyy}/{0:MM}/",
                documentDate);
            string folderPhysical = UploadStorageHelper.MapUploadPath(folderRelative);
            Directory.CreateDirectory(folderPhysical);

            string storedFileName = string.Format(
                CultureInfo.InvariantCulture,
                "SLCGO_{0:yyyyMMdd}_{1:N}.pdf",
                documentDate,
                Guid.NewGuid());
            string storedRelativePath = folderRelative + storedFileName;
            string storedPhysicalPath = Path.Combine(folderPhysical, storedFileName);

            fuPdfFile.SaveAs(storedPhysicalPath);

            string nic = Convert.ToString(Session["NIC_Number"]);
            string uploaderName = Convert.ToString(Session["Full_Name"] ?? Session["UserName"] ?? Session["Login_ID"] ?? nic);
            long fileSize = fuPdfFile.PostedFile.ContentLength;

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(@"
                INSERT INTO dbo.SLCG_Generals_Uploads
                    (Category, DocumentDate, Topic, DocumentSubject, OriginalFileName, StoredRelativePath, FileSizeBytes, UploadedByNIC, UploadedByName)
                VALUES
                    ('SLCGO', @DocumentDate, @Topic, @DocumentSubject, @OriginalFileName, @StoredRelativePath, @FileSizeBytes, @UploadedByNIC, @UploadedByName);",
                connection))
            {
                command.Parameters.Add("@DocumentDate", SqlDbType.Date).Value = documentDate.Date;
                command.Parameters.Add("@Topic", SqlDbType.NVarChar, 250).Value = topic;
                command.Parameters.Add("@DocumentSubject", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(subject) ? (object)DBNull.Value : subject;
                command.Parameters.Add("@OriginalFileName", SqlDbType.NVarChar, 260).Value = originalFileName;
                command.Parameters.Add("@StoredRelativePath", SqlDbType.NVarChar, 500).Value = storedRelativePath;
                command.Parameters.Add("@FileSizeBytes", SqlDbType.BigInt).Value = fileSize;
                command.Parameters.Add("@UploadedByNIC", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(nic) ? (object)DBNull.Value : nic;
                command.Parameters.Add("@UploadedByName", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(uploaderName) ? (object)DBNull.Value : uploaderName;

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch
                {
                    try
                    {
                        if (File.Exists(storedPhysicalPath)) File.Delete(storedPhysicalPath);
                    }
                    catch { }
                    ShowAlert("Unable to save the upload record. Please try again.", false);
                    return;
                }
            }

            string today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtUploadDate.Text = today;
            txtTopic.Text = "SLCGO " + today;
            txtSubject.Text = string.Empty;
            txtSearchQuery.Text = string.Empty;
            txtSearchDate.Text = string.Empty;

            ShowAlert("Daily Signal PDF uploaded successfully: " + Server.HtmlEncode(topic), true);
            BindLatestFive();
            ClearSearchResults();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            pnlAlert.Visible = false;
            RebindCurrentView();
        }

        protected void btnResetSearch_Click(object sender, EventArgs e)
        {
            pnlAlert.Visible = false;
            txtSearchQuery.Text = string.Empty;
            txtSearchDate.Text = string.Empty;
            BindLatestFive();
            ClearSearchResults();
        }

        protected void btnConfirmEdit_Click(object sender, EventArgs e)
        {
            string password = txtEditPassword.Text ?? string.Empty;
            string rawId = hdnEditUploadId.Value;
            string newTopic = (txtEditTopic.Text ?? string.Empty).Trim();
            string newSubject = (txtEditSubject.Text ?? string.Empty).Trim();

            txtEditPassword.Text = string.Empty;
            hdnEditUploadId.Value = string.Empty;

            int uploadId;
            if (!int.TryParse(rawId, out uploadId) || uploadId <= 0)
            {
                ShowAlert("Invalid upload selected for editing.", false);
                RebindCurrentView();
                return;
            }

            if (string.IsNullOrWhiteSpace(newTopic))
            {
                ShowAlert("SLCGO No. / Title is required.", false);
                RebindCurrentView();
                return;
            }
            if (newTopic.Length > 250) newTopic = newTopic.Substring(0, 250);
            if (newSubject.Length > 500) newSubject = newSubject.Substring(0, 500);

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out pwdError))
            {
                ShowAlert(string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed. Changes were not saved." : pwdError, false);
                RebindCurrentView();
                return;
            }

            int rowsAffected;
            using (var connection = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.SLCG_Generals_Uploads
                SET Topic = @Topic,
                    DocumentSubject = @DocumentSubject
                WHERE UploadID = @id AND Category = 'SLCGO';", connection))
            {
                cmd.Parameters.Add("@Topic", SqlDbType.NVarChar, 250).Value = newTopic;
                cmd.Parameters.Add("@DocumentSubject", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(newSubject) ? (object)DBNull.Value : newSubject;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = uploadId;

                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            if (rowsAffected > 0)
                ShowAlert("Document topic / subject updated successfully: " + Server.HtmlEncode(newTopic), true);
            else
                ShowAlert("The selected PDF record was not found.", false);

            RebindCurrentView();
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            if (!CanDeleteDocument)
            {
                txtDeletePassword.Text = string.Empty;
                hdnDeleteUploadId.Value = string.Empty;
                ShowAlert("You do not have permission to delete documents.", false);
                RebindCurrentView();
                return;
            }

            string password = txtDeletePassword.Text ?? string.Empty;
            string rawId = hdnDeleteUploadId.Value;
            txtDeletePassword.Text = string.Empty;
            hdnDeleteUploadId.Value = string.Empty;

            int uploadId;
            if (!int.TryParse(rawId, out uploadId) || uploadId <= 0)
            {
                ShowAlert("Invalid upload selected for removal.", false);
                return;
            }

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out pwdError))
            {
                ShowAlert(string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed. Delete cancelled." : pwdError, false);
                RebindCurrentView();
                return;
            }

            string relativePath = null;
            string topic = null;
            int rowsAffected = 0;

            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var selectCmd = new SqlCommand(
                    "SELECT StoredRelativePath, Topic FROM dbo.SLCG_Generals_Uploads WHERE UploadID = @id AND Category = 'SLCGO';",
                    connection))
                {
                    selectCmd.Parameters.Add("@id", SqlDbType.Int).Value = uploadId;
                    using (var reader = selectCmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.Read())
                        {
                            relativePath = Convert.ToString(reader["StoredRelativePath"]);
                            topic = Convert.ToString(reader["Topic"]);
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(relativePath))
                {
                    ShowAlert("The selected PDF record was not found.", false);
                    RebindCurrentView();
                    return;
                }

                using (var deleteCmd = new SqlCommand(
                    "DELETE FROM dbo.SLCG_Generals_Uploads WHERE UploadID = @id AND Category = 'SLCGO';",
                    connection))
                {
                    deleteCmd.Parameters.Add("@id", SqlDbType.Int).Value = uploadId;
                    rowsAffected = deleteCmd.ExecuteNonQuery();
                }
            }

            if (rowsAffected > 0)
            {
                try
                {
                    string physicalFile = UploadStorageHelper.ResolveExistingFilePath(Server, relativePath, "SLCGO");
                    if (!string.IsNullOrEmpty(physicalFile))
                    {
                        File.Delete(physicalFile);
                    }
                }
                catch
                {
                    // Database record is already removed; ignore file-lock cleanup errors.
                }

                ShowAlert("PDF removed successfully: " + Server.HtmlEncode(topic ?? string.Empty), true);
            }
            else
            {
                ShowAlert("Unable to remove the selected PDF.", false);
            }

            RebindCurrentView();
        }

        private void RebindCurrentView()
        {
            BindLatestFive();

            string query = (txtSearchQuery.Text ?? string.Empty).Trim();
            DateTime parsedDate;
            DateTime? searchDate = null;
            if (!string.IsNullOrWhiteSpace(txtSearchDate.Text) &&
                DateTime.TryParseExact(txtSearchDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                searchDate = parsedDate.Date;
            }

            if (string.IsNullOrWhiteSpace(query) && !searchDate.HasValue)
            {
                ClearSearchResults();
            }
            else
            {
                BindSearchResults(string.IsNullOrWhiteSpace(query) ? null : query, searchDate);
            }
        }

        private void BindLatestFive()
        {
            const string sql = @"SELECT TOP 5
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
                WHERE Category = 'SLCGO'
                ORDER BY DocumentDate DESC, UploadID DESC;";

            var table = new DataTable();
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(table);
            }

            PrepareUploadDisplayTable(table);
            gvLatestUploads.DataSource = table;
            gvLatestUploads.DataBind();
            lblLatestCount.Text = table.Rows.Count == 1 ? "1 document" : table.Rows.Count + " documents";
        }

        private void ClearSearchResults()
        {
            pnlSearchResults.Visible = false;
            gvUploads.DataSource = null;
            gvUploads.DataBind();
            lblResultCount.Text = "Enter search criteria";
        }

        private void BindSearchResults(string searchQuery, DateTime? searchDate)
        {
            const string sql = @"SELECT TOP 100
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
                WHERE Category = 'SLCGO'
                  AND (@SearchQuery IS NULL OR Topic LIKE N'%' + @SearchQuery + N'%' OR ISNULL(DocumentSubject, N'') LIKE N'%' + @SearchQuery + N'%' OR OriginalFileName LIKE N'%' + @SearchQuery + N'%')
                  AND (@SearchDate IS NULL OR DocumentDate = @SearchDate)
                ORDER BY DocumentDate DESC, UploadID DESC;";

            var table = new DataTable();
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@SearchQuery", SqlDbType.NVarChar, 250).Value =
                    string.IsNullOrWhiteSpace(searchQuery) ? (object)DBNull.Value : searchQuery;
                command.Parameters.Add("@SearchDate", SqlDbType.Date).Value =
                    searchDate.HasValue ? (object)searchDate.Value : DBNull.Value;

                adapter.Fill(table);
            }

            PrepareUploadDisplayTable(table);
            pnlSearchResults.Visible = true;
            gvUploads.DataSource = table;
            gvUploads.DataBind();
            lblResultCount.Text = table.Rows.Count == 1 ? "1 record found" : table.Rows.Count + " records found";
        }

        private static void PrepareUploadDisplayTable(DataTable table)
        {
            table.Columns.Add("UploadedByDisplay", typeof(string));
            table.Columns.Add("UploadedLocalTime", typeof(DateTime));
            foreach (DataRow row in table.Rows)
            {
                string name = Convert.ToString(row["UploadedByName"]);
                string nic = Convert.ToString(row["UploadedByNIC"]);
                row["UploadedByDisplay"] = !string.IsNullOrWhiteSpace(name) ? name : (!string.IsNullOrWhiteSpace(nic) ? nic : "System");

                if (row["UploadedUtc"] != DBNull.Value)
                {
                    DateTime utc = DateTime.SpecifyKind(Convert.ToDateTime(row["UploadedUtc"]), DateTimeKind.Utc);
                    row["UploadedLocalTime"] = utc.ToLocalTime();
                }
            }
        }

        private static bool HasPdfSignature(Stream stream)
        {
            if (stream == null || !stream.CanRead) return false;
            long originalPos = stream.CanSeek ? stream.Position : 0;
            try
            {
                if (stream.CanSeek) stream.Position = 0;
                byte[] header = new byte[4];
                int read = stream.Read(header, 0, 4);
                return read == 4 && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46; // %PDF
            }
            finally
            {
                if (stream.CanSeek) stream.Position = originalPos;
            }
        }

        protected static string FormatFileSize(object bytesObj)
        {
            long bytes;
            if (bytesObj == null || bytesObj == DBNull.Value || !long.TryParse(Convert.ToString(bytesObj), out bytes) || bytes < 0)
                return "0 KB";
            if (bytes >= 1048576)
                return (bytes / 1048576.0).ToString("0.00", CultureInfo.InvariantCulture) + " MB";
            return Math.Max(1, bytes / 1024).ToString(CultureInfo.InvariantCulture) + " KB";
        }

        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = isSuccess
                ? "alert alert-success alert-dismissible fade show mb-4"
                : "alert alert-danger alert-dismissible fade show mb-4";
            lblAlertMessage.Text = message;
        }

        private static void EnsureSchema()
        {
            if (schemaVerified) return;
            lock (SchemaLock)
            {
                if (schemaVerified) return;
                using (var connection = new SqlConnection(ConnectionString))
                using (var command = new SqlCommand(@"
                    IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.SLCG_Generals_Uploads (
                            UploadID INT IDENTITY(1,1) PRIMARY KEY,
                            Category NVARCHAR(50) NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_Category DEFAULT 'Generals',
                            DocumentDate DATE NOT NULL,
                            Topic NVARCHAR(250) NOT NULL,
                            OriginalFileName NVARCHAR(260) NOT NULL,
                            StoredRelativePath NVARCHAR(500) NOT NULL,
                            FileSizeBytes BIGINT NOT NULL,
                            UploadedByNIC NVARCHAR(50) NULL,
                            UploadedByName NVARCHAR(150) NULL,
                            UploadedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_UploadedUtc DEFAULT SYSUTCDATETIME()
                        );
                        CREATE INDEX IX_SLCG_Generals_Uploads_DocDate ON dbo.SLCG_Generals_Uploads (DocumentDate DESC, UploadID DESC);
                    END
                    IF COL_LENGTH('dbo.SLCG_Generals_Uploads', 'Category') IS NULL
                    BEGIN
                        ALTER TABLE dbo.SLCG_Generals_Uploads
                        ADD Category NVARCHAR(50) NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_Category DEFAULT 'Generals';
                    END
                    IF COL_LENGTH('dbo.SLCG_Generals_Uploads', 'DocumentSubject') IS NULL
                    BEGIN
                        ALTER TABLE dbo.SLCG_Generals_Uploads
                        ADD DocumentSubject NVARCHAR(500) NULL;
                    END
                    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.SLCG_Generals_Uploads') AND name = 'IX_SLCG_Generals_Uploads_Cat_DocDate')
                    BEGIN
                        CREATE INDEX IX_SLCG_Generals_Uploads_Cat_DocDate ON dbo.SLCG_Generals_Uploads (Category, DocumentDate DESC, UploadID DESC);
                    END", connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                schemaVerified = true;
            }
        }
    }
}
