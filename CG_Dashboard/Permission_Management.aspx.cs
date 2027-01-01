using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

namespace CG_Dashboard
{
    public partial class Permission_Management : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private static readonly object _initLock = new object();
        private static bool _schemaAndSeedInitialized;

        // Existing department mapping based exactly on Site1.Master navigation structure
        private static readonly Dictionary<string, string> PageDepartmentMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // User Profile & Account
            { "PersonalProfile.aspx", "User Account & Profile" },

            // User Activation & Permissions
            { "Member_Management.aspx", "User & Access Management" },
            { "Permission_Management.aspx", "User & Access Management" },
            { "Manage_User_Access.aspx", "User & Access Management" },
            { "Stock_Authorization_Management.aspx", "User & Access Management" },
            { "Stock_Authorization_Dashboard.aspx", "User & Access Management" },

            // Core / Dashboard
            { "Home.aspx", "Core & Dashboard" },

            // Bar Management System (Officers' Bar)
            { "Officers_Bar_Quick_Access.aspx", "Bar Management System" },
            { "Bar_POS_Sales.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Item_Management.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Purchase_Management.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Purchase_Approval.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Settlement_Recovery.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Reports.aspx?bar=Officers", "Bar Management System" },
            { "Officer_Bar_Stock_Authorization.aspx", "Bar Management System" },

            // Bill Management System
            { "Bill_Management_Quick_Access.aspx", "Bill Management System" },
            { "Bill_Register.aspx", "Bill Management System" },
            { "Bill_Payment.aspx", "Bill Management System" },
            { "Bill_Approval.aspx", "Bill Management System" },
            { "Bill_Analysis_Dashboard.aspx", "Bill Management System" },
            { "Bill_Reports.aspx", "Bill Management System" },
            { "Bill_Search.aspx", "Bill Management System" },
            { "Bill_Officer_Setup.aspx", "Bill Management System" },

            // Kit Management System
            { "Kit_Management_Quick_Access.aspx", "Kit Management System" },
            { "Kit_Register.aspx", "Kit Management System" },
            { "Kit_Oncharge.aspx", "Kit Management System" },
            { "Kit_Issue.aspx", "Kit Management System" },
            { "Kit_Loss_Damage.aspx", "Kit Management System" },
            { "Kit_Dashboard.aspx", "Kit Management System" },
            { "Kit_Reports.aspx", "Kit Management System" },
            { "Kit_Adjust_Stock.aspx", "Kit Management System" },
            { "Kit_Void_Transaction", "Kit Management System" },

            // SLCG Generals / Signal / Memos Admin
            { "CoastGuardGenerals_View.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "DailySignals_View.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "SLCGO_View.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "Memorandums_View.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "FormsAndDocuments_View.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "MinutesOfMeeting_View.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "CoastGuardGenerals_Upload.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "DailySignals_Upload.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "SLCGO_Upload.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "Memorandums_Upload.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "FormsAndDocuments_Upload.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "MinutesOfMeeting_Upload.aspx", "SLCG Generals / Signal / Memos Admin" },
            { "CoastGuardGenerals_Delete", "SLCG Generals / Signal / Memos Admin" },
            { "DailySignals_Delete", "SLCG Generals / Signal / Memos Admin" },
            { "SLCGO_Delete", "SLCG Generals / Signal / Memos Admin" },
            { "Memorandums_Delete", "SLCG Generals / Signal / Memos Admin" },
            { "FormsAndDocuments_Delete", "SLCG Generals / Signal / Memos Admin" },
            { "MinutesOfMeeting_Delete", "SLCG Generals / Signal / Memos Admin" },
            { "HolidayBungalow_Admin", "SLCG Generals / Signal / Memos Admin" },
            { "Asset_Management_Registry.aspx", "Asset Management Registry" },
            { "Asset_Total_View", "Asset Management Registry" },
            { "Analysis_Dashboard_Quick_Access.aspx", "Analysis & Dashboard" },
            { "Cadre_Details.aspx", "Analysis & Dashboard" }
        };

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (hdnRoleDeletePassword != null)
                hdnRoleDeletePassword.Value = string.Empty;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                EnsureInitializedOnce();
                BindClassificationPages();
                BindAssignModules();
                BindBuilderModules();
                BindExistingRoles();
                BindBuilderFunctionalities(null);
                pnlSelectedUser.Visible = false;

                string qLogin = (Request.QueryString["login"] ?? "").Trim();
                string qNic = (Request.QueryString["nic"] ?? "").Trim();
                if (string.Equals(Request.QueryString["tab"], "roles", StringComparison.OrdinalIgnoreCase))
                {
                    btnTabRoleBuilder_Click(null, EventArgs.Empty);
                }
                else if (!string.IsNullOrEmpty(qLogin))
                {
                    SelectUser(qLogin);
                }
                else if (!string.IsNullOrEmpty(qNic))
                {
                    string resolvedLogin = GetLoginForNic(qNic);
                    if (!string.IsNullOrEmpty(resolvedLogin))
                        SelectUser(resolvedLogin);
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(q))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Please enter search text.";
                return;
            }

            string sql = @"SELECT NIC_Number, ISNULL(Name_with_Initials,'') AS Name_with_Initials, email, Login_ID FROM Member_Sign_Up
                           WHERE NIC_Number LIKE @q OR Login_ID LIKE @q OR email LIKE @q OR Name_with_Initials LIKE @q
                              OR NAVY_Official_Number LIKE @q OR SLCG_Official_Number LIKE @q";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvResults.DataSource = dt;
                gvResults.DataBind();
            }
        }

        protected void gvResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectUser")
            {
                var btn = e.CommandSource as Button;
                if (btn != null)
                {
                    var row = btn.NamingContainer as GridViewRow;
                    if (row != null)
                    {
                        var key = gvResults.DataKeys[row.RowIndex]?.Value as string;
                        if (!string.IsNullOrEmpty(key)) SelectUser(key);
                    }
                }
            }
        }

        private void SelectUser(string login)
        {
            string sql = "SELECT NIC_Number, Name_with_Initials, Login_ID, email, U_Status, User_type, NAVY_Official_Number, SLCG_Official_Number, SLCG_Appoinment FROM Member_Sign_Up WHERE Login_ID = @login";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        string nic = Convert.ToString(rdr["NIC_Number"]);
                        string status = Convert.ToString(rdr["U_Status"]);
                        string navyNo = Convert.ToString(rdr["NAVY_Official_Number"]);
                        string slcgNo = Convert.ToString(rdr["SLCG_Official_Number"]);
                        string appt = Convert.ToString(rdr["SLCG_Appoinment"]);
                        string baseName = "-";
                        string stationName = "-";

                        try
                        {
                            var hrms = BarDatabaseHelper.GetHrmsConnectionString(3);
                            if (!string.IsNullOrWhiteSpace(hrms))
                            {
                                using (var hConn = new SqlConnection(hrms))
                                using (var hCmd = new SqlCommand("SELECT TOP 1 BASE, Station FROM dbo.SLCG_Person WHERE NATIONAL_ID = @nic", hConn))
                                {
                                    hCmd.CommandTimeout = 5;
                                    hCmd.Parameters.AddWithValue("@nic", nic);
                                    hConn.Open();
                                    using (var hRdr = hCmd.ExecuteReader())
                                    {
                                        if (hRdr.Read())
                                        {
                                            if (!string.IsNullOrWhiteSpace(Convert.ToString(hRdr["BASE"]))) baseName = Convert.ToString(hRdr["BASE"]);
                                            if (!string.IsNullOrWhiteSpace(Convert.ToString(hRdr["Station"]))) stationName = Convert.ToString(hRdr["Station"]);
                                        }
                                    }
                                }
                            }
                        }
                        catch { }

                        string badgeClass = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? "bg-success text-white" : "bg-warning text-dark";
                        string officialDisplay = string.IsNullOrWhiteSpace(navyNo) ? (string.IsNullOrWhiteSpace(slcgNo) ? "-" : slcgNo)
                            : (string.IsNullOrWhiteSpace(slcgNo) ? navyNo : $"{navyNo} (SLCG: {slcgNo})");

                        lblSelectedInfo.Text =
                            $"<div class='row'>" +
                            $"<div class='col-md-4 mb-1'><b>Name:</b> {Server.HtmlEncode(Convert.ToString(rdr["Name_with_Initials"]))}</div>" +
                            $"<div class='col-md-4 mb-1'><b>NIC:</b> {Server.HtmlEncode(nic)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Official No.:</b> {Server.HtmlEncode(officialDisplay)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Base / Station:</b> {Server.HtmlEncode(baseName)} / {Server.HtmlEncode(stationName)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Appointment:</b> {Server.HtmlEncode(string.IsNullOrWhiteSpace(appt) ? "-" : appt)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Login ID:</b> {Server.HtmlEncode(login)} &nbsp;|&nbsp; <b>Status:</b> <span class='badge {badgeClass} px-2 py-1'>{Server.HtmlEncode(status)}</span></div>" +
                            $"</div>";
                        pnlSelectedUser.Visible = true;
                        ViewState["SelectedLogin"] = login;
                        ViewState["SelectedNic"] = Convert.ToString(rdr["NIC_Number"]);
                        bool isPending = string.Equals((status ?? "").Trim(), "Pending", StringComparison.OrdinalIgnoreCase);
                        pnlPendingApprovalBox.Visible = isPending || string.Equals(Request.QueryString["approve"], "1", StringComparison.OrdinalIgnoreCase);
                        btnApplyRoleOnly.Visible = !pnlPendingApprovalBox.Visible;
                        var activeRolesByModule = GetUserActiveRolesByModule(login);
                        foreach (var spec in GetAssignModuleSpecs())
                        {
                            if (spec.ModuleCheckBox != null)
                                spec.ModuleCheckBox.Checked = activeRolesByModule.ContainsKey(spec.ModuleName);
                        }
                        if (chkModDefaultUser != null)
                        {
                            chkModDefaultUser.Checked = !IsDefaultUserExplicitlyRevoked(Convert.ToString(rdr["NIC_Number"]));
                        }
                        BindAssignRoles(activeRolesByModule);
                        BindBarLocations(nic, true);
                        LoadAssignedRolesBadge(login);
                        LoadDepartmentWisePermissions(login);
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "User not found.";
                    }
                }
            }
        }

        protected void btnTabUserAccess_Click(object sender, EventArgs e)
        {
            pnlUserAccessTab.Visible = true;
            pnlRoleBuilderTab.Visible = false;
            btnTabUserAccess.CssClass = "btn btn-primary font-weight-bold";
            btnTabRoleBuilder.CssClass = "btn btn-outline-primary font-weight-bold";
            lblMessage.Text = "";
        }

        protected void btnTabRoleBuilder_Click(object sender, EventArgs e)
        {
            pnlUserAccessTab.Visible = false;
            pnlRoleBuilderTab.Visible = true;
            btnTabUserAccess.CssClass = "btn btn-outline-primary font-weight-bold";
            btnTabRoleBuilder.CssClass = "btn btn-primary font-weight-bold";
            lblMessage.Text = "";
            BindExistingRoles();
            if (gvBuilderFunctionalities.Rows.Count == 0)
            {
                BindBuilderFunctionalities(null);
            }
        }

        private void EnsureInitializedOnce()
        {
            if (_schemaAndSeedInitialized) return;
            lock (_initLock)
            {
                if (_schemaAndSeedInitialized) return;
                EnsureRoleBuilderSchema();
                SeedDefaultModuleRoles();
                RegisterAllPagesFromFileSystem();
                _schemaAndSeedInitialized = true;
            }
        }

        private void EnsureRoleBuilderSchema()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = @"
