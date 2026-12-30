using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Kit_Dashboard : Page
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

            if (!AccessControlService.HasAccess("Kit_Dashboard.aspx"))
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
                    LoadDashboardData();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Kit_Dashboard load failed: {0}", ex);
                pnlStatus.Visible = true;
                lblStatus.Text = Server.HtmlEncode("Unable to load Kit Dashboard: " + ex.Message);
            }
        }

        private void LoadDashboardData()
        {
            const string sql = @"
SELECT COUNT(1) FROM dbo.Kit_Items WHERE IsActive = 1;

SELECT
    ISNULL(SUM(QuantityOnHand), 0) AS TotalStock,
    ISNULL(SUM(CASE WHEN StockCondition = N'New' THEN QuantityOnHand ELSE 0 END), 0) AS NewStock,
    ISNULL(SUM(CASE WHEN StockCondition <> N'New' THEN QuantityOnHand ELSE 0 END), 0) AS UsedStock
FROM dbo.Kit_Stock_Balances;

SELECT ISNULL(SUM(TotalQuantity), 0) FROM dbo.Kit_Oncharge_Headers WHERE OnchargeDate = CAST(GETDATE() AS DATE) AND Status <> N'Voided';
SELECT ISNULL(SUM(TotalQuantity), 0) FROM dbo.Kit_Issue_Headers WHERE IssueDate = CAST(GETDATE() AS DATE) AND Status <> N'Voided';
SELECT COUNT(1) FROM dbo.Kit_Loss_Damage_Headers WHERE Status = N'Pending Survey';

SELECT TOP 20
    k.ItemCode,
    k.ItemName,
    c.CategoryName,
    ISNULL(SUM(b.QuantityOnHand), 0) AS TotalOnHand,
    k.ReOrderLevel,
    k.UnitOfMeasure
FROM dbo.Kit_Items k
INNER JOIN dbo.Kit_Categories c ON c.CategoryID = k.CategoryID
LEFT JOIN dbo.Kit_Stock_Balances b ON b.KitItemID = k.KitItemID
WHERE k.IsActive = 1 AND k.ReOrderLevel > 0
GROUP BY k.KitItemID, k.ItemCode, k.ItemName, c.CategoryName, k.ReOrderLevel, k.UnitOfMeasure
HAVING ISNULL(SUM(b.QuantityOnHand), 0) <= k.ReOrderLevel
ORDER BY (ISNULL(SUM(b.QuantityOnHand), 0) - k.ReOrderLevel), k.ItemName;

SELECT TOP 15 ReportNo, IncidentDate, IncidentType, TotalQuantity
FROM dbo.Kit_Loss_Damage_Headers
WHERE Status = N'Pending Survey'
ORDER BY IncidentDate DESC, LossDamageID DESC;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }

            lblActiveItems.Text = Convert.ToInt32(ds.Tables[0].Rows[0][0]).ToString("N0");

            DataRow sr = ds.Tables[1].Rows[0];
            lblTotalStock.Text = Convert.ToDecimal(sr["TotalStock"]).ToString("0.##");
            lblNewStock.Text = Convert.ToDecimal(sr["NewStock"]).ToString("0.##");
            lblUsedStock.Text = Convert.ToDecimal(sr["UsedStock"]).ToString("0.##");

            lblTodayOncharge.Text = Convert.ToDecimal(ds.Tables[2].Rows[0][0]).ToString("0.##");
            lblTodayIssue.Text = Convert.ToDecimal(ds.Tables[3].Rows[0][0]).ToString("0.##");
            lblPendingLoss.Text = Convert.ToInt32(ds.Tables[4].Rows[0][0]).ToString("N0");

            DataTable lowStock = ds.Tables[5];
            lblLowStockCount.Text = lowStock.Rows.Count.ToString("N0");
            gvLowStock.DataSource = lowStock;
            gvLowStock.DataBind();

            gvPendingLoss.DataSource = ds.Tables[6];
            gvPendingLoss.DataBind();
        }
    }
}