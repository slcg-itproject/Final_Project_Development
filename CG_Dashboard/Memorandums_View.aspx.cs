using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Memorandums_View : Page
    {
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

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                BindLatestFive();
                BindPreviousSignalsByDate();
                ClearSearchResults();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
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

            string subFilter = ddlFilterSubCategory != null ? (ddlFilterSubCategory.SelectedValue ?? string.Empty).Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(query) && !searchDate.HasValue && string.IsNullOrWhiteSpace(subFilter))
            {
                ClearSearchResults();
            }
            else
            {
                BindSearchResults(
                    string.IsNullOrWhiteSpace(query) ? null : query,
                    searchDate,
                    string.IsNullOrWhiteSpace(subFilter) ? null : subFilter);
            }
        }

        protected void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearchQuery.Text = string.Empty;
            txtSearchDate.Text = string.Empty;
            if (ddlFilterSubCategory != null) ddlFilterSubCategory.SelectedIndex = 0;
            BindLatestFive();
            ClearSearchResults();
        }

        private void BindLatestFive()
        {
            var table = QueryUploads(@"
                IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NOT NULL
                BEGIN
                    IF COL_LENGTH('dbo.SLCG_Generals_Uploads', 'SubCategory') IS NULL
                        ALTER TABLE dbo.SLCG_Generals_Uploads ADD SubCategory NVARCHAR(60) NULL;

                    DECLARE @LatestDate DATE = (
                        SELECT MAX(DocumentDate)
                        FROM dbo.SLCG_Generals_Uploads
                        WHERE Category = 'Memorandums'
                    );

                    SELECT
                        UploadID,
                        ISNULL(SubCategory, N'') AS SubCategory,
                        DocumentDate,
                        Topic,
                        OriginalFileName,
                        FileSizeBytes,
                        UploadedByNIC,
                        UploadedByName,
                        UploadedUtc
                    FROM dbo.SLCG_Generals_Uploads
                    WHERE Category = 'Memorandums'
                      AND DocumentDate = @LatestDate
                    ORDER BY UploadID DESC;
                END");

            PrepareUploadDisplayTable(table);
            gvLatestUploads.DataSource = table;
            gvLatestUploads.DataBind();
            lblLatestCount.Text = table.Rows.Count == 1 ? "1 document" : table.Rows.Count + " documents";
        }

        private sealed class SignalDateBundle
        {
            public string DateKey { get; set; }
            public string CountLabel { get; set; }
            public DataTable Signals { get; set; }
        }

        private void BindPreviousSignalsByDate()
        {
            var table = QueryUploads(@"
                IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NOT NULL
                BEGIN
                    DECLARE @LatestDate DATE = (
                        SELECT MAX(DocumentDate)
                        FROM dbo.SLCG_Generals_Uploads
                        WHERE Category = 'Memorandums'
                    );

                    SELECT TOP 200
                        UploadID,
                        ISNULL(SubCategory, N'') AS SubCategory,
                        DocumentDate,
                        Topic,
                        OriginalFileName,
                        FileSizeBytes,
                        UploadedByNIC,
                        UploadedByName,
                        UploadedUtc
                    FROM dbo.SLCG_Generals_Uploads
                    WHERE Category = 'Memorandums'
                      AND @LatestDate IS NOT NULL
                      AND DocumentDate < @LatestDate
                    ORDER BY DocumentDate DESC, UploadID DESC;
                END");

            PrepareUploadDisplayTable(table);

            var bundles = new List<SignalDateBundle>();
            var byDate = new Dictionary<string, SignalDateBundle>(StringComparer.Ordinal);
            foreach (DataRow row in table.Rows)
            {
                string dateKey = Convert.ToDateTime(row["DocumentDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                SignalDateBundle bundle;
                if (!byDate.TryGetValue(dateKey, out bundle))
                {
                    bundle = new SignalDateBundle
                    {
                        DateKey = dateKey,
                        Signals = table.Clone()
                    };
                    byDate[dateKey] = bundle;
                    bundles.Add(bundle);
                }
                bundle.Signals.ImportRow(row);
            }

            foreach (var b in bundles)
            {
                int count = b.Signals.Rows.Count;
                b.CountLabel = count == 1 ? "1 signal" : count + " signals";
            }

            bool hasPrevious = bundles.Count > 0;
            pnlNoPreviousSignals.Visible = !hasPrevious;
            pnlPreviousDateBundles.Visible = hasPrevious;
            lblPreviousDatesCount.Text = bundles.Count == 1 ? "1 date" : bundles.Count + " dates";

            rptPreviousDateBundles.DataSource = bundles;
            rptPreviousDateBundles.DataBind();

            rptPreviousDateGroups.DataSource = bundles;
            rptPreviousDateGroups.DataBind();
        }

        protected void rptPreviousDateGroups_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var bundle = e.Item.DataItem as SignalDateBundle;
            var grid = e.Item.FindControl("gvGroupSignals") as GridView;
            if (bundle != null && grid != null)
            {
                grid.DataSource = bundle.Signals;
                grid.DataBind();
            }
        }

        private void ClearSearchResults()
        {
            pnlSearchResults.Visible = false;
            gvUploads.DataSource = null;
            gvUploads.DataBind();
            lblResultCount.Text = "Enter search criteria";
        }

        private void BindSearchResults(string searchQuery, DateTime? searchDate, string subCategory = null)
        {
            var table = QueryUploads(@"
                IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NOT NULL
                BEGIN
                    SELECT TOP 100
                        UploadID,
                        ISNULL(SubCategory, N'') AS SubCategory,
                        DocumentDate,
                        Topic,
                        OriginalFileName,
                        FileSizeBytes,
                        UploadedByNIC,
                        UploadedByName,
                        UploadedUtc
                    FROM dbo.SLCG_Generals_Uploads
                    WHERE Category = 'Memorandums'
                      AND (@SearchQuery IS NULL OR Topic LIKE N'%' + @SearchQuery + N'%' OR OriginalFileName LIKE N'%' + @SearchQuery + N'%')
                      AND (@SearchDate IS NULL OR DocumentDate = @SearchDate)
                      AND (@SubCategory IS NULL OR SubCategory = @SubCategory)
                    ORDER BY DocumentDate DESC, UploadID DESC;
                END",
                new SqlParameter("@SearchQuery", SqlDbType.NVarChar, 250)
                {
                    Value = string.IsNullOrWhiteSpace(searchQuery) ? (object)DBNull.Value : searchQuery
                },
                new SqlParameter("@SearchDate", SqlDbType.Date)
                {
                    Value = searchDate.HasValue ? (object)searchDate.Value : DBNull.Value
                },
                new SqlParameter("@SubCategory", SqlDbType.NVarChar, 60)
                {
                    Value = string.IsNullOrWhiteSpace(subCategory) ? (object)DBNull.Value : subCategory
                });

            PrepareUploadDisplayTable(table);
            pnlSearchResults.Visible = true;
            gvUploads.DataSource = table;
            gvUploads.DataBind();
            lblResultCount.Text = table.Rows.Count == 1 ? "1 record found" : table.Rows.Count + " records found";
        }

        private static DataTable QueryUploads(string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                if (parameters != null && parameters.Length > 0)
                    command.Parameters.AddRange(parameters);
                adapter.Fill(table);
            }
            return table;
        }

        private static void PrepareUploadDisplayTable(DataTable table)
        {
            if (!table.Columns.Contains("UploadedByDisplay"))
                table.Columns.Add("UploadedByDisplay", typeof(string));
            if (!table.Columns.Contains("UploadedLocalTime"))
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

        protected static string FormatFileSize(object bytesObj)
        {
            long bytes;
            if (bytesObj == null || bytesObj == DBNull.Value || !long.TryParse(Convert.ToString(bytesObj), out bytes) || bytes < 0)
                return "0 KB";
            if (bytes >= 1048576)
                return (bytes / 1048576.0).ToString("0.00", CultureInfo.InvariantCulture) + " MB";
            return Math.Max(1, bytes / 1024).ToString(CultureInfo.InvariantCulture) + " KB";
        }
    }
}
