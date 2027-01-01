using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_Training_Details : System.Web.UI.Page
    {
        private string HrmsConnectionString =>
            BarDatabaseHelper.GetHrmsConnectionString(3)
            ?? ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString
            ?? string.Empty;

        private bool CanManageTrainingCrud()
        {
            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            return SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "training_crud");
        }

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
            if (!SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "training"))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string ajax = Request.QueryString["ajax"];
            if (string.Equals(ajax, "pickperson", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxPickPerson();
                return;
            }
            if (string.Equals(ajax, "search", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxSearch();
                return;
            }

            if (!IsPostBack)
            {
                bool canCrud = CanManageTrainingCrud();
                btnViewCrud.Visible = canCrud;
                lnkQuickCrudCourse.Visible = canCrud;
                lnkQuickCrudType.Visible = canCrud;

                LoadDropdowns();
                if (canCrud)
                {
                    BindCoursesGrid();
                    BindTypesGrid();
                }
                SetActiveView("add");
            }
        }

        protected void btnViewAdd_Click(object sender, EventArgs e)
        {
            LoadDropdowns();
            SetActiveView("add");
        }

        protected void btnViewSearch_Click(object sender, EventArgs e)
        {
            SetActiveView("search");
        }

        protected void btnViewCrud_Click(object sender, EventArgs e)
        {
            if (!CanManageTrainingCrud())
            {
                ShowStatus("You do not have permission to manage Courses &amp; Training Types.", false);
                SetActiveView("add");
                return;
            }
            BindCoursesGrid();
            BindTypesGrid();
            SetActiveView("crud");
        }

        private void SetActiveView(string view)
        {
            bool canCrud = CanManageTrainingCrud();
            if (view == "crud" && !canCrud) view = "add";

            pnlAddTraining.Visible = view == "add";
            pnlSearchTraining.Visible = view == "search";
            pnlCrudCategories.Visible = view == "crud" && canCrud;

            btnViewAdd.CssClass = view == "add" ? "btn btn-primary speed-pill-btn" : "btn btn-outline-primary speed-pill-btn";
            btnViewSearch.CssClass = view == "search" ? "btn btn-primary speed-pill-btn" : "btn btn-outline-primary speed-pill-btn";
            btnViewCrud.CssClass = view == "crud" ? "btn btn-dark speed-pill-btn" : "btn btn-outline-dark speed-pill-btn";
        }

        private void LoadDropdowns()
        {
            ddlCourseName.Items.Clear();
            ddlCourseName.Items.Add(new ListItem("-- Select Course / Training Name --", ""));
            ddlTrainingType.Items.Clear();
            ddlTrainingType.Items.Add(new ListItem("-- Select Type of Training --", ""));
            ddlFilterType.Items.Clear();
            ddlFilterType.Items.Add(new ListItem("All Types", ""));
            ddlFilterBase.Items.Clear();
            ddlFilterBase.Items.Add(new ListItem("All Bases / Ships", ""));

            string connStr = HrmsConnectionString;
            if (string.IsNullOrWhiteSpace(connStr)) return;

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("SELECT DISTINCT LTRIM(RTRIM(Course_NAME)) AS Course_NAME FROM dbo.Course WHERE NULLIF(LTRIM(RTRIM(Course_NAME)), '') IS NOT NULL ORDER BY Course_NAME;", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string c = Convert.ToString(rdr["Course_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(c)) ddlCourseName.Items.Add(new ListItem(c, c));
                        }
                    }

                    using (var cmd = new SqlCommand("SELECT TypeName FROM dbo.SLCG_Training_Types ORDER BY TypeName;", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string t = Convert.ToString(rdr["TypeName"])?.Trim();
                            if (!string.IsNullOrEmpty(t))
                            {
                                ddlTrainingType.Items.Add(new ListItem(t, t));
                                ddlFilterType.Items.Add(new ListItem(t, t));
                            }
                        }
                    }

                    using (var cmd = new SqlCommand("SELECT Base_NAME FROM dbo.Base ORDER BY Base_NAME;", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string b = Convert.ToString(rdr["Base_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(b)) ddlFilterBase.Items.Add(new ListItem(b, b));
                        }
                    }
                }
                lblHrmsStatus.Text = "SLCG_HRMS Connected";
            }
            catch (Exception ex)
            {
                lblHrmsStatus.Text = "SLCG_HRMS Error";
                ShowStatus("Error loading dropdowns: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        private void HandleAjaxPickPerson()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();
            string search = (Request.QueryString["q"] ?? string.Empty).Trim();

            try
            {
                var rows = new List<Dictionary<string, string>>();
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT TOP 20
    ISNULL(NATIONAL_ID, '') AS NIC,
    ISNULL(OFFICIAL_NO_Navy, '') AS SLN,
    ISNULL(RANK_RATE, '') AS RankRate,
    ISNULL(NAME_initial, '') AS Initials,
    ISNULL(NAME_surname, '') AS Surname,
    ISNULL(BASE, '') AS BaseShip
FROM dbo.SLCG_Person
WHERE (@Search = ''
   OR NATIONAL_ID LIKE '%' + @Search + '%'
   OR ISNULL(OFFICIAL_NO_Navy, '') LIKE '%' + @Search + '%'
   OR ISNULL(NAME_initial, '') LIKE '%' + @Search + '%'
   OR ISNULL(NAME_surname, '') LIKE '%' + @Search + '%'
   OR ISNULL(FULL_NAME, '') LIKE '%' + @Search + '%')
ORDER BY NATIONAL_ID DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@Search", search);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            rows.Add(new Dictionary<string, string>
                            {
                                { "nic", Convert.ToString(rdr["NIC"]) },
                                { "sln", Convert.ToString(rdr["SLN"]) },
                                { "rank", Convert.ToString(rdr["RankRate"]) },
                                { "initials", Convert.ToString(rdr["Initials"]) },
                                { "surname", Convert.ToString(rdr["Surname"]) },
                                { "baseShip", Convert.ToString(rdr["BaseShip"]) }
                            });
                        }
                    }
                }
                Response.Write(serializer.Serialize(new { ok = true, rows = rows }));
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private void HandleAjaxSearch()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();

            string search = (Request.QueryString["q"] ?? string.Empty).Trim();
            string courseType = (Request.QueryString["type"] ?? string.Empty).Trim();
            string baseShip = (Request.QueryString["base"] ?? string.Empty).Trim();

            try
            {
                var rows = new List<Dictionary<string, string>>();
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT TOP 100
    ISNULL(NAVY_ID_NUMBER, '') AS SLN,
    ISNULL(SLCG_RANK, '') AS RankRate,
    LTRIM(RTRIM(ISNULL([INITIAL], '') + ' ' + ISNULL(SURNAME, ''))) AS FullName,
    ISNULL(BASE, '') AS BaseShip,
    ISNULL(TrainingScope, ISNULL(Course_Type, '')) AS Scope,
    ISNULL(Course_NAME, '') AS CourseName,
    ISNULL(Course_Type, '') AS CourseType,
    ISNULL(Institute, ISNULL(Course_Location, '')) AS Institute,
    Duration_From,
    Duration_To,
    ISNULL(DurationText, '') AS DurationText
FROM dbo.Course_Allocation
WHERE (@CourseType = '' OR UPPER(LTRIM(RTRIM(ISNULL(Course_Type, '')))) = UPPER(@CourseType))
  AND (@BaseShip = '' OR UPPER(LTRIM(RTRIM(ISNULL(BASE, '')))) = UPPER(@BaseShip))
  AND (@Search = ''
       OR ISNULL(NAVY_ID_NUMBER, '') LIKE '%' + @Search + '%'
       OR ISNULL([INITIAL], '') LIKE '%' + @Search + '%'
       OR ISNULL(SURNAME, '') LIKE '%' + @Search + '%'
       OR ISNULL(Course_NAME, '') LIKE '%' + @Search + '%'
       OR ISNULL(Institute, '') LIKE '%' + @Search + '%'
       OR ISNULL(Course_Location, '') LIKE '%' + @Search + '%')
ORDER BY ID_ID DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@CourseType", courseType);
                    cmd.Parameters.AddWithValue("@BaseShip", baseShip);
                    cmd.Parameters.AddWithValue("@Search", search);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            rows.Add(new Dictionary<string, string>
                            {
                                { "sln", Convert.ToString(rdr["SLN"]) },
                                { "rank", Convert.ToString(rdr["RankRate"]) },
                                { "name", Convert.ToString(rdr["FullName"]) },
                                { "baseShip", Convert.ToString(rdr["BaseShip"]) },
                                { "scope", Convert.ToString(rdr["Scope"]) },
                                { "course", Convert.ToString(rdr["CourseName"]) },
                                { "courseType", Convert.ToString(rdr["CourseType"]) },
                                { "institute", Convert.ToString(rdr["Institute"]) },
                                { "from", rdr["Duration_From"] == DBNull.Value ? "-" : Convert.ToDateTime(rdr["Duration_From"]).ToString("yyyy-MM-dd") },
                                { "to", rdr["Duration_To"] == DBNull.Value ? "-" : Convert.ToDateTime(rdr["Duration_To"]).ToString("yyyy-MM-dd") },
                                { "duration", Convert.ToString(rdr["DurationText"]) }
                            });
                        }
                    }
                }
                Response.Write(serializer.Serialize(new { ok = true, rows = rows }));
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSaveTraining_Click(object sender, EventArgs e)
        {
            string sln = (hfSelSln.Value ?? string.Empty).Trim().ToUpperInvariant();
            string rank = (hfSelRank.Value ?? string.Empty).Trim().ToUpperInvariant();
            string initials = (hfSelInitials.Value ?? string.Empty).Trim().ToUpperInvariant();
            string surname = (hfSelSurname.Value ?? string.Empty).Trim().ToUpperInvariant();
            string baseShip = (hfSelBase.Value ?? string.Empty).Trim().ToUpperInvariant();

            string scope = (rblScope.SelectedValue ?? "LOCAL").Trim().ToUpperInvariant();
            string courseName = (ddlCourseName.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            string trainingType = (ddlTrainingType.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            string institute = (txtInstitute.Text ?? string.Empty).Trim().ToUpperInvariant();
            string durationText = (txtDuration.Text ?? string.Empty).Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(sln) && string.IsNullOrEmpty(surname))
            {
                ShowStatus("Please select a person first.", false);
                return;
            }
            if (string.IsNullOrEmpty(courseName))
            {
                ShowStatus("Please select a Course / Training Name.", false);
                return;
            }
            if (string.IsNullOrEmpty(trainingType))
            {
                ShowStatus("Please select a Type of Training.", false);
                return;
            }
            if (string.IsNullOrEmpty(institute))
            {
                ShowStatus("Please enter Institute.", false);
                return;
            }
            if (!DateTime.TryParseExact((txtFromDate.Text ?? string.Empty).Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtFrom) ||
                !DateTime.TryParseExact((txtToDate.Text ?? string.Empty).Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtTo))
            {
                ShowStatus("Please enter valid Duration From and Duration To dates.", false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
INSERT INTO dbo.Course_Allocation
    (NAVY_ID_NUMBER, [INITIAL], SURNAME, SLCG_RANK, BASE, Course_NAME, Course_Type, TrainingScope, Institute, Duration_From, Duration_To, DurationText, Course_Location)
VALUES
    (@SLN, @Initials, @Surname, @Rank, @BaseShip, @CourseName, @CourseType, @Scope, @Institute, @From, @To, @DurationText, @Institute);", con))
                {
                    cmd.Parameters.AddWithValue("@SLN", sln);
                    cmd.Parameters.AddWithValue("@Initials", initials);
                    cmd.Parameters.AddWithValue("@Surname", surname);
                    cmd.Parameters.AddWithValue("@Rank", rank);
                    cmd.Parameters.AddWithValue("@BaseShip", baseShip);
                    cmd.Parameters.AddWithValue("@CourseName", courseName);
                    cmd.Parameters.AddWithValue("@CourseType", trainingType);
                    cmd.Parameters.AddWithValue("@Scope", scope);
                    cmd.Parameters.AddWithValue("@Institute", institute);
                    cmd.Parameters.AddWithValue("@From", dtFrom.Date);
                    cmd.Parameters.AddWithValue("@To", dtTo.Date);
                    cmd.Parameters.AddWithValue("@DurationText", durationText);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                txtInstitute.Text = string.Empty;
                txtFromDate.Text = string.Empty;
                txtToDate.Text = string.Empty;
                txtDuration.Text = string.Empty;
                if (ddlCourseName.Items.Count > 0) ddlCourseName.SelectedIndex = 0;
                if (ddlTrainingType.Items.Count > 0) ddlTrainingType.SelectedIndex = 0;

                ShowStatus("Training details saved for <strong>" + HttpUtility.HtmlEncode(rank + " " + initials + " " + surname) + "</strong>.", true);
            }
            catch (Exception ex)
            {
                ShowStatus("Error saving training details: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
        }

        private void BindCoursesGrid()
        {
            using (var con = new SqlConnection(HrmsConnectionString))
            using (var da = new SqlDataAdapter("SELECT Course_ID, Course_NAME, ISNULL(Course_Type, '') AS Course_Type FROM dbo.Course ORDER BY Course_ID DESC;", con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                gvCourses.DataSource = dt;
                gvCourses.DataBind();
            }
        }

        protected void btnSaveCourse_Click(object sender, EventArgs e)
        {
            if (!CanManageTrainingCrud()) return;
            string name = (txtCrudCourseName.Text ?? string.Empty).Trim().ToUpperInvariant();
            string scope = (ddlCrudCourseScope.SelectedValue ?? "Local").Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Please enter Course / Training Name.", false);
                return;
            }

            if (int.TryParse(hfEditCourseId.Value, out int id) && id > 0)
            {
                RequestPasswordConfirmation("UpdateCourse", id.ToString(), name, scope, "Confirm updating Course to \"" + name + "\"");
                return;
            }

            using (var con = new SqlConnection(HrmsConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("INSERT INTO dbo.Course (Course_NAME, Course_Type) VALUES (@Name, @Scope);", con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Scope", scope);
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("Course added.", true);
            }
            hfEditCourseId.Value = string.Empty;
            txtCrudCourseName.Text = string.Empty;
            BindCoursesGrid();
            LoadDropdowns();
        }

        protected void btnClearCourse_Click(object sender, EventArgs e)
        {
            hfEditCourseId.Value = string.Empty;
            txtCrudCourseName.Text = string.Empty;
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!CanManageTrainingCrud()) return;
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditCourse")
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand("SELECT Course_NAME, Course_Type FROM dbo.Course WHERE Course_ID = @Id;", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            hfEditCourseId.Value = id.ToString();
                            txtCrudCourseName.Text = Convert.ToString(rdr["Course_NAME"]);
                            string sc = Convert.ToString(rdr["Course_Type"]);
                            if (ddlCrudCourseScope.Items.FindByValue(sc) != null)
                                ddlCrudCourseScope.SelectedValue = sc;
                        }
                    }
                }
            }
            else if (e.CommandName == "DeleteCourse")
            {
                RequestPasswordConfirmation("DeleteCourse", id.ToString(), string.Empty, string.Empty, "Confirm deleting Course (ID: " + id + ")");
            }
        }

        private void BindTypesGrid()
        {
            using (var con = new SqlConnection(HrmsConnectionString))
            using (var da = new SqlDataAdapter("SELECT TypeID, TypeName FROM dbo.SLCG_Training_Types ORDER BY TypeName;", con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                gvTypes.DataSource = dt;
                gvTypes.DataBind();
            }
        }

        protected void btnSaveType_Click(object sender, EventArgs e)
        {
            if (!CanManageTrainingCrud()) return;
            string name = (txtCrudTypeName.Text ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Please enter Type of Training.", false);
                return;
            }

            if (int.TryParse(hfEditTypeId.Value, out int id) && id > 0)
            {
                RequestPasswordConfirmation("UpdateType", id.ToString(), name, string.Empty, "Confirm updating Training Type to \"" + name + "\"");
                return;
            }

            using (var con = new SqlConnection(HrmsConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("INSERT INTO dbo.SLCG_Training_Types (TypeName) VALUES (@Name);", con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("Training type added.", true);
            }
            hfEditTypeId.Value = string.Empty;
            txtCrudTypeName.Text = string.Empty;
            BindTypesGrid();
            LoadDropdowns();
        }

        protected void btnClearType_Click(object sender, EventArgs e)
        {
            hfEditTypeId.Value = string.Empty;
            txtCrudTypeName.Text = string.Empty;
        }

        protected void gvTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!CanManageTrainingCrud()) return;
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditType")
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand("SELECT TypeName FROM dbo.SLCG_Training_Types WHERE TypeID = @Id;", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    if (val != null)
                    {
                        hfEditTypeId.Value = id.ToString();
                        txtCrudTypeName.Text = Convert.ToString(val);
                    }
                }
            }
            else if (e.CommandName == "DeleteType")
            {
                RequestPasswordConfirmation("DeleteType", id.ToString(), string.Empty, string.Empty, "Confirm deleting Training Type (ID: " + id + ")");
            }
        }

        private void RequestPasswordConfirmation(string action, string id, string value, string extra, string summary)
        {
            hfPendingAction.Value = action ?? string.Empty;
            hfPendingId.Value = id ?? string.Empty;
            hfPendingValue.Value = value ?? string.Empty;
            hfPendingExtra.Value = extra ?? string.Empty;
            lblConfirmActionSummary.Text = summary ?? string.Empty;
            txtConfirmPassword.Text = string.Empty;
            pnlConfirmError.Visible = false;
            lblConfirmError.Text = string.Empty;
            pnlPasswordConfirm.Visible = true;
            txtConfirmPassword.Focus();
        }

        protected void btnCancelPassword_Click(object sender, EventArgs e)
        {
            ClearPendingPasswordConfirmation();
        }

        protected void btnConfirmPassword_Click(object sender, EventArgs e)
        {
            if (!CanManageTrainingCrud()) return;

            string password = txtConfirmPassword.Text ?? string.Empty;
            txtConfirmPassword.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                pnlConfirmError.Visible = true;
                lblConfirmError.Text = "Please enter your login password to confirm this action.";
                return;
            }

            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out string pwdError))
            {
                pnlConfirmError.Visible = true;
                lblConfirmError.Text = string.IsNullOrWhiteSpace(pwdError) ? "Incorrect password. Action cancelled." : pwdError;
                return;
            }

            string action = hfPendingAction.Value ?? string.Empty;
            string id = hfPendingId.Value ?? string.Empty;
            string value = hfPendingValue.Value ?? string.Empty;
            string extra = hfPendingExtra.Value ?? string.Empty;

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                {
                    con.Open();
                    switch (action)
                    {
                        case "UpdateCourse":
                            using (var cmd = new SqlCommand("UPDATE dbo.Course SET Course_NAME = @Name, Course_Type = @Scope WHERE Course_ID = @Id;", con))
                            {
                                cmd.Parameters.AddWithValue("@Name", value);
                                cmd.Parameters.AddWithValue("@Scope", extra);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            hfEditCourseId.Value = string.Empty;
                            txtCrudCourseName.Text = string.Empty;
                            BindCoursesGrid();
                            LoadDropdowns();
                            ShowStatus("Course updated.", true);
                            break;

                        case "DeleteCourse":
                            using (var cmd = new SqlCommand("DELETE FROM dbo.Course WHERE Course_ID = @Id;", con))
                            {
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            BindCoursesGrid();
                            LoadDropdowns();
                            ShowStatus("Course deleted.", true);
                            break;

                        case "UpdateType":
                            using (var cmd = new SqlCommand("UPDATE dbo.SLCG_Training_Types SET TypeName = @Name WHERE TypeID = @Id;", con))
                            {
                                cmd.Parameters.AddWithValue("@Name", value);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            hfEditTypeId.Value = string.Empty;
                            txtCrudTypeName.Text = string.Empty;
                            BindTypesGrid();
                            LoadDropdowns();
                            ShowStatus("Training type updated.", true);
                            break;

                        case "DeleteType":
                            using (var cmd = new SqlCommand("DELETE FROM dbo.SLCG_Training_Types WHERE TypeID = @Id;", con))
                            {
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(id));
                                cmd.ExecuteNonQuery();
                            }
                            BindTypesGrid();
                            LoadDropdowns();
                            ShowStatus("Training type deleted.", true);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Error executing action: " + HttpUtility.HtmlEncode(ex.Message), false);
            }
            finally
            {
                ClearPendingPasswordConfirmation();
            }
        }

        private void ClearPendingPasswordConfirmation()
        {
            hfPendingAction.Value = string.Empty;
            hfPendingId.Value = string.Empty;
            hfPendingValue.Value = string.Empty;
            hfPendingExtra.Value = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            lblConfirmActionSummary.Text = string.Empty;
            pnlConfirmError.Visible = false;
            lblConfirmError.Text = string.Empty;
            pnlPasswordConfirm.Visible = false;
        }

        private void ShowStatus(string htmlMessage, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success mb-4 shadow-sm" : "alert alert-danger mb-4 shadow-sm";
            litStatus.Text = htmlMessage;
        }
    }
}
