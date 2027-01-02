<%@ Page Title="User Registration for SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_User_Registration_Quick_Access.aspx.cs" Inherits="CG_Dashboard.SLCG_User_Registration_Quick_Access" %>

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
        .icon-search { background: linear-gradient(135deg, #0e7490, #06b6d4); color: #ffffff !important; }
        .icon-print-id { background: linear-gradient(135deg, #1b6b3a, #28a745); color: #ffffff !important; }
        .icon-training { background: linear-gradient(135deg, #b45309, #f59e0b); color: #ffffff !important; }
        .icon-view-training { background: linear-gradient(135deg, #6d28d9, #8b5cf6); color: #ffffff !important; }
        .icon-availability { background: linear-gradient(135deg, #0f766e, #14b8a6); color: #ffffff !important; }
        .icon-admin { background: linear-gradient(135deg, #3c40c6, #575fcf); color: #ffffff !important; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-user-plus mr-2 text-info"></i>User Registration for SLCG
                </h3>
                <small class="text-muted">SLCG HRMS-backed personnel &amp; portal user registration</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Home Page">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-database text-primary mr-1"></i> <asp:Label ID="lblHrmsStatus" runat="server" Text="SLCG_HRMS Connected"></asp:Label>
                </span>
            </div>
        </div>

        <div class="row">
            <div class="col-md-6 col-lg-4 mb-4" id="divRegisterCard" runat="server" visible="false">
                <a href="SLCG_Person_Registration.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-register">
                                <i class="fas fa-user-plus"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Register New</h5>
                                <p class="card-text text-muted small mb-0">Register a new Sri Lanka Coast Guard user account using local SLCG_HRMS personnel records.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Register New
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divSearchCard" runat="server" visible="false">
                <a href="SLCG_Person_Search.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-search">
                                <i class="fas fa-search"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Search Personnel</h5>
                                <p class="card-text text-muted small mb-0">Search and view Sri Lanka Coast Guard personnel records by NIC, SLN number, name, or Base / Ship.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-info text-white btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Search Personnel
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divPrintIdCard" runat="server" visible="false">
                <a href="SLCG_Print_ID.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-print-id">
                                <i class="fas fa-id-badge"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Print SLCG ID</h5>
                                <p class="card-text text-muted small mb-0">Search personnel, preview Front &amp; Back Sri Lanka Coast Guard Identity Card with photo, and print.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-success btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Print SLCG ID
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divTrainingCard" runat="server" visible="false">
                <a href="SLCG_Training_Details.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-training">
                                <i class="fas fa-graduation-cap"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Update Training Details</h5>
                                <p class="card-text text-muted small mb-0">Search, view, and add Sri Lanka Coast Guard personnel courses &amp; training records in SLCG_HRMS.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-warning text-white btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Update Training Details
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divViewTrainingCard" runat="server" visible="false">
                <a href="SLCG_View_Training_Details.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-view-training">
                                <i class="fas fa-user-graduate"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">View Training Details</h5>
                                <p class="card-text text-muted small mb-0">Search a person in real time to view their basic details, Base/Ship, and all followed training courses.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100" style="background-color: #6d28d9; border-color: #6d28d9;">
                                <i class="fas fa-arrow-right mr-1"></i> View Training Details
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divMarkAvailabilityCard" runat="server" visible="false">
                <a href="SLCG_Mark_Availability.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-availability">
                                <i class="fas fa-calendar-check"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Active/Inactive User</h5>
                                <p class="card-text text-muted small mb-0">Search Officer or Sailor in real time and mark Active / Inactive status with reason.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block font-weight-bold w-100 text-white" style="background-color: #0f766e; border-color: #0f766e;">
                                <i class="fas fa-arrow-right mr-1"></i> Active/Inactive User
                            </span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-md-6 col-lg-4 mb-4" id="divAdminCard" runat="server" visible="false">
                <a href="SLCG_Person_Registration_Admin.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon icon-admin">
                                <i class="fas fa-users-cog"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Admin (CRUD &amp; User Access)</h5>
                                <p class="card-text text-muted small mb-0">Manage Officer Ranks, Sailor Rates, Bases/Ships, Personnel Records &amp; User Privileges.</p>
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
