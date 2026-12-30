using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Kit_Adjust_Stock : Page
    {
        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");
        protected bool CanVoidTransaction => AccessControlService.HasFeatureGrant("/Kit_Void_Transaction");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AccessControlService.HasAccess("Kit_Adjust_Stock.aspx"))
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

                    txtAdjustmentDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    txtStoreLocation.Text = displayStation;
                    PrepareNewAdjustmentNo();
                    LoadCategoriesDropdown();
                    LoadKitItemsDropdown();
                    RefreshSelectedItemDetails();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Kit_Adjust_Stock load failed: {0}", ex);
                ShowStatus("Kit Management database is not configured or unreachable. Details: " + ex.Message, isSuccess: false);
            }
        }

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Kit_Adjust_Stock.aspx"))
                return true;

            ShowStatus("You have read-only access to Adjust Quantity.", isSuccess: false);
            return false;
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success shadow-sm mb-3" : "alert alert-danger shadow-sm mb-3";
            lblStatus.Text = Server.HtmlEncode(message);
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            lblStatus.Text = string.Empty;
        }

        private void SetActiveTab(string tab)
        {
            pnlTabAdjust.Visible = tab == "ADJUST";
            pnlTabHistory.Visible = tab == "HISTORY";
            lnkTabAdjust.CssClass = tab == "ADJUST" ? "nav-link active" : "nav-link";
            lnkTabHistory.CssClass = tab == "HISTORY" ? "nav-link active" : "nav-link";
        }

        protected void lnkTabAdjust_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("ADJUST");
        }

        protected void lnkTabHistory_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("HISTORY");
            BindHistoryGrid();
        }

        private void PrepareNewAdjustmentNo()
        {
            hdnEntryToken.Value = Guid.NewGuid().ToString();
            string prefix = "KADJ-" + DateTime.Today.ToString("yyyyMMdd") + "-";
            int nextSeq = 1;
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Stock_Adjustments WHERE AdjustmentNo LIKE @p;", con))
            {
                cmd.Parameters.AddWithValue("@p", prefix + "%");
                con.Open();
                nextSeq = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
            }
            txtAdjustmentNo.Text = prefix + nextSeq.ToString("D4");
        }

        private void LoadCategoriesDropdown()
        {
            DataTable dt = QueryTable("SELECT CategoryID, CategoryName FROM dbo.Kit_Categories WHERE IsActive = 1 ORDER BY CategoryName;");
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
WHERE IsActive = 1 AND (@cat = 0 OR CategoryID = @cat)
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
            lblCurrentStock.Text = "0";

            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
                ddlStockCondition.Items.Add(new ListItem("New Stock (Main Store)", "New"));
                return;
            }

            DataTable dt = QueryTable(@"
SELECT i.UnitOfMeasure, i.RequiresSize, sg.AvailableSizes
FROM dbo.Kit_Items i
LEFT JOIN dbo.Kit_Size_Groups sg ON sg.SizeGroupID = i.SizeGroupID
WHERE i.KitItemID = @id;", new SqlParameter("@id", itemId));

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                lblItemUom.Text = Convert.ToString(r["UnitOfMeasure"]);
                bool reqSize = r["RequiresSize"] != DBNull.Value && Convert.ToBoolean(r["RequiresSize"]);
                string sizesCsv = Convert.ToString(r["AvailableSizes"]);
                if (reqSize && !string.IsNullOrWhiteSpace(sizesCsv))
                {
                    foreach (string s in sizesCsv.Split(','))
                    {
                        string trimmed = s.Trim();
                        if (!string.IsNullOrEmpty(trimmed))
                            ddlItemSize.Items.Add(new ListItem(trimmed, trimmed));
                    }
                }
            }
            if (ddlItemSize.Items.Count == 0)
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));

            DataTable condDt = QueryTable("SELECT ConditionCode, ConditionName FROM dbo.Kit_Stock_Conditions WHERE IsActive = 1 ORDER BY SortOrder, ConditionName;");
            foreach (DataRow cr in condDt.Rows)
            {
                ddlStockCondition.Items.Add(new ListItem(Convert.ToString(cr["ConditionName"]), Convert.ToString(cr["ConditionCode"])));
            }
            if (ddlStockCondition.Items.Count == 0)
                ddlStockCondition.Items.Add(new ListItem("New Stock (Main Store)", "New"));

            RefreshCurrentStockHint();
        }

        private void RefreshCurrentStockHint()
        {
            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                lblCurrentStock.Text = "0";
                return;
            }

            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(SUM(QuantityOnHand), 0)
