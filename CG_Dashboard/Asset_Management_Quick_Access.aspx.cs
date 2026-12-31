using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Asset_Management_Quick_Access : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            bool isAdmin = AccessControlService.IsAdministratorForCurrentUser();
            bool hasTotalView = isAdmin || AccessControlService.HasFeatureGrant("/Asset_Total_View");
            divAdminCard.Visible = isAdmin;

            if (isAdmin)
                lblAccessScope.Text = "System Admin (Full Access)";
            else if (hasTotalView)
                lblAccessScope.Text = "Director / Total View";
            else
                lblAccessScope.Text = "Department Authorized Access";
        }
    }
}
