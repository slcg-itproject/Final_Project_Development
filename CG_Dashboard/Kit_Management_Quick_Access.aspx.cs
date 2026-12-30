using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Kit_Management_Quick_Access : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Kit_Management_Quick_Access.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                pnlRegisterKitItem.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Register.aspx");
                pnlOnchargeItem.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Oncharge.aspx");
                pnlIssueKitItems.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Issue.aspx");
                pnlLossDamage.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Loss_Damage.aspx");
                pnlKitDashboard.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Dashboard.aspx");
                pnlKitReports.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Reports.aspx");
                pnlAdjustStock.Visible = PermissionManager.CanAccessUrlForCurrentUser("Kit_Adjust_Stock.aspx");
                pnlNoLinks.Visible = !(pnlRegisterKitItem.Visible || pnlOnchargeItem.Visible || pnlIssueKitItems.Visible || pnlLossDamage.Visible || pnlKitDashboard.Visible || pnlKitReports.Visible || pnlAdjustStock.Visible);
            }
        }
    }
}