FROM dbo.Kit_Stock_Balances
WHERE KitItemID = @id AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con))
            {
                cmd.Parameters.AddWithValue("@id", itemId);
                cmd.Parameters.AddWithValue("@store", (txtStoreLocation.Text ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@sz", ddlItemSize.SelectedValue ?? "Standard");
                cmd.Parameters.AddWithValue("@cond", ddlStockCondition.SelectedValue ?? "New");
                con.Open();
                lblCurrentStock.Text = Convert.ToDecimal(cmd.ExecuteScalar()).ToString("0.##");
            }
        }

        protected void btnApplyAdjustment_Click(object sender, EventArgs e)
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
            if (!decimal.TryParse((txtAdjustQty.Text ?? string.Empty).Trim(), out qty) || qty <= 0)
            {
                ShowStatus("Please enter a valid positive quantity.", isSuccess: false);
                return;
            }

            string reason = (txtReason.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(reason))
            {
                ShowStatus("Please enter a reason for this stock adjustment.", isSuccess: false);
                return;
            }

            string adjNo = (txtAdjustmentNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            string store = (txtStoreLocation.Text ?? string.Empty).Trim();
            string size = ddlItemSize.SelectedValue ?? "Standard";
            string cond = ddlStockCondition.SelectedValue ?? "New";
            string dir = ddlDirection.SelectedValue == "-" ? "-" : "+";

            if (string.IsNullOrEmpty(adjNo) || string.IsNullOrEmpty(store))
            {
                ShowStatus("Adjustment No and Store / Station are required.", isSuccess: false);
                return;
            }

            DateTime adjDate;
            if (!DateTime.TryParse((txtAdjustmentDate.Text ?? string.Empty).Trim(), out adjDate))
            {
                ShowStatus("Please enter a valid Adjustment Date.", isSuccess: false);
                return;
            }

            Guid entryToken;
            if (!Guid.TryParse(hdnEntryToken.Value, out entryToken))
                entryToken = Guid.NewGuid();

            decimal signedQty = dir == "+" ? qty : -qty;
            decimal balBefore = 0m;
            decimal balAfter = 0m;

            using (var con = KitDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        using (var dup = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Stock_Adjustments WHERE EntryToken = @tok OR UPPER(LTRIM(RTRIM(AdjustmentNo))) = @no;", con, tx))
                        {
                            dup.Parameters.AddWithValue("@tok", entryToken);
                            dup.Parameters.AddWithValue("@no", adjNo);
                            if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                ShowStatus($"Adjustment '{adjNo}' already exists.", isSuccess: false);
                                return;
                            }
                        }

                        using (var chk = new SqlCommand(@"
SELECT QuantityOnHand FROM dbo.Kit_Stock_Balances WITH (UPDLOCK, ROWLOCK)
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                        {
                            chk.Parameters.AddWithValue("@kid", itemId);
                            chk.Parameters.AddWithValue("@store", store);
                            chk.Parameters.AddWithValue("@sz", size);
                            chk.Parameters.AddWithValue("@cond", cond);
                            object raw = chk.ExecuteScalar();
                            balBefore = raw == null || raw == DBNull.Value ? 0m : Convert.ToDecimal(raw);
                        }

                        balAfter = balBefore + signedQty;
                        if (balAfter < 0m)
                        {
                            tx.Rollback();
                            ShowStatus($"Cannot deduct {qty:0.##}. Current stock on hand is only {balBefore:0.##}.", isSuccess: false);
                            return;
                        }

                        using (var balCmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.Kit_Stock_Balances WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond)
BEGIN
    UPDATE dbo.Kit_Stock_Balances
    SET QuantityOnHand = QuantityOnHand + @sqty, ModifiedBy = @actor, ModifiedDate = GETDATE()
    WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;
END
ELSE
BEGIN
    INSERT INTO dbo.Kit_Stock_Balances (KitItemID, StoreLocation, ItemSize, StockCondition, QuantityOnHand, ModifiedBy, ModifiedDate)
    VALUES (@kid, @store, @sz, @cond, @sqty, @actor, GETDATE());
END;", con, tx))
                        {
                            balCmd.Parameters.AddWithValue("@kid", itemId);
                            balCmd.Parameters.AddWithValue("@store", store);
                            balCmd.Parameters.AddWithValue("@sz", size);
                            balCmd.Parameters.AddWithValue("@cond", cond);
                            balCmd.Parameters.AddWithValue("@sqty", signedQty);
                            balCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            balCmd.ExecuteNonQuery();
                        }

                        using (var adjCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Adjustments
    (EntryToken, AdjustmentNo, AdjustmentDate, StoreLocation, KitItemID, ItemSize, StockCondition,
     AdjustmentDirection, Quantity, BalanceBefore, BalanceAfter, Reason, Status, CreatedBy, CreatedDate)
VALUES
    (@tok, @no, @dt, @store, @kid, @sz, @cond, @dir, @qty, @bb, @ba, @reason, N'Posted', @actor, GETDATE());", con, tx))
                        {
                            adjCmd.Parameters.AddWithValue("@tok", entryToken);
                            adjCmd.Parameters.AddWithValue("@no", adjNo);
                            adjCmd.Parameters.AddWithValue("@dt", adjDate.Date);
                            adjCmd.Parameters.AddWithValue("@store", store);
                            adjCmd.Parameters.AddWithValue("@kid", itemId);
                            adjCmd.Parameters.AddWithValue("@sz", size);
                            adjCmd.Parameters.AddWithValue("@cond", cond);
                            adjCmd.Parameters.AddWithValue("@dir", dir);
                            adjCmd.Parameters.AddWithValue("@qty", qty);
                            adjCmd.Parameters.AddWithValue("@bb", balBefore);
                            adjCmd.Parameters.AddWithValue("@ba", balAfter);
                            adjCmd.Parameters.AddWithValue("@reason", reason);
                            adjCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            adjCmd.ExecuteNonQuery();
                        }

                        using (var ledCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, @mtype, @no, @sqty, @ba, @reason, @actor, GETDATE());", con, tx))
                        {
                            ledCmd.Parameters.AddWithValue("@kid", itemId);
                            ledCmd.Parameters.AddWithValue("@store", store);
                            ledCmd.Parameters.AddWithValue("@sz", size);
                            ledCmd.Parameters.AddWithValue("@cond", cond);
                            ledCmd.Parameters.AddWithValue("@mtype", dir == "+" ? "ADJUST_ADD" : "ADJUST_DEDUCT");
                            ledCmd.Parameters.AddWithValue("@no", adjNo);
                            ledCmd.Parameters.AddWithValue("@sqty", signedQty);
                            ledCmd.Parameters.AddWithValue("@ba", balAfter);
                            ledCmd.Parameters.AddWithValue("@reason", reason);
                            ledCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            ledCmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Error applying adjustment: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            PermissionManager.LogUserActivity(
                CurrentActor,
                "KitStockAdjusted",
                $"Adjusted {ddlKitItem.SelectedItem.Text} ({size}, {cond}) by {dir}{qty:0.##} ({balBefore:0.##} -> {balAfter:0.##}) via {adjNo}. Reason: {reason}",
                "Kit_Adjust_Stock.aspx");

            txtAdjustQty.Text = "1";
            txtReason.Text = string.Empty;
            PrepareNewAdjustmentNo();
            RefreshCurrentStockHint();

            ShowStatus($"Stock adjusted successfully ({dir}{qty:0.##}). New balance: {balAfter:0.##}.", isSuccess: true);
        }

        protected void btnFilterHistory_Click(object sender, EventArgs e)
        {
            BindHistoryGrid();
        }

        private void BindHistoryGrid()
        {
            string q = (txtHistorySearch.Text ?? string.Empty).Trim();
            DataTable dt = QueryTable(@"
SELECT TOP 100
    a.AdjustmentID, a.AdjustmentNo, a.AdjustmentDate, k.ItemCode, k.ItemName,
    a.ItemSize, a.StockCondition, a.AdjustmentDirection, a.Quantity,
    a.BalanceBefore, a.BalanceAfter, a.Reason, a.Status, a.CreatedBy
FROM dbo.Kit_Stock_Adjustments a
INNER JOIN dbo.Kit_Items k ON k.KitItemID = a.KitItemID
WHERE (@q = N'' OR a.AdjustmentNo LIKE @like OR k.ItemCode LIKE @like OR k.ItemName LIKE @like OR a.Reason LIKE @like)
ORDER BY a.AdjustmentDate DESC, a.AdjustmentID DESC;",
                new SqlParameter("@q", q),
                new SqlParameter("@like", "%" + q + "%"));

            gvAdjustHistory.DataSource = dt;
            gvAdjustHistory.DataBind();
        }

        protected void gvAdjustHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VoidAdjustment") return;
            HideStatus();
            if (!CanVoidTransaction)
            {
                ShowStatus("You do not have permission to void adjustments.", isSuccess: false);
                return;
            }

            int adjId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out adjId) || adjId <= 0) return;

            string adjNo = string.Empty;
            using (var con = KitDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        int itemId = 0;
                        string store = string.Empty, size = string.Empty, cond = string.Empty, dir = "+", status = string.Empty;
                        decimal qty = 0m;

                        using (var cmd = new SqlCommand(@"
SELECT AdjustmentNo, StoreLocation, KitItemID, ItemSize, StockCondition, AdjustmentDirection, Quantity, Status
FROM dbo.Kit_Stock_Adjustments WITH (UPDLOCK, ROWLOCK)
WHERE AdjustmentID = @id;", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", adjId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read())
                                {
                                    tx.Rollback();
                                    ShowStatus("Adjustment not found.", isSuccess: false);
                                    return;
                                }
                                adjNo = Convert.ToString(r["AdjustmentNo"]);
                                store = Convert.ToString(r["StoreLocation"]);
                                itemId = Convert.ToInt32(r["KitItemID"]);
                                size = Convert.ToString(r["ItemSize"]);
                                cond = Convert.ToString(r["StockCondition"]);
                                dir = Convert.ToString(r["AdjustmentDirection"]);
                                qty = Convert.ToDecimal(r["Quantity"]);
                                status = Convert.ToString(r["Status"]);
                            }
                        }

                        if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
                        {
                            tx.Rollback();
                            ShowStatus($"Adjustment '{adjNo}' is already voided.", isSuccess: false);
                            return;
                        }

                        decimal reverseQty = dir == "+" ? -qty : qty;
                        decimal currentBal = 0m;
                        using (var chk = new SqlCommand(@"
SELECT QuantityOnHand FROM dbo.Kit_Stock_Balances WITH (UPDLOCK, ROWLOCK)
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                        {
                            chk.Parameters.AddWithValue("@kid", itemId);
                            chk.Parameters.AddWithValue("@store", store);
                            chk.Parameters.AddWithValue("@sz", size);
                            chk.Parameters.AddWithValue("@cond", cond);
                            object raw = chk.ExecuteScalar();
                            currentBal = raw == null || raw == DBNull.Value ? 0m : Convert.ToDecimal(raw);
                        }

                        decimal newBal = currentBal + reverseQty;
                        if (newBal < 0m)
                        {
                            tx.Rollback();
                            ShowStatus($"Cannot void '{adjNo}' because current stock ({currentBal:0.##}) is less than the adjustment quantity ({qty:0.##}).", isSuccess: false);
                            return;
                        }

                        using (var upd = new SqlCommand(@"
UPDATE dbo.Kit_Stock_Balances
SET QuantityOnHand = QuantityOnHand + @rqty, ModifiedBy = @actor, ModifiedDate = GETDATE()
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                        {
                            upd.Parameters.AddWithValue("@kid", itemId);
                            upd.Parameters.AddWithValue("@store", store);
                            upd.Parameters.AddWithValue("@sz", size);
                            upd.Parameters.AddWithValue("@cond", cond);
                            upd.Parameters.AddWithValue("@rqty", reverseQty);
                            upd.Parameters.AddWithValue("@actor", CurrentActor);
                            upd.ExecuteNonQuery();
                        }

                        using (var led = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, N'VOID_ADJUST', @no, @rqty, @bal, N'Voided Stock Adjustment', @actor, GETDATE());", con, tx))
                        {
                            led.Parameters.AddWithValue("@kid", itemId);
                            led.Parameters.AddWithValue("@store", store);
                            led.Parameters.AddWithValue("@sz", size);
                            led.Parameters.AddWithValue("@cond", cond);
                            led.Parameters.AddWithValue("@no", adjNo);
                            led.Parameters.AddWithValue("@rqty", reverseQty);
                            led.Parameters.AddWithValue("@bal", newBal);
                            led.Parameters.AddWithValue("@actor", CurrentActor);
                            led.ExecuteNonQuery();
                        }

                        using (var vCmd = new SqlCommand(@"
UPDATE dbo.Kit_Stock_Adjustments
SET Status = N'Voided', VoidedBy = @actor, VoidedDate = GETDATE(), VoidReason = N'Voided by operator'
WHERE AdjustmentID = @id;", con, tx))
                        {
                            vCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            vCmd.Parameters.AddWithValue("@id", adjId);
                            vCmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Error voiding adjustment: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            PermissionManager.LogUserActivity(CurrentActor, "KitStockAdjustVoided", $"Voided stock adjustment {adjNo}", "Kit_Adjust_Stock.aspx");
            BindHistoryGrid();
            RefreshCurrentStockHint();
            ShowStatus($"Adjustment '{adjNo}' voided and stock balance reverted.", isSuccess: true);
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