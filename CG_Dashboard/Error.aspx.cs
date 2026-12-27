using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Error : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            string aspxErrorPath = Request.QueryString["aspxerrorpath"];
            if (!string.IsNullOrWhiteSpace(aspxErrorPath))
            {
                divPage.Visible = true;
                lblPage.Text = Server.HtmlEncode(aspxErrorPath);
            }
        }
    }
}
