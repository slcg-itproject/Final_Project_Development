using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Kit_Oncharge : Page
    {
        [Serializable]
        private class PendingOnchargeLine
        {
            public int KitItemID { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public string UnitOfMeasure { get; set; }
            public string ItemSize { get; set; }
            public string StockCondition { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitCost { get; set; }
            public string LineRemarks { get; set; }
        }

        private const string PendingLinesKey = "KitOncharge_PendingLines";

        private List<PendingOnchargeLine> PendingLines
        {
            get
            {
                var list = ViewState[PendingLinesKey] as List<PendingOnchargeLine>;
                if (list == null)
                {
                    list = new List<PendingOnchargeLine>();
                    ViewState[PendingLinesKey] = list;
                }
                return list;
            }
            set { ViewState[PendingLinesKey] = value ?? new List<PendingOnchargeLine>(); }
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

            if (!AccessControlService.HasAccess("Kit_Oncharge.aspx"))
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

                    txtOnchargeDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    txtStoreLocation.Text = displayStation;
                    PrepareNewVoucherHeader();

                    LoadInitialDropdowns();
                    RefreshSelectedItemDetails();
                    BindPendingLinesGrid();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Kit_Oncharge load failed: {0}", ex);
                ShowStatus("Kit Management database is not configured or unreachable. Please contact IT to verify the KitManagement connection and KitManagementDB deployment. Details: " + ex.Message, isSuccess: false);
            }
        }

        protected bool CanVoidTransaction => AccessControlService.HasFeatureGrant("/Kit_Void_Transaction");

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Kit_Oncharge.aspx"))
                return true;

            ShowStatus("You have read-only access to Oncharge Kit Item.", isSuccess: false);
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
            pnlTabOncharge.Visible = tab == "ONCHARGE";
            pnlTabStock.Visible = tab == "STOCK";
            pnlTabHistory.Visible = tab == "HISTORY";
            pnlTabMaster.Visible = tab == "MASTER";

            lnkViewTabOncharge.CssClass = tab == "ONCHARGE" ? "nav-link active" : "nav-link";
            lnkViewTabStock.CssClass = tab == "STOCK" ? "nav-link active" : "nav-link";
            lnkViewTabHistory.CssClass = tab == "HISTORY" ? "nav-link active" : "nav-link";
            lnkViewTabMaster.CssClass = tab == "MASTER" ? "nav-link active" : "nav-link";
        }

        protected void lnkViewTabOncharge_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("ONCHARGE");
            LoadOnchargeMasterDropdowns();
            UpdateReturnFromVisibility();
        }

        protected void lnkViewTabStock_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("STOCK");
            LoadOnchargeMasterDropdowns();
            BindStockGrid();
        }

        protected void lnkViewTabHistory_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("HISTORY");
            pnlVoucherDetail.Visible = false;
            BindHistoryGrid();
        }

        protected void lnkViewTabMaster_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("MASTER");
            BindMasterGrid();
        }

        private static DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void PrepareNewVoucherHeader()
        {
            hdnEntryToken.Value = Guid.NewGuid().ToString("N");
            txtVoucherNo.Text = GenerateSuggestedVoucherNo();
        }

        private static string GenerateSuggestedVoucherNo()
        {
            string prefix = "KIT-OC-" + DateTime.Today.ToString("yyyyMMdd") + "-";
            try
            {
                using (var con = KitDatabase.CreateConnection())
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Oncharge_Headers WHERE VoucherNo LIKE @p;", con))
                {
                    cmd.Parameters.AddWithValue("@p", prefix + "%");
                    con.Open();
                    int seq = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                    return prefix + seq.ToString("000");
                }
            }
            catch
            {
                return prefix + "001";
            }
        }

        private void LoadInitialDropdowns()
        {
            const string sql = @"
SELECT k.KitItemID, k.ItemCode, k.ItemName, c.CategoryName, k.UnitOfMeasure
FROM dbo.Kit_Items k
INNER JOIN dbo.Kit_Categories c ON c.CategoryID = k.CategoryID
WHERE k.IsActive = 1
ORDER BY k.ItemCode;

SELECT CategoryID, CategoryName
FROM dbo.Kit_Categories
ORDER BY CategoryName;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }

            ddlKitItem.Items.Clear();
            ddlKitItem.Items.Add(new ListItem("-- Select Kit Item --", ""));
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                string text = $"[{r["ItemCode"]}] {r["ItemName"]} ({r["CategoryName"]} | {r["UnitOfMeasure"]})";
                ddlKitItem.Items.Add(new ListItem(text, Convert.ToString(r["KitItemID"])));
            }

            ddlStockCategory.Items.Clear();
            ddlStockCategory.Items.Add(new ListItem("All Categories", ""));
            foreach (DataRow r in ds.Tables[1].Rows)
            {
                ddlStockCategory.Items.Add(new ListItem(Convert.ToString(r["CategoryName"]), Convert.ToString(r["CategoryID"])));
            }

            LoadOnchargeMasterDropdowns();
            LoadReturnFromUnitsDropdown();
            UpdateReturnFromVisibility();
        }

        private void LoadReturnFromUnitsDropdown()
        {
            string prev = ddlReturnFromUnit.SelectedValue;
            ddlReturnFromUnit.Items.Clear();
            ddlReturnFromUnit.Items.Add(new ListItem("-- Select Base / Station / Unit --", ""));

            DataTable dt = QueryTable(@"
SELECT UnitName
FROM dbo.Kit_Return_Units
WHERE IsActive = 1
ORDER BY SortOrder, UnitName;");

            foreach (DataRow r in dt.Rows)
            {
                string u = Convert.ToString(r["UnitName"]).Trim();
                if (!string.IsNullOrEmpty(u))
                    ddlReturnFromUnit.Items.Add(new ListItem(u, u));
            }
            ddlReturnFromUnit.Items.Add(new ListItem("Other (Specify Manually)", "__OTHER__"));

            if (!string.IsNullOrEmpty(prev) && ddlReturnFromUnit.Items.FindByValue(prev) != null)
                ddlReturnFromUnit.SelectedValue = prev;
        }

        private void UpdateReturnFromVisibility()
        {
            string typeCode = ddlReceiptType.SelectedValue ?? string.Empty;
            bool isUsedReturn = typeCode.IndexOf("Return", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                string.Equals(ddlStockCondition.SelectedValue, "UsedServiceable", StringComparison.OrdinalIgnoreCase);

            ddlReturnFromUnit.Visible = isUsedReturn;
            lblSupplierOrReturnLabel.Text = isUsedReturn ? "Received From (Base / Station / Unit)" : "Supplier / Delivering Unit";
            if (isUsedReturn)
            {
                bool isOther = ddlReturnFromUnit.SelectedValue == "__OTHER__";
                txtSupplierOrUnit.Visible = isOther;
                if (!isOther && !string.IsNullOrEmpty(ddlReturnFromUnit.SelectedValue))
                    txtSupplierOrUnit.Text = ddlReturnFromUnit.SelectedValue;
            }
            else
            {
                txtSupplierOrUnit.Visible = true;
            }
        }

        protected void ddlReturnFromUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlReturnFromUnit.SelectedValue == "__OTHER__")
            {
                txtSupplierOrUnit.Visible = true;
                txtSupplierOrUnit.Text = string.Empty;
                txtSupplierOrUnit.Focus();
            }
            else
            {
                txtSupplierOrUnit.Visible = false;
                txtSupplierOrUnit.Text = ddlReturnFromUnit.SelectedValue;
            }
        }

        private void LoadOnchargeMasterDropdowns()
        {
            string prevReceipt = ddlReceiptType.SelectedValue;
            string prevCond = ddlStockCondition.SelectedValue;
            string prevFilterCond = ddlStockCondFilter.SelectedValue;

            const string sql = @"
SELECT TypeCode, TypeName
FROM dbo.Kit_Receipt_Types
WHERE IsActive = 1
ORDER BY SortOrder, TypeName;

SELECT ConditionCode, ConditionName
FROM dbo.Kit_Stock_Conditions
WHERE IsActive = 1
ORDER BY SortOrder, ConditionName;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }

            ddlReceiptType.Items.Clear();
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                ddlReceiptType.Items.Add(new ListItem(Convert.ToString(r["TypeName"]), Convert.ToString(r["TypeCode"])));
            }
            if (!string.IsNullOrEmpty(prevReceipt) && ddlReceiptType.Items.FindByValue(prevReceipt) != null)
                ddlReceiptType.SelectedValue = prevReceipt;

            ddlStockCondition.Items.Clear();
            ddlStockCondFilter.Items.Clear();
            ddlStockCondFilter.Items.Add(new ListItem("All Conditions", ""));
            ddlMasterDefaultCond.Items.Clear();
            ddlMasterDefaultCond.Items.Add(new ListItem("(None)", ""));
            foreach (DataRow r in ds.Tables[1].Rows)
            {
                string code = Convert.ToString(r["ConditionCode"]);
                string name = Convert.ToString(r["ConditionName"]);
                ddlStockCondition.Items.Add(new ListItem(name, code));
                ddlStockCondFilter.Items.Add(new ListItem(name, code));
                ddlMasterDefaultCond.Items.Add(new ListItem(name, code));
            }
            if (!string.IsNullOrEmpty(prevCond) && ddlStockCondition.Items.FindByValue(prevCond) != null)
                ddlStockCondition.SelectedValue = prevCond;
            if (!string.IsNullOrEmpty(prevFilterCond) && ddlStockCondFilter.Items.FindByValue(prevFilterCond) != null)
                ddlStockCondFilter.SelectedValue = prevFilterCond;
        }

        protected void ddlReceiptType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string typeCode = ddlReceiptType.SelectedValue;
            if (string.IsNullOrEmpty(typeCode)) return;

            DataTable dt = QueryTable("SELECT DefaultConditionCode FROM dbo.Kit_Receipt_Types WHERE TypeCode = @c;", new SqlParameter("@c", typeCode));
            if (dt.Rows.Count > 0)
            {
                string defCond = Convert.ToString(dt.Rows[0]["DefaultConditionCode"]).Trim();
                if (!string.IsNullOrEmpty(defCond) && ddlStockCondition.Items.FindByValue(defCond) != null)
                {
                    ddlStockCondition.SelectedValue = defCond;
                    UpdateReturnFromVisibility();
                    return;
                }
            }

            if (typeCode == "UsedReturn_KHTF" && ddlStockCondition.Items.FindByValue("UsedServiceable") != null)
                ddlStockCondition.SelectedValue = "UsedServiceable";
            else if (ddlStockCondition.Items.FindByValue("New") != null)
                ddlStockCondition.SelectedValue = "New";
            UpdateReturnFromVisibility();
        }

        protected void ddlKitItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideStatus();
            RefreshSelectedItemDetails();
        }

        private void RefreshSelectedItemDetails()
        {
            ddlItemSize.Items.Clear();
            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
                lblItemStockHint.Text = "Select a kit item to check sizes, counting unit, and current stock balance.";
                return;
            }

            const string sql = @"
