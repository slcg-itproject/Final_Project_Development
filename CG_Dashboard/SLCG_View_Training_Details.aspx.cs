using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Script.Serialization;

namespace CG_Dashboard
{
    public partial class SLCG_View_Training_Details : System.Web.UI.Page
    {
        private string HrmsConnectionString =>
            BarDatabaseHelper.GetHrmsConnectionString(3)
            ?? ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString
            ?? string.Empty;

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
            if (!SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "viewtraining"))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string ajax = Request.QueryString["ajax"];
            if (string.Equals(ajax, "search", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxSearch();
                return;
            }
            if (string.Equals(ajax, "detail", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxDetail();
                return;
            }
        }

        private void HandleAjaxSearch()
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
SELECT TOP 100
    ISNULL(NATIONAL_ID, '') AS NIC,
    ISNULL(OFFICIAL_NO_Navy, '') AS SLN,
    ISNULL(PersonType, '') AS Category,
    ISNULL(RANK_RATE, '') AS RankRate,
    LTRIM(RTRIM(ISNULL(NAME_initial, '') + ' ' + ISNULL(NAME_surname, ''))) AS DisplayName,
    ISNULL(BASE, '') AS BaseShip
FROM dbo.SLCG_Person
WHERE (@Search = ''
   OR NATIONAL_ID LIKE '%' + @Search + '%'
   OR ISNULL(NIC_OLD, '') LIKE '%' + @Search + '%'
   OR ISNULL(OFFICIAL_NO_Navy, '') LIKE '%' + @Search + '%'
   OR ISNULL(NAME_initial, '') LIKE '%' + @Search + '%'
   OR ISNULL(FIRST_NAME, '') LIKE '%' + @Search + '%'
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
                                { "category", Convert.ToString(rdr["Category"]) },
                                { "rank", Convert.ToString(rdr["RankRate"]) },
                                { "name", Convert.ToString(rdr["DisplayName"]) },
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

        private void HandleAjaxDetail()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();
            string nic = (Request.QueryString["nic"] ?? string.Empty).Trim();

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                {
                    con.Open();
                    Dictionary<string, string> person = null;
                    string sln = string.Empty;
                    string ocgn = string.Empty;
                    string surname = string.Empty;
                    string initials = string.Empty;

                    using (var cmd = new SqlCommand(@"
SELECT TOP 1
    NATIONAL_ID, OFFICIAL_NO_Navy, OCGN_SLCG_number, PersonType, RANK_RATE,
    NAME_initial, NAME_surname, FULL_NAME, BASE,
    COALESCE(NULLIF(LTRIM(RTRIM(CONTACT_NUMBERS)), ''), NULLIF(LTRIM(RTRIM(mobile)), ''), NULLIF(LTRIM(RTRIM(PERMANENT_TELEPHONE)), '')) AS ContactNo,
    PHOTO_PATH, HRMS_PHOTO
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @NIC;", con))
                    {
                        cmd.Parameters.AddWithValue("@NIC", nic);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                sln = FormatVal(rdr["OFFICIAL_NO_Navy"]);
                                ocgn = FormatVal(rdr["OCGN_SLCG_number"]);
                                initials = FormatVal(rdr["NAME_initial"]);
                                surname = FormatVal(rdr["NAME_surname"]);
                                string name = (initials + " " + surname).Replace("-", "").Trim();

                                person = new Dictionary<string, string>
                                {
                                    { "nic", FormatVal(rdr["NATIONAL_ID"]) },
                                    { "sln", sln },
                                    { "category", FormatVal(rdr["PersonType"]) },
                                    { "rank", FormatVal(rdr["RANK_RATE"]) },
                                    { "name", string.IsNullOrEmpty(name) ? "-" : name },
                                    { "fullName", FormatVal(rdr["FULL_NAME"]) },
                                    { "baseShip", FormatVal(rdr["BASE"]) },
                                    { "contact", FormatVal(rdr["ContactNo"]) },
                                    { "photoDataUri", ResolvePhotoDataUri(rdr["PHOTO_PATH"], rdr["HRMS_PHOTO"]) }
                                };
                            }
                        }
                    }

                    if (person == null)
                    {
                        Response.Write(serializer.Serialize(new { ok = false, error = "Person not found." }));
                        Response.Flush();
                        Response.SuppressContent = true;
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }

                    var courses = new List<Dictionary<string, string>>();
                    using (var cmdC = new SqlCommand(@"
SELECT
    ISNULL(TrainingScope, ISNULL(Course_Type, '')) AS Scope,
    ISNULL(Course_NAME, '') AS CourseName,
    ISNULL(Course_Type, '') AS CourseType,
    ISNULL(Institute, ISNULL(Course_Location, '')) AS Institute,
    Duration_From,
    Duration_To,
    ISNULL(DurationText, '') AS DurationText
FROM dbo.Course_Allocation
WHERE (@SLN <> '' AND @SLN <> '-' AND REPLACE(UPPER(LTRIM(RTRIM(ISNULL(NAVY_ID_NUMBER, '')))), ' ', '') = REPLACE(UPPER(LTRIM(RTRIM(@SLN))), ' ', ''))
   OR (@OCGN <> '' AND @OCGN <> '-' AND UPPER(LTRIM(RTRIM(ISNULL(ID_NUMBER, '')))) = UPPER(LTRIM(RTRIM(@OCGN))))
   OR (UPPER(LTRIM(RTRIM(ISNULL(NAVY_ID_NUMBER, '')))) = UPPER(LTRIM(RTRIM(@NIC))))
   OR (@Surname <> '' AND @Surname <> '-' AND @Initials <> '' AND @Initials <> '-'
       AND UPPER(LTRIM(RTRIM(ISNULL(SURNAME, '')))) = UPPER(LTRIM(RTRIM(@Surname)))
       AND UPPER(LTRIM(RTRIM(ISNULL([INITIAL], '')))) = UPPER(LTRIM(RTRIM(@Initials))))
ORDER BY Duration_From DESC, ID_ID DESC;", con))
                    {
                        cmdC.Parameters.AddWithValue("@SLN", sln);
                        cmdC.Parameters.AddWithValue("@OCGN", ocgn);
                        cmdC.Parameters.AddWithValue("@NIC", nic);
                        cmdC.Parameters.AddWithValue("@Surname", surname);
                        cmdC.Parameters.AddWithValue("@Initials", initials);
                        using (var rdrC = cmdC.ExecuteReader())
                        {
                            while (rdrC.Read())
                            {
                                courses.Add(new Dictionary<string, string>
                                {
                                    { "scope", FormatVal(rdrC["Scope"]) },
                                    { "course", FormatVal(rdrC["CourseName"]) },
                                    { "type", FormatVal(rdrC["CourseType"]) },
                                    { "institute", FormatVal(rdrC["Institute"]) },
                                    { "from", rdrC["Duration_From"] == DBNull.Value ? "-" : Convert.ToDateTime(rdrC["Duration_From"]).ToString("yyyy-MM-dd") },
                                    { "to", rdrC["Duration_To"] == DBNull.Value ? "-" : Convert.ToDateTime(rdrC["Duration_To"]).ToString("yyyy-MM-dd") },
                                    { "duration", FormatVal(rdrC["DurationText"]) }
                                });
                            }
                        }
                    }

                    Response.Write(serializer.Serialize(new { ok = true, person = person, courses = courses }));
                }
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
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
                        return ToPhotoDataUri(File.ReadAllBytes(resolved));
                    }
                }
                catch
                {
                    // Fall back to HRMS_PHOTO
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
    }
}
