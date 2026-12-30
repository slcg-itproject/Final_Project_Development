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
            bool canUploadSlcgo = AccessControlService.HasAccess("/SLCGO_Upload.aspx") || canUploadGenerals;
            bool canUploadMemorandums = AccessControlService.HasAccess("/Memorandums_Upload.aspx") || canUploadGenerals;
            bool canUploadForms = AccessControlService.HasAccess("/FormsAndDocuments_Upload.aspx") || canUploadGenerals;
            bool canUploadMinutes = AccessControlService.HasAccess("/MinutesOfMeeting_Upload.aspx") || canUploadGenerals;
            bool canManageBungalow = AccessControlService.HasFeatureGrant("/HolidayBungalow_Admin") || canUploadGenerals;
            pnlAdminCard.Visible = canUploadGenerals || canUploadSignals || canUploadSlcgo || canUploadMemorandums || canUploadForms || canUploadMinutes || canManageBungalow;
            if (pnlAdminGeneralsCard != null) pnlAdminGeneralsCard.Visible = canUploadGenerals;
            if (pnlAdminSignalsCard != null) pnlAdminSignalsCard.Visible = canUploadSignals;
            if (pnlAdminSlcgoCard != null) pnlAdminSlcgoCard.Visible = canUploadSlcgo;
            if (pnlAdminMemorandumsCard != null) pnlAdminMemorandumsCard.Visible = canUploadMemorandums;
            if (pnlAdminFormsAndDocumentsCard != null) pnlAdminFormsAndDocumentsCard.Visible = canUploadForms;
            if (pnlAdminMinutesOfMeetingCard != null) pnlAdminMinutesOfMeetingCard.Visible = canUploadMinutes;
            if (pnlAdminBungalowCard != null) pnlAdminBungalowCard.Visible = canManageBungalow;

            if (lnkCoastGuardGenerals != null)
                lnkCoastGuardGenerals.HRef = canUploadGenerals ? "CoastGuardGenerals_Upload.aspx" : "CoastGuardGenerals_View.aspx";
            if (lnkDailySignals != null)
                lnkDailySignals.HRef = canUploadSignals ? "DailySignals_Upload.aspx" : "DailySignals_View.aspx";
            if (lnkSLCGO != null)
                lnkSLCGO.HRef = canUploadSlcgo ? "SLCGO_Upload.aspx" : "SLCGO_View.aspx";
            if (lnkMemorandums != null)
                lnkMemorandums.HRef = canUploadMemorandums ? "Memorandums_Upload.aspx" : "Memorandums_View.aspx";
            if (lnkFormsAndDocuments != null)
                lnkFormsAndDocuments.HRef = canUploadForms ? "FormsAndDocuments_Upload.aspx" : "FormsAndDocuments_View.aspx";
            if (lnkMinutesOfMeeting != null)
                lnkMinutesOfMeeting.HRef = canUploadMinutes ? "MinutesOfMeeting_Upload.aspx" : "MinutesOfMeeting_View.aspx";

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
                   AccessControlService.HasAccess("/DailySignals_Upload.aspx") ||
                   AccessControlService.HasAccess("/SLCGO_Upload.aspx") ||
                   AccessControlService.HasAccess("/Memorandums_Upload.aspx") ||
                   AccessControlService.HasAccess("/FormsAndDocuments_Upload.aspx") ||
                   AccessControlService.HasAccess("/MinutesOfMeeting_Upload.aspx") ||
                   AccessControlService.HasFeatureGrant("/HolidayBungalow_Admin");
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
