<%@ Page Title="Manage User Access" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Manage_User_Access.aspx.cs" Inherits="CG_Dashboard.Manage_User_Access" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .mua-shell {
            max-width: 1220px;
            margin: 0 auto;
            padding: 1.25rem 1.25rem 3rem;
        }
        .mua-card {
            background: #ffffff;
            border: 1px solid #dbe5ee;
            border-radius: 14px;
            box-shadow: 0 6px 20px rgba(15, 49, 73, 0.06);
            overflow: hidden;
            margin-bottom: 1.5rem;
        }
        .mua-card-accent {
            border-top: 4px solid #0f5275;
        }
        .mua-card-header {
            padding: 1rem 1.4rem;
            border-bottom: 1px solid #e8eff5;
            background: #f8fbfd;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 0.75rem;
        }
        .mua-card-title {
            font-size: 1.05rem;
            font-weight: 700;
            color: #10324d;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 0.55rem;
        }
        .mua-card-title i {
            color: #0f5275;
        }
        .mua-input {
            width: 100% !important;
            max-width: none !important;
            border-radius: 8px;
            border: 1px solid #cbd8e4;
            padding: 0.52rem 0.8rem;
            height: auto;
            font-size: 0.93rem;
        }
        .mua-btn-primary {
            background: #0f5275;
            border-color: #0f5275;
            color: #ffffff;
            border-radius: 8px;
            font-weight: 600;
            padding: 0.52rem 1.25rem;
        }
        .mua-btn-primary:hover {
            background: #0b3f5b;
            border-color: #0b3f5b;
            color: #ffffff;
        }
        .mua-table th {
            background: #f4f8fb;
            color: #1a3b56;
            font-weight: 700;
            font-size: 0.78rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            border-top: none;
            border-bottom: 1px solid #dbe5ee;
            padding: 0.7rem 1rem;
        }
        .mua-table td {
            vertical-align: middle;
            padding: 0.65rem 1rem;
            border-color: #edf2f7;
            font-size: 0.91rem;
        }
        .mua-badge-admin {
            background: #fee2e2;
            color: #991b1b;
            font-size: 0.74rem;
            font-weight: 700;
            padding: 0.2rem 0.55rem;
            border-radius: 6px;
        }
        .mua-badge-speed {
            background: #e0f2fe;
            color: #075985;
            font-size: 0.74rem;
            font-weight: 700;
            padding: 0.2rem 0.55rem;
            border-radius: 6px;
        }
        .mua-system-header {
            background: #eef5fa;
            color: #0f3c58;
            font-weight: 700;
            padding: 0.65rem 1rem;
            border-bottom: 1px solid #dbe5ee;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .mua-user-strip {
            background: #f4f9fd;
            border: 1px solid #cfe2f2;
            border-radius: 10px;
            padding: 0.9rem 1.1rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="mua-shell">
        <!-- Page Header -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 pb-3 border-bottom">
            <div class="mb-2 mb-md-0">
                <h3 class="font-weight-bold mb-1" style="color: #0f3c58;">
                    <i class="fas fa-user-shield text-primary mr-2"></i><asp:Label ID="lblPageTitle" runat="server" Text="Manage User Access" />
                </h3>
                <p class="text-muted mb-0 small"><asp:Label ID="lblPageSubtitle" runat="server" Text="Configure all-users view access for speed buttons." /></p>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <a href="Permission_Management.aspx?tab=roles" class="btn btn-sm btn-outline-primary font-weight-bold" style="border-radius: 8px;">
                    <i class="fas fa-user-tag mr-1"></i> Manage User Roles
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show mb-4 shadow-sm" role="alert">
            <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
            <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </button>
        </asp:Panel>

        <!-- Section 1: Grant View Facility for All Users -->
        <asp:Panel ID="pnlGlobalDefaultsCard" runat="server" CssClass="mua-card mua-card-accent">
            <div class="mua-card-header">
                <h5 class="mua-card-title">
                    <i class="fas fa-globe"></i> Grant View Facility for All Users (Default Speed Access)
                </h5>
                <asp:Button ID="btnSaveGlobalDefaults" runat="server" Text="Save All-Users View Settings"
                    CssClass="btn btn-sm mua-btn-primary" OnClick="btnSaveGlobalDefaults_Click" />
            </div>
            <div class="p-3">
                <p class="text-muted small mb-3">
                    Checked options below are accessible for viewing by <strong>all active users</strong> automatically without needing per-user assignment.
                </p>
                <div class="table-responsive border rounded">
                    <asp:GridView ID="gvGlobalDefaults" runat="server" AutoGenerateColumns="false" CssClass="table mua-table mb-0" GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="ModuleName" HeaderText="System" ItemStyle-Width="250px" ItemStyle-CssClass="font-weight-bold text-dark" />
                            <asp:TemplateField HeaderText="Speed Button / View Option">
                                <ItemTemplate>
                                    <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("DisplayName"))) %></div>
                                    <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("PageUrl"))) %></div>
                                    <asp:HiddenField ID="hdnDefaultPageUrl" runat="server" Value='<%# Eval("PageUrl") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Allow All Users (View)" ItemStyle-Width="190px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkAllowAllUsers" runat="server" Checked='<%# Convert.ToBoolean(Eval("AllowAllUsers")) %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- Section 2: Select a User & Assign System Speed Buttons / Admin Functions -->
        <asp:Panel ID="pnlUserAccessCard" runat="server" CssClass="mua-card">
            <div class="mua-card-header">
                <h5 class="mua-card-title">
                    <i class="fas fa-user-check"></i> Assign Speed Buttons &amp; Admin Functions to a User
                </h5>
            </div>
            <div class="p-4">
                <asp:Panel ID="pnlUserSearch" runat="server" DefaultButton="btnSearchUser" CssClass="row align-items-end mb-3">
                    <div class="col-md-4 mb-2 mb-md-0">
                        <label for="<%= txtUserSearch.ClientID %>" class="font-weight-bold small text-secondary mb-1">Search User (Name, Official No, NIC, Login ID)</label>
                        <asp:TextBox ID="txtUserSearch" runat="server" CssClass="form-control mua-input" autocomplete="off" placeholder="Type name, official no, NIC, login ID..."></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-2 mb-md-0">
                        <asp:Button ID="btnSearchUser" runat="server" Text="Filter Users" CssClass="btn mua-btn-primary w-100" OnClick="btnSearchUser_Click" CausesValidation="false" />
                    </div>
                    <div class="col-md-6">
                        <label for="<%= ddlUsers.ClientID %>" class="font-weight-bold small text-secondary mb-1">Select User</label>
                        <asp:DropDownList ID="ddlUsers" runat="server" CssClass="form-control mua-input" AutoPostBack="true" OnSelectedIndexChanged="ddlUsers_SelectedIndexChanged" />
                    </div>
                </asp:Panel>

                <div id="muaLiveUserResults" class="table-responsive mb-3 d-none"></div>

                <asp:Panel ID="pnlSelectedUserInfo" runat="server" Visible="false" CssClass="mua-user-strip mb-4">
                    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                        <div>
                            <div class="font-weight-bold text-dark" style="font-size: 1rem;">
                                <asp:Label ID="lblSelUserName" runat="server" />
                            </div>
                            <div class="small text-muted">
                                Login ID: <strong><asp:Label ID="lblSelUserLogin" runat="server" /></strong>
                                &nbsp;&middot;&nbsp; NIC: <strong><asp:Label ID="lblSelUserNic" runat="server" /></strong>
                                &nbsp;&middot;&nbsp; Station: <strong><asp:Label ID="lblSelUserStation" runat="server" /></strong>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap" style="gap: 0.5rem;">
                            <asp:Button ID="btnSetDefaultUser" runat="server" Text="Set as Normal User (Default Access Only)"
                                CssClass="btn btn-outline-primary font-weight-bold"
                                OnClientClick="return confirm('Reset this user to a normal user with default view access only? All admin/system roles will be removed.');"
                                OnClick="btnSetDefaultUser_Click" CausesValidation="false" />
                            <asp:Button ID="btnSaveUserAccess" runat="server" Text="Save Selected Access for User"
                                CssClass="btn btn-success font-weight-bold px-4" OnClick="btnSaveUserAccess_Click" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlUserSystems" runat="server" Visible="false">
                    <asp:Repeater ID="rptSystems" runat="server" OnItemDataBound="rptSystems_ItemDataBound">
                        <ItemTemplate>
                            <div class="border rounded mb-3 overflow-hidden">
                                <div class="mua-system-header">
                                    <span><i class="fas fa-layer-group mr-2"></i><%# Server.HtmlEncode(Convert.ToString(Eval("SystemName"))) %></span>
                                    <span class="badge badge-light border text-secondary"><%# Eval("OptionCountLabel") %></span>
                                </div>
                                <div class="table-responsive">
                                    <asp:GridView ID="gvSystemOptions" runat="server" AutoGenerateColumns="false" CssClass="table mua-table mb-0" GridLines="None">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Option / Speed Button / Admin Function">
                                                <ItemTemplate>
                                                    <div class="d-flex align-items-center flex-wrap" style="gap: 0.45rem;">
                                                        <span class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("OptionName"))) %></span>
                                                        <span class='<%# Convert.ToBoolean(Eval("IsAdminFunction")) ? "mua-badge-admin" : "mua-badge-speed" %>'>
                                                            <%# Convert.ToBoolean(Eval("IsAdminFunction")) ? "Admin Function" : "Speed / View" %>
                                                        </span>
                                                    </div>
                                                    <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("PageUrl"))) %></div>
                                                    <asp:HiddenField ID="hdnOptionUrl" runat="server" Value='<%# Eval("PageUrl") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="View / Access" ItemStyle-Width="140px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkAllowAccess" runat="server" Checked='<%# Convert.ToBoolean(Eval("AllowAccess")) %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Actions / Execute" ItemStyle-Width="150px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkAllowActions" runat="server" Checked='<%# Convert.ToBoolean(Eval("AllowActions")) %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <div class="d-flex justify-content-end mt-3">
                        <asp:Button ID="btnSaveUserAccessBottom" runat="server" Text="Save Selected Access for User"
                            CssClass="btn btn-success font-weight-bold px-4" OnClick="btnSaveUserAccess_Click" />
                    </div>
                </asp:Panel>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        (function () {
            var searchInput = document.getElementById('<%= txtUserSearch.ClientID %>');
            var liveBox = document.getElementById('muaLiveUserResults');
            if (!searchInput || !liveBox) return;

            var timer = null;
            var controller = null;

            function renderUsers(items) {
                liveBox.innerHTML = '';
                var activeUsers = (items || []).filter(function (u) {
                    return !u.status || u.status.toLowerCase() === 'active';
                });

                if (activeUsers.length === 0) {
                    liveBox.innerHTML = '<div class="text-muted small py-2">No matching active users found.</div>';
                    liveBox.classList.remove('d-none');
                    return;
                }

                var table = document.createElement('table');
                table.className = 'table table-hover table-bordered table-sm mua-table mb-0';
                table.innerHTML = '<thead><tr><th>Name</th><th>Official No</th><th>Login ID</th><th>NIC</th><th class="text-center" style="width:100px;">Action</th></tr></thead>';
                var tbody = document.createElement('tbody');

                activeUsers.forEach(function (u) {
                    var tr = document.createElement('tr');
                    var officialNo = [u.navyNo, u.slcgNo].filter(Boolean).join(' / ');
                    var vals = [u.name || '', officialNo, u.login || '', u.nic || ''];
                    vals.forEach(function (v) {
                        var td = document.createElement('td');
                        td.textContent = v;
                        tr.appendChild(td);
                    });

                    var tdAct = document.createElement('td');
                    tdAct.className = 'text-center';
                    var a = document.createElement('a');
                    a.className = 'btn btn-sm btn-outline-primary font-weight-bold';
                    a.textContent = 'Select';
                    a.href = 'Manage_User_Access.aspx?mode=user&nic=' + encodeURIComponent(u.nic || '');
                    tdAct.appendChild(a);
                    tr.appendChild(tdAct);
                    tbody.appendChild(tr);
                });

                table.appendChild(tbody);
                liveBox.appendChild(table);
                liveBox.classList.remove('d-none');
            }

            function runSearch() {
                var q = (searchInput.value || '').trim();
                if (!q) {
                    if (controller) controller.abort();
                    liveBox.innerHTML = '';
                    liveBox.classList.add('d-none');
                    return;
                }

                if (controller) controller.abort();
                controller = window.AbortController ? new AbortController() : null;

                fetch('User_Search.ashx?q=' + encodeURIComponent(q), {
                    credentials: 'same-origin',
                    signal: controller ? controller.signal : undefined
                })
                .then(function (r) { return r.ok ? r.json() : null; })
                .then(function (data) {
                    if (data) renderUsers(data.results || []);
                })
                .catch(function () { });
            }

            searchInput.addEventListener('input', function () {
                clearTimeout(timer);
                timer = setTimeout(runSearch, 180);
            });
        })();
    </script>
</asp:Content>
