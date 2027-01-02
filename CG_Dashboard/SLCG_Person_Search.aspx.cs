using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_Person_Search : System.Web.UI.Page
    {
        private string HrmsConnectionString =>
            BarDatabaseHelper.GetHrmsConnectionString(3)
            ?? ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString
            ?? string.Empty;

        protected bool CanEditPersonnel =>
            SLCG_User_Registration_Quick_Access.CanUseFeature(Session["NIC_Number"] as string, "edit_person");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ajax"]))
                {
                    Response.Clear();
                    Response.StatusCode = 401;
                    Response.ContentType = "application/json; charset=utf-8";
                    Response.Write("{\"error\":\"Unauthorized\"}");
                    Response.Flush();
                    Response.SuppressContent = true;
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "search"))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string ajaxMode = Request.QueryString["ajax"];
            if (string.Equals(ajaxMode, "1", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxSearch();
                return;
            }
            if (string.Equals(ajaxMode, "detail", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxDetail();
                return;
            }

            if (!IsPostBack)
            {
                LoadBases();
                BindPersonnel();

                string editNic = (Request.QueryString["editNic"] ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(editNic) && CanEditPersonnel)
                {
                    OpenEditModal(editNic);
                }
            }
        }

        private void HandleAjaxSearch()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();
            string search = (Request.QueryString["q"] ?? string.Empty).Trim();
            string category = (Request.QueryString["cat"] ?? string.Empty).Trim();
            string baseShip = (Request.QueryString["base"] ?? string.Empty).Trim();
            string avail = (Request.QueryString["avail"] ?? string.Empty).Trim();

            try
            {
                var dt = QueryPersonnelTable(search, category, baseShip, avail);
                var rows = new List<Dictionary<string, string>>(dt.Rows.Count);
                foreach (DataRow r in dt.Rows)
                {
                    rows.Add(new Dictionary<string, string>
                    {
                        { "NATIONAL_ID", Convert.ToString(r["NATIONAL_ID"]) },
                        { "OFFICIAL_NO_Navy", Convert.ToString(r["OFFICIAL_NO_Navy"]) },
                        { "PersonType", Convert.ToString(r["PersonType"]) },
                        { "RANK_RATE", Convert.ToString(r["RANK_RATE"]) },
                        { "NAME_initial", Convert.ToString(r["NAME_initial"]) },
                        { "FIRST_NAME", Convert.ToString(r["FIRST_NAME"]) },
                        { "NAME_surname", Convert.ToString(r["NAME_surname"]) },
                        { "FULL_NAME", Convert.ToString(r["FULL_NAME"]) },
                        { "BASE", Convert.ToString(r["BASE"]) }
                    });
                }
                Response.Write(serializer.Serialize(new { ok = true, count = rows.Count, rows = rows }));
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private void HandleAjaxDetail()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();
            string nic = (Request.QueryString["nic"] ?? string.Empty).Trim();

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT TOP 1
    NATIONAL_ID, NIC_OLD, OFFICIAL_NO_Navy, PersonType, RANK_RATE,
    NAME_initial, FIRST_NAME, NAME_surname, FULL_NAME, GENDER, BASE, AVAILABILITY,
    DATE_OF_BIRTH, BLOOD_GROUP, HEIGHT, EYE_COLOR, IdentificationMarks,
    PERMANENT_ADDRESS, NEAREST_TOWN, EMAIL_ADDRESS, PHOTO_PATH, HRMS_PHOTO,
    COALESCE(NULLIF(LTRIM(RTRIM(CONTACT_NUMBERS)), ''), NULLIF(LTRIM(RTRIM(mobile)), ''), NULLIF(LTRIM(RTRIM(PERMANENT_TELEPHONE)), '')) AS AllContacts
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            var detail = new Dictionary<string, string>
                            {
                                { "category", FormatVal(rdr["PersonType"]) },
                                { "rankRate", FormatVal(rdr["RANK_RATE"]) },
                                { "sln", FormatVal(rdr["OFFICIAL_NO_Navy"]) },
                                { "initials", FormatVal(rdr["NAME_initial"]) },
                                { "firstName", FormatVal(rdr["FIRST_NAME"]) },
                                { "surname", FormatVal(rdr["NAME_surname"]) },
                                { "fullName", FormatVal(rdr["FULL_NAME"]) },
                                { "nic", FormatVal(rdr["NATIONAL_ID"]) },
                                { "nicOld", FormatVal(rdr["NIC_OLD"]) },
                                { "gender", FormatVal(rdr["GENDER"]) },
                                { "baseShip", FormatVal(rdr["BASE"]) },
                                { "dob", rdr["DATE_OF_BIRTH"] == DBNull.Value ? "-" : Convert.ToDateTime(rdr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd") },
                                { "blood", FormatVal(rdr["BLOOD_GROUP"]) },
                                { "height", rdr["HEIGHT"] == DBNull.Value ? "-" : Convert.ToString(rdr["HEIGHT"]) },
                                { "eye", FormatVal(rdr["EYE_COLOR"]) },
                                { "mark", FormatVal(rdr["IdentificationMarks"]) },
                                { "address", FormatVal(rdr["PERMANENT_ADDRESS"]) },
                                { "contacts", FormatVal(rdr["AllContacts"]) },
                                { "nearestTown", FormatVal(rdr["NEAREST_TOWN"]) },
                                { "email", FormatVal(rdr["EMAIL_ADDRESS"]) },
                                { "photoDataUri", ResolvePhotoDataUri(rdr["PHOTO_PATH"], rdr["HRMS_PHOTO"]) }
                            };
                            Response.Write(serializer.Serialize(new { ok = true, detail = detail }));
                            Response.Flush();
                            Response.SuppressContent = true;
                            Context.ApplicationInstance.CompleteRequest();
                            return;
                        }
                    }
                }
                Response.Write(serializer.Serialize(new { ok = false, error = "Record not found." }));
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadBases()
        {
            ddlBaseShip.Items.Clear();
            ddlBaseShip.Items.Add(new ListItem("All Bases / Ships", ""));
            string connStr = HrmsConnectionString;
            if (string.IsNullOrWhiteSpace(connStr)) return;

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT Base_NAME FROM dbo.Base ORDER BY Base_NAME;", con))
                {
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string baseName = Convert.ToString(rdr["Base_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(baseName))
                            {
                                ddlBaseShip.Items.Add(new ListItem(baseName, baseName));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblHrmsStatus.Text = "SLCG_HRMS Error";
                ShowStatus("Error loading Bases/Ships: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        private DataTable QueryPersonnelTable(string search, string category, string baseShip, string availability = "")
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(HrmsConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT TOP 100
    ISNULL(NATIONAL_ID, '') AS NATIONAL_ID,
    ISNULL(OFFICIAL_NO_Navy, '') AS OFFICIAL_NO_Navy,
    ISNULL(PersonType, '') AS PersonType,
    ISNULL(RANK_RATE, '') AS RANK_RATE,
    ISNULL(NAME_initial, '') AS NAME_initial,
    ISNULL(FIRST_NAME, '') AS FIRST_NAME,
    ISNULL(NAME_surname, '') AS NAME_surname,
    ISNULL(FULL_NAME, '') AS FULL_NAME,
    ISNULL(BASE, '') AS BASE
FROM dbo.SLCG_Person
WHERE (@Category = '' OR UPPER(LTRIM(RTRIM(ISNULL(PersonType, '')))) = @Category)
  AND (@BaseShip = '' OR UPPER(LTRIM(RTRIM(ISNULL(BASE, '')))) = UPPER(@BaseShip))
  AND (@Availability = ''
       OR (@Availability = 'ACTIVE' AND UPPER(LTRIM(RTRIM(ISNULL(AVAILABILITY, '')))) IN ('ON STATION', 'ACTIVE', 'AVAILABLE'))
       OR (@Availability = 'INACTIVE' AND UPPER(LTRIM(RTRIM(ISNULL(AVAILABILITY, '')))) NOT IN ('ON STATION', 'ACTIVE', 'AVAILABLE')))
  AND (@Search = ''
       OR NATIONAL_ID LIKE '%' + @Search + '%'
       OR ISNULL(NIC_OLD, '') LIKE '%' + @Search + '%'
       OR ISNULL(OFFICIAL_NO_Navy, '') LIKE '%' + @Search + '%'
       OR ISNULL(NAME_initial, '') LIKE '%' + @Search + '%'
       OR ISNULL(FIRST_NAME, '') LIKE '%' + @Search + '%'
       OR ISNULL(NAME_surname, '') LIKE '%' + @Search + '%'
       OR ISNULL(FULL_NAME, '') LIKE '%' + @Search + '%')
ORDER BY NATIONAL_ID DESC;", con))
            {
                cmd.Parameters.AddWithValue("@Category", category ?? string.Empty);
                cmd.Parameters.AddWithValue("@BaseShip", baseShip ?? string.Empty);
                cmd.Parameters.AddWithValue("@Availability", (availability ?? string.Empty).Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@Search", search ?? string.Empty);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        private void BindPersonnel()
        {
            string connStr = HrmsConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                lblHrmsStatus.Text = "SLCG_HRMS Disconnected";
                ShowStatus("SLCG_HRMS connection string is not configured.", false);
                return;
            }

            string search = (txtSearch.Text ?? string.Empty).Trim();
            string category = (ddlCategory.SelectedValue ?? string.Empty).Trim();
            string baseShip = (ddlBaseShip.SelectedValue ?? string.Empty).Trim();
            string avail = (ddlAvailability.SelectedValue ?? string.Empty).Trim();

            try
            {
                var dt = QueryPersonnelTable(search, category, baseShip, avail);
                gvPersonnel.DataSource = dt;
                gvPersonnel.DataBind();
                lblResultCount.Text = dt.Rows.Count + (dt.Rows.Count == 100 ? "+ records (Top 100)" : " records");
                lblHrmsStatus.Text = "SLCG_HRMS Connected";
            }
            catch (Exception ex)
            {
                lblHrmsStatus.Text = "SLCG_HRMS Error";
                ShowStatus("Error searching personnel: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            HideStatus();
            BindPersonnel();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            if (ddlCategory.Items.Count > 0) ddlCategory.SelectedIndex = 0;
            if (ddlAvailability.Items.Count > 0) ddlAvailability.SelectedIndex = 0;
            if (ddlBaseShip.Items.Count > 0) ddlBaseShip.SelectedIndex = 0;
            HideStatus();
            BindPersonnel();
        }

        protected void gvPersonnel_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string targetNic = Convert.ToString(e.CommandArgument);
            if (e.CommandName == "ViewPerson")
            {
                LoadPersonDetails(targetNic);
            }
            else if (e.CommandName == "EditPerson")
            {
                if (!CanEditPersonnel)
                {
                    ShowStatus("You do not have permission to edit personnel records.", false);
                    return;
                }
                OpenEditModal(targetNic);
            }
        }

        protected void ddlEditCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEditRankRate(ddlEditCategory.SelectedValue);
        }

        private void LoadEditLookups(string category)
        {
            LoadEditRankRate(category);
            ddlEditBase.Items.Clear();
            ddlEditBase.Items.Add(new ListItem("-- Select Base / Ship --", ""));
            ddlEditBlood.Items.Clear();
            ddlEditBlood.Items.Add(new ListItem("-- Select Blood Group --", ""));

            using (var con = new SqlConnection(HrmsConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT Base_NAME FROM dbo.Base ORDER BY Base_NAME;", con))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string b = Convert.ToString(rdr["Base_NAME"])?.Trim();
                        if (!string.IsNullOrEmpty(b)) ddlEditBase.Items.Add(new ListItem(b, b));
                    }
                }
                using (var cmd = new SqlCommand("SELECT BLOOD_GROOP_NAME FROM dbo.BLOOD_GROOP ORDER BY BLOOD_GROOP_CODE;", con))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string bg = Convert.ToString(rdr["BLOOD_GROOP_NAME"])?.Trim();
                        if (!string.IsNullOrEmpty(bg)) ddlEditBlood.Items.Add(new ListItem(bg, bg));
                    }
                }
            }
        }

        private void LoadEditRankRate(string category)
        {
            bool isOfficer = string.Equals((category ?? string.Empty).Trim(), "OFFICER", StringComparison.OrdinalIgnoreCase);
            ddlEditRankRate.Items.Clear();
            ddlEditRankRate.Items.Add(new ListItem(isOfficer ? "-- Select Rank --" : "-- Select Rate --", ""));
            string sql = isOfficer
                ? "SELECT Rank_NAME AS Val FROM dbo.ORank ORDER BY Rank_CODE;"
                : "SELECT Rate_NAME AS Val FROM dbo.SRate ORDER BY Rate_CODE;";

            using (var con = new SqlConnection(HrmsConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string v = Convert.ToString(rdr["Val"])?.Trim();
                        if (!string.IsNullOrEmpty(v)) ddlEditRankRate.Items.Add(new ListItem(v, v));
                    }
                }
            }
        }

        private static void SelectDropdownValue(DropDownList ddl, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var item = ddl.Items.Cast<ListItem>().FirstOrDefault(i => string.Equals(i.Value.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
            else
            {
                ddl.Items.Add(new ListItem(value.Trim(), value.Trim()));
                ddl.SelectedValue = value.Trim();
            }
        }

        private void OpenEditModal(string nic)
        {
            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT TOP 1
    NATIONAL_ID, NIC_OLD, OFFICIAL_NO_Navy, PersonType, RANK_RATE,
    NAME_initial, FIRST_NAME, NAME_surname, FULL_NAME, GENDER, BASE, AVAILABILITY,
    DATE_OF_BIRTH, BLOOD_GROUP, HEIGHT, EYE_COLOR, IdentificationMarks,
    PERMANENT_ADDRESS, NEAREST_TOWN, EMAIL_ADDRESS,
    COALESCE(NULLIF(LTRIM(RTRIM(CONTACT_NUMBERS)), ''), NULLIF(LTRIM(RTRIM(mobile)), ''), NULLIF(LTRIM(RTRIM(PERMANENT_TELEPHONE)), '')) AS AllContacts
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic ?? string.Empty);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            ShowStatus("Selected personnel record not found.", false);
                            return;
                        }

                        string cat = (Convert.ToString(rdr["PersonType"]) ?? "SAILOR").Trim().ToUpperInvariant();
                        if (cat != "OFFICER" && cat != "SAILOR") cat = "SAILOR";

                        LoadEditLookups(cat);
                        SelectDropdownValue(ddlEditCategory, cat);
                        SelectDropdownValue(ddlEditRankRate, Convert.ToString(rdr["RANK_RATE"]));
                        SelectDropdownValue(ddlEditBase, Convert.ToString(rdr["BASE"]));
                        SelectDropdownValue(ddlEditBlood, Convert.ToString(rdr["BLOOD_GROUP"]));
                        SelectDropdownValue(ddlEditGender, Convert.ToString(rdr["GENDER"]));
                        SelectDropdownValue(ddlEditAvailability, Convert.ToString(rdr["AVAILABILITY"]));

                        hfEditOriginalNic.Value = Convert.ToString(rdr["NATIONAL_ID"])?.Trim();
                        txtEditNIC.Text = hfEditOriginalNic.Value;
                        txtEditNICOld.Text = Convert.ToString(rdr["NIC_OLD"])?.Trim();
                        txtEditSLN.Text = Convert.ToString(rdr["OFFICIAL_NO_Navy"])?.Trim();
                        txtEditInitials.Text = Convert.ToString(rdr["NAME_initial"])?.Trim();
                        txtEditFirstName.Text = Convert.ToString(rdr["FIRST_NAME"])?.Trim();
                        txtEditSurname.Text = Convert.ToString(rdr["NAME_surname"])?.Trim();
                        txtEditFullName.Text = Convert.ToString(rdr["FULL_NAME"])?.Trim();
                        txtEditDOB.Text = rdr["DATE_OF_BIRTH"] == DBNull.Value
                            ? string.Empty
                            : Convert.ToDateTime(rdr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd");
                        txtEditHeight.Text = rdr["HEIGHT"] == DBNull.Value ? string.Empty : Convert.ToString(rdr["HEIGHT"]);
                        txtEditEye.Text = Convert.ToString(rdr["EYE_COLOR"])?.Trim();
                        txtEditMark.Text = Convert.ToString(rdr["IdentificationMarks"])?.Trim();
                        txtEditAddress.Text = Convert.ToString(rdr["PERMANENT_ADDRESS"])?.Trim();
                        txtEditNearestTown.Text = Convert.ToString(rdr["NEAREST_TOWN"])?.Trim();
                        txtEditEmail.Text = Convert.ToString(rdr["EMAIL_ADDRESS"])?.Trim();
                        txtEditContacts.Text = Convert.ToString(rdr["AllContacts"])?.Trim();

                        txtEditConfirmPassword.Text = string.Empty;
                        pnlEditError.Visible = false;
                        lblEditError.Text = string.Empty;
                        pnlEditPerson.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error opening edit form: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            pnlEditPerson.Visible = false;
            txtEditConfirmPassword.Text = string.Empty;
            pnlEditError.Visible = false;
        }

        protected void btnSaveEdit_Click(object sender, EventArgs e)
        {
            if (!CanEditPersonnel)
            {
                ShowStatus("You do not have permission to edit personnel records.", false);
                return;
            }

            string password = txtEditConfirmPassword.Text ?? string.Empty;
            txtEditConfirmPassword.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(password))
            {
                pnlEditError.Visible = true;
                lblEditError.Text = "Please enter your login password to confirm changes.";
                return;
            }

            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out string pwdError))
            {
                pnlEditError.Visible = true;
                lblEditError.Text = string.IsNullOrWhiteSpace(pwdError) ? "Incorrect password. Update cancelled." : pwdError;
                return;
            }

            string originalNic = (hfEditOriginalNic.Value ?? string.Empty).Trim();
            string newNic = (txtEditNIC.Text ?? string.Empty).Trim().ToUpperInvariant();
            string nicOld = (txtEditNICOld.Text ?? string.Empty).Trim().ToUpperInvariant();
            string category = (ddlEditCategory.SelectedValue ?? "SAILOR").Trim().ToUpperInvariant();
            string rankRate = (ddlEditRankRate.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            string sln = (txtEditSLN.Text ?? string.Empty).Trim().ToUpperInvariant();
            string baseShip = (ddlEditBase.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            string initials = (txtEditInitials.Text ?? string.Empty).Trim().ToUpperInvariant();
            string firstName = (txtEditFirstName.Text ?? string.Empty).Trim().ToUpperInvariant();
            string surname = (txtEditSurname.Text ?? string.Empty).Trim().ToUpperInvariant();
            string fullName = (txtEditFullName.Text ?? string.Empty).Trim().ToUpperInvariant();
            string gender = (ddlEditGender.SelectedValue ?? "MALE").Trim().ToUpperInvariant();
            string availability = (ddlEditAvailability.SelectedValue ?? "ON STATION").Trim().ToUpperInvariant();
            string dobStr = (txtEditDOB.Text ?? string.Empty).Trim();
            string blood = (ddlEditBlood.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            string heightStr = (txtEditHeight.Text ?? string.Empty).Trim();
            string eye = (txtEditEye.Text ?? string.Empty).Trim().ToUpperInvariant();
            string mark = (txtEditMark.Text ?? string.Empty).Trim().ToUpperInvariant();
            string address = (txtEditAddress.Text ?? string.Empty).Trim().ToUpperInvariant();
            string nearestTown = (txtEditNearestTown.Text ?? string.Empty).Trim().ToUpperInvariant();
            string email = (txtEditEmail.Text ?? string.Empty).Trim();
            string contacts = (txtEditContacts.Text ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(newNic) || string.IsNullOrEmpty(rankRate) || string.IsNullOrEmpty(baseShip) ||
                string.IsNullOrEmpty(initials) || string.IsNullOrEmpty(surname) || string.IsNullOrEmpty(fullName))
            {
                pnlEditError.Visible = true;
                lblEditError.Text = "Please fill in all required fields (*).";
                return;
            }

            object dobVal = DBNull.Value;
            if (!string.IsNullOrEmpty(dobStr))
            {
                if (!DateTime.TryParseExact(dobStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtDob))
                {
                    pnlEditError.Visible = true;
                    lblEditError.Text = "Invalid Date of Birth.";
                    return;
                }
                dobVal = dtDob.Date;
            }

            object heightVal = DBNull.Value;
            if (!string.IsNullOrEmpty(heightStr))
            {
                if (!double.TryParse(heightStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double h))
                {
                    pnlEditError.Visible = true;
                    lblEditError.Text = "Height must be a valid number.";
                    return;
                }
                heightVal = h;
            }

            string savedPhotoPath = null;
            if (fuEditPhoto.HasFile)
            {
                string ext = (Path.GetExtension(fuEditPhoto.FileName) ?? string.Empty).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    pnlEditError.Visible = true;
                    lblEditError.Text = "Photo must be JPG, JPEG, or PNG.";
                    return;
                }
                if (fuEditPhoto.PostedFile != null && fuEditPhoto.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    pnlEditError.Visible = true;
                    lblEditError.Text = "Photo must not exceed 2 MB.";
                    return;
                }
                const string photosFolder = @"C:\Uploads\Photos";
                Directory.CreateDirectory(photosFolder);
                string safeNic = Regex.Replace(newNic, @"[^A-Za-z0-9_-]", "_");
                savedPhotoPath = Path.Combine(photosFolder, safeNic + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ext);
                fuEditPhoto.SaveAs(savedPhotoPath);
            }

            var phoneParts = contacts.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).ToList();
            string primaryMobile = phoneParts.Count > 0 ? phoneParts[0] : string.Empty;
            string secondaryTel = phoneParts.Count > 1 ? phoneParts[1] : string.Empty;

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
UPDATE dbo.SLCG_Person
SET NATIONAL_ID = @NewNIC,
    NIC_OLD = @NICOld,
    OFFICIAL_NO_Navy = @SLN,
    PersonType = @Category,
    RANK_RATE = @RankRate,
    FIRST_NAME = @FirstName,
    NAME_initial = @Initials,
    NAME_surname = @Surname,
    FULL_NAME = @FullName,
    GENDER = @Gender,
    BASE = @BaseShip,
    Station = @BaseShip,
    AVAILABILITY = @Availability,
    DATE_OF_BIRTH = @DOB,
    BLOOD_GROUP = @Blood,
    HEIGHT = @Height,
    EYE_COLOR = @Eye,
    IdentificationMarks = @Mark,
    PERMANENT_ADDRESS = @Address,
    NEAREST_TOWN = @NearestTown,
    EMAIL_ADDRESS = @Email,
    mobile = @Mobile,
    PERMANENT_TELEPHONE = @Tel,
    CONTACT_NUMBERS = @Contacts,
    PHOTO_PATH = COALESCE(@PhotoPath, PHOTO_PATH)
WHERE NATIONAL_ID = @OriginalNIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NewNIC", Truncate(newNic, 30));
                    cmd.Parameters.AddWithValue("@NICOld", string.IsNullOrEmpty(nicOld) ? (object)DBNull.Value : Truncate(nicOld, 30));
                    cmd.Parameters.AddWithValue("@SLN", string.IsNullOrEmpty(sln) ? (object)DBNull.Value : Truncate(sln, 30));
                    cmd.Parameters.AddWithValue("@Category", Truncate(category, 10));
                    cmd.Parameters.AddWithValue("@RankRate", Truncate(rankRate, 50));
                    cmd.Parameters.AddWithValue("@FirstName", string.IsNullOrEmpty(firstName) ? (object)DBNull.Value : Truncate(firstName, 100));
                    cmd.Parameters.AddWithValue("@Initials", Truncate(initials, 10));
                    cmd.Parameters.AddWithValue("@Surname", Truncate(surname, 30));
                    cmd.Parameters.AddWithValue("@FullName", Truncate(fullName, 800));
                    cmd.Parameters.AddWithValue("@Gender", Truncate(gender, 10));
                    cmd.Parameters.AddWithValue("@BaseShip", Truncate(baseShip, 50));
                    cmd.Parameters.AddWithValue("@Availability", Truncate(availability, 20));
                    cmd.Parameters.AddWithValue("@DOB", dobVal);
                    cmd.Parameters.AddWithValue("@Blood", string.IsNullOrEmpty(blood) ? (object)DBNull.Value : Truncate(blood, 10));
                    cmd.Parameters.AddWithValue("@Height", heightVal);
                    cmd.Parameters.AddWithValue("@Eye", string.IsNullOrEmpty(eye) ? (object)DBNull.Value : Truncate(eye, 30));
                    cmd.Parameters.AddWithValue("@Mark", string.IsNullOrEmpty(mark) ? (object)DBNull.Value : Truncate(mark, 200));
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? (object)DBNull.Value : Truncate(address, 600));
                    cmd.Parameters.AddWithValue("@NearestTown", string.IsNullOrEmpty(nearestTown) ? (object)DBNull.Value : Truncate(nearestTown, 100));
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : Truncate(email, 150));
                    cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrEmpty(primaryMobile) ? (object)DBNull.Value : Truncate(primaryMobile, 15));
                    cmd.Parameters.AddWithValue("@Tel", string.IsNullOrEmpty(secondaryTel) ? (object)DBNull.Value : Truncate(secondaryTel, 20));
                    cmd.Parameters.AddWithValue("@Contacts", string.IsNullOrEmpty(contacts) ? (object)DBNull.Value : Truncate(contacts, 250));
                    cmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrEmpty(savedPhotoPath) ? (object)DBNull.Value : Truncate(savedPhotoPath, 500));
                    cmd.Parameters.AddWithValue("@OriginalNIC", originalNic);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                pnlEditPerson.Visible = false;
                BindPersonnel();
                ShowStatus("Successfully updated personnel record for <strong>" + HttpUtility.HtmlEncode(rankRate + " " + initials + " " + surname) + "</strong>.", true);
            }
            catch (Exception ex)
            {
                pnlEditError.Visible = true;
                lblEditError.Text = "Error updating personnel record: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void LoadPersonDetails(string nic)
        {
            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT TOP 1
    NATIONAL_ID, NIC_OLD, OFFICIAL_NO_Navy, PersonType, RANK_RATE,
    NAME_initial, FIRST_NAME, NAME_surname, FULL_NAME, GENDER, BASE, AVAILABILITY,
    DATE_OF_BIRTH, BLOOD_GROUP, HEIGHT, EYE_COLOR, IdentificationMarks,
    PERMANENT_ADDRESS, NEAREST_TOWN, EMAIL_ADDRESS, PHOTO_PATH, HRMS_PHOTO,
    COALESCE(NULLIF(LTRIM(RTRIM(CONTACT_NUMBERS)), ''), NULLIF(LTRIM(RTRIM(mobile)), ''), NULLIF(LTRIM(RTRIM(PERMANENT_TELEPHONE)), '')) AS AllContacts
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic ?? string.Empty);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            lblDetCategory.Text = FormatVal(rdr["PersonType"]);
                            lblDetRankRate.Text = FormatVal(rdr["RANK_RATE"]);
                            lblDetSLN.Text = FormatVal(rdr["OFFICIAL_NO_Navy"]);
                            lblDetInitials.Text = FormatVal(rdr["NAME_initial"]);
                            lblDetFirstName.Text = FormatVal(rdr["FIRST_NAME"]);
                            lblDetSurname.Text = FormatVal(rdr["NAME_surname"]);
                            lblDetFullName.Text = FormatVal(rdr["FULL_NAME"]);
                            lblDetNIC.Text = FormatVal(rdr["NATIONAL_ID"]);
                            lblDetNICOld.Text = FormatVal(rdr["NIC_OLD"]);
                            lblDetGender.Text = FormatVal(rdr["GENDER"]);
                            lblDetBase.Text = FormatVal(rdr["BASE"]);
                            lblDetDOB.Text = rdr["DATE_OF_BIRTH"] == DBNull.Value
                                ? "-"
                                : Convert.ToDateTime(rdr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd");
                            lblDetBlood.Text = FormatVal(rdr["BLOOD_GROUP"]);
                            lblDetHeight.Text = rdr["HEIGHT"] == DBNull.Value ? "-" : Convert.ToString(rdr["HEIGHT"]);
                            lblDetEye.Text = FormatVal(rdr["EYE_COLOR"]);
                            lblDetMark.Text = FormatVal(rdr["IdentificationMarks"]);
                            lblDetAddress.Text = FormatVal(rdr["PERMANENT_ADDRESS"]);
                            lblDetContacts.Text = FormatVal(rdr["AllContacts"]);
                            lblDetNearestTown.Text = FormatVal(rdr["NEAREST_TOWN"]);
                            lblDetEmail.Text = FormatVal(rdr["EMAIL_ADDRESS"]);
                            string photoUri = ResolvePhotoDataUri(rdr["PHOTO_PATH"], rdr["HRMS_PHOTO"]);
                            bool hasPhoto = !string.IsNullOrEmpty(photoUri);
                            imgDetPhoto.Visible = hasPhoto;
                            imgDetPhoto.ImageUrl = photoUri;
                            lblDetNoPhoto.Visible = !hasPhoto;
                            pnlPersonDetail.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error loading personnel details: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        protected void btnCloseDetail_Click(object sender, EventArgs e)
        {
            pnlPersonDetail.Visible = false;
        }

        private static string ResolvePhotoDataUri(object photoPathObj, object hrmsPhotoObj)
        {
            string photoPath = photoPathObj == null || photoPathObj == DBNull.Value
                ? string.Empty
                : Convert.ToString(photoPathObj).Trim();

            if (!string.IsNullOrEmpty(photoPath))
            {
                try
                {
                    string resolved = File.Exists(photoPath)
                        ? photoPath
                        : Path.Combine(@"C:\Uploads\Photos", Path.GetFileName(photoPath));

                    if (File.Exists(resolved))
                    {
                        byte[] diskBytes = File.ReadAllBytes(resolved);
                        return ToPhotoDataUri(diskBytes);
                    }
                }
                catch
                {
                    // Fall back to HRMS_PHOTO if disk read fails
                }
            }

            return ToPhotoDataUri(hrmsPhotoObj);
        }

        private static string ToPhotoDataUri(object val)
        {
            if (val == null || val == DBNull.Value) return string.Empty;
            var bytes = val as byte[];
            if (bytes == null || bytes.Length == 0) return string.Empty;
            bool isPng = bytes.Length >= 4 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47;
            return (isPng ? "data:image/png;base64," : "data:image/jpeg;base64,") + Convert.ToBase64String(bytes);
        }

        private static string FormatVal(object val)
        {
            if (val == null || val == DBNull.Value) return "-";
            string s = Convert.ToString(val).Trim();
            return string.IsNullOrEmpty(s) ? "-" : s;
        }

        private void ShowStatus(string htmlMessage, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success mb-4 shadow-sm" : "alert alert-danger mb-4 shadow-sm";
            litStatus.Text = htmlMessage;
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            litStatus.Text = string.Empty;
        }
    }
}
