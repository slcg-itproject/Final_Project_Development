using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Home : System.Web.UI.Page
    {
        protected string WelcomeName
        {
            get
            {
                string name = Convert.ToString(Session["Name_with_Initials"]).Trim();
                return name.Length == 0 ? "Welcome to the Internal System Management Portal" :
                    "Welcome, " + Server.HtmlEncode(name);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session?["NIC_Number"] as string;
            bool isAuthenticated = !string.IsNullOrWhiteSpace(nic);
            if (!isAuthenticated)
            {
                pnlChangePwdBtn.Visible = false;
                return;
            }

            pnlChangePwdBtn.Visible = true;
            bool hasSpeedAccess = PermissionManager.CanAccessUrlForCurrentUser("Officers_Bar_Quick_Access.aspx");
            bool hasBillSpeedAccess = PermissionManager.CanAccessUrlForCurrentUser("Bill_Management_Quick_Access.aspx");
            bool hasKitSpeedAccess = PermissionManager.CanAccessUrlForCurrentUser("Kit_Management_Quick_Access.aspx");
            bool hasAnalysisAccess = PermissionManager.CanAccessUrlForCurrentUser("Analysis_Dashboard_Quick_Access.aspx");
            bool hasIncidentAccess = PermissionManager.CanAccessUrlForCurrentUser("Daily_Incident_Report.aspx");
            bool hasAssetRegistryAccess = PermissionManager.CanAccessUrlForCurrentUser("Asset_Management_Registry.aspx");
            bool hasUserRegAccess = PermissionManager.CanAccessUrlForCurrentUser("SLCG_User_Registration_Quick_Access.aspx");
            pnlHomeSpeedAccess.Visible = hasSpeedAccess;
            pnlHomeBillSpeedAccess.Visible = hasBillSpeedAccess;
            pnlHomeKitSpeedAccess.Visible = hasKitSpeedAccess;
            pnlHomeAnalysisSpeedAccess.Visible = hasAnalysisAccess;
            pnlHomeIncidentSpeedAccess.Visible = hasIncidentAccess;
            pnlHomeAssetRegistryAccess.Visible = hasAssetRegistryAccess;
            pnlHomeUserRegistrationAccess.Visible = hasUserRegAccess;
            pnlHomeNoAccess.Visible = false;
        }

        protected void btnSubmitChangePassword_Click(object sender, EventArgs e)
        {
            pnlHomePwdAlert.Visible = false;
            pnlModalPwdError.Visible = false;

            string nic = (Session?["NIC_Number"] as string ?? string.Empty).Trim();
            string loginId = (Session?["Login_ID"] as string ?? string.Empty).Trim();
            string currentPwd = (txtCurrentPassword.Text ?? string.Empty).Trim();
            string newPwd = (txtNewPassword.Text ?? string.Empty).Trim();
            string confirmPwd = (txtConfirmNewPassword.Text ?? string.Empty).Trim();

            txtCurrentPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmNewPassword.Text = string.Empty;

            if (string.IsNullOrEmpty(nic))
            {
                ShowModalPasswordError("Session expired. Please log in again.");
                return;
            }
            if (string.IsNullOrEmpty(currentPwd) || string.IsNullOrEmpty(newPwd) || string.IsNullOrEmpty(confirmPwd))
            {
                ShowModalPasswordError("All password fields are required.");
                return;
            }
            if (newPwd.Length < 6)
            {
                ShowModalPasswordError("New password must be at least 6 characters long.");
                return;
            }
            if (!string.Equals(newPwd, confirmPwd, StringComparison.Ordinal))
            {
                ShowModalPasswordError("New password and confirmation do not match.");
                return;
            }
            if (string.Equals(newPwd, currentPwd, StringComparison.Ordinal))
            {
                ShowModalPasswordError("New password must be different from your current password.");
                return;
            }

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(nic, loginId, currentPwd, out pwdError))
            {
                ShowModalPasswordError(string.IsNullOrWhiteSpace(pwdError) ? "Current password is incorrect." : pwdError);
                return;
            }

            var connSetting = ConfigurationManager.ConnectionStrings["CGDash"];
            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                ShowModalPasswordError("Database connection is not configured.");
                return;
            }

            int updated = 0;
            using (var con = new SqlConnection(connSetting.ConnectionString))
            {
                string sql = !string.IsNullOrEmpty(loginId)
                    ? @"UPDATE dbo.Member_Sign_Up
                        SET UPassword = @newPwd
                        WHERE U_Status = 'Active'
                          AND LTRIM(RTRIM(NIC_Number)) = @nic
                          AND LTRIM(RTRIM(Login_ID)) = @login;"
                    : @"UPDATE dbo.Member_Sign_Up
                        SET UPassword = @newPwd
                        WHERE U_Status = 'Active'
                          AND LTRIM(RTRIM(NIC_Number)) = @nic;";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@newPwd", SqlDbType.NVarChar, 200).Value = newPwd;
                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = nic;
                    if (!string.IsNullOrEmpty(loginId))
                        cmd.Parameters.Add("@login", SqlDbType.NVarChar, 100).Value = loginId;

                    con.Open();
                    updated = cmd.ExecuteNonQuery();
                }
            }

            if (updated <= 0)
            {
                ShowModalPasswordError("Unable to update password for the active account.");
                return;
            }

            pnlHomePwdAlert.CssClass = "alert alert-success shadow-sm mt-3 mb-0";
            lblHomePwdAlert.Text = "<i class='fas fa-check-circle mr-1'></i> Your password has been updated successfully.";
            pnlHomePwdAlert.Visible = true;
        }

        private void ShowModalPasswordError(string message)
        {
            lblModalPwdError.Text = Server.HtmlEncode(message);
            pnlModalPwdError.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "ReopenChangePwdModal", "openChangePwdModal();", true);
        }
    }
}
