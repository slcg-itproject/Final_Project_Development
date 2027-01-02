<%@ Page Title="User Registration Admin (CRUD & User Access)" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Person_Registration_Admin.aspx.cs" Inherits="CG_Dashboard.SLCG_Person_Registration_Admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .admin-card {
            border-radius: 14px;
            border: 1px solid #d9e4eb;
            box-shadow: 0 6px 20px rgba(15, 49, 73, 0.06);
            background: #ffffff;
            overflow: visible;
        }
        .sdd-wrap { position: relative; width: 100%; }
        .sdd-native-hidden { position: absolute !important; width: 1px !important; height: 1px !important; opacity: 0 !important; pointer-events: none !important; }
        .sdd-trigger {
            width: 100%; height: 40px; padding: 0.45rem 2.2rem 0.45rem 0.85rem;
            font-size: 0.9rem; color: #1d3547; background: #ffffff;
            border: 1px solid #cbd8e3; border-radius: 8px; text-align: left; cursor: pointer;
            position: relative; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;
        }
        .sdd-trigger:focus { outline: none; border-color: #145b82; box-shadow: 0 0 0 3px rgba(20, 91, 130, 0.14); }
        .sdd-trigger::after {
            content: "\f078"; font-family: "Font Awesome 5 Free"; font-weight: 900; font-size: 0.75rem;
            color: #4a6375; position: absolute; right: 0.85rem; top: 50%; transform: translateY(-50%); pointer-events: none;
        }
        .sdd-menu {
            position: absolute; top: calc(100% + 4px); left: 0; right: 0; z-index: 1050;
            background: #ffffff; border: 1px solid #c9d8e4; border-radius: 10px;
            box-shadow: 0 12px 28px rgba(13, 59, 86, 0.16); display: none; overflow: hidden;
        }
        .sdd-wrap.open .sdd-menu { display: block; }
        .sdd-search-box { padding: 0.5rem; border-bottom: 1px solid #e6eef4; background: #f8fbfd; }
        .sdd-search-input {
            width: 100%; height: 36px; padding: 0.35rem 0.7rem; font-size: 0.88rem;
            border: 1px solid #cbd8e3; border-radius: 7px; outline: none;
        }
        .sdd-search-input:focus { border-color: #145b82; box-shadow: 0 0 0 2px rgba(20, 91, 130, 0.14); }
        .sdd-list { max-height: 240px; overflow-y: auto; margin: 0; padding: 0.25rem 0; list-style: none; }
        .sdd-item { padding: 0.45rem 0.8rem; font-size: 0.88rem; color: #1e3547; cursor: pointer; }
        .sdd-item:hover, .sdd-item.active { background: #eaf4fb; color: #0b3954; font-weight: 600; }
        .sdd-empty { padding: 0.65rem 0.8rem; font-size: 0.85rem; color: #7a8fa0; text-align: center; }
        .admin-card-title {
            font-size: 1rem;
            font-weight: 700;
            color: #0d3b56;
            padding: 1rem 1.25rem 0.65rem;
            border-bottom: 1px solid #eef3f7;
            display: flex;
            align-items: center;
            gap: 0.5rem;
        }
        .admin-card .form-control {
            width: 100% !important;
            max-width: 100% !important;
            height: 40px;
            border-radius: 8px;
            border: 1px solid #cbd8e3;
            font-size: 0.9rem;
        }
        .admin-label {
            font-weight: 600;
            font-size: 0.85rem;
            color: #1d3547;
            margin-bottom: 0.3rem;
            display: block;
        }
        .required-star {
            color: #dc3545;
        }
        .lookup-scroll {
            max-height: 300px;
            overflow-y: auto;
        }
        .table-clean th {
            font-size: 0.74rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #4f677a;
            background: #f5f8fb;
            border-top: none;
        }
        .table-clean td {
            vertical-align: middle;
            font-size: 0.87rem;
        }
        .pwd-modal-backdrop {
            position: fixed;
            inset: 0;
            background: rgba(11, 35, 54, 0.55);
            z-index: 1050;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 1rem;
        }
        .pwd-modal-box {
            width: 100%;
            max-width: 460px;
            background: #ffffff;
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 18px 42px rgba(11, 35, 54, 0.28);
            overflow: hidden;
        }
        .pwd-modal-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            color: #ffffff;
            padding: 1rem 1.25rem;
            font-weight: 700;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-users-cog mr-2 text-info"></i>User Registration Admin (CRUD &amp; User Access)
                </h3>
                <small class="text-muted">Manage User Access, Officer Ranks, Sailor Rates, Bases/Ships, and Registered Personnel Records</small>
            </div>
            <div class="d-flex flex-wrap align-items-center" style="gap: 0.5rem;">
                <a href="SLCG_User_Registration_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold">
                    <i class="fas fa-th-large mr-1"></i> Registration Hub
                </a>
                <a href="SLCG_Person_Registration.aspx" class="btn btn-sm btn-outline-info font-weight-bold">
                    <i class="fas fa-user-plus mr-1"></i> Register New
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-user-shield text-primary mr-1"></i> System Admin (Full Access)
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert mb-4 shadow-sm" role="alert">
            <asp:Literal ID="litStatus" runat="server"></asp:Literal>
        </asp:Panel>

        <!-- 1. Assign User Access -->
        <div class="admin-card mb-4">
            <div class="admin-card-title">
                <i class="fas fa-user-check text-success"></i> Assign User Registration Access
            </div>
            <div class="p-3 p-md-4">
                <div class="row align-items-end">
                    <div class="col-md-5 mb-3">
                        <label for="<%= ddlAccessUser.ClientID %>" class="admin-label">
                            User <span class="required-star">*</span>
                        </label>
                        <asp:DropDownList ID="ddlAccessUser" runat="server" CssClass="form-control js-searchable-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label for="<%= ddlAccessLevel.ClientID %>" class="admin-label">
                            Permission <span class="required-star">*</span>
                        </label>
                        <asp:DropDownList ID="ddlAccessLevel" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Full Access (All Options + CRUD)" Value="Full Access"></asp:ListItem>
                            <asp:ListItem Text="View Personal Details, ID Card Details &amp; Print ID Only" Value="Print ID"></asp:ListItem>
                            <asp:ListItem Text="View &amp; Add Personal Details Only" Value="Register &amp; Search"></asp:ListItem>
                            <asp:ListItem Text="View &amp; CRUD Personal Details (Add, Edit, Active/Inactive)" Value="Person CRUD"></asp:ListItem>
                            <asp:ListItem Text="View Personal Details &amp; Add Training Details Only" Value="Search &amp; Training"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <asp:Button ID="btnGrantAccess" runat="server" Text="Grant / Update Access"
                            CssClass="btn btn-success font-weight-bold w-100" Style="height: 40px; border-radius: 8px;"
                            OnClick="btnGrantAccess_Click" />
                    </div>
                </div>

                <div class="table-responsive mt-2">
                    <asp:GridView ID="gvUserAccess" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover table-clean mb-0" GridLines="None"
                        OnRowCommand="gvUserAccess_RowCommand" EmptyDataText="No user-specific registration grants added yet. System Admins always have full access.">
                        <Columns>
                            <asp:TemplateField HeaderText="USER">
                                <ItemTemplate>
                                    <div class="font-weight-bold text-dark"><%# Eval("DisplayName") %></div>
                                    <small class="text-muted">NIC: <%# Eval("UserNIC") %></small>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ACCESS LEVEL">
                                <ItemTemplate>
                                    <span class="badge badge-success px-2 py-1"><%# Eval("AccessLevel") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ACTION" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkRemoveAccess" runat="server" CommandName="RemoveAccess"
                                        CommandArgument='<%# Eval("AccessID") %>'
                                        CssClass="btn btn-sm btn-outline-danger font-weight-bold">
                                        Remove
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- 2. Manage Lookups (Ranks, Rates, Bases/Ships) -->
        <div class="row">
            <!-- Officer Ranks -->
            <div class="col-lg-4 mb-4">
                <div class="admin-card h-100">
                    <div class="admin-card-title">
                        <i class="fas fa-star text-primary"></i> Manage Officer Ranks
                    </div>
                    <div class="p-3">
                        <asp:HiddenField ID="hfEditRankCode" runat="server" />
                        <div class="mb-2">
                            <label for="<%= txtRankName.ClientID %>" class="admin-label">
                                Rank Name <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtRankName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Lieutenant"></asp:TextBox>
                        </div>
                        <div class="d-flex mb-3" style="gap: 0.5rem;">
                            <asp:Button ID="btnSaveRank" runat="server" Text="Save Rank" CssClass="btn btn-primary font-weight-bold flex-grow-1" OnClick="btnSaveRank_Click" />
                            <asp:Button ID="btnClearRank" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClearRank_Click" />
                        </div>
                        <div class="lookup-scroll border rounded">
                            <asp:GridView ID="gvRanks" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm table-hover table-clean mb-0" GridLines="None"
                                OnRowCommand="gvRanks_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="Rank_NAME" HeaderText="RANK" />
                                    <asp:TemplateField HeaderText="ACTIONS" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="EditRank" CommandArgument='<%# Eval("Rank_CODE") %>' CssClass="btn btn-xs btn-outline-primary mr-1">Edit</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="DeleteRank" CommandArgument='<%# Eval("Rank_CODE") %>' CssClass="btn btn-xs btn-outline-danger">Del</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Sailor Rates -->
            <div class="col-lg-4 mb-4">
                <div class="admin-card h-100">
                    <div class="admin-card-title">
                        <i class="fas fa-anchor text-info"></i> Manage Sailor Rates
                    </div>
                    <div class="p-3">
                        <asp:HiddenField ID="hfEditRateCode" runat="server" />
                        <div class="mb-2">
                            <label for="<%= txtRateName.ClientID %>" class="admin-label">
                                Rate Name <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtRateName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Leading Rate"></asp:TextBox>
                        </div>
                        <div class="d-flex mb-3" style="gap: 0.5rem;">
                            <asp:Button ID="btnSaveRate" runat="server" Text="Save Rate" CssClass="btn btn-primary font-weight-bold flex-grow-1" OnClick="btnSaveRate_Click" />
                            <asp:Button ID="btnClearRate" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClearRate_Click" />
                        </div>
                        <div class="lookup-scroll border rounded">
                            <asp:GridView ID="gvRates" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm table-hover table-clean mb-0" GridLines="None"
                                OnRowCommand="gvRates_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="Rate_NAME" HeaderText="RATE" />
                                    <asp:TemplateField HeaderText="ACTIONS" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="EditRate" CommandArgument='<%# Eval("Rate_CODE") %>' CssClass="btn btn-xs btn-outline-primary mr-1">Edit</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="DeleteRate" CommandArgument='<%# Eval("Rate_CODE") %>' CssClass="btn btn-xs btn-outline-danger">Del</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Bases / Ships -->
            <div class="col-lg-4 mb-4">
                <div class="admin-card h-100">
                    <div class="admin-card-title">
                        <i class="fas fa-ship text-warning"></i> Manage Bases / Ships
                    </div>
                    <div class="p-3">
                        <asp:HiddenField ID="hfEditBaseCode" runat="server" />
                        <div class="mb-2">
                            <label for="<%= txtBaseName.ClientID %>" class="admin-label">
                                Base / Ship Name <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtBaseName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. SLCG ROHANA"></asp:TextBox>
                        </div>
                        <div class="d-flex mb-3" style="gap: 0.5rem;">
                            <asp:Button ID="btnSaveBase" runat="server" Text="Save Base / Ship" CssClass="btn btn-primary font-weight-bold flex-grow-1" OnClick="btnSaveBase_Click" />
                            <asp:Button ID="btnClearBase" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClearBase_Click" />
                        </div>
                        <div class="lookup-scroll border rounded">
                            <asp:GridView ID="gvBases" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm table-hover table-clean mb-0" GridLines="None"
                                OnRowCommand="gvBases_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="Base_NAME" HeaderText="BASE / SHIP" />
                                    <asp:TemplateField HeaderText="ACTIONS" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="EditBase" CommandArgument='<%# Eval("Base_CODE") %>' CssClass="btn btn-xs btn-outline-primary mr-1">Edit</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="DeleteBase" CommandArgument='<%# Eval("Base_CODE") %>' CssClass="btn btn-xs btn-outline-danger">Del</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- 3. Registered Personnel Records -->
        <div class="admin-card">
            <div class="admin-card-title justify-content-between flex-wrap">
                <span><i class="fas fa-address-book text-primary"></i> Registered Personnel Records (SLCG_HRMS)</span>
            </div>
            <div class="p-3 p-md-4">
                <div class="row align-items-end mb-3">
                    <div class="col-md-6 mb-2 mb-md-0">
                        <label for="<%= txtSearchPerson.ClientID %>" class="admin-label">Search by NIC, Surname, Full Name, or Base/Ship</label>
                        <asp:TextBox ID="txtSearchPerson" runat="server" CssClass="form-control" placeholder="Enter NIC, name, or base/ship..."></asp:TextBox>
                    </div>
                    <div class="col-md-6 d-flex" style="gap: 0.5rem;">
                        <asp:Button ID="btnSearchPerson" runat="server" Text="Search" CssClass="btn btn-primary font-weight-bold px-4" OnClick="btnSearchPerson_Click" />
                        <asp:Button ID="btnResetSearch" runat="server" Text="Show All (Top 25)" CssClass="btn btn-outline-secondary font-weight-bold" CausesValidation="false" OnClick="btnResetSearch_Click" />
                    </div>
                </div>

                <div class="table-responsive">
                    <asp:GridView ID="gvPersonnel" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover table-clean mb-0" GridLines="None"
                        OnRowCommand="gvPersonnel_RowCommand" EmptyDataText="No matching personnel records found.">
                        <Columns>
                            <asp:BoundField DataField="NATIONAL_ID" HeaderText="NIC" />
                            <asp:BoundField DataField="PersonType" HeaderText="CATEGORY" />
                            <asp:BoundField DataField="RANK_RATE" HeaderText="RANK / RATE" />
                            <asp:BoundField DataField="NAME_initial" HeaderText="INITIALS" />
                            <asp:BoundField DataField="FIRST_NAME" HeaderText="FIRST NAME" />
                            <asp:BoundField DataField="NAME_surname" HeaderText="SURNAME" />
                            <asp:BoundField DataField="FULL_NAME" HeaderText="NAME DENOTED BY INITIALS" />
                            <asp:BoundField DataField="BASE" HeaderText="BASE / SHIP" />
                            <asp:TemplateField HeaderText="STATUS">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToString(Eval("RecordStatus")) == "Deactivated" ? "badge badge-secondary" : "badge badge-success" %>'>
                                        <%# Eval("RecordStatus") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ACTION" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="TogglePersonStatus"
                                        CommandArgument='<%# Eval("NATIONAL_ID") + "|" + Eval("RecordStatus") %>'
                                        CssClass='<%# Convert.ToString(Eval("RecordStatus")) == "Deactivated" ? "btn btn-sm btn-outline-success font-weight-bold" : "btn btn-sm btn-outline-danger font-weight-bold" %>'>
                                        <%# Convert.ToString(Eval("RecordStatus")) == "Deactivated" ? "Activate" : "Deactivate" %>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Password Verification Modal for Edit / Delete -->
        <asp:Panel ID="pnlPasswordConfirm" runat="server" Visible="false" CssClass="pwd-modal-backdrop">
            <div class="pwd-modal-box">
                <div class="pwd-modal-header d-flex justify-content-between align-items-center">
                    <span><i class="fas fa-lock mr-2"></i>Verify Logged User Password</span>
                </div>
                <div class="p-4">
                    <asp:HiddenField ID="hfPendingAction" runat="server" />
                    <asp:HiddenField ID="hfPendingId" runat="server" />
                    <asp:HiddenField ID="hfPendingValue" runat="server" />

                    <p class="mb-3 text-dark font-weight-bold">
                        <asp:Label ID="lblConfirmActionSummary" runat="server"></asp:Label>
                    </p>

                    <asp:Panel ID="pnlConfirmError" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 small mb-3">
                        <asp:Label ID="lblConfirmError" runat="server"></asp:Label>
                    </asp:Panel>

                    <div class="mb-3">
                        <label for="<%= txtConfirmPassword.ClientID %>" class="admin-label">
                            Enter Your Login Password <span class="required-star">*</span>
                        </label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="form-control"
                            placeholder="Enter your password to confirm"></asp:TextBox>
                    </div>

                    <div class="d-flex justify-content-end" style="gap: 0.6rem;">
                        <asp:Button ID="btnCancelPassword" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary font-weight-bold"
                            CausesValidation="false" OnClick="btnCancelPassword_Click" />
                        <asp:Button ID="btnConfirmPassword" runat="server" Text="Verify &amp; Execute" CssClass="btn btn-danger font-weight-bold px-4"
                            OnClick="btnConfirmPassword_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        (function () {
            function initSearchableSelect(sel) {
                if (!sel || sel.dataset.sddInit === '1') return;
                sel.dataset.sddInit = '1';

                var wrap = document.createElement('div');
                wrap.className = 'sdd-wrap';
                sel.parentNode.insertBefore(wrap, sel);
                wrap.appendChild(sel);
                sel.classList.add('sdd-native-hidden');

                var trigger = document.createElement('button');
                trigger.type = 'button';
                trigger.className = 'sdd-trigger';
                wrap.appendChild(trigger);

                var menu = document.createElement('div');
                menu.className = 'sdd-menu';
                menu.innerHTML = '<div class="sdd-search-box"><input type="text" class="sdd-search-input" placeholder="Type name, NIC, or login ID to filter..." autocomplete="off" /></div><ul class="sdd-list"></ul>';
                wrap.appendChild(menu);

                var searchInput = menu.querySelector('.sdd-search-input');
                var listEl = menu.querySelector('.sdd-list');

                function syncTrigger() {
                    var opt = sel.options[sel.selectedIndex];
                    trigger.textContent = opt ? opt.text : '-- Select Active User --';
                }

                function buildItems(filterText) {
                    var q = (filterText || '').trim().toUpperCase();
                    listEl.innerHTML = '';
                    var count = 0;
                    for (var i = 0; i < sel.options.length; i++) {
                        var opt = sel.options[i];
                        var txt = opt.text || '';
                        if (q && i > 0 && txt.toUpperCase().indexOf(q) === -1) continue;
                        if (q && i === 0) continue;
                        var li = document.createElement('li');
                        li.className = 'sdd-item' + (i === sel.selectedIndex ? ' active' : '');
                        li.textContent = txt;
                        li.dataset.idx = String(i);
                        li.addEventListener('click', function () {
                            sel.selectedIndex = parseInt(this.dataset.idx, 10);
                            syncTrigger();
                            wrap.classList.remove('open');
                        });
                        listEl.appendChild(li);
                        count++;
                    }
                    if (count === 0) {
                        var empty = document.createElement('li');
                        empty.className = 'sdd-empty';
                        empty.textContent = 'No matching users found';
                        listEl.appendChild(empty);
                    }
                }

                trigger.addEventListener('click', function (e) {
                    e.stopPropagation();
                    var wasOpen = wrap.classList.contains('open');
                    document.querySelectorAll('.sdd-wrap.open').forEach(function (w) { w.classList.remove('open'); });
                    if (!wasOpen) {
                        wrap.classList.add('open');
                        searchInput.value = '';
                        buildItems('');
                        setTimeout(function () { searchInput.focus(); }, 10);
                    }
                });

                searchInput.addEventListener('input', function () {
                    buildItems(searchInput.value);
                });

                menu.addEventListener('click', function (e) { e.stopPropagation(); });
                syncTrigger();
            }

            document.addEventListener('click', function () {
                document.querySelectorAll('.sdd-wrap.open').forEach(function (w) { w.classList.remove('open'); });
            });

            document.querySelectorAll('select.js-searchable-select').forEach(initSearchableSelect);
        })();
    </script>
</asp:Content>
