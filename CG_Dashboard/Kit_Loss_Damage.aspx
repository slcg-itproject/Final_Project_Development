<%@ Page Title="Loss &amp; Damage Management - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Loss_Damage.aspx.cs" Inherits="CG_Dashboard.Kit_Loss_Damage" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .kit-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            overflow: hidden;
            background: #ffffff;
        }
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header {
            background: #f3f7fb !important;
            color: #0d3b66 !important;
            border-bottom: 1px solid #d5e2ec !important;
        }
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header .kit-section-title,
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header .text-primary {
            font-weight: 700;
            color: #0d3b66 !important;
            font-size: 1.05rem;
        }
        .kit-tabs .nav-link {
            font-weight: 600;
            color: #3a4f66;
            background: #eef3f8;
            border: 1px solid #d5e2ec;
            border-radius: 8px 8px 0 0;
            padding: 0.65rem 1.25rem;
            margin-right: 6px;
        }
        .kit-tabs .nav-link.active {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            border-color: #0d3b66 !important;
        }
        .kit-form .form-control {
            width: 100% !important;
            min-height: 38px;
            border-radius: 8px;
            border: 1px solid #c5d4e2;
            font-size: 0.92rem;
        }
        .kit-form .input-group .form-control {
            width: 1% !important;
            flex: 1 1 auto;
        }
        .kit-form .form-control:focus {
            border-color: #135a7c;
            box-shadow: 0 0 0 0.15rem rgba(19, 90, 124, 0.18);
        }
        .kit-form label {
            color: #1f3b57;
            margin-bottom: 0.35rem;
            display: block;
        }
        .kit-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.85rem;
            white-space: nowrap;
            border-color: #144d82 !important;
        }
        .kit-table td {
            vertical-align: middle !important;
            font-size: 0.88rem;
        }
        .kit-step-pill {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 24px;
            height: 24px;
            border-radius: 50%;
            background: #0d3b66;
            color: #ffffff;
            font-size: 0.78rem;
            font-weight: 700;
            margin-right: 8px;
        }
        .kit-stock-hint {
            background: #fff4ed;
            border: 1px solid #f5cba7;
            border-left: 4px solid #c0392b;
            border-radius: 8px;
            padding: 0.6rem 0.85rem;
            font-size: 0.86rem;
            color: #4a2318;
        }
        .kit-summary-bar {
            background: #f8fbfe;
            border-top: 1px solid #d5e2ec;
            padding: 0.85rem 1.25rem;
        }
        .kit-master-pills {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
        }
        .kit-master-pill {
            border-radius: 999px;
            font-size: 0.86rem;
            font-weight: 600;
            padding: 0.45rem 0.95rem;
            border: 1px solid #c5d4e2;
            background: #f3f7fb;
            color: #2c4760;
            text-decoration: none !important;
        }
        .kit-master-pill:hover {
            background: #e3f0fa;
            color: #0d3b66;
        }
        .kit-master-pill.active {
            background: #0d3b66;
            border-color: #0d3b66;
            color: #ffffff !important;
        }
        .kit-check-inline {
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 0.45rem 0;
        }
        .kit-check-inline input[type="checkbox"] {
            width: 17px;
            height: 17px;
        }
        .kit-count-pill {
            background: #e3f2fd;
            color: #0d47a1;
            border: 1px solid #90caf9;
            border-radius: 999px;
            padding: 0.2rem 0.7rem;
            font-size: 0.8rem;
            font-weight: 700;
        }
        .hr-search-wrap {
            position: relative;
        }
        .hr-results-dropdown {
            position: absolute;
            top: 100%;
            left: 0;
            right: 0;
            z-index: 1050;
            background: #ffffff;
            border: 1px solid #b8cde0;
            border-radius: 8px;
            box-shadow: 0 10px 25px rgba(13, 59, 102, 0.16);
            max-height: 280px;
            overflow-y: auto;
            display: none;
            margin-top: 4px;
        }
        .hr-result-item {
            padding: 0.6rem 0.85rem;
            border-bottom: 1px solid #eef3f8;
            cursor: pointer;
        }
        .hr-result-item:hover {
            background-color: #edf5fc;
        }
        .person-profile-card {
            background: linear-gradient(135deg, #f8fbff 0%, #eef5fb 100%);
            border: 1px solid #bfd7ea;
            border-left: 5px solid #0d3b66;
            border-radius: 12px;
        }
        .person-photo-frame {
            width: 96px;
            height: 114px;
            border-radius: 10px;
            border: 2px solid #c5d9e8;
            background: #ffffff;
            overflow: hidden;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .person-photo-frame img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        .kit-combo {
            position: relative;
        }
        .kit-combo-input {
            padding-right: 2.2rem !important;
            cursor: text;
            background-color: #ffffff;
        }
        .kit-combo-arrow {
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            color: #4a6278;
            pointer-events: none;
            font-size: 0.85rem;
        }
        .kit-combo-menu {
            position: absolute;
            top: 100%;
            left: 0;
            right: 0;
            z-index: 1055;
            background: #ffffff;
            border: 1px solid #b8cde0;
            border-radius: 8px;
            box-shadow: 0 10px 25px rgba(13, 59, 102, 0.16);
            max-height: 250px;
            overflow-y: auto;
            display: none;
            margin-top: 3px;
        }
        .kit-combo-option {
            padding: 0.5rem 0.85rem;
            font-size: 0.9rem;
            color: #102a43;
            cursor: pointer;
            border-bottom: 1px solid #f0f4f8;
        }
        .kit-combo-option:hover,
        .kit-combo-option.active {
            background-color: #edf5fc;
            color: #0d3b66;
            font-weight: 600;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- HEADER -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-exclamation-triangle mr-2 text-danger"></i>Loss &amp; Damage Management
                </h3>
                <small class="text-muted">Record store or personnel kit losses, damages, Board of Survey write-offs, and recovery tracking</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Kit_Oncharge.aspx" class="btn btn-sm btn-outline-secondary font-weight-bold mr-2">
                    <i class="fas fa-truck-loading mr-1"></i> Oncharge Item
                </a>
                <a href="Kit_Issue.aspx" class="btn btn-sm btn-outline-secondary font-weight-bold mr-2">
                    <i class="fas fa-user-check mr-1"></i> Issue Kit Items
                </a>
                <a href="Kit_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Kit Management
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Station: <asp:Label ID="lblCurrentStation" runat="server" />
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server" />
        </asp:Panel>

        <!-- TABS -->
        <ul class="nav nav-tabs kit-tabs mb-3">
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabRecord" runat="server" CssClass="nav-link active" OnClick="lnkTabRecord_Click" CausesValidation="false">
                    <i class="fas fa-file-medical-alt mr-1"></i> Record Loss / Damage
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabRegister" runat="server" CssClass="nav-link" OnClick="lnkTabRegister_Click" CausesValidation="false">
                    <i class="fas fa-clipboard-check mr-1"></i> Loss &amp; Damage Register
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabMaster" runat="server" CssClass="nav-link" OnClick="lnkTabMaster_Click" CausesValidation="false">
                    <i class="fas fa-tags mr-1"></i> Manage Categories
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: RECORD LOSS / DAMAGE -->
        <asp:Panel ID="pnlTabRecord" runat="server" Visible="true">
            <asp:HiddenField ID="hdnEntryToken" runat="server" />
            <asp:HiddenField ID="hdnSelectedNIC" runat="server" />
            <asp:HiddenField ID="hdnSelectedOfficialNo" runat="server" />
            <asp:HiddenField ID="hdnSelectedRankRate" runat="server" />
            <asp:HiddenField ID="hdnSelectedName" runat="server" />
            <asp:HiddenField ID="hdnSelectedBase" runat="server" />
            <asp:Button ID="btnSelectPersonPostback" runat="server" Text="Select" OnClick="btnSelectPersonPostback_Click" CausesValidation="false" Style="display:none;" />

            <div class="row">
                <!-- LEFT COLUMN: INCIDENT DETAILS + ITEM -->
                <div class="col-lg-5 mb-4">
                    <div class="card kit-card shadow-sm mb-3">
                        <div class="card-header py-2 px-3 d-flex align-items-center">
                            <span class="kit-step-pill">1</span>
                            <span class="kit-section-title">Loss / Damage Report Details</span>
                        </div>
                        <div class="card-body kit-form p-3">
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Report No <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtReportNo" runat="server" CssClass="form-control" MaxLength="60" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Incident Date <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtIncidentDate" runat="server" CssClass="form-control" TextMode="Date" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Scope <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlReportScope" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlReportScope_SelectedIndexChanged">
                                        <asp:ListItem Text="Store Stock Loss / Damage" Value="Store Stock" />
                                        <asp:ListItem Text="Personnel Kit Loss / Damage" Value="Personnel" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <div class="d-flex justify-content-between align-items-center mb-1">
                                        <label class="font-weight-bold small mb-0">Incident Type <span class="text-danger">*</span></label>
                                        <asp:LinkButton ID="lnkQuickManageIncidentType" runat="server" CssClass="small font-weight-bold text-primary" OnClick="QuickManageCategory_Click" CommandArgument="INCIDENT_TYPE" CausesValidation="false" ToolTip="Add, edit, or remove Incident Types">
                                            <i class="fas fa-cog mr-1"></i>Manage
                                        </asp:LinkButton>
                                    </div>
                                    <asp:DropDownList ID="ddlIncidentType" runat="server" CssClass="form-control" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <div class="d-flex justify-content-between align-items-center mb-1">
                                        <label class="font-weight-bold small mb-0">Recovery / Disposal Action <span class="text-danger">*</span></label>
                                        <asp:LinkButton ID="lnkQuickManageRecoveryAction" runat="server" CssClass="small font-weight-bold text-primary" OnClick="QuickManageCategory_Click" CommandArgument="RECOVERY_ACTION" CausesValidation="false" ToolTip="Add, edit, or remove Recovery / Disposal Actions">
                                            <i class="fas fa-cog mr-1"></i>Manage
                                        </asp:LinkButton>
                                    </div>
                                    <asp:DropDownList ID="ddlRecoveryAction" runat="server" CssClass="form-control" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Store / Station <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtStoreLocation" runat="server" CssClass="form-control" MaxLength="150" />
                                </div>
                                <div class="col-md-6 mb-2">
                                    <label class="font-weight-bold small">Board of Survey / Signal Ref</label>
                                    <asp:TextBox ID="txtAuthorityRef" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. BOS/2026/04" />
                                </div>
                                <div class="col-md-6 mb-2">
                                    <label class="font-weight-bold small">Remarks</label>
                                    <asp:TextBox ID="txtHeaderRemarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="Cause / incident summary" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- PERSONNEL SEARCH (SHOWN WHEN SCOPE = PERSONNEL) -->
                    <asp:Panel ID="pnlPersonnelSection" runat="server" Visible="false" CssClass="card kit-card shadow-sm mb-3">
                        <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                            <span class="kit-section-title"><i class="fas fa-user mr-1"></i> Responsible Personnel (HRMS)</span>
                            <asp:Button ID="btnClearPerson" runat="server" Text="Clear" CssClass="btn btn-xs btn-sm btn-outline-secondary"
                                OnClick="btnClearPerson_Click" CausesValidation="false" Visible="false" />
                        </div>
                        <div class="card-body kit-form p-3">
                            <asp:Panel runat="server" DefaultButton="btnSearchPerson" CssClass="hr-search-wrap">
                                <div class="input-group">
                                    <asp:TextBox ID="txtPersonSearch" runat="server" CssClass="form-control" autocomplete="off"
                                        placeholder="Name, Official No, SLCG No, or NIC..." />
                                    <div class="input-group-append">
                                        <asp:Button ID="btnSearchPerson" runat="server" Text="Search HRMS" CssClass="btn btn-primary font-weight-bold"
                                            OnClick="btnSearchPerson_Click" CausesValidation="false" />
                                    </div>
                                </div>
                                <div id="hrSearchDropdown" class="hr-results-dropdown"></div>
                            </asp:Panel>

                            <asp:Panel ID="pnlServerSearchResults" runat="server" Visible="false" CssClass="mt-2 table-responsive">
                                <asp:GridView ID="gvPersonSearchResults" runat="server" AutoGenerateColumns="false"
                                    CssClass="table table-sm table-bordered kit-table mb-0" OnRowCommand="gvPersonSearchResults_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="OfficialNo" HeaderText="Official No" />
                                        <asp:BoundField DataField="RankRate" HeaderText="Rank" />
                                        <asp:BoundField DataField="FullName" HeaderText="Name" />
                                        <asp:BoundField DataField="BaseName" HeaderText="Base" />
                                        <asp:TemplateField HeaderText="Pick" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkPick" runat="server" CommandName="PickPerson"
                                                    CommandArgument='<%# Eval("NIC") + "|" + Eval("OfficialNo") + "|" + Eval("RankRate") + "|" + Eval("FullName") + "|" + Eval("BaseName") %>'
                                                    CssClass="btn btn-xs btn-sm btn-primary py-0 px-2" CausesValidation="false">Select</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>

                            <asp:Panel ID="pnlSelectedPerson" runat="server" Visible="false" CssClass="person-profile-card p-2 mt-3">
                                <div class="d-flex align-items-center">
                                    <div class="person-photo-frame mr-3">
                                        <asp:Image ID="imgPersonPhoto" runat="server" AlternateText="Photo" />
                                    </div>
                                    <div>
                                        <div class="font-weight-bold text-dark">
                                            <span class="badge badge-primary mr-1"><asp:Label ID="lblPersonRank" runat="server" /></span>
                                            <asp:Label ID="lblPersonName" runat="server" />
                                        </div>
                                        <div class="small text-muted mt-1">
                                            Official No: <strong><asp:Label ID="lblPersonOfficialNo" runat="server" /></strong> |
                                            NIC: <strong><asp:Label ID="lblPersonNIC" runat="server" /></strong>
                                        </div>
                                        <div class="small text-muted">
                                            Base: <strong><asp:Label ID="lblPersonBase" runat="server" /></strong>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </asp:Panel>

                    <!-- SELECT ITEM -->
                    <div class="card kit-card shadow-sm">
                        <div class="card-header py-2 px-3 d-flex align-items-center">
                            <span class="kit-step-pill">2</span>
                            <span class="kit-section-title">Select Affected Kit Item</span>
                        </div>
                        <div class="card-body kit-form p-3">
                            <div class="mb-3">
                                <label class="font-weight-bold small">Kit Item <span class="text-danger">*</span></label>
                                <div class="kit-combo">
                                    <input type="text" id="kitItemComboInput" class="form-control kit-combo-input" autocomplete="off"
                                        placeholder="-- Select or type Kit Item --" />
                                    <i class="fas fa-chevron-down kit-combo-arrow"></i>
                                    <div id="kitItemComboMenu" class="kit-combo-menu"></div>
                                </div>
                                <asp:DropDownList ID="ddlKitItem" runat="server" CssClass="d-none" AutoPostBack="true" OnSelectedIndexChanged="ddlKitItem_SelectedIndexChanged" />
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Size <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlItemSize" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlItemSize_SelectedIndexChanged" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Stock Condition <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlStockCondition" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlStockCondition_SelectedIndexChanged" />
                                </div>
                            </div>

                            <div class="kit-stock-hint mb-3">
                                <i class="fas fa-warehouse mr-1"></i>
                                Store Stock Balance: <strong><asp:Label ID="lblAvailableStock" runat="server" Text="0" /></strong>
                                <span class="ml-1">(<asp:Label ID="lblItemUom" runat="server" Text="Nos" />)</span>
                            </div>

                            <div class="mb-3 form-check">
                                <asp:CheckBox ID="chkDeductFromStore" runat="server" CssClass="form-check-input" Checked="true" />
                                <label class="form-check-label small font-weight-bold" for="<%= chkDeductFromStore.ClientID %>">
                                    Deduct quantity from Store Stock Balance (Write-Off)
                                </label>
                            </div>

                            <div class="row">
                                <div class="col-md-5 mb-3">
                                    <label class="font-weight-bold small">Quantity <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" TextMode="Number" step="1" min="1" Text="1" />
                                </div>
                                <div class="col-md-7 mb-3">
                                    <label class="font-weight-bold small">Damage / Loss Note</label>
                                    <asp:TextBox ID="txtLineRemarks" runat="server" CssClass="form-control" MaxLength="300" placeholder="Optional item note" />
                                </div>
                            </div>

                            <asp:Button ID="btnAddLine" runat="server" Text="+ Add Item to Report"
                                CssClass="btn btn-danger btn-block font-weight-bold w-100"
                                OnClick="btnAddLine_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <!-- RIGHT COLUMN: QUEUED ITEMS -->
                <div class="col-lg-7 mb-4">
                    <div class="card kit-card shadow-sm h-100 d-flex flex-column justify-content-between">
                        <div>
                            <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                                <span class="kit-section-title">
                                    <i class="fas fa-list-alt mr-2"></i>Loss / Damage Items Queued
                                </span>
                                <span class="kit-count-pill">
                                    <asp:Label ID="lblPendingCount" runat="server" Text="0 item(s)" />
                                </span>
                            </div>
                            <div class="card-body p-0">
                                <asp:Panel ID="pnlEmptyPending" runat="server" Visible="true" CssClass="p-4 text-center text-muted">
                                    <i class="fas fa-clipboard-list fa-2x mb-2 text-secondary"></i>
                                    <div class="font-weight-bold">No items added yet</div>
                                    <small>Fill in the report details and select affected kit items on the left.</small>
                                </asp:Panel>

                                <div class="table-responsive">
                                    <asp:GridView ID="gvPendingLines" runat="server" AutoGenerateColumns="false"
                                        CssClass="table table-bordered table-hover kit-table mb-0"
                                        OnRowCommand="gvPendingLines_RowCommand">
                                        <Columns>
                                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                                            <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                                            <asp:TemplateField HeaderText="Deduct Stock" ItemStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <%# Convert.ToBoolean(Eval("DeductFromStore")) ? "Yes" : "No" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="LineRemarks" HeaderText="Note" />
                                            <asp:TemplateField HeaderText="Remove" ItemStyle-Width="70px" ItemStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemove" runat="server" CommandName="RemoveLine"
                                                        CommandArgument='<%# Container.DataItemIndex %>'
                                                        CssClass="btn btn-sm btn-outline-danger py-0 px-2" CausesValidation="false">
                                                        <i class="fas fa-trash-alt"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="kit-summary-bar d-flex justify-content-between align-items-center flex-wrap">
                            <span class="text-muted small">Total Quantity: <strong><asp:Label ID="lblTotalQty" runat="server" Text="0" /></strong></span>
                            <div>
                                <asp:Button ID="btnClearLines" runat="server" Text="Clear List" CssClass="btn btn-outline-secondary font-weight-bold mr-2"
                                    OnClick="btnClearLines_Click" CausesValidation="false" />
                                <asp:Button ID="btnConfirmReport" runat="server" Text="Confirm &amp; Record Loss / Damage"
                                    CssClass="btn btn-danger font-weight-bold px-4"
                                    OnClick="btnConfirmReport_Click" CausesValidation="false"
                                    OnClientClick="return confirm('Record this Loss / Damage report? Any items marked Deduct Stock will be written off from Store Stock.');" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: LOSS & DAMAGE REGISTER -->
        <asp:Panel ID="pnlTabRegister" runat="server" Visible="false">
            <div class="card kit-card shadow-sm mb-3">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center flex-wrap">
                    <span class="kit-section-title"><i class="fas fa-clipboard-check mr-2"></i>Loss &amp; Damage Register</span>
                    <div class="d-flex align-items-center flex-wrap mt-2 mt-md-0">
                        <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control form-control-sm mr-2" Style="width:170px;">
                            <asp:ListItem Text="All Statuses" Value="" />
                            <asp:ListItem Text="Pending Survey" Value="Pending Survey" />
                            <asp:ListItem Text="Approved Write-Off" Value="Approved Write-Off" />
                            <asp:ListItem Text="Recovered" Value="Recovered" />
                            <asp:ListItem Text="Closed" Value="Closed" />
                            <asp:ListItem Text="Voided" Value="Voided" />
                        </asp:DropDownList>
                        <asp:TextBox ID="txtRegisterSearch" runat="server" CssClass="form-control form-control-sm mr-2"
                            placeholder="Report No, Name, Official No..." Style="width:220px;" />
                        <asp:Button ID="btnFilterRegister" runat="server" Text="Filter" CssClass="btn btn-sm btn-primary font-weight-bold"
                            OnClick="btnFilterRegister_Click" CausesValidation="false" />
                    </div>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvRegister" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-bordered table-hover kit-table mb-0"
                        EmptyDataText="No loss or damage records found."
                        OnRowCommand="gvRegister_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="ReportNo" HeaderText="Report No" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="IncidentDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="ReportScope" HeaderText="Scope" />
                            <asp:BoundField DataField="IncidentType" HeaderText="Type" />
                            <asp:BoundField DataField="RecoveryAction" HeaderText="Action" />
                            <asp:BoundField DataField="PersonnelDisplay" HeaderText="Personnel / Store" />
                            <asp:BoundField DataField="TotalQuantity" HeaderText="Total Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                            <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-Font-Bold="true" />
                            <asp:TemplateField HeaderText="Manage" ItemStyle-CssClass="text-center text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewDetails" CommandArgument='<%# Eval("LossDamageID") %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-primary py-0 px-2 mr-1" CausesValidation="false">View</asp:LinkButton>
                                    <asp:LinkButton ID="lnkApprove" runat="server" CommandName="ApproveWriteOff" CommandArgument='<%# Eval("LossDamageID") %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-success py-0 px-2 mr-1" CausesValidation="false">Write-Off</asp:LinkButton>
                                    <asp:LinkButton ID="lnkRecover" runat="server" CommandName="MarkRecovered" CommandArgument='<%# Eval("LossDamageID") %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-info py-0 px-2 mr-1" CausesValidation="false"
                                        Visible='<%# !string.Equals(Convert.ToString(Eval("Status")), "Voided", StringComparison.OrdinalIgnoreCase) %>'>Recovered</asp:LinkButton>
                                    <asp:LinkButton ID="lnkVoidLoss" runat="server" CommandName="VoidReport" CommandArgument='<%# Eval("LossDamageID") %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-danger py-0 px-2" CausesValidation="false"
                                        Visible='<%# CanVoidTransaction && !string.Equals(Convert.ToString(Eval("Status")), "Voided", StringComparison.OrdinalIgnoreCase) %>'
                                        OnClientClick="return confirm('Void this Loss/Damage report? Any deducted store stock will be restored.');">Void</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <asp:Panel ID="pnlDetailPanel" runat="server" Visible="false" CssClass="card kit-card shadow-sm">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="kit-section-title">
                        <i class="fas fa-list-ul mr-2"></i>Items in Report: <asp:Label ID="lblDetailReportNo" runat="server" />
                    </span>
                    <asp:Button ID="btnCloseDetail" runat="server" Text="Close" CssClass="btn btn-sm btn-outline-secondary"
                        OnClick="btnCloseDetail_Click" CausesValidation="false" />
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvDetailItems" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-bordered table-sm kit-table mb-0">
                        <Columns>
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                            <asp:BoundField DataField="UnitOfMeasure" HeaderText="UOM" />
                            <asp:BoundField DataField="LineRemarks" HeaderText="Remarks" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>
        </asp:Panel>

        <!-- TAB 3: MANAGE CATEGORIES -->
        <asp:Panel ID="pnlTabMaster" runat="server" Visible="false">
            <div class="card kit-card shadow-sm mb-3">
                <div class="card-body py-3 px-3">
                    <div class="small font-weight-bold text-uppercase text-muted mb-2">Select Loss / Damage Category List to Manage</div>
                    <asp:HiddenField ID="hdnMasterKind" runat="server" Value="INCIDENT_TYPE" />
                    <div class="kit-master-pills">
                        <asp:LinkButton ID="lnkSelectMasterIncidentType" runat="server" CssClass="kit-master-pill active" OnClick="MasterKind_Click" CommandArgument="INCIDENT_TYPE" CausesValidation="false">
                            <i class="fas fa-exclamation-circle mr-1"></i> Incident Types
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterRecoveryAction" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="RECOVERY_ACTION" CausesValidation="false">
                            <i class="fas fa-gavel mr-1"></i> Recovery / Disposal Actions
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-lg-4 mb-4">
                    <div class="card kit-card shadow-sm">
                        <div class="card-header py-2 px-3">
                            <span class="kit-section-title">
                                <i class="fas fa-edit mr-1"></i>
                                <asp:Label ID="lblMasterFormTitle" runat="server" Text="Add / Edit Incident Type" />
                            </span>
                        </div>
                        <div class="card-body kit-form p-3">
                            <asp:HiddenField ID="hdnEditMasterID" runat="server" Value="0" />
                            <div class="mb-3">
                                <label class="font-weight-bold small">Category Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtMasterName" runat="server" CssClass="form-control" MaxLength="80" placeholder="e.g. Loss, Damage, Recovery from Pay" />
                            </div>
                            <div class="mb-3">
                                <label class="font-weight-bold small">Sort Order</label>
                                <asp:TextBox ID="txtMasterSortOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10" />
                            </div>
                            <div class="mb-3">
                                <div class="kit-check-inline">
                                    <asp:CheckBox ID="chkMasterActive" runat="server" Checked="true" />
                                    <label class="mb-0" for="<%= chkMasterActive.ClientID %>">Active (Show in Dropdown)</label>
                                </div>
                            </div>
                            <div class="d-flex">
                                <asp:Button ID="btnSaveMaster" runat="server" Text="Save Category" CssClass="btn btn-success font-weight-bold mr-2 flex-fill" OnClick="btnSaveMaster_Click" CausesValidation="false" />
                                <asp:Button ID="btnCancelMasterEdit" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnCancelMasterEdit_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-lg-8 mb-4">
                    <div class="card kit-card shadow-sm">
                        <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                            <span class="kit-section-title">
                                <i class="fas fa-list mr-1"></i>
                                <asp:Label ID="lblMasterListTitle" runat="server" Text="Incident Types" />
                            </span>
                            <asp:Label ID="lblMasterCountPill" runat="server" CssClass="kit-count-pill" Text="0 entries" />
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvMasterList" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover kit-table mb-0" DataKeyNames="OptionID" OnRowCommand="gvMasterList_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="OptionName" HeaderText="Category Name" ItemStyle-Font-Bold="true" />
                                    <asp:BoundField DataField="SortOrder" HeaderText="Order" ItemStyle-CssClass="text-center" />
                                    <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEditMaster" runat="server" CommandName="EditMaster" CommandArgument='<%# Eval("OptionID") %>' CssClass="btn btn-xs btn-sm btn-outline-primary mr-1" CausesValidation="false">
                                                Edit
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnToggleMaster" runat="server" CommandName="ToggleMaster" CommandArgument='<%# Eval("OptionID") %>' CssClass="btn btn-xs btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnDeleteMaster" runat="server" CommandName="DeleteMaster" CommandArgument='<%# Eval("OptionID") %>' CssClass="btn btn-xs btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this category?');">
                                                Delete
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="p-4 text-center text-muted">No categories found.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script>
        (function () {
            var input = document.getElementById('<%= txtPersonSearch.ClientID %>');
            var dropdown = document.getElementById('hrSearchDropdown');
            if (input && dropdown) {
                var timer = null;
                function hideDropdown() { dropdown.style.display = 'none'; dropdown.innerHTML = ''; }
                function escapeHtml(str) {
                    return !str ? '' : String(str).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
                }
                input.addEventListener('input', function () {
                    var q = input.value.trim();
                    if (timer) clearTimeout(timer);
                    if (q.length < 2) { hideDropdown(); return; }
                    timer = setTimeout(function () {
                        fetch('Kit_HrSearch.ashx?q=' + encodeURIComponent(q))
                            .then(function (r) { return r.json(); })
                            .then(function (data) {
                                dropdown.innerHTML = '';
                                if (!data || !data.ok || !data.items || data.items.length === 0) {
                                    dropdown.innerHTML = '<div class="hr-result-item text-muted small">No matching personnel found.</div>';
                                    dropdown.style.display = 'block';
                                    return;
                                }
                                data.items.forEach(function (p) {
                                    var row = document.createElement('div');
                                    row.className = 'hr-result-item';
                                    row.innerHTML = '<div class="font-weight-bold text-dark small">' + escapeHtml((p.rankRate ? p.rankRate + ' ' : '') + (p.fullName || p.name)) + '</div>' +
                                        '<div class="text-muted" style="font-size:0.78rem;">Official No: ' + escapeHtml(p.officialNo || p.slcgNo || '-') + ' | Base: ' + escapeHtml(p.baseName || '-') + '</div>';
                                    row.addEventListener('mousedown', function (e) {
                                        e.preventDefault();
                                        document.getElementById('<%= hdnSelectedNIC.ClientID %>').value = p.nic || '';
                                        document.getElementById('<%= hdnSelectedOfficialNo.ClientID %>').value = p.officialNo || p.slcgNo || '';
                                        document.getElementById('<%= hdnSelectedRankRate.ClientID %>').value = p.rankRate || '';
                                        document.getElementById('<%= hdnSelectedName.ClientID %>').value = p.fullName || p.name || '';
                                        document.getElementById('<%= hdnSelectedBase.ClientID %>').value = p.baseName || '';
                                        hideDropdown();
                                        var btn = document.getElementById('<%= btnSelectPersonPostback.ClientID %>');
                                        if (btn) btn.click();
                                    });
                                    dropdown.appendChild(row);
                                });
                                dropdown.style.display = 'block';
                            }).catch(function () { });
                    }, 250);
                });
                input.addEventListener('keydown', function (e) {
                    if (e.key === 'Enter') {
                        e.preventDefault();
                        hideDropdown();
                        var btn = document.getElementById('<%= btnSearchPerson.ClientID %>');
                        if (btn) btn.click();
                    }
                });
                input.addEventListener('blur', function () { setTimeout(hideDropdown, 180); });
            }
        })();

        (function () {
            var comboInput = document.getElementById('kitItemComboInput');
            var menu = document.getElementById('kitItemComboMenu');
            var ddl = document.getElementById('<%= ddlKitItem.ClientID %>');
            if (!comboInput || !menu || !ddl) return;

            var items = [];
            for (var i = 0; i < ddl.options.length; i++) {
                if (ddl.options[i].value === '0') continue;
                items.push({ value: ddl.options[i].value, text: ddl.options[i].text });
            }

            function syncInputFromDdl() {
                comboInput.value = (ddl.value && ddl.value !== '0' && ddl.selectedIndex >= 0) ? ddl.options[ddl.selectedIndex].text : '';
            }

            function chooseItem(item) {
                comboInput.value = item.text;
                menu.style.display = 'none';
                if (ddl.value !== item.value) {
                    ddl.value = item.value;
                    if (typeof ddl.onchange === 'function') ddl.onchange();
                    else __doPostBack('<%= ddlKitItem.UniqueID %>', '');
                }
            }

            function renderMenu(filterText) {
                var term = (filterText || '').trim().toLowerCase();
                menu.innerHTML = '';
                var matches = items.filter(function (it) { return !term || it.text.toLowerCase().indexOf(term) !== -1; });
                if (matches.length === 0) {
                    menu.innerHTML = '<div class="kit-combo-option text-muted">No matching kit items</div>';
                    menu.style.display = 'block';
                    return;
                }
                matches.forEach(function (it) {
                    var div = document.createElement('div');
                    div.className = 'kit-combo-option' + (ddl.value === it.value ? ' active' : '');
                    div.textContent = it.text;
                    div.addEventListener('mousedown', function (e) { e.preventDefault(); chooseItem(it); });
                    menu.appendChild(div);
                });
                menu.style.display = 'block';
            }

            comboInput.addEventListener('focus', function () { comboInput.select(); renderMenu(''); });
            comboInput.addEventListener('input', function () { renderMenu(comboInput.value); });
            comboInput.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    var term = (comboInput.value || '').trim().toLowerCase();
                    var first = items.find(function (it) { return !term || it.text.toLowerCase().indexOf(term) !== -1; });
                    if (first) chooseItem(first);
                } else if (e.key === 'Escape') {
                    menu.style.display = 'none';
                    syncInputFromDdl();
                }
            });
            comboInput.addEventListener('blur', function () { setTimeout(function () { menu.style.display = 'none'; syncInputFromDdl(); }, 160); });
            syncInputFromDdl();
        })();
    </script>
</asp:Content>
