<%@ Page Title="Training Details - SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Training_Details.aspx.cs" Inherits="CG_Dashboard.SLCG_Training_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .speed-pill-bar {
            display: flex;
            flex-wrap: wrap;
            gap: 0.75rem;
            margin-bottom: 1.25rem;
        }
        .speed-pill-btn {
            border-radius: 10px;
            padding: 0.65rem 1.25rem;
            font-weight: 700;
            font-size: 0.92rem;
            box-shadow: 0 4px 12px rgba(13, 59, 86, 0.08);
        }
        .train-card {
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 8px 24px rgba(13, 59, 86, 0.07);
            background: #ffffff;
            overflow: hidden;
        }
        .train-card-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            color: #ffffff;
            padding: 1.1rem 1.5rem;
        }
        .train-card .form-control {
            width: 100% !important;
            max-width: 100% !important;
            height: 42px;
            border-radius: 8px;
            border: 1px solid #cbd8e3;
            font-size: 0.9rem;
        }
        .train-label {
            font-weight: 600;
            font-size: 0.84rem;
            color: #1d3547;
            margin-bottom: 0.3rem;
            display: block;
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
            font-size: 0.86rem;
        }
        .person-pick-list {
            max-height: 200px;
            overflow-y: auto;
            border: 1px solid #d6e2ec;
            border-radius: 8px;
        }
        .lookup-scroll {
            max-height: 300px;
            overflow-y: auto;
        }
        .scope-box {
            background: #f4f8fb;
            border: 1px solid #d6e2ec;
            border-radius: 8px;
            padding: 0.35rem 0.65rem;
            min-height: 42px;
            display: flex;
            align-items: center;
        }
        .scope-box table { width: 100%; margin: 0; }
        .scope-box td { width: 50%; }
        .scope-box label { margin: 0 0 0 0.4rem; font-weight: 600; cursor: pointer; }
        .sdd-wrap { position: relative; width: 100%; }
        .sdd-trigger {
            width: 100%; height: 42px; padding: 0.45rem 2rem 0.45rem 0.75rem;
            font-size: 0.9rem; color: #182b3a; background-color: #fbfdff;
            border: 1px solid #cbd8e3; border-radius: 8px; text-align: left;
            cursor: pointer; position: relative; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;
        }
        .sdd-trigger::after {
            content: "\f078"; font-family: "Font Awesome 5 Free"; font-weight: 900;
            font-size: 0.72rem; color: #4a6375; position: absolute; right: 0.75rem; top: 50%; transform: translateY(-50%);
        }
        .sdd-menu {
            position: absolute; top: calc(100% + 4px); left: 0; right: 0; z-index: 1040;
            background: #fff; border: 1px solid #c9d8e4; border-radius: 10px;
            box-shadow: 0 12px 28px rgba(13, 59, 86, 0.16); display: none; overflow: hidden;
        }
        .sdd-wrap.open .sdd-menu { display: block; }
        .sdd-search-box { padding: 0.45rem; border-bottom: 1px solid #e6eef4; background: #f8fbfd; }
        .sdd-search-input { width: 100%; height: 34px; padding: 0.3rem 0.65rem; font-size: 0.86rem; border: 1px solid #cbd8e3; border-radius: 6px; outline: none; }
        .sdd-list { max-height: 210px; overflow-y: auto; margin: 0; padding: 0.25rem 0; list-style: none; }
        .sdd-item { padding: 0.45rem 0.8rem; font-size: 0.88rem; cursor: pointer; }
        .sdd-item:hover { background-color: #e8f3fa; }
        .sdd-item.selected { background-color: #145b82; color: #fff; font-weight: 600; }
        .pwd-modal-backdrop {
            position: fixed; inset: 0; background: rgba(11, 35, 54, 0.55); z-index: 1050;
            display: flex; align-items: center; justify-content: center; padding: 1rem;
        }
        .pwd-modal-box {
            width: 100%; max-width: 460px; background: #fff; border-radius: 14px;
            border: 1px solid #d6e2ec; box-shadow: 0 18px 42px rgba(11, 35, 54, 0.28); overflow: hidden;
        }
        .pwd-modal-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%); color: #fff;
            padding: 1rem 1.25rem; font-weight: 700;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-graduation-cap mr-2 text-info"></i>Update Training Details
                </h3>
                <small class="text-muted">Add personnel training records, search courses, and manage course categories (SLCG_HRMS)</small>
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

        <!-- Speed Buttons -->
        <div class="speed-pill-bar">
            <asp:Button ID="btnViewAdd" runat="server" Text="Add Training Details" CssClass="btn btn-primary speed-pill-btn" CausesValidation="false" OnClick="btnViewAdd_Click" />
            <asp:Button ID="btnViewSearch" runat="server" Text="Search &amp; View Training" CssClass="btn btn-outline-primary speed-pill-btn" CausesValidation="false" OnClick="btnViewSearch_Click" />
            <asp:Button ID="btnViewCrud" runat="server" Text="Manage Courses &amp; Types (CRUD)" CssClass="btn btn-outline-dark speed-pill-btn" CausesValidation="false" OnClick="btnViewCrud_Click" />
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert mb-4 shadow-sm" role="alert">
            <asp:Literal ID="litStatus" runat="server"></asp:Literal>
        </asp:Panel>

        <!-- 1. Add Training Details -->
        <asp:Panel ID="pnlAddTraining" runat="server" Visible="true" CssClass="train-card mb-4">
            <div class="train-card-header">
                <h5 class="mb-0 font-weight-bold"><i class="fas fa-plus-circle mr-2"></i>Add Training Details</h5>
            </div>
            <div class="p-4">
                <!-- Select Person -->
                <div class="border rounded p-3 bg-light mb-4">
                    <label class="train-label text-primary"><i class="fas fa-user-check mr-1"></i> 1. Select Person (Real-Time Search) *</label>
                    <input type="text" id="txtPickPerson" class="form-control mb-2" placeholder="Type NIC, SLN number, initials, or surname to select person..." />

                    <div class="person-pick-list bg-white mb-2">
                        <table class="table table-sm table-hover mb-0" id="tblPickPerson">
                            <thead class="thead-light">
                                <tr>
                                    <th>NIC</th>
                                    <th>SLN NO</th>
                                    <th>RANK / RATE</th>
                                    <th>NAME</th>
                                    <th>BASE / SHIP</th>
                                    <th class="text-right">SELECT</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr><td colspan="6" class="text-center text-muted py-2">Type above to find a person...</td></tr>
                            </tbody>
                        </table>
                    </div>

                    <asp:HiddenField ID="hfSelSln" runat="server" />
                    <asp:HiddenField ID="hfSelRank" runat="server" />
                    <asp:HiddenField ID="hfSelInitials" runat="server" />
                    <asp:HiddenField ID="hfSelSurname" runat="server" />
                    <asp:HiddenField ID="hfSelBase" runat="server" />

                    <div id="divSelectedPersonBanner" class="alert alert-info py-2 px-3 mb-0 small" style="display: none;">
                        <strong>Selected Person:</strong> <span id="lblSelectedPersonText">-</span>
                    </div>
                </div>

                <!-- Training Fields -->
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="train-label">Foreign or Local *</label>
                        <div class="scope-box">
                            <asp:RadioButtonList ID="rblScope" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table">
                                <asp:ListItem Text="Local" Value="LOCAL" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Foreign" Value="FOREIGN"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div class="col-md-5 mb-3">
                        <div class="d-flex justify-content-between align-items-center">
                            <label for="<%= ddlCourseName.ClientID %>" class="train-label">Course / Training Name *</label>
                            <asp:LinkButton ID="lnkQuickCrudCourse" runat="server" CssClass="small font-weight-bold text-primary" CausesValidation="false" OnClick="btnViewCrud_Click">
                                + Manage Courses
                            </asp:LinkButton>
                        </div>
                        <asp:DropDownList ID="ddlCourseName" runat="server" CssClass="form-control js-searchable-select"></asp:DropDownList>
                    </div>

                    <div class="col-md-4 mb-3">
                        <div class="d-flex justify-content-between align-items-center">
                            <label for="<%= ddlTrainingType.ClientID %>" class="train-label">Type of Training *</label>
                            <asp:LinkButton ID="lnkQuickCrudType" runat="server" CssClass="small font-weight-bold text-primary" CausesValidation="false" OnClick="btnViewCrud_Click">
                                + Manage Types
                            </asp:LinkButton>
                        </div>
                        <asp:DropDownList ID="ddlTrainingType" runat="server" CssClass="form-control js-searchable-select"></asp:DropDownList>
                    </div>
                </div>

                <div class="row align-items-end">
                    <div class="col-md-4 mb-3 mb-md-0">
                        <label for="<%= txtInstitute.ClientID %>" class="train-label">Institute *</label>
                        <asp:TextBox ID="txtInstitute" runat="server" CssClass="form-control text-uppercase" MaxLength="200" placeholder="e.g. SLNS NIPUNA / ICGA"></asp:TextBox>
                    </div>
                    <div class="col-md-3 mb-3 mb-md-0">
                        <label for="<%= txtFromDate.ClientID %>" class="train-label">Duration From *</label>
                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-3 mb-3 mb-md-0">
                        <label for="<%= txtToDate.ClientID %>" class="train-label">Duration To *</label>
                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <label for="<%= txtDuration.ClientID %>" class="train-label">Duration *</label>
                        <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control text-uppercase" MaxLength="50" placeholder="e.g. 14 DAYS"></asp:TextBox>
                    </div>
                </div>

                <div class="d-flex justify-content-end mt-4">
                    <asp:Button ID="btnSaveTraining" runat="server" Text="Save Training Details" CssClass="btn btn-primary font-weight-bold px-5" OnClick="btnSaveTraining_Click" />
                </div>
            </div>
        </asp:Panel>

        <!-- 2. Search & View Training Records -->
        <asp:Panel ID="pnlSearchTraining" runat="server" Visible="false" CssClass="train-card mb-4">
            <div class="train-card-header d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 font-weight-bold"><i class="fas fa-search mr-2"></i>Training &amp; Course Records (Real-Time)</h5>
                    <small style="color: rgba(255,255,255,0.82);">Filter by SLN number, name, course, institute, scope, or Base / Ship.</small>
                </div>
                <span class="badge badge-light text-primary px-3 py-2 font-weight-bold mt-2 mt-sm-0" id="lblTrainCount">0 records</span>
            </div>

            <div class="p-4">
                <div class="row align-items-end mb-3">
                    <div class="col-md-6 mb-2 mb-md-0">
                        <label for="txtTrainSearch" class="train-label">SLN Number / Name / Course / Institute</label>
                        <input type="text" id="txtTrainSearch" class="form-control" placeholder="Type SLN number, surname, course name, or institute..." />
                    </div>
                    <div class="col-md-3 mb-2 mb-md-0">
                        <label for="<%= ddlFilterType.ClientID %>" class="train-label">Type / Scope</label>
                        <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <label for="<%= ddlFilterBase.ClientID %>" class="train-label">Base / Ship</label>
                        <asp:DropDownList ID="ddlFilterBase" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                </div>

                <div class="table-responsive">
                    <table class="table table-hover table-clean mb-0" id="tblTraining">
                        <thead>
                            <tr>
                                <th>SLN NO</th>
                                <th>RANK / RATE</th>
                                <th>NAME</th>
                                <th>BASE / SHIP</th>
                                <th>SCOPE</th>
                                <th>COURSE NAME</th>
                                <th>TYPE</th>
                                <th>INSTITUTE</th>
                                <th>FROM</th>
                                <th>TO</th>
                                <th>DURATION</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr><td colspan="11" class="text-center text-muted py-4">Loading training records...</td></tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </asp:Panel>

        <!-- 3. Manage Courses & Training Types (CRUD) -->
        <asp:Panel ID="pnlCrudCategories" runat="server" Visible="false">
            <div class="row">
                <!-- CRUD Courses -->
                <div class="col-lg-7 mb-4">
                    <div class="train-card h-100">
                        <div class="train-card-header">
                            <h5 class="mb-0 font-weight-bold"><i class="fas fa-book mr-2"></i>Manage Course / Training Names (CRUD)</h5>
                        </div>
                        <div class="p-4">
                            <asp:HiddenField ID="hfEditCourseId" runat="server" />
                            <div class="row align-items-end mb-3">
                                <div class="col-md-7 mb-2 mb-md-0">
                                    <label for="<%= txtCrudCourseName.ClientID %>" class="train-label">Course / Training Name *</label>
                                    <asp:TextBox ID="txtCrudCourseName" runat="server" CssClass="form-control text-uppercase" MaxLength="200" placeholder="Enter course name"></asp:TextBox>
                                </div>
                                <div class="col-md-5 mb-2 mb-md-0">
                                    <label for="<%= ddlCrudCourseScope.ClientID %>" class="train-label">Default Scope</label>
                                    <asp:DropDownList ID="ddlCrudCourseScope" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Local" Value="Local"></asp:ListItem>
                                        <asp:ListItem Text="Foreign" Value="Foreign"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="d-flex mb-3" style="gap: 0.5rem;">
                                <asp:Button ID="btnSaveCourse" runat="server" Text="Save Course" CssClass="btn btn-primary font-weight-bold px-4" CausesValidation="false" OnClick="btnSaveCourse_Click" />
                                <asp:Button ID="btnClearCourse" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClearCourse_Click" />
                            </div>
                            <div class="lookup-scroll border rounded">
                                <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="false"
                                    CssClass="table table-sm table-hover table-clean mb-0" GridLines="None"
                                    OnRowCommand="gvCourses_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="Course_NAME" HeaderText="COURSE NAME" />
                                        <asp:BoundField DataField="Course_Type" HeaderText="SCOPE" />
                                        <asp:TemplateField HeaderText="ACTIONS" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" CommandName="EditCourse" CommandArgument='<%# Eval("Course_ID") %>' CssClass="btn btn-xs btn-outline-primary mr-1">Edit</asp:LinkButton>
                                                <asp:LinkButton runat="server" CommandName="DeleteCourse" CommandArgument='<%# Eval("Course_ID") %>' CssClass="btn btn-xs btn-outline-danger">Del</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- CRUD Training Types -->
                <div class="col-lg-5 mb-4">
                    <div class="train-card h-100">
                        <div class="train-card-header">
                            <h5 class="mb-0 font-weight-bold"><i class="fas fa-tags mr-2"></i>Manage Types of Training (CRUD)</h5>
                        </div>
                        <div class="p-4">
                            <asp:HiddenField ID="hfEditTypeId" runat="server" />
                            <div class="mb-3">
                                <label for="<%= txtCrudTypeName.ClientID %>" class="train-label">Type of Training *</label>
                                <asp:TextBox ID="txtCrudTypeName" runat="server" CssClass="form-control text-uppercase" MaxLength="100" placeholder="e.g. TECHNICAL"></asp:TextBox>
                            </div>
                            <div class="d-flex mb-3" style="gap: 0.5rem;">
                                <asp:Button ID="btnSaveType" runat="server" Text="Save Type" CssClass="btn btn-primary font-weight-bold px-4" CausesValidation="false" OnClick="btnSaveType_Click" />
                                <asp:Button ID="btnClearType" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClearType_Click" />
                            </div>
                            <div class="lookup-scroll border rounded">
                                <asp:GridView ID="gvTypes" runat="server" AutoGenerateColumns="false"
                                    CssClass="table table-sm table-hover table-clean mb-0" GridLines="None"
                                    OnRowCommand="gvTypes_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="TypeName" HeaderText="TYPE OF TRAINING" />
                                        <asp:TemplateField HeaderText="ACTIONS" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" CommandName="EditType" CommandArgument='<%# Eval("TypeID") %>' CssClass="btn btn-xs btn-outline-primary mr-1">Edit</asp:LinkButton>
                                                <asp:LinkButton runat="server" CommandName="DeleteType" CommandArgument='<%# Eval("TypeID") %>' CssClass="btn btn-xs btn-outline-danger">Del</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Password Verification Modal for Edit / Delete -->
        <asp:Panel ID="pnlPasswordConfirm" runat="server" Visible="false" CssClass="pwd-modal-backdrop">
            <div class="pwd-modal-box">
                <div class="pwd-modal-header">
                    <i class="fas fa-lock mr-2"></i>Verify Logged User Password
                </div>
                <div class="p-4">
                    <asp:HiddenField ID="hfPendingAction" runat="server" />
                    <asp:HiddenField ID="hfPendingId" runat="server" />
                    <asp:HiddenField ID="hfPendingValue" runat="server" />
                    <asp:HiddenField ID="hfPendingExtra" runat="server" />

                    <p class="mb-3 text-dark font-weight-bold">
                        <asp:Label ID="lblConfirmActionSummary" runat="server"></asp:Label>
                    </p>

                    <asp:Panel ID="pnlConfirmError" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 small mb-3">
                        <asp:Label ID="lblConfirmError" runat="server"></asp:Label>
                    </asp:Panel>

                    <div class="mb-3">
                        <label for="<%= txtConfirmPassword.ClientID %>" class="train-label">Enter Your Login Password *</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter your password to confirm"></asp:TextBox>
                    </div>

                    <div class="d-flex justify-content-end" style="gap: 0.6rem;">
                        <asp:Button ID="btnCancelPassword" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary font-weight-bold" CausesValidation="false" OnClick="btnCancelPassword_Click" />
                        <asp:Button ID="btnConfirmPassword" runat="server" Text="Verify &amp; Execute" CssClass="btn btn-danger font-weight-bold px-4" CausesValidation="false" OnClick="btnConfirmPassword_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script>
        (function () {
            function esc(s) {
                return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
            }

            // Searchable dropdowns for Course Name & Type of Training
            function initSearchableSelect(selectEl) {
                if (!selectEl || selectEl.dataset.sddInit === '1') return;
                selectEl.dataset.sddInit = '1';
                var wrap = document.createElement('div');
                wrap.className = 'sdd-wrap';
                var trigger = document.createElement('button');
                trigger.type = 'button';
                trigger.className = 'sdd-trigger';
                var menu = document.createElement('div');
                menu.className = 'sdd-menu';
                var searchBox = document.createElement('div');
                searchBox.className = 'sdd-search-box';
                var searchInput = document.createElement('input');
                searchInput.type = 'text';
                searchInput.className = 'sdd-search-input';
                searchInput.placeholder = 'Type to filter...';
                var list = document.createElement('ul');
                list.className = 'sdd-list';
                searchBox.appendChild(searchInput);
                menu.appendChild(searchBox);
                menu.appendChild(list);
                selectEl.style.display = 'none';
                selectEl.parentNode.insertBefore(wrap, selectEl.nextSibling);
                wrap.appendChild(trigger);
                wrap.appendChild(menu);

                function updateTrigger() {
                    var opt = selectEl.options[selectEl.selectedIndex];
                    trigger.textContent = opt ? opt.text : '-- Select --';
                }
                function renderList(filter) {
                    var q = (filter || '').trim().toLowerCase();
                    list.innerHTML = '';
                    for (var i = 0; i < selectEl.options.length; i++) {
                        (function (idx) {
                            var opt = selectEl.options[idx];
                            if (q && opt.text.toLowerCase().indexOf(q) === -1) return;
                            var li = document.createElement('li');
                            li.className = 'sdd-item' + (idx === selectEl.selectedIndex ? ' selected' : '');
                            li.textContent = opt.text;
                            li.addEventListener('mousedown', function (e) {
                                e.preventDefault();
                                selectEl.selectedIndex = idx;
                                updateTrigger();
                                wrap.classList.remove('open');
                            });
                            list.appendChild(li);
                        })(i);
                    }
                }
                trigger.addEventListener('click', function () {
                    var willOpen = !wrap.classList.contains('open');
                    document.querySelectorAll('.sdd-wrap.open').forEach(function (w) { w.classList.remove('open'); });
                    if (willOpen) {
                        wrap.classList.add('open');
                        searchInput.value = '';
                        renderList('');
                        setTimeout(function () { searchInput.focus(); }, 10);
                    }
                });
                searchInput.addEventListener('input', function () { renderList(searchInput.value); });
                document.addEventListener('click', function (e) { if (!wrap.contains(e.target)) wrap.classList.remove('open'); });
                updateTrigger();
            }
            document.querySelectorAll('.js-searchable-select').forEach(initSearchableSelect);

            // Person picker in Add Training
            var txtPickPerson = document.getElementById('txtPickPerson');
            var tblPickBody = document.querySelector('#tblPickPerson tbody');
            var hfSln = document.getElementById('<%= hfSelSln.ClientID %>');
            var hfRank = document.getElementById('<%= hfSelRank.ClientID %>');
            var hfInit = document.getElementById('<%= hfSelInitials.ClientID %>');
            var hfSur = document.getElementById('<%= hfSelSurname.ClientID %>');
            var hfBase = document.getElementById('<%= hfSelBase.ClientID %>');
            var banner = document.getElementById('divSelectedPersonBanner');
            var bannerTxt = document.getElementById('lblSelectedPersonText');

            if (hfSln && hfSln.value && banner && bannerTxt) {
                bannerTxt.textContent = hfRank.value + ' ' + hfInit.value + ' ' + hfSur.value + ' (SLN: ' + hfSln.value + ', Base: ' + hfBase.value + ')';
                banner.style.display = 'block';
            }

            if (txtPickPerson && tblPickBody) {
                var pTimer = null;
                function searchPersons() {
                    var q = encodeURIComponent(txtPickPerson.value.trim());
                    fetch('SLCG_Training_Details.aspx?ajax=pickperson&q=' + q)
                        .then(function (r) { return r.json(); })
                        .then(function (data) {
                            if (!data || !data.ok) return;
                            var rows = data.rows || [];
                            tblPickBody.innerHTML = '';
                            if (rows.length === 0) {
                                tblPickBody.innerHTML = '<tr><td colspan="6" class="text-center text-muted py-2">No matching personnel found.</td></tr>';
                                return;
                            }
                            rows.forEach(function (r) {
                                var tr = document.createElement('tr');
                                tr.innerHTML =
                                    '<td>' + esc(r.nic) + '</td>' +
                                    '<td>' + esc(r.sln) + '</td>' +
                                    '<td>' + esc(r.rank) + '</td>' +
                                    '<td>' + esc((r.initials + ' ' + r.surname).trim()) + '</td>' +
                                    '<td>' + esc(r.baseShip) + '</td>' +
                                    '<td class="text-right"><button type="button" class="btn btn-xs btn-primary font-weight-bold js-pick-p">Select</button></td>';
                                tr.querySelector('.js-pick-p').addEventListener('click', function () {
                                    hfSln.value = r.sln || r.nic;
                                    hfRank.value = r.rank || '';
                                    hfInit.value = r.initials || '';
                                    hfSur.value = r.surname || '';
                                    hfBase.value = r.baseShip || '';
                                    if (banner && bannerTxt) {
                                        bannerTxt.textContent = r.rank + ' ' + r.initials + ' ' + r.surname + ' (SLN: ' + (r.sln || r.nic) + ', Base: ' + r.baseShip + ')';
                                        banner.style.display = 'block';
                                    }
                                });
                                tblPickBody.appendChild(tr);
                            });
                        });
                }
                txtPickPerson.addEventListener('input', function () {
                    clearTimeout(pTimer);
                    pTimer = setTimeout(searchPersons, 180);
                });
                searchPersons();
            }

            // Auto-calculate duration text from From/To dates
            var txtFrom = document.getElementById('<%= txtFromDate.ClientID %>');
            var txtTo = document.getElementById('<%= txtToDate.ClientID %>');
            var txtDur = document.getElementById('<%= txtDuration.ClientID %>');
            function calcDuration() {
                if (!txtFrom || !txtTo || !txtDur || !txtFrom.value || !txtTo.value) return;
                var d1 = new Date(txtFrom.value);
                var d2 = new Date(txtTo.value);
                var diff = Math.round((d2 - d1) / (1000 * 60 * 60 * 24)) + 1;
                if (diff > 0) {
                    txtDur.value = diff + (diff === 1 ? ' DAY' : ' DAYS');
                }
            }
            if (txtFrom) txtFrom.addEventListener('change', calcDuration);
            if (txtTo) txtTo.addEventListener('change', calcDuration);

            // Real-time search in Search & View Training panel
            var txtTrainSearch = document.getElementById('txtTrainSearch');
            var ddlFilterType = document.getElementById('<%= ddlFilterType.ClientID %>');
            var ddlFilterBase = document.getElementById('<%= ddlFilterBase.ClientID %>');
            var tbodyTrain = document.querySelector('#tblTraining tbody');
            var lblTrainCount = document.getElementById('lblTrainCount');
            if (txtTrainSearch && tbodyTrain) {
                var tTimer = null;
                function searchTraining() {
                    var q = encodeURIComponent(txtTrainSearch.value.trim());
                    var t = encodeURIComponent(ddlFilterType ? ddlFilterType.value : '');
                    var b = encodeURIComponent(ddlFilterBase ? ddlFilterBase.value : '');
                    fetch('SLCG_Training_Details.aspx?ajax=search&q=' + q + '&type=' + t + '&base=' + b)
                        .then(function (r) { return r.json(); })
                        .then(function (data) {
                            if (!data || !data.ok) return;
                            var rows = data.rows || [];
                            if (lblTrainCount) lblTrainCount.textContent = rows.length + (rows.length === 100 ? '+ records (Top 100)' : ' records');
                            tbodyTrain.innerHTML = '';
                            if (rows.length === 0) {
                                tbodyTrain.innerHTML = '<tr><td colspan="11" class="text-center text-muted py-4">No matching training records found.</td></tr>';
                                return;
                            }
                            rows.forEach(function (r) {
                                var tr = document.createElement('tr');
                                tr.innerHTML =
                                    '<td>' + esc(r.sln) + '</td>' +
                                    '<td>' + esc(r.rank) + '</td>' +
                                    '<td>' + esc(r.name) + '</td>' +
                                    '<td>' + esc(r.baseShip) + '</td>' +
                                    '<td>' + esc(r.scope) + '</td>' +
                                    '<td><strong>' + esc(r.course) + '</strong></td>' +
                                    '<td>' + esc(r.courseType) + '</td>' +
                                    '<td>' + esc(r.institute) + '</td>' +
                                    '<td>' + esc(r.from) + '</td>' +
                                    '<td>' + esc(r.to) + '</td>' +
                                    '<td>' + esc(r.duration) + '</td>';
                                tbodyTrain.appendChild(tr);
                            });
                        });
                }
                txtTrainSearch.addEventListener('input', function () { clearTimeout(tTimer); tTimer = setTimeout(searchTraining, 180); });
                if (ddlFilterType) ddlFilterType.addEventListener('change', searchTraining);
                if (ddlFilterBase) ddlFilterBase.addEventListener('change', searchTraining);
                searchTraining();
            }
        })();
    </script>
</asp:Content>
