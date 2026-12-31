using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Asset_Management_Registry : Page
    {
        private static readonly object SchemaLock = new object();
        private static bool schemaVerified;

        private HashSet<int> _viewableDeptIds;
        private HashSet<int> _addableDeptIds;
        private HashSet<int> _manageableDeptIds;
        private HashSet<int> _deleteableDeptIds;

        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["CGDash"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                    throw new ConfigurationErrorsException("The CGDash database connection string is not configured.");
                return setting.ConnectionString;
            }
        }

        private string CurrentNic => (Session["NIC_Number"] as string ?? string.Empty).Trim();
        private string CurrentActorName => Convert.ToString(Session["Full_Name"] ?? Session["Login_ID"] ?? CurrentNic);

        protected bool IsSystemAdmin => AccessControlService.IsAdministratorForCurrentUser();
        protected bool HasTotalView => IsSystemAdmin || AccessControlService.HasFeatureGrant("/Asset_Total_View");

        private void EnsureUserDepartmentSetsLoaded()
        {
            if (_viewableDeptIds != null && _addableDeptIds != null && _manageableDeptIds != null && _deleteableDeptIds != null) return;
            _viewableDeptIds = new HashSet<int>();
            _addableDeptIds = new HashSet<int>();
            _manageableDeptIds = new HashSet<int>();
            _deleteableDeptIds = new HashSet<int>();

            if (string.IsNullOrEmpty(CurrentNic)) return;

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT a.DepartmentID, a.CanView, ISNULL(a.CanAdd, 0) AS CanAdd, a.CanManage, ISNULL(a.CanDelete, a.CanManage) AS CanDelete
FROM dbo.Asset_User_Department_Access a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE a.NIC_Number = @nic AND d.IsActive = 1;", con))
            {
                cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int deptId = Convert.ToInt32(r["DepartmentID"]);
                        bool canView = Convert.ToBoolean(r["CanView"]);
                        bool canAdd = Convert.ToBoolean(r["CanAdd"]);
                        bool canManage = Convert.ToBoolean(r["CanManage"]);
                        bool canDelete = Convert.ToBoolean(r["CanDelete"]);
                        if (canView || canAdd || canManage || canDelete) _viewableDeptIds.Add(deptId);
                        if (canAdd || canManage) _addableDeptIds.Add(deptId);
                        if (canManage) _manageableDeptIds.Add(deptId);
                        if (canDelete) _deleteableDeptIds.Add(deptId);
                    }
                }
            }
        }

        protected bool CanAddDepartmentId(int departmentId)
        {
            if (IsSystemAdmin) return true;
            EnsureUserDepartmentSetsLoaded();
            return _addableDeptIds.Contains(departmentId);
        }

        protected bool CanManageDepartmentId(int departmentId)
        {
            if (IsSystemAdmin) return true;
            EnsureUserDepartmentSetsLoaded();
            return _manageableDeptIds.Contains(departmentId);
        }

        protected bool CanDeleteDepartmentId(int departmentId)
        {
            if (IsSystemAdmin) return true;
            EnsureUserDepartmentSetsLoaded();
            return _deleteableDeptIds.Contains(departmentId);
        }

        protected bool CanViewDepartmentId(int departmentId)
        {
            if (HasTotalView) return true;
            EnsureUserDepartmentSetsLoaded();
            return _viewableDeptIds.Contains(departmentId);
        }

        protected bool IsG47OnlyView
        {
            get { return string.Equals((Request.QueryString["view"] ?? string.Empty).Trim(), "g47", StringComparison.OrdinalIgnoreCase); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = CurrentNic;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            EnsureSchema();
            EnsureUserDepartmentSetsLoaded();

            bool canSeeAnything = HasTotalView || _viewableDeptIds.Count > 0;
            pnlNoDepartmentAccess.Visible = !canSeeAnything;
            pnlRegistryShell.Visible = canSeeAnything;

            if (!canSeeAnything) return;

            bool canManageAny = IsSystemAdmin || _manageableDeptIds.Count > 0;
            bool canDeleteAny = IsSystemAdmin || _deleteableDeptIds.Count > 0;
            bool canAddAny = IsSystemAdmin || _addableDeptIds.Count > 0;
            string view = (Request.QueryString["view"] ?? string.Empty).Trim().ToLowerInvariant();
            bool isRegisterOnlyView = view == "register" || view == "baseship" || view == "allocate";
            bool isRepairsOnlyView = view == "repairs";
            bool isG47OnlyView = view == "g47";
            bool isDashboardOnlyView = view == "dashboard";
            liTabAssets.Visible = !isRepairsOnlyView && !isG47OnlyView;
            liTabRepairHistory.Visible = !isRepairsOnlyView && !isG47OnlyView && !isRegisterOnlyView;
            liTabAgeAnalysis.Visible = !isRepairsOnlyView && !isG47OnlyView && !isRegisterOnlyView;
            liTabCharts.Visible = !isRepairsOnlyView && !isG47OnlyView && !isRegisterOnlyView;
            liTabBaseShip.Visible = !isRepairsOnlyView && !isG47OnlyView && !isDashboardOnlyView;
            liTabRepairs.Visible = !isRegisterOnlyView && !isG47OnlyView && !isDashboardOnlyView;
            liTabG47.Visible = isG47OnlyView;
            liTabAdmin.Visible = IsSystemAdmin && !isRegisterOnlyView && !isRepairsOnlyView && !isG47OnlyView && !isDashboardOnlyView;
            lblTabAssetsTitle.Text = isDashboardOnlyView ? "Asset Dashboard" : "Asset Register";
            pnlDecisionDashboard.Visible = !isRegisterOnlyView && !isG47OnlyView;
            divAssetListCol.Visible = !isRegisterOnlyView;
            bool showAssetForm = canAddAny && !isG47OnlyView && !isDashboardOnlyView;
            pnlAssetForm.Visible = showAssetForm;
            pnlAssetForm.CssClass = isRegisterOnlyView ? "col-lg-10 col-xl-9 mx-auto mb-3 am-register-wide" : "col-lg-4 mb-4";
            divAssetListCol.Attributes["class"] = showAssetForm ? "col-lg-8 mb-4" : "col-12 mb-4";
            lblAssetListTitle.Text = "Department Asset Register";
            lblG47Hint.Visible = false;
            pnlRepairForm.Visible = canAddAny;
            divRepairListCol.Attributes["class"] = canAddAny ? "col-lg-8 mb-4" : "col-12 mb-4";
            bool canPlaceG47 = canManageAny || canDeleteAny;
            pnlG47Form.Visible = canPlaceG47;
            divG47ListCol.Attributes["class"] = canPlaceG47 ? "col-lg-8 mb-4" : "col-12 mb-4";

            if (IsSystemAdmin)
                lblAccessScopeBadge.Text = "System Admin (Full Access)";
            else if (HasTotalView && canManageAny)
                lblAccessScopeBadge.Text = "Total View + Dept Editor";
            else if (HasTotalView)
                lblAccessScopeBadge.Text = "Director / Total View";
            else if (canManageAny)
                lblAccessScopeBadge.Text = "Department Authorized (Add/Edit/Delete)";
            else if (canAddAny)
                lblAccessScopeBadge.Text = "Department Add Only";
            else
                lblAccessScopeBadge.Text = "Department View Only";

            if (!IsPostBack)
            {
                if (view == "repairs")
                {
                    SetActiveTab("REPAIRS");
                    LoadRepairDropdowns();
                    BindRepairsGrid();
                }
                else if (view == "baseship" || view == "allocate")
                {
                    SetActiveTab("BASESHIP");
                    LoadBaseShipTabControls();
                    BindBaseShipItemsGrid();
                }
                else if (view == "g47")
                {
                    SetActiveTab("G47");
                    LoadG47Dropdowns();
                    BindG47Grid();
                    txtG47FormDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
                else if (view == "admin" && IsSystemAdmin)
                {
                    SetActiveTab("ADMIN");
                    BindAdminLists();
                }
                else if (isDashboardOnlyView)
                {
                    SetActiveTab("ASSETS");
                    LoadDepartmentDropdowns();
                    LoadCategoryDropdowns();
                    LoadPurchaseTypeDropdowns();
                    BindSimpleLookupDropdown(ddlFilterStatus, "SELECT StatusName FROM dbo.Asset_Statuses WHERE IsActive = 1 ORDER BY SortOrder, StatusName;", "All Statuses");
                    BindAssetsGrid();
                }
                else
                {
                    SetActiveTab("ASSETS");
                    LoadDepartmentDropdowns();
                    LoadCategoryDropdowns();
                    LoadPurchaseTypeDropdowns();
                    LoadMakeModelCompanyDropdowns();
                    if (!isRegisterOnlyView)
                    {
                        BindAssetsGrid();
                    }
                }
            }
        }

        private void SetActiveTab(string tab)
        {
            pnlTabAssets.Visible = tab == "ASSETS";
            pnlTabRepairHistory.Visible = tab == "REPAIR_HISTORY";
            pnlTabAgeAnalysis.Visible = tab == "AGE_ANALYSIS";
            pnlTabCharts.Visible = tab == "CHARTS";
            pnlTabBaseShip.Visible = tab == "BASESHIP";
            pnlTabRepairs.Visible = tab == "REPAIRS";
            pnlTabG47.Visible = tab == "G47";
            pnlTabAdmin.Visible = tab == "ADMIN";
            lnkTabAssets.CssClass = tab == "ASSETS" ? "nav-link active" : "nav-link";
            lnkTabRepairHistory.CssClass = tab == "REPAIR_HISTORY" ? "nav-link active" : "nav-link";
            lnkTabAgeAnalysis.CssClass = tab == "AGE_ANALYSIS" ? "nav-link active" : "nav-link";
            lnkTabCharts.CssClass = tab == "CHARTS" ? "nav-link active" : "nav-link";
            lnkTabBaseShip.CssClass = tab == "BASESHIP" ? "nav-link active" : "nav-link";
            lnkTabRepairs.CssClass = tab == "REPAIRS" ? "nav-link active" : "nav-link";
            lnkTabG47.CssClass = tab == "G47" ? "nav-link active" : "nav-link";
            lnkTabAdmin.CssClass = tab == "ADMIN" ? "nav-link active" : "nav-link";
        }

        protected void lnkTabAssets_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("ASSETS");
            LoadDepartmentDropdowns();
            LoadCategoryDropdowns();
            LoadPurchaseTypeDropdowns();
            LoadMakeModelCompanyDropdowns();
            BindAssetsGrid();
        }

        protected void lnkTabBaseShip_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("BASESHIP");
            LoadBaseShipTabControls();
            BindBaseShipItemsGrid();
        }

        protected void lnkTabRepairs_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("REPAIRS");
            LoadRepairDropdowns();
            BindRepairsGrid();
        }

        protected void lnkTabRepairHistory_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("REPAIR_HISTORY");
            LoadRepairHistoryDropdowns();
            BindRepairHistoryBatches();
        }

        protected void lnkTabAgeAnalysis_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("AGE_ANALYSIS");
            LoadAgeAnalysisDropdowns();
            BindAgeAnalysis();
        }

        protected void lnkTabCharts_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("CHARTS");
            LoadChartsDropdowns();
            BindChartsData();
        }

        protected void lnkTabG47_Click(object sender, EventArgs e)
        {
            HideAlert();
            SetActiveTab("G47");
            LoadG47Dropdowns();
            BindG47Grid();
            if (string.IsNullOrWhiteSpace(txtG47FormDate.Text))
                txtG47FormDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        protected void lnkTabAdmin_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsSystemAdmin) return;
            SetActiveTab("ADMIN");
            BindAdminLists();
        }

        private void LoadDepartmentDropdowns()
        {
            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM dbo.Asset_Departments WHERE IsActive = 1 ORDER BY SortOrder, DepartmentName;", con))
            {
                da.Fill(dt);
            }

            string prevFilter = ddlFilterDepartment.SelectedValue;
            string prevForm = ddlAssetDepartment.SelectedValue;

            ddlFilterDepartment.Items.Clear();
            if (HasTotalView || _viewableDeptIds.Count > 1)
            {
                ddlFilterDepartment.Items.Add(new ListItem(HasTotalView ? "All Departments (Total View)" : "All My Departments", "0"));
            }

            ddlAssetDepartment.Items.Clear();

            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["DepartmentID"]);
                string name = Convert.ToString(r["DepartmentName"]);
                if (CanViewDepartmentId(id))
                    ddlFilterDepartment.Items.Add(new ListItem(name, id.ToString(CultureInfo.InvariantCulture)));
                if (CanAddDepartmentId(id))
                    ddlAssetDepartment.Items.Add(new ListItem(name, id.ToString(CultureInfo.InvariantCulture)));
            }

            if (!string.IsNullOrEmpty(prevFilter) && ddlFilterDepartment.Items.FindByValue(prevFilter) != null)
                ddlFilterDepartment.SelectedValue = prevFilter;
            if (!string.IsNullOrEmpty(prevForm) && ddlAssetDepartment.Items.FindByValue(prevForm) != null)
                ddlAssetDepartment.SelectedValue = prevForm;
        }

        private void LoadCategoryDropdowns()
        {
            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM dbo.Asset_Categories WHERE IsActive = 1 ORDER BY SortOrder, CategoryName;", con))
            {
                da.Fill(dt);
            }

            string prevFilter = ddlFilterCategory.SelectedValue;
            string prevForm = ddlAssetCategory.SelectedValue;

            ddlFilterCategory.Items.Clear();
            ddlFilterCategory.Items.Add(new ListItem("All Categories", string.Empty));
            ddlAssetCategory.Items.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string name = Convert.ToString(r["CategoryName"]);
                ddlFilterCategory.Items.Add(new ListItem(name, name));
                ddlAssetCategory.Items.Add(new ListItem(name, name));
            }

            if (!string.IsNullOrEmpty(prevFilter) && ddlFilterCategory.Items.FindByValue(prevFilter) != null)
                ddlFilterCategory.SelectedValue = prevFilter;
            if (!string.IsNullOrEmpty(prevForm) && ddlAssetCategory.Items.FindByValue(prevForm) != null)
                ddlAssetCategory.SelectedValue = prevForm;

            UpdateAssetPrefixLabel();
        }

        protected void ddlAssetCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAssetPrefixLabel();
        }

        private void UpdateAssetPrefixLabel()
        {
            string category = ddlAssetCategory.SelectedValue;
            lblAssetPrefix.Text = ResolveCategoryPrefix(category);
        }

        private static string NormalizePrefix(string rawPrefix, string categoryName)
        {
            string p = (rawPrefix ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(p))
            {
                string cat = (categoryName ?? string.Empty).Trim();
                if (cat.Equals("Computer", StringComparison.OrdinalIgnoreCase)) return "CG-COM-";
                if (cat.Equals("Printer", StringComparison.OrdinalIgnoreCase)) return "CG-PRI-";
                if (cat.Equals("UPS", StringComparison.OrdinalIgnoreCase)) return "CG-UPS-";
                string letters = new string(cat.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
                if (letters.Length >= 3) return "CG-" + letters.Substring(0, 3) + "-";
                if (letters.Length > 0) return "CG-" + letters + "-";
                return "CG-AST-";
            }
            if (!p.EndsWith("-", StringComparison.Ordinal)) p += "-";
            return p;
        }

        private string ResolveCategoryPrefix(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return "CG-AST-";
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT TOP 1 CodePrefix FROM dbo.Asset_Categories WHERE CategoryName = @name;", con))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = categoryName.Trim();
                con.Open();
                string dbPrefix = Convert.ToString(cmd.ExecuteScalar());
                return NormalizePrefix(dbPrefix, categoryName);
            }
        }

        private void LoadPurchaseTypeDropdowns()
        {
            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT PurchaseTypeID, PurchaseTypeName FROM dbo.Asset_Purchase_Types WHERE IsActive = 1 ORDER BY SortOrder, PurchaseTypeName;", con))
            {
                da.Fill(dt);
            }

            string prevFilter = ddlFilterPurchaseType.SelectedValue;
            string prevForm = ddlPurchaseType.SelectedValue;

            ddlFilterPurchaseType.Items.Clear();
            ddlFilterPurchaseType.Items.Add(new ListItem("All Purchase Types", string.Empty));
            ddlPurchaseType.Items.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string name = Convert.ToString(r["PurchaseTypeName"]);
                ddlFilterPurchaseType.Items.Add(new ListItem(name, name));
                ddlPurchaseType.Items.Add(new ListItem(name, name));
            }

            if (!string.IsNullOrEmpty(prevFilter) && ddlFilterPurchaseType.Items.FindByValue(prevFilter) != null)
                ddlFilterPurchaseType.SelectedValue = prevFilter;
            if (!string.IsNullOrEmpty(prevForm) && ddlPurchaseType.Items.FindByValue(prevForm) != null)
                ddlPurchaseType.SelectedValue = prevForm;
        }

        private void LoadMakeModelCompanyDropdowns()
        {
            BindSimpleLookupDropdown(ddlMake, "SELECT MakeName FROM dbo.Asset_Makes WHERE IsActive = 1 ORDER BY SortOrder, MakeName;", "-- Select Make --");
            BindSimpleLookupDropdown(ddlModel, "SELECT ModelName FROM dbo.Asset_Models WHERE IsActive = 1 ORDER BY SortOrder, ModelName;", "-- Select Model --");
            BindSimpleLookupDropdown(ddlCompany, "SELECT CompanyName FROM dbo.Asset_Companies WHERE IsActive = 1 ORDER BY SortOrder, CompanyName;", "-- Select Company --");
            BindSimpleLookupDropdown(ddlAssetStatus, "SELECT StatusName FROM dbo.Asset_Statuses WHERE IsActive = 1 ORDER BY SortOrder, StatusName;", "-- Select Status --");
            if (string.IsNullOrEmpty(ddlAssetStatus.SelectedValue) && ddlAssetStatus.Items.FindByValue("OP") != null)
                ddlAssetStatus.SelectedValue = "OP";
            BindSimpleLookupDropdown(ddlFilterStatus, "SELECT StatusName FROM dbo.Asset_Statuses WHERE IsActive = 1 ORDER BY SortOrder, StatusName;", "All Statuses");
        }

        private static void BindSimpleLookupDropdown(DropDownList ddl, string sql, string emptyLabel)
        {
            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter(sql, con))
                da.Fill(dt);

            string prev = ddl.SelectedValue;
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(emptyLabel, string.Empty));
            foreach (DataRow r in dt.Rows)
            {
                string name = Convert.ToString(r[0]);
                ddl.Items.Add(new ListItem(name, name));
            }
            if (!string.IsNullOrEmpty(prev) && ddl.Items.FindByValue(prev) != null)
                ddl.SelectedValue = prev;
        }

        private void BindAssetsGrid()
        {
            EnsureUserDepartmentSetsLoaded();

            int filterDeptId;
            int.TryParse(ddlFilterDepartment.SelectedValue, out filterDeptId);
            string catFilter = (ddlFilterCategory.SelectedValue ?? string.Empty).Trim();
            string ptFilter = (ddlFilterPurchaseType.SelectedValue ?? string.Empty).Trim();
            string statusFilter = (ddlFilterStatus.SelectedValue ?? string.Empty).Trim();

            var allowedIds = new List<int>();
            if (!HasTotalView)
            {
                if (filterDeptId > 0)
                {
                    if (!CanViewDepartmentId(filterDeptId))
                    {
                        gvAssets.DataSource = new DataTable();
                        gvAssets.DataBind();
                        BindDecisionDashboard(new DataTable());
                        return;
                    }
                    allowedIds.Add(filterDeptId);
                }
                else
                {
                    allowedIds.AddRange(_viewableDeptIds);
                }

                if (allowedIds.Count == 0)
                {
                    gvAssets.DataSource = new DataTable();
                    gvAssets.DataBind();
                    BindDecisionDashboard(new DataTable());
                    return;
                }
            }

            var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.DepartmentID, a.AssetCode, d.DepartmentName, ISNULL(a.BaseShipName, N'') AS BaseShipName, a.AssetCategory,
       ISNULL(a.PurchaseType, N'') AS PurchaseType,
       ISNULL(a.MakeName, N'') AS MakeName,
       ISNULL(a.ModelName, N'') AS ModelName,
       ISNULL(a.SerialNumber, N'') AS SerialNumber,
       ISNULL(a.CompanyName, N'') AS CompanyName,
       a.PurchaseDate,
       ISNULL(a.WarrantyPeriod, N'') AS WarrantyPeriod,
       ISNULL(a.AssetStatus, N'') AS AssetStatus,
       ISNULL(a.IsWrittenOff, 0) AS IsWrittenOff,
       ISNULL(a.G47RefNo, N'') AS G47RefNo,
       a.G47Date,
       a.CreatedByName, a.CreatedUtc
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 ");

            var cmd = new SqlCommand();
            if (HasTotalView)
            {
                if (filterDeptId > 0)
                {
                    sb.Append(" AND a.DepartmentID = @deptId ");
                    cmd.Parameters.Add("@deptId", SqlDbType.Int).Value = filterDeptId;
                }
            }
            else
            {
                var pNames = new List<string>();
                for (int i = 0; i < allowedIds.Count; i++)
                {
                    string p = "@d" + i;
                    pNames.Add(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = allowedIds[i];
                }
                sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
            }

            if (!string.IsNullOrEmpty(catFilter))
            {
                sb.Append(" AND a.AssetCategory = @cat ");
                cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 100).Value = catFilter;
            }
            if (!string.IsNullOrEmpty(ptFilter))
            {
                sb.Append(" AND a.PurchaseType = @pt ");
                cmd.Parameters.Add("@pt", SqlDbType.NVarChar, 100).Value = ptFilter;
            }
            if (!string.IsNullOrEmpty(statusFilter))
            {
                sb.Append(" AND a.AssetStatus = @st ");
                cmd.Parameters.Add("@st", SqlDbType.NVarChar, 100).Value = statusFilter;
            }
            else
            {
                sb.Append(" AND ISNULL(a.IsWrittenOff, 0) = 0 ");
            }

            sb.Append(" ORDER BY d.SortOrder, d.DepartmentName, a.AssetCategory, a.AssetID DESC;");
            cmd.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                cmd.Connection = con;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            BindDecisionDashboard(dt);

            string kpiFilter = (hdnKpiFilter.Value ?? string.Empty).Trim().ToUpperInvariant();
            DataTable dtDisplay = FilterAssetsByKpi(dt, kpiFilter);
            gvAssets.DataSource = dtDisplay;
            gvAssets.DataBind();
            lblAssetCount.Text = dtDisplay.Rows.Count == 1 ? "1 asset" : dtDisplay.Rows.Count + " assets";
            UpdateKpiFilterBadge(kpiFilter);
        }

        protected void lnkKpiFilter_Click(object sender, EventArgs e)
        {
            HideAlert();
            var btn = sender as LinkButton;
            hdnKpiFilter.Value = btn != null ? (btn.CommandArgument ?? string.Empty) : string.Empty;
            BindAssetsGrid();
        }

        private void UpdateKpiFilterBadge(string kpiFilter)
        {
            if (kpiFilter == "WARRANTY")
            {
                lblKpiActiveFilter.Text = "Showing: Under Active Warranty";
                lblKpiActiveFilter.Visible = true;
            }
            else if (kpiFilter == "OVER5")
            {
                lblKpiActiveFilter.Text = "Showing: Over 5 Years Old";
                lblKpiActiveFilter.Visible = true;
            }
            else if (kpiFilter == "WITHIN5")
            {
                lblKpiActiveFilter.Text = "Showing: Within 5 Years";
                lblKpiActiveFilter.Visible = true;
            }
            else
            {
                lblKpiActiveFilter.Text = string.Empty;
                lblKpiActiveFilter.Visible = false;
            }
        }

        private DataTable FilterAssetsByKpi(DataTable dt, string kpiFilter)
        {
            if (string.IsNullOrEmpty(kpiFilter)) return dt;
            DateTime today = DateTime.Today;
            DateTime fiveYearsCutoff = today.AddYears(-5);
            DataTable filtered = dt.Clone();
            foreach (DataRow r in dt.Rows)
            {
                if (r["PurchaseDate"] == DBNull.Value) continue;
                DateTime pDate = Convert.ToDateTime(r["PurchaseDate"]).Date;
                bool match = false;
                if (kpiFilter == "OVER5")
                {
                    match = pDate <= fiveYearsCutoff;
                }
                else if (kpiFilter == "WITHIN5")
                {
                    match = pDate > fiveYearsCutoff;
                }
                else if (kpiFilter == "WARRANTY")
                {
                    DateTime warrantyEnd;
                    match = TryComputeWarrantyEndDate(pDate, Convert.ToString(r["WarrantyPeriod"]), out warrantyEnd) && warrantyEnd >= today;
                }
                if (match) filtered.ImportRow(r);
            }
            return filtered;
        }

        private void BindDecisionDashboard(DataTable dt)
        {
            DateTime today = DateTime.Today;
            DateTime fiveYearsCutoff = today.AddYears(-5);

            int total = 0;
            int directCount = 0;
            int donationCount = 0;
            int underWarranty = 0;
            int expiredWarranty = 0;
            int over5Years = 0;
            int within5Years = 0;
            int unknownAge = 0;

            var summaryTable = new DataTable();
            summaryTable.Columns.Add("AssetCategory", typeof(string));
            summaryTable.Columns.Add("TotalCount", typeof(int));
            summaryTable.Columns.Add("UnderWarrantyCount", typeof(int));
            summaryTable.Columns.Add("ExpiredWarrantyCount", typeof(int));
            summaryTable.Columns.Add("Over5YearsCount", typeof(int));
            summaryTable.Columns.Add("G47Count", typeof(int));
            summaryTable.Columns.Add("DirectPurchaseCount", typeof(int));
            summaryTable.Columns.Add("DonationCount", typeof(int));

            var byCat = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow r in dt.Rows)
            {
                total++;
                string cat = Convert.ToString(r["AssetCategory"]);
                if (string.IsNullOrWhiteSpace(cat)) cat = "Uncategorized";
                string pt = Convert.ToString(r["PurchaseType"]);
                bool isDirect = pt.IndexOf("Direct", StringComparison.OrdinalIgnoreCase) >= 0;
                bool isDonation = pt.IndexOf("Donation", StringComparison.OrdinalIgnoreCase) >= 0;
                if (isDirect) directCount++;
                if (isDonation) donationCount++;

                bool isUnderWarranty = false;
                bool isExpiredWarranty = false;
                bool isOver5 = false;
                string assetStatusVal = dt.Columns.Contains("AssetStatus") ? Convert.ToString(r["AssetStatus"]) : string.Empty;
                bool isG47 = (dt.Columns.Contains("IsWrittenOff") && r["IsWrittenOff"] != DBNull.Value && Convert.ToBoolean(r["IsWrittenOff"]))
                    || assetStatusVal.IndexOf("G47", StringComparison.OrdinalIgnoreCase) >= 0;

                if (r["PurchaseDate"] != DBNull.Value)
                {
                    DateTime pDate = Convert.ToDateTime(r["PurchaseDate"]).Date;
                    if (pDate <= fiveYearsCutoff)
                    {
                        over5Years++;
                        isOver5 = true;
                    }
                    else
                    {
                        within5Years++;
                    }

                    DateTime warrantyEnd;
                    if (TryComputeWarrantyEndDate(pDate, Convert.ToString(r["WarrantyPeriod"]), out warrantyEnd))
                    {
                        if (warrantyEnd >= today)
                        {
                            underWarranty++;
                            isUnderWarranty = true;
                        }
                        else
                        {
                            expiredWarranty++;
                            isExpiredWarranty = true;
                        }
                    }
                }
                else
                {
                    unknownAge++;
                }

                DataRow catRow;
                if (!byCat.TryGetValue(cat, out catRow))
                {
                    catRow = summaryTable.NewRow();
                    catRow["AssetCategory"] = cat;
                    catRow["TotalCount"] = 0;
                    catRow["UnderWarrantyCount"] = 0;
                    catRow["ExpiredWarrantyCount"] = 0;
                    catRow["Over5YearsCount"] = 0;
                    catRow["G47Count"] = 0;
                    catRow["DirectPurchaseCount"] = 0;
                    catRow["DonationCount"] = 0;
                    summaryTable.Rows.Add(catRow);
                    byCat[cat] = catRow;
                }

                catRow["TotalCount"] = Convert.ToInt32(catRow["TotalCount"]) + 1;
                if (isUnderWarranty) catRow["UnderWarrantyCount"] = Convert.ToInt32(catRow["UnderWarrantyCount"]) + 1;
                if (isExpiredWarranty) catRow["ExpiredWarrantyCount"] = Convert.ToInt32(catRow["ExpiredWarrantyCount"]) + 1;
                if (isOver5) catRow["Over5YearsCount"] = Convert.ToInt32(catRow["Over5YearsCount"]) + 1;
                if (isG47) catRow["G47Count"] = Convert.ToInt32(catRow["G47Count"]) + 1;
                if (isDirect) catRow["DirectPurchaseCount"] = Convert.ToInt32(catRow["DirectPurchaseCount"]) + 1;
                if (isDonation) catRow["DonationCount"] = Convert.ToInt32(catRow["DonationCount"]) + 1;
            }

            lblDashTotalAssets.Text = total.ToString(CultureInfo.InvariantCulture);
            lblDashPurchaseBreakdown.Text = directCount + " Direct • " + donationCount + " Donation";
            lblDashUnderWarranty.Text = underWarranty.ToString(CultureInfo.InvariantCulture);
            lblDashExpiredWarranty.Text = expiredWarranty + " expired";
            lblDashOver5Years.Text = over5Years.ToString(CultureInfo.InvariantCulture);
            lblDashWithin5Years.Text = within5Years.ToString(CultureInfo.InvariantCulture);
            lblDashUnknownAge.Text = unknownAge + " no purchase date";

            gvDashCategorySummary.DataSource = summaryTable;
            gvDashCategorySummary.DataBind();
        }

        private static bool TryComputeWarrantyEndDate(DateTime purchaseDate, string warrantyPeriod, out DateTime warrantyEnd)
        {
            warrantyEnd = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(warrantyPeriod)) return false;

            var m = Regex.Match(warrantyPeriod.Trim(), @"^(\d+)\s*(y|yr|yrs|year|years|m|mo|mos|month|months|d|day|days)?\b", RegexOptions.IgnoreCase);
            if (!m.Success) return false;

            int val;
            if (!int.TryParse(m.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out val) || val <= 0)
                return false;

            string unit = m.Groups[2].Value.ToLowerInvariant();
            if (unit.StartsWith("m", StringComparison.Ordinal))
                warrantyEnd = purchaseDate.AddMonths(val).Date;
            else if (unit.StartsWith("d", StringComparison.Ordinal))
                warrantyEnd = purchaseDate.AddDays(val).Date;
            else
                warrantyEnd = purchaseDate.AddYears(val).Date;

            return true;
        }

        protected void btnFilterAssets_Click(object sender, EventArgs e)
        {
            HideAlert();
            BindAssetsGrid();
        }

        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            HideAlert();
            hdnKpiFilter.Value = string.Empty;
            if (ddlFilterDepartment.Items.Count > 0) ddlFilterDepartment.SelectedIndex = 0;
            if (ddlFilterCategory.Items.Count > 0) ddlFilterCategory.SelectedIndex = 0;
            if (ddlFilterPurchaseType.Items.Count > 0) ddlFilterPurchaseType.SelectedIndex = 0;
            if (ddlFilterStatus.Items.Count > 0) ddlFilterStatus.SelectedIndex = 0;
            BindAssetsGrid();
        }

        protected void btnSaveAsset_Click(object sender, EventArgs e)
        {
            HideAlert();
            int editId;
            int.TryParse(hdnEditAssetId.Value, out editId);

            int deptId;
            if (!int.TryParse(ddlAssetDepartment.SelectedValue, out deptId) || deptId <= 0)
            {
                ShowAlert("Please select a valid Department.", false);
                return;
            }
            if (editId > 0 ? !CanManageDepartmentId(deptId) : !CanAddDepartmentId(deptId))
            {
                ShowAlert("You are not authorized to perform this action for the selected department.", false);
                return;
            }

            string category = ddlAssetCategory.SelectedValue;
            if (string.IsNullOrWhiteSpace(category))
            {
                ShowAlert("Please select an Item Category.", false);
                return;
            }
            string purchaseType = ddlPurchaseType.SelectedValue;
            if (string.IsNullOrWhiteSpace(purchaseType))
            {
                ShowAlert("Please select a Purchase Type.", false);
                return;
            }
            string suffix = (txtAssetSuffix.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(suffix))
            {
                ShowAlert("Please enter the COM / Asset Number.", false);
                return;
            }
            string prefix = ResolveCategoryPrefix(category);
            string fullAssetCode = suffix.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? prefix + suffix.Substring(prefix.Length).TrimStart('-')
                : prefix + suffix.TrimStart('-');
            if (fullAssetCode.Length > 60)
            {
                ShowAlert("COM / Asset Number is too long (maximum 60 characters).", false);
                return;
            }
            string makeName = (ddlMake.SelectedValue ?? string.Empty).Trim();
            string modelName = (ddlModel.SelectedValue ?? string.Empty).Trim();
            string serialNumber = (txtSerialNumber.Text ?? string.Empty).Trim();
            string companyName = (ddlCompany.SelectedValue ?? string.Empty).Trim();
            string warrantyPeriod = (txtWarrantyPeriod.Text ?? string.Empty).Trim();
            string assetStatus = (ddlAssetStatus.SelectedValue ?? string.Empty).Trim();
            DateTime? purchaseDate = null;
            string pdText = (txtPurchaseDate.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(pdText))
            {
                DateTime pd;
                if (!DateTime.TryParseExact(pdText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out pd) && !DateTime.TryParse(pdText, out pd))
                {
                    ShowAlert("Please enter a valid Purchase Date.", false);
                    return;
                }
                purchaseDate = pd.Date;
            }

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                if (editId > 0)
                {
                    using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                    {
                        chk.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                        object existingDeptObj = chk.ExecuteScalar();
                        if (existingDeptObj == null || existingDeptObj == DBNull.Value)
                        {
                            ShowAlert("Asset record not found.", false);
                            return;
                        }
                        int existingDeptId = Convert.ToInt32(existingDeptObj);
                        if (!CanManageDepartmentId(existingDeptId))
                        {
                            ShowAlert("Access denied: you cannot edit assets belonging to another department.", false);
                            return;
                        }
                    }
                }

                using (var dupCmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Asset_Registry_Items WHERE AssetCode = @code AND AssetID <> @id;", con))
                {
                    dupCmd.Parameters.Add("@code", SqlDbType.NVarChar, 60).Value = fullAssetCode;
                    dupCmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                    if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                    {
                        ShowAlert("An asset with COM / Asset Number '" + fullAssetCode + "' already exists.", false);
                        return;
                    }
                }

                string sql = editId > 0
                    ? @"UPDATE dbo.Asset_Registry_Items
                        SET DepartmentID = @dept, AssetCode = @code, AssetName = @cat, AssetCategory = @cat, PurchaseType = @pt,
                            MakeName = @make, ModelName = @model, SerialNumber = @serial, CompanyName = @company,
                            PurchaseDate = @pdate, WarrantyPeriod = @warranty, AssetStatus = @astatus,
                            ModifiedByNIC = @nic, ModifiedByName = @actor, ModifiedUtc = SYSUTCDATETIME()
                        WHERE AssetID = @id;
                        SELECT @id;"
                    : @"INSERT INTO dbo.Asset_Registry_Items
                            (DepartmentID, BaseShipName, AssetCode, AssetName, AssetCategory, PurchaseType, MakeName, ModelName, SerialNumber, CompanyName, PurchaseDate, WarrantyPeriod, AssetStatus, Quantity, UnitValue, ConditionStatus, CreatedByNIC, CreatedByName)
                        VALUES
                            (@dept, N'Not Allocated', @code, @cat, @cat, @pt, @make, @model, @serial, @company, @pdate, @warranty, @astatus, 1, 0, N'Serviceable', @nic, @actor);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int savedAssetId = editId;
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@dept", SqlDbType.Int).Value = deptId;
                    cmd.Parameters.Add("@code", SqlDbType.NVarChar, 60).Value = fullAssetCode;
                    cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 100).Value = category;
                    cmd.Parameters.Add("@pt", SqlDbType.NVarChar, 100).Value = purchaseType;
                    cmd.Parameters.Add("@make", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(makeName) ? (object)DBNull.Value : makeName;
                    cmd.Parameters.Add("@model", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(modelName) ? (object)DBNull.Value : modelName;
                    cmd.Parameters.Add("@serial", SqlDbType.NVarChar, 120).Value = string.IsNullOrEmpty(serialNumber) ? (object)DBNull.Value : serialNumber;
                    cmd.Parameters.Add("@company", SqlDbType.NVarChar, 120).Value = string.IsNullOrEmpty(companyName) ? (object)DBNull.Value : companyName;
                    cmd.Parameters.Add("@pdate", SqlDbType.Date).Value = purchaseDate.HasValue ? (object)purchaseDate.Value : DBNull.Value;
                    cmd.Parameters.Add("@warranty", SqlDbType.NVarChar, 60).Value = string.IsNullOrEmpty(warrantyPeriod) ? (object)DBNull.Value : warrantyPeriod;
                    cmd.Parameters.Add("@astatus", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(assetStatus) ? (object)DBNull.Value : assetStatus;
                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                    object idObj = cmd.ExecuteScalar();
                    if (idObj != null && idObj != DBNull.Value) savedAssetId = Convert.ToInt32(idObj);
                }

                ClearAssetForm();
                BindAssetsGrid();
                if (editId == 0 && savedAssetId > 0)
                {
                    hdnPostSaveAssetId.Value = savedAssetId.ToString(CultureInfo.InvariantCulture);
                    lblPostSaveAllocAsset.Text = Server.HtmlEncode(fullAssetCode + " (" + category + ")");
                    divPostSaveChoiceBtns.Visible = true;
                    divPostSaveBaseSelect.Visible = false;
                    pnlPostSaveAllocate.Visible = true;
                    ShowAlert("Asset record saved. Please choose whether to allocate a Base / Ship location below.", true);
                }
                else
                {
                    pnlPostSaveAllocate.Visible = false;
                    ShowAlert("Asset record saved successfully.", true);
                }
                return;
            }
        }

        protected void btnPostSaveAllocYes_Click(object sender, EventArgs e)
        {
            HideAlert();
            BindSimpleLookupDropdown(ddlPostSaveBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "-- Select Base / Ship --");
            BindPostSaveDeptDropdown();
            divPostSaveChoiceBtns.Visible = false;
            divPostSaveBaseSelect.Visible = true;
        }

        protected void ddlPostSaveBaseShip_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            BindPostSaveDeptDropdown();
        }

        private void BindPostSaveDeptDropdown()
        {
            EnsureUserDepartmentSetsLoaded();
            string selectedBase = (ddlPostSaveBaseShip.SelectedValue ?? string.Empty).Trim();
            int currentItemDeptId = 0;
            int assetId;
            if (int.TryParse(hdnPostSaveAssetId.Value, out assetId) && assetId > 0)
            {
                using (var con = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    con.Open();
                    object obj = cmd.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value) currentItemDeptId = Convert.ToInt32(obj);
                }
            }

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT DepartmentID, DepartmentName
FROM dbo.Asset_Departments
WHERE IsActive = 1
  AND (@bs = N'' OR ISNULL(BaseShipName, N'') = N'' OR BaseShipName = @bs)
