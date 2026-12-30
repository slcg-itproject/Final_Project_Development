using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Kit_Reports : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AccessControlService.HasAccess("Kit_Reports.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            try
            {
                KitDatabase.EnsureSchema();

                if (!IsPostBack)
                {
                    string station = BarDatabaseHelper.GetCurrentOperatorStation();
                    bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                           !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                    lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                    string today = DateTime.Today.ToString("yyyy-MM-dd");
                    txtDailyFrom.Text = today;
                    txtDailyTo.Text = today;

                    LoadFilterDropdowns();
                    BindDailyReport();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Kit_Reports load failed: {0}", ex);
                pnlStatus.Visible = true;
                lblStatus.Text = Server.HtmlEncode("Unable to load Kit Reports: " + ex.Message);
            }
        }

        private void SetActiveTab(string tab)
        {
            pnlTabDaily.Visible = tab == "DAILY";
            pnlTabStock.Visible = tab == "STOCK";
            lnkTabDaily.CssClass = tab == "DAILY" ? "nav-link active" : "nav-link";
            lnkTabStock.CssClass = tab == "STOCK" ? "nav-link active" : "nav-link";
        }

        protected void lnkTabDaily_Click(object sender, EventArgs e)
        {
            SetActiveTab("DAILY");
            BindDailyReport();
        }

        protected void lnkTabStock_Click(object sender, EventArgs e)
        {
            SetActiveTab("STOCK");
            BindStockReport();
        }

        private void LoadFilterDropdowns()
        {
            const string sql = @"
SELECT DISTINCT StoreLocation FROM (
    SELECT StoreLocation FROM dbo.Kit_Stock_Balances
    UNION SELECT StoreLocation FROM dbo.Kit_Oncharge_Headers
    UNION SELECT StoreLocation FROM dbo.Kit_Issue_Headers
    UNION SELECT StoreLocation FROM dbo.Kit_Loss_Damage_Headers
) s WHERE NULLIF(LTRIM(RTRIM(StoreLocation)), N'') IS NOT NULL ORDER BY StoreLocation;

SELECT CategoryID, CategoryName FROM dbo.Kit_Categories WHERE IsActive = 1 ORDER BY CategoryName;
SELECT ConditionCode, ConditionName FROM dbo.Kit_Stock_Conditions WHERE IsActive = 1 ORDER BY SortOrder, ConditionName;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }

            ddlDailyStore.Items.Clear();
            ddlDailyStore.Items.Add(new ListItem("All Stores", ""));
            ddlStockStore.Items.Clear();
            ddlStockStore.Items.Add(new ListItem("All Stores", ""));
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                string st = Convert.ToString(r["StoreLocation"]);
                ddlDailyStore.Items.Add(new ListItem(st, st));
                ddlStockStore.Items.Add(new ListItem(st, st));
            }

            ddlStockCategory.Items.Clear();
            ddlStockCategory.Items.Add(new ListItem("All Categories", ""));
            foreach (DataRow r in ds.Tables[1].Rows)
            {
                ddlStockCategory.Items.Add(new ListItem(Convert.ToString(r["CategoryName"]), Convert.ToString(r["CategoryID"])));
            }

            ddlStockCondition.Items.Clear();
            ddlStockCondition.Items.Add(new ListItem("All Conditions", ""));
            foreach (DataRow r in ds.Tables[2].Rows)
            {
                ddlStockCondition.Items.Add(new ListItem(Convert.ToString(r["ConditionName"]), Convert.ToString(r["ConditionCode"])));
            }
        }

        protected void btnRunDaily_Click(object sender, EventArgs e)
        {
            BindDailyReport();
        }

        private DataSet FetchDailyReportData()
        {
            DateTime fromDate, toDate;
            if (!DateTime.TryParse(txtDailyFrom.Text, out fromDate)) fromDate = DateTime.Today;
            if (!DateTime.TryParse(txtDailyTo.Text, out toDate)) toDate = fromDate;
            if (toDate < fromDate) toDate = fromDate;
            string store = (ddlDailyStore.SelectedValue ?? string.Empty).Trim();

            const string sql = @"
SELECT h.OnchargeDate, h.VoucherNo, h.ReceiptType, h.StoreLocation,
       k.ItemCode, k.ItemName, i.ItemSize, i.StockCondition, i.Quantity, k.UnitOfMeasure, h.CreatedBy
FROM dbo.Kit_Oncharge_Headers h
INNER JOIN dbo.Kit_Oncharge_Items i ON i.OnchargeID = h.OnchargeID
INNER JOIN dbo.Kit_Items k ON k.KitItemID = i.KitItemID
WHERE h.OnchargeDate BETWEEN @from AND @to
  AND h.Status <> N'Voided'
  AND (@store = N'' OR h.StoreLocation = @store)
ORDER BY h.OnchargeDate DESC, h.OnchargeID DESC, i.OnchargeItemID;

SELECT h.IssueDate, h.IssueVoucherNo, h.IssueType, h.StoreLocation,
       ISNULL(h.RecipientOfficialNo, ISNULL(h.RecipientSlcgNo, N'-')) AS RecipientOfficialNo,
       h.RecipientName, k.ItemCode, k.ItemName, i.ItemSize, i.StockCondition, i.Quantity, k.UnitOfMeasure, h.CreatedBy
FROM dbo.Kit_Issue_Headers h
INNER JOIN dbo.Kit_Issue_Items i ON i.IssueID = h.IssueID
INNER JOIN dbo.Kit_Items k ON k.KitItemID = i.KitItemID
WHERE h.IssueDate BETWEEN @from AND @to
  AND h.Status <> N'Voided'
  AND (@store = N'' OR h.StoreLocation = @store)
ORDER BY h.IssueDate DESC, h.IssueID DESC, i.IssueItemID;

SELECT h.IncidentDate, h.ReportNo, h.ReportScope, h.IncidentType, h.RecoveryAction,
       CASE WHEN h.ReportScope = N'Personnel'
            THEN LTRIM(RTRIM(ISNULL(h.PersonnelRankRate, N'') + N' ' + ISNULL(h.PersonnelName, N'')))
            ELSE h.StoreLocation END AS TargetDisplay,
       k.ItemCode, k.ItemName, i.ItemSize, i.Quantity, i.DeductFromStore, h.Status
FROM dbo.Kit_Loss_Damage_Headers h
INNER JOIN dbo.Kit_Loss_Damage_Items i ON i.LossDamageID = h.LossDamageID
INNER JOIN dbo.Kit_Items k ON k.KitItemID = i.KitItemID
WHERE h.IncidentDate BETWEEN @from AND @to
  AND h.Status <> N'Voided'
  AND (@store = N'' OR h.StoreLocation = @store)
ORDER BY h.IncidentDate DESC, h.LossDamageID DESC, i.LossDamageItemID;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@from", fromDate.Date);
                cmd.Parameters.AddWithValue("@to", toDate.Date);
                cmd.Parameters.AddWithValue("@store", store);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }
            return ds;
        }

        private void BindDailyReport()
        {
            DataSet ds = FetchDailyReportData();
            DataTable dtOn = ds.Tables[0];
            DataTable dtIs = ds.Tables[1];
            DataTable dtLd = ds.Tables[2];

            string sec = ddlDailySection.SelectedValue ?? "ALL";
            pnlDailyOncharge.Visible = sec == "ALL" || sec == "ONCHARGE";
            pnlDailyIssue.Visible = sec == "ALL" || sec == "ISSUE";
            pnlDailyLoss.Visible = sec == "ALL" || sec == "LOSS";

            gvDailyOncharge.DataSource = dtOn;
            gvDailyOncharge.DataBind();
            gvDailyIssue.DataSource = dtIs;
            gvDailyIssue.DataBind();
            gvDailyLoss.DataSource = dtLd;
            gvDailyLoss.DataBind();

            lblOnchargeRows.Text = dtOn.Rows.Count + " record(s)";
            lblIssueRows.Text = dtIs.Rows.Count + " record(s)";
            lblLossRows.Text = dtLd.Rows.Count + " record(s)";

            decimal sumOn = SumColumn(dtOn, "Quantity");
            decimal sumIs = SumColumn(dtIs, "Quantity");
            decimal sumLd = 0m;
            foreach (DataRow r in dtLd.Rows)
            {
                if (r["DeductFromStore"] != DBNull.Value && Convert.ToBoolean(r["DeductFromStore"]))
                    sumLd += Convert.ToDecimal(r["Quantity"]);
            }

            lblDailyOnchargeTotal.Text = sumOn.ToString("0.##");
            lblDailyIssueTotal.Text = sumIs.ToString("0.##");
            lblDailyLossTotal.Text = sumLd.ToString("0.##");
            decimal net = sumOn - sumIs - sumLd;
            lblDailyNetTotal.Text = (net >= 0 ? "+" : "") + net.ToString("0.##");
        }

        private static decimal SumColumn(DataTable dt, string colName)
        {
            decimal total = 0m;
            foreach (DataRow r in dt.Rows)
            {
                if (r[colName] != DBNull.Value)
                    total += Convert.ToDecimal(r[colName]);
            }
            return total;
        }

        protected void btnExportDailyCsv_Click(object sender, EventArgs e)
        {
            DataSet ds = FetchDailyReportData();
            var sb = new StringBuilder();
            sb.AppendLine("Section,Date,ReferenceNo,SubType,StoreOrPersonnel,ItemCode,ItemName,Size,ConditionOrStatus,Quantity");

            foreach (DataRow r in ds.Tables[0].Rows)
                sb.AppendLine(CsvRow("Oncharge", Convert.ToDateTime(r["OnchargeDate"]).ToString("yyyy-MM-dd"), r["VoucherNo"], r["ReceiptType"], r["StoreLocation"], r["ItemCode"], r["ItemName"], r["ItemSize"], r["StockCondition"], r["Quantity"]));
            foreach (DataRow r in ds.Tables[1].Rows)
                sb.AppendLine(CsvRow("Issue", Convert.ToDateTime(r["IssueDate"]).ToString("yyyy-MM-dd"), r["IssueVoucherNo"], r["IssueType"], r["RecipientName"], r["ItemCode"], r["ItemName"], r["ItemSize"], r["StockCondition"], r["Quantity"]));
            foreach (DataRow r in ds.Tables[2].Rows)
                sb.AppendLine(CsvRow("Loss/Damage", Convert.ToDateTime(r["IncidentDate"]).ToString("yyyy-MM-dd"), r["ReportNo"], r["IncidentType"], r["TargetDisplay"], r["ItemCode"], r["ItemName"], r["ItemSize"], r["Status"], r["Quantity"]));

            SendCsv("Kit_Daily_Transactions_" + DateTime.Today.ToString("yyyyMMdd") + ".csv", sb.ToString());
        }

        protected void btnSearchStock_Click(object sender, EventArgs e)
        {
            BindStockReport();
        }

        protected void btnClearStock_Click(object sender, EventArgs e)
        {
            txtStockSearch.Text = string.Empty;
            ddlStockCategory.SelectedIndex = 0;
            ddlStockStore.SelectedIndex = 0;
            ddlStockCondition.SelectedIndex = 0;
            ddlStockStatus.SelectedValue = "ALL";
            BindStockReport();
        }

        private DataTable FetchStockReportData()
        {
            string q = (txtStockSearch.Text ?? string.Empty).Trim();
            int catId = 0;
            int.TryParse(ddlStockCategory.SelectedValue, out catId);
            string store = (ddlStockStore.SelectedValue ?? string.Empty).Trim();
            string cond = (ddlStockCondition.SelectedValue ?? string.Empty).Trim();
            string status = ddlStockStatus.SelectedValue ?? "ALL";

            string sql = @"
SELECT
    k.ItemCode,
    k.ItemName,
    c.CategoryName,
    ISNULL(b.StoreLocation, N'-') AS StoreLocation,
    ISNULL(b.ItemSize, N'Standard') AS ItemSize,
    ISNULL(b.StockCondition, N'-') AS StockCondition,
    ISNULL(b.QuantityOnHand, 0) AS QuantityOnHand,
    k.UnitOfMeasure,
    k.ReOrderLevel,
    b.LastOnchargedDate,
    b.LastIssuedDate
FROM dbo.Kit_Items k
INNER JOIN dbo.Kit_Categories c ON c.CategoryID = k.CategoryID
LEFT JOIN dbo.Kit_Stock_Balances b ON b.KitItemID = k.KitItemID
WHERE k.IsActive = 1
  AND (@q = N'' OR k.ItemCode LIKE @like OR k.ItemName LIKE @like)
  AND (@catId = 0 OR k.CategoryID = @catId)
  AND (@store = N'' OR b.StoreLocation = @store)
  AND (@cond = N'' OR b.StockCondition = @cond)
  AND (
        @status = N'ALL'
        OR (@status = N'INSTOCK' AND ISNULL(b.QuantityOnHand, 0) > 0)
        OR (@status = N'LOW' AND k.ReOrderLevel > 0 AND ISNULL(b.QuantityOnHand, 0) <= k.ReOrderLevel)
        OR (@status = N'ZERO' AND ISNULL(b.QuantityOnHand, 0) = 0)
      )
ORDER BY k.ItemName, b.StoreLocation, b.ItemSize;";

            var dt = new DataTable();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@q", q);
                cmd.Parameters.AddWithValue("@like", "%" + q + "%");
                cmd.Parameters.AddWithValue("@catId", catId);
                cmd.Parameters.AddWithValue("@store", store);
                cmd.Parameters.AddWithValue("@cond", cond);
                cmd.Parameters.AddWithValue("@status", status);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        private void BindStockReport()
        {
            DataTable dt = FetchStockReportData();
            gvStockReport.DataSource = dt;
            gvStockReport.DataBind();

            lblStockRowsCount.Text = dt.Rows.Count.ToString("N0");
            lblStockTotalQty.Text = SumColumn(dt, "QuantityOnHand").ToString("0.##");
        }

        protected void btnExportStockCsv_Click(object sender, EventArgs e)
        {
            DataTable dt = FetchStockReportData();
            var sb = new StringBuilder();
            sb.AppendLine("ItemCode,ItemName,Category,StoreLocation,Size,Condition,QuantityOnHand,UOM,ReOrderLevel,Status");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine(CsvRow(
                    r["ItemCode"], r["ItemName"], r["CategoryName"], r["StoreLocation"],
                    r["ItemSize"], r["StockCondition"], r["QuantityOnHand"], r["UnitOfMeasure"],
                    r["ReOrderLevel"], GetStockStatusLabel(r["QuantityOnHand"], r["ReOrderLevel"])));
            }
            SendCsv("Kit_RealTime_Stock_" + DateTime.Today.ToString("yyyyMMdd") + ".csv", sb.ToString());
        }

        protected string GetStockStatusLabel(object qtyObj, object reorderObj)
        {
            decimal qty = qtyObj == null || qtyObj == DBNull.Value ? 0m : Convert.ToDecimal(qtyObj);
            decimal reorder = reorderObj == null || reorderObj == DBNull.Value ? 0m : Convert.ToDecimal(reorderObj);
            if (qty <= 0m) return "Out of Stock";
            if (reorder > 0m && qty <= reorder) return "Low Stock";
            return "In Stock";
        }

        protected string GetStockStatusBadgeCss(object qtyObj, object reorderObj)
        {
            decimal qty = qtyObj == null || qtyObj == DBNull.Value ? 0m : Convert.ToDecimal(qtyObj);
            decimal reorder = reorderObj == null || reorderObj == DBNull.Value ? 0m : Convert.ToDecimal(reorderObj);
            if (qty <= 0m) return "badge badge-danger";
            if (reorder > 0m && qty <= reorder) return "badge badge-warning";
            return "badge badge-success";
        }

        private static string CsvRow(params object[] cols)
        {
            var list = new List<string>(cols.Length);
            foreach (object c in cols)
            {
                string s = Convert.ToString(c ?? string.Empty).Replace("\"", "\"\"");
                list.Add("\"" + s + "\"");
            }
            return string.Join(",", list);
        }

        private void SendCsv(string fileName, string content)
        {
            Response.Clear();
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.Write(content);
            Response.End();
        }
    }
}