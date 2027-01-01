using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_Person_Registration_Admin : System.Web.UI.Page
    {
        private string DashConnectionString =>
            ConfigurationManager.ConnectionStrings["CGDash"]?.ConnectionString ?? string.Empty;

        private string HrmsConnectionString =>
            BarDatabaseHelper.GetHrmsConnectionString(3)
            ?? ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString
            ?? string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AccessControlService.IsAdministratorForCurrentUser())
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                EnsureAccessTable();
                LoadUsersDropdown();
                BindUserAccess();
                BindRanks();
                BindRates();
                BindBases();
                BindPersonnel();
            }
        }

        private void EnsureAccessTable()
        {
            try
            {
                using (var con = new SqlConnection(DashConnectionString))
                using (var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.SLCG_Registration_User_Access', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Registration_User_Access (
        AccessID INT IDENTITY(1,1) PRIMARY KEY,
        UserNIC VARCHAR(30) NOT NULL CONSTRAINT UQ_SLCG_Reg_UserNIC UNIQUE,
        AccessLevel NVARCHAR(50) NOT NULL,
        GrantedByNIC VARCHAR(30) NULL,
        UpdatedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Reg_Updated DEFAULT SYSUTCDATETIME()
    );
END;", con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Ignore if already created
            }
        }

        private void LoadUsersDropdown()
        {
            ddlAccessUser.Items.Clear();
            ddlAccessUser.Items.Add(new ListItem("-- Select Active User --", ""));
            try
            {
                using (var con = new SqlConnection(DashConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT LTRIM(RTRIM(NIC_Number)) AS NIC_Number,
       LTRIM(RTRIM(ISNULL(Name_with_Initials, ''))) AS FullName,
       LTRIM(RTRIM(ISNULL(Login_ID, ''))) AS LoginID
FROM dbo.Member_Sign_Up
WHERE U_Status = 'Active' AND NULLIF(LTRIM(RTRIM(NIC_Number)), '') IS NOT NULL
ORDER BY Name_with_Initials;", con))
                {
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string userNic = Convert.ToString(rdr["NIC_Number"]);
                            string fullName = Convert.ToString(rdr["FullName"]);
                            string loginId = Convert.ToString(rdr["LoginID"]);
                            string label = string.IsNullOrEmpty(loginId)
                                ? fullName + " (" + userNic + ")"
                                : fullName + " (" + loginId + ")";
                            ddlAccessUser.Items.Add(new ListItem(label, userNic));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error loading users: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        private void BindUserAccess()
        {
            try
            {
                using (var con = new SqlConnection(DashConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT a.AccessID,
       a.UserNIC,
       a.AccessLevel,
       CASE
           WHEN NULLIF(LTRIM(RTRIM(ISNULL(m.Login_ID, ''))), '') IS NOT NULL
               THEN LTRIM(RTRIM(ISNULL(m.Name_with_Initials, a.UserNIC))) + ' (' + LTRIM(RTRIM(m.Login_ID)) + ')'
           ELSE LTRIM(RTRIM(ISNULL(m.Name_with_Initials, a.UserNIC)))
       END AS DisplayName
FROM dbo.SLCG_Registration_User_Access a
LEFT JOIN dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number)) = LTRIM(RTRIM(a.UserNIC))
ORDER BY a.UpdatedUtc DESC;", con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    gvUserAccess.DataSource = dt;
                    gvUserAccess.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error loading user access list: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnGrantAccess_Click(object sender, EventArgs e)
        {
            string userNic = (ddlAccessUser.SelectedValue ?? string.Empty).Trim();
            string accessLevel = (ddlAccessLevel.SelectedValue ?? "Full Access").Trim();
            string adminNic = (Session["NIC_Number"] as string ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(userNic))
            {
                ShowStatus("Please select a user.", false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(DashConnectionString))
                using (var cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.SLCG_Registration_User_Access WHERE UserNIC = @UserNIC)
    UPDATE dbo.SLCG_Registration_User_Access
    SET AccessLevel = @AccessLevel, GrantedByNIC = @GrantedByNIC, UpdatedUtc = SYSUTCDATETIME()
    WHERE UserNIC = @UserNIC;
ELSE
    INSERT INTO dbo.SLCG_Registration_User_Access (UserNIC, AccessLevel, GrantedByNIC)
    VALUES (@UserNIC, @AccessLevel, @GrantedByNIC);", con))
                {
                    cmd.Parameters.AddWithValue("@UserNIC", userNic);
                    cmd.Parameters.AddWithValue("@AccessLevel", accessLevel);
                    cmd.Parameters.AddWithValue("@GrantedByNIC", adminNic);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                BindUserAccess();
                ShowStatus("User registration access updated successfully.", true);
            }
            catch (Exception ex)
            {
                ShowStatus("Error updating user access: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void gvUserAccess_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveAccess")
            {
                int accessId = Convert.ToInt32(e.CommandArgument);
                RequestPasswordConfirmation("RemoveAccess", accessId.ToString(), string.Empty, "Confirm removing user registration access (Access ID: " + accessId + ")");
            }
        }

        private void BindHrmsGrid(GridView grid, string sql, string errorLabel, params SqlParameter[] parameters)
        {
            string connStr = HrmsConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                ShowStatus("SLCG_HRMS connection string is not configured.", false);
                return;
            }
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, con))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        grid.DataSource = dt;
                        grid.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error loading " + errorLabel + ": " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        private void BindRanks()
        {
            BindHrmsGrid(gvRanks, "SELECT Rank_CODE, Rank_NAME FROM dbo.ORank ORDER BY Rank_CODE;", "Officer Ranks");
        }

        protected void btnSaveRank_Click(object sender, EventArgs e)
        {
            string name = (txtRankName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Please enter a Rank Name.", false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                {
                    con.Open();
                    if (int.TryParse(hfEditRankCode.Value, out int code) && code > 0)
                    {
                        RequestPasswordConfirmation("UpdateRank", code.ToString(), name, "Confirm updating Officer Rank to \"" + name + "\"");
                        return;
                    }
                    else
                    {
                        using (var cmd = new SqlCommand("INSERT INTO dbo.ORank (Rank_NAME) VALUES (@Name);", con))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.ExecuteNonQuery();
                        }
                        ShowStatus("Officer Rank added.", true);
                    }
                }
                hfEditRankCode.Value = string.Empty;
                txtRankName.Text = string.Empty;
                BindRanks();
            }
            catch (Exception ex)
            {
                ShowStatus("Error saving Rank: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnClearRank_Click(object sender, EventArgs e)
        {
            hfEditRankCode.Value = string.Empty;
            txtRankName.Text = string.Empty;
            HideStatus();
        }

        protected void gvRanks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int code = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditRank")
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand("SELECT Rank_NAME FROM dbo.ORank WHERE Rank_CODE = @Code;", con))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    if (val != null)
                    {
                        hfEditRankCode.Value = code.ToString();
                        txtRankName.Text = Convert.ToString(val);
                    }
                }
            }
            else if (e.CommandName == "DeleteRank")
            {
                RequestPasswordConfirmation("DeleteRank", code.ToString(), string.Empty, "Confirm deleting Officer Rank (Code: " + code + ")");
            }
        }

        private void BindRates()
        {
            BindHrmsGrid(gvRates, "SELECT Rate_CODE, Rate_NAME FROM dbo.SRate ORDER BY Rate_CODE;", "Sailor Rates");
        }

        protected void btnSaveRate_Click(object sender, EventArgs e)
        {
            string name = (txtRateName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Please enter a Rate Name.", false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                {
                    con.Open();
                    if (int.TryParse(hfEditRateCode.Value, out int code) && code > 0)
                    {
                        RequestPasswordConfirmation("UpdateRate", code.ToString(), name, "Confirm updating Sailor Rate to \"" + name + "\"");
                        return;
                    }
                    else
                    {
                        using (var cmd = new SqlCommand("INSERT INTO dbo.SRate (Rate_NAME) VALUES (@Name);", con))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.ExecuteNonQuery();
                        }
                        ShowStatus("Sailor Rate added.", true);
                    }
                }
                hfEditRateCode.Value = string.Empty;
                txtRateName.Text = string.Empty;
                BindRates();
            }
            catch (Exception ex)
            {
                ShowStatus("Error saving Rate: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnClearRate_Click(object sender, EventArgs e)
        {
            hfEditRateCode.Value = string.Empty;
            txtRateName.Text = string.Empty;
            HideStatus();
        }

        protected void gvRates_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int code = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditRate")
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand("SELECT Rate_NAME FROM dbo.SRate WHERE Rate_CODE = @Code;", con))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    if (val != null)
                    {
                        hfEditRateCode.Value = code.ToString();
                        txtRateName.Text = Convert.ToString(val);
                    }
                }
            }
            else if (e.CommandName == "DeleteRate")
            {
                RequestPasswordConfirmation("DeleteRate", code.ToString(), string.Empty, "Confirm deleting Sailor Rate (Code: " + code + ")");
            }
        }

        private void BindBases()
        {
            BindHrmsGrid(gvBases, "SELECT Base_CODE, Base_NAME FROM dbo.Base ORDER BY Base_NAME;", "Bases / Ships");
        }

        protected void btnSaveBase_Click(object sender, EventArgs e)
        {
            string name = (txtBaseName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Please enter a Base / Ship Name.", false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                {
                    con.Open();
                    if (int.TryParse(hfEditBaseCode.Value, out int code) && code > 0)
                    {
                        RequestPasswordConfirmation("UpdateBase", code.ToString(), name, "Confirm updating Base / Ship to \"" + name + "\"");
                        return;
                    }
                    else
                    {
                        using (var cmd = new SqlCommand("INSERT INTO dbo.Base (Base_NAME) VALUES (@Name);", con))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.ExecuteNonQuery();
                        }
                        ShowStatus("Base / Ship added.", true);
                    }
                }
                hfEditBaseCode.Value = string.Empty;
                txtBaseName.Text = string.Empty;
                BindBases();
            }
            catch (Exception ex)
            {
                ShowStatus("Error saving Base / Ship: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnClearBase_Click(object sender, EventArgs e)
        {
            hfEditBaseCode.Value = string.Empty;
            txtBaseName.Text = string.Empty;
            HideStatus();
        }

        protected void gvBases_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int code = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditBase")
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand("SELECT Base_NAME FROM dbo.Base WHERE Base_CODE = @Code;", con))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    if (val != null)
                    {
                        hfEditBaseCode.Value = code.ToString();
                        txtBaseName.Text = Convert.ToString(val);
                    }
                }
            }
            else if (e.CommandName == "DeleteBase")
            {
                RequestPasswordConfirmation("DeleteBase", code.ToString(), string.Empty, "Confirm deleting Base / Ship (Code: " + code + ")");
            }
        }

        private void BindPersonnel()
        {
            string search = (txtSearchPerson.Text ?? string.Empty).Trim();
            const string sql = @"
SELECT TOP 25
    ISNULL(NATIONAL_ID, '') AS NATIONAL_ID,
    ISNULL(PersonType, '') AS PersonType,
    ISNULL(RANK_RATE, '') AS RANK_RATE,
    ISNULL(NAME_initial, '') AS NAME_initial,
    ISNULL(FIRST_NAME, '') AS FIRST_NAME,
    ISNULL(NAME_surname, '') AS NAME_surname,
    ISNULL(FULL_NAME, '') AS FULL_NAME,
    ISNULL(BASE, '') AS BASE,
    ISNULL(NULLIF(LTRIM(RTRIM(RecordStatus)), ''), 'Active') AS RecordStatus
FROM dbo.SLCG_Person
WHERE (@Search = ''
   OR NATIONAL_ID LIKE '%' + @Search + '%'
   OR ISNULL(OFFICIAL_NO_Navy, '') LIKE '%' + @Search + '%'
   OR NAME_surname LIKE '%' + @Search + '%'
   OR FULL_NAME LIKE '%' + @Search + '%'
   OR FIRST_NAME LIKE '%' + @Search + '%'
   OR BASE LIKE '%' + @Search + '%')
ORDER BY NATIONAL_ID DESC;";
            BindHrmsGrid(gvPersonnel, sql, "Registered Personnel", new SqlParameter("@Search", search));
        }

        protected void btnSearchPerson_Click(object sender, EventArgs e)
        {
            BindPersonnel();
        }

        protected void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearchPerson.Text = string.Empty;
            BindPersonnel();
        }

        protected void gvPersonnel_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "TogglePersonStatus")
            {
                string arg = Convert.ToString(e.CommandArgument) ?? string.Empty;
                var parts = arg.Split('|');
                string targetNic = parts.Length > 0 ? parts[0] : string.Empty;
                string currentStatus = parts.Length > 1 ? parts[1] : "Active";
                string nextStatus = string.Equals(currentStatus, "Deactivated", StringComparison.OrdinalIgnoreCase) ? "Active" : "Deactivated";
                string verb = nextStatus == "Deactivated" ? "deactivating" : "activating";
                RequestPasswordConfirmation("TogglePersonStatus", targetNic, nextStatus,
                    "Confirm " + verb + " personnel record (NIC: " + targetNic + ") in SLCG_HRMS");
            }
        }

        private void RequestPasswordConfirmation(string action, string id, string value, string summary)
        {
            hfPendingAction.Value = action ?? string.Empty;
            hfPendingId.Value = id ?? string.Empty;
            hfPendingValue.Value = value ?? string.Empty;
            lblConfirmActionSummary.Text = summary ?? string.Empty;
            txtConfirmPassword.Text = string.Empty;
            pnlConfirmError.Visible = false;
            lblConfirmError.Text = string.Empty;
            pnlPasswordConfirm.Visible = true;
            txtConfirmPassword.Focus();
        }

        protected void btnCancelPassword_Click(object sender, EventArgs e)
        {
            ClearPendingPasswordConfirmation();
        }

        protected void btnConfirmPassword_Click(object sender, EventArgs e)
        {
            string password = txtConfirmPassword.Text ?? string.Empty;
            txtConfirmPassword.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                pnlConfirmError.Visible = true;
                lblConfirmError.Text = "Please enter your login password to confirm this action.";
                return;
            }

            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out string pwdError))
            {
                pnlConfirmError.Visible = true;
                lblConfirmError.Text = string.IsNullOrWhiteSpace(pwdError) ? "Incorrect password. Action cancelled." : pwdError;
                return;
            }

            string action = hfPendingAction.Value ?? string.Empty;
            string id = hfPendingId.Value ?? string.Empty;
            string value = hfPendingValue.Value ?? string.Empty;

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                {
                    con.Open();
                    switch (action)
                    {
                        case "UpdateRank":
                            using (var cmd = new SqlCommand("UPDATE dbo.ORank SET Rank_NAME = @Name WHERE Rank_CODE = @Code;", con))
                            {
                                cmd.Parameters.AddWithValue("@Name", value);
                                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            hfEditRankCode.Value = string.Empty;
                            txtRankName.Text = string.Empty;
                            BindRanks();
                            ShowStatus("Officer Rank updated.", true);
                            break;

                        case "DeleteRank":
                            using (var cmd = new SqlCommand("DELETE FROM dbo.ORank WHERE Rank_CODE = @Code;", con))
                            {
                                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            BindRanks();
                            ShowStatus("Officer Rank deleted.", true);
                            break;

                        case "UpdateRate":
                            using (var cmd = new SqlCommand("UPDATE dbo.SRate SET Rate_NAME = @Name WHERE Rate_CODE = @Code;", con))
                            {
                                cmd.Parameters.AddWithValue("@Name", value);
                                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            hfEditRateCode.Value = string.Empty;
                            txtRateName.Text = string.Empty;
                            BindRates();
                            ShowStatus("Sailor Rate updated.", true);
                            break;

                        case "DeleteRate":
                            using (var cmd = new SqlCommand("DELETE FROM dbo.SRate WHERE Rate_CODE = @Code;", con))
                            {
                                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            BindRates();
                            ShowStatus("Sailor Rate deleted.", true);
                            break;

                        case "UpdateBase":
                            using (var cmd = new SqlCommand("UPDATE dbo.Base SET Base_NAME = @Name WHERE Base_CODE = @Code;", con))
                            {
                                cmd.Parameters.AddWithValue("@Name", value);
                                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            hfEditBaseCode.Value = string.Empty;
                            txtBaseName.Text = string.Empty;
                            BindBases();
                            ShowStatus("Base / Ship updated.", true);
                            break;

                        case "DeleteBase":
                            using (var cmd = new SqlCommand("DELETE FROM dbo.Base WHERE Base_CODE = @Code;", con))
                            {
                                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            BindBases();
                            ShowStatus("Base / Ship deleted.", true);
                            break;

                        case "RemoveAccess":
                            using (var dCon = new SqlConnection(DashConnectionString))
                            using (var dCmd = new SqlCommand("DELETE FROM dbo.SLCG_Registration_User_Access WHERE AccessID = @Id;", dCon))
                            {
                                dCmd.Parameters.AddWithValue("@Id", Convert.ToInt32(id));
                                dCon.Open();
                                dCmd.ExecuteNonQuery();
                            }
                            BindUserAccess();
                            ShowStatus("User access removed.", true);
                            break;

                        case "TogglePersonStatus":
                            using (var cmd = new SqlCommand("UPDATE dbo.SLCG_Person SET RecordStatus = @Status WHERE NATIONAL_ID = @NIC;", con))
                            {
                                cmd.Parameters.AddWithValue("@Status", value);
                                cmd.Parameters.AddWithValue("@NIC", id);
                                cmd.ExecuteNonQuery();
                            }
                            BindPersonnel();
                            ShowStatus("Personnel record status updated to <strong>" + HttpUtility.HtmlEncode(value) + "</strong>.", true);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error executing action: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
            finally
            {
                ClearPendingPasswordConfirmation();
            }
        }

        private void ClearPendingPasswordConfirmation()
        {
            hfPendingAction.Value = string.Empty;
            hfPendingId.Value = string.Empty;
            hfPendingValue.Value = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            lblConfirmActionSummary.Text = string.Empty;
            pnlConfirmError.Visible = false;
            lblConfirmError.Text = string.Empty;
            pnlPasswordConfirm.Visible = false;
        }

        private void ShowStatus(string htmlMessage, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success mb-4 shadow-sm" : "alert alert-danger mb-4 shadow-sm";
            litStatus.Text = htmlMessage;
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            litStatus.Text = string.Empty;
        }
    }
}
