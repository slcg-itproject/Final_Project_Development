<%@ Page Title="Asset Management Registry" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Asset_Management_Registry.aspx.cs" Inherits="CG_Dashboard.Asset_Management_Registry" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .am-shell {
            max-width: 1320px;
            margin: 0 auto;
            padding: 0.9rem 1.25rem 1.5rem;
        }
        .am-form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 0.6rem 0.75rem;
        }
        .am-form-grid .am-span-2 {
            grid-column: span 2;
        }
        .am-register-wide .am-form-grid {
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 0.75rem 1rem;
        }
        .am-register-wide .am-form-grid .am-span-2 {
            grid-column: span 1;
        }
        @media (max-width: 767.98px) {
            .am-form-grid,
            .am-register-wide .am-form-grid {
                grid-template-columns: 1fr;
            }
            .am-form-grid .am-span-2 {
                grid-column: span 1;
            }
        }
        .am-card {
            background: #ffffff;
            border: 1px solid #dbe5ee;
            border-radius: 14px;
            box-shadow: 0 6px 20px rgba(15, 49, 73, 0.06);
            overflow: hidden;
        }
        .am-card-header {
            padding: 0.95rem 1.35rem;
            border-bottom: 1px solid #e8eff5;
            background: #f8fbfd;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 0.75rem;
        }
        .am-card-title {
            font-size: 1.05rem;
            font-weight: 700;
            color: #10324d;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 0.55rem;
        }
        .am-tabs .nav-link {
            font-weight: 600;
            color: #3a4f66;
            background: #eef3f8;
            border: 1px solid #d5e2ec;
            border-radius: 8px 8px 0 0;
            padding: 0.6rem 1.2rem;
            margin-right: 6px;
        }
        .am-tabs .nav-link.active {
            background-color: #0f5275 !important;
            color: #ffffff !important;
            border-color: #0f5275 !important;
        }
        .am-form .form-control {
            width: 100% !important;
            border-radius: 8px;
            border: 1px solid #cbd8e4;
            min-height: 38px;
            font-size: 0.9rem;
        }
        .am-form .input-group {
            display: flex;
            flex-wrap: nowrap;
            align-items: stretch;
            width: 100%;
        }
        .am-form .input-group > .form-control {
            width: auto !important;
            flex: 1 1 auto;
            min-width: 0;
            border-top-left-radius: 0;
            border-bottom-left-radius: 0;
        }
        .am-form .input-group-prepend {
            display: flex;
            flex: 0 0 auto;
        }
        .am-form .input-group-text {
            border-radius: 8px 0 0 8px;
            border: 1px solid #cbd8e4;
            border-right: 0;
            min-height: 38px;
            display: flex;
            align-items: center;
            white-space: nowrap;
        }
        .am-table th {
            background: #f4f8fb;
            color: #1a3b56;
            font-weight: 700;
            font-size: 0.78rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            border-top: none;
            border-bottom: 1px solid #dbe5ee;
            padding: 0.75rem 0.85rem;
            white-space: nowrap;
        }
        .am-table td {
            vertical-align: middle;
            padding: 0.75rem 0.85rem;
            font-size: 0.89rem;
        }
        .am-sticky-actions {
            position: sticky;
            right: 0;
            background: #ffffff;
            box-shadow: -4px 0 8px rgba(15, 49, 73, 0.06);
            z-index: 2;
        }
        th.am-sticky-actions {
            background: #f4f8fb !important;
            z-index: 3;
        }
        .am-kpi {
            background: #ffffff;
            border: 1px solid #dbe5ee;
            border-left: 4px solid #0f5275;
            border-radius: 12px;
            padding: 0.9rem 1.1rem;
            box-shadow: 0 4px 14px rgba(15, 49, 73, 0.04);
            transition: transform 0.15s ease, box-shadow 0.15s ease, background-color 0.15s ease;
        }
        .am-kpi-link {
            display: block;
            text-decoration: none !important;
            color: inherit !important;
            cursor: pointer;
        }
        .am-kpi-link:hover .am-kpi {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(15, 49, 73, 0.1);
            background-color: #f8fbff;
        }
        .am-kpi-label {
            font-size: 0.75rem;
            font-weight: 700;
            text-transform: uppercase;
            color: #64748b;
            letter-spacing: 0.04em;
        }
        .am-kpi-val {
            font-size: 1.35rem;
            font-weight: 700;
            color: #0f293d;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="am-shell">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 pb-3 border-bottom">
            <div class="mb-2 mb-md-0">
                <h3 class="font-weight-bold mb-1" style="color: #0f3c58;">
                    <i class="fas fa-boxes text-primary mr-2"></i>Asset Management Registry
                </h3>
                <p class="text-muted mb-0 small">Departmental asset register with department-scoped Add/Edit/Delete and Director Total View.</p>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Asset_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold shadow-sm mr-2">
                    <i class="fas fa-th-large mr-1"></i> Asset Hub
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.84rem;">
                    <i class="fas fa-user-shield text-primary mr-1"></i> <asp:Label ID="lblAccessScopeBadge" runat="server" Text="Department Access"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblAlert" runat="server"></asp:Label>
        </asp:Panel>

        <asp:Panel ID="pnlNoDepartmentAccess" runat="server" Visible="false" CssClass="alert alert-warning shadow-sm mb-4">
            <i class="fas fa-lock mr-1"></i> You do not have any department access or Total View assigned in the Asset Management Registry. Please contact a System Administrator.
        </asp:Panel>

        <asp:Panel ID="pnlRegistryShell" runat="server" Visible="true">
            <!-- TABS -->
            <ul class="nav nav-tabs am-tabs mb-3">
                <li class="nav-item" id="liTabAssets" runat="server">
                    <asp:LinkButton ID="lnkTabAssets" runat="server" CssClass="nav-link active" OnClick="lnkTabAssets_Click" CausesValidation="false">
                        <i class="fas fa-clipboard-list mr-1"></i> <asp:Label ID="lblTabAssetsTitle" runat="server" Text="Asset Register" />
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabRepairHistory" runat="server" visible="false">
                    <asp:LinkButton ID="lnkTabRepairHistory" runat="server" CssClass="nav-link" OnClick="lnkTabRepairHistory_Click" CausesValidation="false">
                        <i class="fas fa-history mr-1"></i> Repair History
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabAgeAnalysis" runat="server" visible="false">
                    <asp:LinkButton ID="lnkTabAgeAnalysis" runat="server" CssClass="nav-link" OnClick="lnkTabAgeAnalysis_Click" CausesValidation="false">
                        <i class="fas fa-hourglass-half mr-1"></i> Item Age Analysis
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabCharts" runat="server" visible="false">
                    <asp:LinkButton ID="lnkTabCharts" runat="server" CssClass="nav-link" OnClick="lnkTabCharts_Click" CausesValidation="false">
                        <i class="fas fa-chart-bar mr-1"></i> Graphs / Charts
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabBaseShip" runat="server">
                    <asp:LinkButton ID="lnkTabBaseShip" runat="server" CssClass="nav-link" OnClick="lnkTabBaseShip_Click" CausesValidation="false">
                        <i class="fas fa-anchor mr-1"></i> Add Item for Base / Ship
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabRepairs" runat="server">
                    <asp:LinkButton ID="lnkTabRepairs" runat="server" CssClass="nav-link" OnClick="lnkTabRepairs_Click" CausesValidation="false">
                        <i class="fas fa-tools mr-1"></i> Repairs Management
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabG47" runat="server" visible="false">
                    <asp:LinkButton ID="lnkTabG47" runat="server" CssClass="nav-link" OnClick="lnkTabG47_Click" CausesValidation="false">
                        <i class="fas fa-exclamation-triangle mr-1"></i> G47 Action (Write-Off)
                    </asp:LinkButton>
                </li>
                <li class="nav-item" id="liTabAdmin" runat="server" visible="false">
                    <asp:LinkButton ID="lnkTabAdmin" runat="server" CssClass="nav-link" OnClick="lnkTabAdmin_Click" CausesValidation="false">
                        <i class="fas fa-users-cog mr-1"></i> Departments, Categories, Lookups &amp; User Access (Admin)
                    </asp:LinkButton>
                </li>
            </ul>

            <!-- TAB 1: ASSET REGISTER -->
            <asp:Panel ID="pnlTabAssets" runat="server" Visible="true">
                <!-- POST-SAVE LOCATION ALLOCATION PROMPT -->
                <asp:Panel ID="pnlPostSaveAllocate" runat="server" Visible="false" CssClass="am-card mb-3" style="border-left: 4px solid #0284c7; background: #f0f9ff;">
                    <div class="p-3">
                        <asp:HiddenField ID="hdnPostSaveAssetId" runat="server" Value="0" />
                        <div class="d-flex justify-content-between align-items-center flex-wrap" style="gap: 0.75rem;">
                            <div>
                                <div class="font-weight-bold text-dark">
                                    <i class="fas fa-anchor text-info mr-1"></i>
                                    Do you want to allocate a location (Base / Ship) for <asp:Label ID="lblPostSaveAllocAsset" runat="server" CssClass="text-primary" />?
                                </div>
                                <div class="small text-muted">Choose Yes to select an available Base / Ship, or No to set as Not Allocated.</div>
                            </div>
                            <div class="d-flex" style="gap: 0.5rem;" id="divPostSaveChoiceBtns" runat="server">
                                <asp:Button ID="btnPostSaveAllocYes" runat="server" Text="Yes, Allocate Location" CssClass="btn btn-sm btn-primary font-weight-bold" OnClick="btnPostSaveAllocYes_Click" CausesValidation="false" />
                                <asp:Button ID="btnPostSaveAllocNo" runat="server" Text="No (Not Allocated)" CssClass="btn btn-sm btn-outline-secondary font-weight-bold" OnClick="btnPostSaveAllocNo_Click" CausesValidation="false" />
                            </div>
                        </div>
                        <div id="divPostSaveBaseSelect" runat="server" visible="false" class="mt-3 pt-2 border-top am-form">
                            <div class="row align-items-end">
                                <div class="col-md-4 mb-2 mb-md-0">
                                    <label class="font-weight-bold small mb-1">Available Bases &amp; Ships <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlPostSaveBaseShip" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPostSaveBaseShip_SelectedIndexChanged" />
                                </div>
                                <div class="col-md-4 mb-2 mb-md-0">
                                    <label class="font-weight-bold small mb-1">Department under Base / Ship</label>
                                    <asp:DropDownList ID="ddlPostSaveDept" runat="server" CssClass="form-control" />
                                </div>
                                <div class="col-md-4 d-flex" style="gap: 0.5rem;">
                                    <asp:Button ID="btnConfirmPostSaveAlloc" runat="server" Text="Allocate Location" CssClass="btn btn-success font-weight-bold" OnClick="btnConfirmPostSaveAlloc_Click" CausesValidation="false" />
                                    <asp:Button ID="btnCancelPostSaveAlloc" runat="server" Text="Set Not Allocated" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnPostSaveAllocNo_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- DECISION SUPPORT DASHBOARD -->
                <asp:Panel ID="pnlDecisionDashboard" runat="server" Visible="true">
                <asp:HiddenField ID="hdnKpiFilter" runat="server" Value="" />
                <div class="row mb-3">
                    <div class="col-md-3 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkKpiTotal" runat="server" CssClass="am-kpi-link" CommandArgument="" OnClick="lnkKpiFilter_Click" CausesValidation="false">
                            <div class="am-kpi">
                                <div class="am-kpi-label">Total Assets (In Scope)</div>
                                <div class="am-kpi-val"><asp:Label ID="lblDashTotalAssets" runat="server" Text="0" /></div>
                                <div class="small text-muted"><asp:Label ID="lblDashPurchaseBreakdown" runat="server" Text="0 Direct • 0 Donation" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-md-3 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkKpiWarranty" runat="server" CssClass="am-kpi-link" CommandArgument="WARRANTY" OnClick="lnkKpiFilter_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #16a34a;">
                                <div class="am-kpi-label">Under Active Warranty</div>
                                <div class="am-kpi-val text-success"><asp:Label ID="lblDashUnderWarranty" runat="server" Text="0" /></div>
                                <div class="small text-muted"><asp:Label ID="lblDashExpiredWarranty" runat="server" Text="0 expired" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-md-3 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkKpiOver5" runat="server" CssClass="am-kpi-link" CommandArgument="OVER5" OnClick="lnkKpiFilter_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #dc2626;">
                                <div class="am-kpi-label">Over 5 Years Old</div>
                                <div class="am-kpi-val text-danger"><asp:Label ID="lblDashOver5Years" runat="server" Text="0" /></div>
                                <div class="small text-muted">Replacement / lifecycle review</div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-md-3 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkKpiWithin5" runat="server" CssClass="am-kpi-link" CommandArgument="WITHIN5" OnClick="lnkKpiFilter_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #0284c7;">
                                <div class="am-kpi-label">Within 5 Years</div>
                                <div class="am-kpi-val text-info"><asp:Label ID="lblDashWithin5Years" runat="server" Text="0" /></div>
                                <div class="small text-muted"><asp:Label ID="lblDashUnknownAge" runat="server" Text="0 no purchase date" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                </div>

                <div class="am-card mb-4">
                    <div class="am-card-header">
                        <h5 class="am-card-title">
                            <i class="fas fa-chart-pie text-primary"></i>
                            Category-Wise Decision Support Summary
                        </h5>
                        <span class="small text-muted">Warranty &amp; 5-Year Age Breakdown by Item Category</span>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvDashCategorySummary" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0" GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="AssetCategory" HeaderText="Item Category" ItemStyle-Font-Bold="true" />
                                <asp:BoundField DataField="TotalCount" HeaderText="Total" ItemStyle-CssClass="text-center font-weight-bold" HeaderStyle-CssClass="text-center" />
                                <asp:TemplateField HeaderText="Under Warranty" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToInt32(Eval("UnderWarrantyCount")) > 0 ? "badge badge-success px-2 py-1" : "text-muted" %>'>
                                            <%# Eval("UnderWarrantyCount") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Warranty Expired" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToInt32(Eval("ExpiredWarrantyCount")) > 0 ? "badge badge-danger px-2 py-1" : "text-muted" %>'>
                                            <%# Eval("ExpiredWarrantyCount") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Over 5 Years Old" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToInt32(Eval("Over5YearsCount")) > 0 ? "badge badge-warning px-2 py-1" : "text-muted" %>'>
                                            <%# Eval("Over5YearsCount") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="G47 (Write-Off)" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToInt32(Eval("G47Count")) > 0 ? "badge badge-dark px-2 py-1" : "text-muted" %>'>
                                            <%# Eval("G47Count") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DirectPurchaseCount" HeaderText="Direct Purchase" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                                <asp:BoundField DataField="DonationCount" HeaderText="Donation" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-3 text-center text-muted small">No assets in the current scope to summarize.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
                </asp:Panel>

                <div class="row">
                    <!-- ADD / EDIT ASSET FORM (ONLY VISIBLE IF USER CAN ADD/MANAGE AT LEAST ONE DEPARTMENT) -->
                    <asp:Panel ID="pnlAssetForm" runat="server" Visible="false" CssClass="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-plus-circle text-success"></i>
                                    <asp:Label ID="lblAssetFormTitle" runat="server" Text="Add Asset Record"></asp:Label>
                                </h5>
                            </div>
                            <div class="p-3 am-form">
                                <asp:HiddenField ID="hdnEditAssetId" runat="server" Value="0" />
                                <div class="am-form-grid">
                                    <div class="am-span-2">
                                        <label class="font-weight-bold small mb-1">Department <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlAssetDepartment" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="am-span-2">
                                        <label class="font-weight-bold small mb-1">Item Category <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlAssetCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlAssetCategory_SelectedIndexChanged" />
                                    </div>
                                    <div class="am-span-2">
                                        <label class="font-weight-bold small mb-1">Purchase Type <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlPurchaseType" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="am-span-2" title="Prefix updates automatically from Item Category (e.g. CG-COM-xxx, CG-PRI-xxx, CG-UPS-xxx).">
                                        <label class="font-weight-bold small mb-1">COM / Asset Number <span class="text-danger">*</span></label>
                                        <div class="input-group">
                                            <div class="input-group-prepend">
                                                <span class="input-group-text font-weight-bold bg-light text-primary">
                                                    <asp:Label ID="lblAssetPrefix" runat="server" Text="CG-COM-" />
                                                </span>
                                            </div>
                                            <asp:TextBox ID="txtAssetSuffix" runat="server" CssClass="form-control" MaxLength="30" placeholder="Enter number (e.g. 001)" />
                                        </div>
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Item Status</label>
                                        <asp:DropDownList ID="ddlAssetStatus" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Make</label>
                                        <asp:DropDownList ID="ddlMake" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Model</label>
                                        <asp:DropDownList ID="ddlModel" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Serial Number</label>
                                        <asp:TextBox ID="txtSerialNumber" runat="server" CssClass="form-control" MaxLength="120" placeholder="e.g. SN123456" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Company</label>
                                        <asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Purchase Date</label>
                                        <asp:TextBox ID="txtPurchaseDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Warranty Period</label>
                                        <asp:TextBox ID="txtWarrantyPeriod" runat="server" CssClass="form-control" MaxLength="60" placeholder="e.g. 3 Years" />
                                    </div>
                                </div>
                                <div class="d-flex mt-3" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveAsset" runat="server" Text="Save Asset" CssClass="btn btn-success font-weight-bold flex-fill" OnClick="btnSaveAsset_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearAsset" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnClearAsset_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- ASSET LIST & FILTERS -->
                    <div id="divAssetListCol" runat="server" class="col-lg-8 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <div>
                                    <h5 class="am-card-title">
                                        <i class="fas fa-table text-info"></i>
                                        <asp:Label ID="lblAssetListTitle" runat="server" Text="Department Asset Register" />
                                    </h5>
                                    <asp:Label ID="lblG47Hint" runat="server" Visible="false" CssClass="small text-muted d-block mt-1"
                                        Text="Select an item below and click 'Place G47' to record a G47 Write-Off." />
                                </div>
                                <div class="d-flex align-items-center flex-wrap" style="gap: 0.5rem;">
                                    <asp:Label ID="lblKpiActiveFilter" runat="server" Visible="false" CssClass="badge badge-warning px-2 py-1" />
                                    <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                                        <asp:Label ID="lblAssetCount" runat="server" Text="0 assets"></asp:Label>
                                    </span>
                                </div>
                            </div>

                            <asp:Panel ID="pnlPlaceG47" runat="server" Visible="false" CssClass="p-3 border-bottom am-form" style="background-color: #fff8e6;">
                                <asp:HiddenField ID="hdnG47AssetId" runat="server" Value="0" />
                                <div class="d-flex justify-content-between align-items-center mb-2">
                                    <div class="font-weight-bold text-dark">
                                        <i class="fas fa-exclamation-triangle text-warning mr-1"></i>
                                        Place G47 (Write-Off): <asp:Label ID="lblG47ItemInfo" runat="server" CssClass="text-primary" />
                                    </div>
                                </div>
                                <div class="row align-items-end">
                                    <div class="col-md-3 mb-2 mb-md-0">
                                        <label class="font-weight-bold small mb-1">G47 Reference No</label>
                                        <asp:TextBox ID="txtG47RefNo" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. G47/2026/01" />
                                    </div>
                                    <div class="col-md-3 mb-2 mb-md-0">
                                        <label class="font-weight-bold small mb-1">G47 Date <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtG47Date" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                    <div class="col-md-4 mb-2 mb-md-0">
                                        <label class="font-weight-bold small mb-1">Write-Off Remarks</label>
                                        <asp:TextBox ID="txtG47Remarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="Reason / board approval note" />
                                    </div>
                                    <div class="col-md-2 d-flex" style="gap: 0.35rem;">
                                        <asp:Button ID="btnConfirmG47" runat="server" Text="Place G47" CssClass="btn btn-warning font-weight-bold flex-fill" OnClick="btnConfirmG47_Click" CausesValidation="false" OnClientClick="return confirm('Place G47 (Write-Off) for this item?');" />
                                        <asp:Button ID="btnCancelG47" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="btnCancelG47_Click" CausesValidation="false" />
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="p-3 border-bottom bg-light am-form">
                                <div class="row align-items-end">
                                    <div class="col-md-3 mb-2 mb-md-0">
                                        <label class="font-weight-bold small text-muted mb-1">Filter by Department</label>
                                        <asp:DropDownList ID="ddlFilterDepartment" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="font-weight-bold small text-muted mb-1">Category</label>
                                        <asp:DropDownList ID="ddlFilterCategory" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="font-weight-bold small text-muted mb-1">Purchase Type</label>
                                        <asp:DropDownList ID="ddlFilterPurchaseType" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="font-weight-bold small text-muted mb-1">Status</label>
                                        <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-3 d-flex" style="gap: 0.35rem;">
                                        <asp:Button ID="btnFilterAssets" runat="server" Text="Filter" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnFilterAssets_Click" CausesValidation="false" />
                                        <asp:Button ID="btnClearFilter" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnClearFilter_Click" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvAssets" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="AssetID" OnRowCommand="gvAssets_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="AssetCode" HeaderText="COM / Asset No" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Dept / Base / Ship">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("DepartmentName"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("BaseShipName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Category / Type">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("AssetCategory"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseType"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Make / Model">
                                            <ItemTemplate>
                                                <div class="text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("MakeName"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ModelName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Serial / Company">
                                            <ItemTemplate>
                                                <div class="text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("SerialNumber"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("CompanyName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchase / Warranty">
                                            <ItemTemplate>
                                                <div class="text-dark"><%# Eval("PurchaseDate") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("PurchaseDate")) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("WarrantyPeriod"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# GetAssetStatusBadgeClass(Convert.ToString(Eval("AssetStatus"))) %>'>
                                                    <%# string.IsNullOrEmpty(Convert.ToString(Eval("AssetStatus"))) ? "-" : Server.HtmlEncode(Convert.ToString(Eval("AssetStatus"))) %>
                                                </span>
                                                <div class="small text-danger font-weight-bold mt-1" runat="server" visible='<%# Convert.ToBoolean(Eval("IsWrittenOff")) %>'>
                                                    G47 Write-Off<%# string.IsNullOrEmpty(Convert.ToString(Eval("G47RefNo"))) ? "" : " (" + Server.HtmlEncode(Convert.ToString(Eval("G47RefNo"))) + ")" %>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Recorded By">
                                            <ItemTemplate>
                                                <div class="text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("CreatedByName"))) %></div>
                                                <div class="small text-muted"><%# Eval("CreatedUtc", "{0:yyyy-MM-dd HH:mm}") %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap am-sticky-actions" HeaderStyle-CssClass="text-right am-sticky-actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditAsset" runat="server" CommandName="EditAsset" CommandArgument='<%# Eval("AssetID") %>'
                                                    CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false"
                                                    Visible='<%# !IsG47OnlyView && CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) %>'>
                                                    Edit
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnPlaceG47" runat="server" CommandName="PlaceG47" CommandArgument='<%# Eval("AssetID") %>'
                                                    CssClass='<%# IsG47OnlyView ? "btn btn-sm btn-warning font-weight-bold mr-1" : "btn btn-sm btn-outline-warning mr-1" %>' CausesValidation="false"
                                                    Visible='<%# (CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) || CanDeleteDepartmentId(Convert.ToInt32(Eval("DepartmentID")))) && !Convert.ToBoolean(Eval("IsWrittenOff")) %>'>
                                                    Place G47
                                                </asp:LinkButton>
                                                <span class="badge badge-danger px-2 py-1" runat="server"
                                                    visible='<%# IsG47OnlyView && Convert.ToBoolean(Eval("IsWrittenOff")) %>'>
                                                    Written Off
                                                </span>
                                                <asp:LinkButton ID="btnDeleteAsset" runat="server" CommandName="DeleteAsset" CommandArgument='<%# Eval("AssetID") %>'
                                                    CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                                    Visible='<%# !IsG47OnlyView && CanDeleteDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) %>'
                                                    OnClientClick="return confirm('Delete this asset record?');">
                                                    Delete
                                                </asp:LinkButton>
                                                <span class="text-muted small" runat="server" visible='<%# !CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) && !CanDeleteDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) %>'>
                                                    <%# CanAddDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) ? "Add Only" : "View Only" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="p-4 text-center text-muted">
                                            <i class="fas fa-boxes fa-2x mb-2"></i>
                                            <div class="font-weight-bold text-dark">No asset records found</div>
                                            <div class="small">Add an asset or adjust your department/search filters.</div>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB 2: SYSTEM ADMIN ONLY â€” DEPARTMENTS, ITEM CATEGORIES & USER DEPARTMENT ACCESS -->
            <!-- TAB: ADD ITEM FOR BASE / SHIP -->
            <asp:Panel ID="pnlTabBaseShip" runat="server" Visible="false">
                <div class="row">
                    <div class="col-lg-7 mb-4">
                        <div class="am-card am-register-wide">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-anchor text-primary"></i>
                                    Add / Register Item for Base / Ship
                                </h5>
                            </div>
                            <div class="p-3 am-form">
                                <div class="mb-3 pb-3 border-bottom">
                                    <div class="mb-2">
                                        <label class="font-weight-bold small mb-1">1. Select Base / Ship <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlDirectBaseShip" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDirectBaseShip_SelectedIndexChanged" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">2. Select Department <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlDirectDept" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDirectDept_SelectedIndexChanged" />
                                    </div>
                                </div>

                                <div class="mb-3 pb-3 border-bottom">
                                    <label class="font-weight-bold small mb-1">Quick Allocate Existing Registered Item to Selected Base / Ship</label>
                                    <div class="d-flex" style="gap: 0.5rem;">
                                        <asp:DropDownList ID="ddlExistingItemForBaseShip" runat="server" CssClass="form-control" />
                                        <asp:Button ID="btnAllocateExistingToBaseShip" runat="server" Text="Allocate Item" CssClass="btn btn-info text-white font-weight-bold text-nowrap" OnClick="btnAllocateExistingToBaseShip_Click" CausesValidation="false" />
                                    </div>
                                </div>

                                <div class="font-weight-bold small text-primary mb-2">Or Register New Item Directly to Selected Base / Ship</div>
                                <div class="am-form-grid">
                                    <div>
                                        <label class="font-weight-bold small mb-1">Item Category <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlDirectCat" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDirectCat_SelectedIndexChanged" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Purchase Type <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlDirectPurchaseType" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">COM / Asset Number <span class="text-danger">*</span></label>
                                        <div class="input-group">
                                            <div class="input-group-prepend">
                                                <span class="input-group-text font-weight-bold bg-light text-primary">
                                                    <asp:Label ID="lblDirectPrefix" runat="server" Text="CG-COM-" />
                                                </span>
                                            </div>
                                            <asp:TextBox ID="txtDirectSuffix" runat="server" CssClass="form-control" MaxLength="30" placeholder="e.g. 001" />
                                        </div>
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Item Status</label>
                                        <asp:DropDownList ID="ddlDirectStatus" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Make</label>
                                        <asp:DropDownList ID="ddlDirectMake" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Model</label>
                                        <asp:DropDownList ID="ddlDirectModel" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Serial Number</label>
                                        <asp:TextBox ID="txtDirectSerial" runat="server" CssClass="form-control" MaxLength="120" placeholder="e.g. SN123456" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Company</label>
                                        <asp:DropDownList ID="ddlDirectCompany" runat="server" CssClass="form-control" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Purchase Date</label>
                                        <asp:TextBox ID="txtDirectPurchaseDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                    <div>
                                        <label class="font-weight-bold small mb-1">Warranty Period</label>
                                        <asp:TextBox ID="txtDirectWarranty" runat="server" CssClass="form-control" MaxLength="60" placeholder="e.g. 3 Years" />
                                    </div>
                                </div>
                                <div class="d-flex mt-3" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveDirectBaseShipAsset" runat="server" Text="Register Item to Base / Ship" CssClass="btn btn-success font-weight-bold flex-fill" OnClick="btnSaveDirectBaseShipAsset_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearDirectBaseShip" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnClearDirectBaseShip_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-5 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-list-ul text-info"></i>
                                    Items in Selected Base / Ship
                                </h5>
                                <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                                    <asp:Label ID="lblBaseShipItemCount" runat="server" Text="0 items" />
                                </span>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvBaseShipItems" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0" GridLines="None">
                                    <Columns>
                                        <asp:BoundField DataField="AssetCode" HeaderText="COM / Asset No" ItemStyle-Font-Bold="true" />
                                        <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                                        <asp:BoundField DataField="AssetCategory" HeaderText="Category" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# GetAssetStatusBadgeClass(Convert.ToString(Eval("AssetStatus"))) %>'>
                                                    <%# string.IsNullOrEmpty(Convert.ToString(Eval("AssetStatus"))) ? "-" : Server.HtmlEncode(Convert.ToString(Eval("AssetStatus"))) %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="p-4 text-center text-muted small">No items allocated to this Base / Ship yet.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB 2: REPAIRS MANAGEMENT -->
            <asp:Panel ID="pnlTabRepairs" runat="server" Visible="false">
                <div class="row">
                    <asp:Panel ID="pnlRepairForm" runat="server" Visible="false" CssClass="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-tools text-warning"></i>
                                    <asp:Label ID="lblRepairFormTitle" runat="server" Text="Log / Update Repair"></asp:Label>
                                </h5>
                            </div>
                            <div class="p-3 am-form">
                                <asp:HiddenField ID="hdnEditRepairId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-6 mb-2">
                                        <label class="font-weight-bold small">Filter Base / Ship</label>
                                        <asp:DropDownList ID="ddlRepairFilterBaseShip" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRepairItemFilter_SelectedIndexChanged" />
                                    </div>
                                    <div class="col-6 mb-2">
                                        <label class="font-weight-bold small">Filter Category</label>
                                        <asp:DropDownList ID="ddlRepairFilterCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRepairItemFilter_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Select Item <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlRepairAsset" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRepairAsset_SelectedIndexChanged" />
                                    <div id="divRepairAssetPeriodInfo" runat="server" visible="false" class="mt-2 p-2 rounded small" style="background-color: #f0f9ff; border: 1px solid #bae6fd; color: #0c4a6e;">
                                        <asp:Label ID="lblRepairAssetPeriodInfo" runat="server" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-6 mb-3">
                                        <label class="font-weight-bold small">Repair Type <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlRepairType" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="Warranty" Value="Warranty" />
                                            <asp:ListItem Text="Payment" Value="Payment" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-6 mb-3">
                                        <label class="font-weight-bold small">Repair Company <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlRepairCompanyMode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRepairCompanyMode_SelectedIndexChanged">
                                            <asp:ListItem Text="In-House" Value="In-House" />
                                            <asp:ListItem Text="External" Value="External" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="mb-3" id="divRepairExternalCompany" runat="server" visible="false">
                                    <label class="font-weight-bold small">Select External Company <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlRepairExternalCompany" runat="server" CssClass="form-control" />
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Date Handed Over to Repair</label>
                                    <asp:TextBox ID="txtRepairHandoverDate" runat="server" CssClass="form-control" TextMode="Date" />
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Repair Remarks</label>
                                    <asp:TextBox ID="txtRepairRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="Fault / repair notes" />
                                </div>
                                <div class="d-flex" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveRepair" runat="server" Text="Save Repair" CssClass="btn btn-success font-weight-bold flex-fill" OnClick="btnSaveRepair_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearRepair" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnClearRepair_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <div id="divRepairListCol" runat="server" class="col-lg-8 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-wrench text-primary"></i>
                                    Asset Repair Register
                                </h5>
                                <div class="d-flex align-items-center flex-wrap" style="gap: 0.5rem;">
                                    <asp:DropDownList ID="ddlRepairStatusFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlRepairStatusFilter_SelectedIndexChanged" style="width: auto; min-width: 190px;">
                                        <asp:ListItem Text="All Repairs" Value="" />
                                        <asp:ListItem Text="In Repair (Non OP)" Value="Non OP" />
                                        <asp:ListItem Text="Completed (Pending Handover)" Value="Completed" />
                                        <asp:ListItem Text="Handed Over (OP)" Value="OP" />
                                    </asp:DropDownList>
                                    <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                                        <asp:Label ID="lblRepairCount" runat="server" Text="0 repairs"></asp:Label>
                                    </span>
                                </div>
                            </div>

                            <asp:Panel ID="pnlCompleteRepair" runat="server" Visible="false" CssClass="p-3 border-bottom am-form" style="background-color: #ecfdf5; border-left: 4px solid #10b981;">
                                <asp:HiddenField ID="hdnCompleteRepairId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnCompleteRepairMode" runat="server" Value="COMPLETE" />
                                <div class="d-flex justify-content-between align-items-center flex-wrap mb-2" style="gap: 0.5rem;">
                                    <div class="font-weight-bold text-dark">
                                        <i class="fas fa-check-circle text-success mr-1"></i>
                                        <asp:Label ID="lblCompletePanelTitle" runat="server" Text="Mark Repair Completed:" />
                                        <asp:Label ID="lblCompleteRepairInfo" runat="server" CssClass="text-primary ml-1" />
                                    </div>
                                    <asp:Label ID="lblCompleteRepairMeta" runat="server" CssClass="small text-muted" Visible="false" />
                                </div>

                                <div id="divRepairCompletionFields" runat="server" class="row align-items-end">
                                    <div class="col-md-4 mb-2">
                                        <label class="font-weight-bold small mb-1">Repair Completed Date <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtRepairCompletedDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                    <div class="col-md-8 mb-2 d-flex align-items-center" style="min-height: 38px;">
                                        <div class="custom-control custom-checkbox">
                                            <asp:CheckBox ID="chkAlsoHandOverNow" runat="server" AutoPostBack="true" OnCheckedChanged="chkAlsoHandOverNow_CheckedChanged" />
                                            <label class="font-weight-bold small text-dark ml-1 mb-0" for="<%= chkAlsoHandOverNow.ClientID %>">
                                                Also hand over to end user now (complete in one step)
                                            </label>
                                        </div>
                                    </div>
                                </div>

                                <div id="divRepairHandoverFields" runat="server" class="row align-items-end">
                                    <div class="col-md-4 mb-2">
                                        <label class="font-weight-bold small mb-1">Hand Over Date <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtCompleteReturnDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                    <div class="col-md-4 mb-2">
                                        <label class="font-weight-bold small mb-1">Hand Over Base / Ship</label>
                                        <asp:DropDownList ID="ddlCompleteHandoverBaseShip" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-4 mb-2">
                                        <label class="font-weight-bold small mb-1">Handed Over To (User / Rank)</label>
                                        <asp:TextBox ID="txtCompleteHandoverTo" runat="server" CssClass="form-control" MaxLength="150" placeholder="Recipient name / rank" />
                                    </div>
                                </div>

                                <div class="row align-items-end">
                                    <div class="col-12 mb-2">
                                        <label class="font-weight-bold small mb-1">Completion / Handover Remarks</label>
                                        <asp:TextBox ID="txtCompleteRepairRemarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="e.g. Tested OP, spare replaced / handover note" />
                                    </div>
                                </div>

                                <div class="d-flex mt-1 flex-wrap" style="gap: 0.5rem;">
                                    <asp:Button ID="btnConfirmCompleteRepair" runat="server" Text="Mark Repair Completed (Set OP)" CssClass="btn btn-success font-weight-bold" OnClick="btnConfirmCompleteRepair_Click" CausesValidation="false" />
                                    <asp:Button ID="btnCancelCompleteRepair" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="btnCancelCompleteRepair_Click" CausesValidation="false" />
                                </div>
                            </asp:Panel>

                            <div class="table-responsive">
                                <asp:GridView ID="gvRepairs" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="RepairID" OnRowCommand="gvRepairs_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("AssetCode"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("AssetCategory"))) %> • <%# Server.HtmlEncode(Convert.ToString(Eval("DepartmentName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status / Type" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# GetRepairStatusBadgeClass(Convert.ToString(Eval("RepairStatus"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("RepairStatus"))) %></span>
                                                <div class="small text-muted mt-1"><%# Server.HtmlEncode(GetRepairStageLabel(Convert.ToString(Eval("RepairStatus")))) %> • <%# Server.HtmlEncode(Convert.ToString(Eval("RepairType"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Repair Company">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("RepairCompanyMode"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ExternalCompanyName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Repair / Return Dates">
                                            <ItemTemplate>
                                                <div class="small text-dark">To Repair: <%# Eval("DateHandedToRepair") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("DateHandedToRepair")) %></div>
                                                <div class="small text-primary" runat="server" visible='<%# Eval("DateRepairCompleted") != DBNull.Value %>'>Completed: <%# Eval("DateRepairCompleted") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("DateRepairCompleted")) %></div>
                                                <div class="small text-muted">To User: <%# Eval("DateHandedToEndUser") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("DateHandedToEndUser")) %></div>
                                                <div class="small text-info" runat="server" visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("HandedOverToSummary"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("HandedOverToSummary"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap am-sticky-actions" HeaderStyle-CssClass="text-right am-sticky-actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnMarkCompleted" runat="server" CommandName="MarkCompleted" CommandArgument='<%# Eval("RepairID") %>'
                                                    CssClass="btn btn-sm btn-outline-info font-weight-bold mr-1" CausesValidation="false"
                                                    Visible='<%# (CanAddDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) || CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID")))) && !string.Equals(Convert.ToString(Eval("RepairStatus")), "Completed", StringComparison.OrdinalIgnoreCase) && !string.Equals(Convert.ToString(Eval("RepairStatus")), "OP", StringComparison.OrdinalIgnoreCase) %>'>
                                                    Mark Completed
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnCompleteRepair" runat="server" CommandName="HandOverRepair" CommandArgument='<%# Eval("RepairID") %>'
                                                    CssClass="btn btn-sm btn-success font-weight-bold mr-1" CausesValidation="false"
                                                    Visible='<%# (CanAddDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) || CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID")))) && string.Equals(Convert.ToString(Eval("RepairStatus")), "Completed", StringComparison.OrdinalIgnoreCase) %>'>
                                                    Hand Over
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnEditRepair" runat="server" CommandName="EditRepair" CommandArgument='<%# Eval("RepairID") %>'
                                                    CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false"
                                                    Visible='<%# CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) %>'>
                                                    Edit
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteRepair" runat="server" CommandName="DeleteRepair" CommandArgument='<%# Eval("RepairID") %>'
                                                    CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                                    Visible='<%# CanDeleteDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) %>'
                                                    OnClientClick="return confirm('Delete this repair record?');">
                                                    Delete
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="p-4 text-center text-muted">
                                            <i class="fas fa-tools fa-2x mb-2"></i>
                                            <div class="font-weight-bold text-dark">No repair records found</div>
                                            <div class="small">Log an item repair using the form on the left.</div>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB: REPAIR HISTORY -->
            <asp:Panel ID="pnlTabRepairHistory" runat="server" Visible="false">
                <div class="row">
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-search text-primary"></i>
                                    Select Item for Repair History
                                </h5>
                            </div>
                            <div class="p-3 am-form">
                                <div class="row">
                                    <div class="col-6 mb-2">
                                        <label class="font-weight-bold small">Filter Base / Ship</label>
                                        <asp:DropDownList ID="ddlHistFilterBaseShip" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistItemFilter_SelectedIndexChanged" />
                                    </div>
                                    <div class="col-6 mb-2">
                                        <label class="font-weight-bold small">Filter Category</label>
                                        <asp:DropDownList ID="ddlHistFilterCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistItemFilter_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="mb-2">
                                    <label class="font-weight-bold small">Order / Filter by Repair Attempts</label>
                                    <asp:DropDownList ID="ddlHistAttemptOrder" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistItemFilter_SelectedIndexChanged">
                                        <asp:ListItem Text="All Items (Default Order)" Value="" Selected="True" />
                                        <asp:ListItem Text="Most Repairs First (Max to 0)" Value="DESC" />
                                        <asp:ListItem Text="Least Repairs First (0 to Max)" Value="ASC" />
                                        <asp:ListItem Text="Only Items With Repairs (Max to Min)" Value="WITH_REPAIRS" />
                                    </asp:DropDownList>
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Select Item <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlHistAsset" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistAsset_SelectedIndexChanged" />
                                </div>
                                <div id="divHistItemSummary" runat="server" visible="false" class="p-3 rounded small" style="background-color: #f0f9ff; border: 1px solid #bae6fd; color: #0c4a6e;">
                                    <div class="font-weight-bold mb-1 text-dark">
                                        <i class="fas fa-box-open text-info mr-1"></i>Item Summary
                                    </div>
                                    <asp:Label ID="lblHistItemSummary" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-8 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-history text-info"></i>
                                    Repair History Batches
                                </h5>
                                <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                                    <asp:Label ID="lblHistBatchCount" runat="server" Text="0 batches" />
                                </span>
                            </div>

                            <asp:Panel ID="pnlHistBatchDetail" runat="server" Visible="false" CssClass="p-3 border-bottom" style="background-color: #f8fafc; border-left: 4px solid #0284c7;">
                                <div class="d-flex justify-content-between align-items-center flex-wrap mb-2" style="gap: 0.5rem;">
                                    <div class="font-weight-bold text-dark">
                                        <i class="fas fa-clipboard-list text-primary mr-1"></i>
                                        <asp:Label ID="lblHistDetailTitle" runat="server" Text="Repair Batch Details" />
                                    </div>
                                    <asp:Button ID="btnCloseHistDetail" runat="server" Text="Close Details" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnCloseHistDetail_Click" CausesValidation="false" />
                                </div>
                                <div class="row small">
                                    <div class="col-md-6 mb-2">
                                        <div class="p-2 bg-white rounded border h-100">
                                            <div class="font-weight-bold text-primary mb-1">Repair Timeline</div>
                                            <div><strong>Handed Over for Repair:</strong> <asp:Label ID="lblHistDetailHandedToRepair" runat="server" Text="-" /></div>
                                            <div><strong>Sent to External Company:</strong> <asp:Label ID="lblHistDetailSentExternal" runat="server" Text="-" /></div>
                                            <div><strong>Received / Repair Completed:</strong> <asp:Label ID="lblHistDetailCompleted" runat="server" Text="-" /></div>
                                            <div><strong>Handed Back to End User:</strong> <asp:Label ID="lblHistDetailHandedToUser" runat="server" Text="-" /></div>
                                        </div>
                                    </div>
                                    <div class="col-md-6 mb-2">
                                        <div class="p-2 bg-white rounded border h-100">
                                            <div class="font-weight-bold text-primary mb-1">Repair &amp; Handover Info</div>
                                            <div><strong>Status:</strong> <asp:Label ID="lblHistDetailStatus" runat="server" Text="-" /></div>
                                            <div><strong>Repair Type / Company:</strong> <asp:Label ID="lblHistDetailCompany" runat="server" Text="-" /></div>
                                            <div><strong>Handed Over To (User):</strong> <asp:Label ID="lblHistDetailToUser" runat="server" Text="-" /></div>
                                            <div><strong>Handed Over Base / Ship:</strong> <asp:Label ID="lblHistDetailToBase" runat="server" Text="-" /></div>
                                            <div><strong>Remarks:</strong> <asp:Label ID="lblHistDetailRemarks" runat="server" Text="-" /></div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="table-responsive">
                                <asp:GridView ID="gvRepairHistoryBatches" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="RepairID" OnRowCommand="gvRepairHistoryBatches_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Batch">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-primary">Batch #<%# Eval("BatchNo") %></div>
                                                <div class="small text-muted">Repair ID: <%# Eval("RepairID") %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status / Type" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# GetRepairStatusBadgeClass(Convert.ToString(Eval("RepairStatus"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("RepairStatus"))) %></span>
                                                <div class="small text-muted mt-1"><%# Server.HtmlEncode(GetRepairStageLabel(Convert.ToString(Eval("RepairStatus")))) %> • <%# Server.HtmlEncode(Convert.ToString(Eval("RepairType"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Repair Company">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("RepairCompanyMode"))) %></div>
                                                <div class="small text-muted"><%# string.IsNullOrEmpty(Convert.ToString(Eval("ExternalCompanyName"))) ? "-" : Server.HtmlEncode(Convert.ToString(Eval("ExternalCompanyName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Key Dates">
                                            <ItemTemplate>
                                                <div class="small text-dark">To Repair: <%# Eval("DateHandedToRepair") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("DateHandedToRepair")) %></div>
                                                <div class="small text-muted">To End User: <%# Eval("DateHandedToEndUser") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("DateHandedToEndUser")) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Details" ItemStyle-CssClass="text-right text-nowrap am-sticky-actions" HeaderStyle-CssClass="text-right am-sticky-actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnViewBatchDetail" runat="server" CommandName="ViewBatch" CommandArgument='<%# Eval("RepairID") %>'
                                                    CssClass="btn btn-sm btn-outline-primary font-weight-bold" CausesValidation="false">
                                                    View Details
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="p-4 text-center text-muted">
                                            <i class="fas fa-history fa-2x mb-2"></i>
                                            <div class="font-weight-bold text-dark">No repair history batches to display</div>
                                            <div class="small">Select an item on the left to examine its repair attempts.</div>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB: ITEM AGE ANALYSIS -->
            <asp:Panel ID="pnlTabAgeAnalysis" runat="server" Visible="false">
                <asp:HiddenField ID="hdnAgeTileFilter" runat="server" Value="" />
                <div class="am-card mb-4">
                    <div class="am-card-header">
                        <h5 class="am-card-title">
                            <i class="fas fa-filter text-primary"></i>
                            Filter Items for Age Analysis
                        </h5>
                        <span class="small text-muted">Filter by department, location, item type, purchase type, or status, then click any age tile below.</span>
                    </div>
                    <div class="p-3 bg-light am-form">
                        <div class="row align-items-end">
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Department</label>
                                <asp:DropDownList ID="ddlAgeFilterDept" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Base / Ship</label>
                                <asp:DropDownList ID="ddlAgeFilterBaseShip" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Item Category</label>
                                <asp:DropDownList ID="ddlAgeFilterCategory" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Purchase Type</label>
                                <asp:DropDownList ID="ddlAgeFilterPurchaseType" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Status</label>
                                <asp:DropDownList ID="ddlAgeFilterStatus" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-2 d-flex" style="gap: 0.35rem;">
                                <asp:Button ID="btnAgeFilter" runat="server" Text="Filter" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnAgeFilter_Click" CausesValidation="false" />
                                <asp:Button ID="btnAgeReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnAgeReset_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- CLICKABLE AGE TILES -->
                <div class="row mb-3">
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAgeAll" runat="server" CssClass="am-kpi-link" CommandArgument="" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #0f5275;">
                                <div class="am-kpi-label">All Items</div>
                                <div class="am-kpi-val"><asp:Label ID="lblAgeAll" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge0_1" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_0_1" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #16a34a;">
                                <div class="am-kpi-label">&lt; 1 Year</div>
                                <div class="am-kpi-val text-success"><asp:Label ID="lblAge0_1" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge1_2" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_1_2" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #22c55e;">
                                <div class="am-kpi-label">1 - 2 Years</div>
                                <div class="am-kpi-val text-success"><asp:Label ID="lblAge1_2" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge2_3" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_2_3" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #0284c7;">
                                <div class="am-kpi-label">2 - 3 Years</div>
                                <div class="am-kpi-val text-info"><asp:Label ID="lblAge2_3" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge3_4" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_3_4" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #0ea5e9;">
                                <div class="am-kpi-label">3 - 4 Years</div>
                                <div class="am-kpi-val text-info"><asp:Label ID="lblAge3_4" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge4_5" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_4_5" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #eab308;">
                                <div class="am-kpi-label">4 - 5 Years</div>
                                <div class="am-kpi-val text-warning"><asp:Label ID="lblAge4_5" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge5_6" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_5_6" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #f59e0b;">
                                <div class="am-kpi-label">5 - 6 Years</div>
                                <div class="am-kpi-val text-warning"><asp:Label ID="lblAge5_6" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge6_7" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_6_7" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #f97316;">
                                <div class="am-kpi-label">6 - 7 Years</div>
                                <div class="am-kpi-val" style="color: #ea580c;"><asp:Label ID="lblAge6_7" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge7_8" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_7_8" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #ea580c;">
                                <div class="am-kpi-label">7 - 8 Years</div>
                                <div class="am-kpi-val" style="color: #c2410c;"><asp:Label ID="lblAge7_8" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge8_9" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_8_9" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #ef4444;">
                                <div class="am-kpi-label">8 - 9 Years</div>
                                <div class="am-kpi-val text-danger"><asp:Label ID="lblAge8_9" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge9_10" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_9_10" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #dc2626;">
                                <div class="am-kpi-label">9 - 10 Years</div>
                                <div class="am-kpi-val text-danger"><asp:Label ID="lblAge9_10" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                    <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6 mb-2">
                        <asp:LinkButton ID="lnkAge10Plus" runat="server" CssClass="am-kpi-link" CommandArgument="AGE_10_PLUS" OnClick="lnkAgeTile_Click" CausesValidation="false">
                            <div class="am-kpi" style="border-left-color: #991b1b;">
                                <div class="am-kpi-label">&gt; 10 Years</div>
                                <div class="am-kpi-val" style="color: #991b1b;"><asp:Label ID="lblAge10Plus" runat="server" Text="0" /></div>
                            </div>
                        </asp:LinkButton>
                    </div>
                </div>

                <!-- FILTERED ITEMS LIST -->
                <div class="am-card mb-4">
                    <div class="am-card-header">
                        <h5 class="am-card-title">
                            <i class="fas fa-list text-primary"></i>
                            Items by Age Bracket
                        </h5>
                        <div class="d-flex align-items-center flex-wrap" style="gap: 0.5rem;">
                            <asp:Label ID="lblAgeActiveTileBadge" runat="server" Visible="false" CssClass="badge badge-info px-2 py-1" />
                            <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                                <asp:Label ID="lblAgeItemCount" runat="server" Text="0 items" />
                            </span>
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvAgeAssets" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0" GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="AssetCode" HeaderText="COM / Asset No" ItemStyle-Font-Bold="true" />
                                <asp:TemplateField HeaderText="Dept / Base / Ship">
                                    <ItemTemplate>
                                        <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("DepartmentName"))) %></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("BaseShipName"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Category / Type">
                                    <ItemTemplate>
                                        <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("AssetCategory"))) %></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseType"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Make / Model">
                                    <ItemTemplate>
                                        <div class="text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("MakeName"))) %></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ModelName"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Purchase Date">
                                    <ItemTemplate>
                                        <%# Eval("PurchaseDate") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("PurchaseDate")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="AgeDisplay" HeaderText="Item Age (To Date)" ItemStyle-Font-Bold="true" />
                                <asp:BoundField DataField="WarrantyPeriod" HeaderText="Warranty" />
                                <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# GetAssetStatusBadgeClass(Convert.ToString(Eval("AssetStatus"))) %>'>
                                            <%# string.IsNullOrEmpty(Convert.ToString(Eval("AssetStatus"))) ? "-" : Server.HtmlEncode(Convert.ToString(Eval("AssetStatus"))) %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">
                                    <i class="fas fa-hourglass-half fa-2x mb-2"></i>
                                    <div class="font-weight-bold text-dark">No items match this age bracket</div>
                                    <div class="small">Select another age tile or adjust your filters.</div>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB: GRAPHS / CHARTS -->
            <asp:Panel ID="pnlTabCharts" runat="server" Visible="false">
                <asp:HiddenField ID="hdnChartsJson" runat="server" Value="{}" />
                <div class="am-card mb-4">
                    <div class="am-card-header">
                        <h5 class="am-card-title">
                            <i class="fas fa-chart-line text-primary"></i>
                            Decision Support Graphs &amp; Analytics
                        </h5>
                        <span class="small text-muted">Operational readiness, warranty, age lifecycle, location allocation &amp; repair analytics</span>
                    </div>
                    <div class="p-3 bg-light am-form">
                        <div class="row align-items-end">
                            <div class="col-md-4 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Filter by Department</label>
                                <asp:DropDownList ID="ddlChartFilterDept" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-4 mb-2 mb-md-0">
                                <label class="font-weight-bold small text-muted mb-1">Filter by Base / Ship</label>
                                <asp:DropDownList ID="ddlChartFilterBaseShip" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-4 d-flex" style="gap: 0.35rem;">
                                <asp:Button ID="btnChartApply" runat="server" Text="Apply Filter" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnChartApply_Click" CausesValidation="false" />
                                <asp:Button ID="btnChartReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnChartReset_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-6 mb-4">
                        <div class="am-card h-100">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-check-circle text-success"></i> Operational Status Breakdown</h5>
                            </div>
                            <div class="p-3" id="chartStatusContainer"></div>
                        </div>
                    </div>
                    <div class="col-lg-6 mb-4">
                        <div class="am-card h-100">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-shield-alt text-info"></i> Warranty &amp; Lifecycle Health</h5>
                            </div>
                            <div class="p-3" id="chartWarrantyContainer"></div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-6 mb-4">
                        <div class="am-card h-100">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-tags text-primary"></i> Category-Wise Asset Distribution</h5>
                            </div>
                            <div class="p-3" id="chartCategoryContainer"></div>
                        </div>
                    </div>
                    <div class="col-lg-6 mb-4">
                        <div class="am-card h-100">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-hourglass-half text-warning"></i> Item Age Distribution (Replacement Planning)</h5>
                            </div>
                            <div class="p-3" id="chartAgeContainer"></div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-6 mb-4">
                        <div class="am-card h-100">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-anchor text-info"></i> Base / Ship Asset Allocation</h5>
                            </div>
                            <div class="p-3" id="chartBaseShipContainer"></div>
                        </div>
                    </div>
                    <div class="col-lg-6 mb-4">
                        <div class="am-card h-100">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-tools text-danger"></i> Top Repaired Items (Highest Repair Attempts)</h5>
                            </div>
                            <div class="p-3" id="chartTopRepairsContainer"></div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB: G47 ACTION (WRITE-OFF) -->
            <asp:Panel ID="pnlTabG47" runat="server" Visible="false">
                <div class="row">
                    <asp:Panel ID="pnlG47Form" runat="server" CssClass="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-exclamation-triangle text-warning"></i>
                                    Place G47 Action (Write-Off)
                                </h5>
                            </div>
                            <div class="p-3 am-form">
                                <div class="row">
                                    <div class="col-6 mb-2">
                                        <label class="font-weight-bold small">Filter Base / Ship</label>
                                        <asp:DropDownList ID="ddlG47FilterBaseShip" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlG47ItemFilter_SelectedIndexChanged" />
                                    </div>
                                    <div class="col-6 mb-2">
                                        <label class="font-weight-bold small">Filter Category</label>
                                        <asp:DropDownList ID="ddlG47FilterCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlG47ItemFilter_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Select Item <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlG47Asset" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlG47Asset_SelectedIndexChanged" />
                                </div>

                                <div id="divG47SelectedItemInfo" runat="server" visible="false" class="mb-3 p-3 rounded small" style="background-color: #fffbeb; border: 1px solid #fde68a; color: #78350f;">
                                    <div class="font-weight-bold mb-2 text-dark">
                                        <i class="fas fa-info-circle text-warning mr-1"></i>Selected Item Details
                                    </div>
                                    <asp:Label ID="lblG47SelectedItemDetails" runat="server" />
                                </div>

                                <div class="row">
                                    <div class="col-6 mb-3">
                                        <label class="font-weight-bold small">G47 Reference No</label>
                                        <asp:TextBox ID="txtG47FormRefNo" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. G47/2026/01" />
                                    </div>
                                    <div class="col-6 mb-3">
                                        <label class="font-weight-bold small">G47 Date <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtG47FormDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Remarks</label>
                                    <asp:TextBox ID="txtG47FormRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="Reason / board approval / write-off notes" />
                                </div>
                                <div class="mb-3">
                                    <label class="font-weight-bold small">Your Login Password <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtG47FormPassword" runat="server" CssClass="form-control" TextMode="Password" autocomplete="current-password" placeholder="Enter your password to confirm" />
                                </div>
                                <div class="d-flex" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveG47Form" runat="server" Text="Set G47 Action" CssClass="btn btn-warning font-weight-bold flex-fill" OnClick="btnSaveG47Form_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearG47Form" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnClearG47Form_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <div id="divG47ListCol" runat="server" class="col-lg-8 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title">
                                    <i class="fas fa-clipboard-check text-danger"></i>
                                    G47 Action List (Written-Off Items)
                                </h5>
                                <span class="badge badge-pill px-3 py-1" style="background: #fee2e2; color: #991b1b; font-size: 0.82rem;">
                                    <asp:Label ID="lblG47Count" runat="server" Text="0 items" />
                                </span>
                            </div>
                            <asp:Panel ID="pnlReverseG47Confirm" runat="server" Visible="false" CssClass="p-3 border-bottom am-form" style="background-color: #fffbeb; border-left: 4px solid #f59e0b;">
                                <asp:HiddenField ID="hdnReverseG47AssetId" runat="server" Value="0" />
                                <div class="font-weight-bold text-dark mb-2">
                                    <i class="fas fa-lock text-warning mr-1"></i>
                                    Verify Password to Reverse G47 Action: <asp:Label ID="lblReverseG47Info" runat="server" CssClass="text-primary ml-1" />
                                </div>
                                <div class="row align-items-end">
                                    <div class="col-md-5 mb-2 mb-md-0">
                                        <label class="font-weight-bold small mb-1">Enter Your Login Password <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtReverseG47Password" runat="server" CssClass="form-control" TextMode="Password" autocomplete="current-password" placeholder="Enter your password to confirm" />
                                    </div>
                                    <div class="col-md-7 d-flex flex-wrap" style="gap: 0.5rem;">
                                        <asp:Button ID="btnConfirmReverseG47" runat="server" Text="Verify &amp; Reverse G47 Action" CssClass="btn btn-warning font-weight-bold" OnClick="btnConfirmReverseG47_Click" CausesValidation="false" />
                                        <asp:Button ID="btnCancelReverseG47" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="btnCancelReverseG47_Click" CausesValidation="false" />
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="table-responsive">
                                <asp:GridView ID="gvG47List" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0" GridLines="None" DataKeyNames="AssetID" OnRowCommand="gvG47List_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("AssetCode"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("AssetCategory"))) %> • <%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseType"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode((Convert.ToString(Eval("MakeName")) + " " + Convert.ToString(Eval("ModelName"))).Trim()) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="End User / Location">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("DepartmentName"))) %></div>
                                                <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("BaseShipName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchase / Warranty">
                                            <ItemTemplate>
                                                <div class="small text-dark">Purchased: <%# Eval("PurchaseDate") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("PurchaseDate")) %></div>
                                                <div class="small text-muted">Warranty: <%# string.IsNullOrEmpty(Convert.ToString(Eval("WarrantyPeriod"))) ? "-" : Server.HtmlEncode(Convert.ToString(Eval("WarrantyPeriod"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="G47 Action Details">
                                            <ItemTemplate>
                                                <span class="badge badge-danger">G47 Action</span>
                                                <div class="small text-dark mt-1" runat="server" visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("G47RefNo"))) %>'>Ref: <%# Server.HtmlEncode(Convert.ToString(Eval("G47RefNo"))) %></div>
                                                <div class="small text-muted">Date: <%# Eval("G47Date") == DBNull.Value ? "-" : string.Format("{0:yyyy-MM-dd}", Eval("G47Date")) %></div>
                                                <div class="small text-muted" runat="server" visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("G47Remarks"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("G47Remarks"))) %></div>
                                                <div class="small text-muted" runat="server" visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("G47PlacedByName"))) %>'>By: <%# Server.HtmlEncode(Convert.ToString(Eval("G47PlacedByName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap am-sticky-actions" HeaderStyle-CssClass="text-right am-sticky-actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnReverseG47" runat="server" CommandName="ReverseG47" CommandArgument='<%# Eval("AssetID") %>'
                                                    CssClass="btn btn-sm btn-outline-warning font-weight-bold" CausesValidation="false"
                                                    Visible='<%# CanManageDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) || CanDeleteDepartmentId(Convert.ToInt32(Eval("DepartmentID"))) %>'>
                                                    Reverse G47 Action
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="p-4 text-center text-muted">
                                            <i class="fas fa-exclamation-triangle fa-2x mb-2"></i>
                                            <div class="font-weight-bold text-dark">No G47 write-off items yet</div>
                                            <div class="small">Select an item on the left and click 'Place G47 Action' to write it off.</div>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB 3: SYSTEM ADMIN ONLY -->
            <asp:Panel ID="pnlTabAdmin" runat="server" Visible="false">
                <div class="row">
                    <!-- ASSIGN USER DEPARTMENT ACCESS (FIRST) -->
                    <div class="col-12 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-user-lock text-success"></i> Assign User Department Access</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <div class="row">
                                    <div class="col-md-5 mb-2">
                                        <label class="font-weight-bold small">User <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlAssignUser" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-4 mb-2">
                                        <label class="font-weight-bold small">Department <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlAssignDept" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-3 mb-2">
                                        <label class="font-weight-bold small">Permission <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlAssignPerm" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="Add / Edit / Delete" Value="MANAGE" />
                                            <asp:ListItem Text="Add / Edit (No Delete)" Value="EDIT_ONLY" />
                                            <asp:ListItem Text="Add Only (No Edit / Delete)" Value="ADD_ONLY" />
                                            <asp:ListItem Text="View &amp; Delete" Value="VIEW_DELETE" />
                                            <asp:ListItem Text="View Only" Value="VIEW" />
                                            <asp:ListItem Text="Holistic / Total View (All Depts)" Value="TOTAL_VIEW" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="mt-2">
                                    <asp:Button ID="btnSaveUserDeptAccess" runat="server" Text="Grant / Update Department Access" CssClass="btn btn-success font-weight-bold" OnClick="btnSaveUserDeptAccess_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvUserDeptAccess" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="AccessID" OnRowCommand="gvUserDeptAccess_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="User">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("UserDisplay"))) %></div>
                                                <div class="small text-muted">NIC: <%# Server.HtmlEncode(Convert.ToString(Eval("NIC_Number"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="DepartmentName" HeaderText="Department" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Access Level" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToString(Eval("AccessType")) == "TOTAL" ? "badge badge-primary" : (Convert.ToBoolean(Eval("CanManage")) && Convert.ToBoolean(Eval("CanDelete")) ? "badge badge-success" : (Convert.ToBoolean(Eval("CanManage")) ? "badge badge-info" : (Convert.ToBoolean(Eval("CanDelete")) ? "badge badge-danger" : (Convert.ToBoolean(Eval("CanAdd")) ? "badge badge-warning" : "badge badge-secondary")))) %>'>
                                                    <%# Convert.ToString(Eval("AccessType")) == "TOTAL" ? "Holistic / Total View" : (Convert.ToBoolean(Eval("CanManage")) && Convert.ToBoolean(Eval("CanDelete")) ? "Add / Edit / Delete" : (Convert.ToBoolean(Eval("CanManage")) ? "Add / Edit (No Delete)" : (Convert.ToBoolean(Eval("CanDelete")) ? "View & Delete" : (Convert.ToBoolean(Eval("CanAdd")) ? "Add Only" : "View Only")))) %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action" ItemStyle-CssClass="text-right">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnRemoveDeptAccess" runat="server" CommandName="RemoveAccess" CommandArgument='<%# Eval("AccessKey") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Remove this department access?');">Remove</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="p-4 text-center text-muted">No department-specific user assignments yet.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <!-- MANAGE DEPARTMENTS -->
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-sitemap text-primary"></i> Manage Departments</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditDeptId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Department Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtDeptName" runat="server" CssClass="form-control" MaxLength="120" placeholder="e.g. IT &amp; Communication"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtDeptOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                    <div class="col-12 mb-2">
                                        <label class="font-weight-bold small">Base / Ship (Optional)</label>
                                        <asp:DropDownList ID="ddlDeptBaseShip" runat="server" CssClass="form-control" />
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveDept" runat="server" Text="Save Department" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveDept_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearDept" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearDept_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvDepartments" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="DepartmentID" OnRowCommand="gvDepartments_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Department">
                                            <ItemTemplate>
                                                <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("DepartmentName"))) %></div>
                                                <div class="small text-muted"><%# string.IsNullOrEmpty(Convert.ToString(Eval("BaseShipName"))) ? "All Bases / Ships" : Server.HtmlEncode(Convert.ToString(Eval("BaseShipName"))) %></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditDept" runat="server" CommandName="EditDept" CommandArgument='<%# Eval("DepartmentID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleDept" runat="server" CommandName="ToggleDept" CommandArgument='<%# Eval("DepartmentID") %>' CssClass="btn btn-sm btn-outline-warning" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <!-- MANAGE ITEM CATEGORIES -->
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-tags text-info"></i> Manage Item Categories</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditCatId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-5 mb-2">
                                        <label class="font-weight-bold small">Category Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtCatName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Computer"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Code Prefix</label>
                                        <asp:TextBox ID="txtCatPrefix" runat="server" CssClass="form-control" MaxLength="30" placeholder="e.g. CG-COM-"></asp:TextBox>
                                    </div>
                                    <div class="col-3 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtCatOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveCat" runat="server" Text="Save Category" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveCat_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearCat" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearCat_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="CategoryID" OnRowCommand="gvCategories_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="CategoryName" HeaderText="Item Category" ItemStyle-Font-Bold="true" />
                                        <asp:BoundField DataField="CodePrefix" HeaderText="Prefix" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditCat" runat="server" CommandName="EditCat" CommandArgument='<%# Eval("CategoryID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleCat" runat="server" CommandName="ToggleCat" CommandArgument='<%# Eval("CategoryID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteCat" runat="server" CommandName="DeleteCat" CommandArgument='<%# Eval("CategoryID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this item category?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <!-- MANAGE PURCHASE TYPES -->
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-shopping-cart text-warning"></i> Manage Purchase Types</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditPurchaseTypeId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Purchase Type <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtPurchaseTypeName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Direct Purchase"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtPurchaseTypeOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSavePurchaseType" runat="server" Text="Save Purchase Type" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSavePurchaseType_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearPurchaseType" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearPurchaseType_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvPurchaseTypes" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="PurchaseTypeID" OnRowCommand="gvPurchaseTypes_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="PurchaseTypeName" HeaderText="Purchase Type" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditPurchaseType" runat="server" CommandName="EditPurchaseType" CommandArgument='<%# Eval("PurchaseTypeID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnTogglePurchaseType" runat="server" CommandName="TogglePurchaseType" CommandArgument='<%# Eval("PurchaseTypeID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeletePurchaseType" runat="server" CommandName="DeletePurchaseType" CommandArgument='<%# Eval("PurchaseTypeID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this purchase type?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <!-- MANAGE MAKES -->
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-industry text-primary"></i> Manage Makes</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditMakeId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Make Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtMakeName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. HP, Dell"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtMakeOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveMake" runat="server" Text="Save Make" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveMake_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearMake" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearMake_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvMakes" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="MakeID" OnRowCommand="gvMakes_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="MakeName" HeaderText="Make" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditMake" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("MakeID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleMake" runat="server" CommandName="ToggleItem" CommandArgument='<%# Eval("MakeID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteMake" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("MakeID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this make?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <!-- MANAGE MODELS -->
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-microchip text-info"></i> Manage Models</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditModelId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Model Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtModelName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. OptiPlex 7090"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtModelOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveModel" runat="server" Text="Save Model" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveModel_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearModel" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearModel_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvModels" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="ModelID" OnRowCommand="gvModels_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="ModelName" HeaderText="Model" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditModel" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("ModelID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleModel" runat="server" CommandName="ToggleItem" CommandArgument='<%# Eval("ModelID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteModel" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("ModelID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this model?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <!-- MANAGE COMPANIES -->
                    <div class="col-lg-4 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-building text-success"></i> Manage Companies</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditCompanyId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Company Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" MaxLength="120" placeholder="e.g. Metropolitan"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtCompanyOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveCompany" runat="server" Text="Save Company" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveCompany_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearCompany" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearCompany_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvCompanies" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="CompanyID" OnRowCommand="gvCompanies_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="CompanyName" HeaderText="Company" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditCompany" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("CompanyID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleCompany" runat="server" CommandName="ToggleItem" CommandArgument='<%# Eval("CompanyID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteCompany" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("CompanyID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this company?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <!-- MANAGE ITEM STATUSES -->
                    <div class="col-lg-6 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-tasks text-danger"></i> Manage Item Statuses</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditStatusId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Status Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtStatusName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. OP, Non OP, Place, G47 Action"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtStatusOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveStatus" runat="server" Text="Save Status" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveStatus_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearStatus" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearStatus_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvStatuses" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="StatusID" OnRowCommand="gvStatuses_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="StatusName" HeaderText="Item Status" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Active" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditStatus" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("StatusID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleStatus" runat="server" CommandName="ToggleItem" CommandArgument='<%# Eval("StatusID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteStatus" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("StatusID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this status?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <!-- MANAGE BASES / SHIPS -->
                    <div class="col-lg-6 mb-4">
                        <div class="am-card">
                            <div class="am-card-header">
                                <h5 class="am-card-title"><i class="fas fa-anchor text-primary"></i> Manage Bases / Ships</h5>
                            </div>
                            <div class="p-3 am-form border-bottom">
                                <asp:HiddenField ID="hdnEditBaseShipId" runat="server" Value="0" />
                                <div class="row">
                                    <div class="col-8 mb-2">
                                        <label class="font-weight-bold small">Base / Ship Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtBaseShipName" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. SLCG Headquarters, SLCG Suraksha"></asp:TextBox>
                                    </div>
                                    <div class="col-4 mb-2">
                                        <label class="font-weight-bold small">Order</label>
                                        <asp:TextBox ID="txtBaseShipOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="d-flex mt-2" style="gap: 0.5rem;">
                                    <asp:Button ID="btnSaveBaseShip" runat="server" Text="Save Base / Ship" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveBaseShip_Click" CausesValidation="false" />
                                    <asp:Button ID="btnClearBaseShip" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearBaseShip_Click" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvBaseShips" runat="server" AutoGenerateColumns="false" CssClass="table am-table table-hover mb-0"
                                    GridLines="None" DataKeyNames="BaseShipID" OnRowCommand="gvBaseShips_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="BaseShipName" HeaderText="Base / Ship" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEditBaseShip" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("BaseShipID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnToggleBaseShip" runat="server" CommandName="ToggleItem" CommandArgument='<%# Eval("BaseShipID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteBaseShip" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("BaseShipID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this base / ship?');">Delete</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        (function () {
            function esc(s) {
                return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
            }

            function renderDonut(containerId, items, centerLabel) {
                var el = document.getElementById(containerId);
                if (!el) return;
                var total = 0;
                for (var i = 0; i < items.length; i++) total += (items[i].value || 0);
                if (total <= 0) {
                    el.innerHTML = '<div class="text-center text-muted py-4 small">No data available for the selected filter.</div>';
                    return;
                }
                var r = 56, cx = 80, cy = 80, c = 2 * Math.PI * r, offset = 0;
                var svg = '<div class="d-flex align-items-center flex-wrap" style="gap: 1.25rem;">';
                svg += '<svg width="160" height="160" viewBox="0 0 160 160">';
                for (var j = 0; j < items.length; j++) {
                    var val = items[j].value || 0;
                    if (val <= 0) continue;
                    var len = (val / total) * c;
                    svg += '<circle cx="' + cx + '" cy="' + cy + '" r="' + r + '" fill="transparent" stroke="' + items[j].color + '" stroke-width="24" stroke-dasharray="' + len.toFixed(2) + ' ' + c.toFixed(2) + '" stroke-dashoffset="' + (-offset).toFixed(2) + '" transform="rotate(-90 ' + cx + ' ' + cy + ')"><title>' + esc(items[j].label) + ': ' + val + ' (' + Math.round((val / total) * 100) + '%)</title></circle>';
                    offset += len;
                }
                svg += '<text x="80" y="76" text-anchor="middle" font-size="20" font-weight="700" fill="#0f3c58">' + total + '</text>';
                svg += '<text x="80" y="95" text-anchor="middle" font-size="11" fill="#64748b">' + esc(centerLabel) + '</text>';
                svg += '</svg>';

                svg += '<div class="flex-fill" style="min-width: 170px;">';
                for (var k = 0; k < items.length; k++) {
                    var v = items[k].value || 0;
                    var pct = total > 0 ? Math.round((v / total) * 100) : 0;
                    svg += '<div class="d-flex justify-content-between align-items-center mb-2 small">';
                    svg += '<span class="d-flex align-items-center"><span style="width:11px;height:11px;border-radius:3px;display:inline-block;margin-right:7px;background:' + items[k].color + ';"></span>' + esc(items[k].label) + '</span>';
                    svg += '<span class="font-weight-bold text-dark">' + v + ' <span class="text-muted">(' + pct + '%)</span></span>';
                    svg += '</div>';
                }
                svg += '</div></div>';
                el.innerHTML = svg;
            }

            function renderHorizontalBars(containerId, items, defaultColor) {
                var el = document.getElementById(containerId);
                if (!el) return;
                if (!items || items.length === 0) {
                    el.innerHTML = '<div class="text-center text-muted py-4 small">No data available for the selected filter.</div>';
                    return;
                }
                var max = 1;
                for (var i = 0; i < items.length; i++) {
                    if ((items[i].value || 0) > max) max = items[i].value;
                }
                var html = '';
                for (var j = 0; j < items.length; j++) {
                    var val = items[j].value || 0;
                    var pct = Math.max(2, Math.round((val / max) * 100));
                    var color = items[j].color || defaultColor || '#0f5275';
                    html += '<div class="mb-2">';
                    html += '<div class="d-flex justify-content-between small mb-1"><span class="font-weight-bold text-dark">' + esc(items[j].label) + '</span><span class="font-weight-bold" style="color:' + color + ';">' + val + '</span></div>';
                    html += '<div style="height:10px;background:#eef2f7;border-radius:6px;overflow:hidden;"><div title="' + esc(items[j].label) + ': ' + val + '" style="height:100%;width:' + pct + '%;background:' + color + ';border-radius:6px;"></div></div>';
                    html += '</div>';
                }
                el.innerHTML = html;
            }

            function renderVerticalBars(containerId, items) {
                var el = document.getElementById(containerId);
                if (!el) return;
                if (!items || items.length === 0) {
                    el.innerHTML = '<div class="text-center text-muted py-4 small">No data available.</div>';
                    return;
                }
                var max = 1;
                for (var i = 0; i < items.length; i++) {
                    if ((items[i].value || 0) > max) max = items[i].value;
                }
                var w = 460, h = 185, padB = 34, padT = 22, barArea = h - padB - padT;
                var slot = w / items.length;
                var barW = Math.min(34, Math.max(16, slot - 12));
                var svg = '<div style="overflow-x:auto;"><svg viewBox="0 0 ' + w + ' ' + h + '" style="width:100%;max-height:210px;">';
                svg += '<line x1="8" y1="' + (h - padB) + '" x2="' + (w - 8) + '" y2="' + (h - padB) + '" stroke="#cbd5e1" stroke-width="1"/>';
                for (var j = 0; j < items.length; j++) {
                    var val = items[j].value || 0;
                    var bh = val > 0 ? Math.max(4, Math.round((val / max) * barArea)) : 0;
                    var x = Math.round(j * slot + (slot - barW) / 2);
                    var y = (h - padB) - bh;
                    var col = items[j].color || '#0284c7';
                    svg += '<rect x="' + x + '" y="' + y + '" width="' + barW + '" height="' + bh + '" rx="4" fill="' + col + '"><title>' + esc(items[j].label) + ': ' + val + '</title></rect>';
                    svg += '<text x="' + (x + barW / 2) + '" y="' + (y - 5) + '" text-anchor="middle" font-size="11" font-weight="700" fill="#1e293b">' + val + '</text>';
                    svg += '<text x="' + (x + barW / 2) + '" y="' + (h - 14) + '" text-anchor="middle" font-size="10" fill="#475569">' + esc(items[j].label) + '</text>';
                }
                svg += '</svg></div>';
                el.innerHTML = svg;
            }

            function initCharts() {
                var hdn = document.getElementById('<%= hdnChartsJson.ClientID %>');
                if (!hdn || !hdn.value) return;
                var data;
                try { data = JSON.parse(hdn.value); } catch (e) { return; }
                if (!data || !data.status) return;
                renderDonut('chartStatusContainer', data.status, 'Total Assets');
                renderDonut('chartWarrantyContainer', data.warranty, 'Assets');
                renderHorizontalBars('chartCategoryContainer', data.categories, '#0f5275');
                renderVerticalBars('chartAgeContainer', data.ages);
                renderHorizontalBars('chartBaseShipContainer', data.baseShips, '#0284c7');
                renderHorizontalBars('chartTopRepairsContainer', data.topRepairs, '#dc2626');
            }

            if (document.readyState === 'loading') {
                document.addEventListener('DOMContentLoaded', initCharts);
            } else {
                initCharts();
            }
        })();
    </script>
</asp:Content>
