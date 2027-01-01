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
        <asp:HiddenField ID="hdnCadreChartJson" runat="server" Value="{}" />
        <asp:HiddenField ID="hdnDrilldownMode" runat="server" Value="" />

        <!-- TOP QUICK-ACCESS SUMMARY BUTTONS (OFFICERS, SAILORS, BASES, SHIPS) -->
        <div class="row mb-3">
            <div class="col-6 col-md-3 mb-2 mb-md-0">
                <asp:LinkButton ID="btnTopOfficers" runat="server" CssClass="cadre-kpi-link" CommandArgument="OFFICERS" OnClick="btnKpiCard_Click">
                    <div class="card shadow-sm cadre-kpi-card h-100" style="border-left: 4px solid #2563eb;">
                        <div class="card-body d-flex justify-content-between align-items-center py-2 px-3">
                            <div>
                                <div class="cadre-kpi-label mb-0">Officers</div>
                                <div class="cadre-kpi-value text-primary" style="font-size: 1.45rem;"><asp:Label ID="lblTopOfficersCount" runat="server" Text="0"></asp:Label></div>
                                <div class="cadre-kpi-sub">Click for details</div>
                            </div>
                            <span class="cadre-kpi-icon" style="width: 40px; height: 40px; font-size: 1.1rem; background: linear-gradient(135deg, #2563eb, #1d4ed8);">
                                <i class="fas fa-user-tie"></i>
                            </span>
                        </div>
                    </div>
                </asp:LinkButton>
            </div>
            <div class="col-6 col-md-3 mb-2 mb-md-0">
                <asp:LinkButton ID="btnTopSailors" runat="server" CssClass="cadre-kpi-link" CommandArgument="SAILORS" OnClick="btnKpiCard_Click">
                    <div class="card shadow-sm cadre-kpi-card h-100" style="border-left: 4px solid #059669;">
                        <div class="card-body d-flex justify-content-between align-items-center py-2 px-3">
                            <div>
                                <div class="cadre-kpi-label mb-0">Sailors</div>
                                <div class="cadre-kpi-value text-success" style="font-size: 1.45rem;"><asp:Label ID="lblTopSailorsCount" runat="server" Text="0"></asp:Label></div>
                                <div class="cadre-kpi-sub">Click for details</div>
                            </div>
                            <span class="cadre-kpi-icon" style="width: 40px; height: 40px; font-size: 1.1rem; background: linear-gradient(135deg, #059669, #047857);">
                                <i class="fas fa-users"></i>
                            </span>
                        </div>
                    </div>
                </asp:LinkButton>
            </div>
            <div class="col-6 col-md-3">
                <asp:LinkButton ID="btnTopBases" runat="server" CssClass="cadre-kpi-link" CommandArgument="ESTABLISHMENTS" OnClick="btnKpiCard_Click">
                    <div class="card shadow-sm cadre-kpi-card h-100" style="border-left: 4px solid #0d9488;">
                        <div class="card-body d-flex justify-content-between align-items-center py-2 px-3">
                            <div>
                                <div class="cadre-kpi-label mb-0">Bases</div>
                                <div class="cadre-kpi-value" style="font-size: 1.45rem; color: #0d9488;"><asp:Label ID="lblTopBasesCount" runat="server" Text="0"></asp:Label></div>
                                <div class="cadre-kpi-sub">Click for details</div>
                            </div>
                            <span class="cadre-kpi-icon" style="width: 40px; height: 40px; font-size: 1.1rem; background: linear-gradient(135deg, #0d9488, #0f766e);">
                                <i class="fas fa-building"></i>
                            </span>
                        </div>
                    </div>
                </asp:LinkButton>
            </div>
            <div class="col-6 col-md-3">
                <asp:LinkButton ID="btnTopShips" runat="server" CssClass="cadre-kpi-link" CommandArgument="SHIPS_CRAFT" OnClick="btnKpiCard_Click">
                    <div class="card shadow-sm cadre-kpi-card h-100" style="border-left: 4px solid #0284c7;">
                        <div class="card-body d-flex justify-content-between align-items-center py-2 px-3">
                            <div>
                                <div class="cadre-kpi-label mb-0">Ships</div>
                                <div class="cadre-kpi-value text-primary" style="font-size: 1.45rem;"><asp:Label ID="lblTopShipsCount" runat="server" Text="0"></asp:Label></div>
                                <div class="cadre-kpi-sub">Click for details</div>
                            </div>
                            <span class="cadre-kpi-icon" style="width: 40px; height: 40px; font-size: 1.1rem; background: linear-gradient(135deg, #0284c7, #0369a1);">
                                <i class="fas fa-ship"></i>
                            </span>
                        </div>
                    </div>
                </asp:LinkButton>
            </div>
        </div>

        <!-- LIVE DECISION SUPPORT ANALYTICS -->
        <div class="card shadow-sm cadre-section-card mb-4 bg-white">
            <div class="card-body p-3">
                <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap">
                    <strong class="text-dark"><i class="fas fa-chart-pie mr-2 text-primary"></i>Decision Support Visual Analytics</strong>
                    <span class="badge badge-success px-2 py-1"><i class="fas fa-check-circle mr-1"></i> Live SLCG_HRMS Data</span>
                </div>
                <div class="row">
                    <div class="col-lg-5 mb-3 mb-lg-0">
                        <div class="border rounded p-3 bg-light h-100">
                            <div class="small font-weight-bold text-secondary mb-2">Top Stations / Units Strength</div>
                            <div id="chartStationsHost"></div>
                        </div>
                    </div>
                    <div class="col-lg-3 mb-3 mb-lg-0">
                        <div class="border rounded p-3 bg-light h-100 text-center">
                            <div class="small font-weight-bold text-secondary mb-2">Officer : Sailor &amp; Gender Split</div>
                            <div id="chartSplitHost"></div>
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <div class="border rounded p-3 bg-light h-100">
                            <div class="small font-weight-bold text-secondary mb-2">Top Rank / Rate Strength</div>
                            <div id="chartRanksHost"></div>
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
                                    <asp:BoundField DataField="ContactNo" HeaderText="Contact No" ItemStyle-CssClass="text-nowrap" />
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

    <script>
        (function () {
            var hdn = document.getElementById('<%= hdnCadreChartJson.ClientID %>');
            if (!hdn || !hdn.value) return;
            var data;
            try { data = JSON.parse(hdn.value); } catch (e) { return; }
            if (!data || !data.totals) return;

            function esc(s) {
                return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
            }
            function shortLabel(s, maxLen) {
                s = String(s || '');
                return s.length > maxLen ? s.substring(0, maxLen - 1) + '…' : s;
            }

            // 1. Stations Bar Chart
            var stHost = document.getElementById('chartStationsHost');
            if (stHost && data.stations) {
                if (data.stations.length === 0) {
                    stHost.innerHTML = '<div class="text-muted small py-4 text-center">No station data for selected filter.</div>';
                } else {
                    var maxSt = Math.max.apply(null, data.stations.map(function (x) { return x.total; })) || 1;
                    var w = 380, h = 165, baseY = 132, maxBarH = 100;
                    var step = Math.floor((w - 30) / data.stations.length);
                    var barW = Math.min(34, Math.max(18, step - 14));
                    var bars = '';
                    data.stations.forEach(function (s, i) {
                        var bh = Math.max(4, Math.round((s.total / maxSt) * maxBarH));
                        var x = 22 + i * step + Math.floor((step - barW) / 2);
                        var y = baseY - bh;
                        var color = i % 2 === 0 ? '#0284c7' : '#0d9488';
                        bars += '<rect x="' + x + '" y="' + y + '" width="' + barW + '" height="' + bh + '" rx="4" fill="' + color + '"><title>' + esc(s.name) + ': ' + s.total + ' (' + s.officers + ' Off, ' + s.sailors + ' Sail)</title></rect>';
                        bars += '<text x="' + (x + barW / 2) + '" y="' + (y - 4) + '" font-size="9.5" font-weight="700" text-anchor="middle" fill="#0f2942">' + s.total + '</text>';
                        bars += '<text x="' + (x + barW / 2) + '" y="148" font-size="8.5" text-anchor="middle" fill="#475569">' + esc(shortLabel(s.name.replace('SLCG ', '').replace('CG ', ''), 9)) + '</text>';
                    });
                    stHost.innerHTML = '<svg viewBox="0 0 ' + w + ' ' + h + '" width="100%" height="165"><line x1="15" y1="' + baseY + '" x2="' + (w - 10) + '" y2="' + baseY + '" stroke="#cbd5e1" stroke-width="1.5" />' + bars + '</svg>';
                }
            }

            // 2. Officer : Sailor & Gender Split Donut
            var spHost = document.getElementById('chartSplitHost');
            if (spHost) {
                var t = data.totals;
                var total = t.total || 0;
                var circ = 2 * Math.PI * 44;
                var offLen = total > 0 ? (t.officers / total) * circ : 0;
                var ratio = t.officers > 0 ? ('1 : ' + (t.sailors / t.officers).toFixed(1)) : ('0 : ' + t.sailors);
                spHost.innerHTML =
                    '<svg viewBox="0 0 160 130" width="100%" height="130">' +
                    '<circle cx="80" cy="65" r="44" fill="none" stroke="#059669" stroke-width="18" />' +
                    '<circle cx="80" cy="65" r="44" fill="none" stroke="#0284c7" stroke-width="18" stroke-dasharray="' + offLen.toFixed(1) + ' ' + circ.toFixed(1) + '" transform="rotate(-90 80 65)" />' +
                    '<text x="80" y="63" font-size="12" font-weight="800" text-anchor="middle" fill="#0f2942">' + esc(ratio) + '</text>' +
                    '<text x="80" y="77" font-size="8.5" text-anchor="middle" fill="#64748b">Off : Sail</text>' +
                    '</svg>' +
                    '<div class="d-flex justify-content-around small font-weight-bold mt-1">' +
                    '<span style="color:#0284c7;">Off: ' + t.officers + '</span>' +
                    '<span style="color:#059669;">Sail: ' + t.sailors + '</span>' +
                    '</div>' +
                    '<div class="d-flex justify-content-around small text-muted">' +
                    '<span>Male: ' + t.males + '</span>' +
                    '<span>Female: ' + t.females + '</span>' +
                    '</div>';
            }

            // 3. Top Ranks Bar Chart
            var rkHost = document.getElementById('chartRanksHost');
            if (rkHost && data.ranks) {
                if (data.ranks.length === 0) {
                    rkHost.innerHTML = '<div class="text-muted small py-4 text-center">No rank data for selected filter.</div>';
                } else {
                    var maxRk = Math.max.apply(null, data.ranks.map(function (x) { return x.total; })) || 1;
                    var rw = 320, rh = 165, rBaseY = 132, rMaxH = 100;
                    var rStep = Math.floor((rw - 24) / data.ranks.length);
                    var rBarW = Math.min(30, Math.max(16, rStep - 12));
                    var rBars = '';
                    data.ranks.forEach(function (rk, i) {
                        var bh = Math.max(4, Math.round((rk.total / maxRk) * rMaxH));
                        var x = 16 + i * rStep + Math.floor((rStep - rBarW) / 2);
                        var y = rBaseY - bh;
                        rBars += '<rect x="' + x + '" y="' + y + '" width="' + rBarW + '" height="' + bh + '" rx="4" fill="#7c3aed"><title>' + esc(rk.name) + ': ' + rk.total + '</title></rect>';
                        rBars += '<text x="' + (x + rBarW / 2) + '" y="' + (y - 4) + '" font-size="9.5" font-weight="700" text-anchor="middle" fill="#0f2942">' + rk.total + '</text>';
                        rBars += '<text x="' + (x + rBarW / 2) + '" y="148" font-size="8" text-anchor="middle" fill="#475569">' + esc(shortLabel(rk.name, 8)) + '</text>';
                    });
                    rkHost.innerHTML = '<svg viewBox="0 0 ' + rw + ' ' + rh + '" width="100%" height="165"><line x1="10" y1="' + rBaseY + '" x2="' + (rw - 10) + '" y2="' + rBaseY + '" stroke="#cbd5e1" stroke-width="1.5" />' + rBars + '</svg>';
                }
            }

            // 4. Real-time search inside Drilldown Modal
            var txtModal = document.getElementById('<%= txtModalSearch.ClientID %>');
            var hdnMode = document.getElementById('<%= hdnDrilldownMode.ClientID %>');
            var ddlAvail = document.getElementById('<%= ddlAvailability.ClientID %>');
            var ddlBase = document.getElementById('<%= ddlBaseFilter.ClientID %>');
            var ddlCat = document.getElementById('<%= ddlCategoryFilter.ClientID %>');
            var gvPers = document.getElementById('<%= gvModalPersonnel.ClientID %>');
            var gvRatio = document.getElementById('<%= gvModalRatio.ClientID %>');
            var lblSub = document.getElementById('<%= lblModalSubtitle.ClientID %>');
            if (txtModal && hdnMode && (gvPers || gvRatio)) {
                var mTimer = null;
                var mCtrl = null;
                function runModalLiveSearch() {
                    if (mCtrl) mCtrl.abort();
                    mCtrl = typeof AbortController !== 'undefined' ? new AbortController() : null;
                    var url = 'Cadre_Details.aspx?ajax=modal' +
                        '&mode=' + encodeURIComponent(hdnMode.value || 'ALL') +
                        '&q=' + encodeURIComponent(txtModal.value.trim()) +
                        '&avail=' + encodeURIComponent(ddlAvail ? ddlAvail.value : 'ACTIVE_SLCG') +
                        '&base=' + encodeURIComponent(ddlBase ? ddlBase.value : '') +
                        '&cat=' + encodeURIComponent(ddlCat ? ddlCat.value : 'ALL');

                    fetch(url, mCtrl ? { signal: mCtrl.signal } : {})
                        .then(function (r) { return r.json(); })
                        .then(function (res) {
                            if (!res || !res.ok) return;
                            var tbl = res.kind === 'ratio' ? gvRatio : gvPers;
                            if (!tbl) return;
                            var tbody = tbl.querySelector('tbody');
                            if (!tbody) return;
                            var firstTr = tbody.querySelector('tr');
                            var headerTr = (firstTr && firstTr.querySelector('th')) ? firstTr : null;
                            tbody.innerHTML = '';
                            if (headerTr) tbody.appendChild(headerTr);

                            var rows = res.rows || [];
                            if (lblSub) {
                                lblSub.textContent = 'Showing ' + rows.length + ' matching record(s)' + (rows.length === 500 ? ' (top 500 shown — refine search to narrow)' : '');
                            }
                            if (rows.length === 0) {
                                var cols = res.kind === 'ratio' ? 6 : 9;
                                var emptyTr = document.createElement('tr');
                                emptyTr.innerHTML = '<td colspan="' + cols + '" class="text-center py-4 text-muted">No matching records found.</td>';
                                tbody.appendChild(emptyTr);
                                return;
                            }

                            rows.forEach(function (r) {
                                var tr = document.createElement('tr');
                                if (res.kind === 'ratio') {
                                    tr.innerHTML =
                                        '<td class="font-weight-bold text-dark">' + esc(r.BaseName) + '</td>' +
                                        '<td class="text-right font-weight-bold text-primary">' + esc(r.ColA) + '</td>' +
                                        '<td class="text-right font-weight-bold text-success">' + esc(r.ColB) + '</td>' +
                                        '<td class="text-right font-weight-bold">' + esc(r.TotalCount) + '</td>' +
                                        '<td class="text-center font-weight-bold text-info">' + esc(r.RatioText) + '</td>' +
                                        '<td class="text-center small text-muted">' + esc(r.PctText) + '</td>';
                                } else {
                                    var badgeCls = r.Category === 'Officer' ? 'badge badge-primary' : 'badge badge-success';
                                    tr.innerHTML =
                                        '<td class="font-weight-bold text-primary text-nowrap">' + esc(r.OfficialNo) + '</td>' +
                                        '<td class="font-weight-bold">' + esc(r.FullName) + '</td>' +
                                        '<td class="text-nowrap">' + esc(r.RankRate) + '</td>' +
                                        '<td class="text-center"><span class="' + badgeCls + '">' + esc(r.Category) + '</span></td>' +
                                        '<td>' + esc(r.BranchName) + '</td>' +
                                        '<td>' + esc(r.Gender) + '</td>' +
                                        '<td>' + esc(r.BaseName) + '</td>' +
                                        '<td>' + esc(r.StationName) + '</td>' +
                                        '<td class="text-nowrap">' + esc(r.ContactNo) + '</td>';
                                }
                                tbody.appendChild(tr);
                            });
                        })
                        .catch(function (err) {
                            if (err && err.name === 'AbortError') return;
                        });
                }
                txtModal.addEventListener('input', function () {
                    clearTimeout(mTimer);
                    mTimer = setTimeout(runModalLiveSearch, 180);
                });
            }
        })();
    </script>
</asp:Content>
