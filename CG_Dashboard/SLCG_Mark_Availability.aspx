<%@ Page Title="Active/Inactive User - SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Mark_Availability.aspx.cs" Inherits="CG_Dashboard.SLCG_Mark_Availability" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .avail-card {
            border-radius: 12px;
            border: 1px solid #d9e4eb;
            overflow: hidden;
            background: #ffffff;
        }
        .avail-card-header {
            background: linear-gradient(135deg, #0f5275, #1b78a5);
            color: #ffffff;
            padding: 0.85rem 1.25rem;
        }
        .cat-pill {
            cursor: pointer;
            border-radius: 8px;
            font-weight: 700;
            padding: 0.45rem 1.25rem;
            border: 1px solid #cbd5e1;
            background: #ffffff;
            color: #334155;
            transition: all 0.15s ease;
        }
        .cat-pill.active-officer {
            background: #2563eb;
            border-color: #2563eb;
            color: #ffffff;
            box-shadow: 0 3px 10px rgba(37, 99, 235, 0.25);
        }
        .cat-pill.active-sailor {
            background: #059669;
            border-color: #059669;
            color: #ffffff;
            box-shadow: 0 3px 10px rgba(5, 150, 105, 0.25);
        }
        .avail-input {
            width: 100% !important;
            max-width: none !important;
            height: 44px;
            border-radius: 8px;
            border: 1px solid #cbd5e1;
            font-size: 0.94rem;
        }
        .avail-input:focus {
            border-color: #0f5275;
            box-shadow: 0 0 0 3px rgba(15, 82, 117, 0.12);
        }
        .status-toggle-btn {
            cursor: pointer;
            border-radius: 8px;
            font-weight: 700;
            height: 44px;
            padding: 0 1.25rem;
            border: 2px solid #cbd5e1;
            background: #ffffff;
            color: #334155;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            transition: all 0.15s ease;
        }
        .status-toggle-btn.is-active {
            background: #059669;
            border-color: #059669;
            color: #ffffff;
            box-shadow: 0 3px 10px rgba(5, 150, 105, 0.25);
        }
        .status-toggle-btn.is-inactive {
            background: #dc2626;
            border-color: #dc2626;
            color: #ffffff;
            box-shadow: 0 3px 10px rgba(220, 38, 38, 0.25);
        }
        .search-result-row {
            cursor: pointer;
            transition: background-color 0.12s ease;
        }
        .search-result-row:hover {
            background-color: #f0f9ff !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <!-- HEADER -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-user-check mr-2 text-info"></i>Active/Inactive User
                </h3>
                <small class="text-muted">Search Officer or Sailor in real time and update Active / Inactive status with reason</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="SLCG_User_Registration_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to User Registration
                </a>
                <a href="Home.aspx" class="btn btn-sm btn-outline-secondary font-weight-bold mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-database text-primary mr-1"></i> SLCG_HRMS Connected
                </span>
            </div>
        </div>

        <asp:Literal ID="litStatus" runat="server"></asp:Literal>
        <asp:HiddenField ID="hfSearchCategory" runat="server" Value="OFFICER" />
        <asp:HiddenField ID="hfSelectedNic" runat="server" />
        <asp:HiddenField ID="hfTargetStatus" runat="server" Value="ACTIVE" />
        <asp:Button ID="btnSelectPerson" runat="server" Text="Select" OnClick="btnSelectPerson_Click" Style="display: none;" CausesValidation="false" />

        <!-- REAL-TIME PERSONNEL SEARCH (OFFICER / SAILOR SEPARATELY) -->
        <div class="card shadow-sm avail-card mb-4">
            <div class="avail-card-header d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 font-weight-bold"><i class="fas fa-search mr-2"></i>Real-Time Personnel Search</h5>
                    <small style="opacity: 0.9;">Select Officer or Sailor, then type NIC, SLN No, Name, or Base/Ship to filter live</small>
                </div>
                <span id="lblSearchCount" class="badge badge-light text-primary px-3 py-1 font-weight-bold">Type to search</span>
            </div>
            <div class="card-body bg-light">
                <div class="d-flex align-items-center flex-wrap mb-3" style="gap: 0.65rem;">
                    <span class="font-weight-bold small text-secondary text-uppercase mr-1">Category:</span>
                    <button type="button" id="btnCatOfficer" class="cat-pill active-officer" onclick="setSearchCategory('OFFICER');">
                        <i class="fas fa-user-tie mr-1"></i> Officer
                    </button>
                    <button type="button" id="btnCatSailor" class="cat-pill" onclick="setSearchCategory('SAILOR');">
                        <i class="fas fa-users mr-1"></i> Sailor
                    </button>
                    <div class="flex-grow-1 ml-md-3" style="min-width: 260px;">
                        <asp:TextBox ID="txtSearchPerson" runat="server" CssClass="form-control avail-input" autocomplete="off"
                            placeholder="Type NIC, Official No (SLN), Initials, Surname, or Base/Ship..."></asp:TextBox>
                    </div>
                </div>

                <div class="table-responsive bg-white border rounded" style="max-height: 290px; overflow-y: auto;">
                    <table id="tblLiveSearch" class="table table-sm table-hover mb-0">
                        <thead class="thead-light">
                            <tr>
                                <th>Official No</th>
                                <th>Name</th>
                                <th>Rank / Rate</th>
                                <th>NIC</th>
                                <th>Base / Ship</th>
                                <th>Availability</th>
                                <th class="text-right">Action</th>
                            </tr>
                        </thead>
                        <tbody id="tbodyLiveSearch">
                            <tr>
                                <td colspan="7" class="text-center py-3 text-muted small">
                                    Start typing above to search <strong id="lblCatHint">Officers</strong> in real time...
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- SELECTED PERSON: ACTIVE / INACTIVE WITH REASON -->
        <asp:Panel ID="pnlUpdateAvailability" runat="server" Visible="false">
            <div class="card shadow-sm avail-card mb-4">
                <div class="avail-card-header d-flex justify-content-between align-items-center flex-wrap">
                    <div>
                        <h5 class="mb-0 font-weight-bold">
                            <i class="fas fa-toggle-on mr-2"></i>Update Availability —
                            <asp:Label ID="lblSelHeaderName" runat="server"></asp:Label>
                        </h5>
                        <small style="opacity: 0.9;">
                            NIC: <asp:Label ID="lblSelNic" runat="server"></asp:Label> &bull;
                            Official No: <asp:Label ID="lblSelOfficialNo" runat="server"></asp:Label> &bull;
                            Rank/Rate: <asp:Label ID="lblSelRankRate" runat="server"></asp:Label> &bull;
                            Base/Ship: <asp:Label ID="lblSelBase" runat="server"></asp:Label>
                        </small>
                    </div>
                    <span class="badge badge-light px-3 py-2 font-weight-bold text-dark">
                        Current Status: <asp:Label ID="lblSelCurrentAvail" runat="server"></asp:Label>
                    </span>
                </div>
                <div class="card-body p-4">
                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label class="font-weight-bold small text-uppercase text-secondary d-block mb-2">Availability Status <span class="text-danger">*</span></label>
                            <div class="d-flex" style="gap: 0.75rem;">
                                <button type="button" id="btnStatusActive" class="status-toggle-btn is-active flex-fill" onclick="setTargetStatus('ACTIVE');">
                                    <i class="fas fa-check-circle mr-2"></i> Active
                                </button>
                                <button type="button" id="btnStatusInactive" class="status-toggle-btn flex-fill" onclick="setTargetStatus('INACTIVE');">
                                    <i class="fas fa-times-circle mr-2"></i> Inactive
                                </button>
                            </div>
                        </div>

                        <div class="col-md-4 mb-3">
                            <label for="<%= ddlReason.ClientID %>" class="font-weight-bold small text-uppercase text-secondary d-block mb-2">Reason <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control avail-input">
                                <asp:ListItem Text="Change of Appointment" Value="Change of Appointment"></asp:ListItem>
                                <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-4 mb-3" id="divOtherReason" style="display: none;">
                            <label for="<%= txtOtherReason.ClientID %>" class="font-weight-bold small text-uppercase text-secondary d-block mb-2">Enter Other Reason <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtOtherReason" runat="server" CssClass="form-control avail-input" MaxLength="300" placeholder="Specify reason..."></asp:TextBox>
                        </div>
                    </div>

                    <div class="p-3 rounded border bg-light mt-2">
                        <div class="row align-items-center">
                            <div class="col-md-6 mb-2 mb-md-0">
                                <label for="<%= txtVerifyPassword.ClientID %>" class="font-weight-bold small text-uppercase text-danger d-block mb-1">
                                    <i class="fas fa-lock mr-1"></i> Verify Logged-In User Password Before Saving <span class="text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtVerifyPassword" runat="server" TextMode="Password" CssClass="form-control avail-input" autocomplete="new-password" placeholder="Enter your login password to confirm..."></asp:TextBox>
                            </div>
                            <div class="col-md-6 small text-muted">
                                <i class="fas fa-shield-alt text-primary mr-1"></i> Password verification is required to enforce Active / Inactive status changes.
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card-footer bg-light d-flex justify-content-between align-items-center flex-wrap py-3 px-4">
                    <small class="text-muted"><i class="fas fa-info-circle mr-1 text-primary"></i>Active sets status to <strong>ON STATION</strong>; Inactive sets status to <strong>OUT OF STATION</strong>.</small>
                    <asp:Button ID="btnSaveAvailability" runat="server" Text="Save Availability Status"
                        CssClass="btn btn-primary font-weight-bold px-4 shadow-sm" style="height: 40px; border-radius: 8px;" OnClick="btnSaveAvailability_Click" />
                </div>
            </div>

            <!-- AVAILABILITY CHANGE HISTORY -->
            <div class="card shadow-sm avail-card">
                <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                    <strong><i class="fas fa-history mr-2"></i>Availability Status History</strong>
                    <small><asp:Label ID="lblHistoryCount" runat="server" Text="0 records"></asp:Label></small>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvAvailabilityHistory" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="AvailabilityStatus" HeaderText="Status" ItemStyle-CssClass="font-weight-bold" />
                            <asp:BoundField DataField="Reason" HeaderText="Reason" />
                            <asp:BoundField DataField="MarkedByNIC" HeaderText="Updated By" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="MarkedUtc" HeaderText="Updated On" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-CssClass="text-nowrap small text-muted" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No availability changes logged yet for this person.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        (function () {
            var hfCat = document.getElementById('<%= hfSearchCategory.ClientID %>');
            var hfNic = document.getElementById('<%= hfSelectedNic.ClientID %>');
            var hfStatus = document.getElementById('<%= hfTargetStatus.ClientID %>');
            var btnSel = document.getElementById('<%= btnSelectPerson.ClientID %>');
            var txtSearch = document.getElementById('<%= txtSearchPerson.ClientID %>');
            var tbody = document.getElementById('tbodyLiveSearch');
            var lblCount = document.getElementById('lblSearchCount');
            var btnOff = document.getElementById('btnCatOfficer');
            var btnSail = document.getElementById('btnCatSailor');
            var lblHint = document.getElementById('lblCatHint');

            function esc(s) {
                return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
            }

            function syncCategoryButtons() {
                var cat = (hfCat && hfCat.value) ? hfCat.value : 'OFFICER';
                if (btnOff) btnOff.className = 'cat-pill' + (cat === 'OFFICER' ? ' active-officer' : '');
                if (btnSail) btnSail.className = 'cat-pill' + (cat === 'SAILOR' ? ' active-sailor' : '');
                if (lblHint) lblHint.textContent = cat === 'OFFICER' ? 'Officers' : 'Sailors';
            }

            var timer = null;
            var ctrl = null;

            function runSearch() {
                if (!txtSearch || !tbody) return;
                var q = txtSearch.value.trim();
                var cat = (hfCat && hfCat.value) ? hfCat.value : 'OFFICER';
                if (!q) {
                    if (ctrl) ctrl.abort();
                    if (lblCount) lblCount.textContent = 'Type to search';
                    tbody.innerHTML = '<tr><td colspan="7" class="text-center py-3 text-muted small">Start typing above to search <strong>' + (cat === 'OFFICER' ? 'Officers' : 'Sailors') + '</strong> in real time...</td></tr>';
                    return;
                }

                if (lblCount) lblCount.textContent = 'Searching...';
                if (ctrl) ctrl.abort();
                ctrl = typeof AbortController !== 'undefined' ? new AbortController() : null;

                var url = 'SLCG_Mark_Availability.aspx?ajax=search&cat=' + encodeURIComponent(cat) + '&q=' + encodeURIComponent(q);
                fetch(url, ctrl ? { signal: ctrl.signal } : {})
                    .then(function (r) { return r.json(); })
                    .then(function (res) {
                        if (!res || !res.ok) return;
                        var rows = res.rows || [];
                        if (lblCount) lblCount.textContent = rows.length + ' match(es)';
                        tbody.innerHTML = '';
                        if (rows.length === 0) {
                            tbody.innerHTML = '<tr><td colspan="7" class="text-center py-3 text-muted">No matching ' + (cat === 'OFFICER' ? 'Officers' : 'Sailors') + ' found.</td></tr>';
                            return;
                        }
                        rows.forEach(function (r) {
                            var tr = document.createElement('tr');
                            tr.className = 'search-result-row';
                            tr.innerHTML =
                                '<td class="font-weight-bold text-primary text-nowrap">' + esc(r.OfficialNo) + '</td>' +
                                '<td class="font-weight-bold">' + esc(r.FullName) + '</td>' +
                                '<td>' + esc(r.RankRate) + '</td>' +
                                '<td class="text-nowrap">' + esc(r.NIC) + '</td>' +
                                '<td>' + esc(r.BaseName) + '</td>' +
                                '<td><span class="badge badge-info">' + esc(r.Availability) + '</span></td>' +
                                '<td class="text-right"><button type="button" class="btn btn-sm btn-primary font-weight-bold">Select</button></td>';
                            tr.addEventListener('click', function () {
                                if (hfNic) hfNic.value = r.NIC;
                                if (btnSel) btnSel.click();
                            });
                            tbody.appendChild(tr);
                        });
                    })
                    .catch(function (err) {
                        if (err && err.name === 'AbortError') return;
                    });
            }

            window.setSearchCategory = function (cat) {
                if (hfCat) hfCat.value = cat;
                syncCategoryButtons();
                runSearch();
            };

            if (txtSearch) {
                txtSearch.addEventListener('input', function () {
                    clearTimeout(timer);
                    timer = setTimeout(runSearch, 180);
                });
            }
            syncCategoryButtons();

            // Active / Inactive toggle & Other Reason visibility
            var btnAct = document.getElementById('btnStatusActive');
            var btnInact = document.getElementById('btnStatusInactive');
            var ddlReason = document.getElementById('<%= ddlReason.ClientID %>');
            var divOther = document.getElementById('divOtherReason');

            function syncStatusButtons() {
                var st = (hfStatus && hfStatus.value) ? hfStatus.value : 'ACTIVE';
                if (btnAct) btnAct.className = 'status-toggle-btn flex-fill' + (st === 'ACTIVE' ? ' is-active' : '');
                if (btnInact) btnInact.className = 'status-toggle-btn flex-fill' + (st === 'INACTIVE' ? ' is-inactive' : '');
            }

            window.setTargetStatus = function (st) {
                if (hfStatus) hfStatus.value = st;
                syncStatusButtons();
            };

            function syncOtherReason() {
                if (!ddlReason || !divOther) return;
                divOther.style.display = (ddlReason.value === 'Other') ? 'block' : 'none';
            }

            if (ddlReason) {
                ddlReason.addEventListener('change', syncOtherReason);
                syncOtherReason();
            }
            syncStatusButtons();
        })();
    </script>
</asp:Content>
