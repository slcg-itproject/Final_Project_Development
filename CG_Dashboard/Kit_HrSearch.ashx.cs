using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace CG_Dashboard
{
    /// <summary>
    /// Searches SLCG_HRMS personnel by name, official number, SLCG number, or NIC for Kit Issue.
    /// </summary>
    public sealed class KitHrSearch : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable => false;

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session == null ||
                string.IsNullOrWhiteSpace(Convert.ToString(context.Session["NIC_Number"])) ||
                (!AccessControlService.HasAccess("Kit_Issue.aspx") && !AccessControlService.HasAccess("Kit_Loss_Damage.aspx")))
            {
                context.Response.StatusCode = 403;
                return;
            }

            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();

            string term = (context.Request.QueryString["q"] ?? string.Empty).Trim();
            if (term.Length > 100)
                term = term.Substring(0, 100);

            var serializer = new JavaScriptSerializer();
            if (string.IsNullOrWhiteSpace(term))
            {
                context.Response.Write(serializer.Serialize(new { ok = true, items = new object[0] }));
                return;
            }

            string rawHrms = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(rawHrms))
            {
                context.Response.Write(serializer.Serialize(new
                {
                    ok = false,
                    error = "HR DB connection (CGHRMS) is not configured.",
                    items = new object[0]
                }));
                return;
            }

            string hrmsConn = BarDatabaseHelper.GetHrmsConnectionString(3);
            if (string.IsNullOrWhiteSpace(hrmsConn))
            {
                context.Response.Write(serializer.Serialize(new
                {
                    ok = false,
                    error = "HR DB search is temporarily unavailable.",
                    items = new object[0]
                }));
                return;
            }

            try
            {
                var items = new List<object>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                using (var con = new SqlConnection(hrmsConn))
                using (var cmd = new SqlCommand(@"
SELECT TOP 15
    LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
    LTRIM(RTRIM(ISNULL(OFFICIAL_NO_Navy, ''))) AS OFFICIAL_NO_Navy,
    LTRIM(RTRIM(ISNULL(OCGN_SLCG_number, ''))) AS OCGN_SLCG_number,
    LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
    LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
    LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
    LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME,
    LTRIM(RTRIM(ISNULL([BASE], ''))) AS BaseName,
    LTRIM(RTRIM(ISNULL(Station, ''))) AS Station,
    LTRIM(RTRIM(ISNULL(BRANCH, ''))) AS BRANCH,
    LTRIM(RTRIM(ISNULL(SERVICE_TYPE, ''))) AS SERVICE_TYPE,
    LTRIM(RTRIM(ISNULL(AVAILABILITY, ''))) AS AVAILABILITY,
    LTRIM(RTRIM(ISNULL(SLCG_ID_TYPE, ''))) AS SLCG_ID_TYPE
FROM dbo.SLCG_Person
WHERE OFFICIAL_NO_Navy LIKE @q
   OR OCGN_SLCG_number LIKE @q
   OR NATIONAL_ID LIKE @q
   OR NAME_initial LIKE @q
   OR NAME_surname LIKE @q
   OR FULL_NAME LIKE @q
   OR RANK_RATE LIKE @q
ORDER BY NAME_initial, NAME_surname", con))
                {
                    cmd.CommandTimeout = 5;
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 102).Value = "%" + term + "%";
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nic = Convert.ToString(reader["NATIONAL_ID"]).Trim();
                            string offNavy = Convert.ToString(reader["OFFICIAL_NO_Navy"]).Trim();
                            string slcgNo = Convert.ToString(reader["OCGN_SLCG_number"]).Trim();
                            string rank = Convert.ToString(reader["RANK_RATE"]).Trim();
                            string init = Convert.ToString(reader["NAME_initial"]).Trim();
                            string surname = Convert.ToString(reader["NAME_surname"]).Trim();
                            string fullName = Convert.ToString(reader["FULL_NAME"]).Trim();
                            string shortName = !string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)
                                ? (init + " " + surname).Trim()
                                : fullName;

                            string key = !string.IsNullOrEmpty(nic)
                                ? "NIC:" + nic
                                : "OFF:" + offNavy + "|" + slcgNo + "|" + shortName;

                            if (!seen.Add(key))
                                continue;

                            items.Add(new
                            {
                                nic = nic,
                                officialNo = offNavy,
                                slcgNo = slcgNo,
                                rankRate = rank,
                                name = shortName,
                                fullName = string.IsNullOrEmpty(fullName) ? shortName : fullName,
                                baseName = Convert.ToString(reader["BaseName"]).Trim(),
                                station = Convert.ToString(reader["Station"]).Trim(),
                                branch = Convert.ToString(reader["BRANCH"]).Trim(),
                                serviceType = Convert.ToString(reader["SERVICE_TYPE"]).Trim(),
                                availability = Convert.ToString(reader["AVAILABILITY"]).Trim(),
                                idType = Convert.ToString(reader["SLCG_ID_TYPE"]).Trim()
                            });
                        }
                    }
                }

                context.Response.Write(serializer.Serialize(new { ok = true, items = items }));
            }
            catch
            {
                context.Response.Write(serializer.Serialize(new
                {
                    ok = false,
                    error = "HR DB search is temporarily unavailable.",
                    items = new object[0]
                }));
            }
        }
    }
}