using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class UserLogin : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            lblLoginError.Visible = false;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text) || string.IsNullOrWhiteSpace(TextBox2.Text))
            {
                ShowLoginError("Please enter your login ID and password.");
                return;
            }

            try
            {
                // Release the reader and connection before writing the audit entry or redirecting.
                using (var con = new SqlConnection(strcon))
                {
                    string nic = null;
                    string userType = null;
                    string uStatus = null;
                    string navyNo = null;
                    string slcgNo = null;

                    using (var cmd = new SqlCommand(
                        "SELECT TOP 1 Login_ID, NIC_Number, User_type, Clearance_level, U_Status, Initials, SurName, NAVY_Official_Number, SLCG_Official_Number " +
                        "FROM dbo.Member_Sign_Up WHERE Login_ID=@login AND UPassword=@pwd AND U_Status='Active'", con))
                    {
                        cmd.CommandTimeout = 5;
                        cmd.Parameters.AddWithValue("@login", TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@pwd", TextBox2.Text.Trim());
                        con.Open();
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                ShowLoginError("Invalid login ID or password, or your account is not active. Please contact SLCG IT for account activation.");
                                return;
                            }

                            nic = dr["NIC_Number"].ToString();
                            userType = dr["User_type"].ToString();
                            uStatus = dr["U_Status"].ToString();
                            navyNo = Convert.ToString(dr["NAVY_Official_Number"]);
                            slcgNo = Convert.ToString(dr["SLCG_Official_Number"]);

                            // Do not carry station or permission data over from another account.
                            Session.Clear();
                            Session["Login_ID"] = dr["Login_ID"].ToString();
                            Session["NIC_Number"] = nic;
                            Session["User_type"] = userType;
                            Session["Clearance_level"] = dr["Clearance_level"].ToString();
                            Session["U_Status"] = uStatus;
                            Session["Name_with_Initials"] = dr["Initials"].ToString() + " " + dr["SurName"].ToString();
                        }
                    }

                    AccessControlService.InvalidateCurrentSession();
                    AccessControlService.WarmCurrentSession(con, nic, uStatus, userType, navyNo, slcgNo);
                }

                PermissionManager.LogUserActivityInBackground(
                    Convert.ToString(Session["NIC_Number"]),
                    "UserLogin",
                    $"User {Session["Login_ID"]} signed in ({Session["User_type"]})",
                    "/UserLogin.aspx",
                    Convert.ToString(Session["Login_ID"]));

                Response.Redirect("~/Home.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Sign-in database failure ({0}): {1}", ex.Number, ex);
                if (ex.Number == -2)
                    ShowLoginError("The account database took too long to respond. Please try signing in again.");
                else if (ex.Number == -1 || ex.Number == 2 || ex.Number == 5 || ex.Number == 53 ||
                    ex.Number == 64 || ex.Number == 233 || ex.Number == 258 || ex.Number == 10060 || ex.Number == 10061)
                    ShowLoginError("Cannot connect to the account database. Please check the SLCG network connection or contact SLCG IT.");
                else
                    ShowLoginError("Unable to sign in right now. Please try again or contact SLCG IT if the problem continues.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Sign-in failed: {0}", ex);
                ShowLoginError("Unable to sign in right now. Please try again or contact SLCG IT if the problem continues.");
            }
        }

        private void ShowLoginError(string message)
        {
            lblLoginError.Text = Server.HtmlEncode(message);
            lblLoginError.Visible = true;
        }

        private void EnsurePasswordResetRequestsTable(SqlConnection con)
        {
            using (var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.PasswordResetRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetRequests
    (
        RequestID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number NVARCHAR(30) NOT NULL,
        Login_ID NVARCHAR(100) NULL,
        FullName NVARCHAR(200) NULL,
        OfficialNumber NVARCHAR(60) NULL,
        PhoneNumber NVARCHAR(50) NULL,
        RequestStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        RequestedDate DATETIME NOT NULL DEFAULT GETDATE(),
        HandledBy NVARCHAR(100) NULL,
        HandledDate DATETIME NULL
    );
END", con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        protected void btnSubmitForgotPwd_Click(object sender, EventArgs e)
        {
            string offRaw = (txtForgotOfficialNo.Text ?? "").Trim();
            string phoneRaw = (txtForgotPhoneNo.Text ?? "").Trim();
            string normOff = System.Text.RegularExpressions.Regex.Replace(offRaw, @"\s+", "").ToUpperInvariant();
            string normPhone = System.Text.RegularExpressions.Regex.Replace(phoneRaw, @"[^0-9]", "");

            if (string.IsNullOrWhiteSpace(normOff) || string.IsNullOrWhiteSpace(normPhone))
            {
                ShowForgotMsg("Please enter both your Official Number and Phone Number.", false);
                return;
            }

            string phoneMatch = normPhone.Length >= 9 ? normPhone.Substring(normPhone.Length - 9) : normPhone;

            try
            {
                using (var con = new SqlConnection(strcon))
                {
                    con.Open();
                    EnsurePasswordResetRequestsTable(con);

                    string foundNic = null;
                    string foundLogin = null;
                    string foundName = null;
                    string foundOfficial = null;

                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 1 NIC_Number, Login_ID, Name_with_Initials, NAVY_Official_Number, SLCG_Official_Number, Contact_No, Contact_No1
                        FROM dbo.Member_Sign_Up
                        WHERE (UPPER(REPLACE(LTRIM(RTRIM(ISNULL(NAVY_Official_Number, ''))), ' ', '')) = @off
                               OR UPPER(REPLACE(LTRIM(RTRIM(ISNULL(SLCG_Official_Number, ''))), ' ', '')) = @off)
                          AND (RIGHT(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(ISNULL(Contact_No, ''))), ' ', ''), '-', ''), '+', ''), LEN(@phone)) = @phone
                               OR RIGHT(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(ISNULL(Contact_No1, ''))), ' ', ''), '-', ''), '+', ''), LEN(@phone)) = @phone)", con))
                    {
                        cmd.Parameters.AddWithValue("@off", normOff);
                        cmd.Parameters.AddWithValue("@phone", phoneMatch);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                foundNic = Convert.ToString(rdr["NIC_Number"]);
                                foundLogin = Convert.ToString(rdr["Login_ID"]);
                                foundName = Convert.ToString(rdr["Name_with_Initials"]);
                                foundOfficial = !string.IsNullOrWhiteSpace(Convert.ToString(rdr["NAVY_Official_Number"]))
                                    ? Convert.ToString(rdr["NAVY_Official_Number"])
                                    : Convert.ToString(rdr["SLCG_Official_Number"]);
                            }
                        }
                    }

                    if (string.IsNullOrWhiteSpace(foundNic))
                    {
                        ShowForgotMsg("No registered user matched the entered Official Number and Phone Number.", false);
                        return;
                    }

                    using (var chkDup = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.PasswordResetRequests WHERE NIC_Number = @nic AND RequestStatus = 'Pending'", con))
                    {
                        chkDup.Parameters.AddWithValue("@nic", foundNic);
                        if (Convert.ToInt32(chkDup.ExecuteScalar()) > 0)
                        {
                            ShowForgotMsg("A pending password change request for this account has already been sent to the System Administrator.", true);
                            txtForgotOfficialNo.Text = "";
                            txtForgotPhoneNo.Text = "";
                            return;
                        }
                    }

                    using (var ins = new SqlCommand(@"
                        INSERT INTO dbo.PasswordResetRequests (NIC_Number, Login_ID, FullName, OfficialNumber, PhoneNumber, RequestStatus, RequestedDate)
                        VALUES (@nic, @login, @name, @off, @phone, 'Pending', GETDATE())", con))
                    {
                        ins.Parameters.AddWithValue("@nic", foundNic);
                        ins.Parameters.AddWithValue("@login", string.IsNullOrWhiteSpace(foundLogin) ? (object)DBNull.Value : foundLogin);
                        ins.Parameters.AddWithValue("@name", string.IsNullOrWhiteSpace(foundName) ? (object)DBNull.Value : foundName);
                        ins.Parameters.AddWithValue("@off", string.IsNullOrWhiteSpace(foundOfficial) ? offRaw : foundOfficial);
                        ins.Parameters.AddWithValue("@phone", phoneRaw);
                        ins.ExecuteNonQuery();
                    }

                    PermissionManager.LogUserActivity(
                        string.IsNullOrWhiteSpace(foundLogin) ? foundNic : foundLogin,
                        "PasswordChangeRequested",
                        $"Password change request submitted from Sign In (Official No: {offRaw})",
                        "/UserLogin.aspx",
                        string.IsNullOrWhiteSpace(foundLogin) ? foundNic : foundLogin);

                    txtForgotOfficialNo.Text = "";
                    txtForgotPhoneNo.Text = "";
                    ShowForgotMsg("Password change request sent to the System Administrator.", true);
                }
            }
            catch (Exception ex)
            {
                ShowForgotMsg("Unable to send request: " + ex.Message, false);
            }
        }

        private void ShowForgotMsg(string msg, bool success)
        {
            lblForgotPwdMsg.Text = Server.HtmlEncode(msg);
            lblForgotPwdMsg.Style["color"] = success ? "#15803d" : "#b91c1c";
            pnlForgotPwdModal.CssClass = "forgot-modal-backdrop is-open";
        }
    }
}
