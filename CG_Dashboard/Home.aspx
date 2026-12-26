<%@ Page Title="Home | Internal System Management Portal" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="CG_Dashboard.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="css/home-dashboard.css?v=20261223a" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="home-shell">
    <div class="home-breadcrumb">
        <i class="fas fa-compass mr-1"></i> HOME <span>/</span> INTERNAL SYSTEM MANAGEMENT PORTAL
    </div>

    <section class="dashboard-hero">
        <div class="hero-copy">
            <div class="hero-eyebrow">SRI LANKA COAST GUARD</div>
            <h1 class="mb-0">Internal System Management Portal</h1>
        </div>
        <div class="hero-status">
            <span class="hero-user">
                <span class="hero-user-dot"></span>
                <span><%= WelcomeName %></span>
            </span>
        </div>
    </section>

    <div class="dashboard-section-heading">
        <h2 class="mb-0">Quick Launch</h2>
    </div>

    <div class="row">
        <asp:Panel ID="pnlHomeSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Officers_Bar_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-wine-glass-alt"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Bar Management System</h3>
                        <p>POS sales, quick item search, stock, purchases, monthly bills &amp; reports.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeBillSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Bill_Management_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-file-invoice-dollar"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Bill Management System</h3>
                        <p>Manage utility, station, and organisational bills, payments &amp; reports.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeKitSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Kit_Management_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-tshirt"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Kit Management System</h3>
                        <p>Uniform issues, Kit Issue Notes (KIN), vouchers, returns &amp; stock management.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Individual_Portal_Quick_Access.aspx" target="_blank" rel="noopener noreferrer" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-user-circle"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Individual Portal</h3>
                        <p>Personal recovery details, Wardroom Bar recovery &amp; individual portal services.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </div>

        <asp:Panel ID="pnlHomeAnalysisSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Analysis_Dashboard_Quick_Access.aspx" target="_blank" rel="noopener noreferrer" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-chart-pie"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Analysis &amp; Dashboard</h3>
                        <p>Analytical dashboards, cadre overview &amp; management insights.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeIncidentSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Daily_Incident_Report.aspx" target="_blank" rel="noopener noreferrer" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-exclamation-triangle"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Incident Report</h3>
                        <p>Submit, review, and monitor operational incident reports across stations.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="SLCG_Generals_Memos.aspx" target="_blank" rel="noopener noreferrer" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-bullhorn"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>SLCG Generals / Signal / Memos</h3>
                        <p>Access Sri Lanka Coast Guard General Orders, Memos, Circulars, and official notices.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </div>

        <asp:Panel ID="pnlHomeNoAccess" runat="server" Visible="false" CssClass="col-12 col-lg-7">
            <div class="bar-empty-card">
                <span class="bar-empty-icon"><i class="fas fa-lock"></i></span>
                <div>
                    <h5>Speed Access Not Assigned</h5>
                    <p>Your account does not currently have access to any systems. Please contact an administrator to assign the appropriate permissions.</p>
                </div>
            </div>
        </asp:Panel>
    </div>

    <div class="dashboard-section-heading mt-2">
        <h2 class="mb-0">External Navy Portal</h2>
    </div>

    <div class="row">
        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://ng.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-anchor"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>Navy Generals</h3>
                        <p>Direct access to the Sri Lanka Navy Generals portal (ng.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Navy Generals</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://intweb.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-globe"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>Navy Internal Web</h3>
                        <p>Direct access to the Sri Lanka Navy Internal Web portal (intweb.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Navy Internal Web</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://intmail.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-envelope"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>Zimbra Email</h3>
                        <p>Direct access to the Zimbra Web Client Sign In portal (intmail.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Zimbra Email</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://hrms.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-id-card"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>HRMS</h3>
                        <p>Direct access to the Sri Lanka Navy HRIS / HRMS login portal (hrms.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open HRMS</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://leave.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-calendar-check"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>Leave Management System</h3>
                        <p>Direct access to the Sri Lanka Navy Leave Management System (leave.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Leave Management</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://ilms.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-boxes"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>Integrated Logistic Management System (ILMS)</h3>
                        <p>Direct access to the Sri Lanka Navy Integrated Logistics Management System (ilms.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open ILMS</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://paysubsystem.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-file-invoice-dollar"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>Pay &amp; Salary Details</h3>
                        <p>Direct access to the Sri Lanka Navy Pay Subsystem (paysubsystem.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Pay &amp; Salary Details</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://naha4.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-laptop-medical"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>NAHA 4</h3>
                        <p>Direct access to the Sri Lanka Navy NAHA 4 System (naha4.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open NAHA 4</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-lg-4 mb-4">
            <a href="https://nav206.navy.lk/" target="_blank" rel="noopener noreferrer" class="bar-speed-card bar-speed-card-navy h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-anchor"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Sri Lanka Navy</span>
                        <h3>NAV 206</h3>
                        <p>Direct access to the Sri Lanka Navy NAV 206 portal (nav206.navy.lk).</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open NAV 206</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>
    </div>

    <footer class="home-footer">
        <span>SRI LANKA COAST GUARD &middot; INTERNAL SYSTEM MANAGEMENT PORTAL</span>
        <span>v<%= typeof(CG_Dashboard.Home).Assembly.GetName().Version.ToString() %></span>
    </footer>
</div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
