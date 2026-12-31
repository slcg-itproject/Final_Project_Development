<%@ Page Title="Holiday Bungalow Availability" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="HolidayBungalow_Availability.aspx.cs" Inherits="CG_Dashboard.HolidayBungalow_Availability" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .hb-shell {
            max-width: 1260px;
            margin: 0 auto;
            padding: 1.25rem 1.25rem 3rem;
        }
        .hb-card {
            background: #ffffff;
            border: 1px solid #dbe5ee;
            border-radius: 14px;
            box-shadow: 0 6px 20px rgba(15, 49, 73, 0.06);
            overflow: hidden;
        }
        .hb-card-header {
            padding: 0.95rem 1.35rem;
            border-bottom: 1px solid #e8eff5;
            background: #f8fbfd;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 0.75rem;
        }
        .hb-card-title {
            font-size: 1.05rem;
            font-weight: 700;
            color: #10324d;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 0.55rem;
        }
        .hb-legend {
            display: flex;
            flex-wrap: wrap;
            gap: 0.65rem;
            align-items: center;
        }
        .hb-legend-pill {
            display: inline-flex;
            align-items: center;
            gap: 0.4rem;
            font-size: 0.82rem;
            font-weight: 700;
            padding: 0.32rem 0.75rem;
            border-radius: 999px;
            border: 1px solid transparent;
        }
        .hb-pill-available { background: #ecfdf5; color: #065f46; border-color: #a7f3d0; }
        .hb-pill-confirmed { background: #fef2f2; color: #991b1b; border-color: #fecaca; }
        .hb-pill-pencil { background: #fffbeb; color: #92400e; border-color: #fde68a; }
        .hb-dot {
            width: 10px;
            height: 10px;
            border-radius: 50%;
            display: inline-block;
        }
        .hb-dot-available { background: #10b981; }
        .hb-dot-confirmed { background: #ef4444; }
        .hb-dot-pencil { background: #f59e0b; }

        .hb-calendar-grid {
            width: 100%;
            border-collapse: separate;
            border-spacing: 6px;
            table-layout: fixed;
        }
        .hb-calendar-grid th {
            text-align: center;
            font-size: 0.78rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.05em;
            color: #475569;
            padding: 0.45rem 0.25rem;
        }
        .hb-day-cell {
            vertical-align: top;
            height: 108px;
            border-radius: 10px;
            border: 1px solid #e2e8f0;
            padding: 0.45rem 0.5rem;
            background: #ffffff;
            transition: box-shadow 0.15s ease, transform 0.15s ease;
        }
        .hb-day-empty {
            background: #f8fafc;
            border-color: #f1f5f9;
        }
        .hb-day-available {
            background: #f0fdf4;
            border-color: #bbf7d0;
        }
        .hb-day-confirmed {
            background: #fef2f2;
            border-color: #fca5a5;
        }
        .hb-day-pencil {
            background: #fffbeb;
            border-color: #fcd34d;
        }
        .hb-day-today {
            box-shadow: inset 0 0 0 2px #0f5275;
        }
        .hb-day-top {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 0.3rem;
        }
        .hb-day-num {
            font-weight: 700;
            font-size: 0.92rem;
            color: #0f293d;
        }
        .hb-day-badge {
            font-size: 0.68rem;
            font-weight: 700;
            padding: 0.12rem 0.42rem;
            border-radius: 999px;
            text-transform: uppercase;
        }
        .hb-badge-avail { background: #dcfce7; color: #166534; }
        .hb-badge-conf { background: #fee2e2; color: #991b1b; }
        .hb-badge-penc { background: #fef3c7; color: #92400e; }
        .hb-booking-item {
            font-size: 0.74rem;
            line-height: 1.25;
            padding: 0.22rem 0.35rem;
            border-radius: 6px;
            margin-top: 0.2rem;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            font-weight: 600;
        }
        .hb-booking-conf { background: #dc2626; color: #ffffff; }
        .hb-booking-penc { background: #d97706; color: #ffffff; }
        .hb-form .form-control {
            width: 100% !important;
            border-radius: 8px;
            border: 1px solid #cbd8e4;
            min-height: 38px;
            font-size: 0.9rem;
        }
        .hb-table th {
            background: #f4f8fb;
            color: #1a3b56;
            font-weight: 700;
            font-size: 0.78rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            border-top: none;
            border-bottom: 1px solid #dbe5ee;
            padding: 0.75rem 0.9rem;
        }
        .hb-table td {
            vertical-align: middle;
            padding: 0.75rem 0.9rem;
            font-size: 0.9rem;
        }
        .hb-bungalow-pills {
            display: flex;
            flex-wrap: wrap;
            gap: 0.5rem;
        }
        .hb-bungalow-pill {
            display: inline-flex;
            align-items: center;
            border-radius: 999px;
            font-size: 0.88rem;
            font-weight: 700;
            padding: 0.45rem 1.05rem;
            border: 1px solid #94b3cc;
            background: #f3f7fb;
            color: #1e3a52;
            cursor: pointer;
            text-decoration: none !important;
        }
        .hb-bungalow-pill:hover {
            background: #e3f0fa;
            color: #0d3b66;
        }
        .hb-bungalow-pill.active {
            background: #0f5275;
            border-color: #0f5275;
            color: #ffffff !important;
        }
        @media (max-width: 768px) {
            .hb-day-cell { height: 78px; padding: 0.3rem; }
            .hb-day-badge { display: none; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="hb-shell">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 pb-3 border-bottom">
            <div class="mb-2 mb-md-0">
                <h3 class="font-weight-bold mb-1" style="color: #0f3c58;">
                    <i class="fas fa-home text-success mr-2"></i>Holiday Bungalow Availability
                </h3>
                <p class="text-muted mb-0 small">Monthly availability calendar showing Confirmed Bookings, Pencil Bookings, and available dates.</p>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a id="lnkBack" runat="server" href="SLCG_Generals_Memos.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.84rem;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblAlert" runat="server"></asp:Label>
        </asp:Panel>

        <asp:HiddenField ID="hdnMonthStart" runat="server" />
        <asp:HiddenField ID="hdnSelectedBungalow" runat="server" Value="ALL" />

        <!-- BUNGALOW FILTER BAR -->
        <div class="hb-card mb-3">
            <div class="p-3 d-flex justify-content-start align-items-center flex-wrap" style="gap: 1rem;">
                <div class="small font-weight-bold text-uppercase text-muted mb-0">
                    <i class="fas fa-building mr-1"></i> Select Holiday Bungalow:
                </div>
                <div class="hb-bungalow-pills">
                    <asp:LinkButton ID="lnkBungalowAll" runat="server" CssClass="hb-bungalow-pill active" OnClick="BungalowFilter_Click" CommandArgument="ALL" CausesValidation="false">
                        <i class="fas fa-th-large mr-1"></i> All Bungalows
                    </asp:LinkButton>
                    <asp:Repeater ID="rptBungalowPills" runat="server" OnItemCommand="rptBungalowPills_ItemCommand">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkBungalowPill" runat="server"
                                CssClass='<%# Convert.ToString(Eval("BungalowName")) == (hdnSelectedBungalow.Value ?? "ALL") ? "hb-bungalow-pill active" : "hb-bungalow-pill" %>'
                                CommandName="SelectBungalow" CommandArgument='<%# Eval("BungalowName") %>' CausesValidation="false">
                                <i class="fas fa-home mr-1"></i> <%# Server.HtmlEncode(Convert.ToString(Eval("BungalowName"))) %>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>

        <!-- CALENDAR CARD -->
        <div class="hb-card mb-4">
            <div class="hb-card-header">
                <div class="d-flex align-items-center flex-wrap" style="gap: 0.5rem;">
                    <asp:LinkButton ID="btnPrevMonth" runat="server" CssClass="btn btn-sm btn-outline-primary font-weight-bold" OnClick="btnPrevMonth_Click" CausesValidation="false">
                        <i class="fas fa-chevron-left"></i> Prev
                    </asp:LinkButton>
                    <h4 class="mb-0 mx-2 font-weight-bold" style="color: #0f3c58; min-width: 175px; text-align: center;">
                        <asp:Label ID="lblMonthTitle" runat="server"></asp:Label>
                    </h4>
                    <asp:LinkButton ID="btnNextMonth" runat="server" CssClass="btn btn-sm btn-outline-primary font-weight-bold" OnClick="btnNextMonth_Click" CausesValidation="false">
                        Next <i class="fas fa-chevron-right"></i>
                    </asp:LinkButton>
                    <asp:LinkButton ID="btnCurrentMonth" runat="server" CssClass="btn btn-sm btn-outline-secondary font-weight-bold ml-1" OnClick="btnCurrentMonth_Click" CausesValidation="false">
                        Current Month
                    </asp:LinkButton>
                </div>

                <div class="hb-legend">
                    <span class="hb-legend-pill hb-pill-available">
                        <span class="hb-dot hb-dot-available"></span>
                        Available (<asp:Label ID="lblAvailCount" runat="server" Text="0"></asp:Label>)
                    </span>
                    <span class="hb-legend-pill hb-pill-confirmed">
                        <span class="hb-dot hb-dot-confirmed"></span>
                        Confirmed (<asp:Label ID="lblConfirmedCount" runat="server" Text="0"></asp:Label>)
                    </span>
                    <span class="hb-legend-pill hb-pill-pencil">
                        <span class="hb-dot hb-dot-pencil"></span>
                        Pencil Booking (<asp:Label ID="lblPencilCount" runat="server" Text="0"></asp:Label>)
                    </span>
                </div>
            </div>

            <div class="p-3 table-responsive">
                <asp:Literal ID="litCalendarHtml" runat="server"></asp:Literal>
            </div>
        </div>

        <div class="row">
            <!-- ADMIN: MARK / MANAGE BOOKINGS -->
            <asp:Panel ID="pnlAdminBooking" runat="server" Visible="false" CssClass="col-lg-4 mb-4">
                <div class="hb-card">
                    <div class="hb-card-header">
                        <h5 class="hb-card-title">
                            <i class="fas fa-calendar-plus text-primary"></i>
                            <asp:Label ID="lblBookingFormTitle" runat="server" Text="Mark Bungalow Booking"></asp:Label>
                        </h5>
                    </div>
                    <div class="p-3 hb-form">
                        <asp:HiddenField ID="hdnEditBookingId" runat="server" Value="0" />
                        <div class="mb-3">
                            <label class="font-weight-bold small">Booking Type <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlBookingStatus" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Confirmed Booking" Value="Confirmed" />
                                <asp:ListItem Text="Pencil Booking" Value="Pencil" />
                            </asp:DropDownList>
                        </div>
                        <div class="mb-3">
                            <label class="font-weight-bold small">Holiday Bungalow <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlBungalowName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="row">
                            <div class="col-6 mb-3">
                                <label class="font-weight-bold small">From Date <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="col-6 mb-3">
                                <label class="font-weight-bold small">To Date <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="mb-3">
                            <label class="font-weight-bold small">Booked By (Rank &amp; Name) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtBookedByName" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. Cdr A.B. Perera"></asp:TextBox>
                        </div>
                        <div class="row">
                            <div class="col-6 mb-3">
                                <label class="font-weight-bold small">Official No</label>
                                <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control" MaxLength="50" placeholder="Optional"></asp:TextBox>
                            </div>
                            <div class="col-6 mb-3">
                                <label class="font-weight-bold small">Contact No</label>
                                <asp:TextBox ID="txtContactNo" runat="server" CssClass="form-control" MaxLength="50" placeholder="Optional"></asp:TextBox>
                            </div>
                        </div>
                        <div class="mb-3">
                            <label class="font-weight-bold small">Remarks</label>
                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="300" placeholder="Optional notes"></asp:TextBox>
                        </div>
                        <div class="d-flex" style="gap: 0.5rem;">
                            <asp:Button ID="btnSaveBooking" runat="server" Text="Save Booking" CssClass="btn btn-success font-weight-bold flex-fill" OnClick="btnSaveBooking_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearBooking" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnClearBooking_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- BOOKINGS LIST FOR SELECTED MONTH -->
            <div id="divBookingsListCol" runat="server" class="col-lg-8 mb-4">
                <div class="hb-card">
                    <div class="hb-card-header">
                        <h5 class="hb-card-title">
                            <i class="fas fa-list-alt text-info"></i>
                            Bookings for <asp:Label ID="lblListMonthTitle" runat="server"></asp:Label>
                        </h5>
                        <span class="badge badge-pill px-3 py-1" style="background: #e6f2fa; color: #0f5275; font-size: 0.82rem;">
                            <asp:Label ID="lblBookingListCount" runat="server" Text="0 bookings"></asp:Label>
                        </span>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="false" CssClass="table hb-table table-hover mb-0"
                            GridLines="None" DataKeyNames="BookingID" OnRowCommand="gvBookings_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Status" ItemStyle-Width="130px">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToString(Eval("BookingStatus")) == "Confirmed" ? "hb-legend-pill hb-pill-confirmed" : "hb-legend-pill hb-pill-pencil" %>'>
                                            <span class='<%# Convert.ToString(Eval("BookingStatus")) == "Confirmed" ? "hb-dot hb-dot-confirmed" : "hb-dot hb-dot-pencil" %>'></span>
                                            <%# Convert.ToString(Eval("BookingStatus")) == "Confirmed" ? "Confirmed" : "Pencil" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Dates">
                                    <ItemTemplate>
                                        <div class="font-weight-bold text-dark">
                                            <%# Eval("FromDate", "{0:yyyy-MM-dd}") %>
                                            <%# Convert.ToDateTime(Eval("FromDate")) == Convert.ToDateTime(Eval("ToDate")) ? "" : " to " + string.Format("{0:yyyy-MM-dd}", Eval("ToDate")) %>
                                        </div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("BungalowName"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Booked By">
                                    <ItemTemplate>
                                        <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("BookedByName"))) %></div>
                                        <div class="small text-muted">
                                            <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("OfficialNo"))) ? "" : "Off No: " + Server.HtmlEncode(Convert.ToString(Eval("OfficialNo"))) %>
                                            <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("ContactNo"))) ? "" : " | Tel: " + Server.HtmlEncode(Convert.ToString(Eval("ContactNo"))) %>
                                        </div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("Remarks"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnConfirmBooking" runat="server" CommandName="ConfirmBooking" CommandArgument='<%# Eval("BookingID") %>'
                                            CssClass="btn btn-sm btn-outline-success mr-1" CausesValidation="false"
                                            Visible='<%# IsAdminUser && Convert.ToString(Eval("BookingStatus")) == "Pencil" %>'
                                            ToolTip="Confirm this Pencil Booking">
                                            Confirm
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnEditBooking" runat="server" CommandName="EditBooking" CommandArgument='<%# Eval("BookingID") %>'
                                            CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false"
                                            Visible='<%# IsAdminUser %>'>
                                            Edit
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteBooking" runat="server" CommandName="DeleteBooking" CommandArgument='<%# Eval("BookingID") %>'
                                            CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                            Visible='<%# IsAdminUser %>'
                                            OnClientClick="return confirm('Remove this booking?');">
                                            Remove
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">
                                    <i class="fas fa-calendar-check fa-2x text-success mb-2"></i>
                                    <div class="font-weight-bold text-dark">All dates are currently available</div>
                                    <div class="small">No Confirmed or Pencil bookings recorded for this month.</div>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- ADMIN ONLY: MANAGE HOLIDAY BUNGALOW CATEGORIES -->
        <asp:Panel ID="pnlManageBungalows" runat="server" Visible="false" CssClass="hb-card mb-4">
            <div class="hb-card-header">
                <h5 class="hb-card-title">
                    <i class="fas fa-cogs text-primary"></i>
                    Manage Holiday Bungalows (System Admin Only)
                </h5>
            </div>
            <div class="p-3">
                <div class="row">
                    <div class="col-lg-4 mb-3 mb-lg-0 hb-form">
                        <asp:HiddenField ID="hdnEditBungalowId" runat="server" Value="0" />
                        <div class="mb-3">
                            <label class="font-weight-bold small">Bungalow Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNewBungalowName" runat="server" CssClass="form-control" MaxLength="120" placeholder="e.g. Mirissa Bungalow"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="font-weight-bold small">Sort Order</label>
                            <asp:TextBox ID="txtNewBungalowOrder" runat="server" CssClass="form-control" TextMode="Number" Text="40"></asp:TextBox>
                        </div>
                        <div class="d-flex" style="gap: 0.5rem;">
                            <asp:Button ID="btnSaveBungalow" runat="server" Text="Add / Save Bungalow" CssClass="btn btn-primary font-weight-bold flex-fill" OnClick="btnSaveBungalow_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearBungalow" runat="server" Text="Clear" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnClearBungalow_Click" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="col-lg-8 table-responsive">
                        <asp:GridView ID="gvBungalows" runat="server" AutoGenerateColumns="false" CssClass="table hb-table table-hover mb-0"
                            GridLines="None" DataKeyNames="BungalowID" OnRowCommand="gvBungalows_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="BungalowName" HeaderText="Holiday Bungalow" ItemStyle-Font-Bold="true" />
                                <asp:BoundField DataField="SortOrder" HeaderText="Order" ItemStyle-CssClass="text-center" />
                                <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success" : "badge badge-secondary" %>'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-right text-nowrap" HeaderStyle-CssClass="text-right">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditBungalow" runat="server" CommandName="EditBungalow" CommandArgument='<%# Eval("BungalowID") %>' CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false">Edit</asp:LinkButton>
                                        <asp:LinkButton ID="btnToggleBungalow" runat="server" CommandName="ToggleBungalow" CommandArgument='<%# Eval("BungalowID") %>' CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteBungalow" runat="server" CommandName="DeleteBungalow" CommandArgument='<%# Eval("BungalowID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this Holiday Bungalow category?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
