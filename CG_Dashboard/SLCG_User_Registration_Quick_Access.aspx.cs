using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class SLCG_User_Registration_Quick_Access : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }
        }
    }
}
