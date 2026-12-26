using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_Generals_Memos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            bool canUploadGenerals = AccessControlService.HasAccess("/CoastGuardGenerals_Upload.aspx");
            bool canUploadSignals = AccessControlService.HasAccess("/DailySignals_Upload.aspx");
            pnlAdminCard.Visible = canUploadGenerals || canUploadSignals;
            if (pnlAdminGeneralsCard != null) pnlAdminGeneralsCard.Visible = canUploadGenerals;
            if (pnlAdminSignalsCard != null) pnlAdminSignalsCard.Visible = canUploadSignals;

            if (lnkCoastGuardGenerals != null)
                lnkCoastGuardGenerals.HRef = canUploadGenerals ? "CoastGuardGenerals_Upload.aspx" : "CoastGuardGenerals_View.aspx";
            if (lnkDailySignals != null)
                lnkDailySignals.HRef = canUploadSignals ? "DailySignals_Upload.aspx" : "DailySignals_View.aspx";

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            }
        }

        private static bool CanAccessGeneralsAdmin()
        {
            return AccessControlService.HasAccess("/CoastGuardGenerals_Upload.aspx") ||
                   AccessControlService.HasAccess("/DailySignals_Upload.aspx");
        }

        protected void btnAdmin_Click(object sender, EventArgs e)
        {
            if (!CanAccessGeneralsAdmin())
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            pnlHubCards.Visible = false;
            pnlDevNotice.Visible = false;
            pnlAdminHub.Visible = true;
        }

        protected void btnSpeedCard_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            lblSelectedModule.Text = btn != null && !string.IsNullOrEmpty(btn.CommandArgument)
                ? btn.CommandArgument
                : "SLCG Generals / Signal / Memos";
            pnlHubCards.Visible = false;
            pnlAdminHub.Visible = false;
            pnlDevNotice.Visible = true;
        }

        protected void btnBackToHub_Click(object sender, EventArgs e)
        {
            pnlDevNotice.Visible = false;
            pnlAdminHub.Visible = false;
            pnlHubCards.Visible = true;
        }
    }
}
