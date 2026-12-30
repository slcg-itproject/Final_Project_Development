using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Kit_Loss_Damage : Page
    {
        [Serializable]
        private class PendingLossLine
        {
            public int KitItemID { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public string ItemSize { get; set; }
            public string StockCondition { get; set; }
            public decimal Quantity { get; set; }
            public bool DeductFromStore { get; set; }
            public string LineRemarks { get; set; }
        }

        private const string PendingLinesKey = "KitLossDamage_PendingLines";

        private List<PendingLossLine> PendingLines
        {
            get
            {
                var list = ViewState[PendingLinesKey] as List<PendingLossLine>;
                if (list == null)
                {
                    list = new List<PendingLossLine>();
                    ViewState[PendingLinesKey] = list;
                }
                return list;
            }
            set { ViewState[PendingLinesKey] = value ?? new List<PendingLossLine>(); }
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

            if (!AccessControlService.HasAccess("Kit_Loss_Damage.aspx"))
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

                    txtIncidentDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    txtStoreLocation.Text = displayStation;
                    PrepareNewReportHeader();
                    LoadDropdowns();
                    RefreshSelectedItemDetails();
                    BindPendingLinesGrid();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Kit_Loss_Damage load failed: {0}", ex);
                ShowStatus("Kit Management database is not configured or unreachable. Details: " + ex.Message, isSuccess: false);
            }
        }

        protected bool CanVoidTransaction => AccessControlService.HasFeatureGrant("/Kit_Void_Transaction");

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Kit_Loss_Damage.aspx"))
                return true;

            ShowStatus("You have read-only access to Loss & Damage Management.", isSuccess: false);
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
            pnlTabRecord.Visible = tab == "RECORD";
            pnlTabRegister.Visible = tab == "REGISTER";
            pnlTabMaster.Visible = tab == "MASTER";
            lnkTabRecord.CssClass = tab == "RECORD" ? "nav-link active" : "nav-link";
            lnkTabRegister.CssClass = tab == "REGISTER" ? "nav-link active" : "nav-link";
            lnkTabMaster.CssClass = tab == "MASTER" ? "nav-link active" : "nav-link";
        }

        protected void lnkTabRecord_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("RECORD");
        }

        protected void lnkTabRegister_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("REGISTER");
            BindRegisterGrid();
        }

        protected void lnkTabMaster_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab("MASTER");
            ClearMasterForm();
            BindMasterGrid();
        }

        protected void QuickManageCategory_Click(object sender, EventArgs e)
        {
            HideStatus();
            var btn = sender as LinkButton;
            string kind = btn != null ? btn.CommandArgument : "INCIDENT_TYPE";
            hdnMasterKind.Value = string.IsNullOrEmpty(kind) ? "INCIDENT_TYPE" : kind;
            SetActiveTab("MASTER");
            ClearMasterForm();
            BindMasterGrid();
        }

        private void PrepareNewReportHeader()
        {
            hdnEntryToken.Value = Guid.NewGuid().ToString();
            string prefix = "KLD-" + DateTime.Today.ToString("yyyyMMdd") + "-";
            int nextSeq = 1;
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Loss_Damage_Headers WHERE ReportNo LIKE @p;", con))
            {
                cmd.Parameters.AddWithValue("@p", prefix + "%");
                con.Open();
                nextSeq = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
            }
            txtReportNo.Text = prefix + nextSeq.ToString("D4");
        }

        private void LoadDropdowns()
        {
            DataSet ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT KitItemID, ItemCode + N' - ' + ItemName AS DisplayName
FROM dbo.Kit_Items
WHERE IsActive = 1
ORDER BY ItemName;

SELECT ConditionCode, ConditionName
FROM dbo.Kit_Stock_Conditions
WHERE IsActive = 1
ORDER BY SortOrder, ConditionName;", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }

            ddlKitItem.Items.Clear();
            ddlKitItem.Items.Add(new ListItem("-- Select Kit Item --", "0"));
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                ddlKitItem.Items.Add(new ListItem(Convert.ToString(r["DisplayName"]), Convert.ToString(r["KitItemID"])));
            }

            ddlStockCondition.Items.Clear();
            foreach (DataRow r in ds.Tables[1].Rows)
            {
                ddlStockCondition.Items.Add(new ListItem(Convert.ToString(r["ConditionName"]), Convert.ToString(r["ConditionCode"])));
            }
            if (ddlStockCondition.Items.Count == 0)
            {
                ddlStockCondition.Items.Add(new ListItem("New Stock", "New"));
            }

            LoadLossDamageCategoryDropdowns();
        }

        private void LoadLossDamageCategoryDropdowns()
        {
            string prevIncident = ddlIncidentType.SelectedValue;
            string prevAction = ddlRecoveryAction.SelectedValue;

            ddlIncidentType.Items.Clear();
            ddlRecoveryAction.Items.Clear();

            DataTable dt = null;
            try
            {
                dt = QueryTable(@"
IF OBJECT_ID('dbo.Kit_Loss_Damage_Options', 'U') IS NOT NULL
    SELECT OptionKind, OptionName
    FROM dbo.Kit_Loss_Damage_Options
    WHERE IsActive = 1
    ORDER BY SortOrder, OptionName;");
            }
            catch
            {
                dt = null;
            }

            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    string kind = Convert.ToString(r["OptionKind"]);
                    string name = Convert.ToString(r["OptionName"]);
                    if (kind == "INCIDENT_TYPE")
                        ddlIncidentType.Items.Add(new ListItem(name, name));
                    else if (kind == "RECOVERY_ACTION")
                        ddlRecoveryAction.Items.Add(new ListItem(name, name));
                }
            }

            if (ddlIncidentType.Items.Count == 0)
            {
                ddlIncidentType.Items.Add(new ListItem("Loss", "Loss"));
                ddlIncidentType.Items.Add(new ListItem("Damage", "Damage"));
                ddlIncidentType.Items.Add(new ListItem("Condemned / Unserviceable", "Condemned / Unserviceable"));
                ddlIncidentType.Items.Add(new ListItem("Expired / Obsolete", "Expired / Obsolete"));
            }

            if (ddlRecoveryAction.Items.Count == 0)
            {
                ddlRecoveryAction.Items.Add(new ListItem("Board of Survey / Write-Off", "Board of Survey / Write-Off"));
                ddlRecoveryAction.Items.Add(new ListItem("Recovery from Pay", "Recovery from Pay"));
                ddlRecoveryAction.Items.Add(new ListItem("Free Replacement", "Free Replacement"));
                ddlRecoveryAction.Items.Add(new ListItem("Pending Inquiry", "Pending Inquiry"));
            }

            if (!string.IsNullOrEmpty(prevIncident) && ddlIncidentType.Items.FindByValue(prevIncident) != null)
                ddlIncidentType.SelectedValue = prevIncident;
            if (!string.IsNullOrEmpty(prevAction) && ddlRecoveryAction.Items.FindByValue(prevAction) != null)
                ddlRecoveryAction.SelectedValue = prevAction;
        }

        protected void ddlReportScope_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isPersonnel = ddlReportScope.SelectedValue == "Personnel";
            pnlPersonnelSection.Visible = isPersonnel;
            chkDeductFromStore.Checked = !isPersonnel;
            if (isPersonnel)
                txtPersonSearch.Focus();
        }

        protected void btnSelectPersonPostback_Click(object sender, EventArgs e)
        {
            HideStatus();
            pnlServerSearchResults.Visible = false;
            ShowSelectedPerson();
        }

        protected void btnSearchPerson_Click(object sender, EventArgs e)
        {
            HideStatus();
            string term = (txtPersonSearch.Text ?? string.Empty).Trim();
            if (term.Length < 2)
            {
                ShowStatus("Enter at least 2 characters to search HRMS.", isSuccess: false);
                return;
            }

            string hrmsConn = BarDatabaseHelper.GetHrmsConnectionString(3);
            if (string.IsNullOrWhiteSpace(hrmsConn))
            {
                ShowStatus("HRMS database (CGHRMS) is unreachable.", isSuccess: false);
                return;
            }

            var dt = new DataTable();
            dt.Columns.Add("NIC");
            dt.Columns.Add("OfficialNo");
            dt.Columns.Add("RankRate");
            dt.Columns.Add("FullName");
            dt.Columns.Add("BaseName");

            using (var con = new SqlConnection(hrmsConn))
            using (var cmd = new SqlCommand(@"
SELECT TOP 15
    LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
    LTRIM(RTRIM(ISNULL(NULLIF(OFFICIAL_NO_Navy, ''), OCGN_SLCG_number))) AS OfficialNo,
    LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
    LTRIM(RTRIM(ISNULL(NULLIF(FULL_NAME, ''), ISNULL(NAME_initial, '') + ' ' + ISNULL(NAME_surname, '')))) AS FullName,
    LTRIM(RTRIM(ISNULL([BASE], ''))) AS BaseName
FROM dbo.SLCG_Person
WHERE OFFICIAL_NO_Navy LIKE @q OR OCGN_SLCG_number LIKE @q OR NATIONAL_ID LIKE @q
   OR NAME_initial LIKE @q OR NAME_surname LIKE @q OR FULL_NAME LIKE @q
ORDER BY NAME_initial, NAME_surname;", con))
            {
                cmd.CommandTimeout = 5;
                cmd.Parameters.Add("@q", SqlDbType.NVarChar, 102).Value = "%" + term + "%";
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        dt.Rows.Add(
                            Convert.ToString(rdr["NATIONAL_ID"]).Trim(),
                            Convert.ToString(rdr["OfficialNo"]).Trim(),
                            Convert.ToString(rdr["RANK_RATE"]).Trim(),
                            Convert.ToString(rdr["FullName"]).Trim(),
                            Convert.ToString(rdr["BaseName"]).Trim());
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                pnlServerSearchResults.Visible = false;
                ShowStatus("No matching personnel found in HRMS.", isSuccess: false);
                return;
            }

            if (dt.Rows.Count == 1)
            {
                DataRow r = dt.Rows[0];
                SetPersonHidden(Convert.ToString(r["NIC"]), Convert.ToString(r["OfficialNo"]), Convert.ToString(r["RankRate"]), Convert.ToString(r["FullName"]), Convert.ToString(r["BaseName"]));
                pnlServerSearchResults.Visible = false;
                ShowSelectedPerson();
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
            if (parts.Length < 5) return;
            SetPersonHidden(parts[0], parts[1], parts[2], parts[3], parts[4]);
            pnlServerSearchResults.Visible = false;
            ShowSelectedPerson();
        }

        private void SetPersonHidden(string nic, string offNo, string rank, string name, string baseName)
        {
            hdnSelectedNIC.Value = nic;
            hdnSelectedOfficialNo.Value = offNo;
            hdnSelectedRankRate.Value = rank;
            hdnSelectedName.Value = name;
            hdnSelectedBase.Value = baseName;
        }

        private void ShowSelectedPerson()
        {
            if (string.IsNullOrWhiteSpace(hdnSelectedName.Value))
            {
                pnlSelectedPerson.Visible = false;
                btnClearPerson.Visible = false;
                return;
            }

            lblPersonRank.Text = Server.HtmlEncode(hdnSelectedRankRate.Value);
            lblPersonName.Text = Server.HtmlEncode(hdnSelectedName.Value);
            lblPersonOfficialNo.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(hdnSelectedOfficialNo.Value) ? "-" : hdnSelectedOfficialNo.Value);
            lblPersonNIC.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(hdnSelectedNIC.Value) ? "-" : hdnSelectedNIC.Value);
            lblPersonBase.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(hdnSelectedBase.Value) ? "-" : hdnSelectedBase.Value);
            imgPersonPhoto.ImageUrl = "Kit_PersonPhoto.ashx?nic=" + HttpUtility.UrlEncode(hdnSelectedNIC.Value) +
                                      "&off=" + HttpUtility.UrlEncode(hdnSelectedOfficialNo.Value);
            pnlSelectedPerson.Visible = true;
            btnClearPerson.Visible = true;
        }

        protected void btnClearPerson_Click(object sender, EventArgs e)
        {
            txtPersonSearch.Text = string.Empty;
            SetPersonHidden("", "", "", "", "");
            pnlServerSearchResults.Visible = false;
            pnlSelectedPerson.Visible = false;
            btnClearPerson.Visible = false;
            txtPersonSearch.Focus();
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
            lblItemUom.Text = "Nos";
            lblAvailableStock.Text = "0";

            int itemId;
            if (!int.TryParse(ddlKitItem.SelectedValue, out itemId) || itemId <= 0)
            {
                ddlItemSize.Items.Add(new ListItem("Standard", "Standard"));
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

            RefreshCurrentStockHint();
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
                return;
            }
            decimal onHand = GetStoreAvailableStock(itemId, (txtStoreLocation.Text ?? string.Empty).Trim(),
                ddlItemSize.SelectedValue ?? "Standard", ddlStockCondition.SelectedValue ?? "New");
            lblAvailableStock.Text = onHand.ToString("0.##");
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
            bool deduct = chkDeductFromStore.Checked;

            var list = PendingLines;
            if (deduct)
            {
                decimal available = GetStoreAvailableStock(itemId, store, size, cond);
                decimal queued = 0m;
                foreach (var l in list)
                {
                    if (l.DeductFromStore && l.KitItemID == itemId && l.ItemSize == size && l.StockCondition == cond)
                        queued += l.Quantity;
                }
                if (queued + qty > available)
                {
                    ShowStatus($"Insufficient store stock at '{store}' to write off. Available: {available:0.##}, Already Queued: {queued:0.##}.", isSuccess: false);
                    return;
                }
            }

            DataTable dt = QueryTable("SELECT ItemCode, ItemName FROM dbo.Kit_Items WHERE KitItemID = @id;", new SqlParameter("@id", itemId));
            if (dt.Rows.Count == 0) return;

            list.Add(new PendingLossLine
            {
                KitItemID = itemId,
                ItemCode = Convert.ToString(dt.Rows[0]["ItemCode"]),
                ItemName = Convert.ToString(dt.Rows[0]["ItemName"]),
                ItemSize = size,
                StockCondition = cond,
                Quantity = qty,
                DeductFromStore = deduct,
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
            PendingLines = new List<PendingLossLine>();
            BindPendingLinesGrid();
        }

        private void BindPendingLinesGrid()
        {
            var list = PendingLines;
            gvPendingLines.DataSource = list;
            gvPendingLines.DataBind();
            pnlEmptyPending.Visible = list.Count == 0;
            gvPendingLines.Visible = list.Count > 0;

            decimal total = 0m;
            foreach (var l in list) total += l.Quantity;
            lblPendingCount.Text = list.Count + " item(s)";
            lblTotalQty.Text = total.ToString("0.##");
        }

        protected void btnConfirmReport_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            var lines = PendingLines;
            if (lines.Count == 0)
            {
                ShowStatus("Please add at least one affected kit item.", isSuccess: false);
                return;
            }

            string reportNo = (txtReportNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            string store = (txtStoreLocation.Text ?? string.Empty).Trim();
            string scope = ddlReportScope.SelectedValue;
            if (string.IsNullOrEmpty(reportNo) || string.IsNullOrEmpty(store))
            {
                ShowStatus("Report No and Store / Station are required.", isSuccess: false);
                return;
            }
            if (scope == "Personnel" && string.IsNullOrWhiteSpace(hdnSelectedName.Value))
            {
                ShowStatus("Please select the responsible personnel from HRMS.", isSuccess: false);
                return;
            }

            DateTime incDate;
            if (!DateTime.TryParse((txtIncidentDate.Text ?? string.Empty).Trim(), out incDate))
            {
                ShowStatus("Please enter a valid Incident Date.", isSuccess: false);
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
                        using (var dup = new SqlCommand("SELECT COUNT(1) FROM dbo.Kit_Loss_Damage_Headers WHERE EntryToken = @tok OR UPPER(LTRIM(RTRIM(ReportNo))) = @rno;", con, tx))
                        {
                            dup.Parameters.AddWithValue("@tok", entryToken);
                            dup.Parameters.AddWithValue("@rno", reportNo);
                            if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                ShowStatus($"Report '{reportNo}' already exists.", isSuccess: false);
                                return;
                            }
                        }

                        int hdrId;
                        using (var hdrCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Loss_Damage_Headers
    (EntryToken, ReportNo, IncidentDate, ReportScope, IncidentType, RecoveryAction, StoreLocation,
     PersonnelNIC, PersonnelOfficialNo, PersonnelRankRate, PersonnelName, PersonnelBase,
     AuthorityRef, Remarks, TotalLines, TotalQuantity, Status, CreatedBy, CreatedDate)
VALUES
    (@tok, @rno, @dt, @scope, @itype, @act, @store,
     @nic, @off, @rank, @pname, @pbase,
     @auth, @rem, @lines, @qty, N'Pending Survey', @actor, GETDATE());
SELECT SCOPE_IDENTITY();", con, tx))
                        {
                            hdrCmd.Parameters.AddWithValue("@tok", entryToken);
                            hdrCmd.Parameters.AddWithValue("@rno", reportNo);
                            hdrCmd.Parameters.AddWithValue("@dt", incDate.Date);
                            hdrCmd.Parameters.AddWithValue("@scope", scope);
                            hdrCmd.Parameters.AddWithValue("@itype", ddlIncidentType.SelectedValue);
                            hdrCmd.Parameters.AddWithValue("@act", ddlRecoveryAction.SelectedValue);
                            hdrCmd.Parameters.AddWithValue("@store", store);
                            hdrCmd.Parameters.AddWithValue("@nic", DbNullIfEmpty(hdnSelectedNIC.Value));
                            hdrCmd.Parameters.AddWithValue("@off", DbNullIfEmpty(hdnSelectedOfficialNo.Value));
                            hdrCmd.Parameters.AddWithValue("@rank", DbNullIfEmpty(hdnSelectedRankRate.Value));
                            hdrCmd.Parameters.AddWithValue("@pname", DbNullIfEmpty(hdnSelectedName.Value));
                            hdrCmd.Parameters.AddWithValue("@pbase", DbNullIfEmpty(hdnSelectedBase.Value));
                            hdrCmd.Parameters.AddWithValue("@auth", DbNullIfEmpty(txtAuthorityRef.Text));
                            hdrCmd.Parameters.AddWithValue("@rem", DbNullIfEmpty(txtHeaderRemarks.Text));
                            hdrCmd.Parameters.AddWithValue("@lines", lines.Count);
                            hdrCmd.Parameters.AddWithValue("@qty", totalQty);
                            hdrCmd.Parameters.AddWithValue("@actor", CurrentActor);
                            hdrId = Convert.ToInt32(hdrCmd.ExecuteScalar());
                        }

                        foreach (var l in lines)
                        {
                            using (var itemCmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Loss_Damage_Items
    (LossDamageID, KitItemID, ItemSize, StockCondition, Quantity, DeductFromStore, LineRemarks)
VALUES
    (@lid, @kid, @sz, @cond, @qty, @ded, @rem);", con, tx))
                            {
                                itemCmd.Parameters.AddWithValue("@lid", hdrId);
                                itemCmd.Parameters.AddWithValue("@kid", l.KitItemID);
                                itemCmd.Parameters.AddWithValue("@sz", l.ItemSize);
                                itemCmd.Parameters.AddWithValue("@cond", l.StockCondition);
                                itemCmd.Parameters.AddWithValue("@qty", l.Quantity);
                                itemCmd.Parameters.AddWithValue("@ded", l.DeductFromStore);
                                itemCmd.Parameters.AddWithValue("@rem", DbNullIfEmpty(l.LineRemarks));
                                itemCmd.ExecuteNonQuery();
                            }

                            if (l.DeductFromStore)
                            {
                                decimal bal = 0m;
                                using (var chk = new SqlCommand(@"
SELECT QuantityOnHand FROM dbo.Kit_Stock_Balances WITH (UPDLOCK, ROWLOCK)
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                                {
                                    chk.Parameters.AddWithValue("@kid", l.KitItemID);
                                    chk.Parameters.AddWithValue("@store", store);
                                    chk.Parameters.AddWithValue("@sz", l.ItemSize);
                                    chk.Parameters.AddWithValue("@cond", l.StockCondition);
                                    object raw = chk.ExecuteScalar();
                                    bal = raw == null || raw == DBNull.Value ? 0m : Convert.ToDecimal(raw);
                                }

                                if (bal < l.Quantity)
                                {
                                    tx.Rollback();
                                    ShowStatus($"Insufficient stock for '{l.ItemName}' ({l.ItemSize}, {l.StockCondition}). Available: {bal:0.##}.", isSuccess: false);
                                    return;
                                }

                                decimal newBal = bal - l.Quantity;
                                using (var upd = new SqlCommand(@"
UPDATE dbo.Kit_Stock_Balances
SET QuantityOnHand = QuantityOnHand - @qty, ModifiedBy = @actor, ModifiedDate = GETDATE()
WHERE KitItemID = @kid AND StoreLocation = @store AND ItemSize = @sz AND StockCondition = @cond;", con, tx))
                                {
                                    upd.Parameters.AddWithValue("@kid", l.KitItemID);
                                    upd.Parameters.AddWithValue("@store", store);
                                    upd.Parameters.AddWithValue("@sz", l.ItemSize);
                                    upd.Parameters.AddWithValue("@cond", l.StockCondition);
                                    upd.Parameters.AddWithValue("@qty", l.Quantity);
                                    upd.Parameters.AddWithValue("@actor", CurrentActor);
                                    upd.ExecuteNonQuery();
                                }

                                using (var led = new SqlCommand(@"
INSERT INTO dbo.Kit_Stock_Ledger
    (KitItemID, StoreLocation, ItemSize, StockCondition, MovementType, ReferenceNo, QtyChange, BalanceAfter, Notes, CreatedBy, CreatedDate)
VALUES
    (@kid, @store, @sz, @cond, N'LOSS_DAMAGE', @rno, @qchg, @bal, @notes, @actor, GETDATE());", con, tx))
                                {
                                    led.Parameters.AddWithValue("@kid", l.KitItemID);
                                    led.Parameters.AddWithValue("@store", store);
                                    led.Parameters.AddWithValue("@sz", l.ItemSize);
                                    led.Parameters.AddWithValue("@cond", l.StockCondition);
                                    led.Parameters.AddWithValue("@rno", reportNo);
                                    led.Parameters.AddWithValue("@qchg", -l.Quantity);
                                    led.Parameters.AddWithValue("@bal", newBal);
                                    led.Parameters.AddWithValue("@notes", ddlIncidentType.SelectedValue + " - " + ddlRecoveryAction.SelectedValue);
                                    led.Parameters.AddWithValue("@actor", CurrentActor);
                                    led.ExecuteNonQuery();
                                }
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Error recording loss/damage report: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            PermissionManager.LogUserActivity(
                CurrentActor,
                "KitLossDamageRecorded",
                $"Recorded {ddlIncidentType.SelectedValue} ({scope}) via {reportNo}, {lines.Count} line(s), {totalQty:0.##} total qty",
                "Kit_Loss_Damage.aspx");

            PendingLines = new List<PendingLossLine>();
            BindPendingLinesGrid();
            txtAuthorityRef.Text = string.Empty;
            txtHeaderRemarks.Text = string.Empty;
            PrepareNewReportHeader();
            RefreshCurrentStockHint();

            ShowStatus($"Loss / Damage report '{reportNo}' recorded successfully.", isSuccess: true);
        }

        private static object DbNullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        protected void btnFilterRegister_Click(object sender, EventArgs e)
        {
            BindRegisterGrid();
        }

        private void BindRegisterGrid()
        {
            string q = (txtRegisterSearch.Text ?? string.Empty).Trim();
            string st = ddlFilterStatus.SelectedValue ?? string.Empty;

            DataTable dt = QueryTable(@"
SELECT TOP 100
    LossDamageID, ReportNo, IncidentDate, ReportScope, IncidentType, RecoveryAction,
    CASE WHEN ReportScope = N'Personnel'
         THEN LTRIM(RTRIM(ISNULL(PersonnelRankRate, '') + ' ' + ISNULL(PersonnelName, '') + ' (' + ISNULL(PersonnelOfficialNo, '-') + ')'))
         ELSE StoreLocation END AS PersonnelDisplay,
    TotalQuantity, Status
FROM dbo.Kit_Loss_Damage_Headers
WHERE (@st = N'' OR Status = @st)
  AND (@q = N'' OR ReportNo LIKE @like OR ISNULL(PersonnelName, N'') LIKE @like OR ISNULL(PersonnelOfficialNo, N'') LIKE @like OR StoreLocation LIKE @like)
ORDER BY IncidentDate DESC, LossDamageID DESC;",
                new SqlParameter("@st", st),
                new SqlParameter("@q", q),
                new SqlParameter("@like", "%" + q + "%"));

            gvRegister.DataSource = dt;
            gvRegister.DataBind();
            pnlDetailPanel.Visible = false;
        }

        protected void gvRegister_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideStatus();
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            if (e.CommandName == "ViewDetails")
            {
                DataTable hdr = QueryTable("SELECT ReportNo FROM dbo.Kit_Loss_Damage_Headers WHERE LossDamageID = @id;", new SqlParameter("@id", id));
                if (hdr.Rows.Count == 0) return;
                lblDetailReportNo.Text = Server.HtmlEncode(Convert.ToString(hdr.Rows[0]["ReportNo"]));
                gvDetailItems.DataSource = QueryTable(@"
SELECT k.ItemCode, k.ItemName, i.ItemSize, i.StockCondition, i.Quantity, k.UnitOfMeasure, i.LineRemarks
FROM dbo.Kit_Loss_Damage_Items i
JOIN dbo.Kit_Items k ON k.KitItemID = i.KitItemID
WHERE i.LossDamageID = @id
ORDER BY i.LossDamageItemID;", new SqlParameter("@id", id));
                gvDetailItems.DataBind();
                pnlDetailPanel.Visible = true;
                return;
            }

            if (!CanModify()) return;

            if (e.CommandName == "VoidReport")
            {
                if (!CanVoidTransaction)
                {
                    ShowStatus("You do not have permission to void transactions. Contact a Kit Manager or Administrator.", isSuccess: false);
                    return;
                }
                string reportNo = string.Empty;
                string storeLocation = string.Empty;

                using (var con = KitDatabase.CreateConnection())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        try
                        {
                            string currentStatus = string.Empty;
                            using (var hCmd = new SqlCommand("SELECT ReportNo, StoreLocation, Status FROM dbo.Kit_Loss_Damage_Headers WITH (UPDLOCK, ROWLOCK) WHERE LossDamageID = @id;", con, tx))
                            {
                                hCmd.Parameters.AddWithValue("@id", id);
                                using (var r = hCmd.ExecuteReader())
                                {
                                    if (!r.Read())
                                    {
                                        tx.Rollback();
                                        ShowStatus("Report not found.", isSuccess: false);
                                        return;
                                    }
                                    reportNo = Convert.ToString(r["ReportNo"]);
                                    storeLocation = Convert.ToString(r["StoreLocation"]);
                                    currentStatus = Convert.ToString(r["Status"]);
                                }
                            }

                            if (string.Equals(currentStatus, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                tx.Rollback();
                                ShowStatus($"Report '{reportNo}' is already voided.", isSuccess: false);
                                return;
                            }

                            var items = new List<Tuple<int, string, string, decimal, bool>>();
                            using (var iCmd = new SqlCommand("SELECT KitItemID, ItemSize, StockCondition, Quantity, DeductFromStore FROM dbo.Kit_Loss_Damage_Items WHERE LossDamageID = @id;", con, tx))
                            {
                                iCmd.Parameters.AddWithValue("@id", id);
                                using (var r = iCmd.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        items.Add(Tuple.Create(
                                            Convert.ToInt32(r["KitItemID"]),
                                            Convert.ToString(r["ItemSize"]),
                                            Convert.ToString(r["StockCondition"]),
                                            Convert.ToDecimal(r["Quantity"]),
                                            Convert.ToBoolean(r["DeductFromStore"])));
                                    }
                                }
                            }

                            foreach (var it in items)
                            {
                                if (!it.Item5) continue;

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
    (@kid, @store, @sz, @cond, N'VOID_LOSS_DAMAGE', @rno, @qchg, @bal, N'Voided Loss/Damage Report', @actor, GETDATE());", con, tx))
                                {
                                    lCmd.Parameters.AddWithValue("@kid", it.Item1);
                                    lCmd.Parameters.AddWithValue("@store", storeLocation);
                                    lCmd.Parameters.AddWithValue("@sz", it.Item2);
                                    lCmd.Parameters.AddWithValue("@cond", it.Item3);
                                    lCmd.Parameters.AddWithValue("@rno", reportNo);
                                    lCmd.Parameters.AddWithValue("@qchg", it.Item4);
                                    lCmd.Parameters.AddWithValue("@bal", newBal);
                                    lCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                    lCmd.ExecuteNonQuery();
                                }
                            }

                            using (var vCmd = new SqlCommand(@"
UPDATE dbo.Kit_Loss_Damage_Headers
SET Status = N'Voided', VoidedBy = @actor, VoidedDate = GETDATE(), VoidReason = N'Voided by operator', ModifiedBy = @actor, ModifiedDate = GETDATE()
WHERE LossDamageID = @id;", con, tx))
                            {
                                vCmd.Parameters.AddWithValue("@actor", CurrentActor);
                                vCmd.Parameters.AddWithValue("@id", id);
                                vCmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch (Exception ex)
                        {
                            tx.Rollback();
                            ShowStatus("Error voiding report: " + ex.Message, isSuccess: false);
                            return;
                        }
                    }
                }

                PermissionManager.LogUserActivity(CurrentActor, "KitLossDamageVoided", $"Voided loss/damage report {reportNo}", "Kit_Loss_Damage.aspx");
                pnlDetailPanel.Visible = false;
                BindRegisterGrid();
                RefreshCurrentStockHint();
                ShowStatus($"Report '{reportNo}' voided and any deducted store stock restored.", isSuccess: true);
                return;
            }

            string newStatus = e.CommandName == "ApproveWriteOff" ? "Approved Write-Off"
                             : e.CommandName == "MarkRecovered" ? "Recovered"
                             : null;
            if (newStatus == null) return;

            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE dbo.Kit_Loss_Damage_Headers SET Status = @st, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE LossDamageID = @id;", con))
            {
                cmd.Parameters.AddWithValue("@st", newStatus);
                cmd.Parameters.AddWithValue("@actor", CurrentActor);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindRegisterGrid();
            ShowStatus($"Report status updated to '{newStatus}'.", isSuccess: true);
        }

        protected void btnCloseDetail_Click(object sender, EventArgs e)
        {
            pnlDetailPanel.Visible = false;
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

        protected void MasterKind_Click(object sender, EventArgs e)
        {
            HideStatus();
            var btn = sender as LinkButton;
            string kind = btn != null ? btn.CommandArgument : "INCIDENT_TYPE";
            hdnMasterKind.Value = string.IsNullOrEmpty(kind) ? "INCIDENT_TYPE" : kind;
            ClearMasterForm();
            BindMasterGrid();
        }

        private void ClearMasterForm()
        {
            hdnEditMasterID.Value = "0";
            txtMasterName.Text = string.Empty;
            txtMasterSortOrder.Text = "10";
            chkMasterActive.Checked = true;
        }

        private void BindMasterGrid()
        {
            string kind = string.IsNullOrEmpty(hdnMasterKind.Value) ? "INCIDENT_TYPE" : hdnMasterKind.Value;
            bool isIncident = kind == "INCIDENT_TYPE";

            lnkSelectMasterIncidentType.CssClass = isIncident ? "kit-master-pill active" : "kit-master-pill";
            lnkSelectMasterRecoveryAction.CssClass = !isIncident ? "kit-master-pill active" : "kit-master-pill";

            lblMasterFormTitle.Text = isIncident ? "Add / Edit Incident Type" : "Add / Edit Recovery / Disposal Action";
            lblMasterListTitle.Text = isIncident ? "Incident Types" : "Recovery / Disposal Actions";
            txtMasterName.MaxLength = isIncident ? 60 : 80;

            DataTable dt = QueryTable(@"
SELECT OptionID, OptionName, SortOrder, IsActive
FROM dbo.Kit_Loss_Damage_Options
WHERE OptionKind = @kind
ORDER BY SortOrder, OptionName;", new SqlParameter("@kind", kind));

            gvMasterList.DataSource = dt;
            gvMasterList.DataBind();
            lblMasterCountPill.Text = dt.Rows.Count + " entries";
        }

        protected void btnSaveMaster_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            string kind = string.IsNullOrEmpty(hdnMasterKind.Value) ? "INCIDENT_TYPE" : hdnMasterKind.Value;
            bool isIncident = kind == "INCIDENT_TYPE";
            string name = (txtMasterName.Text ?? string.Empty).Trim();
            int maxLen = isIncident ? 60 : 80;

            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Category Name is required.", isSuccess: false);
                return;
            }
            if (name.Length > maxLen)
            {
                ShowStatus($"Category Name cannot exceed {maxLen} characters.", isSuccess: false);
                return;
            }

            int sortOrder;
            if (!int.TryParse((txtMasterSortOrder.Text ?? string.Empty).Trim(), out sortOrder))
                sortOrder = 10;

            int editId;
            int.TryParse(hdnEditMasterID.Value, out editId);
            bool isActive = chkMasterActive.Checked;

            try
            {
                using (var con = KitDatabase.CreateConnection())
                {
                    con.Open();
                    string sql = editId > 0
                        ? @"UPDATE dbo.Kit_Loss_Damage_Options
                            SET OptionName = @name, SortOrder = @sort, IsActive = @act, ModifiedBy = @actor, ModifiedDate = GETDATE()
                            WHERE OptionID = @id AND OptionKind = @kind;"
                        : @"INSERT INTO dbo.Kit_Loss_Damage_Options (OptionKind, OptionName, SortOrder, IsActive, CreatedBy, CreatedDate)
                            VALUES (@kind, @name, @sort, @act, @actor, GETDATE());";

                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@kind", kind);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@sort", sortOrder);
                        cmd.Parameters.AddWithValue("@act", isActive);
                        cmd.Parameters.AddWithValue("@actor", CurrentActor);
                        if (editId > 0)
                            cmd.Parameters.AddWithValue("@id", editId);
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearMasterForm();
                BindMasterGrid();
                LoadLossDamageCategoryDropdowns();
                ShowStatus("Category saved successfully.", isSuccess: true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowStatus("A category with that name already exists in this list.", isSuccess: false);
            }
            catch (Exception ex)
            {
                ShowStatus("Error saving category: " + ex.Message, isSuccess: false);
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

            string kind = string.IsNullOrEmpty(hdnMasterKind.Value) ? "INCIDENT_TYPE" : hdnMasterKind.Value;

            if (e.CommandName == "EditMaster")
            {
                DataTable dt = QueryTable(@"
SELECT OptionID, OptionName, SortOrder, IsActive
FROM dbo.Kit_Loss_Damage_Options
WHERE OptionID = @id AND OptionKind = @kind;",
                    new SqlParameter("@id", id),
                    new SqlParameter("@kind", kind));
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                hdnEditMasterID.Value = Convert.ToString(id);
                txtMasterName.Text = Convert.ToString(r["OptionName"]);
                txtMasterSortOrder.Text = Convert.ToString(r["SortOrder"]);
                chkMasterActive.Checked = Convert.ToBoolean(r["IsActive"]);
                return;
            }

            if (!CanModify()) return;

            try
            {
                using (var con = KitDatabase.CreateConnection())
                {
                    con.Open();
                    if (e.CommandName == "ToggleMaster")
                    {
                        using (var cmd = new SqlCommand(@"
UPDATE dbo.Kit_Loss_Damage_Options
SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE()
WHERE OptionID = @id AND OptionKind = @kind;", con))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@kind", kind);
                            cmd.Parameters.AddWithValue("@actor", CurrentActor);
                            cmd.ExecuteNonQuery();
                        }
                        ShowStatus("Category status updated.", isSuccess: true);
                    }
                    else if (e.CommandName == "DeleteMaster")
                    {
                        using (var cmd = new SqlCommand(@"
DELETE FROM dbo.Kit_Loss_Damage_Options
WHERE OptionID = @id AND OptionKind = @kind;", con))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@kind", kind);
                            cmd.ExecuteNonQuery();
                        }
                        if (hdnEditMasterID.Value == Convert.ToString(id))
                            ClearMasterForm();
                        ShowStatus("Category removed.", isSuccess: true);
                    }
                }

                BindMasterGrid();
                LoadLossDamageCategoryDropdowns();
            }
            catch (Exception ex)
            {
                ShowStatus("Error updating category: " + ex.Message, isSuccess: false);
            }
        }
    }
}