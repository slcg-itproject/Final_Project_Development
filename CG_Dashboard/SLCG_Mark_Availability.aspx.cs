using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class SLCG_Mark_Availability : Page
    {
        private const string OfficerPredicateSql = "(UPPER(LTRIM(RTRIM(ISNULL(PersonType,'')))) = 'OFFICER' OR UPPER(ISNULL(SLCG_ID_TYPE,'')) LIKE '%OCGN%')";
        private static readonly object SchemaLock = new object();
        private static bool schemaVerified;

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
                    WriteJsonError(401, "Unauthorized");
                    return;
                }
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "markavailability"))
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ajax"]))
                {
                    WriteJsonError(403, "Forbidden");
                    return;
                }
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            EnsureSchema();

            if (string.Equals(Request.QueryString["ajax"], "search", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxSearch();
                return;
            }
        }

        private void WriteJsonError(int statusCode, string message)
        {
            Response.Clear();
            Response.StatusCode = statusCode;
            Response.ContentType = "application/json; charset=utf-8";
            Response.Write(new JavaScriptSerializer().Serialize(new { ok = false, error = message }));
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private void HandleAjaxSearch()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();

            string cat = (Request.QueryString["cat"] ?? "OFFICER").Trim().ToUpperInvariant();
            string term = (Request.QueryString["q"] ?? string.Empty).Trim();

            var rows = new List<Dictionary<string, string>>();
            if (!string.IsNullOrEmpty(term) && !string.IsNullOrWhiteSpace(HrmsConnectionString))
            {
                try
                {
                    var clauses = new List<string>
                    {
                        cat == "SAILOR" ? "NOT " + OfficerPredicateSql : OfficerPredicateSql
                    };
                    var parameters = new List<SqlParameter>();
                    var tokens = term.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    int limit = Math.Min(5, tokens.Length);
                    for (int i = 0; i < limit; i++)
                    {
                        string p = "@t" + i;
                        clauses.Add($"(ISNULL(NATIONAL_ID,'') LIKE {p} OR ISNULL(OFFICIAL_NO_Navy,'') LIKE {p} OR ISNULL(OCGN_SLCG_number,'') LIKE {p} OR ISNULL(NAME_initial,'') LIKE {p} OR ISNULL(NAME_surname,'') LIKE {p} OR ISNULL(FIRST_NAME,'') LIKE {p} OR ISNULL(FULL_NAME,'') LIKE {p} OR ISNULL(RANK_RATE,'') LIKE {p} OR ISNULL(BASE,'') LIKE {p} OR ISNULL(Station,'') LIKE {p})");
                        parameters.Add(new SqlParameter(p, "%" + tokens[i] + "%"));
                    }

                    string sql = $@"
                        SELECT TOP 50
                            LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))) AS NIC,
                            COALESCE(NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)),''), NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)),''), LTRIM(RTRIM(NATIONAL_ID))) AS OfficialNo,
                            COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(NAME_initial,'') + ' ' + ISNULL(NAME_surname,''))), ''), NULLIF(LTRIM(RTRIM(FULL_NAME)),''), LTRIM(RTRIM(NATIONAL_ID))) AS FullName,
                            ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), '-') AS RankRate,
                            ISNULL(NULLIF(LTRIM(RTRIM(BASE)),''), '(Unassigned)') AS BaseName,
                            ISNULL(NULLIF(LTRIM(RTRIM(AVAILABILITY)),''), '-') AS Availability
                        FROM dbo.SLCG_Person
                        WHERE {string.Join(" AND ", clauses)}
                        ORDER BY BaseName, RankRate, OfficialNo;";

                    using (var con = new SqlConnection(HrmsConnectionString))
                    using (var cmd = new SqlCommand(sql, con) { CommandTimeout = 8 })
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                        con.Open();
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                rows.Add(new Dictionary<string, string>
                                {
                                    { "NIC", Convert.ToString(rdr["NIC"]) },
                                    { "OfficialNo", Convert.ToString(rdr["OfficialNo"]) },
                                    { "FullName", Convert.ToString(rdr["FullName"]) },
                                    { "RankRate", Convert.ToString(rdr["RankRate"]) },
                                    { "BaseName", Convert.ToString(rdr["BaseName"]) },
                                    { "Availability", Convert.ToString(rdr["Availability"]) }
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
                    Response.Flush();
                    Response.SuppressContent = true;
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }

            Response.Write(serializer.Serialize(new { ok = true, rows = rows }));
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSelectPerson_Click(object sender, EventArgs e)
        {
            litStatus.Text = string.Empty;
            string selectedNic = (hfSelectedNic.Value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(selectedNic)) return;
            LoadSelectedPerson(selectedNic);
        }

        private void LoadSelectedPerson(string nic)
        {
            if (string.IsNullOrWhiteSpace(HrmsConnectionString)) return;

            using (var con = new SqlConnection(HrmsConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1
                        LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))) AS NIC,
                        COALESCE(NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)),''), NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)),''), LTRIM(RTRIM(NATIONAL_ID))) AS OfficialNo,
                        COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(NAME_initial,'') + ' ' + ISNULL(NAME_surname,''))), ''), NULLIF(LTRIM(RTRIM(FULL_NAME)),''), LTRIM(RTRIM(NATIONAL_ID))) AS FullName,
                        ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), '-') AS RankRate,
                        ISNULL(NULLIF(LTRIM(RTRIM(BASE)),''), '(Unassigned)') AS BaseName,
                        ISNULL(NULLIF(LTRIM(RTRIM(AVAILABILITY)),''), '-') AS Availability
                    FROM dbo.SLCG_Person
                    WHERE LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))) = @NIC;", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            pnlUpdateAvailability.Visible = false;
                            ShowStatus("Selected personnel record was not found.", false);
                            return;
                        }
                        lblSelNic.Text = HttpUtility.HtmlEncode(Convert.ToString(rdr["NIC"]));
                        lblSelOfficialNo.Text = HttpUtility.HtmlEncode(Convert.ToString(rdr["OfficialNo"]));
                        lblSelHeaderName.Text = HttpUtility.HtmlEncode(Convert.ToString(rdr["FullName"]));
                        lblSelRankRate.Text = HttpUtility.HtmlEncode(Convert.ToString(rdr["RankRate"]));
                        lblSelBase.Text = HttpUtility.HtmlEncode(Convert.ToString(rdr["BaseName"]));
                        string curAvail = Convert.ToString(rdr["Availability"]);
                        lblSelCurrentAvail.Text = HttpUtility.HtmlEncode(curAvail);
                        bool isActive = curAvail.Equals("ON STATION", StringComparison.OrdinalIgnoreCase) ||
                                        curAvail.Equals("ACTIVE", StringComparison.OrdinalIgnoreCase) ||
                                        curAvail.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase);
                        hfTargetStatus.Value = isActive ? "ACTIVE" : "INACTIVE";
                    }
                }

                using (var cmdHist = new SqlCommand(@"
                    SELECT TOP 50 AvailabilityStatus, Reason, MarkedByNIC, MarkedUtc
                    FROM dbo.SLCG_Availability_History
                    WHERE NATIONAL_ID = @NIC
                    ORDER BY HistoryID DESC;", con))
                using (var da = new SqlDataAdapter(cmdHist))
                {
                    cmdHist.Parameters.AddWithValue("@NIC", nic);
                    var dt = new DataTable();
                    da.Fill(dt);
                    gvAvailabilityHistory.DataSource = dt;
                    gvAvailabilityHistory.DataBind();
                    lblHistoryCount.Text = dt.Rows.Count == 1 ? "1 record" : dt.Rows.Count + " records";
                }
            }

            pnlUpdateAvailability.Visible = true;
        }

        protected void btnSaveAvailability_Click(object sender, EventArgs e)
        {
            string selectedNic = (hfSelectedNic.Value ?? string.Empty).Trim();
            string password = txtVerifyPassword.Text ?? string.Empty;
            txtVerifyPassword.Text = string.Empty;

            if (string.IsNullOrEmpty(selectedNic))
            {
                ShowStatus("Please search and select a person first.", false);
                return;
            }

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    password,
                    out pwdError))
            {
                ShowStatus(string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed. Changes were not saved." : HttpUtility.HtmlEncode(pwdError), false);
                LoadSelectedPerson(selectedNic);
                return;
            }

            string target = (hfTargetStatus.Value ?? "ACTIVE").Trim().ToUpperInvariant();
            string dbStatus = (target == "INACTIVE") ? "OUT OF STATION" : "ON STATION";
            string selectedReason = (ddlReason.SelectedValue ?? "Change of Appointment").Trim();
            string finalReason = selectedReason;

            if (string.Equals(selectedReason, "Other", StringComparison.OrdinalIgnoreCase))
            {
                string otherText = (txtOtherReason.Text ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(otherText))
                {
                    ShowStatus("Please enter the reason when 'Other' is selected.", false);
                    LoadSelectedPerson(selectedNic);
                    return;
                }
                finalReason = otherText;
            }

            string markedBy = (Session["NIC_Number"] as string ?? string.Empty).Trim();

            using (var con = new SqlConnection(HrmsConnectionString))
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        using (var cmdIns = new SqlCommand(@"
                            INSERT INTO dbo.SLCG_Availability_History
                                (NATIONAL_ID, OfficialNo, FullName, RankRate, BaseShip, AvailabilityStatus, Reason, MarkedByNIC)
                            SELECT TOP 1
                                LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))),
                                COALESCE(NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)),''), NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)),''), LTRIM(RTRIM(NATIONAL_ID))),
                                COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(NAME_initial,'') + ' ' + ISNULL(NAME_surname,''))), ''), NULLIF(LTRIM(RTRIM(FULL_NAME)),''), LTRIM(RTRIM(NATIONAL_ID))),
                                RANK_RATE,
                                BASE,
                                @Status, @Reason, @MarkedBy
                            FROM dbo.SLCG_Person
                            WHERE LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))) = @NIC;", con, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@NIC", selectedNic);
                            cmdIns.Parameters.AddWithValue("@Status", dbStatus);
                            cmdIns.Parameters.AddWithValue("@Reason", finalReason);
                            cmdIns.Parameters.AddWithValue("@MarkedBy", string.IsNullOrEmpty(markedBy) ? (object)DBNull.Value : markedBy);
                            cmdIns.ExecuteNonQuery();
                        }

                        using (var cmdUpd = new SqlCommand(
                            "UPDATE dbo.SLCG_Person SET AVAILABILITY = @Status WHERE LTRIM(RTRIM(ISNULL(NATIONAL_ID,''))) = @NIC;", con, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@Status", dbStatus);
                            cmdUpd.Parameters.AddWithValue("@NIC", selectedNic);
                            cmdUpd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Unable to update availability: " + HttpUtility.HtmlEncode(ex.Message), false);
                        LoadSelectedPerson(selectedNic);
                        return;
                    }
                }
            }

            txtOtherReason.Text = string.Empty;
            ShowStatus($"Availability updated to <strong>{(target == "INACTIVE" ? "Inactive (OUT OF STATION)" : "Active (ON STATION)")}</strong> &mdash; Reason: {HttpUtility.HtmlEncode(finalReason)}.", true);
            LoadSelectedPerson(selectedNic);
        }

        private void ShowStatus(string html, bool success)
        {
            litStatus.Text = $"<div class='alert {(success ? "alert-success" : "alert-danger")} alert-dismissible fade show mb-3'>{html}<button type='button' class='close' data-dismiss='alert'><span>&times;</span></button></div>";
        }

        private void EnsureSchema()
        {
            if (schemaVerified || string.IsNullOrWhiteSpace(HrmsConnectionString)) return;
            lock (SchemaLock)
            {
                if (schemaVerified) return;
                using (var con = new SqlConnection(HrmsConnectionString))
                using (var cmd = new SqlCommand(@"
                    IF OBJECT_ID('dbo.SLCG_Availability_History', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.SLCG_Availability_History (
                            HistoryID INT IDENTITY(1,1) PRIMARY KEY,
                            NATIONAL_ID VARCHAR(30) NOT NULL,
                            OfficialNo VARCHAR(30) NULL,
                            FullName VARCHAR(200) NULL,
                            RankRate VARCHAR(50) NULL,
                            BaseShip VARCHAR(50) NULL,
                            AvailabilityStatus VARCHAR(30) NOT NULL,
                            Reason NVARCHAR(300) NOT NULL,
                            MarkedByNIC VARCHAR(30) NULL,
                            MarkedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Avail_MarkedUtc DEFAULT SYSUTCDATETIME()
                        );
                        CREATE INDEX IX_SLCG_Avail_History_NIC ON dbo.SLCG_Availability_History (NATIONAL_ID, HistoryID DESC);
                    END;", con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                schemaVerified = true;
            }
        }
    }
}