IF COL_LENGTH('dbo.Roles', 'ModuleName') IS NULL
    ALTER TABLE dbo.Roles ADD ModuleName NVARCHAR(150) NULL;
IF COL_LENGTH('dbo.Roles', 'Description') IS NULL
    ALTER TABLE dbo.Roles ADD Description NVARCHAR(300) NULL;
IF COL_LENGTH('dbo.Roles', 'IsAdminRole') IS NULL
    ALTER TABLE dbo.Roles ADD IsAdminRole BIT NOT NULL DEFAULT 0;

DECLARE @uqRoleName NVARCHAR(200);
SELECT TOP 1 @uqRoleName = kc.name
FROM sys.key_constraints kc
INNER JOIN sys.index_columns ic ON kc.parent_object_id = ic.object_id AND kc.unique_index_id = ic.index_id
INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE kc.parent_object_id = OBJECT_ID('dbo.Roles')
  AND kc.type = 'UQ'
GROUP BY kc.name
HAVING COUNT(*) = 1 AND MAX(c.name) = 'RoleName';

IF @uqRoleName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE dbo.Roles DROP CONSTRAINT [' + @uqRoleName + ']');
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Roles') AND name = 'UQ_Roles_RoleName_ModuleName')
BEGIN
    CREATE UNIQUE INDEX UQ_Roles_RoleName_ModuleName ON dbo.Roles (RoleName, ModuleName);
END;

