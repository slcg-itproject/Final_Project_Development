<%@ Page Title="Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Management_Quick_Access.aspx.cs" Inherits="CG_Dashboard.Kit_Management_Quick_Access" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .speed-access-card {
            border-radius: 12px;
            border: 1px solid #d9e4eb;
            transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
        }
        .speed-access-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 0.75rem 1.5rem rgba(16, 44, 69, 0.14) !important;
            border-color: #135a7c;
        }
        .speed-access-header {
            display: flex;
            align-items: flex-start;
            margin-bottom: 1.15rem;
        }
        .speed-access-icon {
            width: 56px;
            height: 56px;
            min-width: 56px;
            margin-right: 16px;
            border-radius: 12px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 1.55rem;
            box-shadow: 0 4px 10px rgba(15, 49, 73, 0.12);
        }
        .speed-icon-kit-register { background: linear-gradient(135deg, #135a7c, #1d7ca8); color: #ffffff !important; }
        .speed-icon-kit-oncharge { background: linear-gradient(135deg, #0d9488, #14b8a6); color: #ffffff !important; }
        .speed-icon-kit-issue { background: linear-gradient(135deg, #d97706, #f59e0b); color: #ffffff !important; }
        .speed-icon-kit-loss { background: linear-gradient(135deg, #b91c1c, #dc2626); color: #ffffff !important; }
        .speed-icon-kit-dashboard { background: linear-gradient(135deg, #2563eb, #3b82f6); color: #ffffff !important; }
        .speed-icon-kit-reports { background: linear-gradient(135deg, #4f46e5, #6366f1); color: #ffffff !important; }
        .speed-icon-kit-adjust { background: linear-gradient(135deg, #7c3aed, #8b5cf6); color: #ffffff !important; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-tshirt mr-2 text-warning"></i>Kit Management System
                </h3>
                <small class="text-muted">Uniform issues, Kit Issue Notes (KIN), vouchers, returns &amp; stock management</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a id="lnkBackToHome" href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Home Page">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlNoLinks" runat="server" Visible="false" CssClass="alert alert-warning">
            <i class="fas fa-exclamation-circle mr-1"></i> You do not have access permissions assigned for any Kit Management modules.
        </asp:Panel>

        <div class="row">
            <asp:Panel ID="pnlRegisterKitItem" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Register.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-register">
                                <i class="fas fa-boxes"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Register Kit Item</h5>
                                <p class="card-text text-muted small mb-0">Register uniform &amp; kit items, configure SLCGO 202 entitlement scales, sizes &amp; stock reorder levels.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Register Kit Item
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlOnchargeItem" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Oncharge.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-oncharge">
                                <i class="fas fa-truck-loading"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Oncharge Item</h5>
                                <p class="card-text text-muted small mb-0">Receive kit items into stock, separate New &amp; Used Serviceable balances, and view stock &amp; history.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #0d9488; border-color: #0d9488;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Oncharge Item
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlIssueKitItems" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Issue.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-issue">
                                <i class="fas fa-user-check"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Issue Kit Items</h5>
                                <p class="card-text text-muted small mb-0">Search personnel from HRMS, verify details &amp; photo, and issue uniform &amp; kit items from store stock.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #d97706; border-color: #d97706;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Issue Kit Items
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlLossDamage" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Loss_Damage.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-loss">
                                <i class="fas fa-exclamation-triangle"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Loss &amp; Damage</h5>
                                <p class="card-text text-muted small mb-0">Record store or personnel kit losses, damages, Board of Survey write-offs &amp; recovery status.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #dc2626; border-color: #dc2626;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Loss &amp; Damage
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlKitDashboard" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Dashboard.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-dashboard">
                                <i class="fas fa-chart-pie"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Kit Dashboard</h5>
                                <p class="card-text text-muted small mb-0">Decision support overview: real-time stock health, reorder alerts, daily movement &amp; pending surveys.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #2563eb; border-color: #2563eb;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Kit Dashboard
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlKitReports" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Reports.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-reports">
                                <i class="fas fa-file-alt"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Kit Reports</h5>
                                <p class="card-text text-muted small mb-0">Daily transaction reports (Oncharge, Issue, Loss &amp; Damage) and real-time searchable stock report.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #4f46e5; border-color: #4f46e5;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Kit Reports
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlAdjustStock" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Kit_Adjust_Stock.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-kit-adjust">
                                <i class="fas fa-sliders-h"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Adjust Quantity</h5>
                                <p class="card-text text-muted small mb-0">Admin facility to add or deduct stock quantities (+ / -) with mandatory adjustment reason.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #7c3aed; border-color: #7c3aed;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Adjust Quantity
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
