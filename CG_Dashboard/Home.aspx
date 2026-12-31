<%@ Page Title="Home | Internal System Management Portal" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="CG_Dashboard.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="css/home-dashboard.css?v=20261231a" />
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
        <div class="hero-status d-flex align-items-center flex-wrap" style="gap: 0.65rem;">
            <span class="hero-user">
                <span class="hero-user-dot"></span>
                <span><%= WelcomeName %></span>
            </span>
            <asp:Panel ID="pnlChangePwdBtn" runat="server" Visible="false" CssClass="d-inline-block">
                <button type="button" id="btnOpenChangePassword" class="btn btn-warning btn-sm font-weight-bold shadow-sm px-3 py-2" style="border-radius: 999px; color: #1e293b; cursor: pointer;" onclick="openChangePwdModal(); return false;">
                    <i class="fas fa-key mr-1"></i> Change Password
                </button>
            </asp:Panel>
        </div>
    </section>

    <asp:Panel ID="pnlHomePwdAlert" runat="server" Visible="false" CssClass="alert shadow-sm mt-3 mb-0" role="alert">
        <asp:Label ID="lblHomePwdAlert" runat="server" />
    </asp:Panel>

    <div class="url-directory-header">
        <div class="dashboard-section-heading my-0">
            <span class="section-kicker">Portal Search</span>
            <div class="url-directory-title-wrap">
                <h2 class="mb-0">Find Systems &amp; URLs</h2>
                <span id="globalSearchCount" class="url-directory-count">0 items</span>
            </div>
            <p>Search any speed access hub, Navy portal, or external URL on this page.</p>
        </div>

        <div class="url-search-box">
            <i class="fas fa-search url-search-icon"></i>
            <input type="text" id="txtGlobalSearch" class="url-search-input" placeholder="Search speed access, systems, or URLs..." autocomplete="off" autofocus="autofocus" aria-label="Search all speed access and URLs" />
            <button type="button" id="btnClearGlobalSearch" class="url-search-clear" title="Clear search" aria-label="Clear search">
                <i class="fas fa-times"></i>
            </button>
        </div>
    </div>

    <div id="globalEmptyState" class="url-empty-state">
        <i class="fas fa-search mb-2" style="font-size: 1.4rem; color: #94a3b8;"></i>
        <div class="font-weight-bold mb-1">No matching systems or URLs found</div>
        <div class="small text-muted mb-2">Try another system name, keyword, or domain.</div>
        <button type="button" id="btnResetGlobalSearch" class="btn btn-sm btn-outline-primary">Show All</button>
    </div>

    <div id="quickLaunchHeading" class="dashboard-section-heading">
        <h2 class="mb-0">Quick Launch</h2>
    </div>

    <div id="quickLaunchGrid" class="row">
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

        <asp:Panel ID="pnlHomeAssetRegistryAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Asset_Management_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-boxes"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Asset Management Registry</h3>
                        <p>Maintain departmental asset details, serial numbers, condition, location &amp; total view.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeUserRegistrationAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="SLCG_User_Registration_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-user-plus"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>User Registration for SLCG</h3>
                        <p>Register a new Sri Lanka Coast Guard user account for portal access.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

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

    <div id="navyPortalHeading" class="dashboard-section-heading mt-2">
        <h2 class="mb-0">External Navy Portal</h2>
    </div>

    <div id="navyPortalGrid" class="row">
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

    </div>

    <div id="urlDirectoryHeader" class="url-directory-header">
        <div class="dashboard-section-heading my-0">
            <span class="section-kicker">Quick Web Directory</span>
            <div class="url-directory-title-wrap">
                <h2 class="mb-0">External URLs &amp; Links</h2>
                <span id="urlDirectoryCount" class="url-directory-count">3 links</span>
            </div>
            <p>Search and open external Navy &amp; Coast Guard web systems in a new tab.</p>
        </div>

        <div class="url-search-box">
            <i class="fas fa-search url-search-icon"></i>
            <input type="text" id="txtUrlSearch" class="url-search-input" placeholder="Search URLs by name, domain, or keyword..." autocomplete="off" aria-label="Search external URLs" />
            <button type="button" id="btnClearUrlSearch" class="url-search-clear" title="Clear search" aria-label="Clear search">
                <i class="fas fa-times"></i>
            </button>
        </div>
    </div>

    <div id="urlDirectoryGrid" class="row">
        <!-- To add more URLs in future, copy a col block below and update data-search, href, title, domain & description -->
        <div class="col-12 col-md-6 col-xl-4 mb-3 url-link-item" data-search="naha 4 naha4.navy.lk sri lanka navy system">
            <a href="https://naha4.navy.lk/" target="_blank" rel="noopener noreferrer" class="url-link-card">
                <div class="url-link-main">
                    <span class="url-link-icon">
                        <i class="fas fa-laptop-medical"></i>
                    </span>
                    <div class="url-link-info">
                        <div class="url-link-top">
                            <span class="url-link-title">NAHA 4</span>
                            <span class="url-link-badge">Sri Lanka Navy</span>
                        </div>
                        <span class="url-link-domain">https://naha4.navy.lk/</span>
                        <p class="url-link-desc">Sri Lanka Navy NAHA 4 System</p>
                    </div>
                </div>
                <span class="url-link-action">
                    <span>Open</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-xl-4 mb-3 url-link-item" data-search="nav 206 nav206.navy.lk sri lanka navy portal">
            <a href="https://nav206.navy.lk/" target="_blank" rel="noopener noreferrer" class="url-link-card">
                <div class="url-link-main">
                    <span class="url-link-icon">
                        <i class="fas fa-anchor"></i>
                    </span>
                    <div class="url-link-info">
                        <div class="url-link-top">
                            <span class="url-link-title">NAV 206</span>
                            <span class="url-link-badge">Sri Lanka Navy</span>
                        </div>
                        <span class="url-link-domain">https://nav206.navy.lk/</span>
                        <p class="url-link-desc">Sri Lanka Navy NAV 206 Portal</p>
                    </div>
                </div>
                <span class="url-link-action">
                    <span>Open</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>

        <div class="col-12 col-md-6 col-xl-4 mb-3 url-link-item" data-search="tour guide holiday bungalows tguide.navy.lk sri lanka navy">
            <a href="https://tguide.navy.lk/" target="_blank" rel="noopener noreferrer" class="url-link-card">
                <div class="url-link-main">
                    <span class="url-link-icon">
                        <i class="fas fa-umbrella-beach"></i>
                    </span>
                    <div class="url-link-info">
                        <div class="url-link-top">
                            <span class="url-link-title">Tour Guide / Holiday Bungalows</span>
                            <span class="url-link-badge">Sri Lanka Navy</span>
                        </div>
                        <span class="url-link-domain">https://tguide.navy.lk/</span>
                        <p class="url-link-desc">Sri Lanka Navy Tour Guide &amp; Holiday Bungalows</p>
                    </div>
                </div>
                <span class="url-link-action">
                    <span>Open</span>
                    <i class="fas fa-external-link-alt"></i>
                </span>
            </a>
        </div>
    </div>

    <div id="urlEmptyState" class="url-empty-state">
        <i class="fas fa-search mb-2" style="font-size: 1.4rem; color: #94a3b8;"></i>
        <div class="font-weight-bold mb-1">No matching URLs found</div>
        <div class="small text-muted mb-2">Try another keyword or domain name.</div>
        <button type="button" id="btnResetUrlSearch" class="btn btn-sm btn-outline-primary">Show All Links</button>
    </div>

    <script type="text/javascript">
        (function () {
            var globalInput = document.getElementById('txtGlobalSearch');
            var globalClear = document.getElementById('btnClearGlobalSearch');
            var globalReset = document.getElementById('btnResetGlobalSearch');
            var globalCount = document.getElementById('globalSearchCount');
            var globalEmpty = document.getElementById('globalEmptyState');

            var quickHeading = document.getElementById('quickLaunchHeading');
            var quickGrid = document.getElementById('quickLaunchGrid');
            var navyHeading = document.getElementById('navyPortalHeading');
            var navyGrid = document.getElementById('navyPortalGrid');

            var urlInput = document.getElementById('txtUrlSearch');
            var urlClear = document.getElementById('btnClearUrlSearch');
            var urlReset = document.getElementById('btnResetUrlSearch');
            var urlCount = document.getElementById('urlDirectoryCount');
            var urlEmpty = document.getElementById('urlEmptyState');
            var urlHeader = document.getElementById('urlDirectoryHeader');
            var urlGrid = document.getElementById('urlDirectoryGrid');

            function getCardColumns(grid) {
                if (!grid) return [];
                return Array.prototype.slice.call(grid.children).filter(function (el) {
                    return el.querySelector('.bar-speed-card, .url-link-card') !== null;
                });
            }

            var quickItems = getCardColumns(quickGrid);
            var navyItems = getCardColumns(navyGrid);
            var urlItems = getCardColumns(urlGrid);
            var allItems = quickItems.concat(navyItems, urlItems);

            function itemMatches(col, q) {
                if (!q) return true;
                var link = col.querySelector('a[href]');
                var href = link ? (link.getAttribute('href') || '') : '';
                var dataSearch = col.getAttribute('data-search') || '';
                var text = col.textContent || '';
                var haystack = (dataSearch + ' ' + text + ' ' + href).toLowerCase();
                return haystack.indexOf(q) !== -1;
            }

            function applyFilters() {
                var gq = globalInput ? (globalInput.value || '').trim().toLowerCase() : '';
                var uq = urlInput ? (urlInput.value || '').trim().toLowerCase() : '';

                var quickVisible = 0;
                quickItems.forEach(function (col) {
                    var match = itemMatches(col, gq);
                    col.style.display = match ? '' : 'none';
                    if (match) quickVisible++;
                });

                var navyVisible = 0;
                navyItems.forEach(function (col) {
                    var match = itemMatches(col, gq);
                    col.style.display = match ? '' : 'none';
                    if (match) navyVisible++;
                });

                var urlVisible = 0;
                urlItems.forEach(function (col) {
                    var matchGlobal = itemMatches(col, gq);
                    var matchUrl = itemMatches(col, uq);
                    var match = matchGlobal && matchUrl;
                    col.style.display = match ? '' : 'none';
                    if (match) urlVisible++;
                });

                if (quickHeading && quickGrid) {
                    var showQuick = !gq || quickVisible > 0;
                    quickHeading.style.display = showQuick ? '' : 'none';
                    quickGrid.style.display = showQuick ? '' : 'none';
                }
                if (navyHeading && navyGrid) {
                    var showNavy = !gq || navyVisible > 0;
                    navyHeading.style.display = showNavy ? '' : 'none';
                    navyGrid.style.display = showNavy ? '' : 'none';
                }
                if (urlHeader && urlGrid) {
                    var showUrlSection = !gq || urlVisible > 0 || uq.length > 0;
                    urlHeader.style.display = showUrlSection ? '' : 'none';
                    urlGrid.style.display = showUrlSection ? '' : 'none';
                }

                var totalVisible = quickVisible + navyVisible + urlVisible;

                if (globalClear) globalClear.classList.toggle('visible', gq.length > 0);
                if (globalCount) {
                    globalCount.textContent = gq
                        ? (totalVisible + ' of ' + allItems.length + (allItems.length === 1 ? ' item' : ' items'))
                        : (allItems.length + (allItems.length === 1 ? ' item' : ' items'));
                }
                if (globalEmpty) {
                    globalEmpty.style.display = (gq && totalVisible === 0) ? 'block' : 'none';
                }

                if (urlClear) urlClear.classList.toggle('visible', uq.length > 0);
                if (urlCount) {
                    urlCount.textContent = (uq || gq)
                        ? (urlVisible + ' of ' + urlItems.length + (urlItems.length === 1 ? ' link' : ' links'))
                        : (urlItems.length + (urlItems.length === 1 ? ' link' : ' links'));
                }
                if (urlEmpty) {
                    urlEmpty.style.display = (uq && urlVisible === 0 && (!gq || totalVisible > 0)) ? 'block' : 'none';
                }
            }

            if (globalInput) {
                globalInput.addEventListener('input', applyFilters);
            }
            if (globalClear) {
                globalClear.addEventListener('click', function () {
                    globalInput.value = '';
                    applyFilters();
                    globalInput.focus();
                });
            }
            if (globalReset) {
                globalReset.addEventListener('click', function () {
                    if (globalInput) globalInput.value = '';
                    if (urlInput) urlInput.value = '';
                    applyFilters();
                    if (globalInput) globalInput.focus();
                });
            }

            if (urlInput) {
                urlInput.addEventListener('input', applyFilters);
            }
            if (urlClear) {
                urlClear.addEventListener('click', function () {
                    urlInput.value = '';
                    applyFilters();
                    urlInput.focus();
                });
            }
            if (urlReset) {
                urlReset.addEventListener('click', function () {
                    urlInput.value = '';
                    applyFilters();
                    urlInput.focus();
                });
            }

            applyFilters();
        })();
    </script>

    <footer class="home-footer">
        <span>SRI LANKA COAST GUARD &middot; INTERNAL SYSTEM MANAGEMENT PORTAL</span>
        <span>v<%= typeof(CG_Dashboard.Home).Assembly.GetName().Version.ToString() %></span>
    </footer>
