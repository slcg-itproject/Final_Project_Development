<%@ Page Title="View Training Details - SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_View_Training_Details.aspx.cs" Inherits="CG_Dashboard.SLCG_View_Training_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .vt-card {
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 8px 24px rgba(13, 59, 86, 0.07);
            background: #ffffff;
            overflow: hidden;
        }
        .vt-card-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            color: #ffffff;
            padding: 1.1rem 1.5rem;
        }
        .vt-card .form-control {
            width: 100% !important;
            max-width: 100% !important;
            height: 42px;
            border-radius: 8px;
            border: 1px solid #cbd8e3;
            font-size: 0.92rem;
        }
        .table-clean th {
            font-size: 0.74rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #4f677a;
            background: #f5f8fb;
            border-top: none;
            white-space: nowrap;
        }
        .table-clean td {
            vertical-align: middle;
            font-size: 0.87rem;
        }
        .modal-backdrop-custom {
            position: fixed;
            inset: 0;
            background: rgba(11, 35, 54, 0.58);
            z-index: 1050;
            display: none;
            align-items: center;
            justify-content: center;
            padding: 1rem;
            overflow-y: auto;
        }
        .modal-box-xl {
            width: 100%;
            max-width: 960px;
            background: #ffffff;
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 18px 44px rgba(11, 35, 54, 0.3);
            overflow: hidden;
            max-height: 92vh;
            overflow-y: auto;
        }
        .detail-label {
            font-size: 0.74rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #6c8294;
            font-weight: 700;
            margin-bottom: 0.15rem;
        }
        .detail-value {
            font-size: 0.92rem;
            font-weight: 600;
            color: #142a3a;
            margin-bottom: 0.75rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-user-graduate mr-2 text-info"></i>View Training Details
                </h3>
                <small class="text-muted">Search any person in real time to view their basic details and all followed training courses</small>
            </div>
            <div class="d-flex flex-wrap align-items-center" style="gap: 0.5rem;">
                <a href="SLCG_User_Registration_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard">
                    <i class="fas fa-arrow-left mr-1"></i> Back to User Registration
                </a>
                <a href="Home.aspx" class="btn btn-sm btn-outline-primary font-weight-bold">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-database text-primary mr-1"></i> <asp:Label ID="lblHrmsStatus" runat="server" Text="SLCG_HRMS Connected"></asp:Label>
                </span>
            </div>
        </div>

        <div class="vt-card">
            <div class="vt-card-header d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 font-weight-bold"><i class="fas fa-search mr-2"></i>Search Person (Real-Time)</h5>
                    <small style="color: rgba(255,255,255,0.82);">Type NIC, Official No (SLN), or Name to filter matching personnel.</small>
                </div>
                <span class="badge badge-light text-primary px-3 py-2 font-weight-bold mt-2 mt-sm-0" id="lblVtCount">0 records</span>
            </div>
            <div class="p-4">
                <div class="row mb-3">
                    <div class="col-md-12">
                        <label for="txtVtSearch" class="font-weight-bold small text-dark">NIC / Official No (SLN) / Name</label>
                        <input type="text" id="txtVtSearch" class="form-control" placeholder="Enter NIC, SLN number, initials, first name, or surname..." />
                    </div>
                </div>

                <div class="table-responsive">
                    <table class="table table-hover table-clean mb-0" id="tblVtPersons">
                        <thead>
                            <tr>
                                <th>NIC</th>
                                <th>SLN NO</th>
                                <th>CATEGORY</th>
                                <th>RANK / RATE</th>
                                <th>NAME</th>
                                <th>BASE / SHIP</th>
                                <th class="text-right">TRAINING DETAILS</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr><td colspan="7" class="text-center text-muted py-4">Loading personnel...</td></tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Person Basic Details + Followed Training Modal -->
        <div id="modalPersonTraining" class="modal-backdrop-custom">
            <div class="modal-box-xl">
                <div class="vt-card-header d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold"><i class="fas fa-user-graduate mr-2"></i>Personnel Basic Details &amp; Training History</span>
                    <button type="button" id="btnCloseVtModal" class="btn btn-sm btn-light font-weight-bold">Close</button>
                </div>
                <div class="p-4">
                    <div class="row align-items-center mb-3 pb-3 border-bottom">
                        <div class="col-md-2 text-center mb-3 mb-md-0">
                            <div class="d-inline-flex align-items-center justify-content-center rounded border bg-light shadow-sm overflow-hidden" style="width: 105px; height: 125px;">
                                <img id="vtPhoto" src="" alt="Photo" style="display: none; width: 100%; height: 100%; object-fit: cover;" />
                                <span id="vtNoPhoto" class="text-muted small font-weight-bold">No Photo</span>
                            </div>
                        </div>
                        <div class="col-md-10">
                            <div class="row">
                                <div class="col-md-3"><div class="detail-label">Category</div><div class="detail-value" id="vtCategory">-</div></div>
                                <div class="col-md-3"><div class="detail-label">Rank / Rate</div><div class="detail-value" id="vtRank">-</div></div>
                                <div class="col-md-3"><div class="detail-label">Official No (SLN)</div><div class="detail-value" id="vtSLN">-</div></div>
                                <div class="col-md-3"><div class="detail-label">NIC</div><div class="detail-value" id="vtNIC">-</div></div>

                                <div class="col-md-4"><div class="detail-label">Name with Initials</div><div class="detail-value" id="vtName">-</div></div>
                                <div class="col-md-4"><div class="detail-label">Base / Ship</div><div class="detail-value" id="vtBase">-</div></div>
                                <div class="col-md-4"><div class="detail-label">Contact No</div><div class="detail-value" id="vtContact">-</div></div>

                                <div class="col-md-12"><div class="detail-label">Full Name</div><div class="detail-value mb-0" id="vtFullName">-</div></div>
                            </div>
                        </div>
                    </div>

                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <h6 class="font-weight-bold text-primary mb-0">
                            <i class="fas fa-graduation-cap mr-1"></i> Training Details Followed
                        </h6>
                        <span class="badge badge-info px-3 py-1" id="vtTrainBadge">0 courses</span>
                    </div>

                    <div class="table-responsive border rounded">
                        <table class="table table-sm table-hover table-clean mb-0" id="tblVtHistory">
                            <thead>
                                <tr>
                                    <th>SCOPE</th>
                                    <th>COURSE / TRAINING NAME</th>
                                    <th>TYPE</th>
                                    <th>INSTITUTE</th>
                                    <th>FROM</th>
                                    <th>TO</th>
                                    <th>DURATION</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr><td colspan="7" class="text-center text-muted py-3">No training records found.</td></tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        (function () {
            var txtSearch = document.getElementById('txtVtSearch');
            var tbody = document.querySelector('#tblVtPersons tbody');
            var lblCount = document.getElementById('lblVtCount');
            var modal = document.getElementById('modalPersonTraining');
            var btnClose = document.getElementById('btnCloseVtModal');
            var timer = null;
            var controller = null;

            function esc(s) {
                return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
            }

            function renderPersons(rows) {
                tbody.innerHTML = '';
                if (!rows || rows.length === 0) {
                    if (lblCount) lblCount.textContent = '0 records';
                    tbody.innerHTML = '<tr><td colspan="7" class="text-center text-muted py-4">No matching personnel found.</td></tr>';
                    return;
                }
                if (lblCount) lblCount.textContent = rows.length + (rows.length === 100 ? '+ records (Top 100)' : ' records');
                rows.forEach(function (r) {
                    var tr = document.createElement('tr');
                    tr.innerHTML =
                        '<td>' + esc(r.nic) + '</td>' +
                        '<td>' + esc(r.sln) + '</td>' +
                        '<td>' + esc(r.category) + '</td>' +
                        '<td>' + esc(r.rank) + '</td>' +
                        '<td>' + esc(r.name) + '</td>' +
                        '<td>' + esc(r.baseShip) + '</td>' +
                        '<td class="text-right"><button type="button" class="btn btn-sm btn-outline-primary font-weight-bold js-vt-view" data-nic="' + esc(r.nic) + '">View Training</button></td>';
                    tbody.appendChild(tr);
                });
            }

            function searchNow() {
                if (controller) controller.abort();
                controller = typeof AbortController !== 'undefined' ? new AbortController() : null;
                var q = encodeURIComponent(txtSearch.value.trim());
                fetch('SLCG_View_Training_Details.aspx?ajax=search&q=' + q, controller ? { signal: controller.signal } : {})
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (data && data.ok) renderPersons(data.rows);
                    })
                    .catch(function (err) {
                        if (err && err.name === 'AbortError') return;
                    });
            }

            tbody.addEventListener('click', function (e) {
                var btn = e.target.closest('.js-vt-view');
                if (!btn) return;
                var nic = btn.getAttribute('data-nic') || '';
                fetch('SLCG_View_Training_Details.aspx?ajax=detail&nic=' + encodeURIComponent(nic))
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (!data || !data.ok || !data.person) return;
                        var p = data.person;
                        var courses = data.courses || [];

                        document.getElementById('vtCategory').textContent = p.category || '-';
                        document.getElementById('vtRank').textContent = p.rank || '-';
                        document.getElementById('vtSLN').textContent = p.sln || '-';
                        document.getElementById('vtNIC').textContent = p.nic || '-';
                        document.getElementById('vtName').textContent = p.name || '-';
                        document.getElementById('vtBase').textContent = p.baseShip || '-';
                        document.getElementById('vtContact').textContent = p.contact || '-';
                        document.getElementById('vtFullName').textContent = p.fullName || '-';

                        var img = document.getElementById('vtPhoto');
                        var noImg = document.getElementById('vtNoPhoto');
                        if (p.photoDataUri) {
                            img.src = p.photoDataUri;
                            img.style.display = 'block';
                            noImg.style.display = 'none';
                        } else {
                            img.src = '';
                            img.style.display = 'none';
                            noImg.style.display = 'inline';
                        }

                        var badge = document.getElementById('vtTrainBadge');
                        badge.textContent = courses.length + (courses.length === 1 ? ' course' : ' courses');

                        var hBody = document.querySelector('#tblVtHistory tbody');
                        hBody.innerHTML = '';
                        if (courses.length === 0) {
                            hBody.innerHTML = '<tr><td colspan="7" class="text-center text-muted py-3">No training records found for this person.</td></tr>';
                        } else {
                            courses.forEach(function (c) {
                                var tr = document.createElement('tr');
                                tr.innerHTML =
                                    '<td>' + esc(c.scope) + '</td>' +
                                    '<td><strong>' + esc(c.course) + '</strong></td>' +
                                    '<td>' + esc(c.type) + '</td>' +
                                    '<td>' + esc(c.institute) + '</td>' +
                                    '<td>' + esc(c.from) + '</td>' +
                                    '<td>' + esc(c.to) + '</td>' +
                                    '<td>' + esc(c.duration) + '</td>';
                                hBody.appendChild(tr);
                            });
                        }

                        modal.style.display = 'flex';
                    });
            });

            if (btnClose) btnClose.addEventListener('click', function () { modal.style.display = 'none'; });
            if (modal) modal.addEventListener('click', function (e) { if (e.target === modal) modal.style.display = 'none'; });

            txtSearch.addEventListener('input', function () {
                clearTimeout(timer);
                timer = setTimeout(searchNow, 180);
            });

            searchNow();
        })();
    </script>
</asp:Content>
