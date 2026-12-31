using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class HolidayBungalow_Availability : Page
    {
        private static readonly object SchemaLock = new object();
        private static bool schemaVerified;

        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["CGDash"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                    throw new ConfigurationErrorsException("The CGDash database connection string is not configured.");
                return setting.ConnectionString;
            }
        }

        protected bool IsIndividualView
        {
            get
            {
                return string.Equals(Request.QueryString["from"], "individual", StringComparison.OrdinalIgnoreCase);
            }
        }

        protected bool IsSystemAdminOnly
        {
            get
            {
                if (IsIndividualView) return false;
                return AccessControlService.IsAdministratorForCurrentUser();
            }
        }

        protected bool IsAdminUser
        {
            get
            {
                if (IsIndividualView) return false;
                return AccessControlService.HasFeatureGrant("/HolidayBungalow_Admin") ||
                       AccessControlService.HasAccess("/CoastGuardGenerals_Upload.aspx") ||
                       AccessControlService.IsAdministratorForCurrentUser();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            EnsureSchema();

            bool isAdmin = IsAdminUser;
            bool isSysAdmin = IsSystemAdminOnly;
            pnlAdminBooking.Visible = isAdmin;
            pnlManageBungalows.Visible = isSysAdmin;
            divBookingsListCol.Attributes["class"] = isAdmin ? "col-lg-8 mb-4" : "col-12 mb-4";
            if (lnkBack != null)
            {
                lnkBack.HRef = IsIndividualView ? "Individual_Portal_Quick_Access.aspx" : "SLCG_Generals_Memos.aspx";
            }

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                DateTime today = DateTime.Today;
                DateTime monthStart = new DateTime(today.Year, today.Month, 1);
                hdnMonthStart.Value = monthStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                txtFromDate.Text = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtToDate.Text = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                LoadBungalowOptions();
                RenderCalendarAndBookings();
            }
        }

        private DateTime GetDisplayedMonth()
        {
            DateTime parsed;
            if (DateTime.TryParseExact(hdnMonthStart.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return new DateTime(parsed.Year, parsed.Month, 1);
            DateTime today = DateTime.Today;
            return new DateTime(today.Year, today.Month, 1);
        }

        protected void btnPrevMonth_Click(object sender, EventArgs e)
        {
            HideAlert();
            DateTime m = GetDisplayedMonth().AddMonths(-1);
            hdnMonthStart.Value = m.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            RenderCalendarAndBookings();
        }

        protected void btnNextMonth_Click(object sender, EventArgs e)
        {
            HideAlert();
            DateTime m = GetDisplayedMonth().AddMonths(1);
            hdnMonthStart.Value = m.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            RenderCalendarAndBookings();
        }

        protected void btnCurrentMonth_Click(object sender, EventArgs e)
        {
            HideAlert();
            DateTime today = DateTime.Today;
            DateTime m = new DateTime(today.Year, today.Month, 1);
            hdnMonthStart.Value = m.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            RenderCalendarAndBookings();
        }

        protected void BungalowFilter_Click(object sender, EventArgs e)
        {
            HideAlert();
            var btn = sender as LinkButton;
            string selected = btn != null ? (btn.CommandArgument ?? "ALL") : "ALL";
            ApplySelectedBungalowFilter(selected);
        }

        protected void rptBungalowPills_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "SelectBungalow") return;
            HideAlert();
            string selected = Convert.ToString(e.CommandArgument);
            if (string.IsNullOrWhiteSpace(selected)) selected = "ALL";
            ApplySelectedBungalowFilter(selected);
        }

        private void ApplySelectedBungalowFilter(string selected)
        {
            hdnSelectedBungalow.Value = selected;
            if (selected != "ALL" && ddlBungalowName.Items.FindByValue(selected) != null)
            {
                ddlBungalowName.SelectedValue = selected;
            }
            LoadBungalowOptions();
            RenderCalendarAndBookings();
        }

        private void LoadBungalowOptions()
        {
            string prevDdl = ddlBungalowName.SelectedValue;
            DataTable dtActive = new DataTable();
            DataTable dtAll = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (var da = new SqlDataAdapter("SELECT BungalowID, BungalowName, SortOrder, IsActive FROM dbo.SLCG_Holiday_Bungalows WHERE IsActive = 1 ORDER BY SortOrder, BungalowName;", con))
                    da.Fill(dtActive);
                if (IsSystemAdminOnly)
                {
                    using (var daAll = new SqlDataAdapter("SELECT BungalowID, BungalowName, SortOrder, IsActive FROM dbo.SLCG_Holiday_Bungalows ORDER BY SortOrder, BungalowName;", con))
                        daAll.Fill(dtAll);
                }
            }

            rptBungalowPills.DataSource = dtActive;
            rptBungalowPills.DataBind();

            ddlBungalowName.Items.Clear();
            foreach (DataRow r in dtActive.Rows)
            {
                string bn = Convert.ToString(r["BungalowName"]);
                ddlBungalowName.Items.Add(new ListItem(bn, bn));
            }
            if (!string.IsNullOrEmpty(prevDdl) && ddlBungalowName.Items.FindByValue(prevDdl) != null)
                ddlBungalowName.SelectedValue = prevDdl;
            else if (hdnSelectedBungalow.Value != "ALL" && ddlBungalowName.Items.FindByValue(hdnSelectedBungalow.Value) != null)
                ddlBungalowName.SelectedValue = hdnSelectedBungalow.Value;

            if (IsSystemAdminOnly)
            {
                gvBungalows.DataSource = dtAll;
                gvBungalows.DataBind();
            }
        }

        private void RenderCalendarAndBookings()
        {
            DateTime monthStart = GetDisplayedMonth();
            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);
            string selectedBungalow = string.IsNullOrEmpty(hdnSelectedBungalow.Value) ? "ALL" : hdnSelectedBungalow.Value;
            lnkBungalowAll.CssClass = selectedBungalow == "ALL" ? "hb-bungalow-pill active" : "hb-bungalow-pill";

            string monthTitle = monthStart.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
            lblMonthTitle.Text = selectedBungalow == "ALL" ? monthTitle : monthTitle + " — " + selectedBungalow;
            lblListMonthTitle.Text = lblMonthTitle.Text;

            DataTable dt = LoadMonthBookings(monthStart, monthEnd, selectedBungalow);
            gvBookings.DataSource = dt;
            gvBookings.DataBind();
            lblBookingListCount.Text = dt.Rows.Count == 1 ? "1 booking" : dt.Rows.Count + " bookings";

            int daysInMonth = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);
            var dayBookings = new Dictionary<int, List<DataRow>>();
            for (int d = 1; d <= daysInMonth; d++)
                dayBookings[d] = new List<DataRow>();

            foreach (DataRow row in dt.Rows)
            {
                DateTime from = Convert.ToDateTime(row["FromDate"]).Date;
                DateTime to = Convert.ToDateTime(row["ToDate"]).Date;
                DateTime start = from < monthStart ? monthStart : from;
                DateTime end = to > monthEnd ? monthEnd : to;
                for (DateTime cur = start; cur <= end; cur = cur.AddDays(1))
                {
                    dayBookings[cur.Day].Add(row);
                }
            }

            int availDays = 0;
            int confirmedDays = 0;
            int pencilDays = 0;

            var sb = new StringBuilder();
            sb.Append("<table class=\"hb-calendar-grid\">");
            sb.Append("<thead><tr><th>Sun</th><th>Mon</th><th>Tue</th><th>Wed</th><th>Thu</th><th>Fri</th><th>Sat</th></tr></thead>");
            sb.Append("<tbody><tr>");

            int firstDow = (int)monthStart.DayOfWeek;
            for (int i = 0; i < firstDow; i++)
            {
                sb.Append("<td class=\"hb-day-cell hb-day-empty\"></td>");
            }

            DateTime today = DateTime.Today;
            int col = firstDow;
            for (int d = 1; d <= daysInMonth; d++)
            {
                if (col == 7)
                {
                    sb.Append("</tr><tr>");
                    col = 0;
                }

                List<DataRow> list = dayBookings[d];
                bool hasConfirmed = false;
                bool hasPencil = false;
                foreach (var r in list)
                {
                    string st = Convert.ToString(r["BookingStatus"]);
                    if (string.Equals(st, "Confirmed", StringComparison.OrdinalIgnoreCase))
                        hasConfirmed = true;
                    else
                        hasPencil = true;
                }

                string cellClass;
                string badgeHtml;
                if (hasConfirmed)
                {
                    cellClass = "hb-day-cell hb-day-confirmed";
                    badgeHtml = "<span class=\"hb-day-badge hb-badge-conf\">Confirmed</span>";
                    confirmedDays++;
                }
                else if (hasPencil)
                {
                    cellClass = "hb-day-cell hb-day-pencil";
                    badgeHtml = "<span class=\"hb-day-badge hb-badge-penc\">Pencil</span>";
                    pencilDays++;
                }
                else
                {
                    cellClass = "hb-day-cell hb-day-available";
                    badgeHtml = "<span class=\"hb-day-badge hb-badge-avail\">Available</span>";
                    availDays++;
                }

                DateTime cellDate = new DateTime(monthStart.Year, monthStart.Month, d);
                if (cellDate == today)
                    cellClass += " hb-day-today";

                sb.AppendFormat("<td class=\"{0}\">", cellClass);
                sb.Append("<div class=\"hb-day-top\">");
                sb.AppendFormat("<span class=\"hb-day-num\">{0}</span>{1}", d, badgeHtml);
                sb.Append("</div>");

                int shown = 0;
                foreach (var r in list)
                {
                    if (shown >= 2)
                    {
                        sb.AppendFormat("<div class=\"small text-muted font-weight-bold\">+{0} more</div>", list.Count - 2);
                        break;
                    }
                    string st = Convert.ToString(r["BookingStatus"]);
                    string name = HttpUtility.HtmlEncode(Convert.ToString(r["BookedByName"]));
                    string bName = Convert.ToString(r["BungalowName"]);
                    string label = selectedBungalow == "ALL"
                        ? HttpUtility.HtmlEncode(bName + ": ") + name
                        : name;
                    string itemCls = string.Equals(st, "Confirmed", StringComparison.OrdinalIgnoreCase)
                        ? "hb-booking-item hb-booking-conf"
                        : "hb-booking-item hb-booking-penc";
                    sb.AppendFormat("<div class=\"{0}\" title=\"{1} - {2} ({3})\">{4}</div>", itemCls, HttpUtility.HtmlEncode(bName), name, HttpUtility.HtmlEncode(st), label);
                    shown++;
                }

                sb.Append("</td>");
                col++;
            }

            while (col > 0 && col < 7)
            {
                sb.Append("<td class=\"hb-day-cell hb-day-empty\"></td>");
                col++;
            }

            sb.Append("</tr></tbody></table>");
            litCalendarHtml.Text = sb.ToString();

            lblAvailCount.Text = availDays.ToString(CultureInfo.InvariantCulture);
            lblConfirmedCount.Text = confirmedDays.ToString(CultureInfo.InvariantCulture);
            lblPencilCount.Text = pencilDays.ToString(CultureInfo.InvariantCulture);
        }

        private static DataTable LoadMonthBookings(DateTime monthStart, DateTime monthEnd, string bungalowFilter)
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT BookingID, BungalowName, FromDate, ToDate, BookingStatus, BookedByName, OfficialNo, ContactNo, Remarks
FROM dbo.SLCG_Bungalow_Bookings
WHERE FromDate <= @MonthEnd AND ToDate >= @MonthStart
  AND (@Bungalow = N'ALL' OR BungalowName = @Bungalow)