IF OBJECT_ID('dbo.ModuleRoleFunctionalities', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ModuleRoleFunctionalities
    (
        RoleFuncID INT IDENTITY(1,1) PRIMARY KEY,
        RoleID INT NOT NULL,
        PageUrl NVARCHAR(300) NOT NULL,
        PageName NVARCHAR(200) NOT NULL,
        AllowAccess BIT NOT NULL DEFAULT 1,
        AllowActions BIT NOT NULL DEFAULT 0
    );
END;
IF OBJECT_ID('dbo.UserBarLocations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserBarLocations
    (
        UserBarLocationID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number NVARCHAR(30) NOT NULL,
        LocationID INT NOT NULL,
        StationName NVARCHAR(150) NOT NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END";
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private List<PageItem> GetModuleFunctionalities(string moduleName)
        {
            var list = new List<PageItem>();
            if (string.Equals(moduleName, "Bar Management System", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Speed Access Hub", PageUrl = "/Officers_Bar_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Daily POS Sale", PageUrl = "/Bar_POS_Sales.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Quick Item Search & Product / Stock", PageUrl = "/Bar_Item_Management.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Purchases & Invoices (Oncharge & Stock Adjustment)", PageUrl = "/Bar_Purchase_Management.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Monthly Bills & Recovery (Cash Payment)", PageUrl = "/Bar_Settlement_Recovery.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Report & Analysis (incl. Individual Consumption)", PageUrl = "/Bar_Reports.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Admin User (Mess Sub Amount & Monthly Recovery Sale)", PageUrl = "/Bar_Admin_User", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Void Facility (POS / Oncharge / Recovery)", PageUrl = "/Bar_Void_Facility", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Bill Management System", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Bill Speed Access Hub", PageUrl = "/Bill_Management_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Register Bill", PageUrl = "/Bill_Register.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Bill Payment", PageUrl = "/Bill_Payment.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Grant Bill Approval", PageUrl = "/Bill_Approval.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Analysis / Dashboard", PageUrl = "/Bill_Analysis_Dashboard.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Reports", PageUrl = "/Bill_Reports.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Search Bill", PageUrl = "/Bill_Search.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Set Bill Approval Authority", PageUrl = "/Bill_Officer_Setup.aspx", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Kit Management System", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Kit Speed Access Hub", PageUrl = "/Kit_Management_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Register Kit Item", PageUrl = "/Kit_Register.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Oncharge Item", PageUrl = "/Kit_Oncharge.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Issue Kit Items", PageUrl = "/Kit_Issue.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Loss & Damage", PageUrl = "/Kit_Loss_Damage.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Kit Dashboard", PageUrl = "/Kit_Dashboard.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Kit Reports", PageUrl = "/Kit_Reports.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Adjust Quantity", PageUrl = "/Kit_Adjust_Stock.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Void Kit Transactions", PageUrl = "/Kit_Void_Transaction", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "User & Access Management", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Member Management (User Registration Requests)", PageUrl = "/Member_Management.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Permission & Role Management", PageUrl = "/Permission_Management.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Manage User Access", PageUrl = "/Manage_User_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Password Management", PageUrl = "/Password_Management.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "User Activity Log", PageUrl = "/User_Activity_Log.aspx", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Admin - Coast Guard General", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Coast Guard Generals (Upload & View)", PageUrl = "/CoastGuardGenerals_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Coast Guard Generals (Delete Facility)", PageUrl = "/CoastGuardGenerals_Delete", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Admin - Daily Signals", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Daily Signals (Upload & View)", PageUrl = "/DailySignals_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Daily Signals (Delete Facility)", PageUrl = "/DailySignals_Delete", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "SLCG Generals / Signal / Memos Admin", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Coast Guard Generals (View Only)", PageUrl = "/CoastGuardGenerals_View.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Daily Signals (View Only)", PageUrl = "/DailySignals_View.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "SLCGO (View Only)", PageUrl = "/SLCGO_View.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Memorandums / Letters & Standing Orders (View Only)", PageUrl = "/Memorandums_View.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Forms and Other Documents (View Only)", PageUrl = "/FormsAndDocuments_View.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Minutes of the Meeting (View Only)", PageUrl = "/MinutesOfMeeting_View.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Coast Guard Generals (Upload & View)", PageUrl = "/CoastGuardGenerals_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Coast Guard Generals (Delete Facility)", PageUrl = "/CoastGuardGenerals_Delete", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Daily Signals (Upload & View)", PageUrl = "/DailySignals_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Daily Signals (Delete Facility)", PageUrl = "/DailySignals_Delete", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "SLCGO (Upload & View)", PageUrl = "/SLCGO_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "SLCGO (Delete Facility)", PageUrl = "/SLCGO_Delete", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Memorandums / Letters & Standing Orders (Upload & View)", PageUrl = "/Memorandums_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Memorandums / Letters & Standing Orders (Delete Facility)", PageUrl = "/Memorandums_Delete", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Forms and Other Documents (Upload & View)", PageUrl = "/FormsAndDocuments_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Forms and Other Documents (Delete Facility)", PageUrl = "/FormsAndDocuments_Delete", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Minutes of the Meeting (Upload & View)", PageUrl = "/MinutesOfMeeting_Upload.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Minutes of the Meeting (Delete Facility)", PageUrl = "/MinutesOfMeeting_Delete", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Holiday Bungalow Availability (Mark Bookings)", PageUrl = "/HolidayBungalow_Admin", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Asset Management Registry", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Asset Management Registry (Department View & Edit)", PageUrl = "/Asset_Management_Registry.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Asset Management Registry (Director Total View - All Departments)", PageUrl = "/Asset_Total_View", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Analysis & Dashboard", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Analysis & Dashboard Hub", PageUrl = "/Analysis_Dashboard_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Cadre Details & Strength Decision Support Dashboard", PageUrl = "/Cadre_Details.aspx", DepartmentName = moduleName });
            }
            return list;
        }

        private void SeedDefaultModuleRoles()
        {
            try
            {
                var defaults = new[]
                {
                    new
                    {
                        Name = "Manager",
                        Module = "Bar Management System",
                        Desc = "Full operational control including Void facility, POS, Stock, Purchases, Recovery & Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, true),
                            Tuple.Create("/Bar_POS_Sales.aspx?bar=Officers", "Daily POS Sale (incl. Void)", true, true),
                            Tuple.Create("/Bar_Item_Management.aspx?bar=Officers", "Quick Item Search & Product/Stock", true, true),
                            Tuple.Create("/Bar_Purchase_Management.aspx?bar=Officers", "Purchases & Invoices (Oncharge / Void)", true, true),
                            Tuple.Create("/Bar_Purchase_Approval.aspx?bar=Officers", "Purchase Approval", true, true),
                            Tuple.Create("/Bar_Settlement_Recovery.aspx?bar=Officers", "Cash Payment & Monthly Bills / Recovery", true, true),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Report & Analysis (incl. Void)", true, true),
                            Tuple.Create("/Bar_Admin_User", "Admin User (Mess Sub Amount & Monthly Recovery Sale)", true, true),
                            Tuple.Create("/Bar_Void_Facility", "Void Facility (POS / Oncharge / Recovery)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Cashier",
                        Module = "Bar Management System",
                        Desc = "POS transactions, Oncharge, Item Search, Cash Payment / Recovery & View Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, false),
                            Tuple.Create("/Bar_POS_Sales.aspx?bar=Officers", "Daily POS Sale", true, true),
                            Tuple.Create("/Bar_Purchase_Management.aspx?bar=Officers", "Purchases & Invoices (Oncharge)", true, true),
                            Tuple.Create("/Bar_Item_Management.aspx?bar=Officers", "Quick Item Search & Product/Stock", true, true),
                            Tuple.Create("/Bar_Settlement_Recovery.aspx?bar=Officers", "Cash Payment & Monthly Bills / Recovery", true, true),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Report & Analysis (View Only)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Admin",
                        Module = "Bar Management System",
                        Desc = "All privileges across Bar Management System",
                        IsAdmin = true,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, true),
                            Tuple.Create("/Bar_POS_Sales.aspx?bar=Officers", "Daily POS Sale", true, true),
                            Tuple.Create("/Bar_Item_Management.aspx?bar=Officers", "Quick Item Search & Product/Stock", true, true),
                            Tuple.Create("/Bar_Purchase_Management.aspx?bar=Officers", "Purchases & Invoices (Oncharge / Stock Adj.)", true, true),
                            Tuple.Create("/Bar_Purchase_Approval.aspx?bar=Officers", "Purchase Approval", true, true),
                            Tuple.Create("/Bar_Settlement_Recovery.aspx?bar=Officers", "Cash Payment & Monthly Bills / Recovery", true, true),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Report & Analysis", true, true),
                            Tuple.Create("/Bar_Admin_User", "Admin User (Mess Sub Amount & Monthly Recovery Sale)", true, true),
                            Tuple.Create("/Bar_Void_Facility", "Void Facility (POS / Oncharge / Recovery)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Viewer",
                        Module = "Bar Management System",
                        Desc = "Individual Bar Member — view own account via Individual Consumption only",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, false),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Individual Consumption (View Own Account)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Bill Admin",
                        Module = "Bill Management System",
                        Desc = "Full access across Bill Registration, Payments, Approval, Analysis, Reports & Officer Authority Setup",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, true),
                            Tuple.Create("/Bill_Register.aspx", "Register Bill", true, true),
                            Tuple.Create("/Bill_Payment.aspx", "Bill Payment", true, true),
                            Tuple.Create("/Bill_Approval.aspx", "Grant Bill Approval", true, true),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, true),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, true),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, true),
                            Tuple.Create("/Bill_Officer_Setup.aspx", "Set Bill Approval Authority", true, true)
                        }
                    },
                    new
                    {
                        Name = "Bill Operator",
                        Module = "Bill Management System",
                        Desc = "Register bills, record bill payments, and view Bill Analysis & Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, false),
                            Tuple.Create("/Bill_Register.aspx", "Register Bill", true, true),
                            Tuple.Create("/Bill_Payment.aspx", "Bill Payment", true, true),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, false),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, false),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, false)
                        }
                    },
                    new
                    {
                        Name = "Bill Approver",
                        Module = "Bill Management System",
                        Desc = "Review submitted bill payments, grant or reject bill approvals, and view Analysis & Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, false),
                            Tuple.Create("/Bill_Approval.aspx", "Grant Bill Approval", true, true),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, false),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, false),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, false)
                        }
                    },
                    new
                    {
                        Name = "Bill Viewer",
                        Module = "Bill Management System",
                        Desc = "Read-only access to Bill Analysis / Dashboard and Bill Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, false),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, false),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, false),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, false)
                        }
                    },
                    new
                    {
                        Name = "Kit Admin",
                        Module = "Kit Management System",
                        Desc = "Full access to Kit Speed Access Hub, Register Kit Item & Oncharge Item",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, true),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, true),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, true),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, true),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, true),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true),
                            Tuple.Create("/Kit_Adjust_Stock.aspx", "Adjust Quantity", true, true),
                            Tuple.Create("/Kit_Void_Transaction", "Void Kit Transactions", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Manager",
                        Module = "Kit Management System",
                        Desc = "Manage Kit operations, void transactions, and view all details, dashboard & reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, true),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, true),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, true),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, true),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, true),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true),
                            Tuple.Create("/Kit_Adjust_Stock.aspx", "Adjust Quantity", true, true),
                            Tuple.Create("/Kit_Void_Transaction", "Void Kit Transactions", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Stores Teller",
                        Module = "Kit Management System",
                        Desc = "Handle kit transactions (register, oncharge, issue, loss & damage), view dashboard & obtain reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, false),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, true),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, true),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, true),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, true),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Officer",
                        Module = "Kit Management System",
                        Desc = "View all kit details, real-time stock, reports & decision support dashboard",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, false),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, false),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, false),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, false),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, false),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Operator",
                        Module = "Kit Management System",
                        Desc = "Register kit items and process kit oncharge entries",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, false),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, true),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, true),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, true),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, true),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true),
                            Tuple.Create("/Kit_Adjust_Stock.aspx", "Adjust Quantity", true, true),
                            Tuple.Create("/Kit_Void_Transaction", "Void Kit Transactions", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Manager",
                        Module = "Kit Management System",
                        Desc = "Manage Kit operations, void transactions, and view all details, dashboard & reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, true),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, true),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, true),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, true),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, true),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true),
                            Tuple.Create("/Kit_Adjust_Stock.aspx", "Adjust Quantity", true, true),
                            Tuple.Create("/Kit_Void_Transaction", "Void Kit Transactions", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Stores Teller",
                        Module = "Kit Management System",
                        Desc = "Handle kit transactions (register, oncharge, issue, loss & damage), view dashboard & obtain reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, false),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, true),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, true),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, true),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, true),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Officer",
                        Module = "Kit Management System",
                        Desc = "View all kit details, real-time stock, reports & decision support dashboard",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, false),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, false),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, false),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, false),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, false),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, true)
                        }
                    },
                    new
                    {
                        Name = "Kit Viewer",
                        Module = "Kit Management System",
                        Desc = "Read-only access to Kit Management pages",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Kit_Management_Quick_Access.aspx", "Kit Speed Access Hub", true, false),
                            Tuple.Create("/Kit_Register.aspx", "Register Kit Item", true, false),
                            Tuple.Create("/Kit_Oncharge.aspx", "Oncharge Item", true, false),
                            Tuple.Create("/Kit_Issue.aspx", "Issue Kit Items", true, false),
                            Tuple.Create("/Kit_Loss_Damage.aspx", "Loss & Damage", true, false),
                            Tuple.Create("/Kit_Dashboard.aspx", "Kit Dashboard", true, false),
                            Tuple.Create("/Kit_Reports.aspx", "Kit Reports", true, false)
                        }
                    },
                    new
                    {
                        Name = "System Administrator",
                        Module = "User & Access Management",
                        Desc = "Full system administration across Member Management, Permissions, Passwords & Activity Logs",
                        IsAdmin = true,
                        Funcs = new[]
                        {
                            Tuple.Create("/Member_Management.aspx", "Member Management (User Registration Requests)", true, true),
                            Tuple.Create("/Permission_Management.aspx", "Permission & Role Management", true, true),
                            Tuple.Create("/Manage_User_Access.aspx", "Manage User Access", true, true),
                            Tuple.Create("/Password_Management.aspx", "Password Management", true, true),
                            Tuple.Create("/User_Activity_Log.aspx", "User Activity Log", true, true)
                        }
                    },
                    new
                    {
                        Name = "Generals & Signals Admin",
                        Module = "SLCG Generals / Signal / Memos Admin",
                        Desc = "Upload, view, and delete Coast Guard Generals and Daily Signals PDFs",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/CoastGuardGenerals_Upload.aspx", "Coast Guard Generals (Upload & View)", true, true),
                            Tuple.Create("/CoastGuardGenerals_Delete", "Coast Guard Generals (Delete Facility)", true, true),
                            Tuple.Create("/DailySignals_Upload.aspx", "Daily Signals (Upload & View)", true, true),
                            Tuple.Create("/DailySignals_Delete", "Daily Signals (Delete Facility)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Generals & Signals Editor",
                        Module = "SLCG Generals / Signal / Memos Admin",
                        Desc = "Upload and view Coast Guard Generals and Daily Signals PDFs (no delete)",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/CoastGuardGenerals_Upload.aspx", "Coast Guard Generals (Upload & View)", true, true),
                            Tuple.Create("/DailySignals_Upload.aspx", "Daily Signals (Upload & View)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Viewer",
                        Module = "SLCG Generals / Signal / Memos Admin",
                        Desc = "View-only access to Coast Guard Generals, Daily Signals, SLCGO, Memorandums, Forms & Documents, and Minutes of the Meeting (no upload or delete)",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/CoastGuardGenerals_View.aspx", "Coast Guard Generals (View Only)", true, false),
                            Tuple.Create("/DailySignals_View.aspx", "Daily Signals (View Only)", true, false),
                            Tuple.Create("/SLCGO_View.aspx", "SLCGO (View Only)", true, false),
                            Tuple.Create("/Memorandums_View.aspx", "Memorandums / Letters & Standing Orders (View Only)", true, false),
                            Tuple.Create("/FormsAndDocuments_View.aspx", "Forms and Other Documents (View Only)", true, false),
                            Tuple.Create("/MinutesOfMeeting_View.aspx", "Minutes of the Meeting (View Only)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Writ Office Staff",
                        Module = "SLCG Generals / Signal / Memos Admin",
                        Desc = "Upload and view SLCGO, Memorandums/Letters & Standing Orders, Forms & Documents, Minutes of the Meeting, and mark Holiday Bungalow bookings (no delete)",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/SLCGO_Upload.aspx", "SLCGO (Upload & View)", true, true),
                            Tuple.Create("/Memorandums_Upload.aspx", "Memorandums / Letters & Standing Orders (Upload & View)", true, true),
                            Tuple.Create("/FormsAndDocuments_Upload.aspx", "Forms and Other Documents (Upload & View)", true, true),
                            Tuple.Create("/MinutesOfMeeting_Upload.aspx", "Minutes of the Meeting (Upload & View)", true, true),
                            Tuple.Create("/HolidayBungalow_Admin", "Holiday Bungalow Availability (Mark Bookings)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Coast Guard General Admin",
                        Module = "Admin - Coast Guard General",
                        Desc = "Upload, view, and delete Coast Guard Generals PDFs",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/CoastGuardGenerals_Upload.aspx", "Coast Guard Generals (Upload & View)", true, true),
                            Tuple.Create("/CoastGuardGenerals_Delete", "Coast Guard Generals (Delete Facility)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Daily Signals Admin",
                        Module = "Admin - Daily Signals",
                        Desc = "Upload, view, and delete Daily Signals PDFs",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/DailySignals_Upload.aspx", "Daily Signals (Upload & View)", true, true),
                            Tuple.Create("/DailySignals_Delete", "Daily Signals (Delete Facility)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Asset Department Editor",
                        Module = "Asset Management Registry",
                        Desc = "View, add, edit, and delete assets within assigned department(s) only",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Asset_Management_Registry.aspx", "Asset Management Registry (Department View & Edit)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Asset Department Viewer",
                        Module = "Asset Management Registry",
                        Desc = "View-only access to assigned department(s) in Asset Management Registry",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Asset_Management_Registry.aspx", "Asset Management Registry (Department View & Edit)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Asset Director (Total View)",
                        Module = "Asset Management Registry",
                        Desc = "Total read-only view across all departments in Asset Management Registry",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Asset_Management_Registry.aspx", "Asset Management Registry (Department View & Edit)", true, false),
                            Tuple.Create("/Asset_Total_View", "Asset Management Registry (Director Total View - All Departments)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Analysis & Dashboard Viewer",
                        Module = "Analysis & Dashboard",
                        Desc = "Access Analysis & Dashboard Hub and Cadre Details Decision Support Dashboard",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Analysis_Dashboard_Quick_Access.aspx", "Analysis & Dashboard Hub", true, true),
                            Tuple.Create("/Cadre_Details.aspx", "Cadre Details & Strength Decision Support Dashboard", true, true)
                        }
                    }
                };

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    foreach (var d in defaults)
                    {
                        int roleId = 0;
                        using (var find = new SqlCommand("SELECT TOP 1 RoleID FROM dbo.Roles WHERE LOWER(LTRIM(RTRIM(RoleName))) = LOWER(@name)", conn))
                        {
                            find.Parameters.AddWithValue("@name", d.Name);
                            var res = find.ExecuteScalar();
                            if (res != null && res != DBNull.Value) roleId = Convert.ToInt32(res);
                        }

                        if (roleId == 0)
                        {
                            using (var ins = new SqlCommand(
                                "INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate) OUTPUT INSERTED.RoleID VALUES (@name, @mod, @desc, @adm, 1, GETDATE())", conn))
                            {
                                ins.Parameters.AddWithValue("@name", d.Name);
                                ins.Parameters.AddWithValue("@mod", d.Module);
                                ins.Parameters.AddWithValue("@desc", d.Desc);
                                ins.Parameters.AddWithValue("@adm", d.IsAdmin);
                                roleId = Convert.ToInt32(ins.ExecuteScalar());
                            }
                        }
                        // Preserve existing role settings and custom permissions.

                        foreach (var f in d.Funcs)
                        {
                            using (var insF = new SqlCommand(
                                "IF NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities WHERE RoleID=@rid AND PageUrl=@url) INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions) VALUES (@rid, @url, @pname, @acc, @act)", conn))
                            {
                                insF.Parameters.AddWithValue("@rid", roleId);
                                insF.Parameters.AddWithValue("@url", f.Item1);
                                insF.Parameters.AddWithValue("@pname", f.Item2);
                                insF.Parameters.AddWithValue("@acc", f.Item3);
                                insF.Parameters.AddWithValue("@act", f.Item4);
                                insF.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private sealed class AssignModuleSpec
        {
            public string ModuleName;
            public string DisplayName;
            public CheckBox ModuleCheckBox;
            public Panel ConfigPanel;
            public DropDownList RoleDropDown;
            public Label DescLabel;
        }

        private AssignModuleSpec[] GetAssignModuleSpecs()
        {
            return new[]
            {
                new AssignModuleSpec
                {
                    ModuleName = "Bar Management System",
                    DisplayName = "Bar Management System",
                    ModuleCheckBox = chkModBar,
                    ConfigPanel = pnlConfigBar,
                    RoleDropDown = ddlRoleBar,
                    DescLabel = lblDescBar
                },
                new AssignModuleSpec
                {
                    ModuleName = "Bill Management System",
                    DisplayName = "Bill Management System",
                    ModuleCheckBox = chkModBill,
                    ConfigPanel = pnlConfigBill,
                    RoleDropDown = ddlRoleBill,
                    DescLabel = lblDescBill
                },
                new AssignModuleSpec
                {
                    ModuleName = "Kit Management System",
                    DisplayName = "Kit Management System",
                    ModuleCheckBox = chkModKit,
                    ConfigPanel = pnlConfigKit,
                    RoleDropDown = ddlRoleKit,
                    DescLabel = lblDescKit
                },
                new AssignModuleSpec
                {
                    ModuleName = "User & Access Management",
                    DisplayName = "Total System Administration",
                    ModuleCheckBox = chkModUserMgmt,
                    ConfigPanel = pnlConfigAdmin,
                    RoleDropDown = ddlRoleAdmin,
                    DescLabel = lblDescAdmin
                },
                new AssignModuleSpec
                {
                    ModuleName = "SLCG Generals / Signal / Memos Admin",
                    DisplayName = "SLCG Generals / Signal / Memos Admin",
                    ModuleCheckBox = chkModGeneralsAdmin,
                    ConfigPanel = pnlConfigGeneralsAdmin,
                    RoleDropDown = ddlRoleGeneralsAdmin,
                    DescLabel = lblDescGeneralsAdmin
                },
                new AssignModuleSpec
                {
                    ModuleName = "Asset Management Registry",
                    DisplayName = "Asset Management Registry",
                    ModuleCheckBox = chkModAssetRegistry,
                    ConfigPanel = pnlConfigAssetRegistry,
                    RoleDropDown = ddlRoleAssetRegistry,
                    DescLabel = lblDescAssetRegistry
                },
                new AssignModuleSpec
                {
                    ModuleName = "Analysis & Dashboard",
                    DisplayName = "Analysis & Dashboard",
                    ModuleCheckBox = chkModAnalysisDashboard,
                    ConfigPanel = pnlConfigAnalysisDashboard,
                    RoleDropDown = ddlRoleAnalysisDashboard,
                    DescLabel = lblDescAnalysisDashboard
                }
            };
        }

        private List<AssignModuleSpec> GetCheckedAssignSpecs()
        {
            return GetAssignModuleSpecs()
                .Where(s => s.ModuleCheckBox != null && s.ModuleCheckBox.Checked)
                .ToList();
        }

        private Dictionary<string, int> GetUserActiveRolesByModule(string login)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(login)) return map;

            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(@"
                    SELECT r.ModuleName, ur.RoleID
                    FROM dbo.UserRoles ur
                    INNER JOIN dbo.Roles r ON r.RoleID = ur.RoleID
                    WHERE ur.LoginID = @login AND ur.IsActive = 1 AND r.IsActive = 1 AND r.ModuleName IS NOT NULL
                    ORDER BY ur.ModifiedDate DESC, ur.CreatedDate DESC, ur.RoleID DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login.Trim());
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string mod = Convert.ToString(rdr[0]);
                            if (!string.IsNullOrWhiteSpace(mod) && !map.ContainsKey(mod))
                            {
                                map[mod] = Convert.ToInt32(rdr[1]);
                            }
                        }
                    }
                }
            }
            catch { }
            return map;
        }

        private void BindAssignModules()
        {
            foreach (var spec in GetAssignModuleSpecs())
            {
                if (spec.ModuleCheckBox != null) spec.ModuleCheckBox.Checked = false;
            }
            BindAssignRoles();
        }

        private void BindBuilderModules()
        {
            ddlBuilderModule.Items.Clear();
            ddlBuilderModule.Items.Add(new ListItem("Bar Management System", "Bar Management System"));
            ddlBuilderModule.Items.Add(new ListItem("Bill Management System", "Bill Management System"));
            ddlBuilderModule.Items.Add(new ListItem("Kit Management System", "Kit Management System"));
            ddlBuilderModule.Items.Add(new ListItem("Total System Administration", "User & Access Management"));
            ddlBuilderModule.Items.Add(new ListItem("Admin - Coast Guard General", "Admin - Coast Guard General"));
            ddlBuilderModule.Items.Add(new ListItem("Admin - Daily Signals", "Admin - Daily Signals"));
        }

        protected void ModuleSelection_CheckedChanged(object sender, EventArgs e)
        {
            BindAssignRoles();
            BindBarLocations(ViewState["SelectedNic"] as string, false);
        }

        private void BindBarLocations(string nic, bool forceReload)
        {
            if (forceReload) cblBarLocations.Items.Clear();
            bool showBar = chkModBar != null && chkModBar.Checked;
            pnlBarLocations.Visible = showBar;
            if (!showBar) return;
            if (!forceReload && cblBarLocations.Items.Count > 0) return;

            var grantedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(nic))
            {
                try
                {
                    using (var conn = new SqlConnection(connStr))
                    using (var cmd = new SqlCommand("SELECT LocationID FROM dbo.UserBarLocations WHERE NIC_Number = @nic", conn))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic.Trim());
                        conn.Open();
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read()) grantedIds.Add(Convert.ToString(rdr[0]));
                        }
                    }
                }
                catch { }
            }

            cblBarLocations.Items.Clear();
            try
            {
                using (var bConn = BarDatabaseHelper.GetBarConnection())
                using (var bCmd = new SqlCommand("SELECT LocationID, StationName FROM dbo.Bar_Locations WHERE IsActive = 1 ORDER BY StationName", bConn))
                {
                    bConn.Open();
                    using (var rdr = bCmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string id = Convert.ToString(rdr["LocationID"]);
                            var li = new ListItem(" " + Convert.ToString(rdr["StationName"]), id);
                            li.Selected = grantedIds.Contains(id);
                            cblBarLocations.Items.Add(li);
                        }
                    }
                }
            }
            catch { }
        }

        private void BindAssignRoles(Dictionary<string, int> preselectedByModule = null)
        {
            var rolesByModule = new Dictionary<string, List<Tuple<int, string, string>>>(StringComparer.OrdinalIgnoreCase);
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT RoleID, RoleName, ISNULL(ModuleName, '') AS ModuleName, ISNULL(Description, '') AS Description FROM dbo.Roles WHERE IsActive = 1 AND ModuleName IS NOT NULL ORDER BY ModuleName, RoleName", conn))
            {
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string mod = Convert.ToString(rdr["ModuleName"]);
                        List<Tuple<int, string, string>> list;
                        if (!rolesByModule.TryGetValue(mod, out list))
                        {
                            list = new List<Tuple<int, string, string>>();
                            rolesByModule[mod] = list;
                        }
                        list.Add(Tuple.Create(
                            Convert.ToInt32(rdr["RoleID"]),
                            Convert.ToString(rdr["RoleName"]),
                            Convert.ToString(rdr["Description"])));
                    }
                }
            }

            bool anyChecked = false;
            foreach (var spec in GetAssignModuleSpecs())
            {
                bool isChecked = spec.ModuleCheckBox != null && spec.ModuleCheckBox.Checked;
                if (spec.ConfigPanel != null) spec.ConfigPanel.Visible = isChecked;
                if (isChecked) anyChecked = true;

                if (spec.RoleDropDown == null) continue;

                string targetRoleVal = "";
                int preRoleId;
                if (preselectedByModule != null && preselectedByModule.TryGetValue(spec.ModuleName, out preRoleId) && preRoleId > 0)
                {
                    targetRoleVal = preRoleId.ToString();
                }
                else if (isChecked && !string.IsNullOrEmpty(spec.RoleDropDown.SelectedValue))
                {
                    targetRoleVal = spec.RoleDropDown.SelectedValue;
                }

                spec.RoleDropDown.Items.Clear();
                spec.RoleDropDown.Items.Add(new ListItem("-- Select Role --", ""));

                var descByRoleId = new Dictionary<string, string>();
                List<Tuple<int, string, string>> modRoles;
                if (rolesByModule.TryGetValue(spec.ModuleName, out modRoles))
                {
                    foreach (var r in modRoles)
                    {
                        string ridStr = r.Item1.ToString();
                        spec.RoleDropDown.Items.Add(new ListItem(r.Item2, ridStr));
                        descByRoleId[ridStr] = r.Item3 ?? "";
                    }
                }

                if (isChecked && !string.IsNullOrEmpty(targetRoleVal) && spec.RoleDropDown.Items.FindByValue(targetRoleVal) != null)
                {
                    spec.RoleDropDown.SelectedValue = targetRoleVal;
                }

                if (spec.DescLabel != null)
                {
                    string selectedDesc;
                    spec.DescLabel.Text = isChecked && descByRoleId.TryGetValue(spec.RoleDropDown.SelectedValue ?? "", out selectedDesc)
                        ? Server.HtmlEncode(selectedDesc)
                        : "";
                }
            }

            bool defaultChecked = chkModDefaultUser != null && chkModDefaultUser.Checked;
            if (pnlConfigDefaultUser != null) pnlConfigDefaultUser.Visible = defaultChecked;
            if (defaultChecked) anyChecked = true;

            pnlRoleConfigSection.Visible = anyChecked;
            pnlNoModuleSelected.Visible = !anyChecked;
            pnlBarLocations.Visible = chkModBar != null && chkModBar.Checked;
            BindRolePreview();
        }

        private bool IsDefaultUserExplicitlyRevoked(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return false;
            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 AllowAccess FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = N'/Individual_Portal_Quick_Access.aspx'", conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic.Trim());
                    conn.Open();
                    object val = cmd.ExecuteScalar();
                    return val != null && val != DBNull.Value && !Convert.ToBoolean(val);
                }
            }
            catch
            {
                return false;
            }
        }

        protected void ModuleRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoleDescriptions();
            BindRolePreview();
        }

        private void UpdateRoleDescriptions()
        {
            var checkedSpecs = GetCheckedAssignSpecs();
            var selectedIds = new List<int>();
            foreach (var spec in checkedSpecs)
            {
                int rid;
                if (spec.RoleDropDown != null && int.TryParse(spec.RoleDropDown.SelectedValue, out rid) && rid > 0)
                    selectedIds.Add(rid);
                else if (spec.DescLabel != null)
                    spec.DescLabel.Text = "";
            }

            if (selectedIds.Count == 0) return;

            var descMap = new Dictionary<int, string>();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                var paramNames = new List<string>();
                for (int i = 0; i < selectedIds.Count; i++)
                {
                    string p = "@rid" + i;
                    paramNames.Add(p);
                    cmd.Parameters.AddWithValue(p, selectedIds[i]);
                }
                cmd.CommandText = $"SELECT RoleID, ISNULL(Description, '') FROM dbo.Roles WHERE RoleID IN ({string.Join(",", paramNames)})";
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read()) descMap[Convert.ToInt32(rdr[0])] = Convert.ToString(rdr[1]) ?? "";
                }
            }

            foreach (var spec in checkedSpecs)
            {
                int rid;
                string desc;
                if (spec.DescLabel != null && spec.RoleDropDown != null &&
                    int.TryParse(spec.RoleDropDown.SelectedValue, out rid) &&
                    descMap.TryGetValue(rid, out desc))
                {
                    spec.DescLabel.Text = Server.HtmlEncode(desc);
                }
            }
        }

        private void BindRolePreview()
        {
            var checkedSpecs = GetCheckedAssignSpecs();
            if (checkedSpecs.Count == 0)
            {
                gvRolePreview.DataSource = null;
                gvRolePreview.DataBind();
                pnlRolePreview.Visible = false;
                return;
            }

            var roleIdByModule = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            bool needsUserPermFallback = false;
            foreach (var spec in checkedSpecs)
            {
                int rid;
                if (spec.RoleDropDown != null && int.TryParse(spec.RoleDropDown.SelectedValue, out rid) && rid > 0)
                    roleIdByModule[spec.ModuleName] = rid;
                else
                    needsUserPermFallback = true;
            }

            var grantsByRoleId = new Dictionary<int, Dictionary<string, Tuple<bool, bool>>>();
            var userPermFallback = new Dictionary<string, Tuple<bool, bool>>(StringComparer.OrdinalIgnoreCase);
            string selectedNic = ViewState["SelectedNic"] as string;

            if (roleIdByModule.Count > 0 || (needsUserPermFallback && !string.IsNullOrWhiteSpace(selectedNic)))
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    if (roleIdByModule.Count > 0)
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            var roleIds = roleIdByModule.Values.Distinct().ToList();
                            var pNames = new List<string>();
                            for (int i = 0; i < roleIds.Count; i++)
                            {
                                string p = "@r" + i;
                                pNames.Add(p);
                                cmd.Parameters.AddWithValue(p, roleIds[i]);
                            }
                            cmd.CommandText = $"SELECT RoleID, PageUrl, AllowAccess, AllowActions FROM dbo.ModuleRoleFunctionalities WHERE RoleID IN ({string.Join(",", pNames)})";
                            using (var rdr = cmd.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    int rid = Convert.ToInt32(rdr[0]);
                                    Dictionary<string, Tuple<bool, bool>> map;
                                    if (!grantsByRoleId.TryGetValue(rid, out map))
                                    {
                                        map = new Dictionary<string, Tuple<bool, bool>>(StringComparer.OrdinalIgnoreCase);
                                        grantsByRoleId[rid] = map;
                                    }
                                    map[Convert.ToString(rdr[1])] = Tuple.Create(Convert.ToBoolean(rdr[2]), Convert.ToBoolean(rdr[3]));
                                }
                            }
                        }
                    }

                    if (needsUserPermFallback && !string.IsNullOrWhiteSpace(selectedNic))
                    {
                        using (var cmdU = new SqlCommand(
                            "SELECT PageUrl, AllowAccess, AllowActions FROM dbo.UserPagePermissions WHERE NIC_Number = @nic", conn))
                        {
                            cmdU.Parameters.AddWithValue("@nic", selectedNic.Trim());
                            using (var rdr = cmdU.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    string norm = PermissionManager.NormalizeUrl(Convert.ToString(rdr[0]));
                                    if (!string.IsNullOrEmpty(norm))
                                        userPermFallback[norm] = Tuple.Create(Convert.ToBoolean(rdr[1]), Convert.ToBoolean(rdr[2]));
                                }
                            }
                        }
                    }
                }
            }

            var dt = new DataTable();
            dt.Columns.Add("ModuleName", typeof(string));
            dt.Columns.Add("PageName", typeof(string));
            dt.Columns.Add("PageUrl", typeof(string));
            dt.Columns.Add("AllowAccess", typeof(bool));
            dt.Columns.Add("AllowActions", typeof(bool));

            foreach (var spec in checkedSpecs)
            {
                int selectedRoleId;
                Dictionary<string, Tuple<bool, bool>> roleGrants = null;
                bool hasSelectedRole = roleIdByModule.TryGetValue(spec.ModuleName, out selectedRoleId)
                    && grantsByRoleId.TryGetValue(selectedRoleId, out roleGrants);

                foreach (var f in GetModuleFunctionalities(spec.ModuleName))
                {
                    Tuple<bool, bool> grant = null;
                    bool found = false;
                    if (hasSelectedRole)
                    {
                        found = !string.IsNullOrEmpty(f.PageUrl) && roleGrants.TryGetValue(f.PageUrl, out grant);
                    }
                    else if (!roleIdByModule.ContainsKey(spec.ModuleName))
                    {
                        string normFallbackKey = PermissionManager.NormalizeUrl(f.PageUrl);
                        found = !string.IsNullOrEmpty(normFallbackKey) && userPermFallback.TryGetValue(normFallbackKey, out grant);
                    }

                    bool acc = found && grant != null && grant.Item1;
                    bool act = acc && grant != null && grant.Item2;
                    dt.Rows.Add(spec.DisplayName, f.PageName, f.PageUrl, acc, act);
                }
            }

            gvRolePreview.DataSource = dt;
            gvRolePreview.DataBind();
            pnlRolePreview.Visible = dt.Rows.Count > 0;
        }

        private void LoadAssignedRolesBadge(string login)
        {
            try
            {
                var names = new List<string>();
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT r.RoleName FROM dbo.UserRoles ur JOIN dbo.Roles r ON r.RoleID = ur.RoleID WHERE ur.LoginID = @login AND ur.IsActive = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read()) names.Add(Convert.ToString(rdr[0]));
                    }
                }
                lblAssignedRolesBadge.Text = names.Count > 0 ? "Assigned: " + string.Join(", ", names) : "No Role Assigned";
            }
            catch { lblAssignedRolesBadge.Text = ""; }
        }

        protected void btnApplyRoleOnly_Click(object sender, EventArgs e)
        {
            ApplySelectedRoleToUser(false);
        }

        private void ShowSwal(string title, string message, string icon)
        {
            string safeTitle = (title ?? "").Replace("'", "\\'");
            string safeMsg = (message ?? "").Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
            string script = $"if(typeof Swal!=='undefined'){{Swal.fire({{title:'{safeTitle}',text:'{safeMsg}',icon:'{icon}'}});}}else{{alert('{safeMsg}');}}";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "permSwal_" + Guid.NewGuid().ToString("N"), script, true);
        }

        protected void btnApproveAndAssignRole_Click(object sender, EventArgs e)
        {
            string enteredPwd = txtApproveAdminPwd.Text ?? "";
            txtApproveAdminPwd.Text = string.Empty;

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                Session["NIC_Number"] as string,
                Session["Login_ID"] as string,
                enteredPwd,
                out pwdError))
            {
                string msg = string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed." : pwdError;
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = Server.HtmlEncode(msg);
                ShowSwal("Verification Failed", msg, "error");
                return;
            }

            ApplySelectedRoleToUser(true);
        }

        private void ApplySelectedRoleToUser(bool activateAccount)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            string selectedLogin = ViewState["SelectedLogin"] as string;
            string selectedNic = ViewState["SelectedNic"] as string;
            string currentLogin = GetLoginForNic(Session["NIC_Number"] as string) ?? "system";

            if (string.IsNullOrWhiteSpace(selectedLogin) || string.IsNullOrWhiteSpace(selectedNic))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "No user selected.";
                return;
            }

            bool defaultUserChecked = chkModDefaultUser != null && chkModDefaultUser.Checked;
            var checkedSpecs = GetCheckedAssignSpecs();
            if (checkedSpecs.Count == 0 && !defaultUserChecked)
            {
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = "Please select at least one system module first.";
                ShowSwal("Select System", "Please select at least one system module first.", "warning");
                return;
            }

            var selectedAssignments = new List<Tuple<AssignModuleSpec, int>>();
            var missingRoles = new List<string>();
            foreach (var spec in checkedSpecs)
            {
                int rid;
                if (spec.RoleDropDown != null && int.TryParse(spec.RoleDropDown.SelectedValue, out rid) && rid > 0)
                    selectedAssignments.Add(Tuple.Create(spec, rid));
                else
                    missingRoles.Add(spec.DisplayName);
            }

            if (missingRoles.Count > 0)
            {
                string missingMsg = "Please select a role for: " + string.Join(", ", missingRoles) + ".";
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = Server.HtmlEncode(missingMsg);
                ShowSwal("Select Role", missingMsg, "warning");
                return;
            }

            var priorActiveModules = new HashSet<string>(
                GetUserActiveRolesByModule(selectedLogin).Keys,
                StringComparer.OrdinalIgnoreCase);

            var assignedLabels = new List<string>();

            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            bool anyAdminRole = false;
                            var roleInfoMap = new Dictionary<int, Tuple<string, bool>>();
                            if (selectedAssignments.Count > 0)
                            {
                                var pNames = new List<string>();
                                using (var cmdR = conn.CreateCommand())
                                {
                                    cmdR.Transaction = tx;
                                    for (int i = 0; i < selectedAssignments.Count; i++)
                                    {
                                        string p = "@rid" + i;
                                        pNames.Add(p);
                                        cmdR.Parameters.AddWithValue(p, selectedAssignments[i].Item2);
                                    }
                                    cmdR.CommandText = $"SELECT RoleID, RoleName, ISNULL(IsAdminRole, 0) FROM dbo.Roles WHERE RoleID IN ({string.Join(",", pNames)})";
                                    using (var rdr = cmdR.ExecuteReader())
                                    {
                                        while (rdr.Read())
                                        {
                                            int rid = Convert.ToInt32(rdr[0]);
                                            string rname = Convert.ToString(rdr[1]);
                                            bool isAdm = Convert.ToBoolean(rdr[2]);
                                            if (isAdm) anyAdminRole = true;
                                            roleInfoMap[rid] = Tuple.Create(rname, isAdm);
                                        }
                                    }
                                }
                            }

                            if (activateAccount)
                            {
                                using (var cmdAct = new SqlCommand(
                                    "UPDATE dbo.Member_Sign_Up SET U_Status = 'Active' WHERE NIC_Number = @nic", conn, tx))
                                {
                                    cmdAct.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdAct.ExecuteNonQuery();
                                }
                            }

                            if (!PermissionManager.IsProtectedSuperAdminNic(selectedNic))
                            {
                                using (var cmdUt = new SqlCommand(
                                    "UPDATE dbo.Member_Sign_Up SET User_type = @ut WHERE NIC_Number = @nic", conn, tx))
                                {
                                    cmdUt.Parameters.AddWithValue("@ut", anyAdminRole ? "Admin" : "User");
                                    cmdUt.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdUt.ExecuteNonQuery();
                                }
                            }

                            foreach (var item in selectedAssignments)
                            {
                                string modName = item.Item1.ModuleName;
                                int rid = item.Item2;
                                string rname = roleInfoMap.ContainsKey(rid)
                                    ? roleInfoMap[rid].Item1
                                    : item.Item1.RoleDropDown.SelectedItem.Text;
                                assignedLabels.Add($"{item.Item1.DisplayName}: {rname}");

                                using (var cmdDeact = new SqlCommand(@"
                                    UPDATE ur SET IsActive = 0, ModifiedBy = @by, ModifiedDate = GETDATE()
                                    FROM dbo.UserRoles ur
                                    INNER JOIN dbo.Roles r ON r.RoleID = ur.RoleID
                                    WHERE ur.LoginID = @login AND r.ModuleName = @mod AND ur.RoleID <> @rid AND ur.IsActive = 1", conn, tx))
                                {
                                    cmdDeact.Parameters.AddWithValue("@login", selectedLogin);
                                    cmdDeact.Parameters.AddWithValue("@mod", modName);
                                    cmdDeact.Parameters.AddWithValue("@rid", rid);
                                    cmdDeact.Parameters.AddWithValue("@by", currentLogin);
                                    cmdDeact.ExecuteNonQuery();
                                }

                                using (var cmdUr = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoles WHERE LoginID = @login AND RoleID = @rid)
    INSERT INTO dbo.UserRoles (LoginID, RoleID, IsActive, CreatedBy, CreatedDate) VALUES (@login, @rid, 1, @by, GETDATE())
ELSE
    UPDATE dbo.UserRoles SET IsActive = 1, ModifiedBy = @by, ModifiedDate = GETDATE() WHERE LoginID = @login AND RoleID = @rid", conn, tx))
                                {
                                    cmdUr.Parameters.AddWithValue("@login", selectedLogin);
                                    cmdUr.Parameters.AddWithValue("@rid", rid);
                                    cmdUr.Parameters.AddWithValue("@by", currentLogin);
                                    cmdUr.ExecuteNonQuery();
                                }
                            }

                            foreach (var spec in GetAssignModuleSpecs())
                            {
                                bool isStillChecked = checkedSpecs.Any(c => string.Equals(c.ModuleName, spec.ModuleName, StringComparison.OrdinalIgnoreCase));
                                if (isStillChecked || !priorActiveModules.Contains(spec.ModuleName)) continue;

                                using (var cmdDeactMod = new SqlCommand(@"
                                    UPDATE ur SET IsActive = 0, ModifiedBy = @by, ModifiedDate = GETDATE()
                                    FROM dbo.UserRoles ur
                                    INNER JOIN dbo.Roles r ON r.RoleID = ur.RoleID
                                    WHERE ur.LoginID = @login AND r.ModuleName = @mod AND ur.IsActive = 1", conn, tx))
                                {
                                    cmdDeactMod.Parameters.AddWithValue("@login", selectedLogin);
                                    cmdDeactMod.Parameters.AddWithValue("@mod", spec.ModuleName);
                                    cmdDeactMod.Parameters.AddWithValue("@by", currentLogin);
                                    cmdDeactMod.ExecuteNonQuery();
                                }

                                foreach (var f in GetModuleFunctionalities(spec.ModuleName))
                                {
                                    string normUrl = PermissionManager.NormalizeUrl(f.PageUrl);
                                    if (string.IsNullOrEmpty(normUrl)) continue;
                                    using (var cmdRevoke = new SqlCommand(
                                        "UPDATE dbo.UserPagePermissions SET AllowAccess = 0, AllowActions = 0, ModifiedBy = @by, ModifiedDate = GETDATE() WHERE NIC_Number = @nic AND PageUrl = @url", conn, tx))
                                    {
                                        cmdRevoke.Parameters.AddWithValue("@nic", selectedNic);
                                        cmdRevoke.Parameters.AddWithValue("@url", normUrl);
                                        cmdRevoke.Parameters.AddWithValue("@by", currentLogin);
                                        cmdRevoke.ExecuteNonQuery();
                                    }
                                }

                                if (string.Equals(spec.ModuleName, "Bar Management System", StringComparison.OrdinalIgnoreCase))
                                {
                                    using (var delLoc = new SqlCommand("DELETE FROM dbo.UserBarLocations WHERE NIC_Number = @nic", conn, tx))
                                    {
                                        delLoc.Parameters.AddWithValue("@nic", selectedNic);
                                        delLoc.ExecuteNonQuery();
                                    }
                                }
                            }

                            var funcs = new List<Tuple<string, bool, bool>>();
                            for (int i = 0; i < gvRolePreview.Rows.Count; i++)
                            {
                                var row = gvRolePreview.Rows[i];
                                string rawUrl = Convert.ToString(gvRolePreview.DataKeys[i].Value);
                                var chkAcc = row.FindControl("chkPreviewAccess") as CheckBox;
                                var chkAct = row.FindControl("chkPreviewActions") as CheckBox;
                                bool allowAcc = chkAcc != null && chkAcc.Checked;
                                bool allowAct = allowAcc && chkAct != null && chkAct.Checked;
                                string permKey = PermissionManager.NormalizeUrl(rawUrl);
                                if (string.IsNullOrEmpty(permKey) && !string.IsNullOrWhiteSpace(rawUrl) && rawUrl.Trim().StartsWith("/", StringComparison.Ordinal))
                                    permKey = rawUrl.Trim();
                                funcs.Add(Tuple.Create(permKey, allowAcc, allowAct));
                            }

                            foreach (var f in funcs)
                            {
                                if (string.IsNullOrEmpty(f.Item1)) continue;
                                using (var cmdUp = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, @url, @a, @b, @by, GETDATE())
ELSE
    UPDATE dbo.UserPagePermissions SET AllowAccess = @a, AllowActions = @b, ModifiedBy = @by, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = @url", conn, tx))
                                {
                                    cmdUp.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdUp.Parameters.AddWithValue("@url", f.Item1);
                                    cmdUp.Parameters.AddWithValue("@a", f.Item2 ? 1 : 0);
                                    cmdUp.Parameters.AddWithValue("@b", (f.Item2 && f.Item3) ? 1 : 0);
                                    cmdUp.Parameters.AddWithValue("@by", currentLogin);
                                    cmdUp.ExecuteNonQuery();
                                }
                            }

                            if (chkModGeneralsAdmin == null || !chkModGeneralsAdmin.Checked)
                            {
                                using (var cmdRevokeBungalow = new SqlCommand(
                                    "UPDATE dbo.UserPagePermissions SET AllowAccess = 0, AllowActions = 0, ModifiedBy = @by, ModifiedDate = GETDATE() WHERE NIC_Number = @nic AND PageUrl = N'/HolidayBungalow_Admin'", conn, tx))
                                {
                                    cmdRevokeBungalow.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdRevokeBungalow.Parameters.AddWithValue("@by", currentLogin);
                                    cmdRevokeBungalow.ExecuteNonQuery();
                                }
                            }

                            if (chkModBar != null && chkModBar.Checked)
                            {
                                using (var delLoc = new SqlCommand("DELETE FROM dbo.UserBarLocations WHERE NIC_Number = @nic", conn, tx))
                                {
                                    delLoc.Parameters.AddWithValue("@nic", selectedNic);
                                    delLoc.ExecuteNonQuery();
                                }

                                foreach (ListItem li in cblBarLocations.Items)
                                {
                                    if (!li.Selected) continue;
                                    using (var insLoc = new SqlCommand(
                                        "INSERT INTO dbo.UserBarLocations (NIC_Number, LocationID, StationName, CreatedBy, CreatedDate) VALUES (@nic, @lid, @sname, @by, GETDATE())", conn, tx))
                                    {
                                        insLoc.Parameters.AddWithValue("@nic", selectedNic);
                                        insLoc.Parameters.AddWithValue("@lid", int.Parse(li.Value));
                                        insLoc.Parameters.AddWithValue("@sname", li.Text.Trim());
                                        insLoc.Parameters.AddWithValue("@by", currentLogin);
                                        insLoc.ExecuteNonQuery();
                                    }
                                }
                            }

                            string[] defaultPages = new[]
                            {
                                "/Individual_Portal_Quick_Access.aspx",
                                "/Individual_Kit_Details.aspx",
                                "/HolidayBungalow_Availability.aspx",
                                "/SLCG_Generals_Memos.aspx",
                                "/DailySignals_View.aspx",
                                "/CoastGuardGenerals_View.aspx",
                                "/SLCGO_View.aspx",
                                "/Memorandums_View.aspx",
                                "/FormsAndDocuments_View.aspx",
                                "/MinutesOfMeeting_View.aspx"
                            };
                            foreach (string defUrl in defaultPages)
                            {
                                using (var cmdDef = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, @url, @a, 0, @by, GETDATE())
ELSE
    UPDATE dbo.UserPagePermissions SET AllowAccess = @a, ModifiedBy = @by, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = @url", conn, tx))
                                {
                                    cmdDef.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdDef.Parameters.AddWithValue("@url", defUrl);
                                    cmdDef.Parameters.AddWithValue("@a", defaultUserChecked ? 1 : 0);
                                    cmdDef.Parameters.AddWithValue("@by", currentLogin);
                                    cmdDef.ExecuteNonQuery();
                                }
                            }
                            if (defaultUserChecked)
                            {
                                assignedLabels.Add("Default User Modules");
                            }

                            string summary = string.Join("; ", assignedLabels);
                            using (var audit = new SqlCommand(
                                "INSERT INTO dbo.PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t, @a, @d, @by)", conn, tx))
                            {
                                audit.Parameters.AddWithValue("@t", selectedLogin);
                                audit.Parameters.AddWithValue("@a", activateAccount ? "ApproveAndAssignRole" : "AssignRole");
                                audit.Parameters.AddWithValue("@d", summary);
                                audit.Parameters.AddWithValue("@by", currentLogin);
                                audit.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                SelectUser(selectedLogin);
                string rolesSummary = string.Join("; ", assignedLabels);
                lblMessage.CssClass = "text-success font-weight-bold";
                string okMsg = activateAccount
                    ? $"Approved & activated {selectedLogin} with role(s): {rolesSummary}."
                    : $"Applied role(s) [{rolesSummary}] to {selectedLogin}.";
                lblMessage.Text = Server.HtmlEncode(okMsg);
                ShowSwal(activateAccount ? "Approved & Activated" : "Role(s) Applied", okMsg, "success");
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = "Error assigning role: " + Server.HtmlEncode(ex.Message);
                ShowSwal("Error", "Error assigning role: " + ex.Message, "error");
            }
        }

        private void BindExistingRoles()
        {
            string mod = ddlBuilderModule != null ? ddlBuilderModule.SelectedValue : "";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT r.RoleID, r.RoleName, ISNULL(r.ModuleName, 'General') AS ModuleName
                FROM dbo.Roles r
                WHERE r.IsActive = 1 AND ISNULL(r.ModuleName, '') = @mod
                ORDER BY r.RoleName", conn))
            {
                cmd.Parameters.AddWithValue("@mod", mod ?? "");
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                gvModuleRoles.DataSource = dt;
                gvModuleRoles.DataBind();
            }
        }

        protected void ddlBuilderModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindExistingRoles();
        }

        private void BindBuilderFunctionalities(int? roleId)
        {
            string mod = ddlBuilderModule.SelectedValue;
            var baseFuncs = GetModuleFunctionalities(mod);
            var existing = new Dictionary<string, Tuple<bool, bool>>(StringComparer.OrdinalIgnoreCase);

            if (roleId.HasValue && roleId.Value > 0)
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT PageUrl, AllowAccess, AllowActions FROM dbo.ModuleRoleFunctionalities WHERE RoleID = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", roleId.Value);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            existing[Convert.ToString(rdr[0])] = Tuple.Create(Convert.ToBoolean(rdr[1]), Convert.ToBoolean(rdr[2]));
                        }
                    }
                }
            }

            var dt = new DataTable();
            dt.Columns.Add("PageName", typeof(string));
            dt.Columns.Add("PageUrl", typeof(string));
            dt.Columns.Add("AllowAccess", typeof(bool));
            dt.Columns.Add("AllowActions", typeof(bool));

            foreach (var f in baseFuncs)
            {
                Tuple<bool, bool> grant;
                bool acc = existing.TryGetValue(f.PageUrl, out grant) && grant.Item1;
                bool act = acc && grant != null && grant.Item2;
                dt.Rows.Add(f.PageName, f.PageUrl, acc, act);
            }

            gvBuilderFunctionalities.DataSource = dt;
            gvBuilderFunctionalities.DataBind();
        }

        protected void btnNewRoleBuilder_Click(object sender, EventArgs e)
        {
            hfEditingRoleId.Value = "";
            txtRoleName.Text = "";
            txtRoleDescription.Text = "";
            chkRoleIsAdmin.Checked = false;
            lblRoleBuilderHeading.Text = "Create New User Role & Assign Functionalities";
            BindBuilderFunctionalities(null);
            lblMessage.Text = "";
        }

        protected void gvModuleRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int roleId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out roleId) || roleId <= 0) return;

            if (string.Equals(e.CommandName, "EditRole", StringComparison.OrdinalIgnoreCase))
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT RoleName, ModuleName, Description, ISNULL(IsAdminRole,0) FROM dbo.Roles WHERE RoleID = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", roleId);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            hfEditingRoleId.Value = roleId.ToString();
                            txtRoleName.Text = Convert.ToString(rdr[0]);
                            string mod = Convert.ToString(rdr[1]);
                            if (ddlBuilderModule.Items.FindByValue(mod) != null) ddlBuilderModule.SelectedValue = mod;
                            txtRoleDescription.Text = Convert.ToString(rdr[2]);
                            chkRoleIsAdmin.Checked = Convert.ToBoolean(rdr[3]);
                            lblRoleBuilderHeading.Text = "Edit Role: " + Server.HtmlEncode(txtRoleName.Text);
                        }
                    }
                }
                BindBuilderFunctionalities(roleId);
            }
            else if (string.Equals(e.CommandName, "DeleteRole", StringComparison.OrdinalIgnoreCase))
            {
                string enteredPwd = hdnRoleDeletePassword.Value ?? "";
                hdnRoleDeletePassword.Value = string.Empty;

                string pwdError;
                if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    enteredPwd,
                    out pwdError))
                {
                    string errMsg = string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed. Role deletion cancelled." : pwdError;
                    lblMessage.CssClass = "text-danger font-weight-bold";
                    lblMessage.Text = Server.HtmlEncode(errMsg);
                    ShowSwal("Verification Failed", errMsg, "error");
                    return;
                }

                string deletedRoleName = roleId.ToString();
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var getCmd = new SqlCommand("SELECT RoleName FROM dbo.Roles WHERE RoleID = @rid", conn))
                    {
                        getCmd.Parameters.AddWithValue("@rid", roleId);
                        var res = getCmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value) deletedRoleName = Convert.ToString(res);
                    }
                    using (var cmd = new SqlCommand("UPDATE dbo.Roles SET IsActive = 0 WHERE RoleID = @rid", conn))
                    {
                        cmd.Parameters.AddWithValue("@rid", roleId);
                        cmd.ExecuteNonQuery();
                    }
                }
                PermissionManager.LogUserActivity(deletedRoleName, "RoleDeleted", $"Deleted user role '{deletedRoleName}'", "/Permission_Management.aspx");
                if (hfEditingRoleId.Value == roleId.ToString()) btnNewRoleBuilder_Click(sender, e);
                BindExistingRoles();
                BindAssignRoles();
                lblMessage.CssClass = "text-success font-weight-bold";
                lblMessage.Text = $"Role '{Server.HtmlEncode(deletedRoleName)}' deleted.";
                ShowSwal("Role Deleted", $"Role '{deletedRoleName}' has been deleted.", "success");
            }
        }

        protected void btnSaveRoleBuilder_Click(object sender, EventArgs e)
        {
            string roleName = (txtRoleName.Text ?? "").Trim();
            string mod = ddlBuilderModule.SelectedValue;
            string desc = (txtRoleDescription.Text ?? "").Trim();
            bool isAdmin = chkRoleIsAdmin.Checked;

            if (string.IsNullOrWhiteSpace(roleName))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Please enter a Role Name.";
                ShowSwal("Role Name Required", "Please enter a Role Name before saving.", "warning");
                return;
            }

            int roleId = 0;
            int.TryParse(hfEditingRoleId.Value, out roleId);

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (roleId == 0)
                        {
                            using (var findExisting = new SqlCommand(
                                "SELECT TOP 1 RoleID FROM dbo.Roles WHERE LOWER(LTRIM(RTRIM(RoleName))) = LOWER(@name) AND ISNULL(ModuleName, '') = @mod", conn, tx))
                            {
                                findExisting.Parameters.AddWithValue("@name", roleName);
                                findExisting.Parameters.AddWithValue("@mod", mod ?? "");
                                var existingId = findExisting.ExecuteScalar();
                                if (existingId != null && existingId != DBNull.Value)
                                    roleId = Convert.ToInt32(existingId);
                            }
                        }

                        if (roleId > 0)
                        {
                            using (var upd = new SqlCommand(
                                "UPDATE dbo.Roles SET RoleName = @name, ModuleName = @mod, Description = @desc, IsAdminRole = @adm, IsActive = 1 WHERE RoleID = @rid", conn, tx))
                            {
                                upd.Parameters.AddWithValue("@name", roleName);
                                upd.Parameters.AddWithValue("@mod", mod);
                                upd.Parameters.AddWithValue("@desc", desc);
                                upd.Parameters.AddWithValue("@adm", isAdmin);
                                upd.Parameters.AddWithValue("@rid", roleId);
                                upd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var ins = new SqlCommand(
                                "INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate) OUTPUT INSERTED.RoleID VALUES (@name, @mod, @desc, @adm, 1, GETDATE())", conn, tx))
                            {
                                ins.Parameters.AddWithValue("@name", roleName);
                                ins.Parameters.AddWithValue("@mod", mod);
                                ins.Parameters.AddWithValue("@desc", desc);
                                ins.Parameters.AddWithValue("@adm", isAdmin);
                                roleId = Convert.ToInt32(ins.ExecuteScalar());
                            }
                        }

                        var moduleFuncs = GetModuleFunctionalities(mod);
                        foreach (var f in moduleFuncs)
                        {
                            using (var funcCmd = new SqlCommand(@"
                                IF NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities WHERE RoleID = @rid AND PageUrl = @url)
                                    INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions)
                                    VALUES (@rid, @url, @pname, 1, 1);", conn, tx))
                            {
                                funcCmd.Parameters.AddWithValue("@rid", roleId);
                                funcCmd.Parameters.AddWithValue("@url", f.PageUrl);
                                funcCmd.Parameters.AddWithValue("@pname", f.PageName);
                                funcCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "Error saving role: " + Server.HtmlEncode(ex.Message);
                        ShowSwal("Error Saving Role", ex.Message, "error");
                        return;
                    }
                }
            }

            hfEditingRoleId.Value = "";
            txtRoleName.Text = "";
            txtRoleDescription.Text = "";
            chkRoleIsAdmin.Checked = false;
            lblRoleBuilderHeading.Text = "Create / Edit User Role";
            BindExistingRoles();
            BindAssignRoles();
            lblMessage.CssClass = "text-success font-weight-bold";
            lblMessage.Text = $"Role '{Server.HtmlEncode(roleName)}' saved successfully.";
            ShowSwal("Role Saved", $"Role '{roleName}' has been saved under {mod}.", "success");
        }

        private void LoadDepartmentWisePermissions(string login)
        {
            // Page files only change on deployment (which restarts the app), and
            // EnsureInitializedOnce() already registers them once per app start.
            EnsureInitializedOnce();

            var dtPages = new DataTable();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT PageName, PageUrl, ModuleName FROM ApplicationPages WHERE IsActive = 1", conn))
            {
                var da = new SqlDataAdapter(cmd);
                da.Fill(dtPages);
            }

            // Distinct normalized application pages
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pageList = new List<PageItem>();

            foreach (DataRow r in dtPages.Rows)
            {
                try
                {
                    var raw = Convert.ToString(r["PageUrl"]);
                    if (string.IsNullOrEmpty(raw)) continue;

                    var norm = AccessControlService.NormalizeUrl(raw);
                    if (string.IsNullOrEmpty(norm)) continue;
                    var fname = Path.GetFileName(norm.Split('?')[0]);
                    if (string.IsNullOrEmpty(fname)) continue;

                    // Skip bar management pages here as they are added with explicit bar systems below
                    if (fname.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase)) continue;

                    if (!seen.Add(norm)) continue;

                    string dept = Convert.ToString(r["ModuleName"]);
                    if (string.IsNullOrWhiteSpace(dept) || dept == "General" || dept == "Uncategorized") dept = "General & Others";
                    if (PageDepartmentMap.TryGetValue(fname, out var d) && dept == "General & Others")
                    {
                        dept = d;
                    }
                    else if (dept == "General & Others" &&
                        (fname.StartsWith("Uniform_", StringComparison.OrdinalIgnoreCase) ||
                         fname.StartsWith("Uniform", StringComparison.OrdinalIgnoreCase)))
                    {
                        dept = "Logistics Department";
                    }

                    string dbPageName = Convert.ToString(r["PageName"]);
                    string displayName = !string.IsNullOrWhiteSpace(dbPageName)
                        ? dbPageName
                        : (fname.StartsWith("IT_Equipment_", StringComparison.OrdinalIgnoreCase)
                            ? "IT Equipment Management / " + Path.GetFileNameWithoutExtension(fname).Substring("IT_Equipment_".Length).Replace('_', ' ')
                            : Path.GetFileNameWithoutExtension(fname));

                    pageList.Add(new PageItem
                    {
                        PageName = displayName,
                        PageUrl = norm,
                        DepartmentName = dept
                    });
                }
                catch { }
            }

            // Explicitly ensure Wardroom Bar items for both Officers' Bar and Senior Sailors' Bar
            var barPages = new[]
            {
                new { File = "Bar_POS_Sales.aspx", Name = "Daily POS Sales Entry" },
                new { File = "Bar_Item_Management.aspx", Name = "Product & Stock Management" },
                new { File = "Bar_Purchase_Management.aspx", Name = "Purchases & Invoices" },
                new { File = "Bar_Settlement_Recovery.aspx", Name = "Monthly Bills & Salary Recovery" },
                new { File = "Bar_Reports.aspx", Name = "Accounting & Financial Reports" }
            };

            foreach (var bp in barPages)
            {
                // Officers' Bar
                pageList.Add(new PageItem
                {
                    PageName = bp.Name + " (Officers)",
                    PageUrl = "/" + bp.File + "?bar=Officers",
                    DepartmentName = "Officers' Bar"
                });

                // Senior Sailors' Bar
                pageList.Add(new PageItem
                {
                    PageName = bp.Name + " (Senior Sailors)",
                    PageUrl = "/" + bp.File + "?bar=SeniorSailors",
                    DepartmentName = "Senior Sailors' Bar"
                });
            }

            // Cache page list in ViewState/Session
            Session["DepartmentPagesList"] = pageList;

            // Group by department
            var depts = pageList
                .GroupBy(p => p.DepartmentName)
                .OrderBy(g => GetDepartmentSortOrder(g.Key))
                .Select(g => new
                {
                    DepartmentName = g.Key,
                    PageCount = g.Count()
                })
                .ToList();

            rptDepartments.DataSource = depts;
            rptDepartments.DataBind();

            pnlPermissionsGrid.Visible = true;
        }

        private int GetDepartmentSortOrder(string dept)
        {
            switch (dept)
            {
                case "Core & Dashboard": return 1;
                case "Personnel & Administration": return 2;
                case "Operation Department": return 3;
                case "Training Department": return 4;
                case "Electrical Department": return 5;
                case "Civil Engineering Department": return 6;
                case "Provost Department": return 7;
                case "Logistics Department": return 8;
                case "IT Technology Department": return 9;
                case "Officers' Bar": return 10;
                case "Senior Sailors' Bar": return 11;
                case "Bill Management System": return 12;
                case "Kit Management System": return 13;
                default: return 99;
            }
        }

        protected void rptDepartments_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var gv = e.Item.FindControl("gvDeptPages") as GridView;
                if (gv != null)
                {
                    string deptName = DataBinder.Eval(e.Item.DataItem, "DepartmentName") as string;
                    var pageList = Session["DepartmentPagesList"] as List<PageItem>;
                    if (pageList != null)
                    {
                        var deptPages = pageList.Where(p => p.DepartmentName == deptName).OrderBy(p => p.PageName).ToList();
                        gv.DataSource = deptPages;
                        gv.DataBind();
                    }
                }
            }
        }

        protected void gvDeptPages_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            var item = e.Row.DataItem as PageItem;
            if (item == null) return;

            var chkAllow = e.Row.FindControl("chkAllowAccess") as CheckBox;
            var chkActions = e.Row.FindControl("chkAllowActions") as CheckBox;
            if (chkAllow == null || chkActions == null) return;

            var nic = ViewState["SelectedNic"] as string;
            if (string.IsNullOrEmpty(nic))
            {
                nic = GetNicForLogin(ViewState["SelectedLogin"] as string);
            }

            var baseline = AccessControlService.BaselineFor(item.PageUrl);
            bool allowAccess = baseline.Access, allowActions = baseline.Actions;
            using (var conn = new SqlConnection(connStr))
            {
                bool isBar = item.PageUrl.IndexOf("?bar=", StringComparison.OrdinalIgnoreCase) >= 0;
                string query = isBar
                    ? "SELECT TOP 1 AllowAccess, AllowActions FROM UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url ORDER BY ISNULL(ModifiedDate,CreatedDate) DESC"
                    : "SELECT TOP 1 AllowAccess, AllowActions FROM UserPagePermissions WHERE NIC_Number = @nic AND (PageUrl = @url OR PageUrl LIKE '%' + @fname) ORDER BY ISNULL(ModifiedDate,CreatedDate) DESC";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@url", item.PageUrl);
                    cmd.Parameters.AddWithValue("@fname", Path.GetFileName(item.PageUrl));
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            allowAccess = Convert.ToBoolean(rdr[0]);
                            allowActions = allowAccess && Convert.ToBoolean(rdr[1]);
                        }
                    }
                }
            }

            chkAllow.Checked = allowAccess;
            chkActions.Checked = allowActions;

            bool selfService = item.PageUrl.Equals("/Uniform_Handover.aspx", StringComparison.OrdinalIgnoreCase) ||
                item.PageUrl.Equals("/Uniform_Return.aspx", StringComparison.OrdinalIgnoreCase);
            if (selfService)
            {
                chkAllow.Checked = true;
                chkActions.Checked = true;
                chkAllow.Enabled = false;
                chkActions.Enabled = false;
            }

            var state = e.Row.FindControl("lblGrantState") as Label;
            if (state != null)
            {
                state.Text = selfService ? "Authenticated self service" : allowActions ? "Full access" : allowAccess ? "Read only" : "No access";
                state.CssClass = selfService || allowActions ? "badge bg-success" : allowAccess ? "badge bg-info text-dark" : "badge bg-secondary";
            }
            if (allowActions) e.Row.CssClass += " table-success";
            else if (allowAccess) e.Row.CssClass += " table-info";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            var currentNic = Session["NIC_Number"] as string;
            var currentLogin = GetLoginForNic(currentNic);
            if (string.IsNullOrEmpty(currentLogin)) { Response.Redirect("~/AccessDenied.aspx"); return; }

            var selectedLogin = ViewState["SelectedLogin"] as string;
            var selectedNic = ViewState["SelectedNic"] as string;
            if (string.IsNullOrEmpty(selectedLogin) || string.IsNullOrEmpty(selectedNic))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "No user selected.";
                return;
            }
            if (string.Equals(currentNic, selectedNic, StringComparison.OrdinalIgnoreCase))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "You cannot change your own page permissions.";
                return;
            }
            if (PermissionManager.IsProtectedSuperAdminNic(selectedNic))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Protected super administrator permissions cannot be downgraded here.";
                return;
            }

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                var tx = conn.BeginTransaction();
                cmd.Transaction = tx;
                try
                {
                    // Iterate through all departments and their child GridViews
                    foreach (RepeaterItem item in rptDepartments.Items)
                    {
                        var gv = item.FindControl("gvDeptPages") as GridView;
                        if (gv == null) continue;

                        for (int i = 0; i < gv.Rows.Count; i++)
                        {
                            var row = gv.Rows[i];
                            var pageUrl = gv.DataKeys[i].Value.ToString();
                            pageUrl = PermissionManager.NormalizeUrl(pageUrl);
                            if (string.Equals(pageUrl, "/Uniform_Handover.aspx", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(pageUrl, "/Uniform_Return.aspx", StringComparison.OrdinalIgnoreCase))
                                continue;

                            var chkAllow = row.FindControl("chkAllowAccess") as CheckBox;
                            var chkActions = row.FindControl("chkAllowActions") as CheckBox;

                            bool allowAccess = chkAllow != null && chkAllow.Checked;
                            bool allowActions = chkActions != null && chkActions.Checked;
                            if (allowActions && !allowAccess)
                                throw new InvalidOperationException("Allow Actions requires Allow Access for " + pageUrl);

                            cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
    INSERT INTO UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, @url, @a, @b, @by, GETDATE())
ELSE
    UPDATE UserPagePermissions SET AllowAccess = @a, AllowActions = @b, ModifiedBy = @by, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = @url";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@nic", selectedNic);
                            cmd.Parameters.AddWithValue("@url", pageUrl);
                            cmd.Parameters.AddWithValue("@a", allowAccess ? 1 : 0);
                            cmd.Parameters.AddWithValue("@b", allowActions ? 1 : 0);
                            cmd.Parameters.AddWithValue("@by", currentLogin);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Audit log
                    cmd.CommandText = "INSERT INTO PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t, @a, @d, @by)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@t", selectedLogin);
                    cmd.Parameters.AddWithValue("@a", "DepartmentWiseBulkUpdate");
                    cmd.Parameters.AddWithValue("@d", "Updated via Department-Wise Permission Management UI");
                    cmd.Parameters.AddWithValue("@by", currentLogin);
                    cmd.ExecuteNonQuery();

                    tx.Commit();
                    lblMessage.CssClass = "text-success fs-5";
                    lblMessage.Text = "✓ Permissions successfully saved against user " + Server.HtmlEncode(selectedLogin);

                    // Rebind to show updated states and row highlighting
                    LoadDepartmentWisePermissions(selectedLogin);
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "Error saving permissions: " + ex.Message;
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlSelectedUser.Visible = false;
            pnlPermissionsGrid.Visible = false;
            lblMessage.Text = "";
        }

        private string GetLoginForNic(string nic)
        {
            if (string.IsNullOrEmpty(nic)) return null;
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 Login_ID FROM Member_Sign_Up WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                var r = cmd.ExecuteScalar();
                if (r != null) return r.ToString();
            }
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 Login_ID FROM Admin_Table WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                var r = cmd.ExecuteScalar();
                if (r != null) return r.ToString();
            }
            return null;
        }

        private string GetNicForLogin(string login)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT NIC_Number FROM Member_Sign_Up WHERE Login_ID = @login", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                var r = cmd.ExecuteScalar();
                return r != null ? r.ToString() : null;
            }
        }

        private void BindClassificationPages()
        {
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand("SELECT PageUrl, PageName FROM ApplicationPages WHERE IsActive=1 ORDER BY PageName", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    ddlClassifyPage.Items.Clear();
                    while (reader.Read())
                        ddlClassifyPage.Items.Add(new ListItem(Convert.ToString(reader["PageName"]), Convert.ToString(reader["PageUrl"])));
                }
            }
        }

        protected void btnClassify_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            string pageUrl = ddlClassifyPage.SelectedValue;
            string department = txtClassifyDepartment.Text.Trim();
            if (string.IsNullOrWhiteSpace(pageUrl) || department.Length < 3 || department.Length > 200)
            { lblMessage.Text = "Select an interface and enter a department name."; return; }
            try
            {
                using (var connection = new SqlConnection(connStr))
                using (var command = new SqlCommand("UPDATE ApplicationPages SET ModuleName=@module WHERE PageUrl=@url AND IsActive=1", connection))
                {
                    command.Parameters.Add("@module", SqlDbType.NVarChar, 200).Value = department;
                    command.Parameters.Add("@url", SqlDbType.NVarChar, 300).Value = pageUrl;
                    connection.Open();
                    lblMessage.Text = command.ExecuteNonQuery() == 1 ? "Department updated." : "Interface not found.";
                }
                string selectedLogin = ViewState["SelectedLogin"] as string;
                if (!string.IsNullOrEmpty(selectedLogin)) LoadDepartmentWisePermissions(selectedLogin);
            }
            catch (Exception error)
            {
                System.Diagnostics.Trace.TraceError("Interface classification failed: " + error);
                lblMessage.Text = "Department could not be updated.";
            }
        }

        private void RegisterAllPagesFromFileSystem()
        {
            try
            {
                string root = Server.MapPath("~");
                var files = Directory.GetFiles(root, "*.aspx", SearchOption.TopDirectoryOnly);
                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    foreach (var f in files)
                    {
                        var rel = f.Substring(root.Length).Replace("\\", "/").TrimStart('/');
                        if (rel.StartsWith("App_Code", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.StartsWith("bin", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.StartsWith("obj", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.StartsWith("Publish", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.EndsWith(".master", StringComparison.OrdinalIgnoreCase)) continue;

                        string fname = Path.GetFileName(rel);
                        if (fname.Equals("WebForm1.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("UserLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("AdminLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("UserSignup.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("AccessDenied.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("HRMSDocument.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.IndexOf("test", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        string url = "/" + fname;
                        string name = Path.GetFileNameWithoutExtension(fname);

                        if (fname.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase))
                        {
                            cmd.CommandText = @"
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS (SELECT 1 FROM ApplicationPages WITH (UPDLOCK,HOLDLOCK) WHERE PageUrl = @url1) 
    INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName, IsActive) VALUES (@pname, @url1, 'Bar Management System', 1);
COMMIT;";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@url1", "/" + fname + "?bar=Officers");
                            cmd.Parameters.AddWithValue("@pname", name);
                            try { cmd.ExecuteNonQuery(); } catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
                            continue;
                        }

                        cmd.CommandText = "SET XACT_ABORT ON; BEGIN TRAN; IF NOT EXISTS (SELECT 1 FROM ApplicationPages WITH (UPDLOCK,HOLDLOCK) WHERE PageUrl = @url) INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName) VALUES (@pname, @url, @module); ELSE IF @module <> 'General' UPDATE ApplicationPages SET ModuleName = @module WHERE PageUrl = @url AND ISNULL(ModuleName, 'General') IN ('General', 'Uncategorized', ''); COMMIT;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@url", url);
                        cmd.Parameters.AddWithValue("@pname", name);
                        string module = PageDepartmentMap.ContainsKey(fname) ? PageDepartmentMap[fname] : "General";
                        cmd.Parameters.AddWithValue("@module", module);
                        try { cmd.ExecuteNonQuery(); } catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
                    }
                    // Report historical entries whose physical page has been removed or renamed.
                    // Keep the rows and grants for administrator review.
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT PageUrl FROM ApplicationPages WHERE IsActive=1";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string registered = Convert.ToString(reader[0]);
                            string filename = Path.GetFileName((registered ?? "").Split('?')[0]);
                            if (filename.Length > 0 && !File.Exists(Path.Combine(root, filename)))
                                System.Diagnostics.Trace.TraceWarning("Registered interface missing from application root: " + registered);
                        }
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
        }

        [Serializable]
        public class PageItem
        {
            public string PageName { get; set; }
            public string PageUrl { get; set; }
            public string DepartmentName { get; set; }
        }
    }
}