</div>

<!-- Change Password Modal -->
<div class="modal" id="changePasswordModal" tabindex="-1" role="dialog" aria-labelledby="changePasswordModalLabel" aria-hidden="true" style="display: none; background: rgba(15, 35, 58, 0.55); z-index: 1060; overflow-y: auto;">
    <div class="modal-dialog modal-dialog-centered" role="document">
        <div class="modal-content" style="border-radius: 14px; overflow: hidden; border: none; box-shadow: 0 20px 50px rgba(15, 49, 73, 0.25);">
            <div class="modal-header text-white" style="background: linear-gradient(135deg, #0b3c5d 0%, #105582 100%);">
                <h5 class="modal-title font-weight-bold" id="changePasswordModalLabel">
                    <i class="fas fa-key text-warning mr-2"></i>Change Account Password
                </h5>
                <button type="button" class="close text-white" aria-label="Close" onclick="closeChangePwdModal(); return false;">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body p-4">
                <asp:Panel ID="pnlModalPwdError" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 small mb-3">
                    <asp:Label ID="lblModalPwdError" runat="server" />
                </asp:Panel>
                <div class="form-group mb-3">
                    <label class="font-weight-bold small text-dark mb-1">Current Password <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control home-pwd-input" TextMode="Password" autocomplete="current-password" placeholder="Enter your current password" />
                </div>
                <div class="form-group mb-3">
                    <label class="font-weight-bold small text-dark mb-1">New Password <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control home-pwd-input" TextMode="Password" autocomplete="new-password" placeholder="Minimum 6 characters" />
                </div>
                <div class="form-group mb-3">
                    <label class="font-weight-bold small text-dark mb-1">Confirm New Password <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtConfirmNewPassword" runat="server" CssClass="form-control home-pwd-input" TextMode="Password" autocomplete="new-password" placeholder="Re-enter new password" />
                </div>
                <div class="custom-control custom-checkbox">
                    <input type="checkbox" class="custom-control-input" id="chkShowHomePasswords" onchange="toggleHomePasswordVisibility(this.checked);" />
                    <label class="custom-control-label small text-muted" for="chkShowHomePasswords">Show passwords</label>
                </div>
            </div>
            <div class="modal-footer bg-light">
                <button type="button" class="btn btn-outline-secondary font-weight-bold" onclick="closeChangePwdModal(); return false;">Cancel</button>
                <asp:Button ID="btnSubmitChangePassword" runat="server" Text="Update Password" CssClass="btn btn-warning font-weight-bold px-4" style="color: #1e293b;" OnClick="btnSubmitChangePassword_Click" CausesValidation="false" />
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">
    function openChangePwdModal() {
        var modal = document.getElementById('changePasswordModal');
        if (!modal) return;
        modal.style.display = 'block';
        modal.classList.add('show');
        modal.setAttribute('aria-hidden', 'false');
        document.body.classList.add('modal-open');
        var cur = document.getElementById('<%= txtCurrentPassword.ClientID %>');
        if (cur) { try { cur.focus(); } catch (e) { } }
    }
    function closeChangePwdModal() {
        var modal = document.getElementById('changePasswordModal');
        if (!modal) return;
        modal.style.display = 'none';
        modal.classList.remove('show');
        modal.setAttribute('aria-hidden', 'true');
        document.body.classList.remove('modal-open');
    }
    function toggleHomePasswordVisibility(show) {
        var inputs = document.querySelectorAll('.home-pwd-input');
        for (var i = 0; i < inputs.length; i++) {
            inputs[i].type = show ? 'text' : 'password';
        }
    }
    (function () {
        var modal = document.getElementById('changePasswordModal');
        if (modal) {
            modal.addEventListener('click', function (ev) {
                if (ev.target === modal) closeChangePwdModal();
            });
        }
        function focusGlobalSearch() {
            if (modal && modal.classList.contains('show')) return;
            var searchBox = document.getElementById('txtGlobalSearch');
            if (searchBox) { try { searchBox.focus(); } catch (e) { } }
        }
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', focusGlobalSearch);
        } else {
            focusGlobalSearch();
        }
    })();
</script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
