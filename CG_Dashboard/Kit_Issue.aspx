<%@ Page Title="Issue Kit Items - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Issue.aspx.cs" Inherits="CG_Dashboard.Kit_Issue" MaintainScrollPositionOnPostback="true" %>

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
            background: #edf6fb;
            border: 1px solid #bfdced;
            border-left: 4px solid #135a7c;
            border-radius: 8px;
            padding: 0.6rem 0.85rem;
            font-size: 0.86rem;
            color: #17364b;
        }
        .kit-summary-bar {
            background: #f8fbfe;
            border-top: 1px solid #d5e2ec;
            padding: 0.85rem 1.25rem;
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
            max-height: 320px;
            overflow-y: auto;
            display: none;
            margin-top: 4px;
        }
        .hr-result-item {
            padding: 0.6rem 0.85rem;
            border-bottom: 1px solid #eef3f8;
            cursor: pointer;
            transition: background-color 0.12s ease;
        }
        .hr-result-item:last-child {
            border-bottom: none;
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
            width: 128px;
            height: 152px;
            border-radius: 10px;
            border: 2px solid #c5d9e8;
            background: #ffffff;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(13, 59, 102, 0.12);
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .person-photo-frame img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        .person-detail-label {
            font-size: 0.74rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #5b738b;
            font-weight: 700;
            margin-bottom: 1px;
        }
        .person-detail-value {
            font-size: 0.94rem;
            font-weight: 600;
            color: #102a43;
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
            max-height: 260px;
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
        .kit-combo-option:last-child {
            border-bottom: none;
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
                    <i class="fas fa-user-check mr-2 text-warning"></i>Issue Kit Items
                </h3>
                <small class="text-muted">Search personnel from HRMS, verify details &amp; photograph, and issue uniform &amp; kit items from store stock</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Kit_Oncharge.aspx" class="btn btn-sm btn-outline-secondary font-weight-bold mr-2">
                    <i class="fas fa-truck-loading mr-1"></i> Oncharge Item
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
                <asp:LinkButton ID="lnkViewTabIssue" runat="server" CssClass="nav-link active" OnClick="lnkViewTabIssue_Click" CausesValidation="false">
                    <i class="fas fa-hand-holding mr-1"></i> Issue Kit Items
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkViewTabHistory" runat="server" CssClass="nav-link" OnClick="lnkViewTabHistory_Click" CausesValidation="false">
                    <i class="fas fa-history mr-1"></i> Issue History
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: ISSUE WORKFLOW -->
        <asp:Panel ID="pnlTabIssue" runat="server" Visible="true">
            <asp:HiddenField ID="hdnEntryToken" runat="server" />
            <asp:HiddenField ID="hdnSelectedNIC" runat="server" />
            <asp:HiddenField ID="hdnSelectedOfficialNo" runat="server" />
            <asp:HiddenField ID="hdnSelectedSlcgNo" runat="server" />
            <asp:HiddenField ID="hdnSelectedRankRate" runat="server" />
            <asp:HiddenField ID="hdnSelectedName" runat="server" />
            <asp:HiddenField ID="hdnSelectedBase" runat="server" />
            <asp:HiddenField ID="hdnSelectedStation" runat="server" />
            <asp:HiddenField ID="hdnSelectedBranch" runat="server" />
            <asp:HiddenField ID="hdnSelectedServiceType" runat="server" />
            <asp:HiddenField ID="hdnSelectedAvailability" runat="server" />
            <asp:Button ID="btnSelectPersonPostback" runat="server" Text="Select" OnClick="btnSelectPersonPostback_Click" CausesValidation="false" Style="display:none;" />

            <!-- STEP 1: SEARCH & SELECT PERSONNEL FROM HRMS -->
            <div class="card kit-card shadow-sm mb-3">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="kit-section-title">
                        <span class="kit-step-pill">1</span>Select Personnel from HRMS
                    </span>
                    <small class="text-muted">Search by Name, Official No, SLCG No, or NIC</small>
                </div>
                <div class="card-body kit-form p-3">
                    <div class="row align-items-end">
                        <div class="col-md-8 mb-2 mb-md-0">
                            <label class="font-weight-bold small">Search Personnel (Name / Official No / SLCG No / NIC)</label>
                            <asp:Panel runat="server" DefaultButton="btnSearchPerson" CssClass="hr-search-wrap">
                                <div class="input-group">
                                    <asp:TextBox ID="txtPersonSearch" runat="server" CssClass="form-control" autocomplete="off"
                                        placeholder="Type at least 2 characters (e.g. NXS 1234, 882403211V, Perera)..." />
                                    <div class="input-group-append">
                                        <asp:Button ID="btnSearchPerson" runat="server" Text="Search HRMS" CssClass="btn btn-primary font-weight-bold"
                                            OnClick="btnSearchPerson_Click" CausesValidation="false" />
                                    </div>
                                </div>
                                <div id="hrSearchDropdown" class="hr-results-dropdown"></div>
                            </asp:Panel>
                        </div>
                        <div class="col-md-4 text-md-right">
                            <asp:Button ID="btnClearPerson" runat="server" Text="Clear Selection" CssClass="btn btn-outline-secondary font-weight-bold"
                                OnClick="btnClearPerson_Click" CausesValidation="false" Visible="false" />
                        </div>
                    </div>

                    <!-- Server-side fallback search results if user clicks Search HRMS -->
                    <asp:Panel ID="pnlServerSearchResults" runat="server" Visible="false" CssClass="mt-3">
                        <div class="small font-weight-bold text-primary mb-2">Matching Personnel Records (Click Select):</div>
                        <div class="table-responsive">
                            <asp:GridView ID="gvPersonSearchResults" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                                OnRowCommand="gvPersonSearchResults_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="OfficialNo" HeaderText="Official No" />
                                    <asp:BoundField DataField="SlcgNo" HeaderText="SLCG No" />
                                    <asp:BoundField DataField="RankRate" HeaderText="Rank / Rate" />
                                    <asp:BoundField DataField="FullName" HeaderText="Name" />
                                    <asp:BoundField DataField="NIC" HeaderText="NIC" />
                                    <asp:BoundField DataField="BaseName" HeaderText="Base" />
                                    <asp:BoundField DataField="Station" HeaderText="Station" />
                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="90px" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkPickPerson" runat="server" CommandName="PickPerson"
                                                CommandArgument='<%# Eval("NIC") + "|" + Eval("OfficialNo") + "|" + Eval("SlcgNo") + "|" + Eval("RankRate") + "|" + Eval("FullName") + "|" + Eval("BaseName") + "|" + Eval("Station") + "|" + Eval("Branch") + "|" + Eval("ServiceType") + "|" + Eval("Availability") %>'
                                                CssClass="btn btn-sm btn-primary font-weight-bold py-0 px-2" CausesValidation="false">
                                                Select
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <!-- SELECTED PERSONNEL DETAILS + PHOTOGRAPH -->
                    <asp:Panel ID="pnlSelectedPerson" runat="server" Visible="false" CssClass="person-profile-card p-3 mt-3">
                        <div class="row align-items-center">
                            <div class="col-auto mb-3 mb-md-0">
                                <div class="person-photo-frame">
                                    <asp:Image ID="imgPersonPhoto" runat="server" AlternateText="Personnel Photograph" />
                                </div>
                            </div>
                            <div class="col">
                                <div class="d-flex justify-content-between align-items-start flex-wrap mb-2 pb-2 border-bottom">
                                    <div>
                                        <span class="badge badge-primary mr-2"><asp:Label ID="lblPersonRank" runat="server" /></span>
                                        <h5 class="d-inline font-weight-bold text-dark mb-0"><asp:Label ID="lblPersonName" runat="server" /></h5>
                                    </div>
                                    <span class="badge badge-success px-2 py-1">
                                        <i class="fas fa-check-circle mr-1"></i> Selected for Kit Issue
                                    </span>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6 col-md-3 mb-2">
                                        <div class="person-detail-label">Official No (Navy)</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonOfficialNo" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3 mb-2">
                                        <div class="person-detail-label">SLCG No</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonSlcgNo" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3 mb-2">
                                        <div class="person-detail-label">NIC Number</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonNIC" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3 mb-2">
                                        <div class="person-detail-label">Base</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonBase" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3 mb-2 mb-md-0">
                                        <div class="person-detail-label">Station</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonStation" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3 mb-2 mb-md-0">
                                        <div class="person-detail-label">Branch</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonBranch" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3 mb-2 mb-md-0">
                                        <div class="person-detail-label">Service Type</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonServiceType" runat="server" /></div>
                                    </div>
                                    <div class="col-sm-6 col-md-3">
                                        <div class="person-detail-label">Availability</div>
                                        <div class="person-detail-value"><asp:Label ID="lblPersonAvailability" runat="server" /></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <!-- STEP 2 & 3: PROMPT TO ISSUE KIT ITEMS (SHOWN WHEN PERSONNEL IS SELECTED) -->
            <asp:Panel ID="pnlIssuePrompt" runat="server" Visible="false">
                <div class="row">
                    <!-- LEFT COLUMN: ISSUE VOUCHER HEADER + ADD ITEM -->
                    <div class="col-lg-5 mb-4">
                        <div class="card kit-card shadow-sm mb-3">
                            <div class="card-header py-2 px-3 d-flex align-items-center">
                                <span class="kit-step-pill">2</span>
                                <span class="kit-section-title">Issue Voucher / KIN Details</span>
                            </div>
                            <div class="card-body kit-form p-3">
                                <div class="row">
                                    <div class="col-md-6 mb-3">
                                        <label class="font-weight-bold small">Issue Voucher / KIN No <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtVoucherNo" runat="server" CssClass="form-control" MaxLength="60" />
                                    </div>
                                    <div class="col-md-6 mb-3">
                                        <label class="font-weight-bold small">Issue Date <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                    <div class="col-md-6 mb-3">
                                        <label class="font-weight-bold small">Issue Type <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlIssueType" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="Initial Issue" Value="Initial Issue" />
                                            <asp:ListItem Text="Periodic Replacement" Value="Periodic Replacement" />
                                            <asp:ListItem Text="On Condemnation" Value="On Condemnation" />
                                            <asp:ListItem Text="Promotion / Advancement" Value="Promotion / Advancement" />
                                            <asp:ListItem Text="Special / Other" Value="Special / Other" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-6 mb-3">
                                        <label class="font-weight-bold small">Issuing Store / Location <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtStoreLocation" runat="server" CssClass="form-control" MaxLength="150" />
                                    </div>
                                    <div class="col-md-6 mb-2">
                                        <label class="font-weight-bold small">Authority / Signal Ref</label>
                                        <asp:TextBox ID="txtAuthorityRef" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. SLCGO 202 / Signal Ref" />
                                    </div>
                                    <div class="col-md-6 mb-2">
                                        <label class="font-weight-bold small">Remarks</label>
                                        <asp:TextBox ID="txtHeaderRemarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="Optional issue notes" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="card kit-card shadow-sm">
                            <div class="card-header py-2 px-3 d-flex align-items-center">
                                <span class="kit-step-pill">3</span>
                                <span class="kit-section-title">Select Kit Item to Issue</span>
                            </div>
                            <div class="card-body kit-form p-3">
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Kit Category</label>
                                    <asp:DropDownList ID="ddlKitCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlKitCategory_SelectedIndexChanged" />
                                </div>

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
                                        <label class="font-weight-bold small">Issue Batch / Stock Condition <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlStockCondition" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlStockCondition_SelectedIndexChanged" />
                                    </div>
                                </div>

                                <div class="kit-stock-hint mb-3">
                                    <div>
                                        <i class="fas fa-warehouse mr-1 text-primary"></i>
                                        Selected Batch Available Stock: <strong><asp:Label ID="lblAvailableStock" runat="server" Text="0" /></strong>
                                        <span class="text-muted ml-1">(<asp:Label ID="lblItemUom" runat="server" Text="Nos" />)</span>
                                    </div>
                                    <asp:Label ID="lblBatchBreakdown" runat="server" CssClass="d-block mt-1 small text-dark" />
                                </div>

                                <div class="row">
                                    <div class="col-md-5 mb-3">
                                        <label class="font-weight-bold small">Issue Quantity <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" TextMode="Number" step="1" min="1" Text="1" />
                                    </div>
                                    <div class="col-md-7 mb-3">
                                        <label class="font-weight-bold small">Line Remarks</label>
                                        <asp:TextBox ID="txtLineRemarks" runat="server" CssClass="form-control" MaxLength="300" placeholder="Optional item note" />
                                    </div>
                                </div>

                                <asp:Button ID="btnAddLine" runat="server" Text="+ Add Item to Issue List"
                                    CssClass="btn btn-primary btn-block font-weight-bold w-100"
                                    OnClick="btnAddLine_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>

                    <!-- RIGHT COLUMN: PENDING ISSUE ITEMS + CONFIRM -->
                    <div class="col-lg-7 mb-4">
                        <div class="card kit-card shadow-sm h-100 d-flex flex-column justify-content-between">
                            <div>
                                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                                    <span class="kit-section-title">
                                        <i class="fas fa-clipboard-list mr-2"></i>Items Queued for Issue
                                    </span>
                                    <span class="kit-count-pill">
                                        <asp:Label ID="lblPendingCount" runat="server" Text="0 item(s)" />
                                    </span>
                                </div>
                                <div class="card-body p-0">
                                    <asp:Panel ID="pnlEmptyPending" runat="server" Visible="true" CssClass="p-4 text-center text-muted">
                                        <i class="fas fa-box-open fa-2x mb-2 text-secondary"></i>
                                        <div class="font-weight-bold">No kit items added yet</div>
                                        <small>Select a kit item, size, condition, and quantity on the left, then click <strong>Add Item to Issue List</strong>.</small>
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
                                                <asp:BoundField DataField="UnitOfMeasure" HeaderText="UOM" />
                                                <asp:BoundField DataField="LineRemarks" HeaderText="Remarks" />
                                                <asp:TemplateField HeaderText="Remove" ItemStyle-Width="75px" ItemStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkRemoveLine" runat="server" CommandName="RemoveLine"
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
                                <div class="mb-2 mb-md-0">
                                    <span class="text-muted small mr-3">Total Quantity: <strong><asp:Label ID="lblTotalQty" runat="server" Text="0" /></strong></span>
                                </div>
                                <div>
                                    <asp:Button ID="btnClearLines" runat="server" Text="Clear List" CssClass="btn btn-outline-secondary font-weight-bold mr-2"
                                        OnClick="btnClearLines_Click" CausesValidation="false" />
                                    <asp:Button ID="btnConfirmIssue" runat="server" Text="Confirm & Issue Kit Items"
                                        CssClass="btn btn-success font-weight-bold px-4"
                                        OnClick="btnConfirmIssue_Click" CausesValidation="false"
                                        OnClientClick="return confirm('Confirm issuing these kit items to the selected personnel? Stock balances will be deducted.');" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>

        <!-- TAB 2: ISSUE HISTORY -->
        <asp:Panel ID="pnlTabHistory" runat="server" Visible="false">
            <div class="card kit-card shadow-sm mb-3">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center flex-wrap">
                    <span class="kit-section-title"><i class="fas fa-history mr-2"></i>Recent Kit Issue Vouchers</span>
                    <div class="d-flex align-items-center mt-2 mt-md-0">
                        <asp:TextBox ID="txtHistorySearch" runat="server" CssClass="form-control form-control-sm mr-2"
                            placeholder="Filter by Voucher, Name, Official No, NIC..." Style="min-width: 260px;" />
                        <asp:Button ID="btnFilterHistory" runat="server" Text="Filter" CssClass="btn btn-sm btn-primary font-weight-bold"
                            OnClick="btnFilterHistory_Click" CausesValidation="false" />
                    </div>
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <asp:GridView ID="gvIssueHistory" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-bordered table-hover kit-table mb-0"
                            EmptyDataText="No kit issue records found."
                            OnRowCommand="gvIssueHistory_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="IssueVoucherNo" HeaderText="Voucher / KIN No" />
                                <asp:BoundField DataField="IssueDate" HeaderText="Issue Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="IssueType" HeaderText="Issue Type" />
                                <asp:BoundField DataField="RecipientOfficialNo" HeaderText="Official No" />
                                <asp:BoundField DataField="RecipientRankRate" HeaderText="Rank / Rate" />
                                <asp:BoundField DataField="RecipientName" HeaderText="Personnel Name" />
                                <asp:BoundField DataField="RecipientBase" HeaderText="Base" />
                                <asp:BoundField DataField="StoreLocation" HeaderText="Store" />
                                <asp:BoundField DataField="TotalLines" HeaderText="Lines" ItemStyle-CssClass="text-center" />
                                <asp:BoundField DataField="TotalQuantity" HeaderText="Total Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                                <asp:BoundField DataField="CreatedBy" HeaderText="Issued By" />
                                <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# string.Equals(Convert.ToString(Eval("Status")), "Voided", StringComparison.OrdinalIgnoreCase) ? "badge badge-danger" : "badge badge-success" %>'>
                                            <%# Eval("Status") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-Width="145px" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkViewIssue" runat="server" CommandName="ViewIssueDetails"
                                            CommandArgument='<%# Eval("IssueID") %>'
                                            CssClass="btn btn-sm btn-outline-primary py-0 px-2 font-weight-bold mr-1" CausesValidation="false">
                                            View
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkVoidIssue" runat="server" CommandName="VoidIssue"
                                            CommandArgument='<%# Eval("IssueID") %>'
                                            CssClass="btn btn-sm btn-outline-danger py-0 px-2 font-weight-bold" CausesValidation="false"
                                            Visible='<%# CanVoidTransaction && !string.Equals(Convert.ToString(Eval("Status")), "Voided", StringComparison.OrdinalIgnoreCase) %>'
                                            OnClientClick="return confirm('Void this issue voucher? Issued quantities will be restored to Store Stock.');">
                                            Void
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlIssueDetailModal" runat="server" Visible="false" CssClass="card kit-card shadow-sm">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="kit-section-title">
                        <i class="fas fa-list-ul mr-2"></i>Issued Items for Voucher: <asp:Label ID="lblDetailVoucherNo" runat="server" />
                    </span>
                    <asp:Button ID="btnCloseIssueDetail" runat="server" Text="Close" CssClass="btn btn-sm btn-outline-secondary"
                        OnClick="btnCloseIssueDetail_Click" CausesValidation="false" />
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <asp:GridView ID="gvIssueDetailItems" runat="server" AutoGenerateColumns="false"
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
                </div>
            </asp:Panel>
        </asp:Panel>
    </div>

    <script>
        (function () {
            var input = document.getElementById('<%= txtPersonSearch.ClientID %>');
            var dropdown = document.getElementById('hrSearchDropdown');
            if (!input || !dropdown) return;

            var timer = null;
            var currentAbort = null;

            function hideDropdown() {
                dropdown.style.display = 'none';
                dropdown.innerHTML = '';
            }

            function escapeHtml(str) {
                if (!str) return '';
                return String(str)
                    .replace(/&/g, '&amp;')
                    .replace(/</g, '&lt;')
                    .replace(/>/g, '&gt;')
                    .replace(/"/g, '&quot;');
            }

            function selectPerson(p) {
                document.getElementById('<%= hdnSelectedNIC.ClientID %>').value = p.nic || '';
                document.getElementById('<%= hdnSelectedOfficialNo.ClientID %>').value = p.officialNo || '';
                document.getElementById('<%= hdnSelectedSlcgNo.ClientID %>').value = p.slcgNo || '';
                document.getElementById('<%= hdnSelectedRankRate.ClientID %>').value = p.rankRate || '';
                document.getElementById('<%= hdnSelectedName.ClientID %>').value = p.fullName || p.name || '';
                document.getElementById('<%= hdnSelectedBase.ClientID %>').value = p.baseName || '';
                document.getElementById('<%= hdnSelectedStation.ClientID %>').value = p.station || '';
                document.getElementById('<%= hdnSelectedBranch.ClientID %>').value = p.branch || '';
                document.getElementById('<%= hdnSelectedServiceType.ClientID %>').value = p.serviceType || '';
                document.getElementById('<%= hdnSelectedAvailability.ClientID %>').value = p.availability || '';

                hideDropdown();
                var btn = document.getElementById('<%= btnSelectPersonPostback.ClientID %>');
                if (btn) btn.click();
            }

            function renderResults(items) {
                dropdown.innerHTML = '';
                if (!items || items.length === 0) {
                    dropdown.innerHTML = '<div class="hr-result-item text-muted small">No matching personnel found in HRMS.</div>';
                    dropdown.style.display = 'block';
                    return;
                }

                items.forEach(function (p) {
                    var row = document.createElement('div');
                    row.className = 'hr-result-item';
                    var offText = p.officialNo ? p.officialNo : (p.slcgNo || '-');
                    var title = (p.rankRate ? p.rankRate + ' ' : '') + (p.fullName || p.name || '');
                    var sub = 'Official No: ' + offText +
                              (p.nic ? ' | NIC: ' + p.nic : '') +
                              (p.baseName ? ' | Base: ' + p.baseName : '') +
                              (p.station ? ' | Station: ' + p.station : '');
                    row.innerHTML = '<div class="font-weight-bold text-dark small">' + escapeHtml(title) + '</div>' +
                                    '<div class="text-muted" style="font-size:0.78rem;">' + escapeHtml(sub) + '</div>';
                    row.addEventListener('mousedown', function (e) {
                        e.preventDefault();
                        selectPerson(p);
                    });
                    dropdown.appendChild(row);
                });
                dropdown.style.display = 'block';
            }

            input.addEventListener('input', function () {
                var q = input.value.trim();
                if (timer) clearTimeout(timer);
                if (q.length < 2) {
                    hideDropdown();
                    return;
                }
                timer = setTimeout(function () {
                    if (currentAbort && currentAbort.abort) currentAbort.abort();
                    currentAbort = typeof AbortController !== 'undefined' ? new AbortController() : null;
                    var opts = currentAbort ? { signal: currentAbort.signal } : {};
                    fetch('Kit_HrSearch.ashx?q=' + encodeURIComponent(q), opts)
                        .then(function (r) { return r.json(); })
                        .then(function (data) {
                            if (data && data.ok) {
                                renderResults(data.items || []);
                            } else if (data && data.error) {
                                dropdown.innerHTML = '<div class="hr-result-item text-danger small">' + escapeHtml(data.error) + '</div>';
                                dropdown.style.display = 'block';
                            }
                        })
                        .catch(function () { });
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

            input.addEventListener('blur', function () {
                setTimeout(hideDropdown, 180);
            });
        })();

        (function () {
            var comboInput = document.getElementById('kitItemComboInput');
            var menu = document.getElementById('kitItemComboMenu');
            var ddl = document.getElementById('<%= ddlKitItem.ClientID %>');
            if (!comboInput || !menu || !ddl) return;

            var items = [];
            for (var i = 0; i < ddl.options.length; i++) {
                if (ddl.options[i].value === '0') continue;
                items.push({
                    value: ddl.options[i].value,
                    text: ddl.options[i].text
                });
            }

            function syncInputFromDdl() {
                if (ddl.value && ddl.value !== '0' && ddl.selectedIndex >= 0) {
                    comboInput.value = ddl.options[ddl.selectedIndex].text;
                } else {
                    comboInput.value = '';
                }
            }

            function chooseItem(item) {
                comboInput.value = item.text;
                menu.style.display = 'none';
                if (ddl.value !== item.value) {
                    ddl.value = item.value;
                    if (typeof ddl.onchange === 'function') {
                        ddl.onchange();
                    } else {
                        __doPostBack('<%= ddlKitItem.UniqueID %>', '');
                    }
                }
            }

            function renderMenu(filterText) {
                var term = (filterText || '').trim().toLowerCase();
                menu.innerHTML = '';
                var matches = items.filter(function (it) {
                    return !term || it.text.toLowerCase().indexOf(term) !== -1;
                });

                if (matches.length === 0) {
                    menu.innerHTML = '<div class="kit-combo-option text-muted">No matching kit items</div>';
                    menu.style.display = 'block';
                    return;
                }

                matches.forEach(function (it) {
                    var div = document.createElement('div');
                    div.className = 'kit-combo-option' + (ddl.value === it.value ? ' active' : '');
                    div.textContent = it.text;
                    div.addEventListener('mousedown', function (e) {
                        e.preventDefault();
                        chooseItem(it);
                    });
                    menu.appendChild(div);
                });
                menu.style.display = 'block';
            }

            comboInput.addEventListener('focus', function () {
                comboInput.select();
                renderMenu('');
            });

            comboInput.addEventListener('input', function () {
                renderMenu(comboInput.value);
            });

            comboInput.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    var term = (comboInput.value || '').trim().toLowerCase();
                    var first = items.find(function (it) {
                        return !term || it.text.toLowerCase().indexOf(term) !== -1;
                    });
                    if (first) chooseItem(first);
                } else if (e.key === 'Escape') {
                    menu.style.display = 'none';
                    syncInputFromDdl();
                }
            });

            comboInput.addEventListener('blur', function () {
                setTimeout(function () {
                    menu.style.display = 'none';
                    syncInputFromDdl();
                }, 160);
            });

            syncInputFromDdl();
        })();
    </script>
</asp:Content>
