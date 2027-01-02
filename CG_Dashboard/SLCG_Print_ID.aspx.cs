using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using QRCoder;

namespace CG_Dashboard
{
    public partial class SLCG_Print_ID : System.Web.UI.Page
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
            if (!SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "printid"))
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
            if (string.Equals(ajax, "qr", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxQr();
                return;
            }
            if (string.Equals(ajax, "history", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxHistory();
                return;
            }
            if (string.Equals(ajax, "logissue", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxLogIssue();
                return;
            }
            if (string.Equals(ajax, "uploadphoto", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxUploadPhoto();
                return;
            }

            if (!IsPostBack)
            {
                txtDateOfIssue.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtValidTill.Text = DateTime.Today.AddYears(3).ToString("yyyy-MM-dd");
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
SELECT TOP 25
    ISNULL(NATIONAL_ID, '') AS NATIONAL_ID,
    ISNULL(OFFICIAL_NO_Navy, '') AS OFFICIAL_NO_Navy,
    ISNULL(RANK_RATE, '') AS RANK_RATE,
    ISNULL(NAME_initial, '') AS NAME_initial,
    ISNULL(NAME_surname, '') AS NAME_surname,
    ISNULL(BASE, '') AS BASE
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
                                { "NATIONAL_ID", Convert.ToString(rdr["NATIONAL_ID"]) },
                                { "OFFICIAL_NO_Navy", Convert.ToString(rdr["OFFICIAL_NO_Navy"]) },
                                { "RANK_RATE", Convert.ToString(rdr["RANK_RATE"]) },
                                { "NAME_initial", Convert.ToString(rdr["NAME_initial"]) },
                                { "NAME_surname", Convert.ToString(rdr["NAME_surname"]) },
                                { "BASE", Convert.ToString(rdr["BASE"]) }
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
                using (var cmd = new SqlCommand(@"
SELECT TOP 1
    NATIONAL_ID, OFFICIAL_NO_Navy, PersonType, RANK_RATE,
    NAME_initial, FIRST_NAME, NAME_surname, FULL_NAME, BASE,
    SLCG_ID_TYPE, OCGN_SLCG_number, SLCG_ID_CARD_Number,
    DATE_OF_BIRTH, BLOOD_GROUP, HEIGHT, EYE_COLOR, IdentificationMarks,
    PERMANENT_ADDRESS, PHOTO_PATH, HRMS_PHOTO
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string cardNo = FormatVal(rdr["SLCG_ID_CARD_Number"]);
                            if (cardNo == "-") cardNo = FormatVal(rdr["OCGN_SLCG_number"]);

                            string nameWithInitials = (FormatVal(rdr["NAME_initial"]) + " " + FormatVal(rdr["NAME_surname"])).Replace("-", "").Trim();
                            if (string.IsNullOrEmpty(nameWithInitials)) nameWithInitials = FormatVal(rdr["FULL_NAME"]);

                            string rankRate = FormatVal(rdr["RANK_RATE"]);
                            string sln = FormatScgnOfficialNo(rdr["OCGN_SLCG_number"], rdr["OFFICIAL_NO_Navy"]);
                            string natId = FormatVal(rdr["NATIONAL_ID"]);
                            string baseShip = FormatVal(rdr["BASE"]);
                            string blood = FormatVal(rdr["BLOOD_GROUP"]);

                            var detail = new Dictionary<string, string>
                            {
                                { "category", FormatVal(rdr["PersonType"]) },
                                { "rankRate", rankRate },
                                { "sln", sln },
                                { "initials", FormatVal(rdr["NAME_initial"]) },
                                { "firstName", FormatVal(rdr["FIRST_NAME"]) },
                                { "surname", FormatVal(rdr["NAME_surname"]) },
                                { "fullName", FormatVal(rdr["FULL_NAME"]) },
                                { "nic", natId },
                                { "baseShip", baseShip },
                                { "cardNo", cardNo },
                                { "dob", rdr["DATE_OF_BIRTH"] == DBNull.Value ? "-" : Convert.ToDateTime(rdr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd") },
                                { "blood", blood },
                                { "height", rdr["HEIGHT"] == DBNull.Value ? "-" : Convert.ToString(rdr["HEIGHT"]) },
                                { "eye", FormatVal(rdr["EYE_COLOR"]) },
                                { "mark", FormatVal(rdr["IdentificationMarks"]) },
                                { "address", FormatVal(rdr["PERMANENT_ADDRESS"]) },
                                { "issued", DateTime.Today.ToString("yyyy-MM-dd") },
                                { "photoDataUri", ResolvePhotoDataUri(rdr["PHOTO_PATH"], rdr["HRMS_PHOTO"]) }
                            };
                            rdr.Close();

                            var personHistory = LoadPersonIssueHistory(con, natId);
                            if (personHistory.Count > 0)
                            {
                                if (!string.IsNullOrEmpty(personHistory[0]["cardNo"]) && personHistory[0]["cardNo"] != "-")
                                    detail["cardNo"] = personHistory[0]["cardNo"];
                                detail["lastIssuedDate"] = personHistory[0]["dateOfIssue"];
                                detail["lastValidTill"] = personHistory[0]["validTill"];
                                detail["lastDesignation"] = personHistory[0]["designation"];
                            }

                            string qrValid = personHistory.Count > 0
                                ? FormatDmy(personHistory[0]["validTill"])
                                : FormatDmy(DateTime.Today.AddYears(3).ToString("yyyy-MM-dd"));

                            detail["qrDataUri"] = GenerateQrDataUri(
                                nameWithInitials, rankRate, sln, detail["cardNo"], natId, baseShip, blood, qrValid);

                            Response.Write(serializer.Serialize(new { ok = true, detail = detail, history = personHistory }));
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

        private void HandleAjaxQr()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();
            string nic = (Request.QueryString["nic"] ?? string.Empty).Trim();
            string cardNoOverride = (Request.QueryString["cardNo"] ?? string.Empty).Trim();
            string validTillOverride = (Request.QueryString["validTill"] ?? string.Empty).Trim();

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
SELECT TOP 1
    NATIONAL_ID, OFFICIAL_NO_Navy, RANK_RATE,
    NAME_initial, NAME_surname, FULL_NAME, BASE,
    BLOOD_GROUP, OCGN_SLCG_number, SLCG_ID_CARD_Number
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string cardNo = !string.IsNullOrEmpty(cardNoOverride)
                                ? cardNoOverride
                                : FormatVal(rdr["SLCG_ID_CARD_Number"]);
                            if (cardNo == "-") cardNo = FormatVal(rdr["OCGN_SLCG_number"]);

                            string nameWithInitials = (FormatVal(rdr["NAME_initial"]) + " " + FormatVal(rdr["NAME_surname"])).Replace("-", "").Trim();
                            if (string.IsNullOrEmpty(nameWithInitials)) nameWithInitials = FormatVal(rdr["FULL_NAME"]);

                            string officialNoQr = FormatScgnOfficialNo(rdr["OCGN_SLCG_number"], rdr["OFFICIAL_NO_Navy"]);

                            string qrPayload =
                                "SRI LANKA COAST GUARD ID\n" +
                                "Name: " + nameWithInitials + "\n" +
                                "Rank/Rate: " + FormatVal(rdr["RANK_RATE"]) + "\n" +
                                "Official No (SCGN): " + officialNoQr + "\n" +
                                "SLCG Card No: " + cardNo + "\n" +
                                "NIC: " + FormatVal(rdr["NATIONAL_ID"]) + "\n" +
                                "Base/Ship: " + FormatVal(rdr["BASE"]) + "\n" +
                                "Blood Group: " + FormatVal(rdr["BLOOD_GROUP"]) +
                                (string.IsNullOrEmpty(validTillOverride) ? "" : "\nValid Till: " + validTillOverride);

                            using (var qrGen = new QRCodeGenerator())
                            using (var qrData = qrGen.CreateQrCode(qrPayload, QRCodeGenerator.ECCLevel.M))
                            {
                                var pngQr = new PngByteQRCode(qrData);
                                byte[] qrBytes = pngQr.GetGraphic(6);
                                string qrDataUri = "data:image/png;base64," + Convert.ToBase64String(qrBytes);
                                Response.Write(serializer.Serialize(new { ok = true, qrDataUri = qrDataUri }));
                                Response.Flush();
                                Response.SuppressContent = true;
                                Context.ApplicationInstance.CompleteRequest();
                                return;
                            }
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

        private static string GenerateQrDataUri(string nameWithInitials, string rankRate, string sln, string cardNo, string nic, string baseShip, string blood, string validTill)
        {
            string qrPayload =
                "SRI LANKA COAST GUARD ID\n" +
                "Name: " + nameWithInitials + "\n" +
                "Rank/Rate: " + rankRate + "\n" +
                "Official No (SLN): " + sln + "\n" +
                "SLCG Card No: " + cardNo + "\n" +
                "NIC: " + nic + "\n" +
                "Base/Ship: " + baseShip + "\n" +
                "Blood Group: " + blood +
                (string.IsNullOrEmpty(validTill) || validTill == "-" ? "" : "\nValid Till: " + validTill);

            using (var qrGen = new QRCodeGenerator())
            using (var qrData = qrGen.CreateQrCode(qrPayload, QRCodeGenerator.ECCLevel.M))
            {
                var pngQr = new PngByteQRCode(qrData);
                return "data:image/png;base64," + Convert.ToBase64String(pngQr.GetGraphic(6));
            }
        }

        private static List<Dictionary<string, string>> LoadPersonIssueHistory(SqlConnection con, string nic)
        {
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var cmd = new SqlCommand(@"
SELECT TOP 20
    IssueID, NIC, SLN_NO, CardNo, RankRate, FullName, BaseShip, Designation, ReasonToIssue, DateOfIssueStr, ValidTillStr, IssuedByNIC
FROM (
    SELECT
        IssueID,
        NIC,
        ISNULL(SLN_NO, '') AS SLN_NO,
        ISNULL(CardNo, '') AS CardNo,
        ISNULL(RankRate, '') AS RankRate,
        ISNULL(FullName, '') AS FullName,
        ISNULL(BaseShip, '') AS BaseShip,
        ISNULL(Designation, '') AS Designation,
        ISNULL(ReasonToIssue, '') AS ReasonToIssue,
        CONVERT(VARCHAR(10), DateOfIssue, 23) AS DateOfIssueStr,
        CONVERT(VARCHAR(10), ValidTill, 23) AS ValidTillStr,
        ISNULL(IssuedByNIC, '') AS IssuedByNIC,
        1 AS SortGroup
    FROM dbo.SLCG_ID_Issue_History
    WHERE UPPER(LTRIM(RTRIM(NIC))) = UPPER(LTRIM(RTRIM(@NIC)))

    UNION ALL

    SELECT
        ISNULL(Card_TABLE_ID, 0) AS IssueID,
        ISNULL(NATIONAL_ID_CARD_NUMBER, '') AS NIC,
        ISNULL(OFFICIAL_NO_Navy, '') AS SLN_NO,
        ISNULL(CLCG_CARD_ID, '') AS CardNo,
        ISNULL(RANK_RATE, '') AS RankRate,
        LTRIM(RTRIM(ISNULL(NAME_initial, '') + ' ' + ISNULL(NAME_surname, ''))) AS FullName,
        ISNULL(Establishment, '') AS BaseShip,
        ISNULL(DESIGNATION, '') AS Designation,
        ISNULL(Reason_for_apply, '') AS ReasonToIssue,
        ISNULL(CONVERT(VARCHAR(10), TRY_CONVERT(DATE, DATE_OF_ISSUE), 23), ISNULL(DATE_OF_ISSUE, '')) AS DateOfIssueStr,
        ISNULL(CONVERT(VARCHAR(10), TRY_CONVERT(DATE, VALID_TILL), 23), ISNULL(VALID_TILL, '')) AS ValidTillStr,
        'HRMS' AS IssuedByNIC,
        2 AS SortGroup
    FROM dbo.IDCard
    WHERE UPPER(LTRIM(RTRIM(ISNULL(NATIONAL_ID_CARD_NUMBER, '')))) = UPPER(LTRIM(RTRIM(@NIC)))
) T
ORDER BY SortGroup ASC, IssueID DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic ?? string.Empty);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            list.Add(new Dictionary<string, string>
                            {
                                { "issueId", Convert.ToString(rdr["IssueID"]) },
                                { "nic", Convert.ToString(rdr["NIC"]) },
                                { "sln", FormatVal(rdr["SLN_NO"]) },
                                { "cardNo", FormatVal(rdr["CardNo"]) },
                                { "rankRate", FormatVal(rdr["RankRate"]) },
                                { "fullName", FormatVal(rdr["FullName"]) },
                                { "baseShip", FormatVal(rdr["BaseShip"]) },
                                { "designation", Convert.ToString(rdr["Designation"]) },
                                { "reason", FormatVal(rdr["ReasonToIssue"]) },
                                { "dateOfIssue", FormatVal(rdr["DateOfIssueStr"]) },
                                { "validTill", FormatVal(rdr["ValidTillStr"]) },
                                { "issuedBy", FormatVal(rdr["IssuedByNIC"]) }
                            });
                        }
                    }
                }
            }
            catch
            {
                // Ignore if table not yet created
            }
            return list;
        }

        private void HandleAjaxHistory()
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
    IssueID, NIC, SLN_NO, CardNo, RankRate, FullName, BaseShip, Designation, ReasonToIssue, DateOfIssueStr, ValidTillStr, IssuedByNIC
FROM (
    SELECT
        IssueID,
        NIC,
        ISNULL(SLN_NO, '') AS SLN_NO,
        ISNULL(CardNo, '') AS CardNo,
        ISNULL(RankRate, '') AS RankRate,
        ISNULL(FullName, '') AS FullName,
        ISNULL(BaseShip, '') AS BaseShip,
        ISNULL(Designation, '') AS Designation,
        ISNULL(ReasonToIssue, '') AS ReasonToIssue,
        CONVERT(VARCHAR(10), DateOfIssue, 23) AS DateOfIssueStr,
        CONVERT(VARCHAR(10), ValidTill, 23) AS ValidTillStr,
        ISNULL(IssuedByNIC, '') AS IssuedByNIC,
        1 AS SortGroup
    FROM dbo.SLCG_ID_Issue_History

    UNION ALL

    SELECT
        ISNULL(Card_TABLE_ID, 0) AS IssueID,
        ISNULL(NATIONAL_ID_CARD_NUMBER, '') AS NIC,
        ISNULL(OFFICIAL_NO_Navy, '') AS SLN_NO,
        ISNULL(CLCG_CARD_ID, '') AS CardNo,
        ISNULL(RANK_RATE, '') AS RankRate,
        LTRIM(RTRIM(ISNULL(NAME_initial, '') + ' ' + ISNULL(NAME_surname, ''))) AS FullName,
        ISNULL(Establishment, '') AS BaseShip,
        ISNULL(DESIGNATION, '') AS Designation,
        ISNULL(Reason_for_apply, '') AS ReasonToIssue,
        ISNULL(CONVERT(VARCHAR(10), TRY_CONVERT(DATE, DATE_OF_ISSUE), 23), ISNULL(DATE_OF_ISSUE, '')) AS DateOfIssueStr,
        ISNULL(CONVERT(VARCHAR(10), TRY_CONVERT(DATE, VALID_TILL), 23), ISNULL(VALID_TILL, '')) AS ValidTillStr,
        'HRMS' AS IssuedByNIC,
        2 AS SortGroup
    FROM dbo.IDCard
) T
WHERE (@Search = ''
   OR NIC LIKE '%' + @Search + '%'
   OR SLN_NO LIKE '%' + @Search + '%'
   OR CardNo LIKE '%' + @Search + '%'
   OR FullName LIKE '%' + @Search + '%'
   OR BaseShip LIKE '%' + @Search + '%')
ORDER BY SortGroup ASC, IssueID DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@Search", search);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            rows.Add(new Dictionary<string, string>
                            {
                                { "issueId", Convert.ToString(rdr["IssueID"]) },
                                { "nic", Convert.ToString(rdr["NIC"]) },
                                { "sln", FormatVal(rdr["SLN_NO"]) },
                                { "cardNo", FormatVal(rdr["CardNo"]) },
                                { "rankRate", FormatVal(rdr["RankRate"]) },
                                { "fullName", FormatVal(rdr["FullName"]) },
                                { "baseShip", FormatVal(rdr["BaseShip"]) },
                                { "designation", Convert.ToString(rdr["Designation"]) },
                                { "reason", FormatVal(rdr["ReasonToIssue"]) },
                                { "dateOfIssue", FormatVal(rdr["DateOfIssueStr"]) },
                                { "validTill", FormatVal(rdr["ValidTillStr"]) },
                                { "issuedBy", FormatVal(rdr["IssuedByNIC"]) }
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

        private void HandleAjaxUploadPhoto()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer { MaxJsonLength = 10485760 };

            string nic = (Request.Form["nic"] ?? string.Empty).Trim();
            HttpPostedFile file = Request.Files["photo"];
            if (string.IsNullOrEmpty(nic) || file == null || file.ContentLength <= 0)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = "NIC and photo file are required." }));
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (file.ContentLength > 2 * 1024 * 1024)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = "Photo must be 2 MB or smaller." }));
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string ext = (Path.GetExtension(file.FileName) ?? string.Empty).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                Response.Write(serializer.Serialize(new { ok = false, error = "Only JPG, JPEG, or PNG photos are allowed." }));
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            try
            {
                string folder = @"C:\Uploads\Photos";
                Directory.CreateDirectory(folder);
                string safeNic = Regex.Replace(nic.ToUpperInvariant(), @"[^A-Z0-9_-]", "");
                string fileName = safeNic + "_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + ext;
                string fullPath = Path.Combine(folder, fileName);
                file.SaveAs(fullPath);

                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.SLCG_Person SET PHOTO_PATH = @PhotoPath WHERE LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))) = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@PhotoPath", fullPath);
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                string mime = ext == ".png" ? "image/png" : "image/jpeg";
                string dataUri = "data:" + mime + ";base64," + Convert.ToBase64String(File.ReadAllBytes(fullPath));
                Response.Write(serializer.Serialize(new { ok = true, photoDataUri = dataUri }));
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }

            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private void HandleAjaxLogIssue()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();

            string nic = (Request.QueryString["nic"] ?? string.Empty).Trim();
            string sln = (Request.QueryString["sln"] ?? string.Empty).Trim();
            string cardNo = (Request.QueryString["cardNo"] ?? string.Empty).Trim();
            string rankRate = (Request.QueryString["rankRate"] ?? string.Empty).Trim();
            string fullName = (Request.QueryString["fullName"] ?? string.Empty).Trim();
            string baseShip = (Request.QueryString["baseShip"] ?? string.Empty).Trim();
            string designation = (Request.QueryString["designation"] ?? string.Empty).Trim();
            string reason = (Request.QueryString["reason"] ?? string.Empty).Trim();
            string issueStr = (Request.QueryString["dateOfIssue"] ?? string.Empty).Trim();
            string validStr = (Request.QueryString["validTill"] ?? string.Empty).Trim();
            string issuedBy = (Session["NIC_Number"] as string ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(nic))
            {
                Response.Write(serializer.Serialize(new { ok = false, error = "NIC is required." }));
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            DateTime dateOfIssue = DateTime.TryParseExact(issueStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedIssue)
                ? parsedIssue.Date
                : DateTime.Today;
            DateTime validTill = DateTime.TryParseExact(validStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedValid)
                ? parsedValid.Date
                : dateOfIssue.AddYears(3);

            try
            {
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
IF NOT EXISTS (
    SELECT 1 FROM dbo.SLCG_ID_Issue_History
    WHERE UPPER(LTRIM(RTRIM(NIC))) = UPPER(LTRIM(RTRIM(@NIC)))
      AND ISNULL(CardNo, '') = @CardNo
      AND DateOfIssue = @DateOfIssue
      AND IssuedUtc >= DATEADD(MINUTE, -5, SYSUTCDATETIME())
)
BEGIN
    INSERT INTO dbo.SLCG_ID_Issue_History
        (NIC, SLN_NO, CardNo, RankRate, FullName, BaseShip, Designation, ReasonToIssue, DateOfIssue, ValidTill, IssuedByNIC)
    VALUES
        (@NIC, @SLN, @CardNo, @RankRate, @FullName, @BaseShip, @Designation, @ReasonToIssue, @DateOfIssue, @ValidTill, @IssuedByNIC);
END;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    cmd.Parameters.AddWithValue("@SLN", sln);
                    cmd.Parameters.AddWithValue("@CardNo", cardNo);
                    cmd.Parameters.AddWithValue("@RankRate", rankRate);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@BaseShip", baseShip);
                    cmd.Parameters.AddWithValue("@Designation", designation);
                    cmd.Parameters.AddWithValue("@ReasonToIssue", reason);
                    cmd.Parameters.AddWithValue("@DateOfIssue", dateOfIssue);
                    cmd.Parameters.AddWithValue("@ValidTill", validTill);
                    cmd.Parameters.AddWithValue("@IssuedByNIC", issuedBy);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                Response.Write(serializer.Serialize(new { ok = true }));
            }
            catch (Exception ex)
            {
                Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
            }
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private static string FormatDmy(string iso)
        {
            if (DateTime.TryParseExact(iso, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                return dt.ToString("dd/MM/yyyy");
            return iso;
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

        private static string FormatScgnOfficialNo(object scgnObj, object fallbackSlnObj)
        {
            string scgn = FormatVal(scgnObj);
            if (scgn != "-")
            {
                if (scgn.StartsWith("SCGN", StringComparison.OrdinalIgnoreCase) ||
                    scgn.StartsWith("OCGN", StringComparison.OrdinalIgnoreCase))
                    return scgn;
                return "SCGN " + scgn;
            }
            return FormatVal(fallbackSlnObj);
        }

        private static string FormatVal(object val)
        {
            if (val == null || val == DBNull.Value) return "-";
            string s = Convert.ToString(val).Trim();
            return string.IsNullOrEmpty(s) ? "-" : s;
        }
    }
}
