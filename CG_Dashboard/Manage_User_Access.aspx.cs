using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Manage_User_Access : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        private sealed class DefaultOptionSeed
        {
            public string ModuleName;
            public string DisplayName;
            public string PageUrl;
            public bool DefaultAllowAll;
        }

        private sealed class SystemOptionItem
        {
            public string SystemName { get; set; }
            public string OptionName { get; set; }
            public string PageUrl { get; set; }
            public bool IsAdminFunction { get; set; }
            public bool AllowAccess { get; set; }
            public bool AllowActions { get; set; }
        }

        private sealed class SystemGroupItem
        {
            public string SystemName { get; set; }
            public string OptionCountLabel { get; set; }
            public List<SystemOptionItem> Options { get; set; }
        }

        private static readonly DefaultOptionSeed[] GlobalDefaultSeeds = new[]
        {
            new DefaultOptionSeed { ModuleName = "Individual Portal", DisplayName = "Individual Portal Hub", PageUrl = "/Individual_Portal_Quick_Access.aspx", DefaultAllowAll = true },
            new DefaultOptionSeed { ModuleName = "Individual Portal", DisplayName = "Wardroom Bar Recovery (My Recovery)", PageUrl = "/Bar_Settlement_Recovery.aspx?bar=Officers&mode=myrecovery", DefaultAllowAll = true },
            new DefaultOptionSeed { ModuleName = "Individual Portal", DisplayName = "Individual Kit Details", PageUrl = "/Individual_Kit_Details.aspx", DefaultAllowAll = true },
            new DefaultOptionSeed { ModuleName = "SLCG Generals / Signal / Memos", DisplayName = "SLCG Generals / Signal / Memos Hub", PageUrl = "/SLCG_Generals_Memos.aspx", DefaultAllowAll = true },
            new DefaultOptionSeed { ModuleName = "SLCG Generals / Signal / Memos", DisplayName = "Coast Guard Generals (View & Search)", PageUrl = "/CoastGuardGenerals_View.aspx", DefaultAllowAll = true },
            new DefaultOptionSeed { ModuleName = "SLCG Generals / Signal / Memos", DisplayName = "Daily Signals (View & Search)", PageUrl = "/DailySignals_View.aspx", DefaultAllowAll = true },
            new DefaultOptionSeed { ModuleName = "Bar Management System", DisplayName = "Bar Management Speed Access Hub", PageUrl = "/Officers_Bar_Quick_Access.aspx", DefaultAllowAll = false },
            new DefaultOptionSeed { ModuleName = "Bill Management System", DisplayName = "Bill Management Speed Access Hub", PageUrl = "/Bill_Management_Quick_Access.aspx", DefaultAllowAll = false },
            new DefaultOptionSeed { ModuleName = "Kit Management System", DisplayName = "Kit Management Speed Access Hub", PageUrl = "/Kit_Management_Quick_Access.aspx", DefaultAllowAll = false }
        };

        private static List<SystemOptionItem> GetSystemCatalog()
        {
            return new List<SystemOptionItem>
            {
                // Bar Management System
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar Speed Access Hub", PageUrl = "/Officers_Bar_Quick_Access.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar POS Sales", PageUrl = "/Bar_POS_Sales.aspx?bar=Officers", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar Item Management", PageUrl = "/Bar_Item_Management.aspx?bar=Officers", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar Purchase Management", PageUrl = "/Bar_Purchase_Management.aspx?bar=Officers", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar Settlement & Recovery", PageUrl = "/Bar_Settlement_Recovery.aspx?bar=Officers", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar Reports & Analysis", PageUrl = "/Bar_Reports.aspx?bar=Officers", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Bar Stock Authorization", PageUrl = "/Officer_Bar_Stock_Authorization.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Admin User (Mess Sub & Monthly Recovery)", PageUrl = "/Bar_Admin_User", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "Bar Management System", OptionName = "Void Facility (POS / Oncharge / Recovery)", PageUrl = "/Bar_Void_Facility", IsAdminFunction = true },

                // Bill Management System
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Bill Speed Access Hub", PageUrl = "/Bill_Management_Quick_Access.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Register Bill", PageUrl = "/Bill_Register.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Bill Payment", PageUrl = "/Bill_Payment.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Grant Bill Approval", PageUrl = "/Bill_Approval.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Analysis / Dashboard", PageUrl = "/Bill_Analysis_Dashboard.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Bill Reports", PageUrl = "/Bill_Reports.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Search Bill", PageUrl = "/Bill_Search.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Bill Management System", OptionName = "Set Bill Approval Authority", PageUrl = "/Bill_Officer_Setup.aspx", IsAdminFunction = true },

                // Kit Management System
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Kit Speed Access Hub", PageUrl = "/Kit_Management_Quick_Access.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Register Kit Item", PageUrl = "/Kit_Register.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Oncharge Item", PageUrl = "/Kit_Oncharge.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Issue Kit Items", PageUrl = "/Kit_Issue.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Loss & Damage", PageUrl = "/Kit_Loss_Damage.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Kit Dashboard", PageUrl = "/Kit_Dashboard.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Kit Reports", PageUrl = "/Kit_Reports.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Adjust Quantity", PageUrl = "/Kit_Adjust_Stock.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "Kit Management System", OptionName = "Void Kit Transactions", PageUrl = "/Kit_Void_Transaction", IsAdminFunction = true },

                // SLCG Generals / Signal / Memos
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "SLCG Generals / Signal / Memos Hub", PageUrl = "/SLCG_Generals_Memos.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "Coast Guard Generals (View)", PageUrl = "/CoastGuardGenerals_View.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "Daily Signals (View)", PageUrl = "/DailySignals_View.aspx", IsAdminFunction = false },
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "Coast Guard Generals (Upload & View)", PageUrl = "/CoastGuardGenerals_Upload.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "Coast Guard Generals (Delete Facility)", PageUrl = "/CoastGuardGenerals_Delete", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "Daily Signals (Upload & View)", PageUrl = "/DailySignals_Upload.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "SLCG Generals / Signal / Memos", OptionName = "Daily Signals (Delete Facility)", PageUrl = "/DailySignals_Delete", IsAdminFunction = true },

                // User & Access Management
                new SystemOptionItem { SystemName = "User & Access Management", OptionName = "User Registration Requests", PageUrl = "/Member_Management.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "User & Access Management", OptionName = "Manage User Roles", PageUrl = "/Permission_Management.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "User & Access Management", OptionName = "Manage User Access", PageUrl = "/Manage_User_Access.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "User & Access Management", OptionName = "Password Management", PageUrl = "/Password_Management.aspx", IsAdminFunction = true },
                new SystemOptionItem { SystemName = "User & Access Management", OptionName = "User Activity Log", PageUrl = "/User_Activity_Log.aspx", IsAdminFunction = true }
            };
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("/Manage_User_Access.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            EnsureDefaultAccessSchema();

            bool isUserMode = string.Equals(Request.QueryString["mode"], "user", StringComparison.OrdinalIgnoreCase);
            pnlGlobalDefaultsCard.Visible = !isUserMode;
            pnlUserAccessCard.Visible = isUserMode;
            if (isUserMode)
            {
                Title = "Assign Speed Buttons & Admin Functions to a User";
                lblPageTitle.Text = "Assign Speed Buttons & Admin Functions to a User";
                lblPageSubtitle.Text = "Select a user and assign system speed buttons and admin functions (void, delete, upload).";
            }
            else
            {
                Title = "Manage User Access";
                lblPageTitle.Text = "Manage User Access";
                lblPageSubtitle.Text = "Configure all-users view access for speed buttons across systems.";
            }

            if (!IsPostBack)
            {
                if (isUserMode)
                {
                    BindUsersDropdown(null);
                    string qNic = (Request.QueryString["nic"] ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(qNic))
                    {
                        var item = ddlUsers.Items.Cast<ListItem>()
                            .FirstOrDefault(i => string.Equals((i.Value ?? string.Empty).Trim(), qNic, StringComparison.OrdinalIgnoreCase));
                        if (item == null)
                        {
                            BindUsersDropdown(qNic);
                            item = ddlUsers.Items.Cast<ListItem>()
                                .FirstOrDefault(i => string.Equals((i.Value ?? string.Empty).Trim(), qNic, StringComparison.OrdinalIgnoreCase));
                        }
                        if (item != null)
                        {
                            ddlUsers.SelectedValue = item.Value;
                        }
                        LoadSelectedUserAccess(qNic);
                    }
                }
                else
                {
                    BindGlobalDefaults();
                }
            }
        }

        private void EnsureDefaultAccessSchema()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                IF OBJECT_ID('dbo.System_Default_Access', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.System_Default_Access (
                        PageUrl NVARCHAR(200) PRIMARY KEY,
                        DisplayName NVARCHAR(200) NOT NULL,
                        ModuleName NVARCHAR(150) NOT NULL,
                        AllowAllUsers BIT NOT NULL CONSTRAINT DF_System_Default_Access_Allow DEFAULT 0,
                        UpdatedBy NVARCHAR(100) NULL,
                        UpdatedUtc DATETIME2 NOT NULL CONSTRAINT DF_System_Default_Access_UpdatedUtc DEFAULT SYSUTCDATETIME()
                    );
                END", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();

                foreach (var seed in GlobalDefaultSeeds)
                {
                    using (var seedCmd = new SqlCommand(@"
                        IF NOT EXISTS (SELECT 1 FROM dbo.System_Default_Access WHERE PageUrl = @url)
                        INSERT INTO dbo.System_Default_Access (PageUrl, DisplayName, ModuleName, AllowAllUsers)
                        VALUES (@url, @name, @mod, @allow);", conn))
                    {
                        seedCmd.Parameters.Add("@url", SqlDbType.NVarChar, 200).Value = seed.PageUrl;
                        seedCmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = seed.DisplayName;
                        seedCmd.Parameters.Add("@mod", SqlDbType.NVarChar, 150).Value = seed.ModuleName;
                        seedCmd.Parameters.Add("@allow", SqlDbType.Bit).Value = seed.DefaultAllowAll;
                        seedCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void BindGlobalDefaults()
        {
            var table = new DataTable();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT PageUrl, DisplayName, ModuleName, AllowAllUsers FROM dbo.System_Default_Access ORDER BY ModuleName, DisplayName;",
                conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }

            gvGlobalDefaults.DataSource = table;
            gvGlobalDefaults.DataBind();
        }

        protected void btnSaveGlobalDefaults_Click(object sender, EventArgs e)
        {
            string actor = Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "Admin");
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                foreach (GridViewRow row in gvGlobalDefaults.Rows)
                {
                    var hdn = row.FindControl("hdnDefaultPageUrl") as HiddenField;
                    var chk = row.FindControl("chkAllowAllUsers") as CheckBox;
                    if (hdn == null || chk == null || string.IsNullOrWhiteSpace(hdn.Value)) continue;

                    using (var cmd = new SqlCommand(@"
                        UPDATE dbo.System_Default_Access
                        SET AllowAllUsers = @allow, UpdatedBy = @by, UpdatedUtc = SYSUTCDATETIME()
                        WHERE PageUrl = @url;", conn))
                    {
                        cmd.Parameters.Add("@allow", SqlDbType.Bit).Value = chk.Checked;
                        cmd.Parameters.Add("@by", SqlDbType.NVarChar, 100).Value = actor;
                        cmd.Parameters.Add("@url", SqlDbType.NVarChar, 200).Value = hdn.Value;
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            AccessControlService.InvalidateGlobalDefaultsCache();
            PermissionManager.LogUserActivity(actor, "UpdatedGlobalViewAccess", "Updated all-users default view settings", "/Manage_User_Access.aspx");
            ShowAlert("All-users default view settings saved successfully.", true);
            BindGlobalDefaults();
        }

        protected void btnSearchUser_Click(object sender, EventArgs e)
        {
            pnlAlert.Visible = false;
            BindUsersDropdown((txtUserSearch.Text ?? string.Empty).Trim());
        }

        private void BindUsersDropdown(string filter)
        {
            var table = new DataTable();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 500
                    NIC_Number,
                    ISNULL(NULLIF(LTRIM(RTRIM(Login_ID)), ''), NIC_Number) AS LoginDisplay,
                    ISNULL(NULLIF(LTRIM(RTRIM(Name_with_Initials)), ''), NIC_Number) AS NameDisplay
                FROM dbo.Member_Sign_Up
                WHERE U_Status = 'Active'
                  AND (@q IS NULL OR Login_ID LIKE '%' + @q + '%' OR NIC_Number LIKE '%' + @q + '%' OR Name_with_Initials LIKE '%' + @q + '%' OR NAVY_Official_Number LIKE '%' + @q + '%' OR SLCG_Official_Number LIKE '%' + @q + '%' OR email LIKE '%' + @q + '%')
                ORDER BY NameDisplay;", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@q", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(filter) ? (object)DBNull.Value : filter;
                adapter.Fill(table);
            }

            ddlUsers.Items.Clear();
            ddlUsers.Items.Add(new ListItem("-- Select an Active User --", ""));
            foreach (DataRow row in table.Rows)
            {
                string nic = Convert.ToString(row["NIC_Number"]).Trim();
                string login = Convert.ToString(row["LoginDisplay"]).Trim();
                string name = Convert.ToString(row["NameDisplay"]).Trim();
                ddlUsers.Items.Add(new ListItem(name + " (" + login + " / " + nic + ")", nic));
            }

            pnlSelectedUserInfo.Visible = false;
            pnlUserSystems.Visible = false;
        }

        protected void ddlUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlAlert.Visible = false;
            LoadSelectedUserAccess();
        }

        private void LoadSelectedUserAccess()
        {
            LoadSelectedUserAccess(ddlUsers.SelectedValue);
        }

        private void LoadSelectedUserAccess(string rawNic)
        {
            string selectedNic = (rawNic ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(selectedNic))
            {
                pnlSelectedUserInfo.Visible = false;
                pnlUserSystems.Visible = false;
                return;
            }

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var userCmd = new SqlCommand(
                    "SELECT TOP 1 Name_with_Initials, Login_ID, LTRIM(RTRIM(NIC_Number)) AS NIC_Number, ISNULL(SLCG_Appoinment, '') AS Appointment FROM dbo.Member_Sign_Up WHERE LTRIM(RTRIM(NIC_Number)) = @nic;",
                    conn))
                {
                    userCmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                    using (var rdr = userCmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (!rdr.Read())
                        {
                            pnlSelectedUserInfo.Visible = false;
                            pnlUserSystems.Visible = false;
                            return;
                        }
                        lblSelUserName.Text = Convert.ToString(rdr["Name_with_Initials"]);
                        lblSelUserLogin.Text = Convert.ToString(rdr["Login_ID"]);
                        lblSelUserNic.Text = Convert.ToString(rdr["NIC_Number"]);
                        lblSelUserStation.Text = Convert.ToString(rdr["Appointment"]);
                    }
                }

                var grants = new Dictionary<string, Tuple<bool, bool>>(StringComparer.OrdinalIgnoreCase);
                using (var permCmd = new SqlCommand(
                    "SELECT PageUrl, AllowAccess, AllowActions FROM dbo.UserPagePermissions WHERE NIC_Number = @nic;",
                    conn))
                {
                    permCmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                    using (var rdr = permCmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string url = Convert.ToString(rdr["PageUrl"]);
                            bool allowAccess = !rdr.IsDBNull(1) && Convert.ToBoolean(rdr["AllowAccess"]);
                            bool allowActions = !rdr.IsDBNull(2) && Convert.ToBoolean(rdr["AllowActions"]);
                            if (!string.IsNullOrWhiteSpace(url))
                                grants[url.Trim()] = Tuple.Create(allowAccess, allowActions);
                        }
                    }
                }

                var catalog = GetSystemCatalog();
                foreach (var item in catalog)
                {
                    Tuple<bool, bool> grant;
                    if (grants.TryGetValue(item.PageUrl, out grant))
                    {
                        item.AllowAccess = grant.Item1;
                        item.AllowActions = grant.Item2;
                    }
                }

                var groups = catalog
                    .GroupBy(c => c.SystemName)
                    .Select(g => new SystemGroupItem
                    {
                        SystemName = g.Key,
                        OptionCountLabel = g.Count() + " options",
                        Options = g.ToList()
                    })
                    .ToList();

                pnlSelectedUserInfo.Visible = true;
                pnlUserSystems.Visible = true;
                rptSystems.DataSource = groups;
                rptSystems.DataBind();
            }
        }

        protected void rptSystems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var group = e.Item.DataItem as SystemGroupItem;
            var grid = e.Item.FindControl("gvSystemOptions") as GridView;
            if (group != null && grid != null)
            {
                grid.DataSource = group.Options;
                grid.DataBind();
            }
        }

        protected void btnSetDefaultUser_Click(object sender, EventArgs e)
        {
            string selectedNic = ddlUsers.SelectedValue;
            if (string.IsNullOrWhiteSpace(selectedNic))
            {
                ShowAlert("Please select a user first.", false);
                return;
            }

            if (PermissionManager.IsProtectedSuperAdminNic(selectedNic))
            {
                ShowAlert("Protected Super Admin accounts cannot be downgraded to a normal user.", false);
                return;
            }

            string actor = Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "Admin");

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        string loginId = null;
                        using (var getLogin = new SqlCommand("SELECT TOP 1 Login_ID FROM dbo.Member_Sign_Up WHERE NIC_Number = @nic;", conn, tx))
                        {
                            getLogin.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                            loginId = Convert.ToString(getLogin.ExecuteScalar());
                        }

                        using (var utCmd = new SqlCommand(
                            "UPDATE dbo.Member_Sign_Up SET User_type = 'User' WHERE NIC_Number = @nic;", conn, tx))
                        {
                            utCmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                            utCmd.ExecuteNonQuery();
                        }

                        using (var permCmd = new SqlCommand(
                            "DELETE FROM dbo.UserPagePermissions WHERE NIC_Number = @nic;", conn, tx))
                        {
                            permCmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                            permCmd.ExecuteNonQuery();
                        }

                        if (!string.IsNullOrWhiteSpace(loginId))
                        {
                            using (var roleCmd = new SqlCommand(
                                "IF OBJECT_ID('dbo.UserRoles', 'U') IS NOT NULL UPDATE dbo.UserRoles SET IsActive = 0, ModifiedBy = @by, ModifiedDate = GETDATE() WHERE LoginID = @login AND IsActive = 1;", conn, tx))
                            {
                                roleCmd.Parameters.Add("@by", SqlDbType.NVarChar, 100).Value = actor;
                                roleCmd.Parameters.Add("@login", SqlDbType.NVarChar, 100).Value = loginId;
                                roleCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        ShowAlert("Unable to reset user to default normal access. Please try again.", false);
                        return;
                    }
                }
            }

            if (string.Equals(selectedNic, Convert.ToString(Session["NIC_Number"]), StringComparison.OrdinalIgnoreCase))
            {
                Session.Remove("SLCG_RbacSnapshot");
                if (Context != null) Context.Items.Remove("SLCG_RbacSnapshot");
            }

            PermissionManager.LogUserActivity(actor, "ResetToDefaultUser", "Reset user to normal user with default view access only: " + selectedNic, "/Manage_User_Access.aspx");
            ShowAlert(Server.HtmlEncode(lblSelUserName.Text) + " is now configured as a normal user with default access only.", true);
            LoadSelectedUserAccess();
        }

        protected void btnSaveUserAccess_Click(object sender, EventArgs e)
        {
            string selectedNic = ddlUsers.SelectedValue;
            if (string.IsNullOrWhiteSpace(selectedNic))
            {
                ShowAlert("Please select a user first.", false);
                return;
            }

            string actor = Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "Admin");

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    bool hasFullAdminGrant = false;
                    try
                    {
                        foreach (RepeaterItem sysItem in rptSystems.Items)
                        {
                            var grid = sysItem.FindControl("gvSystemOptions") as GridView;
                            if (grid == null) continue;

                            foreach (GridViewRow row in grid.Rows)
                            {
                                var hdn = row.FindControl("hdnOptionUrl") as HiddenField;
                                var chkAccess = row.FindControl("chkAllowAccess") as CheckBox;
                                var chkActions = row.FindControl("chkAllowActions") as CheckBox;
                                if (hdn == null || chkAccess == null || chkActions == null || string.IsNullOrWhiteSpace(hdn.Value))
                                    continue;

                                bool allowAccess = chkAccess.Checked;
                                bool allowActions = allowAccess && chkActions.Checked;

                                if (string.Equals(hdn.Value, "/Permission_Management.aspx", StringComparison.OrdinalIgnoreCase) &&
                                    allowAccess && allowActions)
                                {
                                    hasFullAdminGrant = true;
                                }

                                using (var cmd = new SqlCommand(@"
                                    IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
                                        INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
                                        VALUES (@nic, @url, @a, @b, @by, GETDATE())
                                    ELSE
                                        UPDATE dbo.UserPagePermissions
                                        SET AllowAccess = @a, AllowActions = @b, ModifiedBy = @by, ModifiedDate = GETDATE()
                                        WHERE NIC_Number = @nic AND PageUrl = @url;", conn, tx))
                                {
                                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                                    cmd.Parameters.Add("@url", SqlDbType.NVarChar, 250).Value = hdn.Value;
                                    cmd.Parameters.Add("@a", SqlDbType.Bit).Value = allowAccess;
                                    cmd.Parameters.Add("@b", SqlDbType.Bit).Value = allowActions;
                                    cmd.Parameters.Add("@by", SqlDbType.NVarChar, 100).Value = actor;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        if (!PermissionManager.IsProtectedSuperAdminNic(selectedNic))
                        {
                            using (var utCmd = new SqlCommand(
                                "UPDATE dbo.Member_Sign_Up SET User_type = @ut WHERE NIC_Number = @nic;", conn, tx))
                            {
                                utCmd.Parameters.Add("@ut", SqlDbType.NVarChar, 50).Value = hasFullAdminGrant ? "Admin" : "User";
                                utCmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = selectedNic;
                                utCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        ShowAlert("Unable to save user access settings. Please try again.", false);
                        return;
                    }
                }
            }

            if (string.Equals(selectedNic, Convert.ToString(Session["NIC_Number"]), StringComparison.OrdinalIgnoreCase))
            {
                Session.Remove("SLCG_RbacSnapshot");
                if (Context != null) Context.Items.Remove("SLCG_RbacSnapshot");
            }

            PermissionManager.LogUserActivity(actor, "UpdatedUserAccess", "Updated system & admin access for " + selectedNic, "/Manage_User_Access.aspx");
            ShowAlert("Access permissions saved successfully for " + Server.HtmlEncode(lblSelUserName.Text) + ".", true);
            LoadSelectedUserAccess();
        }

        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = isSuccess
                ? "alert alert-success alert-dismissible fade show mb-4 shadow-sm"
                : "alert alert-danger alert-dismissible fade show mb-4 shadow-sm";
            lblAlertMessage.Text = message;
        }
    }
}
