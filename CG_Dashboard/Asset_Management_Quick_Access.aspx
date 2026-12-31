<%@ Page Title="Asset Management Hub" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Asset_Management_Quick_Access.aspx.cs" Inherits="CG_Dashboard.Asset_Management_Quick_Access" %>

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
        .icon-register { background: linear-gradient(135deg, #0f5275, #1b78a5); color: #ffffff !important; }
        .icon-allocate { background: linear-gradient(135deg, #0284c7, #38bdf8); color: #ffffff !important; }
        .icon-repair { background: linear-gradient(135deg, #d97706, #f59e0b); color: #ffffff !important; }
        .icon-g47 { background: linear-gradient(135deg, #b91c1c, #ef4444); color: #ffffff !important; }
        .icon-dashboard { background: linear-gradient(135deg, #059669, #10b981); color: #ffffff !important; }
        .icon-admin { background: linear-gradient(135deg, #4f46e5, #6366f1); color: #ffffff !important; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-boxes mr-2 text-info"></i>Asset Management Hub
                </h3>
                <small class="text-muted">Speed access for item registration, base/ship allocation, repair tracking, G47 write-off, decision support &amp; admin CRUD</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Home Page">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-user-shield text-primary mr-1"></i> <asp:Label ID="lblAccessScope" runat="server" Text="Department Access"></asp:Label>
                </span>
            </div>
        </div>

        <div class="row">
            <div class="col-md-6 col-lg-4 mb-4">
                <a href="Asset_Management_Registry.aspx?view=register" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-register">
                                <i class="fas fa-plus-square"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Register Item &amp; Asset Register</h5>
                                <p class="card-text text-muted small mb-0">Add, edit, or delete departmental items with COM/Asset No (CG-COM-xxx, CG-PRI-xxx, CG-UPS-xxx), Make, Model, Serial No, Company, Purchase Date &amp; Warranty.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Register Item
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4">
                <a href="Asset_Management_Registry.aspx?view=baseship" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-allocate">
                                <i class="fas fa-anchor"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Allocate Item to Location (Base / Ship)</h5>
                                <p class="card-text text-muted small mb-0">Assign or update an asset's allocated Base or Ship location and view items grouped by department and station.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-info btn-block font-weight-bold w-100 text-white">
                                <i class="fas fa-arrow-right mr-1"></i> Allocate Base / Ship
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4">
                <a href="Asset_Management_Registry.aspx?view=repairs" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-repair">
                                <i class="fas fa-tools"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Repair Status &amp; Management</h5>
                                <p class="card-text text-muted small mb-0">Select item &amp; end user, set OP / Non OP status, choose Warranty or Payment, In-House or External company, and track repair &amp; return dates.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-warning btn-block font-weight-bold w-100 text-dark">
                                <i class="fas fa-arrow-right mr-1"></i> Open Repair Status
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4">
                <a href="Asset_Management_Registry.aspx?view=g47" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-g47">
                                <i class="fas fa-exclamation-triangle"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">G47 Action (Write-Off)</h5>
                                <p class="card-text text-muted small mb-0">Select an item to place G47 write-off with Reference No, Date, and Remarks, and track G47-actioned items across categories.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-danger btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open G47 Action
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4">
                <a href="Asset_Management_Registry.aspx?view=dashboard" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-dashboard">
                                <i class="fas fa-chart-pie"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Decision Support Dashboard</h5>
                                <p class="card-text text-muted small mb-0">View active warranty counts, expired warranties, items over 5 years old, and category-wise totals for management decisions.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-success btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Decision Support
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divAdminCard" runat="server" visible="false">
                <a href="Asset_Management_Registry.aspx?view=admin" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-admin">
                                <i class="fas fa-users-cog"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Admin (CRUD &amp; User Access)</h5>
                                <p class="card-text text-muted small mb-0">Manage Departments, Item Categories &amp; Prefixes, Purchase Types, Makes, Models, Companies, Statuses, Bases/Ships &amp; User Privileges.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-dark btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Admin (CRUD)
                            </span>
                        </div>
                    </div>
                </a>
            </div>
        </div>
    </div>
</asp:Content>