ORDER BY SortOrder, DepartmentName;", con))
            {
                cmd.Parameters.Add("@bs", SqlDbType.NVarChar, 150).Value = selectedBase;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            ddlPostSaveDept.Items.Clear();
            ddlPostSaveDept.Items.Add(new ListItem("-- Keep Current Department --", "0"));
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["DepartmentID"]);
                if (IsSystemAdmin || _addableDeptIds.Contains(id) || _manageableDeptIds.Contains(id) || id == currentItemDeptId)
                    ddlPostSaveDept.Items.Add(new ListItem(Convert.ToString(r["DepartmentName"]), id.ToString(CultureInfo.InvariantCulture)));
            }
            if (currentItemDeptId > 0 && ddlPostSaveDept.Items.FindByValue(currentItemDeptId.ToString(CultureInfo.InvariantCulture)) != null)
                ddlPostSaveDept.SelectedValue = currentItemDeptId.ToString(CultureInfo.InvariantCulture);
        }

        protected void btnConfirmPostSaveAlloc_Click(object sender, EventArgs e)
        {
            HideAlert();
            int id;
            if (!int.TryParse(hdnPostSaveAssetId.Value, out id) || id <= 0)
            {
                pnlPostSaveAllocate.Visible = false;
                return;
            }
            string selectedBase = (ddlPostSaveBaseShip.SelectedValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(selectedBase))
            {
                ShowAlert("Please select a Base / Ship.", false);
                return;
            }
            int selectedDeptId;
            int.TryParse(ddlPostSaveDept.SelectedValue, out selectedDeptId);

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value)
                    {
                        pnlPostSaveAllocate.Visible = false;
                        return;
                    }
                    deptId = Convert.ToInt32(obj);
                }
                if (!CanAddDepartmentId(deptId) && !CanManageDepartmentId(deptId))
                {
                    ShowAlert("Access denied for this department.", false);
                    return;
                }
                int finalDeptId = selectedDeptId > 0 && (CanAddDepartmentId(selectedDeptId) || CanManageDepartmentId(selectedDeptId))
                    ? selectedDeptId
                    : deptId;

                using (var upd = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET BaseShipName = @baseShip, DepartmentID = @deptId, ModifiedByNIC = @nic, ModifiedByName = @actor, ModifiedUtc = SYSUTCDATETIME() WHERE AssetID = @id;", con))
                {
                    upd.Parameters.Add("@baseShip", SqlDbType.NVarChar, 150).Value = selectedBase;
                    upd.Parameters.Add("@deptId", SqlDbType.Int).Value = finalDeptId;
                    upd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    upd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    upd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    upd.ExecuteNonQuery();
                }
            }

            hdnPostSaveAssetId.Value = "0";
            pnlPostSaveAllocate.Visible = false;
            BindAssetsGrid();
            ShowAlert("Asset allocated to " + selectedBase + ".", true);
        }

        protected void btnPostSaveAllocNo_Click(object sender, EventArgs e)
        {
            HideAlert();
            int id;
            if (int.TryParse(hdnPostSaveAssetId.Value, out id) && id > 0)
            {
                using (var con = new SqlConnection(ConnectionString))
                using (var upd = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET BaseShipName = N'Not Allocated', ModifiedByNIC = @nic, ModifiedByName = @actor, ModifiedUtc = SYSUTCDATETIME() WHERE AssetID = @id;", con))
                {
                    upd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    upd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    upd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    con.Open();
                    upd.ExecuteNonQuery();
                }
            }
            hdnPostSaveAssetId.Value = "0";
            pnlPostSaveAllocate.Visible = false;
            BindAssetsGrid();
            ShowAlert("Asset location set as Not Allocated.", true);
        }

        protected void btnClearAsset_Click(object sender, EventArgs e)
        {
            HideAlert();
            ClearAssetForm();
        }

        private void ClearAssetForm()
        {
            hdnEditAssetId.Value = "0";
            lblAssetFormTitle.Text = "Add Asset Record";
            if (ddlAssetCategory.Items.Count > 0) ddlAssetCategory.SelectedIndex = 0;
            if (ddlPurchaseType.Items.Count > 0) ddlPurchaseType.SelectedIndex = 0;
            txtAssetSuffix.Text = string.Empty;
            if (ddlMake.Items.Count > 0) ddlMake.SelectedIndex = 0;
            if (ddlModel.Items.Count > 0) ddlModel.SelectedIndex = 0;
            txtSerialNumber.Text = string.Empty;
            if (ddlCompany.Items.Count > 0) ddlCompany.SelectedIndex = 0;
            txtPurchaseDate.Text = string.Empty;
            txtWarrantyPeriod.Text = string.Empty;
            if (ddlAssetStatus.Items.FindByValue("OP") != null)
                ddlAssetStatus.SelectedValue = "OP";
            else if (ddlAssetStatus.Items.Count > 0)
                ddlAssetStatus.SelectedIndex = 0;
            UpdateAssetPrefixLabel();
        }

        protected void gvAssets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideAlert();
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value) return;
                    deptId = Convert.ToInt32(obj);
                }

                if (e.CommandName == "EditAsset")
                {
                    if (!CanManageDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you can only edit assets in your authorized department(s).", false);
                        return;
                    }
                    using (var cmd = new SqlCommand(@"SELECT DepartmentID, ISNULL(BaseShipName, N'') AS BaseShipName, AssetCode, AssetCategory,
                        ISNULL(PurchaseType, N'') AS PurchaseType, ISNULL(MakeName, N'') AS MakeName,
                        ISNULL(ModelName, N'') AS ModelName, ISNULL(SerialNumber, N'') AS SerialNumber,
                        ISNULL(CompanyName, N'') AS CompanyName, PurchaseDate, ISNULL(WarrantyPeriod, N'') AS WarrantyPeriod,
                        ISNULL(AssetStatus, N'') AS AssetStatus
                        FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnEditAssetId.Value = Convert.ToString(id);
                                lblAssetFormTitle.Text = "Edit Asset Record";
                                string dStr = Convert.ToString(r["DepartmentID"]);
                                if (ddlAssetDepartment.Items.FindByValue(dStr) != null)
                                    ddlAssetDepartment.SelectedValue = dStr;
                                string cat = Convert.ToString(r["AssetCategory"]);
                                SelectOrInsertDropdownValue(ddlAssetCategory, cat);
                                SelectOrInsertDropdownValue(ddlPurchaseType, Convert.ToString(r["PurchaseType"]));
                                SelectOrInsertDropdownValue(ddlMake, Convert.ToString(r["MakeName"]));
                                SelectOrInsertDropdownValue(ddlModel, Convert.ToString(r["ModelName"]));
                                txtSerialNumber.Text = Convert.ToString(r["SerialNumber"]);
                                SelectOrInsertDropdownValue(ddlCompany, Convert.ToString(r["CompanyName"]));
                                txtPurchaseDate.Text = r["PurchaseDate"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToDateTime(r["PurchaseDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                txtWarrantyPeriod.Text = Convert.ToString(r["WarrantyPeriod"]);
                                SelectOrInsertDropdownValue(ddlAssetStatus, Convert.ToString(r["AssetStatus"]));

                                string catPrefix = ResolveCategoryPrefix(cat);
                                lblAssetPrefix.Text = catPrefix;
                                string code = Convert.ToString(r["AssetCode"]);
                                if (!string.IsNullOrEmpty(code) && code.StartsWith(catPrefix, StringComparison.OrdinalIgnoreCase))
                                    txtAssetSuffix.Text = code.Substring(catPrefix.Length);
                                else
                                    txtAssetSuffix.Text = code;
                            }
                        }
                    }
                    return;
                }

                if (e.CommandName == "PlaceG47")
                {
                    if (!CanManageDepartmentId(deptId) && !CanDeleteDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you do not have permission to place G47 for this department.", false);
                        return;
                    }
                    using (var cmd = new SqlCommand("SELECT AssetCode, AssetCategory, ISNULL(G47RefNo, N'') AS G47RefNo, G47Date, ISNULL(G47Remarks, N'') AS G47Remarks FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnG47AssetId.Value = Convert.ToString(id);
                                lblG47ItemInfo.Text = Server.HtmlEncode(Convert.ToString(r["AssetCode"]) + " (" + Convert.ToString(r["AssetCategory"]) + ")");
                                txtG47RefNo.Text = Convert.ToString(r["G47RefNo"]);
                                txtG47Date.Text = r["G47Date"] == DBNull.Value
                                    ? DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                                    : Convert.ToDateTime(r["G47Date"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                txtG47Remarks.Text = Convert.ToString(r["G47Remarks"]);
                                pnlPlaceG47.Visible = true;
                            }
                        }
                    }
                    return;
                }

                if (e.CommandName == "DeleteAsset")
                {
                    if (!CanDeleteDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you do not have delete permission for this department.", false);
                        return;
                    }
                    using (var del = new SqlCommand("DELETE FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                    {
                        del.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        del.ExecuteNonQuery();
                    }
                    if (hdnEditAssetId.Value == Convert.ToString(id)) ClearAssetForm();
                    if (hdnG47AssetId.Value == Convert.ToString(id))
                    {
                        hdnG47AssetId.Value = "0";
                        pnlPlaceG47.Visible = false;
                    }
                    BindAssetsGrid();
                    ShowAlert("Asset record deleted.", true);
                }
            }
        }

        protected void btnConfirmG47_Click(object sender, EventArgs e)
        {
            HideAlert();
            int id;
            if (!int.TryParse(hdnG47AssetId.Value, out id) || id <= 0)
            {
                pnlPlaceG47.Visible = false;
                return;
            }

            DateTime g47Date;
            string dtText = (txtG47Date.Text ?? string.Empty).Trim();
            if (!DateTime.TryParseExact(dtText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out g47Date) && !DateTime.TryParse(dtText, out g47Date))
            {
                ShowAlert("Please enter a valid G47 Date.", false);
                return;
            }

            string refNo = (txtG47RefNo.Text ?? string.Empty).Trim();
            string remarks = (txtG47Remarks.Text ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value)
                    {
                        ShowAlert("Asset record not found.", false);
                        pnlPlaceG47.Visible = false;
                        return;
                    }
                    deptId = Convert.ToInt32(obj);
                }

                if (!CanManageDepartmentId(deptId) && !CanDeleteDepartmentId(deptId))
                {
                    ShowAlert("Access denied: you do not have permission to place G47 for this department.", false);
                    return;
                }

                using (var upd = new SqlCommand(@"
UPDATE dbo.Asset_Registry_Items
SET IsWrittenOff = 1,
    AssetStatus = N'G47 Action',
    G47RefNo = @refNo,
    G47Date = @g47Date,
    G47Remarks = @remarks,
    G47PlacedByName = @actor,
    G47PlacedUtc = SYSUTCDATETIME(),
    ModifiedByNIC = @nic,
    ModifiedByName = @actor,
    ModifiedUtc = SYSUTCDATETIME()
WHERE AssetID = @id;", con))
                {
                    upd.Parameters.Add("@refNo", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(refNo) ? (object)DBNull.Value : refNo;
                    upd.Parameters.Add("@g47Date", SqlDbType.Date).Value = g47Date.Date;
                    upd.Parameters.Add("@remarks", SqlDbType.NVarChar, 500).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                    upd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    upd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    upd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    upd.ExecuteNonQuery();
                }
            }

            hdnG47AssetId.Value = "0";
            txtG47RefNo.Text = string.Empty;
            txtG47Date.Text = string.Empty;
            txtG47Remarks.Text = string.Empty;
            pnlPlaceG47.Visible = false;
            BindAssetsGrid();
            ShowAlert("G47 (Write-Off) placed for the selected item.", true);
        }

        protected void btnCancelG47_Click(object sender, EventArgs e)
        {
            HideAlert();
            hdnG47AssetId.Value = "0";
            txtG47RefNo.Text = string.Empty;
            txtG47Date.Text = string.Empty;
            txtG47Remarks.Text = string.Empty;
            pnlPlaceG47.Visible = false;
        }

        private void BindAdminLists()
        {
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                DataTable dtDepts = new DataTable();
                using (var da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName, ISNULL(BaseShipName, N'') AS BaseShipName, SortOrder, IsActive FROM dbo.Asset_Departments ORDER BY SortOrder, DepartmentName;", con))
                    da.Fill(dtDepts);
                gvDepartments.DataSource = dtDepts;
                gvDepartments.DataBind();

                string prevDeptBase = ddlDeptBaseShip.SelectedValue;
                BindSimpleLookupDropdown(ddlDeptBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "-- All Bases / Ships --");
                if (!string.IsNullOrEmpty(prevDeptBase) && ddlDeptBaseShip.Items.FindByValue(prevDeptBase) != null)
                    ddlDeptBaseShip.SelectedValue = prevDeptBase;

                DataTable dtCats = new DataTable();
                using (var daC = new SqlDataAdapter("SELECT CategoryID, CategoryName, ISNULL(CodePrefix, N'') AS CodePrefix, SortOrder, IsActive FROM dbo.Asset_Categories ORDER BY SortOrder, CategoryName;", con))
                    daC.Fill(dtCats);
                gvCategories.DataSource = dtCats;
                gvCategories.DataBind();

                DataTable dtPT = new DataTable();
                using (var daPT = new SqlDataAdapter("SELECT PurchaseTypeID, PurchaseTypeName, SortOrder, IsActive FROM dbo.Asset_Purchase_Types ORDER BY SortOrder, PurchaseTypeName;", con))
                    daPT.Fill(dtPT);
                gvPurchaseTypes.DataSource = dtPT;
                gvPurchaseTypes.DataBind();

                BindLookupAdminGrid(con, gvMakes, "dbo.Asset_Makes", "MakeID", "MakeName");
                BindLookupAdminGrid(con, gvModels, "dbo.Asset_Models", "ModelID", "ModelName");
                BindLookupAdminGrid(con, gvCompanies, "dbo.Asset_Companies", "CompanyID", "CompanyName");
                BindLookupAdminGrid(con, gvStatuses, "dbo.Asset_Statuses", "StatusID", "StatusName");
                BindLookupAdminGrid(con, gvBaseShips, "dbo.Asset_Bases_Ships", "BaseShipID", "BaseShipName");

                ddlAssignDept.Items.Clear();
                ddlAssignDept.Items.Add(new ListItem("All Departments (Holistic / Total View)", "0"));
                foreach (DataRow r in dtDepts.Rows)
                {
                    if (Convert.ToBoolean(r["IsActive"]))
                        ddlAssignDept.Items.Add(new ListItem(Convert.ToString(r["DepartmentName"]), Convert.ToString(r["DepartmentID"])));
                }

                DataTable dtUsers = new DataTable();
                using (var daU = new SqlDataAdapter("SELECT NIC_Number, ISNULL(Name_with_Initials, Login_ID) + N' (' + ISNULL(Login_ID, NIC_Number) + N')' AS UserDisplay FROM dbo.Member_Sign_Up WHERE U_Status = 'Active' ORDER BY Name_with_Initials, Login_ID;", con))
                    daU.Fill(dtUsers);
                ddlAssignUser.Items.Clear();
                foreach (DataRow r in dtUsers.Rows)
                {
                    ddlAssignUser.Items.Add(new ListItem(Convert.ToString(r["UserDisplay"]), Convert.ToString(r["NIC_Number"])));
                }

                DataTable dtAccess = new DataTable();
                using (var daA = new SqlDataAdapter(@"
SELECT CAST(a.AccessID AS NVARCHAR(50)) AS AccessKey,
       a.AccessID,
       N'DEPT' AS AccessType,
       a.NIC_Number,
       d.DepartmentName,
       a.CanView,
       ISNULL(a.CanAdd, 0) AS CanAdd,
       a.CanManage,
       ISNULL(a.CanDelete, a.CanManage) AS CanDelete,
       ISNULL(m.Name_with_Initials, m.Login_ID) + N' (' + ISNULL(m.Login_ID, a.NIC_Number) + N')' AS UserDisplay
FROM dbo.Asset_User_Department_Access a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
LEFT JOIN dbo.Member_Sign_Up m ON m.NIC_Number = a.NIC_Number
UNION ALL
SELECT N'TOTAL:' + p.NIC_Number AS AccessKey,
       0 AS AccessID,
       N'TOTAL' AS AccessType,
       p.NIC_Number,
       N'All Departments (Holistic View)' AS DepartmentName,
       CAST(1 AS BIT) AS CanView,
       CAST(0 AS BIT) AS CanAdd,
       CAST(0 AS BIT) AS CanManage,
       CAST(0 AS BIT) AS CanDelete,
       ISNULL(m.Name_with_Initials, m.Login_ID) + N' (' + ISNULL(m.Login_ID, p.NIC_Number) + N')' AS UserDisplay
FROM dbo.UserPagePermissions p
LEFT JOIN dbo.Member_Sign_Up m ON m.NIC_Number = p.NIC_Number
WHERE p.PageUrl = N'/Asset_Total_View' AND p.AllowAccess = 1
ORDER BY UserDisplay, DepartmentName;", con))
                    daA.Fill(dtAccess);
                gvUserDeptAccess.DataSource = dtAccess;
                gvUserDeptAccess.DataBind();
            }
        }

        protected void btnSaveDept_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsSystemAdmin) return;
            string name = (txtDeptName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert("Department Name is required.", false);
                return;
            }
            int order;
            if (!int.TryParse((txtDeptOrder.Text ?? string.Empty).Trim(), out order)) order = 10;
            string deptBaseShip = (ddlDeptBaseShip.SelectedValue ?? string.Empty).Trim();
            int editId;
            int.TryParse(hdnEditDeptId.Value, out editId);

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string sql = editId > 0
                        ? "UPDATE dbo.Asset_Departments SET DepartmentName = @name, BaseShipName = @baseShip, SortOrder = @ord WHERE DepartmentID = @id;"
                        : "INSERT INTO dbo.Asset_Departments (DepartmentName, BaseShipName, SortOrder, IsActive, CreatedByName) VALUES (@name, @baseShip, @ord, 1, @actor);";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
                        cmd.Parameters.Add("@baseShip", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(deptBaseShip) ? (object)DBNull.Value : deptBaseShip;
                        cmd.Parameters.Add("@ord", SqlDbType.Int).Value = order;
                        cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                        if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                        cmd.ExecuteNonQuery();
                    }
                }
                hdnEditDeptId.Value = "0";
                txtDeptName.Text = string.Empty;
                txtDeptOrder.Text = "10";
                if (ddlDeptBaseShip.Items.Count > 0) ddlDeptBaseShip.SelectedIndex = 0;
                BindAdminLists();
                LoadDepartmentDropdowns();
                ShowAlert("Department saved.", true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowAlert("A department with that name already exists.", false);
            }
        }

        protected void btnClearDept_Click(object sender, EventArgs e)
        {
            hdnEditDeptId.Value = "0";
            txtDeptName.Text = string.Empty;
            txtDeptOrder.Text = "10";
            if (ddlDeptBaseShip.Items.Count > 0) ddlDeptBaseShip.SelectedIndex = 0;
        }

        protected void gvDepartments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!IsSystemAdmin) return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                if (e.CommandName == "EditDept")
                {
                    using (var cmd = new SqlCommand("SELECT DepartmentName, ISNULL(BaseShipName, N'') AS BaseShipName, SortOrder FROM dbo.Asset_Departments WHERE DepartmentID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnEditDeptId.Value = Convert.ToString(id);
                                txtDeptName.Text = Convert.ToString(r["DepartmentName"]);
                                txtDeptOrder.Text = Convert.ToString(r["SortOrder"]);
                                SelectOrInsertDropdownValue(ddlDeptBaseShip, Convert.ToString(r["BaseShipName"]));
                            }
                        }
                    }
                    return;
                }
                if (e.CommandName == "ToggleDept")
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.Asset_Departments SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE DepartmentID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            BindAdminLists();
            LoadDepartmentDropdowns();
            ShowAlert("Department status updated.", true);
        }

        protected void btnSaveCat_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsSystemAdmin) return;
            string name = (txtCatName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert("Category Name is required.", false);
                return;
            }
            string prefix = NormalizePrefix(txtCatPrefix.Text, name);
            int order;
            if (!int.TryParse((txtCatOrder.Text ?? string.Empty).Trim(), out order)) order = 10;
            int editId;
            int.TryParse(hdnEditCatId.Value, out editId);

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string oldName = null;
                    if (editId > 0)
                    {
                        using (var getOld = new SqlCommand("SELECT CategoryName FROM dbo.Asset_Categories WHERE CategoryID = @id;", con))
                        {
                            getOld.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                            oldName = Convert.ToString(getOld.ExecuteScalar());
                        }
                    }

                    string sql = editId > 0
                        ? "UPDATE dbo.Asset_Categories SET CategoryName = @name, CodePrefix = @prefix, SortOrder = @ord WHERE CategoryID = @id;"
                        : "INSERT INTO dbo.Asset_Categories (CategoryName, CodePrefix, SortOrder, IsActive, CreatedByName) VALUES (@name, @prefix, @ord, 1, @actor);";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                        cmd.Parameters.Add("@prefix", SqlDbType.NVarChar, 30).Value = prefix;
                        cmd.Parameters.Add("@ord", SqlDbType.Int).Value = order;
                        cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                        if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                        cmd.ExecuteNonQuery();
                    }

                    if (editId > 0 && !string.IsNullOrEmpty(oldName) && !string.Equals(oldName, name, StringComparison.Ordinal))
                    {
                        using (var updItems = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET AssetCategory = @newName, AssetName = CASE WHEN AssetName = @oldName THEN @newName ELSE AssetName END WHERE AssetCategory = @oldName;", con))
                        {
                            updItems.Parameters.Add("@newName", SqlDbType.NVarChar, 100).Value = name;
                            updItems.Parameters.Add("@oldName", SqlDbType.NVarChar, 100).Value = oldName;
                            updItems.ExecuteNonQuery();
                        }
                    }
                }
                hdnEditCatId.Value = "0";
                txtCatName.Text = string.Empty;
                txtCatPrefix.Text = string.Empty;
                txtCatOrder.Text = "10";
                BindAdminLists();
                LoadCategoryDropdowns();
                BindAssetsGrid();
                ShowAlert("Item category saved.", true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowAlert("An item category with that name already exists.", false);
            }
        }

        protected void btnClearCat_Click(object sender, EventArgs e)
        {
            hdnEditCatId.Value = "0";
            txtCatName.Text = string.Empty;
            txtCatPrefix.Text = string.Empty;
            txtCatOrder.Text = "10";
        }

        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!IsSystemAdmin) return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                if (e.CommandName == "EditCat")
                {
                    using (var cmd = new SqlCommand("SELECT CategoryName, ISNULL(CodePrefix, N'') AS CodePrefix, SortOrder FROM dbo.Asset_Categories WHERE CategoryID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnEditCatId.Value = Convert.ToString(id);
                                txtCatName.Text = Convert.ToString(r["CategoryName"]);
                                txtCatPrefix.Text = Convert.ToString(r["CodePrefix"]);
                                txtCatOrder.Text = Convert.ToString(r["SortOrder"]);
                            }
                        }
                    }
                    return;
                }
                if (e.CommandName == "ToggleCat")
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.Asset_Categories SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE CategoryID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    BindAdminLists();
                    LoadCategoryDropdowns();
                    ShowAlert("Item category status updated.", true);
                    return;
                }
                if (e.CommandName == "DeleteCat")
                {
                    string catName = null;
                    using (var getCmd = new SqlCommand("SELECT CategoryName FROM dbo.Asset_Categories WHERE CategoryID = @id;", con))
                    {
                        getCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        catName = Convert.ToString(getCmd.ExecuteScalar());
                    }
                    if (!string.IsNullOrEmpty(catName))
                    {
                        using (var chkCmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Asset_Registry_Items WHERE AssetCategory = @name;", con))
                        {
                            chkCmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = catName;
                            int usedCount = Convert.ToInt32(chkCmd.ExecuteScalar());
                            if (usedCount > 0)
                            {
                                ShowAlert("Cannot delete this category because it is used by existing asset records. You can disable it instead.", false);
                                return;
                            }
                        }
                    }
                    using (var delCmd = new SqlCommand("DELETE FROM dbo.Asset_Categories WHERE CategoryID = @id;", con))
                    {
                        delCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delCmd.ExecuteNonQuery();
                    }
                    if (hdnEditCatId.Value == Convert.ToString(id))
                    {
                        hdnEditCatId.Value = "0";
                        txtCatName.Text = string.Empty;
                        txtCatOrder.Text = "10";
                    }
                    BindAdminLists();
                    LoadCategoryDropdowns();
                    ShowAlert("Item category deleted.", true);
                }
            }
        }

        protected void btnSavePurchaseType_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsSystemAdmin) return;
            string name = (txtPurchaseTypeName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert("Purchase Type is required.", false);
                return;
            }
            int order;
            if (!int.TryParse((txtPurchaseTypeOrder.Text ?? string.Empty).Trim(), out order)) order = 10;
            int editId;
            int.TryParse(hdnEditPurchaseTypeId.Value, out editId);

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string oldName = null;
                    if (editId > 0)
                    {
                        using (var getOld = new SqlCommand("SELECT PurchaseTypeName FROM dbo.Asset_Purchase_Types WHERE PurchaseTypeID = @id;", con))
                        {
                            getOld.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                            oldName = Convert.ToString(getOld.ExecuteScalar());
                        }
                    }

                    string sql = editId > 0
                        ? "UPDATE dbo.Asset_Purchase_Types SET PurchaseTypeName = @name, SortOrder = @ord WHERE PurchaseTypeID = @id;"
                        : "INSERT INTO dbo.Asset_Purchase_Types (PurchaseTypeName, SortOrder, IsActive, CreatedByName) VALUES (@name, @ord, 1, @actor);";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                        cmd.Parameters.Add("@ord", SqlDbType.Int).Value = order;
                        cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                        if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                        cmd.ExecuteNonQuery();
                    }

                    if (editId > 0 && !string.IsNullOrEmpty(oldName) && !string.Equals(oldName, name, StringComparison.Ordinal))
                    {
                        using (var updItems = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET PurchaseType = @newName WHERE PurchaseType = @oldName;", con))
                        {
                            updItems.Parameters.Add("@newName", SqlDbType.NVarChar, 100).Value = name;
                            updItems.Parameters.Add("@oldName", SqlDbType.NVarChar, 100).Value = oldName;
                            updItems.ExecuteNonQuery();
                        }
                    }
                }
                hdnEditPurchaseTypeId.Value = "0";
                txtPurchaseTypeName.Text = string.Empty;
                txtPurchaseTypeOrder.Text = "10";
                BindAdminLists();
                LoadPurchaseTypeDropdowns();
                BindAssetsGrid();
                ShowAlert("Purchase type saved.", true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowAlert("A purchase type with that name already exists.", false);
            }
        }

        protected void btnClearPurchaseType_Click(object sender, EventArgs e)
        {
            hdnEditPurchaseTypeId.Value = "0";
            txtPurchaseTypeName.Text = string.Empty;
            txtPurchaseTypeOrder.Text = "10";
        }

        protected void gvPurchaseTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!IsSystemAdmin) return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                if (e.CommandName == "EditPurchaseType")
                {
                    using (var cmd = new SqlCommand("SELECT PurchaseTypeName, SortOrder FROM dbo.Asset_Purchase_Types WHERE PurchaseTypeID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnEditPurchaseTypeId.Value = Convert.ToString(id);
                                txtPurchaseTypeName.Text = Convert.ToString(r["PurchaseTypeName"]);
                                txtPurchaseTypeOrder.Text = Convert.ToString(r["SortOrder"]);
                            }
                        }
                    }
                    return;
                }
                if (e.CommandName == "TogglePurchaseType")
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.Asset_Purchase_Types SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE PurchaseTypeID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    BindAdminLists();
                    LoadPurchaseTypeDropdowns();
                    ShowAlert("Purchase type status updated.", true);
                    return;
                }
                if (e.CommandName == "DeletePurchaseType")
                {
                    string ptName = null;
                    using (var getCmd = new SqlCommand("SELECT PurchaseTypeName FROM dbo.Asset_Purchase_Types WHERE PurchaseTypeID = @id;", con))
                    {
                        getCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        ptName = Convert.ToString(getCmd.ExecuteScalar());
                    }
                    if (!string.IsNullOrEmpty(ptName))
                    {
                        using (var chkCmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Asset_Registry_Items WHERE PurchaseType = @name;", con))
                        {
                            chkCmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = ptName;
                            int usedCount = Convert.ToInt32(chkCmd.ExecuteScalar());
                            if (usedCount > 0)
                            {
                                ShowAlert("Cannot delete this purchase type because it is used by existing asset records. You can disable it instead.", false);
                                return;
                            }
                        }
                    }
                    using (var delCmd = new SqlCommand("DELETE FROM dbo.Asset_Purchase_Types WHERE PurchaseTypeID = @id;", con))
                    {
                        delCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delCmd.ExecuteNonQuery();
                    }
                    if (hdnEditPurchaseTypeId.Value == Convert.ToString(id))
                    {
                        hdnEditPurchaseTypeId.Value = "0";
                        txtPurchaseTypeName.Text = string.Empty;
                        txtPurchaseTypeOrder.Text = "10";
                    }
                    BindAdminLists();
                    LoadPurchaseTypeDropdowns();
                    ShowAlert("Purchase type deleted.", true);
                }
            }
        }

        private static void SelectOrInsertDropdownValue(DropDownList ddl, string val)
        {
            if (string.IsNullOrEmpty(val))
            {
                if (ddl.Items.Count > 0) ddl.SelectedIndex = 0;
                return;
            }
            if (ddl.Items.FindByValue(val) == null)
                ddl.Items.Add(new ListItem(val, val));
            ddl.SelectedValue = val;
        }

        private static void BindLookupAdminGrid(SqlConnection con, GridView gv, string tableName, string idCol, string nameCol)
        {
            DataTable dt = new DataTable();
            using (var da = new SqlDataAdapter("SELECT " + idCol + ", " + nameCol + ", SortOrder, IsActive FROM " + tableName + " ORDER BY SortOrder, " + nameCol + ";", con))
                da.Fill(dt);
            gv.DataSource = dt;
            gv.DataBind();
        }

        private void SaveLookupCrud(string tableName, string idCol, string nameCol, string itemCol, int maxLen, string label, HiddenField hdnId, TextBox txtName, TextBox txtOrder)
        {
            HideAlert();
            if (!IsSystemAdmin) return;
            string name = (txtName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert(label + " name is required.", false);
                return;
            }
            int order;
            if (!int.TryParse((txtOrder.Text ?? string.Empty).Trim(), out order)) order = 10;
            int editId;
            int.TryParse(hdnId.Value, out editId);

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string oldName = null;
                    if (editId > 0)
                    {
                        using (var getOld = new SqlCommand("SELECT " + nameCol + " FROM " + tableName + " WHERE " + idCol + " = @id;", con))
                        {
                            getOld.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                            oldName = Convert.ToString(getOld.ExecuteScalar());
                        }
                    }

                    string sql = editId > 0
                        ? "UPDATE " + tableName + " SET " + nameCol + " = @name, SortOrder = @ord WHERE " + idCol + " = @id;"
                        : "INSERT INTO " + tableName + " (" + nameCol + ", SortOrder, IsActive, CreatedByName) VALUES (@name, @ord, 1, @actor);";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, maxLen).Value = name;
                        cmd.Parameters.Add("@ord", SqlDbType.Int).Value = order;
                        cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                        if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                        cmd.ExecuteNonQuery();
                    }

                    if (editId > 0 && !string.IsNullOrEmpty(oldName) && !string.Equals(oldName, name, StringComparison.Ordinal))
                    {
                        using (var updItems = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET " + itemCol + " = @newName WHERE " + itemCol + " = @oldName;", con))
                        {
                            updItems.Parameters.Add("@newName", SqlDbType.NVarChar, maxLen).Value = name;
                            updItems.Parameters.Add("@oldName", SqlDbType.NVarChar, maxLen).Value = oldName;
                            updItems.ExecuteNonQuery();
                        }
                    }
                }
                hdnId.Value = "0";
                txtName.Text = string.Empty;
                txtOrder.Text = "10";
                BindAdminLists();
                LoadMakeModelCompanyDropdowns();
                BindAssetsGrid();
                ShowAlert(label + " saved.", true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowAlert(label + " with that name already exists.", false);
            }
        }

        private void HandleLookupRowCommand(GridViewCommandEventArgs e, string tableName, string idCol, string nameCol, string itemCol, int maxLen, string label, HiddenField hdnId, TextBox txtName, TextBox txtOrder)
        {
            if (!IsSystemAdmin) return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                if (e.CommandName == "EditItem")
                {
                    using (var cmd = new SqlCommand("SELECT " + nameCol + ", SortOrder FROM " + tableName + " WHERE " + idCol + " = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnId.Value = Convert.ToString(id);
                                txtName.Text = Convert.ToString(r[nameCol]);
                                txtOrder.Text = Convert.ToString(r["SortOrder"]);
                            }
                        }
                    }
                    return;
                }
                if (e.CommandName == "ToggleItem")
                {
                    using (var cmd = new SqlCommand("UPDATE " + tableName + " SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE " + idCol + " = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    BindAdminLists();
                    LoadMakeModelCompanyDropdowns();
                    ShowAlert(label + " status updated.", true);
                    return;
                }
                if (e.CommandName == "DeleteItem")
                {
                    string itemName = null;
                    using (var getCmd = new SqlCommand("SELECT " + nameCol + " FROM " + tableName + " WHERE " + idCol + " = @id;", con))
                    {
                        getCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        itemName = Convert.ToString(getCmd.ExecuteScalar());
                    }
                    if (!string.IsNullOrEmpty(itemName))
                    {
                        using (var chkCmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Asset_Registry_Items WHERE " + itemCol + " = @name;", con))
                        {
                            chkCmd.Parameters.Add("@name", SqlDbType.NVarChar, maxLen).Value = itemName;
                            if (Convert.ToInt32(chkCmd.ExecuteScalar()) > 0)
                            {
                                ShowAlert("Cannot delete this " + label.ToLowerInvariant() + " because it is used by existing asset records. You can disable it instead.", false);
                                return;
                            }
                        }
                    }
                    using (var delCmd = new SqlCommand("DELETE FROM " + tableName + " WHERE " + idCol + " = @id;", con))
                    {
                        delCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delCmd.ExecuteNonQuery();
                    }
                    if (hdnId.Value == Convert.ToString(id))
                    {
                        hdnId.Value = "0";
                        txtName.Text = string.Empty;
                        txtOrder.Text = "10";
                    }
                    BindAdminLists();
                    LoadMakeModelCompanyDropdowns();
                    ShowAlert(label + " deleted.", true);
                }
            }
        }

        protected void btnSaveMake_Click(object sender, EventArgs e)
        {
            SaveLookupCrud("dbo.Asset_Makes", "MakeID", "MakeName", "MakeName", 100, "Make", hdnEditMakeId, txtMakeName, txtMakeOrder);
        }

        protected void btnClearMake_Click(object sender, EventArgs e)
        {
            hdnEditMakeId.Value = "0";
            txtMakeName.Text = string.Empty;
            txtMakeOrder.Text = "10";
        }

        protected void gvMakes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HandleLookupRowCommand(e, "dbo.Asset_Makes", "MakeID", "MakeName", "MakeName", 100, "Make", hdnEditMakeId, txtMakeName, txtMakeOrder);
        }

        protected void btnSaveModel_Click(object sender, EventArgs e)
        {
            SaveLookupCrud("dbo.Asset_Models", "ModelID", "ModelName", "ModelName", 100, "Model", hdnEditModelId, txtModelName, txtModelOrder);
        }

        protected void btnClearModel_Click(object sender, EventArgs e)
        {
            hdnEditModelId.Value = "0";
            txtModelName.Text = string.Empty;
            txtModelOrder.Text = "10";
        }

        protected void gvModels_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HandleLookupRowCommand(e, "dbo.Asset_Models", "ModelID", "ModelName", "ModelName", 100, "Model", hdnEditModelId, txtModelName, txtModelOrder);
        }

        protected void btnSaveCompany_Click(object sender, EventArgs e)
        {
            SaveLookupCrud("dbo.Asset_Companies", "CompanyID", "CompanyName", "CompanyName", 120, "Company", hdnEditCompanyId, txtCompanyName, txtCompanyOrder);
        }

        protected void btnClearCompany_Click(object sender, EventArgs e)
        {
            hdnEditCompanyId.Value = "0";
            txtCompanyName.Text = string.Empty;
            txtCompanyOrder.Text = "10";
        }

        protected void gvCompanies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HandleLookupRowCommand(e, "dbo.Asset_Companies", "CompanyID", "CompanyName", "CompanyName", 120, "Company", hdnEditCompanyId, txtCompanyName, txtCompanyOrder);
        }

        protected void btnSaveStatus_Click(object sender, EventArgs e)
        {
            SaveLookupCrud("dbo.Asset_Statuses", "StatusID", "StatusName", "AssetStatus", 100, "Item Status", hdnEditStatusId, txtStatusName, txtStatusOrder);
        }

        protected void btnClearStatus_Click(object sender, EventArgs e)
        {
            hdnEditStatusId.Value = "0";
            txtStatusName.Text = string.Empty;
            txtStatusOrder.Text = "10";
        }

        protected void gvStatuses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HandleLookupRowCommand(e, "dbo.Asset_Statuses", "StatusID", "StatusName", "AssetStatus", 100, "Item Status", hdnEditStatusId, txtStatusName, txtStatusOrder);
        }

        protected void btnSaveBaseShip_Click(object sender, EventArgs e)
        {
            SaveLookupCrud("dbo.Asset_Bases_Ships", "BaseShipID", "BaseShipName", "BaseShipName", 150, "Base / Ship", hdnEditBaseShipId, txtBaseShipName, txtBaseShipOrder);
        }

        protected void btnClearBaseShip_Click(object sender, EventArgs e)
        {
            hdnEditBaseShipId.Value = "0";
            txtBaseShipName.Text = string.Empty;
            txtBaseShipOrder.Text = "10";
        }

        protected void gvBaseShips_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HandleLookupRowCommand(e, "dbo.Asset_Bases_Ships", "BaseShipID", "BaseShipName", "BaseShipName", 150, "Base / Ship", hdnEditBaseShipId, txtBaseShipName, txtBaseShipOrder);
        }

        private void LoadRepairDropdowns()
        {
            BindSimpleLookupDropdown(ddlRepairFilterBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "All Bases / Ships");
            if (ddlRepairFilterBaseShip.Items.FindByValue("Not Allocated") == null)
                ddlRepairFilterBaseShip.Items.Insert(1, new ListItem("Not Allocated", "Not Allocated"));
            BindSimpleLookupDropdown(ddlRepairFilterCategory, "SELECT CategoryName FROM dbo.Asset_Categories WHERE IsActive = 1 ORDER BY SortOrder, CategoryName;", "All Categories");

            BindRepairAssetDropdown();

            BindSimpleLookupDropdown(ddlRepairExternalCompany, "SELECT CompanyName FROM dbo.Asset_Companies WHERE IsActive = 1 ORDER BY SortOrder, CompanyName;", "-- Select External Company --");
            divRepairExternalCompany.Visible = string.Equals(ddlRepairCompanyMode.SelectedValue, "External", StringComparison.OrdinalIgnoreCase);
        }

        protected void ddlRepairItemFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRepairAssetDropdown();
        }

        private void BindRepairAssetDropdown()
        {
            EnsureUserDepartmentSetsLoaded();
            string baseFilter = (ddlRepairFilterBaseShip.SelectedValue ?? string.Empty).Trim();
            string catFilter = (ddlRepairFilterCategory.SelectedValue ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, a.AssetCategory, d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 AND ISNULL(a.IsWrittenOff, 0) = 0 ");
                var cmd = new SqlCommand { Connection = con };
                if (!IsSystemAdmin)
                {
                    if (_addableDeptIds.Count == 0 && _viewableDeptIds.Count == 0)
                    {
                        ddlRepairAsset.Items.Clear();
                        return;
                    }
                    var ids = _addableDeptIds.Count > 0 ? _addableDeptIds.ToList() : _viewableDeptIds.ToList();
                    var pNames = new List<string>();
                    for (int i = 0; i < ids.Count; i++)
                    {
                        string p = "@rd" + i;
                        pNames.Add(p);
                        cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                    }
                    sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                }
                if (!string.IsNullOrEmpty(baseFilter))
                {
                    sb.Append(" AND ISNULL(a.BaseShipName, N'Not Allocated') = @rBase ");
                    cmd.Parameters.Add("@rBase", SqlDbType.NVarChar, 150).Value = baseFilter;
                }
                if (!string.IsNullOrEmpty(catFilter))
                {
                    sb.Append(" AND a.AssetCategory = @rCat ");
                    cmd.Parameters.Add("@rCat", SqlDbType.NVarChar, 100).Value = catFilter;
                }
                sb.Append(" ORDER BY d.SortOrder, a.AssetCode;");
                cmd.CommandText = sb.ToString();

                DataTable dtItems = new DataTable();
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dtItems);

                string prevItem = ddlRepairAsset.SelectedValue;
                ddlRepairAsset.Items.Clear();
                ddlRepairAsset.Items.Add(new ListItem("-- Select Item --", "0"));
                foreach (DataRow r in dtItems.Rows)
                {
                    string bs = Convert.ToString(r["BaseShipName"]);
                    string text = Convert.ToString(r["AssetCode"]) + " - " + Convert.ToString(r["AssetCategory"]) + " (" + Convert.ToString(r["DepartmentName"]) + " | " + bs + ")";
                    ddlRepairAsset.Items.Add(new ListItem(text, Convert.ToString(r["AssetID"])));
                }
                if (!string.IsNullOrEmpty(prevItem) && ddlRepairAsset.Items.FindByValue(prevItem) != null)
                    ddlRepairAsset.SelectedValue = prevItem;
            }
            UpdateRepairAssetPeriodInfo();
        }

        protected void ddlRepairAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRepairAssetPeriodInfo();
        }

        private void UpdateRepairAssetPeriodInfo()
        {
            int assetId;
            if (!int.TryParse(ddlRepairAsset.SelectedValue, out assetId) || assetId <= 0)
            {
                divRepairAssetPeriodInfo.Visible = false;
                lblRepairAssetPeriodInfo.Text = string.Empty;
                return;
            }

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT PurchaseDate, ISNULL(WarrantyPeriod, N'') AS WarrantyPeriod FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        divRepairAssetPeriodInfo.Visible = false;
                        lblRepairAssetPeriodInfo.Text = string.Empty;
                        return;
                    }

                    string warrantyPeriod = Convert.ToString(r["WarrantyPeriod"]).Trim();
                    string warrantyPart = string.IsNullOrEmpty(warrantyPeriod)
                        ? string.Empty
                        : " &nbsp;|&nbsp; <strong>Warranty:</strong> " + Server.HtmlEncode(warrantyPeriod);

                    if (r["PurchaseDate"] == DBNull.Value)
                    {
                        lblRepairAssetPeriodInfo.Text = "<strong>Purchase Date:</strong> Not recorded &nbsp;|&nbsp; <strong>Period (To Date):</strong> -" + warrantyPart;
                    }
                    else
                    {
                        DateTime purchaseDate = Convert.ToDateTime(r["PurchaseDate"]).Date;
                        DateTime today = DateTime.Today;
                        string periodText = FormatDatePeriod(purchaseDate, today);
                        lblRepairAssetPeriodInfo.Text = string.Format(
                            CultureInfo.InvariantCulture,
                            "<strong>Purchase Date:</strong> {0:yyyy-MM-dd} &nbsp;|&nbsp; <strong>Period (To Date):</strong> {1}{2}",
                            purchaseDate,
                            Server.HtmlEncode(periodText),
                            warrantyPart);
                    }
                    divRepairAssetPeriodInfo.Visible = true;
                }
            }
        }

        private static string FormatDatePeriod(DateTime fromDate, DateTime toDate)
        {
            if (toDate < fromDate) return "0 days";
            if (toDate == fromDate) return "0 days (Purchased today)";

            int years = toDate.Year - fromDate.Year;
            int months = toDate.Month - fromDate.Month;
            int days = toDate.Day - fromDate.Day;

            if (days < 0)
            {
                months--;
                DateTime prevMonth = toDate.AddMonths(-1);
                days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
            }
            if (months < 0)
            {
                years--;
                months += 12;
            }

            var parts = new List<string>();
            if (years > 0) parts.Add(years == 1 ? "1 yr" : years + " yrs");
            if (months > 0) parts.Add(months == 1 ? "1 mo" : months + " mos");
            if (days > 0 || parts.Count == 0) parts.Add(days == 1 ? "1 day" : days + " days");
            return string.Join(" ", parts);
        }

        protected void ddlRepairCompanyMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            divRepairExternalCompany.Visible = string.Equals(ddlRepairCompanyMode.SelectedValue, "External", StringComparison.OrdinalIgnoreCase);
        }

        protected void ddlRepairStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            BindRepairsGrid();
        }

        private void BindRepairsGrid()
        {
            EnsureUserDepartmentSetsLoaded();
            var sb = new System.Text.StringBuilder(@"
SELECT r.RepairID, r.AssetID, r.DepartmentID, a.AssetCode, a.AssetCategory, d.DepartmentName,
       ISNULL(r.EndUserDisplay, N'-') AS EndUserDisplay, r.RepairStatus, r.RepairType,
       r.RepairCompanyMode, ISNULL(r.ExternalCompanyName, N'') AS ExternalCompanyName,
       r.DateHandedToRepair, r.DateRepairCompleted, r.DateHandedToEndUser, ISNULL(r.RepairRemarks, N'') AS RepairRemarks,
       LTRIM(RTRIM(
           CASE WHEN ISNULL(r.HandedOverToUser, N'') <> N'' THEN N'To: ' + r.HandedOverToUser ELSE N'' END +
           CASE WHEN ISNULL(r.HandedOverToUser, N'') <> N'' AND ISNULL(r.HandedOverToBaseShip, N'') <> N'' THEN N' | ' ELSE N'' END +
           CASE WHEN ISNULL(r.HandedOverToBaseShip, N'') <> N'' THEN r.HandedOverToBaseShip ELSE N'' END
       )) AS HandedOverToSummary
FROM dbo.Asset_Repairs r
INNER JOIN dbo.Asset_Registry_Items a ON a.AssetID = r.AssetID
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = r.DepartmentID
WHERE d.IsActive = 1 ");

            var cmd = new SqlCommand();
            if (!HasTotalView)
            {
                if (_viewableDeptIds.Count == 0)
                {
                    gvRepairs.DataSource = new DataTable();
                    gvRepairs.DataBind();
                    lblRepairCount.Text = "0 repairs";
                    return;
                }
                var ids = _viewableDeptIds.ToList();
                var pNames = new List<string>();
                for (int i = 0; i < ids.Count; i++)
                {
                    string p = "@rd" + i;
                    pNames.Add(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                }
                sb.Append(" AND r.DepartmentID IN (" + string.Join(",", pNames) + ") ");
            }

            string statusFilter = (ddlRepairStatusFilter.SelectedValue ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(statusFilter))
            {
                sb.Append(" AND r.RepairStatus = @rStatFilter ");
                cmd.Parameters.Add("@rStatFilter", SqlDbType.NVarChar, 50).Value = statusFilter;
            }

            sb.Append(" ORDER BY CASE r.RepairStatus WHEN N'Non OP' THEN 1 WHEN N'Completed' THEN 2 ELSE 3 END, r.RepairID DESC;");
            cmd.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                cmd.Connection = con;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            gvRepairs.DataSource = dt;
            gvRepairs.DataBind();
            lblRepairCount.Text = dt.Rows.Count == 1 ? "1 repair" : dt.Rows.Count + " repairs";
        }

        protected void btnSaveRepair_Click(object sender, EventArgs e)
        {
            HideAlert();
            int editId;
            int.TryParse(hdnEditRepairId.Value, out editId);
            int assetId;
            if (!int.TryParse(ddlRepairAsset.SelectedValue, out assetId) || assetId <= 0)
            {
                ShowAlert("Please select an Item.", false);
                return;
            }

            string companyMode = ddlRepairCompanyMode.SelectedValue;
            string externalCompany = string.Equals(companyMode, "External", StringComparison.OrdinalIgnoreCase)
                ? (ddlRepairExternalCompany.SelectedValue ?? string.Empty).Trim()
                : string.Empty;
            if (string.Equals(companyMode, "External", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(externalCompany))
            {
                ShowAlert("Please select the External Repair Company.", false);
                return;
            }

            DateTime? handoverDate = null;
            string hdText = (txtRepairHandoverDate.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(hdText))
            {
                DateTime hd;
                if (!DateTime.TryParseExact(hdText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out hd) && !DateTime.TryParse(hdText, out hd))
                {
                    ShowAlert("Please enter a valid Date Handed Over to Repair.", false);
                    return;
                }
                handoverDate = hd.Date;
            }

            string repairStatus = editId > 0 ? null : "Non OP";
            string repairType = ddlRepairType.SelectedValue;
            string remarks = (txtRepairRemarks.Text ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @aid;", con))
                {
                    chk.Parameters.Add("@aid", SqlDbType.Int).Value = assetId;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value)
                    {
                        ShowAlert("Selected item was not found.", false);
                        return;
                    }
                    deptId = Convert.ToInt32(obj);
                }

                if (editId > 0 ? !CanManageDepartmentId(deptId) : !CanAddDepartmentId(deptId))
                {
                    ShowAlert("Access denied: you are not authorized for this item's department.", false);
                    return;
                }

                string sql = editId > 0
                    ? @"UPDATE dbo.Asset_Repairs
                        SET AssetID = @aid, DepartmentID = @dept,
                            RepairType = @rType, RepairCompanyMode = @cMode, ExternalCompanyName = @extComp,
                            DateHandedToRepair = @hDate, RepairRemarks = @rem,
                            ModifiedByNIC = @nic, ModifiedByName = @actor, ModifiedUtc = SYSUTCDATETIME()
                        WHERE RepairID = @id;"
                    : @"INSERT INTO dbo.Asset_Repairs
                            (AssetID, DepartmentID, RepairStatus, RepairType, RepairCompanyMode, ExternalCompanyName, DateHandedToRepair, RepairRemarks, CreatedByNIC, CreatedByName)
                        VALUES
                            (@aid, @dept, @rStat, @rType, @cMode, @extComp, @hDate, @rem, @nic, @actor);";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@aid", SqlDbType.Int).Value = assetId;
                    cmd.Parameters.Add("@dept", SqlDbType.Int).Value = deptId;
                    cmd.Parameters.Add("@rStat", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(repairStatus) ? "Non OP" : repairStatus;
                    cmd.Parameters.Add("@rType", SqlDbType.NVarChar, 50).Value = repairType;
                    cmd.Parameters.Add("@cMode", SqlDbType.NVarChar, 30).Value = companyMode;
                    cmd.Parameters.Add("@extComp", SqlDbType.NVarChar, 120).Value = string.IsNullOrEmpty(externalCompany) ? (object)DBNull.Value : externalCompany;
                    cmd.Parameters.Add("@hDate", SqlDbType.Date).Value = handoverDate.HasValue ? (object)handoverDate.Value : DBNull.Value;
                    cmd.Parameters.Add("@rem", SqlDbType.NVarChar, 500).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                    cmd.ExecuteNonQuery();
                }

                if (editId == 0)
                {
                    using (var updItem = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET AssetStatus = N'Non OP', ModifiedByNIC = @nic, ModifiedByName = @actor, ModifiedUtc = SYSUTCDATETIME() WHERE AssetID = @aid AND ISNULL(IsWrittenOff, 0) = 0;", con))
                    {
                        updItem.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                        updItem.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                        updItem.Parameters.Add("@aid", SqlDbType.Int).Value = assetId;
                        updItem.ExecuteNonQuery();
                    }
                }
            }

            ClearRepairForm();
            BindRepairsGrid();
            ShowAlert("Repair record saved and item status updated.", true);
        }

        protected void btnClearRepair_Click(object sender, EventArgs e)
        {
            HideAlert();
            ClearRepairForm();
        }

        private void ClearRepairForm()
        {
            hdnEditRepairId.Value = "0";
            lblRepairFormTitle.Text = "Log / Update Repair";
            if (ddlRepairAsset.Items.Count > 0) ddlRepairAsset.SelectedIndex = 0;
            ddlRepairType.SelectedIndex = 0;
            ddlRepairCompanyMode.SelectedIndex = 0;
            divRepairExternalCompany.Visible = false;
            if (ddlRepairExternalCompany.Items.Count > 0) ddlRepairExternalCompany.SelectedIndex = 0;
            txtRepairHandoverDate.Text = string.Empty;
            txtRepairRemarks.Text = string.Empty;
            divRepairAssetPeriodInfo.Visible = false;
            lblRepairAssetPeriodInfo.Text = string.Empty;
        }

        #region Repair History Tab

        private void LoadRepairHistoryDropdowns()
        {
            BindSimpleLookupDropdown(ddlHistFilterBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "All Bases / Ships");
            if (ddlHistFilterBaseShip.Items.FindByValue("Not Allocated") == null)
                ddlHistFilterBaseShip.Items.Insert(1, new ListItem("Not Allocated", "Not Allocated"));
            BindSimpleLookupDropdown(ddlHistFilterCategory, "SELECT CategoryName FROM dbo.Asset_Categories WHERE IsActive = 1 ORDER BY SortOrder, CategoryName;", "All Categories");
            BindHistAssetDropdown();
        }

        protected void ddlHistItemFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            BindHistAssetDropdown();
            BindRepairHistoryBatches();
        }

        private void BindHistAssetDropdown()
        {
            EnsureUserDepartmentSetsLoaded();
            string baseFilter = (ddlHistFilterBaseShip.SelectedValue ?? string.Empty).Trim();
            string catFilter = (ddlHistFilterCategory.SelectedValue ?? string.Empty).Trim();
            string attemptOrder = (ddlHistAttemptOrder.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, a.AssetCategory, d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName,
       COUNT(r.RepairID) AS RepairCount
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
LEFT JOIN dbo.Asset_Repairs r ON r.AssetID = a.AssetID
WHERE d.IsActive = 1 ");
                var cmd = new SqlCommand { Connection = con };
                if (!HasTotalView)
                {
                    if (_viewableDeptIds.Count == 0)
                    {
                        ddlHistAsset.Items.Clear();
                        ddlHistAsset.Items.Add(new ListItem("-- Select Item --", "0"));
                        return;
                    }
                    var ids = _viewableDeptIds.ToList();
                    var pNames = new List<string>();
                    for (int i = 0; i < ids.Count; i++)
                    {
                        string p = "@hd" + i;
                        pNames.Add(p);
                        cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                    }
                    sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                }
                if (!string.IsNullOrEmpty(baseFilter))
                {
                    sb.Append(" AND ISNULL(a.BaseShipName, N'Not Allocated') = @hBase ");
                    cmd.Parameters.Add("@hBase", SqlDbType.NVarChar, 150).Value = baseFilter;
                }
                if (!string.IsNullOrEmpty(catFilter))
                {
                    sb.Append(" AND a.AssetCategory = @hCat ");
                    cmd.Parameters.Add("@hCat", SqlDbType.NVarChar, 100).Value = catFilter;
                }
                sb.Append(" GROUP BY a.AssetID, a.AssetCode, a.AssetCategory, d.DepartmentName, d.SortOrder, ISNULL(a.BaseShipName, N'Not Allocated') ");
                if (attemptOrder == "WITH_REPAIRS")
                    sb.Append(" HAVING COUNT(r.RepairID) > 0 ");

                if (attemptOrder == "DESC" || attemptOrder == "WITH_REPAIRS")
                    sb.Append(" ORDER BY COUNT(r.RepairID) DESC, d.SortOrder, a.AssetCode;");
                else if (attemptOrder == "ASC")
                    sb.Append(" ORDER BY COUNT(r.RepairID) ASC, d.SortOrder, a.AssetCode;");
                else
                    sb.Append(" ORDER BY d.SortOrder, a.AssetCode;");
                cmd.CommandText = sb.ToString();

                DataTable dtItems = new DataTable();
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dtItems);

                string prevItem = ddlHistAsset.SelectedValue;
                ddlHistAsset.Items.Clear();
                ddlHistAsset.Items.Add(new ListItem("-- Select Item --", "0"));
                foreach (DataRow r in dtItems.Rows)
                {
                    string bs = Convert.ToString(r["BaseShipName"]);
                    int rCount = Convert.ToInt32(r["RepairCount"]);
                    string countLabel = rCount == 1 ? "1 repair" : rCount + " repairs";
                    string text = Convert.ToString(r["AssetCode"]) + " - " + Convert.ToString(r["AssetCategory"]) + " (" + Convert.ToString(r["DepartmentName"]) + " | " + bs + ") [" + countLabel + "]";
                    ddlHistAsset.Items.Add(new ListItem(text, Convert.ToString(r["AssetID"])));
                }
                if (!string.IsNullOrEmpty(prevItem) && ddlHistAsset.Items.FindByValue(prevItem) != null)
                    ddlHistAsset.SelectedValue = prevItem;
            }
        }

        protected void ddlHistAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            pnlHistBatchDetail.Visible = false;
            BindRepairHistoryBatches();
        }

        private void BindRepairHistoryBatches()
        {
            pnlHistBatchDetail.Visible = false;
            int assetId;
            if (!int.TryParse(ddlHistAsset.SelectedValue, out assetId) || assetId <= 0)
            {
                divHistItemSummary.Visible = false;
                lblHistItemSummary.Text = string.Empty;
                gvRepairHistoryBatches.DataSource = new DataTable();
                gvRepairHistoryBatches.DataBind();
                lblHistBatchCount.Text = "0 batches";
                return;
            }

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (var itemCmd = new SqlCommand(@"
SELECT a.AssetCode, a.AssetCategory, ISNULL(a.PurchaseType, N'-') AS PurchaseType,
       d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName,
       a.PurchaseDate, ISNULL(a.WarrantyPeriod, N'-') AS WarrantyPeriod, ISNULL(a.AssetStatus, N'-') AS AssetStatus
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE a.AssetID = @aid;", con))
                {
                    itemCmd.Parameters.Add("@aid", SqlDbType.Int).Value = assetId;
                    using (var r = itemCmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            string pDate = r["PurchaseDate"] == DBNull.Value
                                ? "-"
                                : Convert.ToDateTime(r["PurchaseDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            lblHistItemSummary.Text =
                                "<div><strong>Item:</strong> " + Server.HtmlEncode(Convert.ToString(r["AssetCode"])) + " (" + Server.HtmlEncode(Convert.ToString(r["AssetCategory"])) + ")</div>" +
                                "<div><strong>Location:</strong> " + Server.HtmlEncode(Convert.ToString(r["DepartmentName"]) + " | " + Convert.ToString(r["BaseShipName"])) + "</div>" +
                                "<div><strong>Purchased:</strong> " + Server.HtmlEncode(pDate) + " &nbsp;|&nbsp; <strong>Warranty:</strong> " + Server.HtmlEncode(Convert.ToString(r["WarrantyPeriod"])) + "</div>" +
                                "<div><strong>Current Status:</strong> " + Server.HtmlEncode(Convert.ToString(r["AssetStatus"])) + "</div>";
                            divHistItemSummary.Visible = true;
                        }
                    }
                }

                DataTable dt = new DataTable();
                using (var da = new SqlDataAdapter(@"
SELECT ROW_NUMBER() OVER (ORDER BY r.RepairID ASC) AS BatchNo,
       r.RepairID, r.RepairStatus, r.RepairType, r.RepairCompanyMode,
       ISNULL(r.ExternalCompanyName, N'') AS ExternalCompanyName,
       r.DateHandedToRepair, r.DateRepairCompleted, r.DateHandedToEndUser
FROM dbo.Asset_Repairs r
WHERE r.AssetID = @aid
ORDER BY r.RepairID DESC;", con))
                {
                    da.SelectCommand.Parameters.Add("@aid", SqlDbType.Int).Value = assetId;
                    da.Fill(dt);
                }

                gvRepairHistoryBatches.DataSource = dt;
                gvRepairHistoryBatches.DataBind();
                lblHistBatchCount.Text = dt.Rows.Count == 1 ? "1 batch" : dt.Rows.Count + " batches";
            }
        }

        protected void gvRepairHistoryBatches_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideAlert();
            if (e.CommandName != "ViewBatch") return;
            int repairId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out repairId) || repairId <= 0) return;

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT r.*, a.AssetCode, a.AssetCategory
FROM dbo.Asset_Repairs r
INNER JOIN dbo.Asset_Registry_Items a ON a.AssetID = r.AssetID
WHERE r.RepairID = @id;", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = repairId;
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;

                    lblHistDetailTitle.Text = Server.HtmlEncode(Convert.ToString(r["AssetCode"]) + " — Repair #" + repairId + " Details");
                    lblHistDetailHandedToRepair.Text = r["DateHandedToRepair"] == DBNull.Value
                        ? "-"
                        : Convert.ToDateTime(r["DateHandedToRepair"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                    string compMode = Convert.ToString(r["RepairCompanyMode"]);
                    string extName = Convert.ToString(r["ExternalCompanyName"]);
                    if (string.Equals(compMode, "External", StringComparison.OrdinalIgnoreCase))
                    {
                        DateTime? sentExt = r["DateSentToExternal"] != DBNull.Value
                            ? Convert.ToDateTime(r["DateSentToExternal"])
                            : (r["DateHandedToRepair"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["DateHandedToRepair"]) : null);
                        lblHistDetailSentExternal.Text = sentExt.HasValue
                            ? sentExt.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                            : "-";
                    }
                    else
                    {
                        lblHistDetailSentExternal.Text = "N/A (In-House)";
                    }

                    DateTime? recOrComp = r["DateReceivedFromExternal"] != DBNull.Value
                        ? Convert.ToDateTime(r["DateReceivedFromExternal"])
                        : (r["DateRepairCompleted"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["DateRepairCompleted"]) : null);
                    lblHistDetailCompleted.Text = recOrComp.HasValue
                        ? recOrComp.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                        : "-";

                    lblHistDetailHandedToUser.Text = r["DateHandedToEndUser"] == DBNull.Value
                        ? "-"
                        : Convert.ToDateTime(r["DateHandedToEndUser"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                    string rStat = Convert.ToString(r["RepairStatus"]);
                    lblHistDetailStatus.Text = Server.HtmlEncode(rStat + " (" + GetRepairStageLabel(rStat) + ")");
                    string companyDisplay = Convert.ToString(r["RepairType"]) + " / " + compMode;
                    if (!string.IsNullOrWhiteSpace(extName)) companyDisplay += " (" + extName + ")";
                    lblHistDetailCompany.Text = Server.HtmlEncode(companyDisplay);

                    string toUser = Convert.ToString(r["HandedOverToUser"]);
                    string toBase = Convert.ToString(r["HandedOverToBaseShip"]);
                    string rem = Convert.ToString(r["RepairRemarks"]);
                    lblHistDetailToUser.Text = string.IsNullOrWhiteSpace(toUser) ? "-" : Server.HtmlEncode(toUser);
                    lblHistDetailToBase.Text = string.IsNullOrWhiteSpace(toBase) ? "-" : Server.HtmlEncode(toBase);
                    lblHistDetailRemarks.Text = string.IsNullOrWhiteSpace(rem) ? "-" : Server.HtmlEncode(rem);

                    pnlHistBatchDetail.Visible = true;
                }
            }
        }

        protected void btnCloseHistDetail_Click(object sender, EventArgs e)
        {
            HideAlert();
            pnlHistBatchDetail.Visible = false;
        }

        #endregion

        #region Item Age Analysis Tab

        private void LoadAgeAnalysisDropdowns()
        {
            EnsureUserDepartmentSetsLoaded();
            DataTable dtDepts = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM dbo.Asset_Departments WHERE IsActive = 1 ORDER BY SortOrder, DepartmentName;", con))
                da.Fill(dtDepts);

            string prevDept = ddlAgeFilterDept.SelectedValue;
            ddlAgeFilterDept.Items.Clear();
            ddlAgeFilterDept.Items.Add(new ListItem("All Departments", "0"));
            foreach (DataRow r in dtDepts.Rows)
            {
                int id = Convert.ToInt32(r["DepartmentID"]);
                if (HasTotalView || _viewableDeptIds.Contains(id))
                    ddlAgeFilterDept.Items.Add(new ListItem(Convert.ToString(r["DepartmentName"]), Convert.ToString(id)));
            }
            if (!string.IsNullOrEmpty(prevDept) && ddlAgeFilterDept.Items.FindByValue(prevDept) != null)
                ddlAgeFilterDept.SelectedValue = prevDept;

            BindSimpleLookupDropdown(ddlAgeFilterBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "All Bases / Ships");
            if (ddlAgeFilterBaseShip.Items.FindByValue("Not Allocated") == null)
                ddlAgeFilterBaseShip.Items.Insert(1, new ListItem("Not Allocated", "Not Allocated"));
            BindSimpleLookupDropdown(ddlAgeFilterCategory, "SELECT CategoryName FROM dbo.Asset_Categories WHERE IsActive = 1 ORDER BY SortOrder, CategoryName;", "All Categories");
            BindSimpleLookupDropdown(ddlAgeFilterPurchaseType, "SELECT PurchaseTypeName FROM dbo.Asset_Purchase_Types WHERE IsActive = 1 ORDER BY SortOrder, PurchaseTypeName;", "All Purchase Types");
            BindSimpleLookupDropdown(ddlAgeFilterStatus, "SELECT StatusName FROM dbo.Asset_Statuses WHERE IsActive = 1 ORDER BY SortOrder, StatusName;", "All Statuses");
        }

        protected void btnAgeFilter_Click(object sender, EventArgs e)
        {
            HideAlert();
            BindAgeAnalysis();
        }

        protected void btnAgeReset_Click(object sender, EventArgs e)
        {
            HideAlert();
            hdnAgeTileFilter.Value = string.Empty;
            if (ddlAgeFilterDept.Items.Count > 0) ddlAgeFilterDept.SelectedIndex = 0;
            if (ddlAgeFilterBaseShip.Items.Count > 0) ddlAgeFilterBaseShip.SelectedIndex = 0;
            if (ddlAgeFilterCategory.Items.Count > 0) ddlAgeFilterCategory.SelectedIndex = 0;
            if (ddlAgeFilterPurchaseType.Items.Count > 0) ddlAgeFilterPurchaseType.SelectedIndex = 0;
            if (ddlAgeFilterStatus.Items.Count > 0) ddlAgeFilterStatus.SelectedIndex = 0;
            BindAgeAnalysis();
        }

        protected void lnkAgeTile_Click(object sender, EventArgs e)
        {
            HideAlert();
            var btn = sender as LinkButton;
            hdnAgeTileFilter.Value = btn != null ? (btn.CommandArgument ?? string.Empty) : string.Empty;
            BindAgeAnalysis();
        }

        private void BindAgeAnalysis()
        {
            EnsureUserDepartmentSetsLoaded();
            var allowedIds = _viewableDeptIds.ToList();
            if (!HasTotalView && allowedIds.Count == 0)
            {
                gvAgeAssets.DataSource = new DataTable();
                gvAgeAssets.DataBind();
                lblAgeItemCount.Text = "0 items";
                return;
            }

            int deptId;
            int.TryParse(ddlAgeFilterDept.SelectedValue, out deptId);
            string baseFilter = (ddlAgeFilterBaseShip.SelectedValue ?? string.Empty).Trim();
            string catFilter = (ddlAgeFilterCategory.SelectedValue ?? string.Empty).Trim();
            string ptFilter = (ddlAgeFilterPurchaseType.SelectedValue ?? string.Empty).Trim();
            string statusFilter = (ddlAgeFilterStatus.SelectedValue ?? string.Empty).Trim();

            var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName,
       a.AssetCategory, ISNULL(a.PurchaseType, N'') AS PurchaseType,
       ISNULL(a.MakeName, N'') AS MakeName, ISNULL(a.ModelName, N'') AS ModelName,
       a.PurchaseDate, ISNULL(a.WarrantyPeriod, N'') AS WarrantyPeriod,
       ISNULL(a.AssetStatus, N'') AS AssetStatus
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 AND ISNULL(a.IsWrittenOff, 0) = 0 ");

            var cmd = new SqlCommand();
            if (HasTotalView)
            {
                if (deptId > 0)
                {
                    sb.Append(" AND a.DepartmentID = @aDept ");
                    cmd.Parameters.Add("@aDept", SqlDbType.Int).Value = deptId;
                }
            }
            else
            {
                var pNames = new List<string>();
                for (int i = 0; i < allowedIds.Count; i++)
                {
                    string p = "@ad" + i;
                    pNames.Add(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = allowedIds[i];
                }
                sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                if (deptId > 0)
                {
                    sb.Append(" AND a.DepartmentID = @aDept ");
                    cmd.Parameters.Add("@aDept", SqlDbType.Int).Value = deptId;
                }
            }

            if (!string.IsNullOrEmpty(baseFilter))
            {
                sb.Append(" AND ISNULL(a.BaseShipName, N'Not Allocated') = @aBase ");
                cmd.Parameters.Add("@aBase", SqlDbType.NVarChar, 150).Value = baseFilter;
            }
            if (!string.IsNullOrEmpty(catFilter))
            {
                sb.Append(" AND a.AssetCategory = @aCat ");
                cmd.Parameters.Add("@aCat", SqlDbType.NVarChar, 100).Value = catFilter;
            }
            if (!string.IsNullOrEmpty(ptFilter))
            {
                sb.Append(" AND a.PurchaseType = @aPt ");
                cmd.Parameters.Add("@aPt", SqlDbType.NVarChar, 100).Value = ptFilter;
            }
            if (!string.IsNullOrEmpty(statusFilter))
            {
                sb.Append(" AND a.AssetStatus = @aSt ");
                cmd.Parameters.Add("@aSt", SqlDbType.NVarChar, 100).Value = statusFilter;
            }

            sb.Append(" ORDER BY a.PurchaseDate ASC, a.AssetCode;");
            cmd.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                cmd.Connection = con;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            dt.Columns.Add("AgeDisplay", typeof(string));
            dt.Columns.Add("AgeBracketKey", typeof(string));

            DateTime today = DateTime.Today;
            int cAll = dt.Rows.Count;
            int c0_1 = 0, c1_2 = 0, c2_3 = 0, c3_4 = 0, c4_5 = 0, c5_6 = 0, c6_7 = 0, c7_8 = 0, c8_9 = 0, c9_10 = 0, c10Plus = 0;

            foreach (DataRow r in dt.Rows)
            {
                if (r["PurchaseDate"] == DBNull.Value)
                {
                    r["AgeDisplay"] = "No purchase date";
                    r["AgeBracketKey"] = string.Empty;
                    continue;
                }

                DateTime pDate = Convert.ToDateTime(r["PurchaseDate"]).Date;
                r["AgeDisplay"] = FormatDatePeriod(pDate, today);

                string key;
                if (pDate > today.AddYears(-1)) { key = "AGE_0_1"; c0_1++; }
                else if (pDate > today.AddYears(-2)) { key = "AGE_1_2"; c1_2++; }
                else if (pDate > today.AddYears(-3)) { key = "AGE_2_3"; c2_3++; }
                else if (pDate > today.AddYears(-4)) { key = "AGE_3_4"; c3_4++; }
                else if (pDate > today.AddYears(-5)) { key = "AGE_4_5"; c4_5++; }
                else if (pDate > today.AddYears(-6)) { key = "AGE_5_6"; c5_6++; }
                else if (pDate > today.AddYears(-7)) { key = "AGE_6_7"; c6_7++; }
                else if (pDate > today.AddYears(-8)) { key = "AGE_7_8"; c7_8++; }
                else if (pDate > today.AddYears(-9)) { key = "AGE_8_9"; c8_9++; }
                else if (pDate > today.AddYears(-10)) { key = "AGE_9_10"; c9_10++; }
                else { key = "AGE_10_PLUS"; c10Plus++; }

                r["AgeBracketKey"] = key;
            }

            lblAgeAll.Text = cAll.ToString(CultureInfo.InvariantCulture);
            lblAge0_1.Text = c0_1.ToString(CultureInfo.InvariantCulture);
            lblAge1_2.Text = c1_2.ToString(CultureInfo.InvariantCulture);
            lblAge2_3.Text = c2_3.ToString(CultureInfo.InvariantCulture);
            lblAge3_4.Text = c3_4.ToString(CultureInfo.InvariantCulture);
            lblAge4_5.Text = c4_5.ToString(CultureInfo.InvariantCulture);
            lblAge5_6.Text = c5_6.ToString(CultureInfo.InvariantCulture);
            lblAge6_7.Text = c6_7.ToString(CultureInfo.InvariantCulture);
            lblAge7_8.Text = c7_8.ToString(CultureInfo.InvariantCulture);
            lblAge8_9.Text = c8_9.ToString(CultureInfo.InvariantCulture);
            lblAge9_10.Text = c9_10.ToString(CultureInfo.InvariantCulture);
            lblAge10Plus.Text = c10Plus.ToString(CultureInfo.InvariantCulture);

            string activeTile = (hdnAgeTileFilter.Value ?? string.Empty).Trim();
            DataTable dtDisplay = string.IsNullOrEmpty(activeTile) ? dt : dt.Clone();
            if (!string.IsNullOrEmpty(activeTile))
            {
                foreach (DataRow r in dt.Rows)
                {
                    if (string.Equals(Convert.ToString(r["AgeBracketKey"]), activeTile, StringComparison.Ordinal))
                        dtDisplay.ImportRow(r);
                }
            }

            gvAgeAssets.DataSource = dtDisplay;
            gvAgeAssets.DataBind();
            lblAgeItemCount.Text = dtDisplay.Rows.Count == 1 ? "1 item" : dtDisplay.Rows.Count + " items";

            string badgeLabel = ResolveAgeTileLabel(activeTile);
            lblAgeActiveTileBadge.Text = string.IsNullOrEmpty(badgeLabel) ? string.Empty : "Showing: " + badgeLabel;
            lblAgeActiveTileBadge.Visible = !string.IsNullOrEmpty(badgeLabel);
        }

        private static string ResolveAgeTileLabel(string key)
        {
            switch (key)
            {
                case "AGE_0_1": return "< 1 Year";
                case "AGE_1_2": return "1 - 2 Years";
                case "AGE_2_3": return "2 - 3 Years";
                case "AGE_3_4": return "3 - 4 Years";
                case "AGE_4_5": return "4 - 5 Years";
                case "AGE_5_6": return "5 - 6 Years";
                case "AGE_6_7": return "6 - 7 Years";
                case "AGE_7_8": return "7 - 8 Years";
                case "AGE_8_9": return "8 - 9 Years";
                case "AGE_9_10": return "9 - 10 Years";
                case "AGE_10_PLUS": return "> 10 Years";
                default: return string.Empty;
            }
        }

        #endregion

        #region Graphs / Charts Tab

        private void LoadChartsDropdowns()
        {
            EnsureUserDepartmentSetsLoaded();
            DataTable dtDepts = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM dbo.Asset_Departments WHERE IsActive = 1 ORDER BY SortOrder, DepartmentName;", con))
                da.Fill(dtDepts);

            string prevDept = ddlChartFilterDept.SelectedValue;
            ddlChartFilterDept.Items.Clear();
            ddlChartFilterDept.Items.Add(new ListItem("All Departments", "0"));
            foreach (DataRow r in dtDepts.Rows)
            {
                int id = Convert.ToInt32(r["DepartmentID"]);
                if (HasTotalView || _viewableDeptIds.Contains(id))
                    ddlChartFilterDept.Items.Add(new ListItem(Convert.ToString(r["DepartmentName"]), Convert.ToString(id)));
            }
            if (!string.IsNullOrEmpty(prevDept) && ddlChartFilterDept.Items.FindByValue(prevDept) != null)
                ddlChartFilterDept.SelectedValue = prevDept;

            BindSimpleLookupDropdown(ddlChartFilterBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "All Bases / Ships");
            if (ddlChartFilterBaseShip.Items.FindByValue("Not Allocated") == null)
                ddlChartFilterBaseShip.Items.Insert(1, new ListItem("Not Allocated", "Not Allocated"));
        }

        protected void btnChartApply_Click(object sender, EventArgs e)
        {
            HideAlert();
            BindChartsData();
        }

        protected void btnChartReset_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (ddlChartFilterDept.Items.Count > 0) ddlChartFilterDept.SelectedIndex = 0;
            if (ddlChartFilterBaseShip.Items.Count > 0) ddlChartFilterBaseShip.SelectedIndex = 0;
            BindChartsData();
        }

        private void BindChartsData()
        {
            EnsureUserDepartmentSetsLoaded();
            var allowedIds = _viewableDeptIds.ToList();
            if (!HasTotalView && allowedIds.Count == 0)
            {
                hdnChartsJson.Value = "{}";
                return;
            }

            int deptId;
            int.TryParse(ddlChartFilterDept.SelectedValue, out deptId);
            string baseFilter = (ddlChartFilterBaseShip.SelectedValue ?? string.Empty).Trim();

            var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, a.AssetCategory, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName,
       a.PurchaseDate, ISNULL(a.WarrantyPeriod, N'') AS WarrantyPeriod,
       ISNULL(a.AssetStatus, N'') AS AssetStatus, ISNULL(a.IsWrittenOff, 0) AS IsWrittenOff
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 ");

            var cmd = new SqlCommand();
            if (HasTotalView)
            {
                if (deptId > 0)
                {
                    sb.Append(" AND a.DepartmentID = @cDept ");
                    cmd.Parameters.Add("@cDept", SqlDbType.Int).Value = deptId;
                }
            }
            else
            {
                var pNames = new List<string>();
                for (int i = 0; i < allowedIds.Count; i++)
                {
                    string p = "@cd" + i;
                    pNames.Add(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = allowedIds[i];
                }
                sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                if (deptId > 0)
                {
                    sb.Append(" AND a.DepartmentID = @cDept ");
                    cmd.Parameters.Add("@cDept", SqlDbType.Int).Value = deptId;
                }
            }

            if (!string.IsNullOrEmpty(baseFilter))
            {
                sb.Append(" AND ISNULL(a.BaseShipName, N'Not Allocated') = @cBase ");
                cmd.Parameters.Add("@cBase", SqlDbType.NVarChar, 150).Value = baseFilter;
            }
            cmd.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                cmd.Connection = con;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            int opCount = 0, nonOpCount = 0, g47Count = 0, otherStatusCount = 0;
            int activeWarranty = 0, expiredWarranty = 0, unknownWarranty = 0;
            int age0_1 = 0, age1_3 = 0, age3_5 = 0, age5_10 = 0, age10Plus = 0;
            var catCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var baseCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            DateTime today = DateTime.Today;

            foreach (DataRow r in dt.Rows)
            {
                bool isWrittenOff = r["IsWrittenOff"] != DBNull.Value && Convert.ToBoolean(r["IsWrittenOff"]);
                string status = Convert.ToString(r["AssetStatus"]).Trim();
                if (isWrittenOff || status.IndexOf("G47", StringComparison.OrdinalIgnoreCase) >= 0)
                    g47Count++;
                else if (status.Equals("OP", StringComparison.OrdinalIgnoreCase))
                    opCount++;
                else if (status.IndexOf("Non OP", StringComparison.OrdinalIgnoreCase) >= 0)
                    nonOpCount++;
                else
                    otherStatusCount++;

                if (isWrittenOff) continue;

                string cat = Convert.ToString(r["AssetCategory"]);
                if (string.IsNullOrWhiteSpace(cat)) cat = "Uncategorized";
                catCounts[cat] = catCounts.ContainsKey(cat) ? catCounts[cat] + 1 : 1;

                string bs = Convert.ToString(r["BaseShipName"]);
                if (string.IsNullOrWhiteSpace(bs)) bs = "Not Allocated";
                baseCounts[bs] = baseCounts.ContainsKey(bs) ? baseCounts[bs] + 1 : 1;

                if (r["PurchaseDate"] == DBNull.Value)
                {
                    unknownWarranty++;
                }
                else
                {
                    DateTime pDate = Convert.ToDateTime(r["PurchaseDate"]).Date;
                    DateTime wEnd;
                    if (TryComputeWarrantyEndDate(pDate, Convert.ToString(r["WarrantyPeriod"]), out wEnd))
                    {
                        if (wEnd >= today) activeWarranty++;
                        else expiredWarranty++;
                    }
                    else
                    {
                        unknownWarranty++;
                    }

                    if (pDate > today.AddYears(-1)) age0_1++;
                    else if (pDate > today.AddYears(-3)) age1_3++;
                    else if (pDate > today.AddYears(-5)) age3_5++;
                    else if (pDate > today.AddYears(-10)) age5_10++;
                    else age10Plus++;
                }
            }

            var topRepairsList = new List<object>();
            using (var con = new SqlConnection(ConnectionString))
            {
                var rSb = new System.Text.StringBuilder(@"
SELECT TOP 8 a.AssetCode + N' (' + a.AssetCategory + N')' AS ItemLabel, COUNT(r.RepairID) AS Cnt
FROM dbo.Asset_Repairs r
INNER JOIN dbo.Asset_Registry_Items a ON a.AssetID = r.AssetID
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 ");
                var rCmd = new SqlCommand { Connection = con };
                if (HasTotalView)
                {
                    if (deptId > 0)
                    {
                        rSb.Append(" AND a.DepartmentID = @rDept ");
                        rCmd.Parameters.Add("@rDept", SqlDbType.Int).Value = deptId;
                    }
                }
                else
                {
                    var pNames = new List<string>();
                    for (int i = 0; i < allowedIds.Count; i++)
                    {
                        string p = "@rd" + i;
                        pNames.Add(p);
                        rCmd.Parameters.Add(p, SqlDbType.Int).Value = allowedIds[i];
                    }
                    rSb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                    if (deptId > 0)
                    {
                        rSb.Append(" AND a.DepartmentID = @rDept ");
                        rCmd.Parameters.Add("@rDept", SqlDbType.Int).Value = deptId;
                    }
                }
                if (!string.IsNullOrEmpty(baseFilter))
                {
                    rSb.Append(" AND ISNULL(a.BaseShipName, N'Not Allocated') = @rBase ");
                    rCmd.Parameters.Add("@rBase", SqlDbType.NVarChar, 150).Value = baseFilter;
                }
                rSb.Append(" GROUP BY a.AssetCode, a.AssetCategory ORDER BY COUNT(r.RepairID) DESC, a.AssetCode;");
                rCmd.CommandText = rSb.ToString();
                con.Open();
                using (var rd = rCmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        topRepairsList.Add(new { label = Convert.ToString(rd["ItemLabel"]), value = Convert.ToInt32(rd["Cnt"]), color = "#dc2626" });
                    }
                }
            }

            var payload = new
            {
                status = new[]
                {
                    new { label = "Operational (OP)", value = opCount, color = "#16a34a" },
                    new { label = "Non OP (Repair)", value = nonOpCount, color = "#dc2626" },
                    new { label = "G47 Action (Write-Off)", value = g47Count, color = "#f59e0b" },
                    new { label = "Other Status", value = otherStatusCount, color = "#64748b" }
                },
                warranty = new[]
                {
                    new { label = "Active Warranty", value = activeWarranty, color = "#16a34a" },
                    new { label = "Warranty Expired", value = expiredWarranty, color = "#dc2626" },
                    new { label = "No Warranty / Date", value = unknownWarranty, color = "#94a3b8" }
                },
                categories = catCounts.OrderByDescending(x => x.Value).Take(10).Select(x => new { label = x.Key, value = x.Value, color = "#0f5275" }).ToArray(),
                ages = new[]
                {
                    new { label = "< 1 Yr", value = age0_1, color = "#16a34a" },
                    new { label = "1-3 Yrs", value = age1_3, color = "#0284c7" },
                    new { label = "3-5 Yrs", value = age3_5, color = "#eab308" },
                    new { label = "5-10 Yrs", value = age5_10, color = "#f97316" },
                    new { label = "> 10 Yrs", value = age10Plus, color = "#dc2626" }
                },
                baseShips = baseCounts.OrderByDescending(x => x.Value).Take(10).Select(x => new { label = x.Key, value = x.Value, color = "#0284c7" }).ToArray(),
                topRepairs = topRepairsList
            };

            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            hdnChartsJson.Value = serializer.Serialize(payload);
        }

        #endregion

        #region G47 Action (Write-Off) Tab

        private void LoadG47Dropdowns()
        {
            BindSimpleLookupDropdown(ddlG47FilterBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "All Bases / Ships");
            if (ddlG47FilterBaseShip.Items.FindByValue("Not Allocated") == null)
                ddlG47FilterBaseShip.Items.Insert(1, new ListItem("Not Allocated", "Not Allocated"));
            BindSimpleLookupDropdown(ddlG47FilterCategory, "SELECT CategoryName FROM dbo.Asset_Categories WHERE IsActive = 1 ORDER BY SortOrder, CategoryName;", "All Categories");
            BindG47AssetDropdown();
        }

        protected void ddlG47ItemFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            BindG47AssetDropdown();
        }

        private void BindG47AssetDropdown()
        {
            EnsureUserDepartmentSetsLoaded();
            string baseFilter = (ddlG47FilterBaseShip.SelectedValue ?? string.Empty).Trim();
            string catFilter = (ddlG47FilterCategory.SelectedValue ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, a.AssetCategory, d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 AND ISNULL(a.IsWrittenOff, 0) = 0 ");
                var cmd = new SqlCommand { Connection = con };
                if (!IsSystemAdmin)
                {
                    var allowed = new HashSet<int>(_manageableDeptIds);
                    foreach (int id in _deleteableDeptIds) allowed.Add(id);
                    if (allowed.Count == 0)
                    {
                        ddlG47Asset.Items.Clear();
                        ddlG47Asset.Items.Add(new ListItem("-- No Authorized Items --", "0"));
                        UpdateG47SelectedItemDetails();
                        return;
                    }
                    var ids = allowed.ToList();
                    var pNames = new List<string>();
                    for (int i = 0; i < ids.Count; i++)
                    {
                        string p = "@gd" + i;
                        pNames.Add(p);
                        cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                    }
                    sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                }
                if (!string.IsNullOrEmpty(baseFilter))
                {
                    sb.Append(" AND ISNULL(a.BaseShipName, N'Not Allocated') = @gBase ");
                    cmd.Parameters.Add("@gBase", SqlDbType.NVarChar, 150).Value = baseFilter;
                }
                if (!string.IsNullOrEmpty(catFilter))
                {
                    sb.Append(" AND a.AssetCategory = @gCat ");
                    cmd.Parameters.Add("@gCat", SqlDbType.NVarChar, 100).Value = catFilter;
                }
                sb.Append(" ORDER BY d.SortOrder, a.AssetCode;");
                cmd.CommandText = sb.ToString();

                DataTable dtItems = new DataTable();
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dtItems);

                string prevItem = ddlG47Asset.SelectedValue;
                ddlG47Asset.Items.Clear();
                ddlG47Asset.Items.Add(new ListItem("-- Select Item --", "0"));
                foreach (DataRow r in dtItems.Rows)
                {
                    string bs = Convert.ToString(r["BaseShipName"]);
                    string text = Convert.ToString(r["AssetCode"]) + " - " + Convert.ToString(r["AssetCategory"]) + " (" + Convert.ToString(r["DepartmentName"]) + " | " + bs + ")";
                    ddlG47Asset.Items.Add(new ListItem(text, Convert.ToString(r["AssetID"])));
                }
                if (!string.IsNullOrEmpty(prevItem) && ddlG47Asset.Items.FindByValue(prevItem) != null)
                    ddlG47Asset.SelectedValue = prevItem;
            }
            UpdateG47SelectedItemDetails();
        }

        protected void ddlG47Asset_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            UpdateG47SelectedItemDetails();
        }

        private void UpdateG47SelectedItemDetails()
        {
            int assetId;
            if (!int.TryParse(ddlG47Asset.SelectedValue, out assetId) || assetId <= 0)
            {
                divG47SelectedItemInfo.Visible = false;
                lblG47SelectedItemDetails.Text = string.Empty;
                return;
            }

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT a.AssetCode, a.AssetCategory, ISNULL(a.PurchaseType, N'-') AS PurchaseType,
       d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName,
       ISNULL(a.MakeName, N'') AS MakeName, ISNULL(a.ModelName, N'') AS ModelName, ISNULL(a.SerialNumber, N'') AS SerialNumber,
       a.PurchaseDate, ISNULL(a.WarrantyPeriod, N'') AS WarrantyPeriod, ISNULL(a.AssetStatus, N'-') AS AssetStatus
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE a.AssetID = @id;", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        divG47SelectedItemInfo.Visible = false;
                        lblG47SelectedItemDetails.Text = string.Empty;
                        return;
                    }

                    string makeModel = (Convert.ToString(r["MakeName"]) + " " + Convert.ToString(r["ModelName"])).Trim();
                    string serial = Convert.ToString(r["SerialNumber"]).Trim();
                    string makeSerial = string.IsNullOrEmpty(makeModel) ? "-" : makeModel;
                    if (!string.IsNullOrEmpty(serial)) makeSerial += " (SN: " + serial + ")";

                    string purchaseText = "Not recorded";
                    string warrantyText = string.IsNullOrWhiteSpace(Convert.ToString(r["WarrantyPeriod"])) ? "Not recorded" : Convert.ToString(r["WarrantyPeriod"]).Trim();
                    if (r["PurchaseDate"] != DBNull.Value)
                    {
                        DateTime pDate = Convert.ToDateTime(r["PurchaseDate"]).Date;
                        purchaseText = pDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " (" + FormatDatePeriod(pDate, DateTime.Today) + ")";
                        DateTime warrantyEnd;
                        if (TryComputeWarrantyEndDate(pDate, Convert.ToString(r["WarrantyPeriod"]), out warrantyEnd))
                        {
                            warrantyText += warrantyEnd >= DateTime.Today
                                ? " (Active until " + warrantyEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ")"
                                : " (Expired on " + warrantyEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ")";
                        }
                    }

                    var sb = new System.Text.StringBuilder();
                    sb.Append("<div><strong>Type:</strong> " + Server.HtmlEncode(Convert.ToString(r["AssetCategory"]) + " • " + Convert.ToString(r["PurchaseType"])) + "</div>");
                    sb.Append("<div><strong>End User / Location:</strong> " + Server.HtmlEncode(Convert.ToString(r["DepartmentName"]) + " | " + Convert.ToString(r["BaseShipName"])) + "</div>");
                    sb.Append("<div><strong>Make / Model / SN:</strong> " + Server.HtmlEncode(makeSerial) + "</div>");
                    sb.Append("<div><strong>Purchase Date &amp; Period:</strong> " + Server.HtmlEncode(purchaseText) + "</div>");
                    sb.Append("<div><strong>Warranty:</strong> " + Server.HtmlEncode(warrantyText) + "</div>");
                    sb.Append("<div><strong>Current Status:</strong> " + Server.HtmlEncode(Convert.ToString(r["AssetStatus"])) + "</div>");

                    lblG47SelectedItemDetails.Text = sb.ToString();
                    divG47SelectedItemInfo.Visible = true;
                }
            }
        }

        protected void btnSaveG47Form_Click(object sender, EventArgs e)
        {
            HideAlert();
            int assetId;
            if (!int.TryParse(ddlG47Asset.SelectedValue, out assetId) || assetId <= 0)
            {
                txtG47FormPassword.Text = string.Empty;
                ShowAlert("Please select an item to write off.", false);
                return;
            }

            string password = txtG47FormPassword.Text ?? string.Empty;
            txtG47FormPassword.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(password))
            {
                ShowAlert("Please enter your login password to confirm this G47 Action.", false);
                return;
            }

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out pwdError))
            {
                ShowAlert(string.IsNullOrWhiteSpace(pwdError) ? "Incorrect password. G47 Action cancelled." : pwdError, false);
                return;
            }

            DateTime g47Date;
            string dtText = (txtG47FormDate.Text ?? string.Empty).Trim();
            if (!DateTime.TryParseExact(dtText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out g47Date) && !DateTime.TryParse(dtText, out g47Date))
            {
                ShowAlert("Please enter a valid G47 Date.", false);
                return;
            }

            string refNo = (txtG47FormRefNo.Text ?? string.Empty).Trim();
            string remarks = (txtG47FormRemarks.Text ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                bool alreadyWrittenOff = false;
                using (var chk = new SqlCommand("SELECT DepartmentID, ISNULL(IsWrittenOff, 0) AS IsWrittenOff FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    using (var r = chk.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            ShowAlert("Selected item was not found.", false);
                            return;
                        }
                        deptId = Convert.ToInt32(r["DepartmentID"]);
                        alreadyWrittenOff = Convert.ToBoolean(r["IsWrittenOff"]);
                    }
                }

                if (!CanManageDepartmentId(deptId) && !CanDeleteDepartmentId(deptId))
                {
                    ShowAlert("Access denied: you do not have permission to place G47 for this department.", false);
                    return;
                }
                if (alreadyWrittenOff)
                {
                    BindG47AssetDropdown();
                    BindG47Grid();
                    ShowAlert("This item is already written off.", false);
                    return;
                }

                using (var upd = new SqlCommand(@"
UPDATE dbo.Asset_Registry_Items
SET IsWrittenOff = 1,
    AssetStatus = N'G47 Action',
    G47RefNo = @refNo,
    G47Date = @g47Date,
    G47Remarks = @remarks,
    G47PlacedByName = @actor,
    G47PlacedUtc = SYSUTCDATETIME(),
    ModifiedByNIC = @nic,
    ModifiedByName = @actor,
    ModifiedUtc = SYSUTCDATETIME()
WHERE AssetID = @id;", con))
                {
                    upd.Parameters.Add("@refNo", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(refNo) ? (object)DBNull.Value : refNo;
                    upd.Parameters.Add("@g47Date", SqlDbType.Date).Value = g47Date.Date;
                    upd.Parameters.Add("@remarks", SqlDbType.NVarChar, 500).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                    upd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    upd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    upd.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    upd.ExecuteNonQuery();
                }
            }

            ClearG47Form();
            BindG47AssetDropdown();
            BindG47Grid();
            BindAssetsGrid();
            ShowAlert("G47 Action placed. Item has been reduced from active stock and added to the G47 Action List.", true);
        }

        protected void btnClearG47Form_Click(object sender, EventArgs e)
        {
            HideAlert();
            ClearG47Form();
        }

        private void ClearG47Form()
        {
            if (ddlG47Asset.Items.Count > 0) ddlG47Asset.SelectedIndex = 0;
            txtG47FormRefNo.Text = string.Empty;
            txtG47FormDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtG47FormRemarks.Text = string.Empty;
            txtG47FormPassword.Text = string.Empty;
            divG47SelectedItemInfo.Visible = false;
            lblG47SelectedItemDetails.Text = string.Empty;
        }

        private void BindG47Grid()
        {
            EnsureUserDepartmentSetsLoaded();
            var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.DepartmentID, a.AssetCode, a.AssetCategory, ISNULL(a.PurchaseType, N'') AS PurchaseType,
       d.DepartmentName, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName,
       ISNULL(a.MakeName, N'') AS MakeName, ISNULL(a.ModelName, N'') AS ModelName,
       a.PurchaseDate, ISNULL(a.WarrantyPeriod, N'') AS WarrantyPeriod,
       ISNULL(a.G47RefNo, N'') AS G47RefNo, a.G47Date, ISNULL(a.G47Remarks, N'') AS G47Remarks,
       ISNULL(a.G47PlacedByName, N'') AS G47PlacedByName
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 AND ISNULL(a.IsWrittenOff, 0) = 1 ");

            var cmd = new SqlCommand();
            if (!HasTotalView)
            {
                if (_viewableDeptIds.Count == 0)
                {
                    gvG47List.DataSource = new DataTable();
                    gvG47List.DataBind();
                    lblG47Count.Text = "0 items";
                    return;
                }
                var ids = _viewableDeptIds.ToList();
                var pNames = new List<string>();
                for (int i = 0; i < ids.Count; i++)
                {
                    string p = "@g47d" + i;
                    pNames.Add(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                }
                sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
            }
            sb.Append(" ORDER BY a.G47Date DESC, a.AssetID DESC;");
            cmd.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                cmd.Connection = con;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            gvG47List.DataSource = dt;
            gvG47List.DataBind();
            lblG47Count.Text = dt.Rows.Count == 1 ? "1 item" : dt.Rows.Count + " items";
        }

        protected void gvG47List_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideAlert();
            if (e.CommandName != "ReverseG47") return;
            int assetId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out assetId) || assetId <= 0) return;

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT DepartmentID, AssetCode, AssetCategory FROM dbo.Asset_Registry_Items WHERE AssetID = @id AND ISNULL(IsWrittenOff, 0) = 1;", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;
                    int deptId = Convert.ToInt32(r["DepartmentID"]);
                    if (!CanManageDepartmentId(deptId) && !CanDeleteDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you do not have permission to reverse G47 for this department.", false);
                        return;
                    }
                    hdnReverseG47AssetId.Value = Convert.ToString(assetId);
                    lblReverseG47Info.Text = Server.HtmlEncode(Convert.ToString(r["AssetCode"]) + " (" + Convert.ToString(r["AssetCategory"]) + ")");
                    txtReverseG47Password.Text = string.Empty;
                    pnlReverseG47Confirm.Visible = true;
                }
            }
        }

        protected void btnConfirmReverseG47_Click(object sender, EventArgs e)
        {
            HideAlert();
            int assetId;
            if (!int.TryParse(hdnReverseG47AssetId.Value, out assetId) || assetId <= 0)
            {
                pnlReverseG47Confirm.Visible = false;
                return;
            }

            string password = txtReverseG47Password.Text ?? string.Empty;
            txtReverseG47Password.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(password))
            {
                ShowAlert("Please enter your login password to reverse this G47 Action.", false);
                return;
            }

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out pwdError))
            {
                ShowAlert(string.IsNullOrWhiteSpace(pwdError) ? "Incorrect password. Reverse G47 Action cancelled." : pwdError, false);
                return;
            }

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id AND ISNULL(IsWrittenOff, 0) = 1;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value)
                    {
                        pnlReverseG47Confirm.Visible = false;
                        return;
                    }
                    deptId = Convert.ToInt32(obj);
                }

                if (!CanManageDepartmentId(deptId) && !CanDeleteDepartmentId(deptId))
                {
                    ShowAlert("Access denied: you do not have permission for this department.", false);
                    return;
                }

                using (var rev = new SqlCommand(@"
UPDATE dbo.Asset_Registry_Items
SET IsWrittenOff = 0,
    AssetStatus = N'OP',
    G47RefNo = NULL,
    G47Date = NULL,
    G47Remarks = NULL,
    G47PlacedByName = NULL,
    G47PlacedUtc = NULL,
    ModifiedByNIC = @nic,
    ModifiedByName = @actor,
    ModifiedUtc = SYSUTCDATETIME()
WHERE AssetID = @id;", con))
                {
                    rev.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    rev.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    rev.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    rev.ExecuteNonQuery();
                }
            }

            hdnReverseG47AssetId.Value = "0";
            txtReverseG47Password.Text = string.Empty;
            pnlReverseG47Confirm.Visible = false;
            BindG47AssetDropdown();
            BindG47Grid();
            BindAssetsGrid();
            ShowAlert("G47 Action reversed and item restored to active stock (Status: OP).", true);
        }

        protected void btnCancelReverseG47_Click(object sender, EventArgs e)
        {
            HideAlert();
            hdnReverseG47AssetId.Value = "0";
            txtReverseG47Password.Text = string.Empty;
            pnlReverseG47Confirm.Visible = false;
        }

        #endregion

        protected void gvRepairs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideAlert();
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Repairs WHERE RepairID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value) return;
                    deptId = Convert.ToInt32(obj);
                }

                if (e.CommandName == "EditRepair")
                {
                    if (!CanManageDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you can only edit repairs in your authorized department(s).", false);
                        return;
                    }
                    LoadRepairDropdowns();
                    using (var cmd = new SqlCommand("SELECT * FROM dbo.Asset_Repairs WHERE RepairID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnEditRepairId.Value = Convert.ToString(id);
                                lblRepairFormTitle.Text = "Edit Repair Record";
                                SelectOrInsertDropdownValue(ddlRepairAsset, Convert.ToString(r["AssetID"]));
                                UpdateRepairAssetPeriodInfo();
                                SelectOrInsertDropdownValue(ddlRepairType, Convert.ToString(r["RepairType"]));
                                SelectOrInsertDropdownValue(ddlRepairCompanyMode, Convert.ToString(r["RepairCompanyMode"]));
                                divRepairExternalCompany.Visible = string.Equals(ddlRepairCompanyMode.SelectedValue, "External", StringComparison.OrdinalIgnoreCase);
                                SelectOrInsertDropdownValue(ddlRepairExternalCompany, Convert.ToString(r["ExternalCompanyName"]));
                                txtRepairHandoverDate.Text = r["DateHandedToRepair"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["DateHandedToRepair"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                txtRepairRemarks.Text = Convert.ToString(r["RepairRemarks"]);
                            }
                        }
                    }
                    return;
                }

                if (e.CommandName == "MarkCompleted" || e.CommandName == "HandOverRepair" || e.CommandName == "CompleteRepair")
                {
                    if (!CanAddDepartmentId(deptId) && !CanManageDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you do not have permission for this department.", false);
                        return;
                    }
                    using (var cmd = new SqlCommand(@"SELECT a.AssetCode, a.AssetCategory, ISNULL(a.BaseShipName, N'') AS BaseShipName,
                               r.RepairStatus, r.DateRepairCompleted, ISNULL(r.RepairRemarks, N'') AS RepairRemarks,
                               ISNULL(r.HandedOverToUser, N'') AS HandedOverToUser
                        FROM dbo.Asset_Repairs r
                        INNER JOIN dbo.Asset_Registry_Items a ON a.AssetID = r.AssetID
                        WHERE r.RepairID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                string currentStatus = Convert.ToString(r["RepairStatus"]);
                                if (string.Equals(currentStatus, "OP", StringComparison.OrdinalIgnoreCase))
                                {
                                    ShowAlert("This repair is already completed and handed over (OP).", false);
                                    return;
                                }

                                bool isHandoverMode = e.CommandName == "HandOverRepair"
                                    || string.Equals(currentStatus, "Completed", StringComparison.OrdinalIgnoreCase);

                                hdnCompleteRepairId.Value = Convert.ToString(id);
                                hdnCompleteRepairMode.Value = isHandoverMode ? "HANDOVER" : "COMPLETE";
                                lblCompleteRepairInfo.Text = Server.HtmlEncode(Convert.ToString(r["AssetCode"]) + " (" + Convert.ToString(r["AssetCategory"]) + ")");

                                BindSimpleLookupDropdown(ddlCompleteHandoverBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "-- Keep Current / Not Allocated --");
                                string curBase = Convert.ToString(r["BaseShipName"]);
                                if (!string.IsNullOrEmpty(curBase) && ddlCompleteHandoverBaseShip.Items.FindByValue(curBase) != null)
                                    ddlCompleteHandoverBaseShip.SelectedValue = curBase;

                                txtCompleteHandoverTo.Text = Convert.ToString(r["HandedOverToUser"]);
                                txtCompleteRepairRemarks.Text = Convert.ToString(r["RepairRemarks"]);
                                txtCompleteReturnDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                                if (isHandoverMode)
                                {
                                    lblCompletePanelTitle.Text = "Hand Over Repaired Item to End User:";
                                    string completedOn = r["DateRepairCompleted"] == DBNull.Value
                                        ? "Ready"
                                        : "Repair completed on " + Convert.ToDateTime(r["DateRepairCompleted"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                    lblCompleteRepairMeta.Text = completedOn;
                                    lblCompleteRepairMeta.Visible = true;

                                    divRepairCompletionFields.Visible = false;
                                    chkAlsoHandOverNow.Checked = true;
                                    divRepairHandoverFields.Visible = true;
                                    btnConfirmCompleteRepair.Text = "Confirm Hand Over to End User";
                                }
                                else
                                {
                                    lblCompletePanelTitle.Text = "Mark Repair Completed:";
                                    lblCompleteRepairMeta.Text = string.Empty;
                                    lblCompleteRepairMeta.Visible = false;

                                    txtRepairCompletedDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                    divRepairCompletionFields.Visible = true;
                                    chkAlsoHandOverNow.Checked = false;
                                    divRepairHandoverFields.Visible = false;
                                    btnConfirmCompleteRepair.Text = "Mark Repair Completed (Set OP)";
                                }

                                pnlCompleteRepair.Visible = true;
                            }
                        }
                    }
                    return;
                }

                if (e.CommandName == "DeleteRepair")
                {
                    if (!CanDeleteDepartmentId(deptId))
                    {
                        ShowAlert("Access denied: you do not have delete permission for this department.", false);
                        return;
                    }
                    using (var del = new SqlCommand("DELETE FROM dbo.Asset_Repairs WHERE RepairID = @id;", con))
                    {
                        del.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        del.ExecuteNonQuery();
                    }
                    if (hdnEditRepairId.Value == Convert.ToString(id)) ClearRepairForm();
                    if (hdnCompleteRepairId.Value == Convert.ToString(id)) ResetCompleteRepairPanel();
                    BindRepairsGrid();
                    ShowAlert("Repair record deleted.", true);
                }
            }
        }

        protected void chkAlsoHandOverNow_CheckedChanged(object sender, EventArgs e)
        {
            HideAlert();
            bool alsoHandOver = chkAlsoHandOverNow.Checked;
            divRepairHandoverFields.Visible = alsoHandOver;
            if (alsoHandOver && string.IsNullOrWhiteSpace(txtCompleteReturnDate.Text))
            {
                txtCompleteReturnDate.Text = string.IsNullOrWhiteSpace(txtRepairCompletedDate.Text)
                    ? DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    : txtRepairCompletedDate.Text;
            }
            btnConfirmCompleteRepair.Text = alsoHandOver
                ? "Complete & Hand Over (Set OP)"
                : "Mark Repair Completed (Set OP)";
        }

        protected void btnConfirmCompleteRepair_Click(object sender, EventArgs e)
        {
            HideAlert();
            int id;
            if (!int.TryParse(hdnCompleteRepairId.Value, out id) || id <= 0)
            {
                pnlCompleteRepair.Visible = false;
                return;
            }

            bool isHandoverOnlyMode = string.Equals(hdnCompleteRepairMode.Value, "HANDOVER", StringComparison.OrdinalIgnoreCase);
            bool alsoHandOver = isHandoverOnlyMode || chkAlsoHandOverNow.Checked;

            DateTime completedDate = DateTime.Today;
            if (!isHandoverOnlyMode)
            {
                string cdText = (txtRepairCompletedDate.Text ?? string.Empty).Trim();
                if (!DateTime.TryParseExact(cdText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out completedDate) && !DateTime.TryParse(cdText, out completedDate))
                {
                    ShowAlert("Please enter a valid Repair Completed Date.", false);
                    return;
                }
            }

            DateTime returnDate = DateTime.Today;
            if (alsoHandOver)
            {
                string rdText = (txtCompleteReturnDate.Text ?? string.Empty).Trim();
                if (!DateTime.TryParseExact(rdText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out returnDate) && !DateTime.TryParse(rdText, out returnDate))
                {
                    ShowAlert("Please enter a valid Hand Over Date.", false);
                    return;
                }
            }

            string remarks = (txtCompleteRepairRemarks.Text ?? string.Empty).Trim();
            string handoverBaseShip = (ddlCompleteHandoverBaseShip.SelectedValue ?? string.Empty).Trim();
            string handoverToUser = (txtCompleteHandoverTo.Text ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                int assetId = 0;
                string currentStatus = string.Empty;
                DateTime? dateToRepair = null;
                DateTime? existingCompletedDate = null;

                using (var chk = new SqlCommand("SELECT DepartmentID, AssetID, RepairStatus, DateHandedToRepair, DateRepairCompleted FROM dbo.Asset_Repairs WHERE RepairID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    using (var r = chk.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            pnlCompleteRepair.Visible = false;
                            return;
                        }
                        deptId = Convert.ToInt32(r["DepartmentID"]);
                        assetId = Convert.ToInt32(r["AssetID"]);
                        currentStatus = Convert.ToString(r["RepairStatus"]);
                        if (r["DateHandedToRepair"] != DBNull.Value)
                            dateToRepair = Convert.ToDateTime(r["DateHandedToRepair"]).Date;
                        if (r["DateRepairCompleted"] != DBNull.Value)
                            existingCompletedDate = Convert.ToDateTime(r["DateRepairCompleted"]).Date;
                    }
                }

                if (!CanAddDepartmentId(deptId) && !CanManageDepartmentId(deptId))
                {
                    ShowAlert("Access denied for this department.", false);
                    return;
                }
                if (string.Equals(currentStatus, "OP", StringComparison.OrdinalIgnoreCase))
                {
                    pnlCompleteRepair.Visible = false;
                    BindRepairsGrid();
                    ShowAlert("This repair record has already been handed over (OP).", false);
                    return;
                }

                if (!isHandoverOnlyMode && dateToRepair.HasValue && completedDate.Date < dateToRepair.Value)
                {
                    ShowAlert("Repair Completed Date cannot be earlier than Date Handed Over to Repair (" + dateToRepair.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ").", false);
                    return;
                }

                DateTime effectiveCompletedDate = isHandoverOnlyMode
                    ? (existingCompletedDate ?? returnDate.Date)
                    : completedDate.Date;

                if (alsoHandOver)
                {
                    if (dateToRepair.HasValue && returnDate.Date < dateToRepair.Value)
                    {
                        ShowAlert("Hand Over Date cannot be earlier than Date Handed Over to Repair (" + dateToRepair.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ").", false);
                        return;
                    }
                    if (returnDate.Date < effectiveCompletedDate)
                    {
                        ShowAlert("Hand Over Date cannot be earlier than Repair Completed Date (" + effectiveCompletedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ").", false);
                        return;
                    }
                }

                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        string nextRepairStatus = alsoHandOver ? "OP" : "Completed";
                        using (var upd = new SqlCommand(@"
UPDATE dbo.Asset_Repairs
SET RepairStatus = @rStat,
    DateRepairCompleted = @cDate,
    DateHandedToEndUser = CASE WHEN @doHandover = 1 THEN @rDate ELSE DateHandedToEndUser END,
    HandedOverToBaseShip = CASE WHEN @doHandover = 1 THEN @hBase ELSE HandedOverToBaseShip END,
    HandedOverToUser = CASE WHEN @doHandover = 1 THEN @hUser ELSE HandedOverToUser END,
    RepairRemarks = @rem,
    ModifiedByNIC = @nic,
    ModifiedByName = @actor,
    ModifiedUtc = SYSUTCDATETIME()
WHERE RepairID = @id;

UPDATE dbo.Asset_Registry_Items
SET AssetStatus = N'OP',
    BaseShipName = CASE WHEN @doHandover = 1 AND @hBase IS NOT NULL THEN @hBase ELSE BaseShipName END,
    ModifiedByNIC = @nic,
    ModifiedByName = @actor,
    ModifiedUtc = SYSUTCDATETIME()
WHERE AssetID = @aid AND ISNULL(IsWrittenOff, 0) = 0;", con, tx))
                        {
                            upd.Parameters.Add("@rStat", SqlDbType.NVarChar, 50).Value = nextRepairStatus;
                            upd.Parameters.Add("@cDate", SqlDbType.Date).Value = effectiveCompletedDate;
                            upd.Parameters.Add("@doHandover", SqlDbType.Bit).Value = alsoHandOver ? 1 : 0;
                            upd.Parameters.Add("@rDate", SqlDbType.Date).Value = alsoHandOver ? (object)returnDate.Date : DBNull.Value;
                            upd.Parameters.Add("@hBase", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(handoverBaseShip) ? (object)DBNull.Value : handoverBaseShip;
                            upd.Parameters.Add("@hUser", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(handoverToUser) ? (object)DBNull.Value : handoverToUser;
                            upd.Parameters.Add("@rem", SqlDbType.NVarChar, 500).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                            upd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                            upd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                            upd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            upd.Parameters.Add("@aid", SqlDbType.Int).Value = assetId;
                            upd.ExecuteNonQuery();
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

            ResetCompleteRepairPanel();
            BindRepairsGrid();
            ShowAlert(
                alsoHandOver
                    ? "Repair completed and item handed over to end user (Status: OP)."
                    : "Repair marked as Completed (Item Status: OP). Click 'Hand Over' when issued to the end user.",
                true);
        }

        protected void btnCancelCompleteRepair_Click(object sender, EventArgs e)
        {
            HideAlert();
            ResetCompleteRepairPanel();
        }

        private void ResetCompleteRepairPanel()
        {
            hdnCompleteRepairId.Value = "0";
            hdnCompleteRepairMode.Value = "COMPLETE";
            txtRepairCompletedDate.Text = string.Empty;
            txtCompleteReturnDate.Text = string.Empty;
            txtCompleteHandoverTo.Text = string.Empty;
            txtCompleteRepairRemarks.Text = string.Empty;
            chkAlsoHandOverNow.Checked = false;
            divRepairCompletionFields.Visible = true;
            divRepairHandoverFields.Visible = false;
            lblCompleteRepairMeta.Visible = false;
            pnlCompleteRepair.Visible = false;
        }

        private void LoadBaseShipTabControls()
        {
            EnsureUserDepartmentSetsLoaded();
            BindSimpleLookupDropdown(ddlDirectBaseShip, "SELECT BaseShipName FROM dbo.Asset_Bases_Ships WHERE IsActive = 1 ORDER BY SortOrder, BaseShipName;", "-- Select Base / Ship --");

            DataTable dtDepts = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM dbo.Asset_Departments WHERE IsActive = 1 ORDER BY SortOrder, DepartmentName;", con))
                da.Fill(dtDepts);
            string prevDept = ddlDirectDept.SelectedValue;
            ddlDirectDept.Items.Clear();
            foreach (DataRow r in dtDepts.Rows)
            {
                int id = Convert.ToInt32(r["DepartmentID"]);
                if (CanAddDepartmentId(id))
                    ddlDirectDept.Items.Add(new ListItem(Convert.ToString(r["DepartmentName"]), id.ToString(CultureInfo.InvariantCulture)));
            }
            if (!string.IsNullOrEmpty(prevDept) && ddlDirectDept.Items.FindByValue(prevDept) != null)
                ddlDirectDept.SelectedValue = prevDept;

            BindSimpleLookupDropdown(ddlDirectCat, "SELECT CategoryName FROM dbo.Asset_Categories WHERE IsActive = 1 ORDER BY SortOrder, CategoryName;", "-- Select Category --");
            if (string.IsNullOrEmpty(ddlDirectCat.SelectedValue) && ddlDirectCat.Items.Count > 1)
                ddlDirectCat.SelectedIndex = 1;
            lblDirectPrefix.Text = ResolveCategoryPrefix(ddlDirectCat.SelectedValue);

            BindSimpleLookupDropdown(ddlDirectPurchaseType, "SELECT PurchaseTypeName FROM dbo.Asset_Purchase_Types WHERE IsActive = 1 ORDER BY SortOrder, PurchaseTypeName;", "-- Select Purchase Type --");
            if (string.IsNullOrEmpty(ddlDirectPurchaseType.SelectedValue) && ddlDirectPurchaseType.Items.Count > 1)
                ddlDirectPurchaseType.SelectedIndex = 1;

            BindSimpleLookupDropdown(ddlDirectStatus, "SELECT StatusName FROM dbo.Asset_Statuses WHERE IsActive = 1 ORDER BY SortOrder, StatusName;", "-- Select Status --");
            if (string.IsNullOrEmpty(ddlDirectStatus.SelectedValue) && ddlDirectStatus.Items.FindByValue("OP") != null)
                ddlDirectStatus.SelectedValue = "OP";

            BindSimpleLookupDropdown(ddlDirectMake, "SELECT MakeName FROM dbo.Asset_Makes WHERE IsActive = 1 ORDER BY SortOrder, MakeName;", "-- Select Make --");
            BindSimpleLookupDropdown(ddlDirectModel, "SELECT ModelName FROM dbo.Asset_Models WHERE IsActive = 1 ORDER BY SortOrder, ModelName;", "-- Select Model --");
            BindSimpleLookupDropdown(ddlDirectCompany, "SELECT CompanyName FROM dbo.Asset_Companies WHERE IsActive = 1 ORDER BY SortOrder, CompanyName;", "-- Select Company --");

            LoadExistingItemsForBaseShip();
        }

        private void LoadExistingItemsForBaseShip()
        {
            EnsureUserDepartmentSetsLoaded();
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, a.AssetCategory, ISNULL(a.BaseShipName, N'Not Allocated') AS BaseShipName
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 AND ISNULL(a.IsWrittenOff, 0) = 0 ");
                var cmd = new SqlCommand { Connection = con };
                if (!IsSystemAdmin)
                {
                    if (_addableDeptIds.Count == 0)
                    {
                        ddlExistingItemForBaseShip.Items.Clear();
                        ddlExistingItemForBaseShip.Items.Add(new ListItem("-- No Items Available --", "0"));
                        return;
                    }
                    var ids = _addableDeptIds.ToList();
                    var pNames = new List<string>();
                    for (int i = 0; i < ids.Count; i++)
                    {
                        string p = "@bd" + i;
                        pNames.Add(p);
                        cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                    }
                    sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
                }
                int selectedDeptId;
                if (int.TryParse(ddlDirectDept.SelectedValue, out selectedDeptId) && selectedDeptId > 0)
                {
                    sb.Append(" AND a.DepartmentID = @selDept ");
                    cmd.Parameters.Add("@selDept", SqlDbType.Int).Value = selectedDeptId;
                }
                sb.Append(" ORDER BY CASE WHEN ISNULL(a.BaseShipName, N'Not Allocated') = N'Not Allocated' THEN 0 ELSE 1 END, a.AssetCode;");
                cmd.CommandText = sb.ToString();

                DataTable dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);

                ddlExistingItemForBaseShip.Items.Clear();
                ddlExistingItemForBaseShip.Items.Add(new ListItem("-- Select Registered Item --", "0"));
                foreach (DataRow r in dt.Rows)
                {
                    string lbl = Convert.ToString(r["AssetCode"]) + " - " + Convert.ToString(r["AssetCategory"]) + " [" + Convert.ToString(r["BaseShipName"]) + "]";
                    ddlExistingItemForBaseShip.Items.Add(new ListItem(lbl, Convert.ToString(r["AssetID"])));
                }
            }
        }

        private void BindBaseShipItemsGrid()
        {
            string baseShip = (ddlDirectBaseShip.SelectedValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(baseShip))
            {
                gvBaseShipItems.DataSource = new DataTable();
                gvBaseShipItems.DataBind();
                lblBaseShipItemCount.Text = "0 items";
                return;
            }

            EnsureUserDepartmentSetsLoaded();
            var sb = new System.Text.StringBuilder(@"
SELECT a.AssetID, a.AssetCode, d.DepartmentName, a.AssetCategory, ISNULL(a.AssetStatus, N'') AS AssetStatus
FROM dbo.Asset_Registry_Items a
INNER JOIN dbo.Asset_Departments d ON d.DepartmentID = a.DepartmentID
WHERE d.IsActive = 1 AND ISNULL(a.IsWrittenOff, 0) = 0 AND a.BaseShipName = @baseShip ");
            var cmd = new SqlCommand();
            cmd.Parameters.Add("@baseShip", SqlDbType.NVarChar, 150).Value = baseShip;

            if (!HasTotalView)
            {
                if (_viewableDeptIds.Count == 0)
                {
                    gvBaseShipItems.DataSource = new DataTable();
                    gvBaseShipItems.DataBind();
                    lblBaseShipItemCount.Text = "0 items";
                    return;
                }
                var ids = _viewableDeptIds.ToList();
                var pNames = new List<string>();
                for (int i = 0; i < ids.Count; i++)
                {
                    string p = "@gd" + i;
                    pNames.Add(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                }
                sb.Append(" AND a.DepartmentID IN (" + string.Join(",", pNames) + ") ");
            }
            int selectedDeptId;
            if (int.TryParse(ddlDirectDept.SelectedValue, out selectedDeptId) && selectedDeptId > 0)
            {
                sb.Append(" AND a.DepartmentID = @selDept ");
                cmd.Parameters.Add("@selDept", SqlDbType.Int).Value = selectedDeptId;
            }
            sb.Append(" ORDER BY a.AssetID DESC;");
            cmd.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                cmd.Connection = con;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            gvBaseShipItems.DataSource = dt;
            gvBaseShipItems.DataBind();
            lblBaseShipItemCount.Text = dt.Rows.Count == 1 ? "1 item" : dt.Rows.Count + " items";
        }

        protected void ddlDirectBaseShip_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            BindBaseShipItemsGrid();
        }

        protected void ddlDirectDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAlert();
            LoadExistingItemsForBaseShip();
            BindBaseShipItemsGrid();
        }

        protected void ddlDirectCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDirectPrefix.Text = ResolveCategoryPrefix(ddlDirectCat.SelectedValue);
        }

        protected void btnAllocateExistingToBaseShip_Click(object sender, EventArgs e)
        {
            HideAlert();
            string baseShip = (ddlDirectBaseShip.SelectedValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(baseShip))
            {
                ShowAlert("Please select a Base / Ship first.", false);
                return;
            }
            int assetId;
            if (!int.TryParse(ddlExistingItemForBaseShip.SelectedValue, out assetId) || assetId <= 0)
            {
                ShowAlert("Please select a registered item to allocate.", false);
                return;
            }

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                int deptId = 0;
                using (var chk = new SqlCommand("SELECT DepartmentID FROM dbo.Asset_Registry_Items WHERE AssetID = @id;", con))
                {
                    chk.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    object obj = chk.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value) return;
                    deptId = Convert.ToInt32(obj);
                }
                if (!CanAddDepartmentId(deptId) && !CanManageDepartmentId(deptId))
                {
                    ShowAlert("Access denied for this item's department.", false);
                    return;
                }
                using (var upd = new SqlCommand("UPDATE dbo.Asset_Registry_Items SET BaseShipName = @baseShip, ModifiedByNIC = @nic, ModifiedByName = @actor, ModifiedUtc = SYSUTCDATETIME() WHERE AssetID = @id;", con))
                {
                    upd.Parameters.Add("@baseShip", SqlDbType.NVarChar, 150).Value = baseShip;
                    upd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    upd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    upd.Parameters.Add("@id", SqlDbType.Int).Value = assetId;
                    upd.ExecuteNonQuery();
                }
            }

            LoadExistingItemsForBaseShip();
            BindBaseShipItemsGrid();
            ShowAlert("Item allocated to " + baseShip + ".", true);
        }

        protected void btnSaveDirectBaseShipAsset_Click(object sender, EventArgs e)
        {
            HideAlert();
            string baseShip = (ddlDirectBaseShip.SelectedValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(baseShip))
            {
                ShowAlert("Please select a Base / Ship first.", false);
                return;
            }
            int deptId;
            if (!int.TryParse(ddlDirectDept.SelectedValue, out deptId) || deptId <= 0 || !CanAddDepartmentId(deptId))
            {
                ShowAlert("Please select an authorized Department.", false);
                return;
            }
            string category = (ddlDirectCat.SelectedValue ?? string.Empty).Trim();
            string purchaseType = (ddlDirectPurchaseType.SelectedValue ?? string.Empty).Trim();
            string suffix = (txtDirectSuffix.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(purchaseType) || string.IsNullOrEmpty(suffix))
            {
                ShowAlert("Department, Item Category, Purchase Type, and COM / Asset Number are required.", false);
                return;
            }
            string prefix = ResolveCategoryPrefix(category);
            string fullAssetCode = suffix.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? prefix + suffix.Substring(prefix.Length).TrimStart('-')
                : prefix + suffix.TrimStart('-');

            DateTime? purchaseDate = null;
            string pdText = (txtDirectPurchaseDate.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(pdText))
            {
                DateTime pd;
                if (!DateTime.TryParseExact(pdText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out pd) && !DateTime.TryParse(pdText, out pd))
                {
                    ShowAlert("Please enter a valid Purchase Date.", false);
                    return;
                }
                purchaseDate = pd.Date;
            }

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (var dupCmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Asset_Registry_Items WHERE AssetCode = @code;", con))
                {
                    dupCmd.Parameters.Add("@code", SqlDbType.NVarChar, 60).Value = fullAssetCode;
                    if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                    {
                        ShowAlert("An asset with COM / Asset Number '" + fullAssetCode + "' already exists.", false);
                        return;
                    }
                }

                using (var cmd = new SqlCommand(@"
INSERT INTO dbo.Asset_Registry_Items
    (DepartmentID, BaseShipName, AssetCode, AssetName, AssetCategory, PurchaseType, MakeName, ModelName, SerialNumber, CompanyName, PurchaseDate, WarrantyPeriod, AssetStatus, Quantity, UnitValue, ConditionStatus, CreatedByNIC, CreatedByName)
VALUES
    (@dept, @baseShip, @code, @cat, @cat, @pt, @make, @model, @serial, @company, @pdate, @warranty, @astatus, 1, 0, N'Serviceable', @nic, @actor);", con))
                {
                    cmd.Parameters.Add("@dept", SqlDbType.Int).Value = deptId;
                    cmd.Parameters.Add("@baseShip", SqlDbType.NVarChar, 150).Value = baseShip;
                    cmd.Parameters.Add("@code", SqlDbType.NVarChar, 60).Value = fullAssetCode;
                    cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 100).Value = category;
                    cmd.Parameters.Add("@pt", SqlDbType.NVarChar, 100).Value = purchaseType;
                    cmd.Parameters.Add("@make", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(ddlDirectMake.SelectedValue) ? (object)DBNull.Value : ddlDirectMake.SelectedValue;
                    cmd.Parameters.Add("@model", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(ddlDirectModel.SelectedValue) ? (object)DBNull.Value : ddlDirectModel.SelectedValue;
                    cmd.Parameters.Add("@serial", SqlDbType.NVarChar, 120).Value = string.IsNullOrWhiteSpace(txtDirectSerial.Text) ? (object)DBNull.Value : txtDirectSerial.Text.Trim();
                    cmd.Parameters.Add("@company", SqlDbType.NVarChar, 120).Value = string.IsNullOrEmpty(ddlDirectCompany.SelectedValue) ? (object)DBNull.Value : ddlDirectCompany.SelectedValue;
                    cmd.Parameters.Add("@pdate", SqlDbType.Date).Value = purchaseDate.HasValue ? (object)purchaseDate.Value : DBNull.Value;
                    cmd.Parameters.Add("@warranty", SqlDbType.NVarChar, 60).Value = string.IsNullOrWhiteSpace(txtDirectWarranty.Text) ? (object)DBNull.Value : txtDirectWarranty.Text.Trim();
                    cmd.Parameters.Add("@astatus", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(ddlDirectStatus.SelectedValue) ? (object)DBNull.Value : ddlDirectStatus.SelectedValue;
                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = CurrentNic;
                    cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = CurrentActorName;
                    cmd.ExecuteNonQuery();
                }
            }

            ClearDirectBaseShipForm();
            LoadExistingItemsForBaseShip();
            BindBaseShipItemsGrid();
            ShowAlert("Item '" + fullAssetCode + "' registered directly to " + baseShip + ".", true);
        }

        protected void btnClearDirectBaseShip_Click(object sender, EventArgs e)
        {
            HideAlert();
            ClearDirectBaseShipForm();
        }

        private void ClearDirectBaseShipForm()
        {
            txtDirectSuffix.Text = string.Empty;
            txtDirectSerial.Text = string.Empty;
            txtDirectPurchaseDate.Text = string.Empty;
            txtDirectWarranty.Text = string.Empty;
            if (ddlDirectMake.Items.Count > 0) ddlDirectMake.SelectedIndex = 0;
            if (ddlDirectModel.Items.Count > 0) ddlDirectModel.SelectedIndex = 0;
            if (ddlDirectCompany.Items.Count > 0) ddlDirectCompany.SelectedIndex = 0;
            if (ddlDirectStatus.Items.FindByValue("OP") != null) ddlDirectStatus.SelectedValue = "OP";
            lblDirectPrefix.Text = ResolveCategoryPrefix(ddlDirectCat.SelectedValue);
        }

        protected string GetAssetStatusBadgeClass(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "text-muted";
            string s = status.Trim();
            if (s.Equals("OP", StringComparison.OrdinalIgnoreCase)) return "badge badge-success";
            if (s.IndexOf("Non OP", StringComparison.OrdinalIgnoreCase) >= 0) return "badge badge-danger";
            if (s.IndexOf("G47", StringComparison.OrdinalIgnoreCase) >= 0) return "badge badge-warning";
            return "badge badge-info";
        }

        protected string GetRepairStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
                return "badge badge-info";
            return GetAssetStatusBadgeClass(status);
        }

        protected string GetRepairStageLabel(string status)
        {
            if (string.Equals(status, "OP", StringComparison.OrdinalIgnoreCase))
                return "Handed Over";
            if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
                return "Pending Handover";
            return "In Repair";
        }

        protected void btnSaveUserDeptAccess_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsSystemAdmin) return;
            string nic = ddlAssignUser.SelectedValue;
            int deptId;
            int.TryParse(ddlAssignDept.SelectedValue, out deptId);
            string perm = ddlAssignPerm.SelectedValue;
            bool isHolisticTotalView = (deptId == 0) || string.Equals(perm, "TOTAL_VIEW", StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(nic))
            {
                ShowAlert("Please select a User.", false);
                return;
            }

            if (isHolisticTotalView)
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Total_View')
    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, N'/Asset_Total_View', 1, 0, @actor, GETDATE());
ELSE
    UPDATE dbo.UserPagePermissions SET AllowAccess = 1, AllowActions = 0, ModifiedBy = @actor, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Total_View';

IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Management_Registry.aspx')
    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, N'/Asset_Management_Registry.aspx', 1, 0, @actor, GETDATE());
