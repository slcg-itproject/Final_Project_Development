<%@ Page Title="SLCG Generals / Signal / Memos" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Generals_Memos.aspx.cs" Inherits="CG_Dashboard.SLCG_Generals_Memos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .speed-access-card {
            border-radius: 12px;
            border: 1px solid #d9e4eb;
            transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
            cursor: pointer;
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
        .speed-icon-signals { background: linear-gradient(135deg, #135a7c, #1d7ca8); color: #ffffff !important; }
        .speed-icon-generals { background: linear-gradient(135deg, #0d9488, #0f766e); color: #ffffff !important; }
        .speed-icon-slcgo { background: linear-gradient(135deg, #b45309, #d97706); color: #ffffff !important; }
        .speed-icon-memos { background: linear-gradient(135deg, #4f46e5, #6366f1); color: #ffffff !important; }
        .speed-icon-forms { background: linear-gradient(135deg, #0284c7, #0369a1); color: #ffffff !important; }
        .speed-icon-minutes { background: linear-gradient(135deg, #7c3aed, #6d28d9); color: #ffffff !important; }
        .speed-icon-bungalow { background: linear-gradient(135deg, #059669, #10b981); color: #ffffff !important; }
        .dev-notice-card {
            max-width: 680px;
            margin: 2rem auto;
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
            background: linear-gradient(135deg, #135a7c, #1d7ca8);
            color: #ffffff;
            box-shadow: 0 6px 16px rgba(19, 90, 124, 0.22);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-bullhorn mr-2 text-info"></i>SLCG Generals / Signal / Memos
                </h3>
                <small class="text-muted">Daily Signals, Coast Guard General Orders, Memos &amp; official notices</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Home Page">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlHubCards" runat="server" Visible="true">
            <div class="row">
                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkDailySignals" runat="server" href="DailySignals_View.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-signals">
                                    <i class="fas fa-broadcast-tower"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Daily Signals</h5>
                                    <p class="card-text text-muted small mb-0">View daily operational signals, dispatches, and station communications.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Daily Signals
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkCoastGuardGenerals" runat="server" href="CoastGuardGenerals_View.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-generals">
                                    <i class="fas fa-file-alt"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Coast Guard Generals</h5>
                                    <p class="card-text text-muted small mb-0">Access Sri Lanka Coast Guard General Orders, Memos, and Circulars.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Coast Guard Generals
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkSLCGO" runat="server" href="SLCGO_View.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-slcgo">
                                    <i class="fas fa-book-open"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">SLCGO</h5>
                                    <p class="card-text text-muted small mb-0">View Sri Lanka Coast Guard Orders (SLCGO) and official orders.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open SLCGO
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkMemorandums" runat="server" href="Memorandums_View.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-memos">
                                    <i class="fas fa-envelope-open-text"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Memorandums / Letters &amp; Standing Orders</h5>
                                    <p class="card-text text-muted small mb-0">View official Memorandums, Standing Orders, and internal notices.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Memorandums / Letters &amp; Standing Orders
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkFormsAndDocuments" runat="server" href="FormsAndDocuments_View.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-forms">
                                    <i class="fas fa-folder-open"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Forms and Other Documents</h5>
                                    <p class="card-text text-muted small mb-0">View official forms, templates, and other Coast Guard documents.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Forms and Other Documents
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkMinutesOfMeeting" runat="server" href="MinutesOfMeeting_View.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-minutes">
                                    <i class="fas fa-clipboard-list"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Minutes of the Meeting</h5>
                                    <p class="card-text text-muted small mb-0">View official Minutes of the Meeting and conference records.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Minutes of the Meeting
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <div class="col-md-6 col-lg-4 mb-4">
                    <a id="lnkHolidayBungalow" runat="server" href="HolidayBungalow_Availability.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-bungalow">
                                    <i class="fas fa-umbrella-beach"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Holiday Bungalow Availability</h5>
                                    <p class="card-text text-muted small mb-0">View current month calendar, available dates, confirmed bookings &amp; pencil bookings.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Holiday Bungalow Availability
                                </span>
                            </div>
                        </div>
                    </a>
                </div>

                <asp:Panel ID="pnlAdminCard" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                    <asp:LinkButton ID="btnAdmin" runat="server" CssClass="card speed-access-card shadow-sm h-100 text-decoration-none text-dark" OnClick="btnAdmin_Click">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-signals">
                                    <i class="fas fa-user-shield"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Admin</h5>
                                    <p class="card-text text-muted small mb-0">Manage and publish Daily Signals, Coast Guard Generals, and Memos.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Admin
                                </span>
                            </div>
                        </div>
                    </asp:LinkButton>
                </asp:Panel>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlAdminHub" runat="server" Visible="false">
            <div class="mb-3">
                <asp:LinkButton ID="btnBackFromAdmin" runat="server" CssClass="btn btn-outline-secondary btn-sm font-weight-bold" OnClick="btnBackToHub_Click">
                    <i class="fas fa-arrow-left mr-1"></i> Back to SLCG Generals / Signal / Memos
                </asp:LinkButton>
            </div>
            <div class="row">
                <asp:Panel ID="pnlAdminGeneralsCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="CoastGuardGenerals_Upload.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-generals">
                                    <i class="fas fa-file-alt"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Coast Guard Generals</h5>
                                    <p class="card-text text-muted small mb-0">Upload, manage, and publish Sri Lanka Coast Guard General Orders.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Coast Guard Generals
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>

                <asp:Panel ID="pnlAdminSignalsCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="DailySignals_Upload.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-signals">
                                    <i class="fas fa-broadcast-tower"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Daily Signals</h5>
                                    <p class="card-text text-muted small mb-0">Upload, manage, and publish daily operational signals and dispatches.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Daily Signals
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>

                <asp:Panel ID="pnlAdminSlcgoCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="SLCGO_Upload.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-slcgo">
                                    <i class="fas fa-book-open"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">SLCGO</h5>
                                    <p class="card-text text-muted small mb-0">Upload, manage, and publish Sri Lanka Coast Guard Orders (SLCGO).</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open SLCGO
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>

                <asp:Panel ID="pnlAdminMemorandumsCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="Memorandums_Upload.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-memos">
                                    <i class="fas fa-envelope-open-text"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Memorandums / Letters &amp; Standing Orders</h5>
                                    <p class="card-text text-muted small mb-0">Upload, manage, and publish official Memorandums and Standing Orders.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Memorandums / Letters &amp; Standing Orders
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>

                <asp:Panel ID="pnlAdminFormsAndDocumentsCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="FormsAndDocuments_Upload.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-forms">
                                    <i class="fas fa-folder-open"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Forms and Other Documents</h5>
                                    <p class="card-text text-muted small mb-0">Upload, manage, and publish official forms, templates, and other documents.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Forms and Other Documents
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>

                <asp:Panel ID="pnlAdminMinutesOfMeetingCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="MinutesOfMeeting_Upload.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-minutes">
                                    <i class="fas fa-clipboard-list"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Minutes of the Meeting</h5>
                                    <p class="card-text text-muted small mb-0">Upload, manage, and publish official Minutes of the Meeting.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Minutes of the Meeting
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>

                <asp:Panel ID="pnlAdminBungalowCard" runat="server" CssClass="col-md-6 col-lg-4 mb-4">
                    <a href="HolidayBungalow_Availability.aspx" target="_blank" rel="noopener noreferrer" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="speed-access-header">
                                <span class="speed-access-icon speed-icon-bungalow">
                                    <i class="fas fa-umbrella-beach"></i>
                                </span>
                                <div>
                                    <h5 class="card-title font-weight-bold mb-1">Holiday Bungalow Availability</h5>
                                    <p class="card-text text-muted small mb-0">Mark Confirmed &amp; Pencil bookings and manage Holiday Bungalow calendar.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Manage Bungalow Bookings
                                </span>
                            </div>
                        </div>
                    </a>
                </asp:Panel>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlDevNotice" runat="server" Visible="false">
            <div class="card shadow-sm dev-notice-card">
                <div class="card-body text-center p-5">
                    <div class="dev-notice-icon mb-4">
                        <i class="fas fa-tools"></i>
                    </div>
                    <span class="badge badge-info px-3 py-1 mb-3">Feature Notice</span>
                    <h4 class="font-weight-bold text-dark mb-3">Module Under Development</h4>
                    <p class="text-muted mb-4" style="font-size: 1.02rem; line-height: 1.6;">
                        The <strong><asp:Label ID="lblSelectedModule" runat="server" Text="SLCG Generals / Signal / Memos"></asp:Label></strong>
                        module is currently under active development and will be enabled in an upcoming release. Thank you for your patience.
                    </p>
                    <asp:LinkButton ID="btnBackToHub" runat="server" CssClass="btn btn-primary font-weight-bold px-4" OnClick="btnBackToHub_Click">
                        <i class="fas fa-arrow-left mr-2"></i> Back to SLCG Generals / Signal / Memos
                    </asp:LinkButton>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