SELECT k.ItemCode, k.ItemName, k.UnitOfMeasure, k.RequiresSize, k.AllowUsedReissue, k.ReOrderLevel,
       ISNULL(sg.AvailableSizes, N'Standard') AS AvailableSizes
FROM dbo.Kit_Items k
LEFT JOIN dbo.Kit_Size_Groups sg ON sg.SizeGroupID = k.SizeGroupID
WHERE k.KitItemID = @id;

SELECT StockCondition, SUM(QuantityOnHand) AS Qty
FROM dbo.Kit_Stock_Balances
WHERE KitItemID = @id
GROUP BY StockCondition;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", itemId);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
                return;
            }

            DataRow item = ds.Tables[0].Rows[0];
            bool requiresSize = Convert.ToBoolean(item["RequiresSize"]);
            bool allowUsed = Convert.ToBoolean(item["AllowUsedReissue"]);
            string uom = Convert.ToString(item["UnitOfMeasure"]);
            decimal reorder = Convert.ToDecimal(item["ReOrderLevel"]);

            if (requiresSize)
            {
                string rawSizes = Convert.ToString(item["AvailableSizes"]);
                foreach (string part in rawSizes.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string s = part.Trim();
                    if (!string.IsNullOrEmpty(s))
                        ddlItemSize.Items.Add(new ListItem(s, s));
                }
            }
            if (ddlItemSize.Items.Count == 0)
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));

            decimal newQty = 0m, usedQty = 0m;
            foreach (DataRow sr in ds.Tables[1].Rows)
            {
                string cond = Convert.ToString(sr["StockCondition"]);
                decimal q = sr["Qty"] == DBNull.Value ? 0m : Convert.ToDecimal(sr["Qty"]);
                if (cond == "New") newQty = q;
                else if (cond == "UsedServiceable") usedQty = q;
            }

            string usedNote = allowUsed
                ? "Used Reissue Allowed"
                : "New Issue Only (Used Reissue Disabled)";
            lblItemStockHint.Text = $"Unit: {uom} | Current Stock — New: {newQty:0.##}, Used Serviceable: {usedQty:0.##} | Re-Order Level: {reorder:0.##} | {usedNote}";
        }

        protected void btnAddLine_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                ShowStatus("Please select a Kit Item to oncharge.", isSuccess: false);
                return;
            }

            decimal qty;
            if (!decimal.TryParse((txtQuantity.Text ?? string.Empty).Trim(), out qty) || qty <= 0)
            {
                ShowStatus("Quantity must be greater than zero.", isSuccess: false);
                return;
            }

            decimal unitCost = 0m;
            if (!string.IsNullOrWhiteSpace(txtUnitCost.Text) &&
                (!decimal.TryParse(txtUnitCost.Text.Trim(), out unitCost) || unitCost < 0))
            {
                ShowStatus("Unit Cost must be zero or a positive amount.", isSuccess: false);
                return;
            }

            DataTable dt = QueryTable(@"
SELECT ItemCode, ItemName, UnitOfMeasure, AllowUsedReissue
FROM dbo.Kit_Items
WHERE KitItemID = @id AND IsActive = 1;", new SqlParameter("@id", itemId));
            if (dt.Rows.Count == 0)
            {
                ShowStatus("Selected Kit Item is missing or inactive.", isSuccess: false);
                return;
            }

            DataRow r = dt.Rows[0];
            string condition = ddlStockCondition.SelectedValue;
            bool allowUsed = Convert.ToBoolean(r["AllowUsedReissue"]);
            if (condition == "UsedServiceable" && !allowUsed)
            {
                ShowStatus($"'{r["ItemName"]}' is not marked for Used & Serviceable Reissue in Register Kit Item.", isSuccess: false);
                return;
            }

            string size = string.IsNullOrWhiteSpace(ddlItemSize.SelectedValue) ? "Standard" : ddlItemSize.SelectedValue.Trim();
            string lineNote = (txtLineRemarks.Text ?? string.Empty).Trim();

            var lines = PendingLines;
            var existing = lines.Find(l => l.KitItemID == itemId &&
                                           string.Equals(l.ItemSize, size, StringComparison.OrdinalIgnoreCase) &&
                                           string.Equals(l.StockCondition, condition, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.Quantity += qty;
                if (unitCost > 0) existing.UnitCost = unitCost;
                if (!string.IsNullOrEmpty(lineNote)) existing.LineRemarks = lineNote;
            }
            else
            {
                lines.Add(new PendingOnchargeLine
                {
                    KitItemID = itemId,
                    ItemCode = Convert.ToString(r["ItemCode"]),
                    ItemName = Convert.ToString(r["ItemName"]),
                    UnitOfMeasure = Convert.ToString(r["UnitOfMeasure"]),
                    ItemSize = size,
                    StockCondition = condition,
                    Quantity = qty,
                    UnitCost = unitCost,
                    LineRemarks = lineNote
                });
            }

            PendingLines = lines;
            txtQuantity.Text = string.Empty;
            txtLineRemarks.Text = string.Empty;
            BindPendingLinesGrid();
        }

        protected void gvPendingLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveLine")
            {
                if (!CanModify()) return;
                int idx;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out idx))
                {
                    var lines = PendingLines;
                    if (idx >= 0 && idx < lines.Count)
                    {
                        lines.RemoveAt(idx);
                        PendingLines = lines;
                        BindPendingLinesGrid();
                    }
                }
            }
        }

        protected void btnClearLines_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;
            PendingLines = new List<PendingOnchargeLine>();
            BindPendingLinesGrid();
        }

        private void BindPendingLinesGrid()
        {
            var lines = PendingLines;
            gvPendingLines.DataSource = lines;
            gvPendingLines.DataBind();

            decimal totalQty = 0m;
            decimal totalCost = 0m;
            foreach (var l in lines)
            {
                totalQty += l.Quantity;
                totalCost += l.Quantity * l.UnitCost;
            }
            lblSummaryLines.Text = lines.Count.ToString();
            lblSummaryQty.Text = totalQty.ToString("0.##");
            lblSummaryValue.Text = totalCost.ToString("N2");
        }

        protected void btnConfirmOncharge_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            var lines = PendingLines;
            if (lines.Count == 0)
            {
                ShowStatus("Add at least one Kit Item before confirming oncharge.", isSuccess: false);
                return;
            }

            string voucherNo = (txtVoucherNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            string storeLocation = (txtStoreLocation.Text ?? string.Empty).Trim();
            string receiptType = ddlReceiptType.SelectedValue;
            string authorityRef = (txtAuthorityRef.Text ?? string.Empty).Trim();
            string supplier = (txtSupplierOrUnit.Text ?? string.Empty).Trim();
            string remarks = (txtHeaderRemarks.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(voucherNo))
            {
                ShowStatus("Voucher / GRN No is required.", isSuccess: false);
                return;
            }
            if (string.IsNullOrWhiteSpace(storeLocation))
            {
                ShowStatus("Receiving Store / Station is required.", isSuccess: false);
                return;
            }

            DateTime onchargeDate;
            if (!DateTime.TryParse((txtOnchargeDate.Text ?? string.Empty).Trim(), out onchargeDate))
            {
                ShowStatus("Please enter a valid Oncharge Date.", isSuccess: false);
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
                        using (var dupToken = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Oncharge_Headers WHERE EntryToken = @tok;", con, tx))
                        {
                            dupToken.Parameters.AddWithValue("@tok", entryToken);
                            if (Convert.ToInt32(dupToken.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                ShowStatus("This oncharge submission has already been recorded.", isSuccess: true);
                                return;
                            }
                        }

                        using (var dupVoucher = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Oncharge_Headers WHERE UPPER(LTRIM(RTRIM(VoucherNo))) = @v;", con, tx))
                        {
                            dupVoucher.Parameters.AddWithValue("@v", voucherNo);
                            if (Convert.ToInt32(dupVoucher.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                ShowStatus($"Voucher No '{voucherNo}' already exists. Use a unique voucher number.", isSuccess: false);
                                return;
                            }
                        }

                        int onchargeId;
                        using (var hdrCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Oncharge_Headers
    (EntryToken, VoucherNo, OnchargeDate, ReceiptType, StoreLocation, AuthorityRef, SupplierOrUnit, Remarks, TotalLines, TotalQuantity, Status, CreatedBy, CreatedDate)
VALUES
    (@tok, @vno, @dt, @rtype, @store, @auth, @sup, @rem, @lines, @qty, N'Posted', @actor, GETDATE());
SELECT SCOPE_IDENTITY();", con, tx))
                        {
                            hdrCmd.Parameters.AddWithValue("@tok", entryToken);
                            hdrCmd.Parameters.AddWithValue("@vno", voucherNo);
                            hdrCmd.Parameters.AddWithValue("@dt", onchargeDate.Date);
                            hdrCmd.Parameters.AddWithValue("@rtype", receiptType);
                            hdrCmd.Parameters.AddWithValue("@store", storeLocation);
                            hdrCmd.Parameters.AddWithValue("@auth", string.IsNullOrWhiteSpace(authorityRef) ? (object)DBNull.Value : authorityRef);
                            hdrCmd.Parameters.AddWithValue("@sup", string.IsNullOrWhiteSpace(supplier) ? (object)DBNull.Value : supplier);
                            hdrCmd.Parameters.AddWithValue("@rem", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks);
                            hdrCmd.Parameters.AddWithValue("@lines", lines.Count);
                            hdrCmd.Parameters.AddWithValue("@qty", totalQty);
                            hdrCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            onchargeId = Convert.ToInt32(hdrCmd.ExecuteScalar());
                        }

                        foreach (var l in lines)
                        {
                            using (var itemCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Oncharge_Items
    (OnchargeID, KitItemID, ItemSize, StockCondition, Quantity, UnitCost, LineRemarks)
VALUES
    (@oid, @kid, @sz, @cond, @qty, @cost, @rem);", con, tx))
                            {
                                itemCmd.Parameters.AddWithValue("@oid", onchargeId);
                                itemCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                itemCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                itemCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                itemCmd.Parameters.AddWithValue("@qty", l.Quantity);
                                itemCmd.Parameters.AddWithValue("@cost", l.UnitCost);
                                itemCmd.Parameters.AddWithValue("@rem", string.IsNullOrWhiteSpace(l.LineRemarks) ? (object)DBNull.Value : l.LineRemarks);
                                itemCmd.ExecuteNonQuery();
                            }

                            decimal newBalance;
                            using (var balCmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.Kit_Stock_Balances WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond)
BEGIN
    UPDATE dbo.Kit_Stock_Balances
    SET QuantityOnHand = QuantityOnHand + @qty,
        LastOnchargedDate = GETDATE(),
        ModifiedBy = @actor,
        ModifiedDate = GETDATE()
    WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;
END
ELSE
BEGIN
    INSERT INTO dbo.Kit_Stock_Balances (KitItemID, StoreLocation, ItemSize, StockCondition, QuantityOnHand, LastOnchargedDate, ModifiedBy, ModifiedDate)
    VALUES (@kid, @store, @sz, @cond, @qty, GETDATE(), @actor, GETDATE());
END;
SELECT QuantityOnHand FROM dbo.Kit_Stock_Balances WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                            {
                                balCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                balCmd.Parameters.AddWithValue("@store", storeLocation);
                                balCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                balCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                balCmd.Parameters.AddWithValue("@qty", l.Quantity);
                                balCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                newBalance = Convert.ToDecimal(balCmd.ExecuteScalar());
                            }

                            using (var ledCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, N'ONCHARGE', @vno, @qty, @bal, @notes, @actor, GETDATE());", con, tx))
                            {
                                ledCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                ledCmd.Parameters.AddWithValue("@store", storeLocation);
                                ledCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                ledCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                ledCmd.Parameters.AddWithValue("@vno", voucherNo);
                                ledCmd.Parameters.AddWithValue("@qty", l.Quantity);
                                ledCmd.Parameters.AddWithValue("@bal", newBalance);
                                ledCmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(l.LineRemarks) ? (object)DBNull.Value : l.LineRemarks);
                                ledCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                ledCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Error posting oncharge voucher: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            PermissionManager.LogUserActivity(
                CurrentActor,
                "KitOnchargePosted",
                $"Oncharged {lines.Count} line(s), total qty {totalQty:0.##} via voucher {voucherNo} at {storeLocation}",
                "Kit_Oncharge.aspx");

            PendingLines = new List<PendingOnchargeLine>();
            BindPendingLinesGrid();
            txtAuthorityRef.Text = string.Empty;
            txtSupplierOrUnit.Text = string.Empty;
            txtHeaderRemarks.Text = string.Empty;
            PrepareNewVoucherHeader();
            RefreshSelectedItemDetails();

            ShowStatus($"Voucher '{voucherNo}' oncharged successfully ({lines.Count} line(s), {totalQty:0.##} total qty).", isSuccess: true);
        }

        // ==================== TAB 2: CURRENT STOCK POSITION ====================

        private void BindStockGrid()
        {
            var where = new StringBuilder("WHERE 1=1");
            var parms = new List<SqlParameter>();

            string q = (txtStockSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(q))
            {
                where.Append(" AND (k.ItemCode LIKE @q OR k.ItemName LIKE @q OR b.StoreLocation LIKE @q)");
                parms.Add(new SqlParameter("@q", "%" + q + "%"));
            }

            int catId;
            if (int.TryParse(ddlStockCategory.SelectedValue, out catId) && catId > 0)
            {
                where.Append(" AND k.CategoryID = @cat");
                parms.Add(new SqlParameter("@cat", catId));
            }

            string cond = (ddlStockCondFilter.SelectedValue ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(cond))
            {
                where.Append(" AND b.StockCondition = @cond");
                parms.Add(new SqlParameter("@cond", cond));
            }

            if (chkLowStockOnly.Checked)
            {
                where.Append(" AND (b.QuantityOnHand <= 0 OR (k.ReOrderLevel > 0 AND b.QuantityOnHand <= k.ReOrderLevel))");
            }

            string sql = $@"
SELECT
    k.ItemCode,
    k.ItemName,
    c.CategoryName,
    b.StoreLocation,
    b.ItemSize,
    b.StockCondition,
    b.QuantityOnHand,
    k.UnitOfMeasure,
    k.ReOrderLevel,
    b.LastOnchargedDate
FROM dbo.Kit_Stock_Balances b
INNER JOIN dbo.Kit_Items k ON k.KitItemID = b.KitItemID
INNER JOIN dbo.Kit_Categories c ON c.CategoryID = k.CategoryID
{where}
ORDER BY k.ItemCode, b.StoreLocation, b.ItemSize, b.StockCondition;";

            DataTable dt = QueryTable(sql, parms.ToArray());
            gvStockPosition.DataSource = dt;
            gvStockPosition.DataBind();
            lblStockCountPill.Text = dt.Rows.Count == 1 ? "1 balance" : dt.Rows.Count + " balances";
        }

        protected void btnFilterStock_Click(object sender, EventArgs e)
        {
            HideStatus();
            BindStockGrid();
        }

        protected void btnClearStockFilter_Click(object sender, EventArgs e)
        {
            HideStatus();
            txtStockSearch.Text = string.Empty;
            if (ddlStockCategory.Items.Count > 0) ddlStockCategory.SelectedIndex = 0;
            if (ddlStockCondFilter.Items.Count > 0) ddlStockCondFilter.SelectedIndex = 0;
            chkLowStockOnly.Checked = false;
            BindStockGrid();
        }

        // ==================== TAB 3: ONCHARGE HISTORY ====================

        private void BindHistoryGrid()
        {
            var where = new StringBuilder("WHERE 1=1");
            var parms = new List<SqlParameter>();

            string q = (txtHistorySearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(q))
            {
                where.Append(" AND (VoucherNo LIKE @q OR ISNULL(AuthorityRef,'') LIKE @q OR ISNULL(SupplierOrUnit,'') LIKE @q OR StoreLocation LIKE @q)");
                parms.Add(new SqlParameter("@q", "%" + q + "%"));
            }

            string sql = $@"
SELECT TOP 100
    OnchargeID,
    VoucherNo,
    OnchargeDate,
    ReceiptType,
    StoreLocation,
    AuthorityRef,
    SupplierOrUnit,
    TotalLines,
    TotalQuantity,
    Status,
    CreatedBy
FROM dbo.Kit_Oncharge_Headers
{where}
ORDER BY OnchargeDate DESC, OnchargeID DESC;";

            DataTable dt = QueryTable(sql, parms.ToArray());
            gvOnchargeHistory.DataSource = dt;
            gvOnchargeHistory.DataBind();
            lblHistoryCountPill.Text = dt.Rows.Count == 1 ? "1 voucher" : dt.Rows.Count + " vouchers";
        }

        protected void btnFilterHistory_Click(object sender, EventArgs e)
        {
            HideStatus();
            BindHistoryGrid();
        }

        protected void btnClearHistory_Click(object sender, EventArgs e)
        {
            HideStatus();
            txtHistorySearch.Text = string.Empty;
            pnlVoucherDetail.Visible = false;
            BindHistoryGrid();
        }

        protected void gvOnchargeHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewVoucher")
            {
                int onchargeId;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out onchargeId))
                    return;

                DataTable hdr = QueryTable("SELECT VoucherNo FROM dbo.Kit_Oncharge_Headers WHERE OnchargeID = @id;", new SqlParameter("@id", onchargeId));
                if (hdr.Rows.Count == 0) return;

                lblDetailVoucherNo.Text = Convert.ToString(hdr.Rows[0]["VoucherNo"]);
                DataTable lines = QueryTable(@"
SELECT
    k.ItemCode,
    k.ItemName,
    i.ItemSize,
    CASE WHEN i.StockCondition = N'New' THEN N'New Stock' ELSE N'Used & Serviceable' END AS StockCondition,
    i.Quantity,
    k.UnitOfMeasure,
    i.UnitCost,
    i.LineRemarks
FROM dbo.Kit_Oncharge_Items i
INNER JOIN dbo.Kit_Items k ON k.KitItemID = i.KitItemID
WHERE i.OnchargeID = @id
ORDER BY i.OnchargeItemID;", new SqlParameter("@id", onchargeId));

                gvVoucherDetailLines.DataSource = lines;
                gvVoucherDetailLines.DataBind();
                pnlVoucherDetail.Visible = true;
                return;
            }

            if (e.CommandName == "VoidVoucher")
            {
                if (!CanVoidTransaction)
                {
                    ShowStatus("You do not have permission to void transactions. Contact a Kit Manager or Administrator.", isSuccess: false);
                    return;
                }
                int onchargeId;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out onchargeId))
                    return;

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
                            using (var hCmd = new SqlCommand("SELECT VoucherNo, StoreLocation, Status FROM dbo.Kit_Oncharge_Headers WITH (UPDLOCK, ROWLOCK) WHERE OnchargeID = @id;", con, tx))
                            {
                                hCmd.Parameters.AddWithValue("@id", onchargeId);
                                using (var r = hCmd.ExecuteReader())
                                {
                                    if (!r.Read())
                                    {
                                        tx.Rollback();
                                        ShowStatus("Oncharge voucher not found.", isSuccess: false);
                                        return;
                                    }
                                    voucherNo = Convert.ToString(r["VoucherNo"]);
                                    storeLocation = Convert.ToString(r["StoreLocation"]);
                                    currentStatus = Convert.ToString(r["Status"]);
                                }
                            }

                            if (string.Equals(currentStatus, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                tx.Rollback();
                                ShowStatus($"Voucher '{voucherNo}' is already voided.", isSuccess: false);
                                return;
                            }

                            var items = new List<Tuple<int, string, string, decimal>>();
                            using (var iCmd = new SqlCommand("SELECT KitItemID, ItemSize, StockCondition, Quantity FROM dbo.Kit_Oncharge_Items WHERE OnchargeID = @id;", con, tx))
                            {
                                iCmd.Parameters.AddWithValue("@id", onchargeId);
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
                                decimal bal = 0m;
                                using (var bCmd = new SqlCommand(@"
SELECT QuantityOnHand FROM dbo.Kit_Stock_Balances WITH (UPDLOCK, ROWLOCK)
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                                {
                                    bCmd.Parameters.AddWithValue("@kid", it.Item1);
                                    bCmd.Parameters.AddWithValue("@store", storeLocation);
                                    bCmd.Parameters.AddWithValue("@sz", it.Item2);
                                    bCmd.Parameters.AddWithValue("@cond", it.Item3);
                                    object raw = bCmd.ExecuteScalar();
                                    bal = raw == null || raw == DBNull.Value ? 0m : Convert.ToDecimal(raw);
                                }

                                if (bal < it.Item4)
                                {
                                    tx.Rollback();
                                    ShowStatus($"Cannot void voucher '{voucherNo}' because some or all of its stock has already been issued or written off (Available: {bal:0.##}, Voucher Qty: {it.Item4:0.##}).", isSuccess: false);
                                    return;
                                }

                                decimal newBal = bal - it.Item4;
                                using (var uCmd = new SqlCommand(@"
UPDATE dbo.Kit_Stock_Balances
SET QuantityOnHand = QuantityOnHand - @qty, ModifiedBy = @actor, ModifiedDate = GETDATE()
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                                {
                                    uCmd.Parameters.AddWithValue("@kid", it.Item1);
                                    uCmd.Parameters.AddWithValue("@store", storeLocation);
                                    uCmd.Parameters.AddWithValue("@sz", it.Item2);
                                    uCmd.Parameters.AddWithValue("@cond", it.Item3);
                                    uCmd.Parameters.AddWithValue("@qty", it.Item4);
                                    uCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                    uCmd.ExecuteNonQuery();
                                }

                                using (var lCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, N'VOID_ONCHARGE', @vno, @qchg, @bal, N'Voided Oncharge Voucher', @actor, GETDATE());", con, tx))
                                {
                                    lCmd.Parameters.AddWithValue("@kid", it.Item1);
                                    lCmd.Parameters.AddWithValue("@store", storeLocation);
                                    lCmd.Parameters.AddWithValue("@sz", it.Item2);
                                    lCmd.Parameters.AddWithValue("@cond", it.Item3);
                                    lCmd.Parameters.AddWithValue("@vno", voucherNo);
                                    lCmd.Parameters.AddWithValue("@qchg", -it.Item4);
                                    lCmd.Parameters.AddWithValue("@bal", newBal);
                                    lCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                    lCmd.ExecuteNonQuery();
                                }
                            }

                            using (var vCmd = new SqlCommand(@"
UPDATE dbo.Kit_Oncharge_Headers
SET Status = N'Voided', VoidedBy = @actor, VoidedDate = GETDATE(), VoidReason = N'Voided by operator'
WHERE OnchargeID = @id;", con, tx))
                            {
                                vCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                vCmd.Parameters.AddWithValue("@id", onchargeId);
                                vCmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch (Exception ex)
                        {
                            tx.Rollback();
                            ShowStatus("Error voiding oncharge voucher: " + ex.Message, isSuccess: false);
                            return;
                        }
                    }
                }

                PermissionManager.LogUserActivity(CurrentActor, "KitOnchargeVoided", $"Voided oncharge voucher {voucherNo}", "Kit_Oncharge.aspx");
                pnlVoucherDetail.Visible = false;
                BindHistoryGrid();
                ShowStatus($"Oncharge voucher '{voucherNo}' voided and stock reversed.", isSuccess: true);
            }
        }

        protected void btnCloseDetail_Click(object sender, EventArgs e)
        {
            pnlVoucherDetail.Visible = false;
        }

        protected void MasterKind_Click(object sender, EventArgs e)
        {
            HideStatus();
            var btn = sender as LinkButton;
            string kind = btn != null ? btn.CommandArgument : "RECEIPT_TYPES";
            hdnMasterKind.Value = kind;
            ClearMasterForm();
            BindMasterGrid();
        }

        private void ClearMasterForm()
        {
            hdnEditMasterID.Value = "0";
            txtMasterCode.Text = string.Empty;
            txtMasterName.Text = string.Empty;
            txtMasterSortOrder.Text = "10";
            chkMasterActive.Checked = true;
            if (ddlMasterDefaultCond.Items.Count > 0)
                ddlMasterDefaultCond.SelectedIndex = 0;
        }

        private void BindMasterGrid()
        {
            string kind = string.IsNullOrEmpty(hdnMasterKind.Value) ? "RECEIPT_TYPES" : hdnMasterKind.Value;
            bool isReceiptTypes = kind == "RECEIPT_TYPES";
            bool isConditions = kind == "STOCK_CONDITIONS";
            bool isReturnUnits = kind == "RETURN_UNITS";

            lnkSelectMasterReceiptTypes.CssClass = isReceiptTypes ? "kit-master-pill active" : "kit-master-pill";
            lnkSelectMasterConditions.CssClass = isConditions ? "kit-master-pill active" : "kit-master-pill";
            lnkSelectMasterReturnUnits.CssClass = isReturnUnits ? "kit-master-pill active" : "kit-master-pill";

            lblMasterFormTitle.Text = isReceiptTypes ? "Add / Edit Receipt Type"
                                    : isConditions ? "Add / Edit Stock Condition"
                                    : "Add / Edit Return Base / Unit";
            lblMasterListTitle.Text = isReceiptTypes ? "Receipt Types"
                                    : isConditions ? "Stock Conditions"
                                    : "Return From Bases / Units";
            divMasterDefaultCond.Visible = isReceiptTypes;

            string sql = isReceiptTypes
                ? @"SELECT ReceiptTypeID AS RecordID, TypeCode AS CodeVal, TypeName AS NameVal, ISNULL(DefaultConditionCode, '-') AS ExtraVal, SortOrder AS SortVal, IsActive
                    FROM dbo.Kit_Receipt_Types ORDER BY SortOrder, TypeName;"
                : isConditions
                ? @"SELECT ConditionID AS RecordID, ConditionCode AS CodeVal, ConditionName AS NameVal, N'-' AS ExtraVal, SortOrder AS SortVal, IsActive
                    FROM dbo.Kit_Stock_Conditions ORDER BY SortOrder, ConditionName;"
                : @"SELECT ReturnUnitID AS RecordID, UnitCode AS CodeVal, UnitName AS NameVal, N'-' AS ExtraVal, SortOrder AS SortVal, IsActive
                    FROM dbo.Kit_Return_Units ORDER BY SortOrder, UnitName;";

            DataTable dt = QueryTable(sql);
            gvMasterList.DataSource = dt;
            gvMasterList.DataBind();
            lblMasterCountPill.Text = dt.Rows.Count + " entries";
        }

        protected void btnSaveMaster_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            string kind = string.IsNullOrEmpty(hdnMasterKind.Value) ? "RECEIPT_TYPES" : hdnMasterKind.Value;
            bool isReceiptTypes = kind == "RECEIPT_TYPES";
            bool isConditions = kind == "STOCK_CONDITIONS";

            string code = (txtMasterCode.Text ?? string.Empty).Trim();
            string name = (txtMasterName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                ShowStatus("Code / Key and Display Label are required.", isSuccess: false);
                return;
            }

            int sortOrder;
            if (!int.TryParse((txtMasterSortOrder.Text ?? string.Empty).Trim(), out sortOrder))
                sortOrder = 10;

            int editId;
            int.TryParse(hdnEditMasterID.Value, out editId);
            bool isActive = chkMasterActive.Checked;
            string defaultCond = isReceiptTypes ? (ddlMasterDefaultCond.SelectedValue ?? string.Empty).Trim() : string.Empty;

            try
            {
                using (var con = KitDatabase.CreateConnection())
                {
                    con.Open();
                    string sql;
                    if (isReceiptTypes)
                    {
                        sql = editId > 0
                            ? @"UPDATE dbo.Kit_Receipt_Types
                                SET TypeCode = @code, TypeName = @name, DefaultConditionCode = @def, SortOrder = @sort, IsActive = @act, ModifiedBy = @actor, ModifiedDate = GETDATE()
                                WHERE ReceiptTypeID = @id;"
                            : @"INSERT INTO dbo.Kit_Receipt_Types (TypeCode, TypeName, DefaultConditionCode, SortOrder, IsActive, CreatedBy, CreatedDate)
                                VALUES (@code, @name, @def, @sort, @act, @actor, GETDATE());";
                    }
                    else if (isConditions)
                    {
                        sql = editId > 0
                            ? @"UPDATE dbo.Kit_Stock_Conditions
                                SET ConditionCode = @code, ConditionName = @name, SortOrder = @sort, IsActive = @act, ModifiedBy = @actor, ModifiedDate = GETDATE()
                                WHERE ConditionID = @id;"
                            : @"INSERT INTO dbo.Kit_Stock_Conditions (ConditionCode, ConditionName, SortOrder, IsActive, CreatedBy, CreatedDate)
                                VALUES (@code, @name, @sort, @act, @actor, GETDATE());";
                    }
                    else
                    {
                        sql = editId > 0
                            ? @"UPDATE dbo.Kit_Return_Units
                                SET UnitCode = @code, UnitName = @name, SortOrder = @sort, IsActive = @act, ModifiedBy = @actor, ModifiedDate = GETDATE()
                                WHERE ReturnUnitID = @id;"
                            : @"INSERT INTO dbo.Kit_Return_Units (UnitCode, UnitName, SortOrder, IsActive, CreatedBy, CreatedDate)
                                VALUES (@code, @name, @sort, @act, @actor, GETDATE());";
                    }

                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@code", code);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@sort", sortOrder);
                        cmd.Parameters.AddWithValue("@act", isActive);
                        cmd.Parameters.AddWithValue("@actor", CurrentActor);
                        if (isReceiptTypes)
                            cmd.Parameters.AddWithValue("@def", string.IsNullOrEmpty(defaultCond) ? (object)DBNull.Value : defaultCond);
                        if (editId > 0)
                            cmd.Parameters.AddWithValue("@id", editId);
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearMasterForm();
                BindMasterGrid();
                LoadOnchargeMasterDropdowns();
                LoadReturnFromUnitsDropdown();
                ShowStatus("Entry saved successfully.", isSuccess: true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowStatus("An entry with the same Code or Display Label already exists.", isSuccess: false);
            }
            catch (Exception ex)
            {
                ShowStatus("Error saving entry: " + ex.Message, isSuccess: false);
            }
        }

        protected void btnCancelMasterEdit_Click(object sender, EventArgs e)
        {
            HideStatus();
            ClearMasterForm();
        }

        protected void gvMasterList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideStatus();
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            string kind = string.IsNullOrEmpty(hdnMasterKind.Value) ? "RECEIPT_TYPES" : hdnMasterKind.Value;
            bool isReceiptTypes = kind == "RECEIPT_TYPES";
            bool isConditions = kind == "STOCK_CONDITIONS";

            if (e.CommandName == "EditMaster")
            {
                string sql = isReceiptTypes
                    ? "SELECT ReceiptTypeID, TypeCode, TypeName, DefaultConditionCode, SortOrder, IsActive FROM dbo.Kit_Receipt_Types WHERE ReceiptTypeID = @id;"
                    : isConditions
                    ? "SELECT ConditionID, ConditionCode, ConditionName, SortOrder, IsActive FROM dbo.Kit_Stock_Conditions WHERE ConditionID = @id;"
                    : "SELECT ReturnUnitID, UnitCode, UnitName, SortOrder, IsActive FROM dbo.Kit_Return_Units WHERE ReturnUnitID = @id;";

                DataTable dt = QueryTable(sql, new SqlParameter("@id", id));
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                hdnEditMasterID.Value = Convert.ToString(id);
                txtMasterCode.Text = Convert.ToString(r[1]);
                txtMasterName.Text = Convert.ToString(r[2]);
                if (isReceiptTypes)
                {
                    string defCond = Convert.ToString(r["DefaultConditionCode"]).Trim();
                    if (ddlMasterDefaultCond.Items.FindByValue(defCond) != null)
                        ddlMasterDefaultCond.SelectedValue = defCond;
                    else if (ddlMasterDefaultCond.Items.Count > 0)
                        ddlMasterDefaultCond.SelectedIndex = 0;
                }
                txtMasterSortOrder.Text = Convert.ToString(r["SortOrder"]);
                chkMasterActive.Checked = Convert.ToBoolean(r["IsActive"]);
                return;
            }

            if (!CanModify()) return;

            if (e.CommandName == "ToggleMaster")
            {
                string sql = isReceiptTypes
                    ? "UPDATE dbo.Kit_Receipt_Types SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE ReceiptTypeID = @id;"
                    : isConditions
                    ? "UPDATE dbo.Kit_Stock_Conditions SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE ConditionID = @id;"
                    : "UPDATE dbo.Kit_Return_Units SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE ReturnUnitID = @id;";

                using (var con = KitDatabase.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@actor", CurrentActor);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                BindMasterGrid();
                LoadOnchargeMasterDropdowns();
                LoadReturnFromUnitsDropdown();
                ShowStatus("Status updated.", isSuccess: true);
                return;
            }

            if (e.CommandName == "DeleteMaster")
            {
                using (var con = KitDatabase.CreateConnection())
                {
                    con.Open();
                    if (isReceiptTypes || isConditions)
                    {
                        string checkSql = isReceiptTypes
                            ? @"SELECT COUNT(1) FROM dbo.Kit_Oncharge_Headers h
                                INNER JOIN dbo.Kit_Receipt_Types rt ON rt.TypeCode = h.ReceiptType
                                WHERE rt.ReceiptTypeID = @id;"
                            : @"SELECT (SELECT COUNT(1) FROM dbo.Kit_Oncharge_Items i INNER JOIN dbo.Kit_Stock_Conditions sc ON sc.ConditionCode = i.StockCondition WHERE sc.ConditionID = @id)
                                     + (SELECT COUNT(1) FROM dbo.Kit_Stock_Balances b INNER JOIN dbo.Kit_Stock_Conditions sc ON sc.ConditionCode = b.StockCondition WHERE sc.ConditionID = @id);";

                        using (var chk = new SqlCommand(checkSql, con))
                        {
                            chk.Parameters.AddWithValue("@id", id);
                            if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                            {
                                ShowStatus("Cannot delete this entry because it is already used in oncharge records or stock balances. You can disable it instead.", isSuccess: false);
                                return;
                            }
                        }
                    }

                    string delSql = isReceiptTypes
                        ? "DELETE FROM dbo.Kit_Receipt_Types WHERE ReceiptTypeID = @id;"
                        : isConditions
                        ? "DELETE FROM dbo.Kit_Stock_Conditions WHERE ConditionID = @id;"
                        : "DELETE FROM dbo.Kit_Return_Units WHERE ReturnUnitID = @id;";

                    using (var del = new SqlCommand(delSql, con))
                    {
                        del.Parameters.AddWithValue("@id", id);
                        del.ExecuteNonQuery();
                    }
                }

                if (hdnEditMasterID.Value == Convert.ToString(id))
                    ClearMasterForm();
                BindMasterGrid();
                LoadOnchargeMasterDropdowns();
                LoadReturnFromUnitsDropdown();
                ShowStatus("Entry deleted.", isSuccess: true);
            }
        }
    }
}
