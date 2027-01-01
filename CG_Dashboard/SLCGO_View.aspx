<%@ Page Title="SLCGO" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCGO_View.aspx.cs" Inherits="CG_Dashboard.SLCGO_View" %>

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
        .cg-date-bundle {
            border: 1px solid #d5e2ed;
            border-radius: 12px;
            background: #ffffff;
            padding: 0.9rem 1.05rem;
            cursor: pointer;
            transition: all 0.16s ease;
            display: flex;
            align-items: center;
            justify-content: space-between;
            width: 100%;
            text-align: left;
        }
        .cg-date-bundle:hover {
            border-color: #0f5275;
            background: #f4f9fd;
            transform: translateY(-1px);
            box-shadow: 0 4px 12px rgba(15, 82, 117, 0.08);
        }
        .cg-date-bundle.active {
            border-color: #0f5275;
            background: #e9f4fb;
            box-shadow: 0 0 0 2px rgba(15, 82, 117, 0.15);
        }
        .cg-bundle-date {
            font-weight: 700;
            color: #0f3c58;
            font-size: 0.96rem;
        }
        .cg-bundle-count {
            background: #e3f0fa;
            color: #0f5275;
            font-weight: 700;
            font-size: 0.78rem;
            padding: 0.22rem 0.6rem;
            border-radius: 999px;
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
                <p class="text-muted mb-0 small">Browse and search Sri Lanka Coast Guard Orders (SLCGO).</p>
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

        <!-- Search Past Uploads Card -->
        <div class="cg-card mb-4">
            <div class="cg-card-header">
                <h5 class="cg-card-title">
                    <i class="fas fa-search"></i> Search Past SLCGO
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
                                <div class="font-weight-bold text-dark">No matching signals found</div>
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
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="175px" ItemStyle-CssClass="text-nowrap text-right" HeaderStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") %>' target="_blank" rel="noopener noreferrer"
                                       class="btn btn-sm btn-outline-primary cg-action-btn mr-1" title="Open PDF in new tab">
                                        <i class="fas fa-eye mr-1"></i>View
                                    </a>
                                    <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") + "&download=1" %>'
                                       class="btn btn-sm btn-outline-secondary cg-action-btn" title="Download PDF">
                                        <i class="fas fa-download"></i>
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>
        </div>

        <!-- Latest Documents (Always Visible) -->
        <div class="cg-card mb-4">
            <div class="cg-card-header">
                <h5 class="cg-card-title">
                    <i class="fas fa-clock"></i> Latest SLCGO
                </h5>
                <div class="d-flex align-items-center flex-wrap" style="gap: 0.5rem;">
                    <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                        <asp:Label ID="lblLatestCount" runat="server" Text="0 records"></asp:Label>
                    </span>
                    <button type="button" id="btnTogglePreviousSignals" class="btn btn-sm btn-outline-primary font-weight-bold" style="border-radius: 8px;">
                        <i class="fas fa-calendar-alt mr-1"></i>View Available SLCGO
                    </button>
                </div>
            </div>
            <div class="table-responsive">
                <asp:GridView ID="gvLatestUploads" runat="server" AutoGenerateColumns="false" CssClass="table cg-table mb-0"
                    GridLines="None" ShowHeaderWhenEmpty="false">
                    <EmptyDataTemplate>
                        <div class="cg-empty-state">
                            <i class="fas fa-folder-open fa-2x mb-2 text-muted"></i>
                            <div class="font-weight-bold text-dark">No SLCGO documents available</div>
                            <div class="small">Published SLCGO will appear here.</div>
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
                        <asp:TemplateField HeaderText="Document" ItemStyle-Width="175px" ItemStyle-CssClass="text-nowrap text-right" HeaderStyle-CssClass="text-right">
                            <ItemTemplate>
                                <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") %>' target="_blank" rel="noopener noreferrer"
                                   class="btn btn-sm btn-outline-primary cg-action-btn mr-1" title="Open PDF in new tab">
                                    <i class="fas fa-eye mr-1"></i>View
                                </a>
                                <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") + "&download=1" %>'
                                   class="btn btn-sm btn-outline-secondary cg-action-btn" title="Download PDF">
                                    <i class="fas fa-download"></i>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- Previous Signals By Date (Toggled by "View Available SLCGO") -->
        <div id="cgPreviousSignalsCard" class="cg-card d-none">
            <div class="cg-card-header">
                <h5 class="cg-card-title">
                    <i class="fas fa-folder"></i> Previous SLCGO by Date
                </h5>
                <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                    <asp:Label ID="lblPreviousDatesCount" runat="server" Text="0 dates"></asp:Label>
                </span>
            </div>
            <div class="p-4">
                <asp:Panel ID="pnlNoPreviousSignals" runat="server" Visible="false" CssClass="cg-empty-state py-3">
                    <i class="fas fa-calendar-times fa-2x mb-2 text-muted"></i>
                    <div class="font-weight-bold text-dark">No previous daily signals found</div>
                    <div class="small">Earlier dates will appear here once signals from more than one date are uploaded.</div>
                </asp:Panel>

                <asp:Panel ID="pnlPreviousDateBundles" runat="server" Visible="false">
                    <div class="small text-muted mb-3">Select a date below to view its daily signals:</div>
                    <div class="row">
                        <asp:Repeater ID="rptPreviousDateBundles" runat="server">
                            <ItemTemplate>
                                <div class="col-sm-6 col-md-4 col-lg-3 mb-3">
                                    <button type="button" class="cg-date-bundle" data-bundle-date='<%# Eval("DateKey") %>' onclick="cgSelectSignalBundle(this);">
                                        <span class="cg-bundle-date">
                                            <i class="fas fa-calendar-day text-info mr-2"></i><%# Eval("DateKey") %>
                                        </span>
                                        <span class="cg-bundle-count"><%# Eval("CountLabel") %></span>
                                    </button>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <asp:Repeater ID="rptPreviousDateGroups" runat="server" OnItemDataBound="rptPreviousDateGroups_ItemDataBound">
                        <ItemTemplate>
                            <div class="cg-date-group d-none mt-3 border rounded overflow-hidden" data-group-date='<%# Eval("DateKey") %>'>
                                <div class="px-3 py-2 bg-light border-bottom d-flex justify-content-between align-items-center">
                                    <span class="font-weight-bold text-dark">
                                        <i class="fas fa-broadcast-tower text-info mr-2"></i>SLCGO for <%# Eval("DateKey") %>
                                    </span>
                                    <span class="badge badge-light border text-secondary"><%# Eval("CountLabel") %></span>
                                </div>
                                <div class="table-responsive">
                                    <asp:GridView ID="gvGroupSignals" runat="server" AutoGenerateColumns="false" CssClass="table cg-table mb-0" GridLines="None">
                                        <Columns>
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
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="175px" ItemStyle-CssClass="text-nowrap text-right" HeaderStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") %>' target="_blank" rel="noopener noreferrer"
                                                       class="btn btn-sm btn-outline-primary cg-action-btn mr-1" title="Open PDF in new tab">
                                                        <i class="fas fa-eye mr-1"></i>View
                                                    </a>
                                                    <a href='<%# "CoastGuardGenerals_Document.ashx?id=" + Eval("UploadID") + "&download=1" %>'
                                                       class="btn btn-sm btn-outline-secondary cg-action-btn" title="Download PDF">
                                                        <i class="fas fa-download"></i>
                                                    </a>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </asp:Panel>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        (function () {
            var qInput = document.getElementById('<%= txtSearchQuery.ClientID %>');
            var dInput = document.getElementById('<%= txtSearchDate.ClientID %>');
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            var btnReset = document.getElementById('<%= btnResetSearch.ClientID %>');
            var countLabel = document.getElementById('<%= lblResultCount.ClientID %>');
            var liveBox = document.getElementById('cgLiveSearchContainer');
            var serverPanel = document.getElementById('<%= pnlSearchResults.ClientID %>');
            if (!qInput || !dInput || !liveBox) return;

            var timer = null;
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

            function renderResults(items) {
                liveBox.innerHTML = '';
                if (!items || items.length === 0) {
                    var empty = document.createElement('div');
                    empty.className = 'cg-empty-state';
                    empty.innerHTML = '<i class="fas fa-search fa-2x mb-2 text-muted"></i><div class="font-weight-bold text-dark">No matching signals found</div><div class="small">Try a different keyword or date filter.</div>';
                    liveBox.appendChild(empty);
                    liveBox.classList.remove('d-none');
                    if (countLabel) countLabel.textContent = '0 records found';
                    return;
                }

                var table = document.createElement('table');
                table.className = 'table cg-table mb-0';
                table.innerHTML = '<thead><tr><th style="width:125px;">Date</th><th>Topic &amp; Document</th><th style="width:200px;">Uploaded By</th><th class="text-right" style="width:175px;">Document</th></tr></thead>';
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
                        'btn btn-sm btn-outline-secondary cg-action-btn',
                        'Download PDF',
                        'fas fa-download',
                        '',
                        false
                    ));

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
                    renderResults((data && data.results) || []);
                })
                .catch(function (err) {
                    if (err && err.name === 'AbortError') return;
                    if (countLabel) countLabel.textContent = 'Search unavailable';
                });
            }

            function scheduleSearch() {
                clearTimeout(timer);
                timer = setTimeout(runLiveSearch, 180);
            }

            qInput.addEventListener('input', scheduleSearch);
            dInput.addEventListener('change', runLiveSearch);

            if (btnSearch) {
                btnSearch.addEventListener('click', function (e) {
                    e.preventDefault();
                    clearTimeout(timer);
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

            var btnTogglePrev = document.getElementById('btnTogglePreviousSignals');
            var prevCard = document.getElementById('cgPreviousSignalsCard');
            if (btnTogglePrev && prevCard) {
                btnTogglePrev.addEventListener('click', function () {
                    var isHidden = prevCard.classList.contains('d-none');
                    if (isHidden) {
                        prevCard.classList.remove('d-none');
                        btnTogglePrev.innerHTML = '<i class="fas fa-eye-slash mr-1"></i>Hide Previous Signals';
                        prevCard.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
                    } else {
                        prevCard.classList.add('d-none');
                        btnTogglePrev.innerHTML = '<i class="fas fa-calendar-alt mr-1"></i>View Available SLCGO';
                    }
                });
            }

            window.cgSelectSignalBundle = function (btn) {
                if (!btn) return;
                var selectedDate = btn.getAttribute('data-bundle-date');
                var allButtons = document.querySelectorAll('.cg-date-bundle');
                for (var i = 0; i < allButtons.length; i++) {
                    allButtons[i].classList.remove('active');
                }
                btn.classList.add('active');

                var allGroups = document.querySelectorAll('.cg-date-group');
                for (var j = 0; j < allGroups.length; j++) {
                    if (allGroups[j].getAttribute('data-group-date') === selectedDate) {
                        allGroups[j].classList.remove('d-none');
                    } else {
                        allGroups[j].classList.add('d-none');
                    }
                }
            };
        })();
    </script>
</asp:Content>
