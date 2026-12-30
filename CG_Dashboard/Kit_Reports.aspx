<%@ Page Title="Kit Reports - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Reports.aspx.cs" Inherits="CG_Dashboard.Kit_Reports" MaintainScrollPositionOnPostback="true" %>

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
        .kit-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.83rem;
            white-space: nowrap;
        }
        .kit-table td {
            vertical-align: middle !important;
            font-size: 0.86rem;
        }
        .report-stat-box {
            border-radius: 10px;
            border: 1px solid #d5e2ec;
            background: #f8fbfe;
            padding: 0.75rem 1rem;
        }
        .report-stat-num {
            font-size: 1.45rem;
            font-weight: 800;
            line-height: 1.1;
        }
        @media print {
            .no-print, .navbar, .sidebar, .kit-tabs {
                display: none !important;
            }
            .kit-card {
                border: none !important;
                box-shadow: none !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3 no-print">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-file-alt mr-2 text-info"></i>Kit Management Reports
                </h3>
                <small class="text-muted">Daily transaction breakdown (Oncharge, Issue, Loss &amp; Damage) and real-time store stock position</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Kit_Dashboard.aspx" class="btn btn-sm btn-outline-info font-weight-bold mr-2">
                    <i class="fas fa-chart-pie mr-1"></i> Dashboard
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

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert alert-danger shadow-sm mb-3 no-print">
            <asp:Label ID="lblStatus" runat="server" />
        </asp:Panel>

        <!-- TABS -->
        <ul class="nav nav-tabs kit-tabs mb-3 no-print">
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabDaily" runat="server" CssClass="nav-link active" OnClick="lnkTabDaily_Click" CausesValidation="false">
                    <i class="fas fa-calendar-day mr-1"></i> Daily Transaction Report
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabStock" runat="server" CssClass="nav-link" OnClick="lnkTabStock_Click" CausesValidation="false">
                    <i class="fas fa-warehouse mr-1"></i> Real-Time Stock Report
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: DAILY TRANSACTION REPORT -->
        <asp:Panel ID="pnlTabDaily" runat="server" Visible="true">
            <div class="card kit-card shadow-sm mb-3 no-print">
                <div class="card-body py-3 px-3">
                    <div class="row align-items-end">
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold">From Date</label>
                            <asp:TextBox ID="txtDailyFrom" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold">To Date</label>
                            <asp:TextBox ID="txtDailyTo" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-md-3 mb-2 mb-md-0">
                            <label class="small font-weight-bold">Store / Station</label>
                            <asp:DropDownList ID="ddlDailyStore" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold">Show Section</label>
                            <asp:DropDownList ID="ddlDailySection" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Text="All Transactions" Value="ALL" />
                                <asp:ListItem Text="Oncharge Only" Value="ONCHARGE" />
                                <asp:ListItem Text="Issue Only" Value="ISSUE" />
                                <asp:ListItem Text="Loss &amp; Damage Only" Value="LOSS" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 text-md-right">
                            <asp:Button ID="btnRunDaily" runat="server" Text="Generate" CssClass="btn btn-sm btn-primary font-weight-bold mr-1"
                                OnClick="btnRunDaily_Click" CausesValidation="false" />
                            <asp:Button ID="btnExportDailyCsv" runat="server" Text="Export CSV" CssClass="btn btn-sm btn-success font-weight-bold mr-1"
                                OnClick="btnExportDailyCsv_Click" CausesValidation="false" />
                            <button type="button" class="btn btn-sm btn-outline-secondary font-weight-bold" onclick="window.print();">
                                <i class="fas fa-print"></i> Print
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <!-- DAILY SUMMARY -->
            <div class="row mb-3">
                <div class="col-md-3 mb-2">
                    <div class="report-stat-box">
                        <div class="small text-muted font-weight-bold">TOTAL ONCHARGED</div>
                        <div class="report-stat-num text-success"><asp:Label ID="lblDailyOnchargeTotal" runat="server" Text="0" /></div>
                    </div>
                </div>
                <div class="col-md-3 mb-2">
                    <div class="report-stat-box">
                        <div class="small text-muted font-weight-bold">TOTAL ISSUED</div>
                        <div class="report-stat-num text-warning"><asp:Label ID="lblDailyIssueTotal" runat="server" Text="0" /></div>
                    </div>
                </div>
                <div class="col-md-3 mb-2">
                    <div class="report-stat-box">
                        <div class="small text-muted font-weight-bold">LOSS / DAMAGE (WRITTEN OFF)</div>
                        <div class="report-stat-num text-danger"><asp:Label ID="lblDailyLossTotal" runat="server" Text="0" /></div>
                    </div>
                </div>
                <div class="col-md-3 mb-2">
                    <div class="report-stat-box">
                        <div class="small text-muted font-weight-bold">NET STOCK MOVEMENT</div>
                        <div class="report-stat-num text-primary"><asp:Label ID="lblDailyNetTotal" runat="server" Text="0" /></div>
                    </div>
                </div>
            </div>

            <!-- SECTION 1: ONCHARGE -->
            <asp:Panel ID="pnlDailyOncharge" runat="server" CssClass="card kit-card shadow-sm mb-3">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold text-success"><i class="fas fa-truck-loading mr-2"></i>1. Oncharge Transactions</span>
                    <span class="badge badge-success"><asp:Label ID="lblOnchargeRows" runat="server" Text="0 record(s)" /></span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvDailyOncharge" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                        EmptyDataText="No oncharge transactions in the selected date range.">
                        <Columns>
                            <asp:BoundField DataField="OnchargeDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="VoucherNo" HeaderText="Voucher No" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="ReceiptType" HeaderText="Receipt Type" />
                            <asp:BoundField DataField="StoreLocation" HeaderText="Store" />
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold text-success" />
                            <asp:BoundField DataField="UnitOfMeasure" HeaderText="UOM" />
                            <asp:BoundField DataField="CreatedBy" HeaderText="By" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>

            <!-- SECTION 2: ISSUE -->
            <asp:Panel ID="pnlDailyIssue" runat="server" CssClass="card kit-card shadow-sm mb-3">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold text-warning" style="color:#b45309 !important;"><i class="fas fa-user-check mr-2"></i>2. Issue Transactions</span>
                    <span class="badge badge-warning"><asp:Label ID="lblIssueRows" runat="server" Text="0 record(s)" /></span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvDailyIssue" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                        EmptyDataText="No kit issue transactions in the selected date range.">
                        <Columns>
                            <asp:BoundField DataField="IssueDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="IssueVoucherNo" HeaderText="KIN / Voucher No" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="IssueType" HeaderText="Issue Type" />
                            <asp:BoundField DataField="StoreLocation" HeaderText="Store" />
                            <asp:BoundField DataField="RecipientOfficialNo" HeaderText="Official No" />
                            <asp:BoundField DataField="RecipientName" HeaderText="Personnel Name" />
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                            <asp:BoundField DataField="UnitOfMeasure" HeaderText="UOM" />
                            <asp:BoundField DataField="CreatedBy" HeaderText="By" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>

            <!-- SECTION 3: LOSS & DAMAGE -->
            <asp:Panel ID="pnlDailyLoss" runat="server" CssClass="card kit-card shadow-sm mb-3">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold text-danger"><i class="fas fa-exclamation-triangle mr-2"></i>3. Loss &amp; Damage Transactions</span>
                    <span class="badge badge-danger"><asp:Label ID="lblLossRows" runat="server" Text="0 record(s)" /></span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvDailyLoss" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                        EmptyDataText="No loss or damage transactions in the selected date range.">
                        <Columns>
                            <asp:BoundField DataField="IncidentDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="ReportNo" HeaderText="Report No" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="ReportScope" HeaderText="Scope" />
                            <asp:BoundField DataField="IncidentType" HeaderText="Type" />
                            <asp:BoundField DataField="RecoveryAction" HeaderText="Action" />
                            <asp:BoundField DataField="TargetDisplay" HeaderText="Personnel / Store" />
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold text-danger" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>
        </asp:Panel>

        <!-- TAB 2: REAL-TIME STOCK REPORT -->
        <asp:Panel ID="pnlTabStock" runat="server" Visible="false">
            <div class="card kit-card shadow-sm mb-3 no-print">
                <div class="card-body py-3 px-3">
                    <div class="row align-items-end">
                        <div class="col-md-3 mb-2 mb-md-0">
                            <label class="small font-weight-bold">Search Item (Code or Name)</label>
                            <asp:TextBox ID="txtStockSearch" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. Shirt, Beige, SLCG-001..." />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold">Category</label>
                            <asp:DropDownList ID="ddlStockCategory" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold">Store / Station</label>
                            <asp:DropDownList ID="ddlStockStore" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold">Condition</label>
                            <asp:DropDownList ID="ddlStockCondition" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3 text-md-right">
                            <asp:DropDownList ID="ddlStockStatus" runat="server" CssClass="form-control form-control-sm d-inline-block mr-1 mb-1" Style="width:145px;">
                                <asp:ListItem Text="All Stock" Value="ALL" />
                                <asp:ListItem Text="In Stock (&gt; 0)" Value="INSTOCK" />
                                <asp:ListItem Text="Low Stock" Value="LOW" />
                                <asp:ListItem Text="Out of Stock (0)" Value="ZERO" />
                            </asp:DropDownList>
                            <asp:Button ID="btnSearchStock" runat="server" Text="Search" CssClass="btn btn-sm btn-primary font-weight-bold mr-1 mb-1"
                                OnClick="btnSearchStock_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearStock" runat="server" Text="Reset" CssClass="btn btn-sm btn-outline-secondary font-weight-bold mr-1 mb-1"
                                OnClick="btnClearStock_Click" CausesValidation="false" />
                            <asp:Button ID="btnExportStockCsv" runat="server" Text="CSV" CssClass="btn btn-sm btn-success font-weight-bold mr-1 mb-1"
                                OnClick="btnExportStockCsv_Click" CausesValidation="false" />
                            <button type="button" class="btn btn-sm btn-outline-secondary font-weight-bold mb-1" onclick="window.print();">
                                <i class="fas fa-print"></i>
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card kit-card shadow-sm mb-4">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold text-primary"><i class="fas fa-warehouse mr-2"></i>Real-Time Store Stock Position</span>
                    <span class="small font-weight-bold text-dark">
                        Rows: <asp:Label ID="lblStockRowsCount" runat="server" Text="0" /> |
                        Total Quantity On Hand: <asp:Label ID="lblStockTotalQty" runat="server" Text="0" />
                    </span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvStockReport" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                        EmptyDataText="No stock records match the selected filters.">
                        <Columns>
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                            <asp:BoundField DataField="StoreLocation" HeaderText="Store / Station" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                            <asp:BoundField DataField="QuantityOnHand" HeaderText="On Hand" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                            <asp:BoundField DataField="UnitOfMeasure" HeaderText="UOM" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="ReOrderLevel" HeaderText="Re-Order" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right" />
                            <asp:TemplateField HeaderText="Stock Status" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <span class='<%# GetStockStatusBadgeCss(Eval("QuantityOnHand"), Eval("ReOrderLevel")) %>'>
                                        <%# GetStockStatusLabel(Eval("QuantityOnHand"), Eval("ReOrderLevel")) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="LastOnchargedDate" HeaderText="Last Oncharged" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="LastIssuedDate" HeaderText="Last Issued" DataFormatString="{0:yyyy-MM-dd}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
