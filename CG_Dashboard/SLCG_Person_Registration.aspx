<%@ Page Title="Register New Personnel - SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Person_Registration.aspx.cs" Inherits="CG_Dashboard.SLCG_Person_Registration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .reg-wrapper {
            max-width: 1020px;
            margin: 0 auto;
        }
        .reg-card {
            border-radius: 16px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 12px 30px rgba(13, 59, 86, 0.08);
            overflow: hidden;
            background: #ffffff;
        }
        .reg-card-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            color: #ffffff;
            padding: 1.35rem 1.75rem;
        }
        .reg-section-title {
            font-size: 0.78rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.08em;
            color: #145b82;
            border-bottom: 1px solid #e6eef4;
            padding-bottom: 0.45rem;
            margin-bottom: 1.1rem;
            display: flex;
            align-items: center;
            gap: 0.45rem;
        }
        .form-label-strong {
            display: block;
            font-weight: 600;
            color: #1d3547;
            font-size: 0.88rem;
            margin-bottom: 0.4rem;
        }
        .required-star {
            color: #dc3545;
            margin-left: 2px;
        }
        .reg-card .reg-input,
        .reg-card input.form-control,
        .reg-card select.form-control {
            width: 100% !important;
            max-width: 100% !important;
            height: 44px;
            padding: 0.55rem 0.85rem;
            font-size: 0.94rem;
            color: #182b3a;
            background-color: #fbfdff;
            border: 1px solid #c9d8e4;
            border-radius: 9px;
            box-sizing: border-box;
            transition: border-color 0.16s ease, box-shadow 0.16s ease, background-color 0.16s ease;
        }
        .reg-card .reg-input:focus,
        .reg-card input.form-control:focus,
        .reg-card select.form-control:focus {
            background-color: #ffffff;
            border-color: #145b82;
            box-shadow: 0 0 0 3px rgba(20, 91, 130, 0.14);
            outline: none;
        }
        .category-box {
            background: #f4f8fb;
            border: 1px solid #d6e2ec;
            border-radius: 10px;
            padding: 0.45rem 0.65rem;
            min-height: 44px;
            display: flex;
            align-items: center;
        }
        .category-box table {
            width: 100%;
            margin: 0;
        }
        .category-box td {
            width: 50%;
            padding: 0.2rem 0.4rem;
        }
        .category-box input[type="radio"] {
            transform: scale(1.12);
            accent-color: #145b82;
            cursor: pointer;
        }
        .category-box label {
            margin: 0 0 0 0.45rem;
            font-weight: 600;
            font-size: 0.94rem;
            color: #0b3954;
            cursor: pointer;
            user-select: none;
        }
        .field-hint {
            font-size: 0.77rem;
            color: #6c8294;
            margin-top: 0.28rem;
            display: block;
        }
        .nic-note-box {
            background: #f8fbfd;
            border: 1px dashed #b9cfe0;
            border-radius: 10px;
            padding: 0.85rem 1rem 0.35rem;
            margin-bottom: 0.5rem;
        }
        .reg-actions {
            background: #f8fbfd;
            border-top: 1px solid #e6eef4;
            padding: 1.1rem 1.75rem;
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 0.75rem;
        }
        .btn-reg-primary {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            border: none;
            color: #ffffff;
            border-radius: 9px;
            padding: 0.6rem 1.75rem;
            font-weight: 600;
            font-size: 0.95rem;
            box-shadow: 0 4px 12px rgba(20, 91, 130, 0.22);
            transition: transform 0.14s ease, box-shadow 0.14s ease;
        }
        .btn-reg-primary:hover {
            transform: translateY(-1px);
            box-shadow: 0 6px 16px rgba(20, 91, 130, 0.28);
            color: #ffffff;
        }
        .btn-reg-clear {
            border-radius: 9px;
            padding: 0.58rem 1.35rem;
            font-weight: 600;
            font-size: 0.92rem;
        }
        .sdd-wrap {
            position: relative;
            width: 100%;
        }
        .sdd-trigger {
            width: 100%;
            height: 44px;
            padding: 0.55rem 2.1rem 0.55rem 0.85rem;
            font-size: 0.94rem;
            color: #182b3a;
            background-color: #fbfdff;
            border: 1px solid #c9d8e4;
            border-radius: 9px;
            text-align: left;
            cursor: pointer;
            position: relative;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
            transition: border-color 0.16s ease, box-shadow 0.16s ease, background-color 0.16s ease;
        }
        .sdd-trigger:focus,
        .sdd-wrap.open .sdd-trigger {
            background-color: #ffffff;
            border-color: #145b82;
            box-shadow: 0 0 0 3px rgba(20, 91, 130, 0.14);
            outline: none;
        }
        .sdd-trigger::after {
            content: "\f078";
            font-family: "Font Awesome 5 Free";
            font-weight: 900;
            font-size: 0.75rem;
            color: #4a6375;
            position: absolute;
            right: 0.85rem;
            top: 50%;
            transform: translateY(-50%);
            pointer-events: none;
        }
        .sdd-menu {
            position: absolute;
            top: calc(100% + 4px);
            left: 0;
            right: 0;
            z-index: 1040;
            background: #ffffff;
            border: 1px solid #c9d8e4;
            border-radius: 10px;
            box-shadow: 0 12px 28px rgba(13, 59, 86, 0.16);
            display: none;
            overflow: hidden;
        }
        .sdd-wrap.open .sdd-menu {
            display: block;
        }
        .sdd-search-box {
            padding: 0.5rem;
            border-bottom: 1px solid #e6eef4;
            background: #f8fbfd;
        }
        .sdd-search-input {
            width: 100%;
            height: 36px;
            padding: 0.35rem 0.7rem;
            font-size: 0.88rem;
            border: 1px solid #cbd8e3;
            border-radius: 7px;
            outline: none;
        }
        .sdd-search-input:focus {
            border-color: #145b82;
            box-shadow: 0 0 0 2px rgba(20, 91, 130, 0.14);
        }
        .sdd-list {
            max-height: 220px;
            overflow-y: auto;
            margin: 0;
            padding: 0.25rem 0;
            list-style: none;
        }
        .sdd-item {
            padding: 0.5rem 0.85rem;
            font-size: 0.9rem;
            color: #1d3547;
            cursor: pointer;
        }
        .sdd-item:hover,
        .sdd-item.active {
            background-color: #e8f3fa;
            color: #0b3954;
        }
        .sdd-item.selected {
            background-color: #145b82;
            color: #ffffff;
            font-weight: 600;
        }
        .sdd-empty {
            padding: 0.65rem 0.85rem;
            font-size: 0.86rem;
            color: #6c8294;
            text-align: center;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-user-plus mr-2 text-info"></i>Register New SLCG Personnel
                </h3>
                <small class="text-muted">Register a new Officer or Sailor into local SLCG_HRMS personnel records</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="SLCG_User_Registration_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to User Registration Hub">
                    <i class="fas fa-arrow-left mr-1"></i> Back to User Registration
                </a>
                <a href="Home.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2" title="Back to Home Page">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-database text-primary mr-1"></i> <asp:Label ID="lblHrmsStatus" runat="server" Text="SLCG_HRMS Connected"></asp:Label>
                </span>
            </div>
        </div>

        <div class="reg-wrapper">
            <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert mb-4 shadow-sm" role="alert">
                <asp:Literal ID="litStatus" runat="server"></asp:Literal>
            </asp:Panel>

            <div class="card reg-card">
                <div class="reg-card-header d-flex justify-content-between align-items-center flex-wrap">
                    <div>
                        <h5 class="mb-1 font-weight-bold">
                            <i class="fas fa-id-card mr-2"></i>Personnel Registration Details
                        </h5>
                        <small style="color: rgba(255,255,255,0.82);">All text entries are automatically formatted in UPPERCASE and saved to SLCG_HRMS.</small>
                    </div>
                    <span class="badge badge-light text-primary px-3 py-2 font-weight-bold mt-2 mt-sm-0">
                        <i class="fas fa-user-check mr-1"></i> SLCG User Registration
                    </span>
                </div>

                <div class="card-body p-4">
                    <!-- 1. Service Details -->
                    <div class="reg-section-title">
                        <i class="fas fa-shield-alt"></i> 1. Service Details
                    </div>

                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label class="form-label-strong">
                                User Category <span class="required-star">*</span>
                            </label>
                            <div class="category-box">
                                <asp:RadioButtonList ID="rblCategory" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table"
                                    AutoPostBack="true" OnSelectedIndexChanged="rblCategory_SelectedIndexChanged">
                                    <asp:ListItem Text="Officer" Value="OFFICER" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Sailor" Value="SAILOR"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div class="col-md-4 mb-3">
                            <asp:Panel ID="pnlRank" runat="server" Visible="true">
                                <label for="<%= ddlRank.ClientID %>" class="form-label-strong">
                                    Rank (Officer) <span class="required-star">*</span>
                                </label>
                                <asp:DropDownList ID="ddlRank" runat="server" CssClass="form-control reg-input js-searchable-select"></asp:DropDownList>
                            </asp:Panel>

                            <asp:Panel ID="pnlRate" runat="server" Visible="false">
                                <label for="<%= ddlRate.ClientID %>" class="form-label-strong">
                                    Rate (Sailor) <span class="required-star">*</span>
                                </label>
                                <asp:DropDownList ID="ddlRate" runat="server" CssClass="form-control reg-input js-searchable-select"></asp:DropDownList>
                            </asp:Panel>
                        </div>

                        <div class="col-md-4 mb-3">
                            <label for="<%= txtOfficialNoSLN.ClientID %>" class="form-label-strong">
                                Official Number (SLN) <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtOfficialNoSLN" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="30" placeholder="e.g. 2860 NRT"></asp:TextBox>
                            <span class="field-hint">Number followed by letters in CAPS (e.g. 2860 NRT)</span>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label for="<%= txtScgnNo.ClientID %>" class="form-label-strong">
                                SCGN NO.
                            </label>
                            <asp:TextBox ID="txtScgnNo" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="30" placeholder="e.g. 5768"></asp:TextBox>
                            <span class="field-hint">Enter SCGN / OCGN number manually (if applicable)</span>
                        </div>
                        <div class="col-md-8 mb-3">
                            <label for="<%= ddlBaseShip.ClientID %>" class="form-label-strong">
                                Base / Ship <span class="required-star">*</span>
                            </label>
                            <asp:DropDownList ID="ddlBaseShip" runat="server" CssClass="form-control reg-input js-searchable-select"></asp:DropDownList>
                        </div>
                    </div>

                    <!-- 2. Personal & Identification Details -->
                    <div class="reg-section-title mt-3">
                        <i class="fas fa-user"></i> 2. Personal &amp; Identification Details
                    </div>

                    <div class="row">
                        <div class="col-md-3 mb-3">
                            <label for="<%= txtInitials.ClientID %>" class="form-label-strong">
                                Initials <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtInitials" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="10" placeholder="e.g. AMDE"></asp:TextBox>
                            <span class="field-hint">Max 10 characters</span>
                        </div>

                        <div class="col-md-4 mb-3">
                            <label for="<%= txtFirstName.ClientID %>" class="form-label-strong">
                                First Name <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="100" placeholder="Enter first name"></asp:TextBox>
                        </div>

                        <div class="col-md-5 mb-3">
                            <label for="<%= txtSurname.ClientID %>" class="form-label-strong">
                                Surname <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="30" placeholder="Enter surname"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <label for="<%= txtNameDenotedByInitials.ClientID %>" class="form-label-strong">
                                Name Denoted by the Initials <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtNameDenotedByInitials" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="800" placeholder="Enter full name denoted by the initials"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row align-items-center mb-3">
                        <div class="col-md-4 mb-2 mb-md-0">
                            <label class="form-label-strong">
                                Gender <span class="required-star">*</span>
                            </label>
                            <div class="category-box">
                                <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table">
                                    <asp:ListItem Text="Male" Value="MALE" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="FEMALE"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="col-md-5 mb-2 mb-md-0">
                            <label for="<%= fuPhoto.ClientID %>" class="form-label-strong">
                                Personnel Photo (Optional)
                            </label>
                            <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control reg-input" Style="padding-top: 0.45rem;" accept=".jpg,.jpeg,.png" />
                            <span class="field-hint">Accepted formats: JPG, JPEG, PNG (Max 2 MB). Saved to C:\Uploads\Photos.</span>
                        </div>
                        <div class="col-md-3 text-center">
                            <div class="border rounded bg-light d-inline-flex align-items-center justify-content-center overflow-hidden" style="width: 96px; height: 112px;">
                                <img id="imgPhotoPreview" src="" alt="Preview" style="display: none; width: 100%; height: 100%; object-fit: cover;" />
                                <span id="spanPhotoPlaceholder" class="text-muted small px-2">
                                    <i class="fas fa-user fa-2x d-block mb-1 text-secondary"></i>No Photo
                                </span>
                            </div>
                        </div>
                    </div>

                    <div class="nic-note-box">
                        <div class="row">
                            <div class="col-md-6 mb-2">
                                <label for="<%= txtNICNew.ClientID %>" class="form-label-strong">
                                    NIC (New — if available)
                                </label>
                                <asp:TextBox ID="txtNICNew" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="12" placeholder="e.g. 198824000000"></asp:TextBox>
                                <span class="field-hint">12 digits</span>
                            </div>

                            <div class="col-md-6 mb-2">
                                <label for="<%= txtNICOld.ClientID %>" class="form-label-strong">
                                    NIC (Old — if New not available)
                                </label>
                                <asp:TextBox ID="txtNICOld" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="10" placeholder="e.g. 882400000V"></asp:TextBox>
                                <span class="field-hint">9 digits followed by V or X</span>
                            </div>
                        </div>
                        <small class="text-muted d-block pb-2">
                            <i class="fas fa-info-circle text-info mr-1"></i> Enter New NIC if available; otherwise enter Old NIC.
                        </small>
                    </div>

                    <!-- 3. Physical & Medical Details -->
                    <div class="reg-section-title mt-4">
                        <i class="fas fa-heartbeat"></i> 3. Physical &amp; Medical Details
                    </div>

                    <div class="row">
                        <div class="col-md-3 mb-3">
                            <label for="<%= txtDOB.ClientID %>" class="form-label-strong">
                                Date of Birth <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" CssClass="form-control reg-input"></asp:TextBox>
                        </div>

                        <div class="col-md-3 mb-3">
                            <label for="<%= ddlBloodGroup.ClientID %>" class="form-label-strong">
                                Blood Group <span class="required-star">*</span>
                            </label>
                            <asp:DropDownList ID="ddlBloodGroup" runat="server" CssClass="form-control reg-input js-searchable-select"></asp:DropDownList>
                        </div>

                        <div class="col-md-3 mb-3">
                            <label for="<%= txtHeight.ClientID %>" class="form-label-strong">
                                Height <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control reg-input" MaxLength="15" placeholder="e.g. 5.8 or 172"></asp:TextBox>
                            <span class="field-hint">Numeric value (ft/in or cm)</span>
                        </div>

                        <div class="col-md-3 mb-3">
                            <label for="<%= txtEyeColor.ClientID %>" class="form-label-strong">
                                Color of Eyes <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtEyeColor" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="30" placeholder="e.g. BLACK"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12 mb-2">
                            <label for="<%= txtIdentificationMark.ClientID %>" class="form-label-strong">
                                Identification Mark <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtIdentificationMark" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="200" placeholder="e.g. SCAR ON LEFT FOREARM"></asp:TextBox>
                        </div>
                    </div>

                    <!-- 4. Contact & Address Details -->
                    <div class="reg-section-title mt-4">
                        <i class="fas fa-map-marker-alt"></i> 4. Contact &amp; Address Details
                    </div>

                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <label for="<%= txtPermanentAddress.ClientID %>" class="form-label-strong">
                                Permanent Address <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtPermanentAddress" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="600" placeholder="Enter full permanent address"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label for="<%= txtNearestTown.ClientID %>" class="form-label-strong">
                                Nearest Town to Residence <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtNearestTown" runat="server" CssClass="form-control reg-input js-uppercase" MaxLength="100" placeholder="e.g. GALLE"></asp:TextBox>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label for="<%= txtEmailAddress.ClientID %>" class="form-label-strong">
                                Email Address <span class="required-star">*</span>
                            </label>
                            <asp:TextBox ID="txtEmailAddress" runat="server" TextMode="Email" CssClass="form-control reg-input" MaxLength="150" placeholder="e.g. name@navy.lk"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12 mb-2">
                            <div class="d-flex justify-content-between align-items-center mb-2 flex-wrap" style="gap: 0.5rem;">
                                <label class="form-label-strong mb-0">
                                    Contact Number(s) <span class="required-star">*</span>
                                </label>
                                <button type="button" id="btnAddPhone" class="btn btn-sm btn-outline-primary font-weight-bold">
                                    <i class="fas fa-plus mr-1"></i> Add Another Number
                                </button>
                            </div>
                            <asp:HiddenField ID="hfContactNumbers" runat="server" />
                            <div id="phoneList" class="row"></div>
                            <span class="field-hint">Enter primary contact number and click &ldquo;Add Another Number&rdquo; if additional phone numbers are needed.</span>
                        </div>
                    </div>
                </div>

                <div class="reg-actions">
                    <small class="text-muted">
                        <span class="required-star">*</span> All marked fields and at least one NIC (New or Old) are required.
                    </small>
                    <div class="d-flex align-items-center" style="gap: 0.75rem;">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary btn-reg-clear"
                            CausesValidation="false" OnClick="btnClear_Click" />
                        <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-reg-primary"
                            OnClick="btnRegister_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        (function () {
            function toUpperPreserveCursor(el) {
                var start = el.selectionStart;
                var end = el.selectionEnd;
                var upper = el.value.toUpperCase();
                if (el.value !== upper) {
                    el.value = upper;
                    if (typeof start === 'number' && typeof end === 'number') {
                        el.setSelectionRange(start, end);
                    }
                }
            }

            document.querySelectorAll('.js-uppercase').forEach(function (el) {
                if (el.value) {
                    el.value = el.value.toUpperCase();
                }
                el.addEventListener('input', function () { toUpperPreserveCursor(el); });
                el.addEventListener('blur', function () { toUpperPreserveCursor(el); });
            });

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
                searchInput.autocomplete = 'off';

                var list = document.createElement('ul');
                list.className = 'sdd-list';

                searchBox.appendChild(searchInput);
                menu.appendChild(searchBox);
                menu.appendChild(list);

                selectEl.style.display = 'none';
                selectEl.parentNode.insertBefore(wrap, selectEl.nextSibling);
                wrap.appendChild(trigger);
                wrap.appendChild(menu);

                function updateTriggerText() {
                    var opt = selectEl.options[selectEl.selectedIndex];
                    trigger.textContent = opt ? opt.text : '-- Select --';
                }

                function renderList(filter) {
                    var q = (filter || '').trim().toLowerCase();
                    list.innerHTML = '';
                    var count = 0;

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
                                updateTriggerText();
                                wrap.classList.remove('open');
                                selectEl.dispatchEvent(new Event('change', { bubbles: true }));
                            });
                            list.appendChild(li);
                            count++;
                        })(i);
                    }

                    if (count === 0) {
                        var empty = document.createElement('li');
                        empty.className = 'sdd-empty';
                        empty.textContent = 'No matching options';
                        list.appendChild(empty);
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

                searchInput.addEventListener('input', function () {
                    renderList(searchInput.value);
                });

                searchInput.addEventListener('keydown', function (e) {
                    if (e.key === 'Escape') {
                        wrap.classList.remove('open');
                        trigger.focus();
                    } else if (e.key === 'Enter') {
                        e.preventDefault();
                        var first = list.querySelector('.sdd-item');
                        if (first) {
                            first.dispatchEvent(new MouseEvent('mousedown', { bubbles: true }));
                        }
                    }
                });

                document.addEventListener('click', function (e) {
                    if (!wrap.contains(e.target)) {
                        wrap.classList.remove('open');
                    }
                });

                updateTriggerText();
            }

            document.querySelectorAll('.js-searchable-select').forEach(initSearchableSelect);

            // Multi-phone number manager
            var hfPhones = document.getElementById('<%= hfContactNumbers.ClientID %>');
            var phoneList = document.getElementById('phoneList');
            var btnAddPhone = document.getElementById('btnAddPhone');
            if (hfPhones && phoneList && btnAddPhone) {
                function syncPhones() {
                    var vals = [];
                    phoneList.querySelectorAll('.js-phone-input').forEach(function (inp) {
                        var v = inp.value.trim();
                        if (v) vals.push(v);
                    });
                    hfPhones.value = vals.join(', ');
                }

                function createPhoneRow(value, index) {
                    var col = document.createElement('div');
                    col.className = 'col-md-4 mb-2 js-phone-row';

                    var group = document.createElement('div');
                    group.className = 'd-flex align-items-center';
                    group.style.gap = '0.4rem';

                    var input = document.createElement('input');
                    input.type = 'text';
                    input.className = 'form-control reg-input js-phone-input';
                    input.maxLength = 20;
                    input.placeholder = 'Contact No ' + (index + 1) + ' (e.g. 0712345678)';
                    input.value = value || '';
                    input.addEventListener('input', syncPhones);
                    input.addEventListener('blur', syncPhones);

                    group.appendChild(input);

                    if (index > 0) {
                        var remBtn = document.createElement('button');
                        remBtn.type = 'button';
                        remBtn.className = 'btn btn-outline-danger font-weight-bold';
                        remBtn.style.height = '44px';
                        remBtn.innerHTML = '<i class="fas fa-times"></i>';
                        remBtn.title = 'Remove';
                        remBtn.addEventListener('click', function () {
                            col.remove();
                            renumberPlaceholders();
                            syncPhones();
                        });
                        group.appendChild(remBtn);
                    }

                    col.appendChild(group);
                    return col;
                }

                function renumberPlaceholders() {
                    phoneList.querySelectorAll('.js-phone-input').forEach(function (inp, idx) {
                        inp.placeholder = 'Contact No ' + (idx + 1) + ' (e.g. 0712345678)';
                    });
                }

                var initialPhones = (hfPhones.value || '').split(',').map(function (s) { return s.trim(); }).filter(Boolean);
                if (initialPhones.length === 0) initialPhones = [''];
                initialPhones.forEach(function (p, i) {
                    phoneList.appendChild(createPhoneRow(p, i));
                });

                btnAddPhone.addEventListener('click', function () {
                    var idx = phoneList.querySelectorAll('.js-phone-row').length;
                    var row = createPhoneRow('', idx);
                    phoneList.appendChild(row);
                    var inp = row.querySelector('.js-phone-input');
                    if (inp) inp.focus();
                });

                var form = document.querySelector('form');
                if (form) {
                    form.addEventListener('submit', syncPhones);
                }
            }

            // Live photo preview
            var fuPhoto = document.getElementById('<%= fuPhoto.ClientID %>');
            var imgPreview = document.getElementById('imgPhotoPreview');
            var spanPlaceholder = document.getElementById('spanPhotoPlaceholder');
            if (fuPhoto && imgPreview && spanPlaceholder) {
                fuPhoto.addEventListener('change', function () {
                    var file = fuPhoto.files && fuPhoto.files[0];
                    if (!file) {
                        imgPreview.style.display = 'none';
                        imgPreview.src = '';
                        spanPlaceholder.style.display = 'block';
                        return;
                    }
                    var reader = new FileReader();
                    reader.onload = function (ev) {
                        imgPreview.src = ev.target.result;
                        imgPreview.style.display = 'block';
                        spanPlaceholder.style.display = 'none';
                    };
                    reader.readAsDataURL(file);
                });
            }
        })();
    </script>
</asp:Content>