ORDER BY FromDate ASC, BungalowName ASC, CASE WHEN BookingStatus = N'Confirmed' THEN 0 ELSE 1 END, BookingID ASC;", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@MonthStart", SqlDbType.Date).Value = monthStart.Date;
                cmd.Parameters.Add("@MonthEnd", SqlDbType.Date).Value = monthEnd.Date;
                cmd.Parameters.Add("@Bungalow", SqlDbType.NVarChar, 120).Value = string.IsNullOrEmpty(bungalowFilter) ? "ALL" : bungalowFilter;
                da.Fill(dt);
            }
            return dt;
        }

        protected void btnSaveBooking_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsAdminUser)
            {
                ShowAlert("You do not have permission to mark or modify bookings.", false);
                return;
            }

            string status = ddlBookingStatus.SelectedValue == "Pencil" ? "Pencil" : "Confirmed";
            string bungalow = ddlBungalowName.SelectedValue;
            if (string.IsNullOrEmpty(bungalow)) bungalow = "Neraly";

            DateTime fromDate, toDate;
            if (!DateTime.TryParseExact((txtFromDate.Text ?? string.Empty).Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate) ||
                !DateTime.TryParseExact((txtToDate.Text ?? string.Empty).Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate))
            {
                ShowAlert("Please select valid From and To dates.", false);
                return;
            }
            if (toDate < fromDate)
            {
                ShowAlert("To Date cannot be earlier than From Date.", false);
                return;
            }

            string bookedBy = (txtBookedByName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(bookedBy))
            {
                ShowAlert("Please enter Booked By (Rank & Name).", false);
                return;
            }

            int editId;
            int.TryParse(hdnEditBookingId.Value, out editId);
            string nic = Convert.ToString(Session["NIC_Number"]);
            string actorName = Convert.ToString(Session["Full_Name"] ?? Session["Login_ID"] ?? nic);
            string offNo = (txtOfficialNo.Text ?? string.Empty).Trim();
            string contactNo = (txtContactNo.Text ?? string.Empty).Trim();
            string remarks = (txtRemarks.Text ?? string.Empty).Trim();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                if (status == "Confirmed")
                {
                    using (var chk = new SqlCommand(@"
SELECT TOP 1 BookedByName, FromDate, ToDate
FROM dbo.SLCG_Bungalow_Bookings
WHERE BookingStatus = N'Confirmed'
  AND BungalowName = @Bungalow
  AND BookingID <> @EditId
  AND FromDate <= @ToDate
  AND ToDate >= @FromDate;", con))
                    {
                        chk.Parameters.Add("@Bungalow", SqlDbType.NVarChar, 120).Value = bungalow;
                        chk.Parameters.Add("@EditId", SqlDbType.Int).Value = editId;
                        chk.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
                        chk.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;
                        using (var r = chk.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                string existing = Convert.ToString(r["BookedByName"]);
                                DateTime ef = Convert.ToDateTime(r["FromDate"]);
                                DateTime et = Convert.ToDateTime(r["ToDate"]);
                                ShowAlert($"Selected dates overlap an existing Confirmed booking ({HttpUtility.HtmlEncode(existing)}: {ef:yyyy-MM-dd} to {et:yyyy-MM-dd}).", false);
                                RenderCalendarAndBookings();
                                return;
                            }
                        }
                    }
                }

                string sql = editId > 0
                    ? @"UPDATE dbo.SLCG_Bungalow_Bookings
                        SET BungalowName = @Bungalow, FromDate = @FromDate, ToDate = @ToDate, BookingStatus = @Status,
                            BookedByName = @BookedBy, OfficialNo = @OffNo, ContactNo = @Contact, Remarks = @Remarks,
                            ModifiedByName = @ActorName, ModifiedUtc = SYSUTCDATETIME()
                        WHERE BookingID = @EditId;"
                    : @"INSERT INTO dbo.SLCG_Bungalow_Bookings
                            (BungalowName, FromDate, ToDate, BookingStatus, BookedByName, OfficialNo, ContactNo, Remarks, CreatedByNIC, CreatedByName)
                        VALUES
                            (@Bungalow, @FromDate, @ToDate, @Status, @BookedBy, @OffNo, @Contact, @Remarks, @ActorNic, @ActorName);";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Bungalow", SqlDbType.NVarChar, 120).Value = bungalow;
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                    cmd.Parameters.Add("@BookedBy", SqlDbType.NVarChar, 150).Value = bookedBy;
                    cmd.Parameters.Add("@OffNo", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(offNo) ? (object)DBNull.Value : offNo;
                    cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(contactNo) ? (object)DBNull.Value : contactNo;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 300).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                    cmd.Parameters.Add("@ActorNic", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(nic) ? (object)DBNull.Value : nic;
                    cmd.Parameters.Add("@ActorName", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(actorName) ? (object)DBNull.Value : actorName;
                    if (editId > 0) cmd.Parameters.Add("@EditId", SqlDbType.Int).Value = editId;
                    cmd.ExecuteNonQuery();
                }
            }

            hdnMonthStart.Value = new DateTime(fromDate.Year, fromDate.Month, 1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ClearBookingForm();
            RenderCalendarAndBookings();
            ShowAlert("Booking saved successfully.", true);
        }

        protected void btnClearBooking_Click(object sender, EventArgs e)
        {
            HideAlert();
            ClearBookingForm();
            RenderCalendarAndBookings();
        }

        private void ClearBookingForm()
        {
            hdnEditBookingId.Value = "0";
            lblBookingFormTitle.Text = "Mark Bungalow Booking";
            ddlBookingStatus.SelectedValue = "Confirmed";
            string sel = hdnSelectedBungalow.Value;
            if (!string.IsNullOrEmpty(sel) && sel != "ALL" && ddlBungalowName.Items.FindByValue(sel) != null)
                ddlBungalowName.SelectedValue = sel;
            else
                ddlBungalowName.SelectedIndex = 0;
            txtBookedByName.Text = string.Empty;
            txtOfficialNo.Text = string.Empty;
            txtContactNo.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideAlert();
            if (!IsAdminUser)
            {
                ShowAlert("You do not have permission to modify bookings.", false);
                return;
            }

            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            string actorName = Convert.ToString(Session["Full_Name"] ?? Session["Login_ID"] ?? Session["NIC_Number"]);

            if (e.CommandName == "EditBooking")
            {
                using (var con = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("SELECT * FROM dbo.SLCG_Bungalow_Bookings WHERE BookingID = @id;", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    con.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            hdnEditBookingId.Value = Convert.ToString(id);
                            lblBookingFormTitle.Text = "Edit Bungalow Booking";
                            string st = Convert.ToString(r["BookingStatus"]);
                            ddlBookingStatus.SelectedValue = st == "Pencil" ? "Pencil" : "Confirmed";
                            string bn = Convert.ToString(r["BungalowName"]);
                            if (ddlBungalowName.Items.FindByValue(bn) != null)
                                ddlBungalowName.SelectedValue = bn;
                            txtFromDate.Text = Convert.ToDateTime(r["FromDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            txtToDate.Text = Convert.ToDateTime(r["ToDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            txtBookedByName.Text = Convert.ToString(r["BookedByName"]);
                            txtOfficialNo.Text = Convert.ToString(r["OfficialNo"]);
                            txtContactNo.Text = Convert.ToString(r["ContactNo"]);
                            txtRemarks.Text = Convert.ToString(r["Remarks"]);
                        }
                    }
                }
                RenderCalendarAndBookings();
                return;
            }

            if (e.CommandName == "ConfirmBooking")
            {
                using (var con = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand(@"
UPDATE dbo.SLCG_Bungalow_Bookings
SET BookingStatus = N'Confirmed', ModifiedByName = @Actor, ModifiedUtc = SYSUTCDATETIME()
WHERE BookingID = @id;", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Actor", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(actorName) ? (object)DBNull.Value : actorName;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                RenderCalendarAndBookings();
                ShowAlert("Pencil booking marked as Confirmed.", true);
                return;
            }

            if (e.CommandName == "DeleteBooking")
            {
                using (var con = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("DELETE FROM dbo.SLCG_Bungalow_Bookings WHERE BookingID = @id;", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                if (hdnEditBookingId.Value == Convert.ToString(id)) ClearBookingForm();
                RenderCalendarAndBookings();
                ShowAlert("Booking removed.", true);
            }
        }

        protected void btnSaveBungalow_Click(object sender, EventArgs e)
        {
            HideAlert();
            if (!IsSystemAdminOnly)
            {
                ShowAlert("Only System Administrators can add or edit Holiday Bungalow categories.", false);
                return;
            }

            string name = (txtNewBungalowName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert("Please enter a Bungalow Name.", false);
                return;
            }

            int sortOrder;
            if (!int.TryParse((txtNewBungalowOrder.Text ?? string.Empty).Trim(), out sortOrder))
                sortOrder = 40;

            int editId;
            int.TryParse(hdnEditBungalowId.Value, out editId);
            string actor = Convert.ToString(Session["Full_Name"] ?? Session["Login_ID"] ?? Session["NIC_Number"]);

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string sql = editId > 0
                        ? "UPDATE dbo.SLCG_Holiday_Bungalows SET BungalowName = @name, SortOrder = @sort WHERE BungalowID = @id;"
                        : "INSERT INTO dbo.SLCG_Holiday_Bungalows (BungalowName, SortOrder, IsActive, CreatedByName) VALUES (@name, @sort, 1, @actor);";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
                        cmd.Parameters.Add("@sort", SqlDbType.Int).Value = sortOrder;
                        cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(actor) ? (object)DBNull.Value : actor;
                        if (editId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = editId;
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearBungalowForm();
                LoadBungalowOptions();
                RenderCalendarAndBookings();
                ShowAlert("Holiday Bungalow saved.", true);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowAlert("A Holiday Bungalow with that name already exists.", false);
            }
        }

        protected void btnClearBungalow_Click(object sender, EventArgs e)
        {
            HideAlert();
            ClearBungalowForm();
        }

        private void ClearBungalowForm()
        {
            hdnEditBungalowId.Value = "0";
            txtNewBungalowName.Text = string.Empty;
            txtNewBungalowOrder.Text = "40";
        }

        protected void gvBungalows_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            HideAlert();
            if (!IsSystemAdminOnly)
            {
                ShowAlert("Only System Administrators can modify Holiday Bungalow categories.", false);
                return;
            }

            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                if (e.CommandName == "EditBungalow")
                {
                    using (var cmd = new SqlCommand("SELECT BungalowID, BungalowName, SortOrder FROM dbo.SLCG_Holiday_Bungalows WHERE BungalowID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hdnEditBungalowId.Value = Convert.ToString(id);
                                txtNewBungalowName.Text = Convert.ToString(r["BungalowName"]);
                                txtNewBungalowOrder.Text = Convert.ToString(r["SortOrder"]);
                            }
                        }
                    }
                    return;
                }
                else if (e.CommandName == "ToggleBungalow")
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.SLCG_Holiday_Bungalows SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE BungalowID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    ShowAlert("Holiday Bungalow status updated.", true);
                }
                else if (e.CommandName == "DeleteBungalow")
                {
                    using (var cmd = new SqlCommand("DELETE FROM dbo.SLCG_Holiday_Bungalows WHERE BungalowID = @id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    if (hdnEditBungalowId.Value == Convert.ToString(id)) ClearBungalowForm();
                    ShowAlert("Holiday Bungalow deleted.", true);
                }
            }

            LoadBungalowOptions();
            RenderCalendarAndBookings();
        }

        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = isSuccess ? "alert alert-success shadow-sm mb-3" : "alert alert-danger shadow-sm mb-3";
            lblAlert.Text = message;
        }

        private void HideAlert()
        {
            pnlAlert.Visible = false;
            lblAlert.Text = string.Empty;
        }

        private static void EnsureSchema()
        {
            if (schemaVerified) return;
            lock (SchemaLock)
            {
                if (schemaVerified) return;
                using (var connection = new SqlConnection(ConnectionString))
                using (var command = new SqlCommand(@"
IF OBJECT_ID('dbo.SLCG_Bungalow_Bookings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Bungalow_Bookings (
        BookingID INT IDENTITY(1,1) PRIMARY KEY,
        BungalowName NVARCHAR(120) NOT NULL CONSTRAINT DF_SLCG_Bungalow_Name DEFAULT (N'SLCG Holiday Bungalow'),
        FromDate DATE NOT NULL,
        ToDate DATE NOT NULL,
        BookingStatus NVARCHAR(30) NOT NULL,
        BookedByName NVARCHAR(150) NOT NULL,
        OfficialNo NVARCHAR(50) NULL,
        ContactNo NVARCHAR(50) NULL,
        Remarks NVARCHAR(300) NULL,
        CreatedByNIC NVARCHAR(50) NULL,
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Bungalow_Created DEFAULT SYSUTCDATETIME(),
        ModifiedByName NVARCHAR(150) NULL,
        ModifiedUtc DATETIME2 NULL
    );
    CREATE INDEX IX_SLCG_Bungalow_Dates ON dbo.SLCG_Bungalow_Bookings (FromDate, ToDate);
END;
IF OBJECT_ID('dbo.SLCG_Holiday_Bungalows', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Holiday_Bungalows (
        BungalowID INT IDENTITY(1,1) PRIMARY KEY,
        BungalowName NVARCHAR(120) NOT NULL CONSTRAINT UQ_SLCG_Holiday_BungalowName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_SLCG_Holiday_BungalowSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_SLCG_Holiday_BungalowActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Holiday_BungalowCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.SLCG_Holiday_Bungalows (BungalowName, SortOrder, IsActive, CreatedByName)
    VALUES (N'Neraly', 10, 1, N'system'), (N'Kethaki', 20, 1, N'system'), (N'Oluvil', 30, 1, N'system');
END;", connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                schemaVerified = true;
            }
        }
    }
}
