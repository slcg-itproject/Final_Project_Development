using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Cadre_Details : Page
    {
        private const string OfficerPredicateSql = "(UPPER(LTRIM(RTRIM(ISNULL(PersonType,'')))) = 'OFFICER' OR UPPER(ISNULL(SLCG_ID_TYPE,'')) LIKE '%OCGN%')";
        private const string MalePredicateSql = "UPPER(LTRIM(RTRIM(ISNULL(GENDER,'')))) = 'MALE'";
        private const string FemalePredicateSql = "UPPER(LTRIM(RTRIM(ISNULL(GENDER,'')))) = 'FEMALE'";
        private const string ShipCraftPredicateSql = "(UPPER(LTRIM(RTRIM(ISNULL(BASE,'')))) LIKE 'CG %' OR UPPER(LTRIM(RTRIM(ISNULL(BASE,'')))) LIKE 'SLCGS %' OR UPPER(LTRIM(RTRIM(ISNULL(BASE,'')))) IN ('SLCG SURAKSHA', 'SLCG JAYESAGARA'))";

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (string.Equals(Request.QueryString["ajax"], "modal", StringComparison.OrdinalIgnoreCase))
            {
                HandleAjaxModalSearch();
                return;
            }

            if (!PermissionManager.CanAccessUrlForCurrentUser("Cadre_Details.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ddlAvailability.SelectedValue = "ACTIVE_SLCG";
                LoadBaseDropdown();
                LoadCadreDashboard();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            if (sender == ddlAvailability)
            {
                string prevBase = ddlBaseFilter.SelectedValue;
                LoadBaseDropdown();
                if (!string.IsNullOrEmpty(prevBase) && ddlBaseFilter.Items.FindByValue(prevBase) != null)
                {
                    ddlBaseFilter.SelectedValue = prevBase;
                }
            }
            LoadCadreDashboard();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCadreDashboard();
        }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            ddlAvailability.SelectedValue = "ACTIVE_SLCG";
            ddlCategoryFilter.SelectedValue = "ALL";
            LoadBaseDropdown();
            ddlBaseFilter.SelectedValue = "ALL";
            LoadCadreDashboard();
        }

        private string GetHrmsConnStr()
        {
            string cs = BarDatabaseHelper.GetHrmsConnectionString(4);
            if (!string.IsNullOrWhiteSpace(cs)) return cs;
            return ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
        }

        private string GetAvailabilityPredicate(string overrideVal = null)
        {
            string val = overrideVal ?? ddlAvailability.SelectedValue;
            if (string.Equals(val, "ACTIVE_SLCG", StringComparison.OrdinalIgnoreCase))
                return "UPPER(LTRIM(RTRIM(ISNULL(AVAILABILITY,'')))) IN ('ON STATION', 'ACTIVE', 'AVAILABLE')";
            if (string.Equals(val, "INACTIVE_SLCG", StringComparison.OrdinalIgnoreCase))
                return "UPPER(LTRIM(RTRIM(ISNULL(AVAILABILITY,'')))) NOT IN ('ON STATION', 'ACTIVE', 'AVAILABLE')";
            return "";
        }

        private string BuildWhereClause(List<SqlParameter> parameters, string availOverride = null, string baseOverride = null, string catOverride = null)
        {
            var clauses = new List<string>();

            string availPredicate = GetAvailabilityPredicate(availOverride);
            if (!string.IsNullOrEmpty(availPredicate))
            {
                clauses.Add(availPredicate);
            }

            string baseVal = baseOverride ?? ddlBaseFilter.SelectedValue;
            if (!string.IsNullOrEmpty(baseVal) && baseVal != "ALL")
            {
                if (baseVal == "__UNASSIGNED__")
                {
                    clauses.Add("(BASE IS NULL OR LTRIM(RTRIM(BASE)) IN ('', 'Select', 'SELECT'))");
                }
                else
                {
                    clauses.Add("LTRIM(RTRIM(ISNULL(BASE,''))) = @baseFilter");
                    parameters.Add(new SqlParameter("@baseFilter", baseVal));
                }
            }

            string catVal = catOverride ?? ddlCategoryFilter.SelectedValue;
            if (catVal == "OFFICER")
            {
                clauses.Add(OfficerPredicateSql);
            }
            else if (catVal == "SAILOR")
            {
                clauses.Add("NOT " + OfficerPredicateSql);
            }

            return clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : "";
        }

        private void LoadBaseDropdown()
        {
            ddlBaseFilter.Items.Clear();
            ddlBaseFilter.Items.Add(new ListItem("All Bases / Ships", "ALL"));

            string cs = GetHrmsConnStr();
            if (string.IsNullOrWhiteSpace(cs)) return;

            try
            {
                using (var conn = new SqlConnection(cs))
                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 5;
                    string availPredicate = GetAvailabilityPredicate();
                    string availFilter = string.IsNullOrEmpty(availPredicate) ? "" : "WHERE " + availPredicate;
                    cmd.CommandText = @"
                        SELECT
                            CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                 THEN '__UNASSIGNED__'
                                 ELSE LTRIM(RTRIM(BASE)) END AS BaseKey,
                            CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                 THEN '(Unassigned Base/Ship)'
                                 ELSE LTRIM(RTRIM(BASE)) END AS BaseLabel,
                            COUNT(*) AS Cnt
                        FROM dbo.SLCG_Person
                        " + availFilter + @"
                        GROUP BY
                            CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                 THEN '__UNASSIGNED__'
                                 ELSE LTRIM(RTRIM(BASE)) END,
                            CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                 THEN '(Unassigned Base/Ship)'
                                 ELSE LTRIM(RTRIM(BASE)) END
                        ORDER BY Cnt DESC, BaseLabel";

                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string key = rdr["BaseKey"].ToString();
                            string label = $"{rdr["BaseLabel"]} ({Convert.ToInt32(rdr["Cnt"]):N0})";
                            ddlBaseFilter.Items.Add(new ListItem(label, key));
                        }
                    }
                }
            }
            catch { }
        }

        private void LoadCadreDashboard()
        {
            litAlert.Text = "";
            string cs = GetHrmsConnStr();
            if (string.IsNullOrWhiteSpace(cs))
            {
                litAlert.Text = "<div class='alert alert-danger'>CGHRMS connection string is not configured or the HRMS server is unreachable.</div>";
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cs))
                {
                    conn.Open();

                    var whereParams = new List<SqlParameter>();
                    string whereSql = BuildWhereClause(whereParams);

                    int total = 0, officers = 0, sailors = 0, males = 0, females = 0;
                    int shipsTotal = 0, shipsUnits = 0, estTotal = 0, estUnits = 0;

                    using (var cmd = CreateCommand(conn, $@"
                        SELECT
                            COUNT(*) AS TotalCount,
                            SUM(CASE WHEN {OfficerPredicateSql} THEN 1 ELSE 0 END) AS Officers,
                            SUM(CASE WHEN NOT {OfficerPredicateSql} THEN 1 ELSE 0 END) AS Sailors,
                            SUM(CASE WHEN {MalePredicateSql} THEN 1 ELSE 0 END) AS Males,
                            SUM(CASE WHEN {FemalePredicateSql} THEN 1 ELSE 0 END) AS Females,
                            SUM(CASE WHEN {ShipCraftPredicateSql} THEN 1 ELSE 0 END) AS ShipsTotal,
                            COUNT(DISTINCT CASE WHEN {ShipCraftPredicateSql} THEN LTRIM(RTRIM(BASE)) END) AS ShipsUnits,
                            SUM(CASE WHEN NOT {ShipCraftPredicateSql} THEN 1 ELSE 0 END) AS EstTotal,
                            COUNT(DISTINCT CASE WHEN NOT {ShipCraftPredicateSql} THEN ISNULL(NULLIF(LTRIM(RTRIM(BASE)),''), '(Unassigned)') END) AS EstUnits
                        FROM dbo.SLCG_Person
                        {whereSql}", whereParams))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            total = rdr["TotalCount"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["TotalCount"]);
                            officers = rdr["Officers"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["Officers"]);
                            sailors = rdr["Sailors"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["Sailors"]);
                            males = rdr["Males"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["Males"]);
                            females = rdr["Females"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["Females"]);
                            shipsTotal = rdr["ShipsTotal"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["ShipsTotal"]);
                            shipsUnits = rdr["ShipsUnits"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["ShipsUnits"]);
                            estTotal = rdr["EstTotal"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["EstTotal"]);
                            estUnits = rdr["EstUnits"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["EstUnits"]);
                        }
                    }

                    lblShipsCraftTotal.Text = shipsTotal.ToString("N0");
                    lblShipsCraftSub.Text = $"{shipsUnits:N0} Ships / Craft | Click for details";
                    lblEstablishmentsTotal.Text = estTotal.ToString("N0");
                    lblEstablishmentsSub.Text = $"{estUnits:N0} Establishments | Click for details";

                    lblTopOfficersCount.Text = officers.ToString("N0");
                    lblTopSailorsCount.Text = sailors.ToString("N0");
                    lblTopBasesCount.Text = estTotal.ToString("N0");
                    lblTopShipsCount.Text = shipsTotal.ToString("N0");

                    BindKpisAndRatios(total, officers, sailors, males, females);

                    // Station wise
                    var stationDt = FillTable(conn, $@"
                        SELECT
                            CASE WHEN NULLIF(LTRIM(RTRIM(Station)),'') IS NULL OR UPPER(LTRIM(RTRIM(Station))) = 'SELECT'
                                 THEN '(Unassigned)'
                                 ELSE LTRIM(RTRIM(Station)) END AS StationName,
                            SUM(CASE WHEN {OfficerPredicateSql} THEN 1 ELSE 0 END) AS Officers,
                            SUM(CASE WHEN NOT {OfficerPredicateSql} THEN 1 ELSE 0 END) AS Sailors,
                            SUM(CASE WHEN {MalePredicateSql} THEN 1 ELSE 0 END) AS MaleCount,
                            SUM(CASE WHEN {FemalePredicateSql} THEN 1 ELSE 0 END) AS FemaleCount,
                            COUNT(*) AS TotalCount
                        FROM dbo.SLCG_Person
                        {whereSql}
                        GROUP BY
                            CASE WHEN NULLIF(LTRIM(RTRIM(Station)),'') IS NULL OR UPPER(LTRIM(RTRIM(Station))) = 'SELECT'
                                 THEN '(Unassigned)'
                                 ELSE LTRIM(RTRIM(Station)) END
                        ORDER BY TotalCount DESC, StationName", whereParams);

                    EnrichComplementTable(stationDt, total);
                    gvStationWise.DataSource = stationDt;
                    gvStationWise.DataBind();
                    lblStationTableBadge.Text = $"{stationDt.Rows.Count} Stations";

                    // Top Ranks for Decision Support Charts
                    var rankDt = FillTable(conn, $@"
                        SELECT TOP 6
                            ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)), ''), 'Unspecified') AS RankName,
                            COUNT(*) AS TotalCount
                        FROM dbo.SLCG_Person
                        {whereSql}
                        GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)), ''), 'Unspecified')
                        ORDER BY TotalCount DESC, RankName", whereParams);

                    var chartStations = new List<object>();
                    int stLimit = Math.Min(6, stationDt.Rows.Count);
                    for (int i = 0; i < stLimit; i++)
                    {
                        var r = stationDt.Rows[i];
                        chartStations.Add(new
                        {
                            name = Convert.ToString(r["StationName"]),
                            officers = Convert.ToInt32(r["Officers"]),
                            sailors = Convert.ToInt32(r["Sailors"]),
                            total = Convert.ToInt32(r["TotalCount"])
                        });
                    }

                    var chartRanks = new List<object>();
                    foreach (DataRow r in rankDt.Rows)
                    {
                        chartRanks.Add(new
                        {
                            name = Convert.ToString(r["RankName"]),
                            total = Convert.ToInt32(r["TotalCount"])
                        });
                    }

                    var serializer = new JavaScriptSerializer();
                    hdnCadreChartJson.Value = serializer.Serialize(new
                    {
                        totals = new { total, officers, sailors, males, females },
                        stations = chartStations,
                        ranks = chartRanks
                    });
                }
            }
            catch (Exception ex)
            {
                litAlert.Text = $"<div class='alert alert-danger'>Unable to load cadre data from SLCG_HRMS: {HttpUtility.HtmlEncode(ex.Message)}</div>";
            }
        }

        private void BindKpisAndRatios(int total, int officers, int sailors, int males, int females)
        {
            double offPct = total > 0 ? (officers * 100.0 / total) : 0.0;
            double sailPct = total > 0 ? (sailors * 100.0 / total) : 0.0;

            string offSailRatio = officers > 0
                ? $"1 : {(sailors * 1.0 / officers):0.0}"
                : (sailors > 0 ? $"0 : {sailors}" : "0 : 0");

            int knownGender = males + females;
            double malePct = knownGender > 0 ? (males * 100.0 / knownGender) : 0.0;
            double femalePct = knownGender > 0 ? (females * 100.0 / knownGender) : 0.0;
            string mfRatio = females > 0
                ? $"{(males * 1.0 / females):0.0} : 1"
                : (males > 0 ? $"{males} : 0" : "0 : 0");

            // Visual proportion bars
            barOfficerSeg.Style["width"] = offPct.ToString("0.##", CultureInfo.InvariantCulture) + "%";
            barSailorSeg.Style["width"] = sailPct.ToString("0.##", CultureInfo.InvariantCulture) + "%";
            lblRatioOffCount.Text = officers.ToString("N0");
            lblRatioOffPct.Text = offPct.ToString("0.0") + "%";
            lblRatioSailCount.Text = sailors.ToString("N0");
            lblRatioSailPct.Text = sailPct.ToString("0.0") + "%";
            lblRatioOffSailDetail.Text = $"{offSailRatio} (1 Officer per {(officers > 0 ? (sailors * 1.0 / officers).ToString("0.0") : "0")} Sailors)";

            barMaleSeg.Style["width"] = malePct.ToString("0.##", CultureInfo.InvariantCulture) + "%";
            barFemaleSeg.Style["width"] = femalePct.ToString("0.##", CultureInfo.InvariantCulture) + "%";
            lblMaleCount.Text = males.ToString("N0");
            lblMalePct.Text = malePct.ToString("0.0") + "%";
            lblFemaleCount.Text = females.ToString("N0");
            lblFemalePct.Text = femalePct.ToString("0.0") + "%";
            lblRatioGenderDetail.Text = $"{mfRatio} ({malePct:0.1}% Male / {femalePct:0.1}% Female)";
        }

        private const string PersonnelDisplayNameSql = "COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(NAME_initial,'') + ' ' + ISNULL(NAME_surname,''))), ''), NULLIF(LTRIM(RTRIM(FULL_NAME)),''), LTRIM(RTRIM(NATIONAL_ID)))";
        private const string PersonnelContactNoSql = "COALESCE(NULLIF(LTRIM(RTRIM(CONTACT_NUMBERS)),''), NULLIF(LTRIM(RTRIM(mobile)),''), NULLIF(LTRIM(RTRIM(PERMANENT_TELEPHONE)),''), '-')";

        private static void AppendPersonnelSearchClauses(string term, List<string> extraClauses, List<SqlParameter> parameters)
        {
            if (string.IsNullOrWhiteSpace(term)) return;
            var tokens = term.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int limit = Math.Min(5, tokens.Length);
            for (int i = 0; i < limit; i++)
            {
                string paramName = "@term" + i;
                extraClauses.Add($"(ISNULL(OFFICIAL_NO_Navy,'') LIKE {paramName} OR ISNULL(OCGN_SLCG_number,'') LIKE {paramName} OR ISNULL(NATIONAL_ID,'') LIKE {paramName} OR ISNULL(NAME_initial,'') LIKE {paramName} OR ISNULL(NAME_surname,'') LIKE {paramName} OR ISNULL(FIRST_NAME,'') LIKE {paramName} OR ISNULL(FULL_NAME,'') LIKE {paramName} OR ISNULL(RANK_RATE,'') LIKE {paramName} OR ISNULL(BASE,'') LIKE {paramName} OR ISNULL(Station,'') LIKE {paramName})");
                parameters.Add(new SqlParameter(paramName, "%" + tokens[i] + "%"));
            }
        }

        private void HandleAjaxModalSearch()
        {
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();

            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic) || !AccessControlService.HasAccess("/Cadre_Details.aspx"))
            {
                Response.StatusCode = 401;
                Response.Write("{\"ok\":false,\"error\":\"Unauthorized\"}");
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string mode = (Request.QueryString["mode"] ?? "ALL").Trim();
            string term = (Request.QueryString["q"] ?? "").Trim();
            string avail = (Request.QueryString["avail"] ?? "ACTIVE_SLCG").Trim();
            string baseVal = (Request.QueryString["base"] ?? "ALL").Trim();
            string cat = (Request.QueryString["cat"] ?? "ALL").Trim();

            string cs = GetHrmsConnStr();
            if (string.IsNullOrWhiteSpace(cs))
            {
                Response.Write(serializer.Serialize(new { ok = false, error = "CGHRMS not configured" }));
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cs))
                {
                    conn.Open();
                    var whereParams = new List<SqlParameter>();
                    string baseWhere = BuildWhereClause(whereParams, avail, baseVal, cat);

                    if (mode == "RANK_WISE")
                    {
                        string sql = $@"
                            SELECT
                                ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), 'Unspecified') AS BaseName,
                                SUM(CASE WHEN {MalePredicateSql} THEN 1 ELSE 0 END) AS ColA,
                                SUM(CASE WHEN {FemalePredicateSql} THEN 1 ELSE 0 END) AS ColB,
                                COUNT(*) AS TotalCount
                            FROM dbo.SLCG_Person
                            {baseWhere}
                            GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), 'Unspecified')
                            ORDER BY TotalCount DESC, BaseName";

                        var dt = FillTable(conn, sql, whereParams);
                        int grandTotal = 0;
                        foreach (DataRow r in dt.Rows) grandTotal += Convert.ToInt32(r["TotalCount"]);

                        var rows = new List<Dictionary<string, string>>();
                        foreach (DataRow r in dt.Rows)
                        {
                            string rk = Convert.ToString(r["BaseName"]);
                            if (!string.IsNullOrEmpty(term) && rk.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0) continue;
                            int a = Convert.ToInt32(r["ColA"]);
                            int b = Convert.ToInt32(r["ColB"]);
                            int tot = Convert.ToInt32(r["TotalCount"]);
                            string ratio = b > 0 ? $"{(a * 1.0 / b):0.0} : 1" : (a > 0 ? $"{a} : 0" : "-");
                            double sharePct = grandTotal > 0 ? tot * 100.0 / grandTotal : 0;
                            rows.Add(new Dictionary<string, string>
                            {
                                { "BaseName", rk },
                                { "ColA", a.ToString("N0") },
                                { "ColB", b.ToString("N0") },
                                { "TotalCount", tot.ToString("N0") },
                                { "RatioText", ratio },
                                { "PctText", $"{sharePct:0.1}% of total" }
                            });
                        }
                        Response.Write(serializer.Serialize(new { ok = true, kind = "ratio", rows = rows }));
                    }
                    else if (mode == "OFF_SAIL_RATIO" || mode == "GENDER_RATIO" || mode == "SHIPS_CRAFT" || mode == "ESTABLISHMENTS" || mode == "BASE_WISE")
                    {
                        bool isGender = (mode == "GENDER_RATIO");
                        bool isShips = (mode == "SHIPS_CRAFT");
                        bool isEst = (mode == "ESTABLISHMENTS");

                        var unitClauses = new List<string>();
                        if (!string.IsNullOrEmpty(baseWhere)) unitClauses.Add(baseWhere.Substring(6));
                        if (isShips) unitClauses.Add(ShipCraftPredicateSql);
                        if (isEst) unitClauses.Add("NOT " + ShipCraftPredicateSql);
                        string unitWhere = unitClauses.Count > 0 ? "WHERE " + string.Join(" AND ", unitClauses) : "";

                        string colAExpr = isGender ? $"SUM(CASE WHEN {MalePredicateSql} THEN 1 ELSE 0 END)" : $"SUM(CASE WHEN {OfficerPredicateSql} THEN 1 ELSE 0 END)";
                        string colBExpr = isGender ? $"SUM(CASE WHEN {FemalePredicateSql} THEN 1 ELSE 0 END)" : $"SUM(CASE WHEN NOT {OfficerPredicateSql} THEN 1 ELSE 0 END)";

                        string sql = $@"
                            SELECT
                                CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                     THEN '(Unassigned)'
                                     ELSE LTRIM(RTRIM(BASE)) END AS BaseName,
                                {colAExpr} AS ColA,
                                {colBExpr} AS ColB,
                                COUNT(*) AS TotalCount
                            FROM dbo.SLCG_Person
                            {unitWhere}
                            GROUP BY CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                          THEN '(Unassigned)' ELSE LTRIM(RTRIM(BASE)) END
                            ORDER BY TotalCount DESC, BaseName";

                        var dt = FillTable(conn, sql, whereParams);
                        var rows = new List<Dictionary<string, string>>();
                        foreach (DataRow r in dt.Rows)
                        {
                            string bn = Convert.ToString(r["BaseName"]);
                            if (!string.IsNullOrEmpty(term) && bn.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0) continue;
                            int a = Convert.ToInt32(r["ColA"]);
                            int b = Convert.ToInt32(r["ColB"]);
                            int tot = Convert.ToInt32(r["TotalCount"]);
                            string ratio = isGender
                                ? (b > 0 ? $"{(a * 1.0 / b):0.0} : 1" : (a > 0 ? $"{a} : 0" : "-"))
                                : (a > 0 ? $"1 : {(b * 1.0 / a):0.0}" : (b > 0 ? $"0 : {b}" : "-"));
                            double ap = tot > 0 ? a * 100.0 / tot : 0;
                            double bp = tot > 0 ? b * 100.0 / tot : 0;
                            string pct = isGender ? $"M: {ap:0.0}% | F: {bp:0.0}%" : $"Off: {ap:0.0}% | Sail: {bp:0.0}%";
                            rows.Add(new Dictionary<string, string>
                            {
                                { "BaseName", bn },
                                { "ColA", a.ToString("N0") },
                                { "ColB", b.ToString("N0") },
                                { "TotalCount", tot.ToString("N0") },
                                { "RatioText", ratio },
                                { "PctText", pct }
                            });
                        }
                        Response.Write(serializer.Serialize(new { ok = true, kind = "ratio", rows = rows }));
                    }
                    else
                    {
                        var extraClauses = new List<string>();
                        if (!string.IsNullOrEmpty(term))
                        {
                            whereParams.Clear();
                            string searchBaseWhere = BuildWhereClause(whereParams, "ALL", baseVal, cat);
                            if (!string.IsNullOrEmpty(searchBaseWhere)) extraClauses.Add(searchBaseWhere.Substring(6));
                        }
                        else if (!string.IsNullOrEmpty(baseWhere))
                        {
                            extraClauses.Add(baseWhere.Substring(6));
                        }
                        if (mode == "OFFICER" || mode == "OFFICERS") extraClauses.Add(OfficerPredicateSql);
                        else if (mode == "SAILOR" || mode == "SAILORS") extraClauses.Add("NOT " + OfficerPredicateSql);
                        AppendPersonnelSearchClauses(term, extraClauses, whereParams);
                        string fullWhere = extraClauses.Count > 0 ? "WHERE " + string.Join(" AND ", extraClauses) : "";
                        string sql = $@"
                            SELECT TOP 500
                                COALESCE(NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)),''), NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)),''), LTRIM(RTRIM(NATIONAL_ID))) AS OfficialNo,
                                {PersonnelDisplayNameSql} AS FullName,
                                ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), '-') AS RankRate,
                                CASE WHEN {OfficerPredicateSql} THEN 'Officer' ELSE 'Sailor' END AS Category,
                                ISNULL(NULLIF(LTRIM(RTRIM(BRANCH)),''), '-') AS BranchName,
                                ISNULL(NULLIF(LTRIM(RTRIM(GENDER)),''), '-') AS Gender,
                                ISNULL(NULLIF(LTRIM(RTRIM(BASE)),''), '(Unassigned)') AS BaseName,
                                ISNULL(NULLIF(LTRIM(RTRIM(Station)),''), '(Unassigned)') AS StationName,
                                {PersonnelContactNoSql} AS ContactNo
                            FROM dbo.SLCG_Person
                            {fullWhere}
                            ORDER BY CASE WHEN {OfficerPredicateSql} THEN 0 ELSE 1 END, BaseName, RankRate, OfficialNo";

                        var dt = FillTable(conn, sql, whereParams);
                        var rows = new List<Dictionary<string, string>>();
                        foreach (DataRow r in dt.Rows)
                        {
                            rows.Add(new Dictionary<string, string>
                            {
                                { "OfficialNo", Convert.ToString(r["OfficialNo"]) },
                                { "FullName", Convert.ToString(r["FullName"]) },
                                { "RankRate", Convert.ToString(r["RankRate"]) },
                                { "Category", Convert.ToString(r["Category"]) },
                                { "BranchName", Convert.ToString(r["BranchName"]) },
                                { "Gender", Convert.ToString(r["Gender"]) },
                                { "BaseName", Convert.ToString(r["BaseName"]) },
                                { "StationName", Convert.ToString(r["StationName"]) },
                                { "ContactNo", Convert.ToString(r["ContactNo"]) }
                            });
                        }
                        Response.Write(serializer.Serialize(new { ok = true, kind = "personnel", rows = rows }));
                    }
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

        private static SqlCommand CreateCommand(SqlConnection conn, string sql, List<SqlParameter> templateParams)
        {
            var cmd = new SqlCommand(sql, conn) { CommandTimeout = 10 };
            foreach (var p in templateParams)
            {
                cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
            }
            return cmd;
        }

        private static DataTable FillTable(SqlConnection conn, string sql, List<SqlParameter> templateParams)
        {
            var dt = new DataTable();
            using (var cmd = CreateCommand(conn, sql, templateParams))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        private static void EnrichComplementTable(DataTable dt, int grandTotal)
        {
            dt.Columns.Add("RatioText", typeof(string));
            EnrichShareColumns(dt, grandTotal);

            foreach (DataRow row in dt.Rows)
            {
                int off = Convert.ToInt32(row["Officers"]);
                int sail = Convert.ToInt32(row["Sailors"]);
                row["RatioText"] = off > 0
                    ? $"1 : {(sail * 1.0 / off):0.0}"
                    : (sail > 0 ? $"0 : {sail}" : "-");
            }
        }

        private static void EnrichShareColumns(DataTable dt, int grandTotal)
        {
            dt.Columns.Add("SharePctText", typeof(string));
            dt.Columns.Add("SharePctBar", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                int cnt = Convert.ToInt32(row["TotalCount"]);
                double pct = grandTotal > 0 ? (cnt * 100.0 / grandTotal) : 0.0;
                row["SharePctText"] = pct.ToString("0.0") + "%";
                row["SharePctBar"] = Math.Min(100.0, Math.Max(1.0, pct)).ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        protected void btnKpiCard_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            string mode = btn != null ? btn.CommandArgument : "ALL";
            ViewState["DrilldownMode"] = mode;
            hdnDrilldownMode.Value = mode;
            txtModalSearch.Text = "";
            LoadDrilldownModal(mode);
        }

        protected void btnModalSearch_Click(object sender, EventArgs e)
        {
            string mode = ViewState["DrilldownMode"] as string ?? "ALL";
            LoadDrilldownModal(mode);
        }

        protected void btnCloseModal_Click(object sender, EventArgs e)
        {
            pnlDrilldownModal.Visible = false;
        }

        private void LoadDrilldownModal(string mode)
        {
            string cs = GetHrmsConnStr();
            if (string.IsNullOrWhiteSpace(cs)) return;

            try
            {
                using (var conn = new SqlConnection(cs))
                {
                    conn.Open();
                    var whereParams = new List<SqlParameter>();
                    string baseWhere = BuildWhereClause(whereParams);
                    string term = (txtModalSearch.Text ?? "").Trim();

                    if (mode == "RANK_WISE")
                    {
                        gvModalPersonnel.Visible = false;
                        gvModalRatio.Visible = true;
                        pnlModalSearch.Visible = true;

                        lblModalTitle.Text = "Rank / Rate Wise Complement";
                        lblModalSubtitle.Text = "Total personnel numbers available under each Rank / Rate";

                        gvModalRatio.Columns[0].HeaderText = "Rank / Rate";
                        gvModalRatio.Columns[1].HeaderText = "Male";
                        gvModalRatio.Columns[2].HeaderText = "Female";

                        string sql = $@"
                            SELECT
                                ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), 'Unspecified') AS BaseName,
                                SUM(CASE WHEN {MalePredicateSql} THEN 1 ELSE 0 END) AS ColA,
                                SUM(CASE WHEN {FemalePredicateSql} THEN 1 ELSE 0 END) AS ColB,
                                COUNT(*) AS TotalCount
                            FROM dbo.SLCG_Person
                            {baseWhere}
                            GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), 'Unspecified')
                            ORDER BY TotalCount DESC, BaseName";

                        var dt = FillTable(conn, sql, whereParams);
                        int grandTotal = 0;
                        foreach (DataRow r in dt.Rows) grandTotal += Convert.ToInt32(r["TotalCount"]);

                        dt.Columns.Add("RatioText", typeof(string));
                        dt.Columns.Add("PctText", typeof(string));

                        for (int i = dt.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow r = dt.Rows[i];
                            string rk = Convert.ToString(r["BaseName"]);
                            if (!string.IsNullOrEmpty(term) && rk.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                dt.Rows.RemoveAt(i);
                                continue;
                            }
                            int a = Convert.ToInt32(r["ColA"]);
                            int b = Convert.ToInt32(r["ColB"]);
                            int tot = Convert.ToInt32(r["TotalCount"]);
                            r["RatioText"] = b > 0 ? $"{(a * 1.0 / b):0.0} : 1" : (a > 0 ? $"{a} : 0" : "-");
                            double sharePct = grandTotal > 0 ? tot * 100.0 / grandTotal : 0;
                            r["PctText"] = $"{sharePct:0.1}% of total";
                        }

                        gvModalRatio.DataSource = dt;
                        gvModalRatio.DataBind();
                    }
                    else if (mode == "OFF_SAIL_RATIO" || mode == "GENDER_RATIO" || mode == "SHIPS_CRAFT" || mode == "ESTABLISHMENTS" || mode == "BASE_WISE")
                    {
                        gvModalPersonnel.Visible = false;
                        gvModalRatio.Visible = true;
                        pnlModalSearch.Visible = true;

                        bool isGender = (mode == "GENDER_RATIO");
                        bool isShips = (mode == "SHIPS_CRAFT");
                        bool isEst = (mode == "ESTABLISHMENTS");
                        bool isBaseWise = (mode == "BASE_WISE");

                        if (isShips)
                        {
                            lblModalTitle.Text = "Ships / Craft Complement Details";
                            lblModalSubtitle.Text = "All Coast Guard Ships and Craft with Officer, Sailor, and Ratio breakdown";
                        }
                        else if (isEst)
                        {
                            lblModalTitle.Text = "Establishments Complement Details";
                            lblModalSubtitle.Text = "All Coast Guard Shore Establishments & Headquarters with Officer, Sailor, and Ratio breakdown";
                        }
                        else if (isBaseWise)
                        {
                            lblModalTitle.Text = "Base / Ships Wise Complement Details";
                            lblModalSubtitle.Text = "Total Officer and Sailor complement across all Bases and Ships";
                        }
                        else
                        {
                            lblModalTitle.Text = isGender
                                ? "Male : Female Ratio Breakdown by Base / Ship"
                                : "Officer : Sailor Ratio Breakdown by Base / Ship";
                            lblModalSubtitle.Text = isGender
                                ? "Base / Ship-wise Male and Female complement distribution"
                                : "Base / Ship-wise Officer and Sailor command-to-crew ratio";
                        }

                        gvModalRatio.Columns[0].HeaderText = isShips ? "Ship / Craft" : (isEst ? "Establishment" : "Base / Ship");
                        gvModalRatio.Columns[1].HeaderText = isGender ? "Male" : "Officers";
                        gvModalRatio.Columns[2].HeaderText = isGender ? "Female" : "Sailors";

                        var unitClauses = new List<string>();
                        if (!string.IsNullOrEmpty(baseWhere)) unitClauses.Add(baseWhere.Substring(6));
                        if (isShips) unitClauses.Add(ShipCraftPredicateSql);
                        if (isEst) unitClauses.Add("NOT " + ShipCraftPredicateSql);
                        string unitWhere = unitClauses.Count > 0 ? "WHERE " + string.Join(" AND ", unitClauses) : "";

                        string sql = $@"
                            SELECT
                                CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                     THEN '(Unassigned)'
                                     ELSE LTRIM(RTRIM(BASE)) END AS BaseName,
                                SUM(CASE WHEN {(isGender ? MalePredicateSql : OfficerPredicateSql)} THEN 1 ELSE 0 END) AS ColA,
                                SUM(CASE WHEN {(isGender ? FemalePredicateSql : "NOT " + OfficerPredicateSql)} THEN 1 ELSE 0 END) AS ColB,
                                COUNT(*) AS TotalCount
                            FROM dbo.SLCG_Person
                            {unitWhere}
                            GROUP BY CASE WHEN NULLIF(LTRIM(RTRIM(BASE)),'') IS NULL OR UPPER(LTRIM(RTRIM(BASE))) = 'SELECT'
                                          THEN '(Unassigned)'
                                          ELSE LTRIM(RTRIM(BASE)) END
                            ORDER BY TotalCount DESC, BaseName";

                        var dt = FillTable(conn, sql, whereParams);
                        dt.Columns.Add("RatioText", typeof(string));
                        dt.Columns.Add("PctText", typeof(string));

                        for (int i = dt.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow r = dt.Rows[i];
                            string bName = Convert.ToString(r["BaseName"]);
                            if (!string.IsNullOrEmpty(term) && bName.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                dt.Rows.RemoveAt(i);
                                continue;
                            }
                            int a = Convert.ToInt32(r["ColA"]);
                            int b = Convert.ToInt32(r["ColB"]);
                            int tot = a + b;
                            if (isGender)
                            {
                                r["RatioText"] = b > 0 ? $"{(a * 1.0 / b):0.0} : 1" : (a > 0 ? $"{a} : 0" : "-");
                                double mp = tot > 0 ? a * 100.0 / tot : 0;
                                double fp = tot > 0 ? b * 100.0 / tot : 0;
                                r["PctText"] = $"M: {mp:0.0}% | F: {fp:0.0}%";
                            }
                            else
                            {
                                r["RatioText"] = a > 0 ? $"1 : {(b * 1.0 / a):0.0}" : (b > 0 ? $"0 : {b}" : "-");
                                double op = tot > 0 ? a * 100.0 / tot : 0;
                                double sp = tot > 0 ? b * 100.0 / tot : 0;
                                r["PctText"] = $"Off: {op:0.0}% | Sail: {sp:0.0}%";
                            }
                        }

                        gvModalRatio.DataSource = dt;
                        gvModalRatio.DataBind();
                    }
                    else
                    {
                        gvModalRatio.Visible = false;
                        gvModalPersonnel.Visible = true;
                        pnlModalSearch.Visible = true;

                        var extraClauses = new List<string>();
                        if (!string.IsNullOrEmpty(term))
                        {
                            whereParams.Clear();
                            string searchBaseWhere = BuildWhereClause(whereParams, "ALL");
                            if (!string.IsNullOrEmpty(searchBaseWhere))
                                extraClauses.Add(searchBaseWhere.Substring(6));
                        }
                        else if (!string.IsNullOrEmpty(baseWhere))
                        {
                            extraClauses.Add(baseWhere.Substring(6));
                        }

                        if (mode == "OFFICER" || mode == "OFFICERS")
                        {
                            extraClauses.Add(OfficerPredicateSql);
                            lblModalTitle.Text = "Officers Complement Details";
                        }
                        else if (mode == "SAILOR" || mode == "SAILORS")
                        {
                            extraClauses.Add("NOT " + OfficerPredicateSql);
                            lblModalTitle.Text = "Sailors Complement Details";
                        }
                        else
                        {
                            lblModalTitle.Text = "Total Complement Personnel Details";
                        }

                        AppendPersonnelSearchClauses(term, extraClauses, whereParams);

                        string fullWhere = extraClauses.Count > 0 ? "WHERE " + string.Join(" AND ", extraClauses) : "";
                        string sql = $@"
                            SELECT TOP 500
                                COALESCE(NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)),''), NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)),''), LTRIM(RTRIM(NATIONAL_ID))) AS OfficialNo,
                                {PersonnelDisplayNameSql} AS FullName,
                                ISNULL(NULLIF(LTRIM(RTRIM(RANK_RATE)),''), '-') AS RankRate,
                                CASE WHEN {OfficerPredicateSql} THEN 'Officer' ELSE 'Sailor' END AS Category,
                                ISNULL(NULLIF(LTRIM(RTRIM(BRANCH)),''), '-') AS BranchName,
                                ISNULL(NULLIF(LTRIM(RTRIM(GENDER)),''), '-') AS Gender,
                                ISNULL(NULLIF(LTRIM(RTRIM(BASE)),''), '(Unassigned)') AS BaseName,
                                ISNULL(NULLIF(LTRIM(RTRIM(Station)),''), '(Unassigned)') AS StationName,
                                {PersonnelContactNoSql} AS ContactNo
                            FROM dbo.SLCG_Person
                            {fullWhere}
                            ORDER BY CASE WHEN {OfficerPredicateSql} THEN 0 ELSE 1 END, BaseName, RankRate, OfficialNo";

                        var dt = FillTable(conn, sql, whereParams);
                        lblModalSubtitle.Text = $"Showing {dt.Rows.Count:N0} personnel record(s)" + (dt.Rows.Count == 500 ? " (top 500 shown — use filter to narrow)" : "");
                        gvModalPersonnel.DataSource = dt;
                        gvModalPersonnel.DataBind();
                    }

                    pnlDrilldownModal.Visible = true;
                }
            }
            catch (Exception ex)
            {
                litAlert.Text = $"<div class='alert alert-danger'>Unable to load drill-down details: {HttpUtility.HtmlEncode(ex.Message)}</div>";
            }
        }
    }
}
