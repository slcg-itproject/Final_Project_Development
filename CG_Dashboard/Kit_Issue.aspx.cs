using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Kit_Issue : Page
    {
        [Serializable]
        private class PendingIssueLine
        {
            public int KitItemID { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public string UnitOfMeasure { get; set; }
            public string ItemSize { get; set; }
            public string StockCondition { get; set; }
            public decimal Quantity { get; set; }
            public string LineRemarks { get; set; }
        }

        private const string PendingLinesKey = "KitIssue_PendingLines";

        private List<PendingIssueLine> PendingLines
        {
            get
            {
                var list = ViewState[PendingLinesKey] as List<PendingIssueLine>;
                if (list == null)
                {
                    list = new List<PendingIssueLine>();
                    ViewState[PendingLinesKey] = list;
                }
                return list;
            }
            set { ViewState[PendingLinesKey] = value ?? new List<PendingIssueLine>(); }
        }

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AccessControlService.HasAccess("Kit_Issue.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            try
            {
                KitDatabase.EnsureSchema();

                if (!IsPostBack)
                {
                    string station = BarDatabaseHelper.GetCurrentOperatorStation();
                    bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                           !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                    string displayStation = hasValidStation ? station : "CGKS - SLCG ROHANA";
                    lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                    txtIssueDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    txtStoreLocation.Text = displayStation;
                    PrepareNewVoucherHeader();

                    LoadKitCategoriesDropdown();
                    LoadKitItemsDropdown();
                    RefreshSelectedItemDetails();
                    BindPendingLinesGrid();
                    txtPersonSearch.Focus();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Kit_Issue load failed: {0}", ex);
                ShowStatus("Kit Management database is not configured or unreachable. Please verify KitManagementDB deployment. Details: " + ex.Message, isSuccess: false);
            }
        }

        protected bool CanVoidTransaction => AccessControlService.HasFeatureGrant("/Kit_Void_Transaction");

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Kit_Issue.aspx"))
                return true;

            ShowStatus("You have read-only access to Issue Kit Items.", isSuccess: false);
            return false;
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess
                ? "alert alert-success shadow-sm mb-3"
                : "alert alert-danger shadow-sm mb-3";
            lblStatus.Text = Server.HtmlEncode(message);
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            lblStatus.Text = string.Empty;
        }

        private void SetActiveTab(string tab)
        {
            pnlTabIssue.Visible = tab == "ISSUE";
            pnlTabHistory.Visible = tab == "HISTORY";

            lnkViewTabIssue.CssClass = tab == "ISSUE" ? "nav-link active" : "nav-link";
            lnkViewTabHistory.CssClass = tab == "HISTORY" ? "nav-link active" : "nav-link";
        }

        protected void lnkViewTabIssue_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("ISSUE");
        }

        protected void lnkViewTabHistory_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("HISTORY");
            BindHistoryGrid();
        }

        private void PrepareNewVoucherHeader()
        {
            hdnEntryToken.Value = Guid.NewGuid().ToString();
            txtVoucherNo.Text = GenerateNextVoucherNo();
        }

        private static string GenerateNextVoucherNo()
        {
            string prefix = "KIN-" + DateTime.Today.ToString("yyyyMMdd") + "-";
            int nextSeq = 1;
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Issue_Headers WHERE IssueVoucherNo LIKE @p;", con))
            {
                cmd.Parameters.AddWithValue("@p", prefix + "%");
                con.Open();
                nextSeq = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
            }
            return prefix + nextSeq.ToString("D4");
        }

        protected void btnSelectPersonPostback_Click(object sender, EventArgs e)
        {
            HideStatus();
            pnlServerSearchResults.Visible = false;
            ShowSelectedPersonnelCard();
        }

        protected void btnSearchPerson_Click(object sender, EventArgs e)
        {
            HideStatus();
            string term = (txtPersonSearch.Text ?? string.Empty).Trim();
            if (term.Length < 2)
            {
                ShowStatus("Please enter at least 2 characters (Name, Official No, SLCG No, or NIC) to search HRMS.", isSuccess: false);
                return;
            }

            string hrmsConn = BarDatabaseHelper.GetHrmsConnectionString(3);
            if (string.IsNullOrWhiteSpace(hrmsConn))
            {
                ShowStatus("HRMS database (CGHRMS) is currently unreachable.", isSuccess: false);
                return;
            }

            var dt = new DataTable();
            dt.Columns.Add("NIC");
            dt.Columns.Add("OfficialNo");
            dt.Columns.Add("SlcgNo");
            dt.Columns.Add("RankRate");
            dt.Columns.Add("FullName");
            dt.Columns.Add("BaseName");
            dt.Columns.Add("Station");
            dt.Columns.Add("Branch");
            dt.Columns.Add("ServiceType");
            dt.Columns.Add("Availability");

            try
            {
                using (var con = new SqlConnection(hrmsConn))
                using (var cmd = new SqlCommand(@"
SELECT TOP 20
    LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
    LTRIM(RTRIM(ISNULL(OFFICIAL_NO_Navy, ''))) AS OFFICIAL_NO_Navy,
    LTRIM(RTRIM(ISNULL(OCGN_SLCG_number, ''))) AS OCGN_SLCG_number,
    LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
    LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
    LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
    LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME,
    LTRIM(RTRIM(ISNULL([BASE], ''))) AS BaseName,
    LTRIM(RTRIM(ISNULL(Station, ''))) AS Station,
    LTRIM(RTRIM(ISNULL(BRANCH, ''))) AS BRANCH,
    LTRIM(RTRIM(ISNULL(SERVICE_TYPE, ''))) AS SERVICE_TYPE,
    LTRIM(RTRIM(ISNULL(AVAILABILITY, ''))) AS AVAILABILITY
FROM dbo.SLCG_Person
WHERE OFFICIAL_NO_Navy LIKE @q
   OR OCGN_SLCG_number LIKE @q
   OR NATIONAL_ID LIKE @q
   OR NAME_initial LIKE @q
   OR NAME_surname LIKE @q
   OR FULL_NAME LIKE @q
   OR RANK_RATE LIKE @q
ORDER BY NAME_initial, NAME_surname", con))
                {
                    cmd.CommandTimeout = 5;
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 102).Value = "%" + term + "%";
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string init = Convert.ToString(rdr["NAME_initial"]).Trim();
                            string surname = Convert.ToString(rdr["NAME_surname"]).Trim();
                            string full = Convert.ToString(rdr["FULL_NAME"]).Trim();
                            string displayFull = !string.IsNullOrEmpty(full) ? full : (init + " " + surname).Trim();

                            dt.Rows.Add(
                                Convert.ToString(rdr["NATIONAL_ID"]).Trim(),
                                Convert.ToString(rdr["OFFICIAL_NO_Navy"]).Trim(),
                                Convert.ToString(rdr["OCGN_SLCG_number"]).Trim(),
                                Convert.ToString(rdr["RANK_RATE"]).Trim(),
                                displayFull,
                                Convert.ToString(rdr["BaseName"]).Trim(),
                                Convert.ToString(rdr["Station"]).Trim(),
                                Convert.ToString(rdr["BRANCH"]).Trim(),
                                Convert.ToString(rdr["SERVICE_TYPE"]).Trim(),
                                Convert.ToString(rdr["AVAILABILITY"]).Trim());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error searching HRMS database: " + ex.Message, isSuccess: false);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                pnlServerSearchResults.Visible = false;
                ShowStatus("No matching personnel found in HRMS for '" + term + "'.", isSuccess: false);
                return;
            }

            if (dt.Rows.Count == 1)
            {
                DataRow r = dt.Rows[0];
                SetSelectedPersonFields(
                    Convert.ToString(r["NIC"]),
                    Convert.ToString(r["OfficialNo"]),
                    Convert.ToString(r["SlcgNo"]),
                    Convert.ToString(r["RankRate"]),
                    Convert.ToString(r["FullName"]),
                    Convert.ToString(r["BaseName"]),
                    Convert.ToString(r["Station"]),
                    Convert.ToString(r["Branch"]),
                    Convert.ToString(r["ServiceType"]),
                    Convert.ToString(r["Availability"]));
                pnlServerSearchResults.Visible = false;
                ShowSelectedPersonnelCard();
                return;
            }

            gvPersonSearchResults.DataSource = dt;
            gvPersonSearchResults.DataBind();
            pnlServerSearchResults.Visible = true;
        }

        protected void gvPersonSearchResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "PickPerson") return;
            string[] parts = Convert.ToString(e.CommandArgument).Split('|');
            if (parts.Length < 10) return;

            SetSelectedPersonFields(
                parts[0], parts[1], parts[2], parts[3], parts[4],
                parts[5], parts[6], parts[7], parts[8], parts[9]);

            pnlServerSearchResults.Visible = false;
            ShowSelectedPersonnelCard();
        }

        private void SetSelectedPersonFields(
            string nic, string offNo, string slcgNo, string rankRate, string fullName,
            string baseName, string station, string branch, string serviceType, string availability)
        {
            hdnSelectedNIC.Value = nic;
            hdnSelectedOfficialNo.Value = offNo;
            hdnSelectedSlcgNo.Value = slcgNo;
            hdnSelectedRankRate.Value = rankRate;
            hdnSelectedName.Value = fullName;
            hdnSelectedBase.Value = baseName;
            hdnSelectedStation.Value = station;
            hdnSelectedBranch.Value = branch;
            hdnSelectedServiceType.Value = serviceType;
            hdnSelectedAvailability.Value = availability;
        }

        private void ShowSelectedPersonnelCard()
        {
            string name = (hdnSelectedName.Value ?? string.Empty).Trim();
            string nic = (hdnSelectedNIC.Value ?? string.Empty).Trim();
            string offNo = (hdnSelectedOfficialNo.Value ?? string.Empty).Trim();
            string slcgNo = (hdnSelectedSlcgNo.Value ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(nic) && string.IsNullOrEmpty(offNo))
            {
                pnlSelectedPerson.Visible = false;
                pnlIssuePrompt.Visible = false;
                btnClearPerson.Visible = false;
                return;
            }

            lblPersonRank.Text = Server.HtmlEncode(FallbackDash(hdnSelectedRankRate.Value));
            lblPersonName.Text = Server.HtmlEncode(FallbackDash(name));
            lblPersonOfficialNo.Text = Server.HtmlEncode(FallbackDash(offNo));
            lblPersonSlcgNo.Text = Server.HtmlEncode(FallbackDash(slcgNo));
            lblPersonNIC.Text = Server.HtmlEncode(FallbackDash(nic));
            lblPersonBase.Text = Server.HtmlEncode(FallbackDash(hdnSelectedBase.Value));
            lblPersonStation.Text = Server.HtmlEncode(FallbackDash(hdnSelectedStation.Value));
            lblPersonBranch.Text = Server.HtmlEncode(FallbackDash(hdnSelectedBranch.Value));
            lblPersonServiceType.Text = Server.HtmlEncode(FallbackDash(hdnSelectedServiceType.Value));
            lblPersonAvailability.Text = Server.HtmlEncode(FallbackDash(hdnSelectedAvailability.Value));

            string lookupOff = !string.IsNullOrEmpty(offNo) ? offNo : slcgNo;
            imgPersonPhoto.ImageUrl = "Kit_PersonPhoto.ashx?nic=" + HttpUtility.UrlEncode(nic) +
                                      "&off=" + HttpUtility.UrlEncode(lookupOff);

            pnlSelectedPerson.Visible = true;
            pnlIssuePrompt.Visible = true;
            btnClearPerson.Visible = true;
            RefreshSelectedItemDetails();
        }

        protected void btnClearPerson_Click(object sender, EventArgs e)
        {
            HideStatus();
            txtPersonSearch.Text = string.Empty;
            SetSelectedPersonFields("", "", "", "", "", "", "", "", "", "");
            pnlServerSearchResults.Visible = false;
            pnlSelectedPerson.Visible = false;
            pnlIssuePrompt.Visible = false;
            btnClearPerson.Visible = false;
            PendingLines = new List<PendingIssueLine>();
            BindPendingLinesGrid();
            txtPersonSearch.Focus();
        }

        private static string FallbackDash(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
        }

        private void LoadKitCategoriesDropdown()
        {
            DataTable dt = QueryTable(@"
SELECT CategoryID, CategoryName
FROM dbo.Kit_Categories
WHERE IsActive = 1
ORDER BY CategoryName;");

            ddlKitCategory.Items.Clear();
            ddlKitCategory.Items.Add(new ListItem("All Categories", "0"));
            foreach (DataRow r in dt.Rows)
            {
                ddlKitCategory.Items.Add(new ListItem(Convert.ToString(r["CategoryName"]), Convert.ToString(r["CategoryID"])));
            }
        }

        protected void ddlKitCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideStatus();
            LoadKitItemsDropdown();
            RefreshSelectedItemDetails();
        }

        private void LoadKitItemsDropdown()
        {
            int catId = 0;
            int.TryParse(ddlKitCategory.SelectedValue, out catId);

            DataTable dt = QueryTable(@"
SELECT KitItemID, ItemCode + N' - ' + ItemName AS DisplayName
FROM dbo.Kit_Items
WHERE IsActive = 1
  AND (@cat = 0 OR CategoryID = @cat)
ORDER BY ItemName;", new SqlParameter("@cat", catId));

            ddlKitItem.Items.Clear();
            ddlKitItem.Items.Add(new ListItem("-- Select Kit Item --", "0"));
            foreach (DataRow r in dt.Rows)
            {
                ddlKitItem.Items.Add(new ListItem(Convert.ToString(r["DisplayName"]), Convert.ToString(r["KitItemID"])));
            }
        }

        protected void ddlKitItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideStatus();
            RefreshSelectedItemDetails();
        }

        protected void ddlItemSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            int itemId;
            if (int.TryParse(ddlKitItem.SelectedValue, out itemId) && itemId > 0)
            {
                DataTable dt = QueryTable("SELECT AllowUsedReissue FROM dbo.Kit_Items WHERE KitItemID = @id;", new SqlParameter("@id", itemId));
                bool allowUsed = dt.Rows.Count > 0 && dt.Rows[0]["AllowUsedReissue"] != DBNull.Value && Convert.ToBoolean(dt.Rows[0]["AllowUsedReissue"]);
                PopulateStockConditionDropdown(itemId, allowUsed);
            }
            RefreshCurrentStockHint();
        }

        protected void ddlStockCondition_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshCurrentStockHint();
        }

        private void RefreshSelectedItemDetails()
        {
            ddlItemSize.Items.Clear();
            ddlStockCondition.Items.Clear();
            lblItemUom.Text = "Nos";
            lblAvailableStock.Text = "0";
            lblBatchBreakdown.Text = string.Empty;

            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
                ddlStockCondition.Items.Add(new ListItem("New Stock (Main Store)", "New"));
                return;
            }

            DataTable dt = QueryTable(@"
SELECT i.UnitOfMeasure, i.RequiresSize, i.AllowUsedReissue, sg.AvailableSizes
FROM dbo.Kit_Items i
LEFT JOIN dbo.Kit_Size_Groups sg ON sg.SizeGroupID = i.SizeGroupID
WHERE i.KitItemID = @id;", new SqlParameter("@id", itemId));

            if (dt.Rows.Count == 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
                ddlStockCondition.Items.Add(new ListItem("New Stock (Main Store)", "New"));
                return;
            }

            DataRow row = dt.Rows[0];
            lblItemUom.Text = Convert.ToString(row["UnitOfMeasure"]);
            bool requiresSize = row["RequiresSize"] != DBNull.Value && Convert.ToBoolean(row["RequiresSize"]);
            bool allowUsed = row["AllowUsedReissue"] != DBNull.Value && Convert.ToBoolean(row["AllowUsedReissue"]);
            string sizesCsv = Convert.ToString(row["AvailableSizes"]);

            if (requiresSize && !string.IsNullOrWhiteSpace(sizesCsv))
            {
                foreach (string raw in sizesCsv.Split(','))
                {
                    string s = raw.Trim();
                    if (!string.IsNullOrEmpty(s))
                        ddlItemSize.Items.Add(new ListItem(s, s));
                }
            }
            if (ddlItemSize.Items.Count == 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
            }

            PopulateStockConditionDropdown(itemId, allowUsed);
            RefreshCurrentStockHint();
        }

        private void PopulateStockConditionDropdown(int itemId, bool allowUsed)
        {
            string prevCond = ddlStockCondition.SelectedValue;
            ddlStockCondition.Items.Clear();

            string store = (txtStoreLocation.Text ?? string.Empty).Trim();
            string size = ddlItemSize.SelectedValue ?? "Standard";
            string uom = lblItemUom.Text ?? "Nos";

            DataTable condDt = QueryTable(@"
SELECT
    sc.ConditionCode,
    sc.ConditionName,
    ISNULL((SELECT SUM(b.QuantityOnHand)
            FROM dbo.Kit_Stock_Balances b
            WHERE b.KitItemID = @id AND b.StoreLocation = @store AND b.ItemSize = @sz AND b.StockCondition = sc.ConditionCode), 0) AS QtyOnHand
FROM dbo.Kit_Stock_Conditions sc
WHERE sc.IsActive = 1
ORDER BY sc.SortOrder, sc.ConditionName;",
                new SqlParameter("@id", itemId),
                new SqlParameter("@store", store),
                new SqlParameter("@sz", size));

            string firstWithStock = null;
            foreach (DataRow cr in condDt.Rows)
            {
                string code = Convert.ToString(cr["ConditionCode"]);
                string name = Convert.ToString(cr["ConditionName"]);
                decimal qty = Convert.ToDecimal(cr["QtyOnHand"]);
                if (!allowUsed && string.Equals(code, "UsedServiceable", StringComparison.OrdinalIgnoreCase) && qty <= 0m)
                    continue;

                if (firstWithStock == null && qty > 0m)
                    firstWithStock = code;

                string label = $"{name} — Available: {qty:0.##} {uom}";
                ddlStockCondition.Items.Add(new ListItem(label, code));
            }

            if (ddlStockCondition.Items.Count == 0)
            {
                ddlStockCondition.Items.Add(new ListItem($"New Stock (Main Store) — Available: 0 {uom}", "New"));
                return;
            }

            if (!string.IsNullOrEmpty(prevCond) && ddlStockCondition.Items.FindByValue(prevCond) != null)
            {
                ddlStockCondition.SelectedValue = prevCond;
            }
            else if (!string.IsNullOrEmpty(firstWithStock) && ddlStockCondition.Items.FindByValue(firstWithStock) != null)
            {
                ddlStockCondition.SelectedValue = firstWithStock;
            }
        }

        private decimal GetStoreAvailableStock(int kitItemId, string storeLocation, string itemSize, string condition)
        {
            if (kitItemId <= 0) return 0m;
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(SUM(QuantityOnHand), 0)
FROM dbo.Kit_Stock_Balances
WHERE KitItemID = @id AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con))
            {
                cmd.Parameters.AddWithValue("@id", kitItemId);
                cmd.Parameters.AddWithValue("@store", storeLocation);
                cmd.Parameters.AddWithValue("@sz", itemSize);
                cmd.Parameters.AddWithValue("@cond", condition);
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private void RefreshCurrentStockHint()
        {
            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                lblAvailableStock.Text = "0";
                lblBatchBreakdown.Text = string.Empty;
                return;
            }

            string store = (txtStoreLocation.Text ?? string.Empty).Trim();
            string size = ddlItemSize.SelectedValue ?? "Standard";
            string cond = ddlStockCondition.SelectedValue ?? "New";

            decimal onHand = GetStoreAvailableStock(itemId, store, size, cond);
            lblAvailableStock.Text = onHand.ToString("0.##");

            DataTable batchDt = QueryTable(@"
SELECT
    b.StockCondition,
    ISNULL(sc.ConditionName, b.StockCondition) AS ConditionName,
    b.QuantityOnHand,
    (SELECT TOP 1 h.VoucherNo + N' (' + CONVERT(NVARCHAR(10), h.OnchargeDate, 120) +
        CASE WHEN NULLIF(LTRIM(RTRIM(h.SupplierOrUnit)), N'') IS NOT NULL THEN N' - From: ' + h.SupplierOrUnit ELSE N'' END + N')'
     FROM dbo.Kit_Oncharge_Items oi
     INNER JOIN dbo.Kit_Oncharge_Headers h ON h.OnchargeID = oi.OnchargeID
     WHERE oi.KitItemID = b.KitItemID AND oi.ItemSize = b.ItemSize AND oi.StockCondition = b.StockCondition
       AND h.StoreLocation = b.StoreLocation AND h.Status <> N'Voided'
     ORDER BY h.OnchargeDate DESC, h.OnchargeID DESC) AS LatestBatch
FROM dbo.Kit_Stock_Balances b
LEFT JOIN dbo.Kit_Stock_Conditions sc ON sc.ConditionCode = b.StockCondition
WHERE b.KitItemID = @id AND b.StoreLocation = @store AND b.ItemSize = @sz AND b.QuantityOnHand > 0
ORDER BY b.StockCondition;",
                new SqlParameter("@id", itemId),
                new SqlParameter("@store", store),
                new SqlParameter("@sz", size));

            if (batchDt.Rows.Count == 0)
            {
                lblBatchBreakdown.Text = "No active stock batches available at this store for size '" + Server.HtmlEncode(size) + "'.";
                return;
            }

            var sb = new System.Text.StringBuilder();
            sb.Append("<strong>Available Batches:</strong> ");
            for (int i = 0; i < batchDt.Rows.Count; i++)
            {
                DataRow br = batchDt.Rows[i];
                string bCode = Convert.ToString(br["StockCondition"]);
                string bName = Convert.ToString(br["ConditionName"]);
                decimal bQty = Convert.ToDecimal(br["QuantityOnHand"]);
                string latest = Convert.ToString(br["LatestBatch"]);
                bool isSel = string.Equals(bCode, cond, StringComparison.OrdinalIgnoreCase);

                if (i > 0) sb.Append(" &nbsp;|&nbsp; ");
                sb.Append(isSel ? "<span class='badge badge-primary'>" : "<span class='badge badge-light border text-dark'>");
                sb.Append(Server.HtmlEncode(bName)).Append(": ").Append(bQty.ToString("0.##"));
                if (!string.IsNullOrWhiteSpace(latest))
                    sb.Append(" — ").Append(Server.HtmlEncode(latest));
                sb.Append("</span>");
            }
            lblBatchBreakdown.Text = sb.ToString();
        }

        protected void btnAddLine_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                ShowStatus("Please select a Kit Item.", isSuccess: false);
                return;
            }

            decimal qty;
            if (!decimal.TryParse((txtQuantity.Text ?? string.Empty).Trim(), out qty) || qty <= 0)
            {
                ShowStatus("Please enter a valid positive quantity.", isSuccess: false);
                return;
            }

            string store = (txtStoreLocation.Text ?? string.Empty).Trim();
            string size = string.IsNullOrWhiteSpace(ddlItemSize.SelectedValue) ? "Standard" : ddlItemSize.SelectedValue;
            string cond = string.IsNullOrWhiteSpace(ddlStockCondition.SelectedValue) ? "New" : ddlStockCondition.SelectedValue;

            decimal available = GetStoreAvailableStock(itemId, store, size, cond);
            var list = PendingLines;
            decimal alreadyQueued = 0m;
            foreach (var item in list)
            {
                if (item.KitItemID == itemId &&
                    string.Equals(item.ItemSize, size, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.StockCondition, cond, StringComparison.OrdinalIgnoreCase))
                {
                    alreadyQueued += item.Quantity;
                }
            }

            if (alreadyQueued + qty > available)
            {
                ShowStatus($"Insufficient stock at '{store}' for {ddlKitItem.SelectedItem.Text} ({size}, {cond}). Available: {available:0.##}, Already Queued: {alreadyQueued:0.##}.", isSuccess: false);
                return;
            }

            DataTable dt = QueryTable("SELECT ItemCode, ItemName, UnitOfMeasure FROM dbo.Kit_Items WHERE KitItemID = @id;", new SqlParameter("@id", itemId));
            if (dt.Rows.Count == 0)
            {
                ShowStatus("Selected Kit Item could not be found.", isSuccess: false);
                return;
            }

            DataRow r = dt.Rows[0];
            list.Add(new PendingIssueLine
            {
                KitItemID = itemId,
                ItemCode = Convert.ToString(r["ItemCode"]),
                ItemName = Convert.ToString(r["ItemName"]),
                UnitOfMeasure = Convert.ToString(r["UnitOfMeasure"]),
                ItemSize = size,
                StockCondition = cond,
                Quantity = qty,
                LineRemarks = (txtLineRemarks.Text ?? string.Empty).Trim()
            });

            PendingLines = list;
            BindPendingLinesGrid();
            txtQuantity.Text = "1";
            txtLineRemarks.Text = string.Empty;
        }

        protected void gvPendingLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveLine") return;
            int idx;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idx)) return;
            var list = PendingLines;
            if (idx >= 0 && idx < list.Count)
            {
                list.RemoveAt(idx);
                PendingLines = list;
                BindPendingLinesGrid();
            }
        }

        protected void btnClearLines_Click(object sender, EventArgs e)
        {
            HideStatus();
            PendingLines = new List<PendingIssueLine>();
            BindPendingLinesGrid();
            txtPersonSearch.Focus();
        }

        private void BindPendingLinesGrid()
        {
            var list = PendingLines;
            gvPendingLines.DataSource = list;
            gvPendingLines.DataBind();

            pnlEmptyPending.Visible = list.Count == 0;
            gvPendingLines.Visible = list.Count > 0;

            decimal totalQty = 0m;
            foreach (var l in list) totalQty += l.Quantity;

            lblPendingCount.Text = list.Count + " item(s)";
            lblTotalQty.Text = totalQty.ToString("0.##");
        }

        protected void btnConfirmIssue_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            string recipientName = (hdnSelectedName.Value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(recipientName))
            {
                ShowStatus("Please select a personnel record from HRMS before issuing kit items.", isSuccess: false);
                return;
            }

            var lines = PendingLines;
            if (lines.Count == 0)
            {
                ShowStatus("Please add at least one kit item to the issue list.", isSuccess: false);
                return;
            }

            string voucherNo = (txtVoucherNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            string storeLocation = (txtStoreLocation.Text ?? string.Empty).Trim();
            string issueType = ddlIssueType.SelectedValue;
            string authorityRef = (txtAuthorityRef.Text ?? string.Empty).Trim();
            string remarks = (txtHeaderRemarks.Text ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(voucherNo) || string.IsNullOrEmpty(storeLocation))
            {
                ShowStatus("Issue Voucher No and Store Location are required.", isSuccess: false);
                return;
            }

            DateTime issueDate;
            if (!DateTime.TryParse((txtIssueDate.Text ?? string.Empty).Trim(), out issueDate))
            {
                ShowStatus("Please enter a valid Issue Date.", isSuccess: false);
                return;
            }

            Guid entryToken;
            if (!Guid.TryParse(hdnEntryToken.Value, out entryToken))
                entryToken = Guid.NewGuid();

            decimal totalQty = 0m;
            foreach (var l in lines) totalQty += l.Quantity;

            using (var con = KitDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        using (var dupToken = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Issue_Headers WHERE EntryToken = @tok;", con, tx))
                        {
                            dupToken.Parameters.AddWithValue("@tok", entryToken);
                            if (Convert.ToInt32(dupToken.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                ShowStatus("This kit issue submission has already been recorded.", isSuccess: true);
                                return;
                            }
                        }

                        using (var dupVoucher = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Issue_Headers WHERE UPPER(LTRIM(RTRIM(IssueVoucherNo))) = @v;", con, tx))
                        {
                            dupVoucher.Parameters.AddWithValue("@v", voucherNo);
                            if (Convert.ToInt32(dupVoucher.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                ShowStatus($"Issue Voucher No '{voucherNo}' already exists. Use a unique voucher number.", isSuccess: false);
                                return;
                            }
                        }

                        int issueId;
                        using (var hdrCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Issue_Headers
    (EntryToken, IssueVoucherNo, IssueDate, IssueType, StoreLocation,
     RecipientNIC, RecipientOfficialNo, RecipientSlcgNo, RecipientRankRate,
     RecipientName, RecipientBase, RecipientStation, RecipientBranch,
     AuthorityRef, Remarks, TotalLines, TotalQuantity, Status, CreatedBy, CreatedDate)
VALUES
    (@tok, @vno, @dt, @itype, @store,
     @nic, @off, @slcg, @rank,
     @rname, @rbase, @rstation, @rbranch,
     @auth, @rem, @lines, @qty, N'Posted', @actor, GETDATE());
SELECT SCOPE_IDENTITY();", con, tx))
                        {
                            hdrCmd.Parameters.AddWithValue("@tok", entryToken);
                            hdrCmd.Parameters.AddWithValue("@vno", voucherNo);
                            hdrCmd.Parameters.AddWithValue("@dt", issueDate.Date);
                            hdrCmd.Parameters.AddWithValue("@itype", issueType);
                            hdrCmd.Parameters.AddWithValue("@store", storeLocation);
                            hdrCmd.Parameters.AddWithValue("@nic", DbNullIfEmpty(hdnSelectedNIC.Value));
                            hdrCmd.Parameters.AddWithValue("@off", DbNullIfEmpty(hdnSelectedOfficialNo.Value));
                            hdrCmd.Parameters.AddWithValue("@slcg", DbNullIfEmpty(hdnSelectedSlcgNo.Value));
                            hdrCmd.Parameters.AddWithValue("@rank", DbNullIfEmpty(hdnSelectedRankRate.Value));
                            hdrCmd.Parameters.AddWithValue("@rname", recipientName);
                            hdrCmd.Parameters.AddWithValue("@rbase", DbNullIfEmpty(hdnSelectedBase.Value));
                            hdrCmd.Parameters.AddWithValue("@rstation", DbNullIfEmpty(hdnSelectedStation.Value));
                            hdrCmd.Parameters.AddWithValue("@rbranch", DbNullIfEmpty(hdnSelectedBranch.Value));
                            hdrCmd.Parameters.AddWithValue("@auth", DbNullIfEmpty(authorityRef));
                            hdrCmd.Parameters.AddWithValue("@rem", DbNullIfEmpty(remarks));
                            hdrCmd.Parameters.AddWithValue("@lines", lines.Count);
                            hdrCmd.Parameters.AddWithValue("@qty", totalQty);
                            hdrCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            issueId = Convert.ToInt32(hdrCmd.ExecuteScalar());
                        }

                        foreach (var l in lines)
                        {
                            decimal currentBalance = 0m;
                            using (var chkCmd = new SqlCommand(@"
SELECT QuantityOnHand
FROM dbo.Kit_Stock_Balances WITH (UPDLOCK, ROWLOCK)
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                            {
                                chkCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                chkCmd.Parameters.AddWithValue("@store", storeLocation);
                                chkCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                chkCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                object raw = chkCmd.ExecuteScalar();
                                currentBalance = raw == null || raw == DBNull.Value ? 0m : Convert.ToDecimal(raw);
                            }

                            if (currentBalance < l.Quantity)
                            {
                                tx.Rollback();
                                ShowStatus($"Insufficient stock for '{l.ItemName}' ({l.ItemSize}, {l.StockCondition}) at '{storeLocation}'. Available: {currentBalance:0.##}.", isSuccess: false);
                                return;
                            }

                            using (var itemCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Issue_Items
    (IssueID, KitItemID, ItemSize, StockCondition, Quantity, LineRemarks)
VALUES
    (@iid, @kid, @sz, @cond, @qty, @rem);", con, tx))
                            {
                                itemCmd.Parameters.AddWithValue("@iid", issueId);
                                itemCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                itemCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                itemCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                itemCmd.Parameters.AddWithValue("@qty", l.Quantity);
                                itemCmd.Parameters.AddWithValue("@rem", DbNullIfEmpty(l.LineRemarks));
                                itemCmd.ExecuteNonQuery();
                            }

                            decimal newBalance = currentBalance - l.Quantity;
                            using (var balCmd = new SqlCommand(@"
UPDATE dbo.Kit_Stock_Balances
SET QuantityOnHand = QuantityOnHand - @qty,
    LastIssuedDate = GETDATE(),
    ModifiedBy = @actor,
    ModifiedDate = GETDATE()
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                            {
                                balCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                balCmd.Parameters.AddWithValue("@store", storeLocation);
                                balCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                balCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                balCmd.Parameters.AddWithValue("@qty", l.Quantity);
                                balCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                balCmd.ExecuteNonQuery();
                            }

                            using (var ledCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, N'ISSUE', @vno, @qchg, @bal, @notes, @actor, GETDATE());", con, tx))
                            {
                                ledCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                ledCmd.Parameters.AddWithValue("@store", storeLocation);
                                ledCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                ledCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                ledCmd.Parameters.AddWithValue("@vno", voucherNo);
                                ledCmd.Parameters.AddWithValue("@qchg", -l.Quantity);
                                ledCmd.Parameters.AddWithValue("@bal", newBalance);
                                ledCmd.Parameters.AddWithValue("@notes", $"Issued to {recipientName} ({hdnSelectedOfficialNo.Value})");
                                ledCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                ledCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Error issuing kit items: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            PermissionManager.LogUserActivity(
                CurrentActor,
                "KitItemsIssued",
                $"Issued {lines.Count} item(s), total qty {totalQty:0.##} via {voucherNo} to {recipientName} ({hdnSelectedOfficialNo.Value})",
                "Kit_Issue.aspx");

            PendingLines = new List<PendingIssueLine>();
            BindPendingLinesGrid();
            txtAuthorityRef.Text = string.Empty;
            txtHeaderRemarks.Text = string.Empty;
            PrepareNewVoucherHeader();
            RefreshCurrentStockHint();

            ShowStatus($"Kit items issued successfully via '{voucherNo}' to {recipientName} ({lines.Count} item(s), {totalQty:0.##} total qty).", isSuccess: true);
        }

        private static object DbNullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        protected void btnFilterHistory_Click(object sender, EventArgs e)
        {
            BindHistoryGrid();
        }

        private void BindHistoryGrid()
        {
            string q = (txtHistorySearch.Text ?? string.Empty).Trim();
            string sql = @"
SELECT TOP 50
    IssueID, IssueVoucherNo, IssueDate, IssueType,
    ISNULL(RecipientOfficialNo, ISNULL(RecipientSlcgNo, '-')) AS RecipientOfficialNo,
    ISNULL(RecipientRankRate, '-') AS RecipientRankRate,
    RecipientName,
    ISNULL(RecipientBase, '-') AS RecipientBase,
    StoreLocation, TotalLines, TotalQuantity, Status, CreatedBy
FROM dbo.Kit_Issue_Headers
WHERE (@q = N'' OR IssueVoucherNo LIKE @like OR RecipientName LIKE @like OR RecipientOfficialNo LIKE @like OR RecipientNIC LIKE @like)
ORDER BY IssueDate DESC, IssueID DESC;";

            DataTable dt = QueryTable(sql,
                new SqlParameter("@q", q),
                new SqlParameter("@like", "%" + q + "%"));
            gvIssueHistory.DataSource = dt;
            gvIssueHistory.DataBind();
            pnlIssueDetailModal.Visible = false;
        }

        protected void gvIssueHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideStatus();
            int issueId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out issueId) || issueId <= 0) return;

            if (e.CommandName == "ViewIssueDetails")
            {
                DataTable hdr = QueryTable("SELECT IssueVoucherNo FROM dbo.Kit_Issue_Headers WHERE IssueID = @id;", new SqlParameter("@id", issueId));
                if (hdr.Rows.Count == 0) return;

                lblDetailVoucherNo.Text = Server.HtmlEncode(Convert.ToString(hdr.Rows[0]["IssueVoucherNo"]));
                DataTable items = QueryTable(@"
SELECT ki.ItemCode, ki.ItemName, ii.ItemSize, ii.StockCondition, ii.Quantity, ki.UnitOfMeasure, ii.LineRemarks
FROM dbo.Kit_Issue_Items ii
JOIN dbo.Kit_Items ki ON ki.KitItemID = ii.KitItemID
WHERE ii.IssueID = @id
ORDER BY ii.IssueItemID;", new SqlParameter("@id", issueId));

                gvIssueDetailItems.DataSource = items;
                gvIssueDetailItems.DataBind();
                pnlIssueDetailModal.Visible = true;
                return;
            }

            if (e.CommandName == "VoidIssue")
            {
                if (!CanVoidTransaction)
                {
                    ShowStatus("You do not have permission to void transactions. Contact a Kit Manager or Administrator.", isSuccess: false);
                    return;
                }
                string voucherNo = string.Empty;
                string storeLocation = string.Empty;

                using (var con = KitDatabase.CreateConnection())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        try
                        {
                            string currentStatus = string.Empty;
                            using (var hCmd = new SqlCommand("SELECT IssueVoucherNo, StoreLocation, Status FROM dbo.Kit_Issue_Headers WITH (UPDLOCK, ROWLOCK) WHERE IssueID = @id;", con, tx))
                            {
                                hCmd.Parameters.AddWithValue("@id", issueId);
                                using (var r = hCmd.ExecuteReader())
                                {
                                    if (!r.Read())
                                    {
                                        tx.Rollback();
                                        ShowStatus("Issue voucher not found.", isSuccess: false);
                                        return;
                                    }
                                    voucherNo = Convert.ToString(r["IssueVoucherNo"]);
                                    storeLocation = Convert.ToString(r["StoreLocation"]);
                                    currentStatus = Convert.ToString(r["Status"]);
                                }
                            }

                            if (string.Equals(currentStatus, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                tx.Rollback();
                                ShowStatus($"Issue voucher '{voucherNo}' is already voided.", isSuccess: false);
                                return;
                            }

                            var items = new List<Tuple<int, string, string, decimal>>();
                            using (var iCmd = new SqlCommand("SELECT KitItemID, ItemSize, StockCondition, Quantity FROM dbo.Kit_Issue_Items WHERE IssueID = @id;", con, tx))
                            {
                                iCmd.Parameters.AddWithValue("@id", issueId);
                                using (var r = iCmd.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        items.Add(Tuple.Create(
                                            Convert.ToInt32(r["KitItemID"]),
                                            Convert.ToString(r["ItemSize"]),
                                            Convert.ToString(r["StockCondition"]),
                                            Convert.ToDecimal(r["Quantity"])));
                                    }
                                }
                            }

                            foreach (var it in items)
                            {
                                decimal newBal;
                                using (var bCmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.Kit_Stock_Balances WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond)
BEGIN
    UPDATE dbo.Kit_Stock_Balances
    SET QuantityOnHand = QuantityOnHand + @qty, ModifiedBy = @actor, ModifiedDate = GETDATE()
    WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;
END
ELSE
BEGIN
    INSERT INTO dbo.Kit_Stock_Balances (KitItemID, StoreLocation, ItemSize, StockCondition, QuantityOnHand, ModifiedBy, ModifiedDate)
    VALUES (@kid, @store, @sz, @cond, @qty, @actor, GETDATE());
END;
SELECT QuantityOnHand FROM dbo.Kit_Stock_Balances WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                                {
                                    bCmd.Parameters.AddWithValue("@kid", it.Item1);
                                    bCmd.Parameters.AddWithValue("@store", storeLocation);
                                    bCmd.Parameters.AddWithValue("@sz", it.Item2);
                                    bCmd.Parameters.AddWithValue("@cond", it.Item3);
                                    bCmd.Parameters.AddWithValue("@qty", it.Item4);
                                    bCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                    newBal = Convert.ToDecimal(bCmd.ExecuteScalar());
                                }

                                using (var lCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, N'VOID_ISSUE', @vno, @qchg, @bal, N'Voided Issue Voucher', @actor, GETDATE());", con, tx))
                                {
                                    lCmd.Parameters.AddWithValue("@kid", it.Item1);
                                    lCmd.Parameters.AddWithValue("@store", storeLocation);
                                    lCmd.Parameters.AddWithValue("@sz", it.Item2);
                                    lCmd.Parameters.AddWithValue("@cond", it.Item3);
                                    lCmd.Parameters.AddWithValue("@vno", voucherNo);
                                    lCmd.Parameters.AddWithValue("@qchg", it.Item4);
                                    lCmd.Parameters.AddWithValue("@bal", newBal);
                                    lCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                    lCmd.ExecuteNonQuery();
                                }
                            }

                            using (var vCmd = new SqlCommand(@"
UPDATE dbo.Kit_Issue_Headers
SET Status = N'Voided', VoidedBy = @actor, VoidedDate = GETDATE(), VoidReason = N'Voided by operator'
WHERE IssueID = @id;", con, tx))
                            {
                                vCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                vCmd.Parameters.AddWithValue("@id", issueId);
                                vCmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch (Exception ex)
                        {
                            tx.Rollback();
                            ShowStatus("Error voiding issue voucher: " + ex.Message, isSuccess: false);
                            return;
                        }
                    }
                }

                PermissionManager.LogUserActivity(CurrentActor, "KitIssueVoided", $"Voided issue voucher {voucherNo}", "Kit_Issue.aspx");
                pnlIssueDetailModal.Visible = false;
                BindHistoryGrid();
                RefreshCurrentStockHint();
                ShowStatus($"Issue voucher '{voucherNo}' voided and stock restored.", isSuccess: true);
            }
        }

        protected void btnCloseIssueDetail_Click(object sender, EventArgs e)
        {
            pnlIssueDetailModal.Visible = false;
        }

        private static DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}