<%@ Page Title="Search Personnel - SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Person_Search.aspx.cs" Inherits="CG_Dashboard.SLCG_Person_Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .search-card {
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 8px 24px rgba(13, 59, 86, 0.07);
            background: #ffffff;
            overflow: hidden;
        }
        .search-card-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            color: #ffffff;
            padding: 1.15rem 1.5rem;
        }
        .search-card .form-control {
            width: 100% !important;
            max-width: 100% !important;
            height: 42px;
            border-radius: 8px;
            border: 1px solid #cbd8e3;
            font-size: 0.92rem;
        }
        .search-label {
            font-weight: 600;
            font-size: 0.85rem;
            color: #1d3547;
            margin-bottom: 0.35rem;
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
            font-size: 0.87rem;
        }
        .detail-backdrop {
            position: fixed;
            inset: 0;
            background: rgba(11, 35, 54, 0.55);
            z-index: 1050;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 1rem;
        }
        .detail-modal {
            width: 100%;
            max-width: 720px;
            background: #ffffff;
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 18px 42px rgba(11, 35, 54, 0.28);
            overflow: hidden;
        }
        .detail-label {
            font-size: 0.75rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #6c8294;
            font-weight: 700;
            margin-bottom: 0.15rem;
        }
        .detail-value {
            font-size: 0.93rem;
            font-weight: 600;
            color: #142a3a;
            margin-bottom: 0.85rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-search mr-2 text-info"></i>Search Personnel
                </h3>
                <small class="text-muted">Search Sri Lanka Coast Guard personnel records in SLCG_HRMS</small>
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

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert mb-4 shadow-sm" role="alert">
            <asp:Literal ID="litStatus" runat="server"></asp:Literal>
        </asp:Panel>

        <div class="search-card mb-4">
            <div class="search-card-header d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 font-weight-bold">
                        <i class="fas fa-filter mr-2"></i>Filter &amp; Search Personnel
                    </h5>
                    <small style="color: rgba(255,255,255,0.82);">Search by NIC, Official Number (SLN), Name, Category, or Base / Ship.</small>
                </div>
                <span class="badge badge-light text-primary px-3 py-2 font-weight-bold mt-2 mt-sm-0">
                    <asp:Label ID="lblResultCount" runat="server" Text="0 records"></asp:Label>
                </span>
            </div>

            <div class="p-4">
                <div class="row align-items-end">
                    <div class="col-md-4 mb-3">
                        <label for="<%= txtSearch.ClientID %>" class="search-label">NIC / Official No (SLN) / Name</label>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Enter NIC, SLN number, initials, first name, or surname..."></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label for="<%= ddlCategory.ClientID %>" class="search-label">Category</label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                            <asp:ListItem Text="All" Value=""></asp:ListItem>
                            <asp:ListItem Text="Officer" Value="OFFICER"></asp:ListItem>
                            <asp:ListItem Text="Sailor" Value="SAILOR"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label for="<%= ddlAvailability.ClientID %>" class="search-label">Availability</label>
                        <asp:DropDownList ID="ddlAvailability" runat="server" CssClass="form-control">
                            <asp:ListItem Text="All Personnel" Value=""></asp:ListItem>
                            <asp:ListItem Text="Active Personnel" Value="ACTIVE"></asp:ListItem>
                            <asp:ListItem Text="Inactive Personnel" Value="INACTIVE"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label for="<%= ddlBaseShip.ClientID %>" class="search-label">Base / Ship</label>
                        <asp:DropDownList ID="ddlBaseShip" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3 d-flex" style="gap: 0.5rem;">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary font-weight-bold flex-grow-1" Style="height: 42px;" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Reset" CssClass="btn btn-outline-secondary font-weight-bold" Style="height: 42px;" CausesValidation="false" OnClick="btnClear_Click" />
                    </div>
                </div>

                <div class="table-responsive mt-2">
                    <asp:GridView ID="gvPersonnel" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover table-clean mb-0" GridLines="None"
                        OnRowCommand="gvPersonnel_RowCommand" EmptyDataText="No matching personnel records found.">
                        <Columns>
                            <asp:BoundField DataField="NATIONAL_ID" HeaderText="NIC" />
                            <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="SLN NO" />
                            <asp:BoundField DataField="PersonType" HeaderText="CATEGORY" />
                            <asp:BoundField DataField="RANK_RATE" HeaderText="RANK / RATE" />
                            <asp:BoundField DataField="NAME_initial" HeaderText="INITIALS" />
                            <asp:BoundField DataField="FIRST_NAME" HeaderText="FIRST NAME" />
                            <asp:BoundField DataField="NAME_surname" HeaderText="SURNAME" />
                            <asp:BoundField DataField="FULL_NAME" HeaderText="NAME DENOTED BY INITIALS" />
                            <asp:BoundField DataField="BASE" HeaderText="BASE / SHIP" />
                            <asp:TemplateField HeaderText="DETAILS" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="ViewPerson" CommandArgument='<%# Eval("NATIONAL_ID") %>'
                                        CssClass="btn btn-sm btn-outline-primary font-weight-bold mr-1">
                                        View
                                    </asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="EditPerson" CommandArgument='<%# Eval("NATIONAL_ID") %>'
                                        Visible='<%# CanEditPersonnel %>'
                                        CssClass="btn btn-sm btn-outline-dark font-weight-bold">
                                        Edit
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Personnel Detail Modal -->
        <asp:Panel ID="pnlPersonDetail" runat="server" Visible="false" CssClass="detail-backdrop">
            <div class="detail-modal">
                <div class="search-card-header d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold"><i class="fas fa-id-card mr-2"></i>Personnel Details</span>
                    <asp:LinkButton ID="lnkCloseDetail" runat="server" CssClass="btn btn-sm btn-light font-weight-bold" OnClick="btnCloseDetail_Click">
                        Close
                    </asp:LinkButton>
                </div>
                <div class="p-4">
                    <div class="row">
                        <div class="col-md-12 mb-3 text-center">
                            <div class="d-inline-flex align-items-center justify-content-center rounded border bg-light shadow-sm overflow-hidden" style="width: 115px; height: 135px;">
                                <asp:Image ID="imgDetPhoto" runat="server" Style="width: 100%; height: 100%; object-fit: cover;" />
                                <asp:Label ID="lblDetNoPhoto" runat="server" Text="No Photo" CssClass="text-muted small font-weight-bold" Visible="false"></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-4"><div class="detail-label">Category</div><div class="detail-value"><asp:Label ID="lblDetCategory" runat="server" /></div></div>
                        <div class="col-md-4"><div class="detail-label">Rank / Rate</div><div class="detail-value"><asp:Label ID="lblDetRankRate" runat="server" /></div></div>
                        <div class="col-md-4"><div class="detail-label">Official No (SLN)</div><div class="detail-value"><asp:Label ID="lblDetSLN" runat="server" /></div></div>

                        <div class="col-md-4"><div class="detail-label">Initials</div><div class="detail-value"><asp:Label ID="lblDetInitials" runat="server" /></div></div>
                        <div class="col-md-4"><div class="detail-label">First Name</div><div class="detail-value"><asp:Label ID="lblDetFirstName" runat="server" /></div></div>
                        <div class="col-md-4"><div class="detail-label">Surname</div><div class="detail-value"><asp:Label ID="lblDetSurname" runat="server" /></div></div>

                        <div class="col-md-12"><div class="detail-label">Name Denoted by Initials</div><div class="detail-value"><asp:Label ID="lblDetFullName" runat="server" /></div></div>

                        <div class="col-md-3"><div class="detail-label">NIC (Primary / New)</div><div class="detail-value"><asp:Label ID="lblDetNIC" runat="server" /></div></div>
                        <div class="col-md-3"><div class="detail-label">NIC (Old)</div><div class="detail-value"><asp:Label ID="lblDetNICOld" runat="server" /></div></div>
                        <div class="col-md-3"><div class="detail-label">Gender</div><div class="detail-value"><asp:Label ID="lblDetGender" runat="server" /></div></div>
                        <div class="col-md-3"><div class="detail-label">Base / Ship</div><div class="detail-value"><asp:Label ID="lblDetBase" runat="server" /></div></div>

                        <div class="col-md-3"><div class="detail-label">Date of Birth</div><div class="detail-value"><asp:Label ID="lblDetDOB" runat="server" /></div></div>
                        <div class="col-md-3"><div class="detail-label">Blood Group</div><div class="detail-value"><asp:Label ID="lblDetBlood" runat="server" /></div></div>
                        <div class="col-md-3"><div class="detail-label">Height</div><div class="detail-value"><asp:Label ID="lblDetHeight" runat="server" /></div></div>
                        <div class="col-md-3"><div class="detail-label">Color of Eyes</div><div class="detail-value"><asp:Label ID="lblDetEye" runat="server" /></div></div>

                        <div class="col-md-12"><div class="detail-label">Identification Mark</div><div class="detail-value"><asp:Label ID="lblDetMark" runat="server" /></div></div>
                        <div class="col-md-6"><div class="detail-label">Permanent Address</div><div class="detail-value"><asp:Label ID="lblDetAddress" runat="server" /></div></div>
                        <div class="col-md-6"><div class="detail-label">Contact Number(s)</div><div class="detail-value"><asp:Label ID="lblDetContacts" runat="server" /></div></div>
                        <div class="col-md-6"><div class="detail-label">Nearest Town to Residence</div><div class="detail-value mb-0"><asp:Label ID="lblDetNearestTown" runat="server" /></div></div>
                        <div class="col-md-6"><div class="detail-label">Email Address</div><div class="detail-value mb-0"><asp:Label ID="lblDetEmail" runat="server" /></div></div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Client-side Live Detail Modal -->
        <div id="liveDetailModal" class="detail-backdrop" style="display: none;">
            <div class="detail-modal">
                <div class="search-card-header d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold"><i class="fas fa-id-card mr-2"></i>Personnel Details</span>
                    <button type="button" id="btnCloseLiveDetail" class="btn btn-sm btn-light font-weight-bold">Close</button>
                </div>
                <div class="p-4">
                    <div class="row">
                        <div class="col-md-12 mb-3 text-center">
                            <div class="d-inline-flex align-items-center justify-content-center rounded border bg-light shadow-sm overflow-hidden" style="width: 115px; height: 135px;">
                                <img id="ldPhoto" src="" alt="Personnel Photo" style="display: none; width: 100%; height: 100%; object-fit: cover;" />
                                <span id="ldNoPhoto" class="text-muted small font-weight-bold">No Photo</span>
                            </div>
                        </div>
                        <div class="col-md-4"><div class="detail-label">Category</div><div class="detail-value" id="ldCategory">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Rank / Rate</div><div class="detail-value" id="ldRankRate">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Official No (SLN)</div><div class="detail-value" id="ldSLN">-</div></div>

                        <div class="col-md-4"><div class="detail-label">Initials</div><div class="detail-value" id="ldInitials">-</div></div>
                        <div class="col-md-4"><div class="detail-label">First Name</div><div class="detail-value" id="ldFirstName">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Surname</div><div class="detail-value" id="ldSurname">-</div></div>

                        <div class="col-md-12"><div class="detail-label">Name Denoted by Initials</div><div class="detail-value" id="ldFullName">-</div></div>

                        <div class="col-md-3"><div class="detail-label">NIC (Primary / New)</div><div class="detail-value" id="ldNIC">-</div></div>
                        <div class="col-md-3"><div class="detail-label">NIC (Old)</div><div class="detail-value" id="ldNICOld">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Gender</div><div class="detail-value" id="ldGender">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Base / Ship</div><div class="detail-value" id="ldBase">-</div></div>

                        <div class="col-md-3"><div class="detail-label">Date of Birth</div><div class="detail-value" id="ldDOB">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Blood Group</div><div class="detail-value" id="ldBlood">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Height</div><div class="detail-value" id="ldHeight">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Color of Eyes</div><div class="detail-value" id="ldEye">-</div></div>

                        <div class="col-md-12"><div class="detail-label">Identification Mark</div><div class="detail-value" id="ldMark">-</div></div>
                        <div class="col-md-6"><div class="detail-label">Permanent Address</div><div class="detail-value" id="ldAddress">-</div></div>
                        <div class="col-md-6"><div class="detail-label">Contact Number(s)</div><div class="detail-value" id="ldContacts">-</div></div>
                        <div class="col-md-6"><div class="detail-label">Nearest Town to Residence</div><div class="detail-value mb-0" id="ldNearestTown">-</div></div>
                        <div class="col-md-6"><div class="detail-label">Email Address</div><div class="detail-value mb-0" id="ldEmail">-</div></div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Edit Selected Personnel Modal (with Password Verification) -->
        <asp:Panel ID="pnlEditPerson" runat="server" Visible="false" CssClass="detail-backdrop">
            <div class="detail-modal" style="max-width: 880px; max-height: 92vh; overflow-y: auto;">
                <div class="search-card-header d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold"><i class="fas fa-user-edit mr-2"></i>Edit Personnel Details</span>
                    <asp:LinkButton ID="lnkCloseEdit" runat="server" CssClass="btn btn-sm btn-light font-weight-bold" CausesValidation="false" OnClick="btnCancelEdit_Click">
                        Close
                    </asp:LinkButton>
                </div>
                <div class="p-4">
                    <asp:HiddenField ID="hfEditOriginalNic" runat="server" />
                    <asp:Panel ID="pnlEditError" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 small mb-3">
                        <asp:Label ID="lblEditError" runat="server"></asp:Label>
                    </asp:Panel>

                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Category *</label>
                            <asp:DropDownList ID="ddlEditCategory" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlEditCategory_SelectedIndexChanged">
                                <asp:ListItem Text="OFFICER" Value="OFFICER"></asp:ListItem>
                                <asp:ListItem Text="SAILOR" Value="SAILOR"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Rank / Rate *</label>
                            <asp:DropDownList ID="ddlEditRankRate" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Official No (SLN)</label>
                            <asp:TextBox ID="txtEditSLN" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="30"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Base / Ship *</label>
                            <asp:DropDownList ID="ddlEditBase" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                        </div>

                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Initials *</label>
                            <asp:TextBox ID="txtEditInitials" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="10"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="detail-label">First Name</label>
                            <asp:TextBox ID="txtEditFirstName" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="100"></asp:TextBox>
                        </div>
                        <div class="col-md-5 mb-2">
                            <label class="detail-label">Surname *</label>
                            <asp:TextBox ID="txtEditSurname" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="30"></asp:TextBox>
                        </div>

                        <div class="col-md-12 mb-2">
                            <label class="detail-label">Name Denoted by Initials *</label>
                            <asp:TextBox ID="txtEditFullName" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="800"></asp:TextBox>
                        </div>

                        <div class="col-md-3 mb-2">
                            <label class="detail-label">NIC (Primary / New) *</label>
                            <asp:TextBox ID="txtEditNIC" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="30"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">NIC (Old)</label>
                            <asp:TextBox ID="txtEditNICOld" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="30"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Gender</label>
                            <asp:DropDownList ID="ddlEditGender" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Text="MALE" Value="MALE"></asp:ListItem>
                                <asp:ListItem Text="FEMALE" Value="FEMALE"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Date of Birth</label>
                            <asp:TextBox ID="txtEditDOB" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Availability (SLCG Status)</label>
                            <asp:DropDownList ID="ddlEditAvailability" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Text="ON STATION" Value="ON STATION"></asp:ListItem>
                                <asp:ListItem Text="AVAILABLE" Value="AVAILABLE"></asp:ListItem>
                                <asp:ListItem Text="OUT OF STATION" Value="OUT OF STATION"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Blood Group</label>
                            <asp:DropDownList ID="ddlEditBlood" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Height</label>
                            <asp:TextBox ID="txtEditHeight" runat="server" CssClass="form-control form-control-sm" MaxLength="15"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Color of Eyes</label>
                            <asp:TextBox ID="txtEditEye" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="30"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Update Photo (Optional)</label>
                            <asp:FileUpload ID="fuEditPhoto" runat="server" CssClass="form-control form-control-sm" accept=".jpg,.jpeg,.png" />
                        </div>

                        <div class="col-md-12 mb-2">
                            <label class="detail-label">Identification Mark</label>
                            <asp:TextBox ID="txtEditMark" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="200"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-2">
                            <label class="detail-label">Permanent Address</label>
                            <asp:TextBox ID="txtEditAddress" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="600"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Nearest Town</label>
                            <asp:TextBox ID="txtEditNearestTown" runat="server" CssClass="form-control form-control-sm text-uppercase" MaxLength="100"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="detail-label">Email Address</label>
                            <asp:TextBox ID="txtEditEmail" runat="server" TextMode="Email" CssClass="form-control form-control-sm" MaxLength="150"></asp:TextBox>
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="detail-label">Contact Number(s) (comma-separated for multiple)</label>
                            <asp:TextBox ID="txtEditContacts" runat="server" CssClass="form-control form-control-sm" MaxLength="250"></asp:TextBox>
                        </div>
                    </div>

                    <div class="border rounded bg-light p-3 mb-3">
                        <label for="<%= txtEditConfirmPassword.ClientID %>" class="detail-label text-danger">
                            <i class="fas fa-lock mr-1"></i> Verify Logged User Password Before Saving *
                        </label>
                        <asp:TextBox ID="txtEditConfirmPassword" runat="server" TextMode="Password" CssClass="form-control form-control-sm" placeholder="Enter your login password to confirm update"></asp:TextBox>
                    </div>

                    <div class="d-flex justify-content-end" style="gap: 0.6rem;">
                        <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary font-weight-bold" CausesValidation="false" OnClick="btnCancelEdit_Click" />
                        <asp:Button ID="btnSaveEdit" runat="server" Text="Verify Password &amp; Save Changes" CssClass="btn btn-primary font-weight-bold px-4" OnClick="btnSaveEdit_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script>
        (function () {
            var txtSearch = document.getElementById('<%= txtSearch.ClientID %>');
            var ddlCategory = document.getElementById('<%= ddlCategory.ClientID %>');
            var ddlBaseShip = document.getElementById('<%= ddlBaseShip.ClientID %>');
            var gv = document.getElementById('<%= gvPersonnel.ClientID %>');
            var lblCount = document.getElementById('<%= lblResultCount.ClientID %>');
            if (!txtSearch || !gv) return;

            var timer = null;
            var activeController = null;

            function escapeHtml(str) {
                return String(str || '')
                    .replace(/&/g, '&amp;')
                    .replace(/</g, '&lt;')
                    .replace(/>/g, '&gt;')
                    .replace(/"/g, '&quot;')
                    .replace(/'/g, '&#39;');
            }

            function renderRows(rows) {
                var tbody = gv.querySelector('tbody');
                if (!tbody) {
                    tbody = document.createElement('tbody');
                    gv.appendChild(tbody);
                }

                // Preserve header row if GridView puts <th> inside <tbody>
                var headerRow = null;
                var firstTr = tbody.querySelector('tr');
                if (firstTr && firstTr.querySelector('th')) {
                    headerRow = firstTr;
                }

                tbody.innerHTML = '';
                if (headerRow) {
                    tbody.appendChild(headerRow);
                }

                if (!rows || rows.length === 0) {
                    var emptyTr = document.createElement('tr');
                    emptyTr.innerHTML = '<td colspan="10" class="text-center text-muted py-4">No matching personnel records found.</td>';
                    tbody.appendChild(emptyTr);
                    if (lblCount) lblCount.textContent = '0 records';
                    return;
                }

                if (lblCount) {
                    lblCount.textContent = rows.length + (rows.length === 100 ? '+ records (Top 100)' : ' records');
                }

                var canEdit = <%= CanEditPersonnel ? "true" : "false" %>;
                rows.forEach(function (r, idx) {
                    var tr = document.createElement('tr');
                    var argNic = escapeHtml(r.NATIONAL_ID);
                    var editBtnHtml = canEdit
                        ? ' <button type="button" class="btn btn-sm btn-outline-dark font-weight-bold js-live-edit" data-nic="' + argNic + '">Edit</button>'
                        : '';
                    tr.innerHTML =
                        '<td>' + escapeHtml(r.NATIONAL_ID) + '</td>' +
                        '<td>' + escapeHtml(r.OFFICIAL_NO_Navy) + '</td>' +
                        '<td>' + escapeHtml(r.PersonType) + '</td>' +
                        '<td>' + escapeHtml(r.RANK_RATE) + '</td>' +
                        '<td>' + escapeHtml(r.NAME_initial) + '</td>' +
                        '<td>' + escapeHtml(r.FIRST_NAME) + '</td>' +
                        '<td>' + escapeHtml(r.NAME_surname) + '</td>' +
                        '<td>' + escapeHtml(r.FULL_NAME) + '</td>' +
                        '<td>' + escapeHtml(r.BASE) + '</td>' +
                        '<td class="text-right text-nowrap"><button type="button" class="btn btn-sm btn-outline-primary font-weight-bold js-live-view" data-nic="' + argNic + '">View</button>' + editBtnHtml + '</td>';
                    tbody.appendChild(tr);
                });
            }

            var liveModal = document.getElementById('liveDetailModal');
            var btnCloseLive = document.getElementById('btnCloseLiveDetail');
            if (btnCloseLive && liveModal) {
                btnCloseLive.addEventListener('click', function () { liveModal.style.display = 'none'; });
                liveModal.addEventListener('click', function (e) { if (e.target === liveModal) liveModal.style.display = 'none'; });
            }

            gv.addEventListener('click', function (e) {
                var editBtn = e.target.closest('.js-live-edit');
                if (editBtn) {
                    var editNic = editBtn.getAttribute('data-nic') || '';
                    window.location.href = 'SLCG_Person_Search.aspx?editNic=' + encodeURIComponent(editNic);
                    return;
                }
                var btn = e.target.closest('.js-live-view');
                if (!btn) return;
                var nic = btn.getAttribute('data-nic') || '';
                fetch('SLCG_Person_Search.aspx?ajax=detail&nic=' + encodeURIComponent(nic))
                    .then(function (res) { return res.json(); })
                    .then(function (data) {
                        if (!data || !data.ok || !data.detail) return;
                        var d = data.detail;
                        document.getElementById('ldCategory').textContent = d.category || '-';
                        document.getElementById('ldRankRate').textContent = d.rankRate || '-';
                        document.getElementById('ldSLN').textContent = d.sln || '-';
                        document.getElementById('ldInitials').textContent = d.initials || '-';
                        document.getElementById('ldFirstName').textContent = d.firstName || '-';
                        document.getElementById('ldSurname').textContent = d.surname || '-';
                        document.getElementById('ldFullName').textContent = d.fullName || '-';
                        document.getElementById('ldNIC').textContent = d.nic || '-';
                        document.getElementById('ldNICOld').textContent = d.nicOld || '-';
                        document.getElementById('ldGender').textContent = d.gender || '-';
                        document.getElementById('ldBase').textContent = d.baseShip || '-';
                        document.getElementById('ldDOB').textContent = d.dob || '-';
                        document.getElementById('ldBlood').textContent = d.blood || '-';
                        document.getElementById('ldHeight').textContent = d.height || '-';
                        document.getElementById('ldEye').textContent = d.eye || '-';
                        document.getElementById('ldMark').textContent = d.mark || '-';
                        document.getElementById('ldAddress').textContent = d.address || '-';
                        document.getElementById('ldContacts').textContent = d.contacts || '-';
                        document.getElementById('ldNearestTown').textContent = d.nearestTown || '-';
                        document.getElementById('ldEmail').textContent = d.email || '-';
                        var photoImg = document.getElementById('ldPhoto');
                        var noPhotoSpan = document.getElementById('ldNoPhoto');
                        if (photoImg && noPhotoSpan) {
                            if (d.photoDataUri) {
                                photoImg.src = d.photoDataUri;
                                photoImg.style.display = 'block';
                                noPhotoSpan.style.display = 'none';
                            } else {
                                photoImg.src = '';
                                photoImg.style.display = 'none';
                                noPhotoSpan.style.display = 'inline';
                            }
                        }
                        if (liveModal) liveModal.style.display = 'flex';
                    });
            });

            function runLiveSearch() {
                if (activeController) {
                    activeController.abort();
                }
                activeController = typeof AbortController !== 'undefined' ? new AbortController() : null;

                var ddlAvail = document.getElementById('<%= ddlAvailability.ClientID %>');
                var q = encodeURIComponent(txtSearch.value.trim());
                var cat = encodeURIComponent(ddlCategory ? ddlCategory.value : '');
                var base = encodeURIComponent(ddlBaseShip ? ddlBaseShip.value : '');
                var avail = encodeURIComponent(ddlAvail ? ddlAvail.value : '');
                var url = 'SLCG_Person_Search.aspx?ajax=1&q=' + q + '&cat=' + cat + '&base=' + base + '&avail=' + avail;

                fetch(url, activeController ? { signal: activeController.signal } : {})
                    .then(function (res) { return res.json(); })
                    .then(function (data) {
                        if (data && data.ok) {
                            renderRows(data.rows);
                        }
                    })
                    .catch(function (err) {
                        if (err && err.name === 'AbortError') return;
                    });
            }

            function scheduleSearch() {
                clearTimeout(timer);
                timer = setTimeout(runLiveSearch, 180);
            }

            txtSearch.addEventListener('input', scheduleSearch);
            if (ddlCategory) ddlCategory.addEventListener('change', runLiveSearch);
            if (ddlBaseShip) ddlBaseShip.addEventListener('change', runLiveSearch);
            var ddlAvailabilityEl = document.getElementById('<%= ddlAvailability.ClientID %>');
            if (ddlAvailabilityEl) ddlAvailabilityEl.addEventListener('change', runLiveSearch);
        })();
    </script>
</asp:Content>
