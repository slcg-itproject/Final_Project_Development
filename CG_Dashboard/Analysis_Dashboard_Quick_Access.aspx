<%@ Page Title="Analysis & Dashboard" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Analysis_Dashboard_Quick_Access.aspx.cs" Inherits="CG_Dashboard.Analysis_Dashboard_Quick_Access" %>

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
        .speed-icon-cadre { background: linear-gradient(135deg, #135a7c, #1d7ca8); color: #ffffff !important; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-chart-pie mr-2 text-info"></i>Analysis &amp; Dashboard
                </h3>
                <small class="text-muted">Analytical dashboards, cadre overview &amp; management insights</small>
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

        <div class="row">
            <div class="col-md-6 col-lg-4 mb-4">
                <a href="Cadre_Details.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-cadre">
                                <i class="fas fa-users-cog"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Cadre Details</h5>
                                <p class="card-text text-muted small mb-0">View sanctioned cadre strength, held strength, and branch-wise personnel distribution.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Cadre Details
                            </span>
                        </div>
                    </div>
                </a>
            </div>
        </div>
    </div>
</asp:Content>
