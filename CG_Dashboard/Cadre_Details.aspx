<%@ Page Title="Cadre Details - Decision Support Dashboard" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Cadre_Details.aspx.cs" Inherits="CG_Dashboard.Cadre_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .cadre-kpi-card {
            border-radius: 12px;
            border: 1px solid #d9e4eb;
            background: #ffffff;
            transition: transform 0.15s ease, box-shadow 0.15s ease, border-color 0.15s ease;
            cursor: pointer;
        }
        .cadre-kpi-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 0.5rem 1rem rgba(16, 44, 69, 0.14) !important;
            border-color: #135a7c;
        }
        .cadre-kpi-link {
            text-decoration: none !important;
            color: inherit !important;
            display: block;
            height: 100%;
        }
        .cadre-kpi-label {
            font-size: 0.74rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #64748b;
        }
        .cadre-kpi-value {
            font-size: 1.75rem;
            font-weight: 800;
            line-height: 1.15;
            color: #0f2942;
        }
        .cadre-kpi-sub {
            font-size: 0.8rem;
            color: #475569;
        }
        .cadre-kpi-icon {
            width: 44px;
            height: 44px;
            border-radius: 10px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 1.2rem;
            color: #fff;
        }
        .ratio-bar-track {
            height: 14px;
            border-radius: 999px;
            overflow: hidden;
            background: #e2e8f0;
            display: flex;
        }
        .ratio-bar-seg {
            height: 100%;
            transition: width 0.3s ease;
        }
        .mini-bar-track {
            height: 7px;
            border-radius: 999px;
            background: #e2e8f0;
            overflow: hidden;
            min-width: 70px;
        }
        .mini-bar-fill {
            height: 100%;
            border-radius: 999px;
        }
        .cadre-table-scroll {
            max-height: 430px;
            overflow-y: auto;
        }
        .cadre-table-scroll thead th {
            position: sticky;
            top: 0;
            z-index: 2;
            background: #f8fafc !important;
            border-bottom: 2px solid #cbd5e1 !important;
            font-size: 0.78rem;
            text-transform: uppercase;
            color: #334155;
        }
        .cadre-section-card {
            border-radius: 12px;
            border: 1px solid #d9e4eb;
            overflow: hidden;
        }
        .cadre-preview-wrap {
            position: relative;
            border-radius: 12px;
            border: 1px dashed #94a3b8;
            background: #ffffff;
            overflow: hidden;
        }
        .cadre-preview-content {
            opacity: 0.42;
            filter: grayscale(15%);
            pointer-events: none;
            user-select: none;
        }
        .cadre-watermark-overlay {
            position: absolute;
            inset: 0;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            z-index: 5;
            background: rgba(248, 250, 252, 0.25);
            text-align: center;
            padding: 1.5rem;
        }
        .cadre-watermark-stamp {
            border: 3px solid rgba(15, 76, 129, 0.45);
            color: rgba(15, 76, 129, 0.72);
            background: rgba(255, 255, 255, 0.88);
            padding: 0.65rem 1.75rem;
            border-radius: 10px;
            font-weight: 800;
            font-size: 1.05rem;
            letter-spacing: 0.08em;
            text-transform: uppercase;
            box-shadow: 0 6px 20px rgba(15, 41, 66, 0.1);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-4">
        <!-- HEADER -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-users-cog mr-2 text-info"></i>Cadre Details &amp; Strength Decision Support Dashboard
                </h3>
                <small class="text-muted">Live personnel complement analysis from SLCG HRMS (Base/Ship, Rank/Rate, Officer:Sailor &amp; Male:Female ratios)</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Analysis_Dashboard_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Analysis &amp; Dashboard">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Analysis &amp; Dashboard
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-database text-primary mr-1"></i> Source: SLCG_HRMS
                </span>
            </div>
        </div>

        <asp:Literal ID="litAlert" runat="server"></asp:Literal>

        <!-- UNDER DEVELOPMENT NOTICE -->
        <div class="alert alert-info border-info shadow-sm d-flex align-items-center mb-3" role="alert" style="border-radius: 10px;">
            <i class="fas fa-tools fa-lg mr-3 text-info"></i>
            <div>
                <strong class="d-block">System Under Development &amp; Data Calibration Notice</strong>
                <span class="small">This Decision Support Dashboard is currently under active development. Displayed figures are preliminary previews from SLCG HRMS and are undergoing verification before final release.</span>
            </div>
        </div>

        <!-- WATERMARKED ANALYSIS GRAPHS PREVIEW -->
        <div class="cadre-preview-wrap shadow-sm mb-4">
            <div class="cadre-watermark-overlay">
                <div class="cadre-watermark-stamp mb-2">
                    <i class="fas fa-chart-area mr-2"></i>Analysis Graphs Preview &middot; Under Development
                </div>
                <small class="font-weight-bold text-secondary bg-white px-3 py-1 rounded border">
                    Interactive charts (Base/Ship Strength, Officer:Sailor &amp; Gender Ratios, Rank Distribution) will be enabled upon final data verification
                </small>
            </div>
            <div class="cadre-preview-content p-3">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <strong class="text-dark"><i class="fas fa-chart-pie mr-2 text-primary"></i>Decision Support Visual Analytics (Sample Output Preview)</strong>
                    <span class="badge badge-secondary">Preview Layout</span>
                </div>
                <div class="row">
                    <div class="col-lg-5 mb-3 mb-lg-0">
                        <div class="border rounded p-3 bg-light h-100">
                            <div class="small font-weight-bold text-secondary mb-2">Base / Ship-wise Strength Comparison</div>
                            <svg viewBox="0 0 360 150" width="100%" height="150" xmlns="http://www.w3.org/2000/svg">
                                <line x1="35" y1="125" x2="345" y2="125" stroke="#cbd5e1" stroke-width="1.5" />
                                <rect x="48" y="20" width="32" height="105" rx="4" fill="#0284c7" />
                                <rect x="98" y="55" width="32" height="70" rx="4" fill="#0284c7" />
                                <rect x="148" y="75" width="32" height="50" rx="4" fill="#0d9488" />
                                <rect x="198" y="88" width="32" height="37" rx="4" fill="#0d9488" />
                                <rect x="248" y="96" width="32" height="29" rx="4" fill="#0284c7" />
                                <rect x="298" y="104" width="32" height="21" rx="4" fill="#0d9488" />
                                <text x="64" y="140" font-size="9" text-anchor="middle" fill="#475569">Rohana</text>
                                <text x="114" y="140" font-size="9" text-anchor="middle" fill="#475569">Waruna</text>
                                <text x="164" y="140" font-size="9" text-anchor="middle" fill="#475569">Suraksha</text>
                                <text x="214" y="140" font-size="9" text-anchor="middle" fill="#475569">Jayesagara</text>
                                <text x="264" y="140" font-size="9" text-anchor="middle" fill="#475569">RDER</text>
                                <text x="314" y="140" font-size="9" text-anchor="middle" fill="#475569">Craft</text>
                            </svg>
                        </div>
                    </div>
                    <div class="col-lg-3 mb-3 mb-lg-0">
                        <div class="border rounded p-3 bg-light h-100 text-center">
                            <div class="small font-weight-bold text-secondary mb-2">Officer : Sailor &amp; Gender Split</div>
                            <svg viewBox="0 0 160 150" width="100%" height="150" xmlns="http://www.w3.org/2000/svg">
                                <circle cx="80" cy="72" r="46" fill="none" stroke="#059669" stroke-width="20" />
                                <circle cx="80" cy="72" r="46" fill="none" stroke="#0284c7" stroke-width="20" stroke-dasharray="32 260" stroke-dashoffset="0" />
                                <text x="80" y="70" font-size="12" font-weight="bold" text-anchor="middle" fill="#0f2942">1 : 11</text>
                                <text x="80" y="85" font-size="9" text-anchor="middle" fill="#64748b">Off : Sail</text>
                            </svg>
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <div class="border rounded p-3 bg-light h-100">
                            <div class="small font-weight-bold text-secondary mb-2">Rank / Rate Strength Trend</div>
                            <svg viewBox="0 0 280 150" width="100%" height="150" xmlns="http://www.w3.org/2000/svg">
                                <line x1="20" y1="125" x2="265" y2="125" stroke="#cbd5e1" stroke-width="1.5" />
                                <polyline fill="none" stroke="#7c3aed" stroke-width="3" points="30,35 75,65 120,72 165,95 210,108 255,115" />
                                <circle cx="30" cy="35" r="4" fill="#7c3aed" />
                                <circle cx="75" cy="65" r="4" fill="#7c3aed" />
                                <circle cx="120" cy="72" r="4" fill="#7c3aed" />
                                <circle cx="165" cy="95" r="4" fill="#7c3aed" />
                                <circle cx="210" cy="108" r="4" fill="#7c3aed" />
                                <circle cx="255" cy="115" r="4" fill="#7c3aed" />
                                <text x="30" y="140" font-size="9" text-anchor="middle" fill="#475569">L/R</text>
                                <text x="75" y="140" font-size="9" text-anchor="middle" fill="#475569">A/R</text>
                                <text x="120" y="140" font-size="9" text-anchor="middle" fill="#475569">P/O</text>
                                <text x="165" y="140" font-size="9" text-anchor="middle" fill="#475569">CPO</text>
                                <text x="210" y="140" font-size="9" text-anchor="middle" fill="#475569">LCDR</text>
                                <text x="255" y="140" font-size="9" text-anchor="middle" fill="#475569">LT</text>
                            </svg>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- FILTER BAR -->
        <div class="card shadow-sm cadre-section-card mb-4">
            <div class="card-body bg-light py-3">
                <div class="row align-items-end">
                    <div class="col-md-3 mb-2 mb-md-0">
                        <label class="font-weight-bold small text-secondary mb-1">Availability Scope</label>
                        <asp:DropDownList ID="ddlAvailability" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Value="ACTIVE_SLCG" Selected="True">Active Service SLCG</asp:ListItem>
                            <asp:ListItem Value="INACTIVE_SLCG">Inactive Service SLCG</asp:ListItem>
                            <asp:ListItem Value="ALL">All Records (Active &amp; Inactive)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4 mb-2 mb-md-0">
                        <label class="font-weight-bold small text-secondary mb-1">Base / Ship Filter</label>
                        <asp:DropDownList ID="ddlBaseFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-2 mb-md-0">
                        <label class="font-weight-bold small text-secondary mb-1">Personnel Category</label>
                        <asp:DropDownList ID="ddlCategoryFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Value="ALL" Selected="True">All (Officers &amp; Sailors)</asp:ListItem>
                            <asp:ListItem Value="OFFICER">Officers Only</asp:ListItem>
                            <asp:ListItem Value="SAILOR">Sailors Only</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 d-flex">
                        <asp:LinkButton ID="btnRefresh" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold btn-block mr-1" OnClick="btnRefresh_Click">
                            <i class="fas fa-sync-alt mr-1"></i> Refresh
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnResetFilters" runat="server" CssClass="btn btn-outline-secondary btn-sm font-weight-bold" OnClick="btnResetFilters_Click" ToolTip="Reset Filters">
                            <i class="fas fa-undo"></i>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>

        <!-- STATION-WISE BREAKDOWN -->
        <div class="card shadow-sm cadre-section-card mb-4">
            <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                <strong><i class="fas fa-map-marked-alt mr-2"></i>Station / Unit-wise Complement</strong>
                <small class="opacity-75"><asp:Label ID="lblStationTableBadge" runat="server" Text="0 Stations"></asp:Label></small>
            </div>
            <div class="card-body p-0 cadre-table-scroll" style="max-height: 360px;">
                <asp:GridView ID="gvStationWise" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                    <Columns>
                        <asp:BoundField DataField="StationName" HeaderText="Station / Unit" ItemStyle-CssClass="font-weight-bold text-dark" />
                        <asp:BoundField DataField="Officers" HeaderText="Officers" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right text-primary font-weight-bold" />
                        <asp:BoundField DataField="Sailors" HeaderText="Sailors" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right text-success font-weight-bold" />
                        <asp:BoundField DataField="MaleCount" HeaderText="Male" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="FemaleCount" HeaderText="Female" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="TotalCount" HeaderText="Total" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold" />
                        <asp:BoundField DataField="RatioText" HeaderText="Off : Sail" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center small text-info font-weight-bold" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-4 text-muted">No Station / Unit complement data available.</div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>

        <!-- UNIT TYPE SPEED BUTTONS (SHIPS/CRAFT & ESTABLISHMENTS) -->
        <div class="row mb-3">
            <div class="col-md-6 mb-3 mb-md-0">
                <asp:LinkButton ID="btnSpeedShipsCraft" runat="server" CssClass="cadre-kpi-link" CommandArgument="SHIPS_CRAFT" OnClick="btnKpiCard_Click">
                    <div class="card shadow-sm cadre-kpi-card h-100" style="border-left: 4px solid #0284c7;">
                        <div class="card-body d-flex justify-content-between align-items-center py-3">
                            <div>
                                <div class="cadre-kpi-label mb-1">Ships / Craft</div>
                                <div class="cadre-kpi-value text-primary"><asp:Label ID="lblShipsCraftTotal" runat="server" Text="0"></asp:Label></div>
                                <div class="cadre-kpi-sub mt-1"><asp:Label ID="lblShipsCraftSub" runat="server" Text="0 Ships/Craft | Click for details"></asp:Label></div>
                            </div>
                            <span class="cadre-kpi-icon" style="background: linear-gradient(135deg, #0284c7, #0369a1);">
                                <i class="fas fa-ship"></i>
                            </span>
                        </div>
                    </div>
                </asp:LinkButton>
            </div>
            <div class="col-md-6">
                <asp:LinkButton ID="btnSpeedEstablishments" runat="server" CssClass="cadre-kpi-link" CommandArgument="ESTABLISHMENTS" OnClick="btnKpiCard_Click">
                    <div class="card shadow-sm cadre-kpi-card h-100" style="border-left: 4px solid #0d9488;">
                        <div class="card-body d-flex justify-content-between align-items-center py-3">
                            <div>
                                <div class="cadre-kpi-label mb-1">Establishments</div>
                                <div class="cadre-kpi-value" style="color: #0d9488;"><asp:Label ID="lblEstablishmentsTotal" runat="server" Text="0"></asp:Label></div>
                                <div class="cadre-kpi-sub mt-1"><asp:Label ID="lblEstablishmentsSub" runat="server" Text="0 Establishments | Click for details"></asp:Label></div>
                            </div>
                            <span class="cadre-kpi-icon" style="background: linear-gradient(135deg, #0d9488, #0f766e);">
                                <i class="fas fa-building"></i>
                            </span>
                        </div>
                    </div>
                </asp:LinkButton>
            </div>
        </div>

        <!-- VISUAL RATIO OVERVIEW -->
        <div class="row mb-4">
            <div class="col-lg-6 mb-3 mb-lg-0">
                <div class="card shadow-sm cadre-section-card h-100">
                    <div class="card-header bg-white py-2 border-bottom">
                        <strong class="text-dark"><i class="fas fa-chart-bar mr-2 text-primary"></i>Officer : Sailor Complement</strong>
                    </div>
                    <div class="card-body">
                        <div class="ratio-bar-track mb-3">
                            <div id="barOfficerSeg" runat="server" class="ratio-bar-seg bg-primary" style="width: 0%;"></div>
                            <div id="barSailorSeg" runat="server" class="ratio-bar-seg bg-success" style="width: 0%;"></div>
                        </div>
                        <div class="d-flex justify-content-between small mb-2">
                            <span><i class="fas fa-square text-primary mr-1"></i> <strong>Officers:</strong> <asp:Label ID="lblRatioOffCount" runat="server" Text="0"></asp:Label></span>
                            <span class="font-weight-bold text-primary"><asp:Label ID="lblRatioOffPct" runat="server" Text="0%"></asp:Label></span>
                        </div>
                        <div class="d-flex justify-content-between small mb-3">
                            <span><i class="fas fa-square text-success mr-1"></i> <strong>Sailors:</strong> <asp:Label ID="lblRatioSailCount" runat="server" Text="0"></asp:Label></span>
                            <span class="font-weight-bold text-success"><asp:Label ID="lblRatioSailPct" runat="server" Text="0%"></asp:Label></span>
                        </div>
                        <div class="p-2 bg-light rounded small text-muted border">
                            <strong>Ratio:</strong> <asp:Label ID="lblRatioOffSailDetail" runat="server" Text="-"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-6">
                <div class="card shadow-sm cadre-section-card h-100">
                    <div class="card-header bg-white py-2 border-bottom">
                        <strong class="text-dark"><i class="fas fa-venus-mars mr-2" style="color: #7c3aed;"></i>Male : Female Complement</strong>
                    </div>
                    <div class="card-body">
                        <div class="ratio-bar-track mb-3">
                            <div id="barMaleSeg" runat="server" class="ratio-bar-seg" style="width: 0%; background-color: #2563eb;"></div>
                            <div id="barFemaleSeg" runat="server" class="ratio-bar-seg" style="width: 0%; background-color: #db2777;"></div>
                        </div>
                        <div class="d-flex justify-content-between small mb-2">
                            <span><i class="fas fa-square mr-1" style="color: #2563eb;"></i> <strong>Male:</strong> <asp:Label ID="lblMaleCount" runat="server" Text="0"></asp:Label></span>
                            <span class="font-weight-bold" style="color: #2563eb;"><asp:Label ID="lblMalePct" runat="server" Text="0%"></asp:Label></span>
                        </div>
                        <div class="d-flex justify-content-between small mb-3">
                            <span><i class="fas fa-square mr-1" style="color: #db2777;"></i> <strong>Female:</strong> <asp:Label ID="lblFemaleCount" runat="server" Text="0"></asp:Label></span>
                            <span class="font-weight-bold" style="color: #db2777;"><asp:Label ID="lblFemalePct" runat="server" Text="0%"></asp:Label></span>
                        </div>
                        <div class="p-2 bg-light rounded small text-muted border">
                            <strong>Ratio:</strong> <asp:Label ID="lblRatioGenderDetail" runat="server" Text="-"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- DRILL-DOWN DETAILS MODAL -->
        <div id="pnlDrilldownModal" runat="server" visible="false" style="position: fixed; inset: 0; background: rgba(15, 23, 42, 0.58); z-index: 1055; overflow-y: auto; padding: 2rem 1rem;">
            <div class="modal-dialog modal-xl" style="max-width: 1140px; margin: 0 auto;">
                <div class="modal-content shadow-lg border-0" style="border-radius: 12px; overflow: hidden;">
                    <div class="modal-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                        <h5 class="modal-title font-weight-bold mb-0">
                            <i class="fas fa-list-ul mr-2"></i><asp:Label ID="lblModalTitle" runat="server" Text="Complement Details"></asp:Label>
                        </h5>
                        <asp:LinkButton ID="btnCloseModalX" runat="server" CssClass="btn btn-sm btn-outline-light font-weight-bold" OnClick="btnCloseModal_Click" CausesValidation="false">
                            <i class="fas fa-times"></i>
                        </asp:LinkButton>
                    </div>
                    <div class="modal-body bg-light">
                        <div class="d-flex flex-wrap justify-content-between align-items-center mb-3">
                            <div class="small text-muted font-weight-bold">
                                <asp:Label ID="lblModalSubtitle" runat="server"></asp:Label>
                            </div>
                            <asp:Panel ID="pnlModalSearch" runat="server" DefaultButton="btnModalSearch" CssClass="d-flex align-items-center mt-2 mt-md-0">
                                <asp:TextBox ID="txtModalSearch" runat="server" CssClass="form-control form-control-sm mr-1" style="width: 240px;" placeholder="Filter Official No, Name, Rank, Base..."></asp:TextBox>
                                <asp:LinkButton ID="btnModalSearch" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold" OnClick="btnModalSearch_Click">
                                    <i class="fas fa-search mr-1"></i> Filter
                                </asp:LinkButton>
                            </asp:Panel>
                        </div>

                        <div class="table-responsive bg-white border rounded" style="max-height: 480px; overflow-y: auto;">
                            <asp:GridView ID="gvModalPersonnel" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0" Visible="false">
                                <Columns>
                                    <asp:BoundField DataField="OfficialNo" HeaderText="Official No" ItemStyle-CssClass="font-weight-bold text-primary text-nowrap" />
                                    <asp:BoundField DataField="FullName" HeaderText="Name" ItemStyle-CssClass="font-weight-bold" />
                                    <asp:BoundField DataField="RankRate" HeaderText="Rank / Rate" ItemStyle-CssClass="text-nowrap" />
                                    <asp:TemplateField HeaderText="Category" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToString(Eval("Category")) == "Officer" ? "badge badge-primary" : "badge badge-success" %>'>
                                                <%# Eval("Category") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="BranchName" HeaderText="Branch" />
                                    <asp:BoundField DataField="Gender" HeaderText="Gender" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="BaseName" HeaderText="Base / Ship" />
                                    <asp:BoundField DataField="StationName" HeaderText="Station" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No matching personnel records found.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>

                            <asp:GridView ID="gvModalRatio" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0" Visible="false">
                                <Columns>
                                    <asp:BoundField DataField="BaseName" HeaderText="Base / Ship" ItemStyle-CssClass="font-weight-bold text-dark" />
                                    <asp:BoundField DataField="ColA" HeaderText="Count A" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary" />
                                    <asp:BoundField DataField="ColB" HeaderText="Count B" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold text-success" />
                                    <asp:BoundField DataField="TotalCount" HeaderText="Total" DataFormatString="{0:N0}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold" />
                                    <asp:BoundField DataField="RatioText" HeaderText="Ratio" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center font-weight-bold text-info" />
                                    <asp:BoundField DataField="PctText" HeaderText="Breakdown %" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center small text-muted" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No ratio breakdown available.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="modal-footer bg-white py-2">
                        <asp:LinkButton ID="btnCloseModalFooter" runat="server" CssClass="btn btn-secondary btn-sm font-weight-bold" OnClick="btnCloseModal_Click" CausesValidation="false">
                            Close
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
