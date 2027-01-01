<%@ Page Title="SLCGO - Upload & Archive" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCGO_Upload.aspx.cs" Inherits="CG_Dashboard.SLCGO_Upload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .cg-page-shell {
            max-width: 1180px;
            margin: 0 auto;
            padding: 1.25rem 1.25rem 3rem;
        }
        .cg-card {
            background: #ffffff;
            border: 1px solid #dbe5ee;
            border-radius: 14px;
            box-shadow: 0 6px 20px rgba(15, 49, 73, 0.06);
            overflow: hidden;
        }
        .cg-card-accent {
            border-top: 4px solid #0f5275;
        }
        .cg-card-header {
            padding: 1rem 1.4rem;
            border-bottom: 1px solid #e8eff5;
            background: #f8fbfd;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 0.75rem;
        }
        .cg-card-title {
            font-size: 1.05rem;
            font-weight: 700;
            color: #10324d;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 0.55rem;
        }
        .cg-card-title i {
            color: #0f5275;
        }
        .cg-form-label {
            font-size: 0.86rem;
            font-weight: 700;
            color: #1e3a52;
            margin-bottom: 0.4rem;
        }
        .cg-input {
            width: 100% !important;
            max-width: none !important;
            border-radius: 8px;
            border: 1px solid #cbd8e4;
            padding: 0.55rem 0.8rem;
            height: auto;
            font-size: 0.94rem;
            transition: border-color 0.15s ease, box-shadow 0.15s ease;
        }
        .cg-input:focus {
            border-color: #0f5275;
            box-shadow: 0 0 0 3px rgba(15, 82, 117, 0.12);
        }
        .cg-dropzone {
            position: relative;
            border: 2px dashed #b9cad8;
            border-radius: 12px;
            background: #f8fbfd;
            padding: 1.35rem 1.25rem;
            text-align: center;
            cursor: pointer;
            transition: border-color 0.18s ease, background-color 0.18s ease;
        }
        .cg-dropzone:hover,
        .cg-dropzone.is-dragover {
            border-color: #0f5275;
            background: #eef6fb;
        }
        .cg-dropzone.has-file {
            border-style: solid;
            border-color: #0d9488;
            background: #f0fdfa;
        }
        .cg-dropzone-input {
            position: absolute;
            inset: 0;
            width: 100%;
            height: 100%;
            opacity: 0;
            cursor: pointer;
        }
        .cg-dropzone-icon {
            width: 46px;
            height: 46px;
            border-radius: 12px;
            background: #e2eff8;
            color: #0f5275;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 1.3rem;
            margin-bottom: 0.5rem;
        }
        .cg-dropzone.has-file .cg-dropzone-icon {
            background: #ccfbf1;
            color: #0f766e;
        }
        .cg-btn-primary {
            background: #0f5275;
            border-color: #0f5275;
            color: #ffffff;
            border-radius: 8px;
            font-weight: 600;
            padding: 0.55rem 1.35rem;
        }
        .cg-btn-primary:hover {
            background: #0b3f5b;
            border-color: #0b3f5b;
            color: #ffffff;
        }
        .cg-search-bar {
            background: #f8fbfd;
            border-bottom: 1px solid #e8eff5;
            padding: 1rem 1.4rem;
        }
        .cg-table th {
            background: #f4f8fb;
            color: #1a3b56;
            font-weight: 700;
            font-size: 0.78rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            border-top: none;
            border-bottom: 1px solid #dbe5ee;
            padding: 0.8rem 1rem;
        }
        .cg-table td {
            vertical-align: middle;
            padding: 0.85rem 1rem;
            border-color: #edf2f7;
            font-size: 0.92rem;
        }
        .cg-table tbody tr:hover {
            background-color: #f9fcfe;
        }
        .cg-date-pill {
            display: inline-block;
            background: #edf5fb;
            color: #0f5275;
            font-weight: 700;
            font-size: 0.84rem;
            padding: 0.28rem 0.65rem;
            border-radius: 6px;
            white-space: nowrap;
        }
        .cg-topic-title {
            font-weight: 600;
            color: #102a43;
            margin-bottom: 0.15rem;
        }
        .cg-file-meta {
            font-size: 0.82rem;
            color: #627d98;
        }
        .cg-action-btn {
            border-radius: 7px;
            font-weight: 600;
            font-size: 0.83rem;
            padding: 0.35rem 0.75rem;
        }
        .cg-empty-state {
            padding: 2.5rem 1rem;
            text-align: center;
            color: #627d98;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="cg-page-shell">
        <!-- Page Header -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 pb-3 border-bottom">
            <div class="mb-2 mb-md-0">
                <h3 class="font-weight-bold mb-1" style="color: #0f3c58;">
                    <i class="fas fa-broadcast-tower text-info mr-2"></i>SLCGO
                </h3>
                <p class="text-muted mb-0 small">Upload daily operational signals (PDF) and browse or search past uploads.</p>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="SLCG_Generals_Memos.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.84rem;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <!-- Status Alert -->
        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show mb-4 shadow-sm" role="alert">
            <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
            <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </button>
        </asp:Panel>

        <!-- Upload Card -->
        <div class="cg-card cg-card-accent mb-4">
            <div class="cg-card-header">
                <h5 class="cg-card-title">
                    <i class="fas fa-cloud-upload-alt"></i> Upload New PDF
                </h5>
                <span class="badge badge-light border text-secondary px-2 py-1">PDF Format Only</span>
            </div>
            <div class="p-4">
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label for="<%= txtUploadDate.ClientID %>" class="cg-form-label">
                            Upload Date <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtUploadDate" runat="server" TextMode="Date" CssClass="form-control cg-input"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label for="<%= txtTopic.ClientID %>" class="cg-form-label">
                            SLCGO No. / Title <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtTopic" runat="server" CssClass="form-control cg-input" MaxLength="250" placeholder="SLCGO YYYY-MM-DD"></asp:TextBox>
                    </div>
                    <div class="col-md-5 mb-3">
                        <label for="<%= txtSubject.ClientID %>" class="cg-form-label">
                            Topic / Subject of Document
                        </label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control cg-input" MaxLength="500" placeholder="Enter topic / subject of the uploaded document"></asp:TextBox>
                    </div>
                </div>

                <div class="mb-3">
                    <label class="cg-form-label d-block">
                        PDF Document <span class="text-danger">*</span>
                    </label>
                    <div id="cgDropzone" class="cg-dropzone">
                        <asp:FileUpload ID="fuPdfFile" runat="server" CssClass="cg-dropzone-input" accept=".pdf,application/pdf" />
                        <div class="cg-dropzone-icon">
                            <i class="fas fa-file-upload" id="cgDropIcon"></i>
                        </div>
                        <div id="cgDropTitle" class="font-weight-bold text-dark" style="font-size: 0.95rem;">
                            Click to select a PDF file or drag and drop here
                        </div>
                        <div id="cgDropSub" class="text-muted small mt-1">
                            Only .pdf files are accepted
                        </div>
                    </div>
                </div>

                <div class="d-flex justify-content-between align-items-center flex-wrap pt-2">
                    <small id="cgClientError" class="text-danger font-weight-bold d-none"></small>
                    <div class="ml-auto">
                        <asp:Button ID="btnUpload" runat="server" Text="Upload PDF" CssClass="btn cg-btn-primary shadow-sm"
                            OnClientClick="return cgValidateAndSubmit(this);" OnClick="btnUpload_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Search Past Uploads Card -->
        <div class="cg-card mb-4">
            <div class="cg-card-header">
                <h5 class="cg-card-title">
                    <i class="fas fa-search"></i> Search Past Uploads
                </h5>
                <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                    <asp:Label ID="lblResultCount" runat="server" Text="Enter search criteria"></asp:Label>
                </span>
            </div>

            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="cg-search-bar">
                <div class="row align-items-end">
                    <div class="col-md-5 mb-2 mb-md-0">
                        <label for="<%= txtSearchQuery.ClientID %>" class="cg-form-label small text-muted mb-1">Search Topic, File Name, Date, or Uploader</label>
                        <asp:TextBox ID="txtSearchQuery" runat="server" CssClass="form-control cg-input" autocomplete="off" placeholder="Type topic, date (YYYY-MM-DD), file name..."></asp:TextBox>
                    </div>
                    <div class="col-md-3 mb-2 mb-md-0">
                        <label for="<%= txtSearchDate.ClientID %>" class="cg-form-label small text-muted mb-1">Filter by Date</label>
                        <asp:TextBox ID="txtSearchDate" runat="server" TextMode="Date" CssClass="form-control cg-input"></asp:TextBox>
                    </div>
                    <div class="col-md-4 d-flex">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn cg-btn-primary mr-2 flex-fill" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnResetSearch" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" style="border-radius: 8px;" OnClick="btnResetSearch_Click" CausesValidation="false" />
                    </div>
                </div>
            </asp:Panel>

            <div id="cgLiveSearchContainer" class="table-responsive d-none"></div>

            <asp:Panel ID="pnlSearchResults" runat="server" Visible="false">
                <div class="table-responsive">
                    <asp:GridView ID="gvUploads" runat="server" AutoGenerateColumns="false" CssClass="table cg-table mb-0"
                        GridLines="None" ShowHeaderWhenEmpty="false">
                        <EmptyDataTemplate>
                            <div class="cg-empty-state">
                                <i class="fas fa-search fa-2x mb-2 text-muted"></i>
                                <div class="font-weight-bold text-dark">No matching uploads found</div>
                                <div class="small">Try a different keyword or date filter.</div>
                            </div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="Date" ItemStyle-Width="125px">
                                <ItemTemplate>
                                    <span class="cg-date-pill"><%# Eval("DocumentDate", "{0:yyyy-MM-dd}") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Topic &amp; Document">
                                <ItemTemplate>
                                    <div class="cg-topic-title"><%# Server.HtmlEncode(Convert.ToString(Eval("Topic"))) %></div>
                                    <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("DocumentSubject"))) %>'>
                                        <div class="small font-weight-bold text-primary mb-1"><%# Server.HtmlEncode(Convert.ToString(Eval("DocumentSubject"))) %></div>
                                    </asp:PlaceHolder>
                                    <div class="cg-file-meta">
                                        <i class="fas fa-file-pdf text-danger mr-1"></i><%# Server.HtmlEncode(Convert.ToString(Eval("OriginalFileName"))) %>
                                        &middot; <%# FormatFileSize(Eval("FileSizeBytes")) %>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Uploaded By" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <div class="font-weight-bold text-dark" style="font-size: 0.88rem;"><%# Server.HtmlEncode(Convert.ToString(Eval("UploadedByDisplay"))) %></div>
                                    <div class="text-muted" style="font-size: 0.8rem;"><%# Eval("UploadedLocalTime", "{0:yyyy-MM-dd HH:mm}") %></div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="230px" ItemStyle-CssClass="text-nowrap text-right" HeaderStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") %>' target="_blank" rel="noopener noreferrer"
                                       class="btn btn-sm btn-outline-primary cg-action-btn mr-1" title="Open PDF in new tab">
                                        <i class="fas fa-eye mr-1"></i>View
                                    </a>
                                    <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") + "&download=1" %>'
                                       class="btn btn-sm btn-outline-secondary cg-action-btn mr-1" title="Download PDF">
                                        <i class="fas fa-download"></i>
                                    </a>
                                    <button type="button"
                                        class="btn btn-sm btn-outline-info cg-action-btn mr-1"
                                        title="Edit Topic / Subject"
                                        data-upload-id='<%# Eval("UploadID") %>'
                                        data-upload-topic='<%# Server.HtmlEncode(Convert.ToString(Eval("Topic"))) %>'
                                        data-upload-subject='<%# Server.HtmlEncode(Convert.ToString(Eval("DocumentSubject"))) %>'
                                        data-upload-file='<%# Server.HtmlEncode(Convert.ToString(Eval("OriginalFileName"))) %>'
                                        onclick="cgOpenEditModal(this);">
                                        <i class="fas fa-edit"></i>
                                    </button>
                                    <asp:PlaceHolder ID="phDeleteSearch" runat="server" Visible='<%# CanDeleteDocument %>'>
                                        <button type="button"
                                            class="btn btn-sm btn-outline-danger cg-action-btn"
                                            title="Remove PDF"
                                            data-upload-id='<%# Eval("UploadID") %>'
                                            data-upload-topic='<%# Server.HtmlEncode(Convert.ToString(Eval("Topic"))) %>'
                                            data-upload-file='<%# Server.HtmlEncode(Convert.ToString(Eval("OriginalFileName"))) %>'
                                            onclick="cgOpenDeleteModal(this);">
                                            <i class="fas fa-trash-alt"></i>
                                        </button>
                                    </asp:PlaceHolder>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>
        </div>

        <!-- Latest 5 Documents (Always Visible) -->
        <div class="cg-card">
            <div class="cg-card-header">
                <h5 class="cg-card-title">
                    <i class="fas fa-clock"></i> Latest 5 Documents
                </h5>
                <div class="d-flex align-items-center flex-wrap" style="gap: 0.5rem;">
                    <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                        <asp:Label ID="lblLatestCount" runat="server" Text="0 records"></asp:Label>
                    </span>
                    <a href="SLCGO_View.aspx" target="_blank" rel="noopener noreferrer" class="btn btn-sm btn-outline-primary font-weight-bold" style="border-radius: 8px;">
                        <i class="fas fa-calendar-alt mr-1"></i>View Available Documents
                    </a>
                </div>
            </div>
            <div class="table-responsive">
                <asp:GridView ID="gvLatestUploads" runat="server" AutoGenerateColumns="false" CssClass="table cg-table mb-0"
                    GridLines="None" ShowHeaderWhenEmpty="false">
                    <EmptyDataTemplate>
                        <div class="cg-empty-state">
                            <i class="fas fa-folder-open fa-2x mb-2 text-muted"></i>
                            <div class="font-weight-bold text-dark">No signals uploaded yet</div>
                            <div class="small">Upload a PDF above to see it here.</div>
                        </div>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="Date" ItemStyle-Width="125px">
                            <ItemTemplate>
                                <span class="cg-date-pill"><%# Eval("DocumentDate", "{0:yyyy-MM-dd}") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Topic &amp; Document">
                            <ItemTemplate>
                                <div class="cg-topic-title"><%# Server.HtmlEncode(Convert.ToString(Eval("Topic"))) %></div>
                                <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("DocumentSubject"))) %>'>
                                    <div class="small font-weight-bold text-primary mb-1"><%# Server.HtmlEncode(Convert.ToString(Eval("DocumentSubject"))) %></div>
                                </asp:PlaceHolder>
                                <div class="cg-file-meta">
                                    <i class="fas fa-file-pdf text-danger mr-1"></i><%# Server.HtmlEncode(Convert.ToString(Eval("OriginalFileName"))) %>
                                    &middot; <%# FormatFileSize(Eval("FileSizeBytes")) %>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Uploaded By" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <div class="font-weight-bold text-dark" style="font-size: 0.88rem;"><%# Server.HtmlEncode(Convert.ToString(Eval("UploadedByDisplay"))) %></div>
                                <div class="text-muted" style="font-size: 0.8rem;"><%# Eval("UploadedLocalTime", "{0:yyyy-MM-dd HH:mm}") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="230px" ItemStyle-CssClass="text-nowrap text-right" HeaderStyle-CssClass="text-right">
                            <ItemTemplate>
                                <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") %>' target="_blank" rel="noopener noreferrer"
                                   class="btn btn-sm btn-outline-primary cg-action-btn mr-1" title="Open PDF in new tab">
                                    <i class="fas fa-eye mr-1"></i>View
                                </a>
                                <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") + "&download=1" %>'
                                   class="btn btn-sm btn-outline-secondary cg-action-btn mr-1" title="Download PDF">
                                    <i class="fas fa-download"></i>
                                </a>
                                <button type="button"
                                    class="btn btn-sm btn-outline-info cg-action-btn mr-1"
                                    title="Edit Topic / Subject"
                                    data-upload-id='<%# Eval("UploadID") %>'
                                    data-upload-topic='<%# Server.HtmlEncode(Convert.ToString(Eval("Topic"))) %>'
                                    data-upload-subject='<%# Server.HtmlEncode(Convert.ToString(Eval("DocumentSubject"))) %>'
                                    data-upload-file='<%# Server.HtmlEncode(Convert.ToString(Eval("OriginalFileName"))) %>'
                                    onclick="cgOpenEditModal(this);">
                                    <i class="fas fa-edit"></i>
                                </button>
                                <asp:PlaceHolder ID="phDeleteLatest" runat="server" Visible='<%# CanDeleteDocument %>'>
                                    <button type="button"
                                        class="btn btn-sm btn-outline-danger cg-action-btn"
                                        title="Remove PDF"
                                        data-upload-id='<%# Eval("UploadID") %>'
                                        data-upload-topic='<%# Server.HtmlEncode(Convert.ToString(Eval("Topic"))) %>'
                                        data-upload-file='<%# Server.HtmlEncode(Convert.ToString(Eval("OriginalFileName"))) %>'
                                        onclick="cgOpenDeleteModal(this);">
                                        <i class="fas fa-trash-alt"></i>
                                    </button>
                                </asp:PlaceHolder>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Edit Topic / Subject Modal with Password Verification -->
    <div class="modal fade" id="cgEditModal" tabindex="-1" role="dialog" aria-labelledby="cgEditModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <asp:Panel ID="pnlEditModal" runat="server" DefaultButton="btnConfirmEdit" CssClass="modal-content" style="border-radius: 14px; border: none; overflow: hidden;">
                <div class="modal-header text-white" style="background: #0f5275;">
                    <h5 class="modal-title font-weight-bold" id="cgEditModalLabel">
                        <i class="fas fa-edit mr-2"></i>Edit Document Topic / Subject
                    </h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body p-4">
                    <asp:HiddenField ID="hdnEditUploadId" runat="server" />
                    <div class="p-2 px-3 mb-3 rounded bg-light border small text-secondary">
                        <i class="fas fa-file-pdf text-danger mr-1"></i><span id="cgEditFileText" class="font-weight-bold text-dark"></span>
                    </div>
                    <div class="form-group mb-3">
                        <label for="<%= txtEditTopic.ClientID %>" class="cg-form-label">
                            SLCGO No. / Title <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtEditTopic" runat="server" CssClass="form-control cg-input" MaxLength="250"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label for="<%= txtEditSubject.ClientID %>" class="cg-form-label">
                            Topic / Subject of Document
                        </label>
                        <asp:TextBox ID="txtEditSubject" runat="server" CssClass="form-control cg-input" MaxLength="500" placeholder="Enter topic / subject of the uploaded document"></asp:TextBox>
                    </div>
                    <div class="form-group mb-1">
                        <label for="<%= txtEditPassword.ClientID %>" class="cg-form-label">
                            Enter Your Password <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtEditPassword" runat="server" TextMode="Password" CssClass="form-control cg-input" autocomplete="new-password" placeholder="Enter your login password to confirm"></asp:TextBox>
                        <small id="cgEditError" class="text-danger font-weight-bold d-none mt-1"></small>
                    </div>
                </div>
                <div class="modal-footer bg-light">
                    <button type="button" class="btn btn-outline-secondary font-weight-bold" style="border-radius: 8px;" data-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnConfirmEdit" runat="server" Text="Verify &amp; Save" CssClass="btn cg-btn-primary font-weight-bold" style="border-radius: 8px;"
                        OnClientClick="return cgValidateEditModal(this);" OnClick="btnConfirmEdit_Click" CausesValidation="false" />
                </div>
            </asp:Panel>
        </div>
    </div>

    <!-- Password Verification Modal for Delete -->
    <div class="modal fade" id="cgDeleteModal" tabindex="-1" role="dialog" aria-labelledby="cgDeleteModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <asp:Panel ID="pnlDeleteModal" runat="server" DefaultButton="btnConfirmDelete" CssClass="modal-content" style="border-radius: 14px; border: none; overflow: hidden;">
                <div class="modal-header bg-danger text-white">
                    <h5 class="modal-title font-weight-bold" id="cgDeleteModalLabel">
                        <i class="fas fa-shield-alt mr-2"></i>Verify Password to Remove PDF
                    </h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body p-4">
                    <asp:HiddenField ID="hdnDeleteUploadId" runat="server" />
                    <div class="p-3 mb-3 rounded bg-light border">
                        <div class="small text-muted mb-1">Selected Document</div>
                        <div id="cgDeleteTopicText" class="font-weight-bold text-dark"></div>
                        <div id="cgDeleteFileText" class="small text-secondary mt-1"></div>
                    </div>
                    <div class="form-group mb-1">
                        <label for="<%= txtDeletePassword.ClientID %>" class="cg-form-label">
                            Enter Your Password <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtDeletePassword" runat="server" TextMode="Password" CssClass="form-control cg-input" autocomplete="new-password" placeholder="Enter your login password to confirm"></asp:TextBox>
                        <small id="cgDeletePwdError" class="text-danger font-weight-bold d-none mt-1"></small>
                    </div>
                </div>
                <div class="modal-footer bg-light">
                    <button type="button" class="btn btn-outline-secondary font-weight-bold" style="border-radius: 8px;" data-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnConfirmDelete" runat="server" Text="Verify &amp; Remove" CssClass="btn btn-danger font-weight-bold" style="border-radius: 8px;"
                        OnClientClick="return cgValidateDeletePassword(this);" OnClick="btnConfirmDelete_Click" CausesValidation="false" />
                </div>
            </asp:Panel>
        </div>
    </div>

    <script type="text/javascript">
        (function () {
            var dateInput = document.getElementById('<%= txtUploadDate.ClientID %>');
            var topicInput = document.getElementById('<%= txtTopic.ClientID %>');
            var fileInput = document.getElementById('<%= fuPdfFile.ClientID %>');
            var dropzone = document.getElementById('cgDropzone');
            var dropTitle = document.getElementById('cgDropTitle');
            var dropSub = document.getElementById('cgDropSub');
            var dropIcon = document.getElementById('cgDropIcon');
            var clientError = document.getElementById('cgClientError');

            if (dateInput && topicInput) {
                var lastAutoTopic = 'SLCGO ' + (dateInput.value || '');
                if (!topicInput.value.trim()) {
                    topicInput.value = lastAutoTopic;
                }
                dateInput.addEventListener('change', function () {
                    var current = topicInput.value.trim();
                    var defaultPattern = /^SLCGO\s*\d{4}-\d{2}-\d{2}$/i;
                    if (!current || current === lastAutoTopic || defaultPattern.test(current)) {
                        var nextTopic = dateInput.value ? ('SLCGO ' + dateInput.value) : 'SLCGO';
                        topicInput.value = nextTopic;
                        lastAutoTopic = nextTopic;
                    }
                });
            }

            function showClientError(msg) {
                if (!clientError) return;
                if (msg) {
                    clientError.textContent = msg;
                    clientError.classList.remove('d-none');
                } else {
                    clientError.textContent = '';
                    clientError.classList.add('d-none');
                }
            }

            function formatBytes(bytes) {
                if (!bytes || bytes <= 0) return '0 KB';
                if (bytes >= 1048576) return (bytes / 1048576).toFixed(2) + ' MB';
                return Math.max(1, Math.round(bytes / 1024)) + ' KB';
            }

            function updateFileDisplay() {
                if (!fileInput || !dropzone) return;
                var file = fileInput.files && fileInput.files[0];
                if (!file) {
                    dropzone.classList.remove('has-file');
                    dropIcon.className = 'fas fa-file-upload';
                    dropTitle.textContent = 'Click to select a PDF file or drag and drop here';
                    dropSub.textContent = 'Only .pdf files are accepted';
                    showClientError('');
                    return;
                }
                var isPdf = /\.pdf$/i.test(file.name);
                if (!isPdf) {
                    dropzone.classList.remove('has-file');
                    dropIcon.className = 'fas fa-exclamation-triangle text-danger';
                    dropTitle.textContent = file.name;
                    dropSub.textContent = 'Invalid file type. Please choose a .pdf file.';
                    showClientError('Only PDF (.pdf) files are allowed.');
                    return;
                }
                dropzone.classList.add('has-file');
                dropIcon.className = 'fas fa-check-circle';
                dropTitle.textContent = file.name;
                dropSub.textContent = 'Ready to upload (' + formatBytes(file.size) + ')';
                showClientError('');
            }

            if (fileInput && dropzone) {
                fileInput.addEventListener('change', updateFileDisplay);
                dropzone.addEventListener('dragover', function (e) {
                    e.preventDefault();
                    dropzone.classList.add('is-dragover');
                });
                dropzone.addEventListener('dragleave', function () {
                    dropzone.classList.remove('is-dragover');
                });
                dropzone.addEventListener('drop', function () {
                    dropzone.classList.remove('is-dragover');
                    setTimeout(updateFileDisplay, 50);
                });
            }

            window.cgValidateAndSubmit = function (btn) {
                if (!dateInput || !dateInput.value) {
                    showClientError('Please select an upload date.');
                    return false;
                }
                if (!fileInput || !fileInput.files || fileInput.files.length === 0) {
                    showClientError('Please select a PDF file to upload.');
                    return false;
                }
                var file = fileInput.files[0];
                if (!/\.pdf$/i.test(file.name)) {
                    showClientError('Only PDF (.pdf) files are allowed.');
                    return false;
                }
                showClientError('');
                if (btn) {
                    btn.value = 'Uploading...';
                    setTimeout(function () { btn.disabled = true; }, 10);
                }
                return true;
            };

            var hdnEditId = document.getElementById('<%= hdnEditUploadId.ClientID %>');
            var txtEditTop = document.getElementById('<%= txtEditTopic.ClientID %>');
            var txtEditSubj = document.getElementById('<%= txtEditSubject.ClientID %>');
            var txtEditPwd = document.getElementById('<%= txtEditPassword.ClientID %>');
            var editFileEl = document.getElementById('cgEditFileText');
            var editErrEl = document.getElementById('cgEditError');

            window.cgOpenEditModal = function (el) {
                if (!el || !hdnEditId) return;
                hdnEditId.value = el.getAttribute('data-upload-id') || '';
                if (txtEditTop) txtEditTop.value = el.getAttribute('data-upload-topic') || '';
                if (txtEditSubj) txtEditSubj.value = el.getAttribute('data-upload-subject') || '';
                if (editFileEl) editFileEl.textContent = el.getAttribute('data-upload-file') || '';
                if (txtEditPwd) txtEditPwd.value = '';
                if (editErrEl) {
                    editErrEl.textContent = '';
                    editErrEl.classList.add('d-none');
                }
                if (window.jQuery && jQuery.fn.modal) {
                    jQuery('#cgEditModal').modal('show');
                    setTimeout(function () { if (txtEditSubj) txtEditSubj.focus(); }, 250);
                }
            };

            window.cgValidateEditModal = function (btn) {
                if (!txtEditTop || !txtEditTop.value.trim()) {
                    if (editErrEl) {
                        editErrEl.textContent = 'SLCGO No. / Title is required.';
                        editErrEl.classList.remove('d-none');
                    }
                    if (txtEditTop) txtEditTop.focus();
                    return false;
                }
                if (!txtEditPwd || !txtEditPwd.value) {
                    if (editErrEl) {
                        editErrEl.textContent = 'Please enter your password to confirm changes.';
                        editErrEl.classList.remove('d-none');
                    }
                    if (txtEditPwd) txtEditPwd.focus();
                    return false;
                }
                if (editErrEl) {
                    editErrEl.textContent = '';
                    editErrEl.classList.add('d-none');
                }
                if (btn) {
                    btn.value = 'Saving...';
                    setTimeout(function () { btn.disabled = true; }, 10);
                }
                return true;
            };

            var hdnDeleteId = document.getElementById('<%= hdnDeleteUploadId.ClientID %>');
            var txtDeletePwd = document.getElementById('<%= txtDeletePassword.ClientID %>');
            var deleteTopicEl = document.getElementById('cgDeleteTopicText');
            var deleteFileEl = document.getElementById('cgDeleteFileText');
            var deletePwdError = document.getElementById('cgDeletePwdError');

            window.cgOpenDeleteModal = function (el) {
                if (!el || !hdnDeleteId) return;
                hdnDeleteId.value = el.getAttribute('data-upload-id') || '';
                if (deleteTopicEl) deleteTopicEl.textContent = el.getAttribute('data-upload-topic') || '';
                if (deleteFileEl) deleteFileEl.textContent = el.getAttribute('data-upload-file') || '';
                if (txtDeletePwd) txtDeletePwd.value = '';
                if (deletePwdError) {
                    deletePwdError.textContent = '';
                    deletePwdError.classList.add('d-none');
                }
                if (window.jQuery && jQuery.fn.modal) {
                    jQuery('#cgDeleteModal').modal('show');
                    setTimeout(function () { if (txtDeletePwd) txtDeletePwd.focus(); }, 250);
                }
            };

            window.cgValidateDeletePassword = function (btn) {
                if (!txtDeletePwd || !txtDeletePwd.value) {
                    if (deletePwdError) {
                        deletePwdError.textContent = 'Please enter your password to confirm deletion.';
                        deletePwdError.classList.remove('d-none');
                    }
                    if (txtDeletePwd) txtDeletePwd.focus();
                    return false;
                }
                if (deletePwdError) {
                    deletePwdError.textContent = '';
                    deletePwdError.classList.add('d-none');
                }
                if (btn) {
                    btn.value = 'Verifying...';
                    setTimeout(function () { btn.disabled = true; }, 10);
                }
                return true;
            };

            var qInput = document.getElementById('<%= txtSearchQuery.ClientID %>');
            var dInput = document.getElementById('<%= txtSearchDate.ClientID %>');
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            var btnReset = document.getElementById('<%= btnResetSearch.ClientID %>');
            var countLabel = document.getElementById('<%= lblResultCount.ClientID %>');
            var liveBox = document.getElementById('cgLiveSearchContainer');
            var serverPanel = document.getElementById('<%= pnlSearchResults.ClientID %>');
            var canDeleteSignals = <%= CanDeleteDocument ? "true" : "false" %>;
            if (qInput && dInput && liveBox) {
                var searchTimer = null;
                var activeController = null;

                function createActionLink(href, cls, title, iconCls, text, newTab) {
                    var a = document.createElement('a');
                    a.href = href;
                    a.className = cls;
                    a.title = title;
                    if (newTab) {
                        a.target = '_blank';
                        a.rel = 'noopener noreferrer';
                    }
                    var i = document.createElement('i');
                    i.className = iconCls;
                    a.appendChild(i);
                    if (text) a.appendChild(document.createTextNode(text));
                    return a;
                }

                function renderSignalSearchResults(items) {
                    liveBox.innerHTML = '';
                    if (!items || items.length === 0) {
                        var empty = document.createElement('div');
                        empty.className = 'cg-empty-state';
                        empty.innerHTML = '<i class="fas fa-search fa-2x mb-2 text-muted"></i><div class="font-weight-bold text-dark">No matching uploads found</div><div class="small">Try a different keyword or date filter.</div>';
                        liveBox.appendChild(empty);
                        liveBox.classList.remove('d-none');
                        if (countLabel) countLabel.textContent = '0 records found';
                        return;
                    }

                    var table = document.createElement('table');
                    table.className = 'table cg-table mb-0';
                    table.innerHTML = '<thead><tr><th style="width:125px;">Date</th><th>Topic &amp; Document</th><th style="width:200px;">Uploaded By</th><th class="text-right" style="width:230px;">Actions</th></tr></thead>';
                    var tbody = document.createElement('tbody');

                    items.forEach(function (item) {
                        var tr = document.createElement('tr');

                        var tdDate = document.createElement('td');
                        var pill = document.createElement('span');
                        pill.className = 'cg-date-pill';
                        pill.textContent = item.date || '';
                        tdDate.appendChild(pill);

                        var tdTopic = document.createElement('td');
                        var divTopic = document.createElement('div');
                        divTopic.className = 'cg-topic-title';
                        divTopic.textContent = item.topic || '';
                        tdTopic.appendChild(divTopic);
                        if (item.subject) {
                            var divSubject = document.createElement('div');
                            divSubject.className = 'small font-weight-bold text-primary mb-1';
                            divSubject.textContent = item.subject;
                            tdTopic.appendChild(divSubject);
                        }
                        var divMeta = document.createElement('div');
                        divMeta.className = 'cg-file-meta';
                        var pdfIcon = document.createElement('i');
                        pdfIcon.className = 'fas fa-file-pdf text-danger mr-1';
                        divMeta.appendChild(pdfIcon);
                        divMeta.appendChild(document.createTextNode((item.fileName || '') + ' \u00B7 ' + (item.fileSize || '')));
                        tdTopic.appendChild(divMeta);

                        var tdUser = document.createElement('td');
                        var divUser = document.createElement('div');
                        divUser.className = 'font-weight-bold text-dark';
                        divUser.style.fontSize = '0.88rem';
                        divUser.textContent = item.uploadedBy || '';
                        var divTime = document.createElement('div');
                        divTime.className = 'text-muted';
                        divTime.style.fontSize = '0.8rem';
                        divTime.textContent = item.uploadedAt || '';
                        tdUser.appendChild(divUser);
                        tdUser.appendChild(divTime);

                        var tdActions = document.createElement('td');
                        tdActions.className = 'text-nowrap text-right';
                        tdActions.appendChild(createActionLink(
                            'CoastGuardGenerals_Document.ashx?id=' + encodeURIComponent(item.id),
                            'btn btn-sm btn-outline-primary cg-action-btn mr-1',
                            'Open PDF in new tab',
                            'fas fa-eye mr-1',
                            'View',
                            true
                        ));
                        tdActions.appendChild(createActionLink(
                            'CoastGuardGenerals_Document.ashx?id=' + encodeURIComponent(item.id) + '&download=1',
                            'btn btn-sm btn-outline-secondary cg-action-btn mr-1',
                            'Download PDF',
                            'fas fa-download',
                            '',
                            false
                        ));
                        var editBtn = document.createElement('button');
                        editBtn.type = 'button';
                        editBtn.className = 'btn btn-sm btn-outline-info cg-action-btn mr-1';
                        editBtn.title = 'Edit Topic / Subject';
                        editBtn.setAttribute('data-upload-id', item.id);
                        editBtn.setAttribute('data-upload-topic', item.topic || '');
                        editBtn.setAttribute('data-upload-subject', item.subject || '');
                        editBtn.setAttribute('data-upload-file', item.fileName || '');
                        editBtn.innerHTML = '<i class="fas fa-edit"></i>';
                        editBtn.addEventListener('click', function () {
                            window.cgOpenEditModal(editBtn);
                        });
                        tdActions.appendChild(editBtn);
                        if (canDeleteSignals) {
                            var delBtn = document.createElement('button');
                            delBtn.type = 'button';
                            delBtn.className = 'btn btn-sm btn-outline-danger cg-action-btn';
                            delBtn.title = 'Remove PDF';
                            delBtn.setAttribute('data-upload-id', item.id);
                            delBtn.setAttribute('data-upload-topic', item.topic || '');
                            delBtn.setAttribute('data-upload-file', item.fileName || '');
                            delBtn.innerHTML = '<i class="fas fa-trash-alt"></i>';
                            delBtn.addEventListener('click', function () {
                                window.cgOpenDeleteModal(delBtn);
                            });
                            tdActions.appendChild(delBtn);
                        }

                        tr.appendChild(tdDate);
                        tr.appendChild(tdTopic);
                        tr.appendChild(tdUser);
                        tr.appendChild(tdActions);
                        tbody.appendChild(tr);
                    });

                    table.appendChild(tbody);
                    liveBox.appendChild(table);
                    liveBox.classList.remove('d-none');
                    if (countLabel) {
                        countLabel.textContent = items.length === 1 ? '1 record found' : (items.length + ' records found');
                    }
                }

                function runLiveSearch() {
                    var q = (qInput.value || '').trim();
                    var d = (dInput.value || '').trim();
                    if (serverPanel) serverPanel.classList.add('d-none');

                    if (!q && !d) {
                        if (activeController) activeController.abort();
                        liveBox.innerHTML = '';
                        liveBox.classList.add('d-none');
                        if (countLabel) countLabel.textContent = 'Enter search criteria';
                        return;
                    }

                    if (countLabel) countLabel.textContent = 'Searching...';
                    if (activeController) activeController.abort();
                    activeController = window.AbortController ? new AbortController() : null;

                    var url = 'CoastGuardGenerals_Search.ashx?cat=SLCGO&q=' + encodeURIComponent(q) + '&date=' + encodeURIComponent(d);
                    fetch(url, {
                        credentials: 'same-origin',
                        signal: activeController ? activeController.signal : undefined
                    })
                    .then(function (res) {
                        if (!res.ok) throw new Error('Search failed');
                        return res.json();
                    })
                    .then(function (data) {
                        renderSignalSearchResults((data && data.results) || []);
                    })
                    .catch(function (err) {
                        if (err && err.name === 'AbortError') return;
                        if (countLabel) countLabel.textContent = 'Search unavailable';
                    });
                }

                function scheduleSearch() {
                    clearTimeout(searchTimer);
                    searchTimer = setTimeout(runLiveSearch, 180);
                }

                qInput.addEventListener('input', scheduleSearch);
                dInput.addEventListener('change', runLiveSearch);

                if (btnSearch) {
                    btnSearch.addEventListener('click', function (e) {
                        e.preventDefault();
                        clearTimeout(searchTimer);
                        runLiveSearch();
                    });
                }
                if (btnReset) {
                    btnReset.addEventListener('click', function (e) {
                        e.preventDefault();
                        qInput.value = '';
                        dInput.value = '';
                        runLiveSearch();
                    });
                }
            }
        })();
    </script>
</asp:Content>
