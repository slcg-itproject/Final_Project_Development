<%@ Page Title="Kit Decision Support Dashboard - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Dashboard.aspx.cs" Inherits="CG_Dashboard.Kit_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .kpi-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            background: #ffffff;
            transition: transform 0.15s ease, box-shadow 0.15s ease;
        }
        .kpi-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 18px rgba(13, 59, 102, 0.1);
        }
        .kpi-value {
            font-size: 1.85rem;
            font-weight: 800;
            line-height: 1.15;
            color: #0d3b66;
        }
        .kpi-label {
            font-size: 0.78rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #5b738b;
        }
        .kpi-icon {
            width: 46px;
            height: 46px;
            border-radius: 10px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 1.25rem;
            color: #ffffff;
        }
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
        .kit-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.84rem;
            white-space: nowrap;
        }
        .kit-table td {
            vertical-align: middle !important;
            font-size: 0.87rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-chart-pie mr-2 text-info"></i>Kit Decision Support Dashboard
                </h3>
                <small class="text-muted">Real-time stock health, reorder alerts, today's movement, and pending actions</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Kit_Reports.aspx" class="btn btn-sm btn-info text-white font-weight-bold mr-2">
                    <i class="fas fa-file-alt mr-1"></i> Open Kit Reports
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

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert alert-danger shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server" />
        </asp:Panel>

        <!-- KPI SUMMARY ROW -->
        <div class="row mb-3">
            <div class="col-sm-6 col-xl-2 mb-3">
                <div class="card kpi-card shadow-sm h-100 p-3">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="kpi-label">Active Kit Items</div>
                            <div class="kpi-value mt-1"><asp:Label ID="lblActiveItems" runat="server" Text="0" /></div>
                        </div>
                        <span class="kpi-icon" style="background:#135a7c;"><i class="fas fa-boxes"></i></span>
                    </div>
                    <small class="text-muted mt-2 d-block">Registered catalog items</small>
                </div>
            </div>
            <div class="col-sm-6 col-xl-2 mb-3">
                <div class="card kpi-card shadow-sm h-100 p-3">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="kpi-label">Total Stock On Hand</div>
                            <div class="kpi-value mt-1"><asp:Label ID="lblTotalStock" runat="server" Text="0" /></div>
                        </div>
                        <span class="kpi-icon" style="background:#0d9488;"><i class="fas fa-warehouse"></i></span>
                    </div>
                    <small class="text-muted mt-2 d-block">New: <asp:Label ID="lblNewStock" runat="server" Text="0" /> | Used: <asp:Label ID="lblUsedStock" runat="server" Text="0" /></small>
                </div>
            </div>
            <div class="col-sm-6 col-xl-2 mb-3">
                <div class="card kpi-card shadow-sm h-100 p-3">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="kpi-label">Low / Re-Order Alerts</div>
                            <div class="kpi-value mt-1 text-danger"><asp:Label ID="lblLowStockCount" runat="server" Text="0" /></div>
                        </div>
                        <span class="kpi-icon" style="background:#dc2626;"><i class="fas fa-bell"></i></span>
                    </div>
                    <small class="text-muted mt-2 d-block">Items at or below reorder level</small>
                </div>
            </div>
            <div class="col-sm-6 col-xl-2 mb-3">
                <div class="card kpi-card shadow-sm h-100 p-3">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="kpi-label">Oncharged Today</div>
                            <div class="kpi-value mt-1 text-success"><asp:Label ID="lblTodayOncharge" runat="server" Text="0" /></div>
                        </div>
                        <span class="kpi-icon" style="background:#16a34a;"><i class="fas fa-truck-loading"></i></span>
                    </div>
                    <small class="text-muted mt-2 d-block">Units received today</small>
                </div>
            </div>
            <div class="col-sm-6 col-xl-2 mb-3">
                <div class="card kpi-card shadow-sm h-100 p-3">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="kpi-label">Issued Today</div>
                            <div class="kpi-value mt-1 text-warning"><asp:Label ID="lblTodayIssue" runat="server" Text="0" /></div>
                        </div>
                        <span class="kpi-icon" style="background:#d97706;"><i class="fas fa-user-check"></i></span>
                    </div>
                    <small class="text-muted mt-2 d-block">Units issued to personnel</small>
                </div>
            </div>
            <div class="col-sm-6 col-xl-2 mb-3">
                <div class="card kpi-card shadow-sm h-100 p-3">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="kpi-label">Pending Loss / Survey</div>
                            <div class="kpi-value mt-1 text-danger"><asp:Label ID="lblPendingLoss" runat="server" Text="0" /></div>
                        </div>
                        <span class="kpi-icon" style="background:#b91c1c;"><i class="fas fa-exclamation-triangle"></i></span>
                    </div>
                    <small class="text-muted mt-2 d-block">Reports awaiting action</small>
                </div>
            </div>
        </div>

        <!-- DECISION SUPPORT TABLES -->
        <div class="row">
            <div class="col-lg-7 mb-4">
                <div class="card kit-card shadow-sm h-100">
                    <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                        <span class="font-weight-bold text-primary">
                            <i class="fas fa-exclamation-circle text-danger mr-1"></i> Low Stock &amp; Re-Order Decision List
                        </span>
                        <a href="Kit_Oncharge.aspx" class="btn btn-sm btn-outline-primary font-weight-bold">Oncharge Stock</a>
                    </div>
                    <div class="card-body p-0 table-responsive">
                        <asp:GridView ID="gvLowStock" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                            EmptyDataText="All active kit items are above their Re-Order levels.">
                            <Columns>
                                <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-CssClass="text-nowrap" />
                                <asp:BoundField DataField="ItemName" HeaderText="Kit Item" ItemStyle-Font-Bold="true" />
                                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                                <asp:BoundField DataField="TotalOnHand" HeaderText="On Hand" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold text-danger" />
                                <asp:BoundField DataField="ReOrderLevel" HeaderText="Re-Order" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="UnitOfMeasure" HeaderText="UOM" ItemStyle-CssClass="text-center" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="col-lg-5 mb-4">
                <div class="card kit-card shadow-sm h-100">
                    <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                        <span class="font-weight-bold text-primary">
                            <i class="fas fa-clipboard-list text-warning mr-1"></i> Pending Loss / Damage Reports
                        </span>
                        <a href="Kit_Loss_Damage.aspx" class="btn btn-sm btn-outline-danger font-weight-bold">Manage</a>
                    </div>
                    <div class="card-body p-0 table-responsive">
                        <asp:GridView ID="gvPendingLoss" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                            EmptyDataText="No pending loss or damage reports.">
                            <Columns>
                                <asp:BoundField DataField="ReportNo" HeaderText="Report No" ItemStyle-Font-Bold="true" />
                                <asp:BoundField DataField="IncidentDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="IncidentType" HeaderText="Type" />
                                <asp:BoundField DataField="TotalQuantity" HeaderText="Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
