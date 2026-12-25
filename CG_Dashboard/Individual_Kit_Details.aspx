<%@ Page Title="Eligible / Issued Kit Details" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Individual_Kit_Details.aspx.cs" Inherits="CG_Dashboard.Individual_Kit_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .dev-notice-card {
            max-width: 680px;
            margin: 3rem auto;
            border-radius: 14px;
            border: 1px solid #d9e4eb;
        }
        .dev-notice-icon {
            width: 72px;
            height: 72px;
            border-radius: 16px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 2rem;
            background: linear-gradient(135deg, #0d6efd, #0b5ed7);
            color: #ffffff;
            box-shadow: 0 6px 16px rgba(13, 110, 253, 0.22);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-vest mr-2 text-info"></i>Eligible / Issued Kit Details
                </h3>
                <small class="text-muted">Personal kit entitlement &amp; issue history</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Individual_Portal_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Individual Portal">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Individual Portal
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <div class="card shadow-sm dev-notice-card">
            <div class="card-body text-center p-5">
                <div class="dev-notice-icon mb-4">
                    <i class="fas fa-tools"></i>
                </div>
                <span class="badge badge-info px-3 py-1 mb-3">Feature Notice</span>
                <h4 class="font-weight-bold text-dark mb-3">Module Under Development</h4>
                <p class="text-muted mb-4" style="font-size: 1.02rem; line-height: 1.6;">
                    The <strong>Eligible / Issued Kit Details</strong> facility is currently under active development
                    and will be enabled in an upcoming update. Please check back later or contact your station
                    kit administration office for assistance.
                </p>
                <a href="Individual_Portal_Quick_Access.aspx" class="btn btn-primary font-weight-bold px-4">
                    <i class="fas fa-arrow-left mr-2"></i> Return to Individual Portal
                </a>
            </div>
        </div>
    </div>
</asp:Content>