ELSE
    UPDATE dbo.UserPagePermissions SET AllowAccess = 1, ModifiedBy = @actor, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Management_Registry.aspx';", con))
                    {
                        cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = nic;
                        cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 100).Value = CurrentActorName;
                        cmd.ExecuteNonQuery();
                    }
                }
                BindAdminLists();
                ShowAlert("Holistic / Total View (All Departments) granted.", true);
                return;
            }

            if (deptId <= 0)
            {
                ShowAlert("Please select a Department.", false);
                return;
            }
            bool canManage = perm == "MANAGE" || perm == "EDIT_ONLY";
            bool canAdd = canManage || perm == "ADD_ONLY";
            bool canDelete = perm == "MANAGE" || perm == "VIEW_DELETE";

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.Asset_User_Department_Access WHERE NIC_Number = @nic AND DepartmentID = @dept)
    INSERT INTO dbo.Asset_User_Department_Access (NIC_Number, DepartmentID, CanView, CanAdd, CanManage, CanDelete, CreatedBy)
    VALUES (@nic, @dept, 1, @add, @mgr, @del, @actor);
ELSE
    UPDATE dbo.Asset_User_Department_Access SET CanView = 1, CanAdd = @add, CanManage = @mgr, CanDelete = @del WHERE NIC_Number = @nic AND DepartmentID = @dept;

IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Management_Registry.aspx')
    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, N'/Asset_Management_Registry.aspx', 1, @act, @actor, GETDATE());
ELSE
    UPDATE dbo.UserPagePermissions SET AllowAccess = 1, AllowActions = CASE WHEN @act = 1 THEN 1 ELSE AllowActions END, ModifiedBy = @actor, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Management_Registry.aspx';", con))
                {
                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = nic;
                    cmd.Parameters.Add("@dept", SqlDbType.Int).Value = deptId;
                    cmd.Parameters.Add("@add", SqlDbType.Bit).Value = canAdd;
                    cmd.Parameters.Add("@mgr", SqlDbType.Bit).Value = canManage;
                    cmd.Parameters.Add("@del", SqlDbType.Bit).Value = canDelete;
                    cmd.Parameters.Add("@act", SqlDbType.Bit).Value = (canAdd || canDelete);
                    cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 100).Value = CurrentActorName;
                    cmd.ExecuteNonQuery();
                }
            }
            BindAdminLists();
            ShowAlert("User department access granted.", true);
        }

        protected void gvUserDeptAccess_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!IsSystemAdmin || e.CommandName != "RemoveAccess") return;
            string key = Convert.ToString(e.CommandArgument) ?? string.Empty;
            if (key.StartsWith("TOTAL:", StringComparison.OrdinalIgnoreCase))
            {
                string nic = key.Substring(6);
                using (var con = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("UPDATE dbo.UserPagePermissions SET AllowAccess = 0, AllowActions = 0, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE NIC_Number = @nic AND PageUrl = N'/Asset_Total_View';", con))
                {
                    cmd.Parameters.Add("@nic", SqlDbType.NVarChar, 50).Value = nic;
                    cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 100).Value = CurrentActorName;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                BindAdminLists();
                ShowAlert("Holistic / Total View access removed.", true);
                return;
            }

            int id;
            if (!int.TryParse(key, out id) || id <= 0) return;
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Asset_User_Department_Access WHERE AccessID = @id;", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
            BindAdminLists();
            ShowAlert("Department access removed.", true);
        }

        protected string GetConditionBadgeClass(string condition)
        {
            if (string.Equals(condition, "Serviceable", StringComparison.OrdinalIgnoreCase)) return "badge badge-success";
            if (string.Equals(condition, "Under Repair", StringComparison.OrdinalIgnoreCase)) return "badge badge-warning";
            return "badge badge-danger";
        }

        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = isSuccess ? "alert alert-success shadow-sm mb-3" : "alert alert-danger shadow-sm mb-3";
            lblAlert.Text = Server.HtmlEncode(message);
        }

        private void HideAlert()
        {
            pnlAlert.Visible = false;
            lblAlert.Text = string.Empty;
        }

        private static void EnsureSchema()
        {
            if (schemaVerified) return;
            lock (SchemaLock)
            {
                if (schemaVerified) return;
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.Asset_Departments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Departments (
        DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(120) NOT NULL CONSTRAINT UQ_Asset_DeptName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_DeptSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_DeptActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_DeptCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Departments (DepartmentName, SortOrder, IsActive, CreatedByName)
    VALUES
        (N'IT & Communication', 10, 1, N'system'),
        (N'Logistics & Supply', 20, 1, N'system'),
        (N'Engineering', 30, 1, N'system'),
        (N'Operations', 40, 1, N'system'),
        (N'Administration', 50, 1, N'system'),
        (N'Medical', 60, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_User_Department_Access', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_User_Department_Access (
        AccessID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number NVARCHAR(50) NOT NULL,
        DepartmentID INT NOT NULL CONSTRAINT FK_AssetAccess_Dept FOREIGN KEY REFERENCES dbo.Asset_Departments(DepartmentID),
        CanView BIT NOT NULL CONSTRAINT DF_AssetAccess_View DEFAULT (1),
        CanAdd BIT NOT NULL CONSTRAINT DF_AssetAccess_Add DEFAULT (0),
        CanManage BIT NOT NULL CONSTRAINT DF_AssetAccess_Manage DEFAULT (0),
        CanDelete BIT NOT NULL CONSTRAINT DF_AssetAccess_Delete DEFAULT (0),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_AssetAccess_Created DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Asset_UserDept UNIQUE (NIC_Number, DepartmentID)
    );
END;
IF OBJECT_ID('dbo.Asset_User_Department_Access', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_User_Department_Access', 'CanAdd') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_User_Department_Access ADD CanAdd BIT NOT NULL CONSTRAINT DF_AssetAccess_Add DEFAULT (0);
END;
IF OBJECT_ID('dbo.Asset_User_Department_Access', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_User_Department_Access', 'CanDelete') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_User_Department_Access ADD CanDelete BIT NOT NULL CONSTRAINT DF_AssetAccess_Delete DEFAULT (0);
    EXEC(N'UPDATE dbo.Asset_User_Department_Access SET CanDelete = CanManage;');
END;
IF OBJECT_ID('dbo.Asset_Departments', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Departments', 'BaseShipName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Departments ADD BaseShipName NVARCHAR(150) NULL;
END;
IF OBJECT_ID('dbo.Asset_Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Categories (
        CategoryID INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_CatName UNIQUE,
        CodePrefix NVARCHAR(30) NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_CatSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_CatActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_CatCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Categories (CategoryName, SortOrder, IsActive, CreatedByName)
    VALUES
        (N'IT Equipment', 10, 1, N'system'),
        (N'Furniture', 20, 1, N'system'),
        (N'Office Equipment', 30, 1, N'system'),
        (N'Vehicle / Vessel', 40, 1, N'system'),
        (N'Machinery / Tools', 50, 1, N'system'),
        (N'Communication Gear', 60, 1, N'system'),
        (N'Other', 70, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Categories', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Categories', 'CodePrefix') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Categories ADD CodePrefix NVARCHAR(30) NULL;
END;
IF OBJECT_ID('dbo.Asset_Purchase_Types', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Purchase_Types (
        PurchaseTypeID INT IDENTITY(1,1) PRIMARY KEY,
        PurchaseTypeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_PurchaseTypeName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_PurchaseTypeSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_PurchaseTypeActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_PurchaseTypeCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Purchase_Types (PurchaseTypeName, SortOrder, IsActive, CreatedByName)
    VALUES
        (N'Direct Purchase', 10, 1, N'system'),
        (N'Donation', 20, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Registry_Items (
        AssetID INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentID INT NOT NULL CONSTRAINT FK_AssetItems_Dept FOREIGN KEY REFERENCES dbo.Asset_Departments(DepartmentID),
        AssetCode NVARCHAR(60) NOT NULL,
        AssetName NVARCHAR(200) NOT NULL,
        AssetCategory NVARCHAR(100) NOT NULL,
        SerialNumber NVARCHAR(120) NULL,
        LocationStation NVARCHAR(150) NULL,
        Quantity INT NOT NULL CONSTRAINT DF_AssetItems_Qty DEFAULT (1),
        UnitValue DECIMAL(18,2) NOT NULL CONSTRAINT DF_AssetItems_Val DEFAULT (0),
        PurchaseDate DATE NULL,
        ConditionStatus NVARCHAR(50) NOT NULL CONSTRAINT DF_AssetItems_Cond DEFAULT (N'Serviceable'),
        CustodianName NVARCHAR(150) NULL,
        Remarks NVARCHAR(500) NULL,
        CreatedByNIC NVARCHAR(50) NULL,
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_AssetItems_Created DEFAULT SYSUTCDATETIME(),
        ModifiedByNIC NVARCHAR(50) NULL,
        ModifiedByName NVARCHAR(150) NULL,
        ModifiedUtc DATETIME2 NULL
    );
    CREATE INDEX IX_Asset_Items_Dept ON dbo.Asset_Registry_Items (DepartmentID, AssetCode);
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'PurchaseType') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD PurchaseType NVARCHAR(100) NULL;
END;
IF OBJECT_ID('dbo.Asset_Makes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Makes (
        MakeID INT IDENTITY(1,1) PRIMARY KEY,
        MakeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_MakeName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_MakeSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_MakeActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_MakeCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Makes (MakeName, SortOrder, IsActive, CreatedByName)
    VALUES (N'HP', 10, 1, N'system'), (N'Dell', 20, 1, N'system'), (N'Lenovo', 30, 1, N'system'), (N'Canon', 40, 1, N'system'), (N'Epson', 50, 1, N'system'), (N'APC', 60, 1, N'system'), (N'Other', 70, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Models', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Models (
        ModelID INT IDENTITY(1,1) PRIMARY KEY,
        ModelName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_ModelName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_ModelSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_ModelActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_ModelCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Models (ModelName, SortOrder, IsActive, CreatedByName)
    VALUES (N'OptiPlex', 10, 1, N'system'), (N'ProDesk', 20, 1, N'system'), (N'ThinkCentre', 30, 1, N'system'), (N'LaserJet', 40, 1, N'system'), (N'Smart-UPS', 50, 1, N'system'), (N'Other', 60, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Companies', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Companies (
        CompanyID INT IDENTITY(1,1) PRIMARY KEY,
        CompanyName NVARCHAR(120) NOT NULL CONSTRAINT UQ_Asset_CompanyName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_CompanySort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_CompanyActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_CompanyCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Companies (CompanyName, SortOrder, IsActive, CreatedByName)
    VALUES (N'Metropolitan', 10, 1, N'system'), (N'Singer', 20, 1, N'system'), (N'Abans', 30, 1, N'system'), (N'Softlogic', 40, 1, N'system'), (N'Other', 50, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'MakeName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD MakeName NVARCHAR(100) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'ModelName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD ModelName NVARCHAR(100) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'CompanyName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD CompanyName NVARCHAR(120) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'WarrantyPeriod') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD WarrantyPeriod NVARCHAR(60) NULL;
END;
IF OBJECT_ID('dbo.Asset_Statuses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Statuses (
        StatusID INT IDENTITY(1,1) PRIMARY KEY,
        StatusName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_StatusName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_StatusSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_StatusActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_StatusCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Statuses (StatusName, SortOrder, IsActive, CreatedByName)
    VALUES (N'OP', 10, 1, N'system'), (N'Non OP', 20, 1, N'system'), (N'Place', 30, 1, N'system'), (N'G47 Action', 40, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'AssetStatus') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD AssetStatus NVARCHAR(100) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'IsWrittenOff') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD IsWrittenOff BIT NOT NULL CONSTRAINT DF_AssetItems_WrittenOff DEFAULT (0);
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'G47RefNo') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD G47RefNo NVARCHAR(100) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'G47Date') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD G47Date DATE NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'G47Remarks') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD G47Remarks NVARCHAR(500) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'G47PlacedByName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD G47PlacedByName NVARCHAR(150) NULL;
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'G47PlacedUtc') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD G47PlacedUtc DATETIME2 NULL;
END;
IF OBJECT_ID('dbo.Asset_Bases_Ships', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Bases_Ships (
        BaseShipID INT IDENTITY(1,1) PRIMARY KEY,
        BaseShipName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Asset_BaseShipName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_BaseShipSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_BaseShipActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_BaseShipCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Bases_Ships (BaseShipName, SortOrder, IsActive, CreatedByName)
    VALUES (N'SLCG Headquarters', 10, 1, N'system'), (N'SLCG Suraksha', 20, 1, N'system'), (N'SLCG Samudra Raksha', 30, 1, N'system'), (N'SLCG Kirinda', 40, 1, N'system'), (N'SLCG Galle', 50, 1, N'system'), (N'Other', 60, 1, N'system');
END;
IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Registry_Items', 'BaseShipName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Registry_Items ADD BaseShipName NVARCHAR(150) NULL;
END;
IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Repairs (
        RepairID INT IDENTITY(1,1) PRIMARY KEY,
        AssetID INT NOT NULL CONSTRAINT FK_AssetRepairs_Item FOREIGN KEY REFERENCES dbo.Asset_Registry_Items(AssetID) ON DELETE CASCADE,
        DepartmentID INT NOT NULL,
        EndUserNIC NVARCHAR(50) NULL,
        EndUserDisplay NVARCHAR(200) NULL,
        RepairStatus NVARCHAR(50) NOT NULL,
        RepairType NVARCHAR(50) NOT NULL,
        RepairCompanyMode NVARCHAR(30) NOT NULL,
        ExternalCompanyName NVARCHAR(120) NULL,
        DateHandedToRepair DATE NULL,
        DateHandedToEndUser DATE NULL,
        RepairRemarks NVARCHAR(500) NULL,
        CreatedByNIC NVARCHAR(50) NULL,
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_AssetRepairs_Created DEFAULT SYSUTCDATETIME(),
        ModifiedByNIC NVARCHAR(50) NULL,
        ModifiedByName NVARCHAR(150) NULL,
        ModifiedUtc DATETIME2 NULL
    );
    CREATE INDEX IX_Asset_Repairs_Asset ON dbo.Asset_Repairs (AssetID, DepartmentID);
END;
IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Repairs', 'HandedOverToBaseShip') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Repairs ADD HandedOverToBaseShip NVARCHAR(150) NULL;
END;
IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Repairs', 'HandedOverToUser') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Repairs ADD HandedOverToUser NVARCHAR(150) NULL;
END;
IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Repairs', 'DateRepairCompleted') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Repairs ADD DateRepairCompleted DATE NULL;
END;
IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Repairs', 'DateSentToExternal') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Repairs ADD DateSentToExternal DATE NULL;
END;
IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Repairs', 'DateReceivedFromExternal') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Repairs ADD DateReceivedFromExternal DATE NULL;
END;", con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (var seedCmd = new SqlCommand(@"
UPDATE dbo.Asset_Categories
SET CodePrefix = CASE
    WHEN CategoryName = N'Computer' THEN N'CG-COM-'
    WHEN CategoryName = N'Printer' THEN N'CG-PRI-'
    WHEN CategoryName = N'UPS' THEN N'CG-UPS-'
    WHEN CategoryName = N'IT Equipment' THEN N'CG-IT-'
    WHEN CategoryName = N'Furniture' THEN N'CG-FUR-'
    WHEN CategoryName = N'Office Equipment' THEN N'CG-OFF-'
    WHEN CategoryName = N'Vehicle / Vessel' THEN N'CG-VEH-'
    WHEN CategoryName = N'Machinery / Tools' THEN N'CG-MAC-'
    WHEN CategoryName = N'Communication Gear' THEN N'CG-CMG-'
    WHEN CategoryName = N'Other' THEN N'CG-OTH-'
    ELSE N'CG-' + UPPER(LEFT(REPLACE(CategoryName, N' ', N''), 3)) + N'-'
END
WHERE CodePrefix IS NULL;", con))
                    {
                        seedCmd.ExecuteNonQuery();
                    }
                }
                schemaVerified = true;
            }
        }
    }
}
