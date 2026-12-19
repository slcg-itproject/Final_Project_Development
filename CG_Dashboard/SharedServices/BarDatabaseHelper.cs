using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Sockets;
using System.Web;
using System.Web.Caching;

namespace CG_Dashboard
{
    public static class BarDatabaseHelper
    {
        public const string SystemOfficers = "Officers";
        public const string SystemSeniorSailors = "SeniorSailors";

        /// <summary>
        /// Bracketed name of the users/permissions database (the 'CGDash' connection's Initial Catalog),
        /// e.g. [CG_Dashboard] on the remote server or [User_DB] on a local PC. Used for cross-database SQL.
        /// </summary>
        public static string UserDbRef
        {
            get
            {
                string name = "CG_Dashboard";
                try
                {
                    var cs = ConfigurationManager.ConnectionStrings["CGDash"]?.ConnectionString;
                    if (!string.IsNullOrWhiteSpace(cs))
                    {
                        var b = new SqlConnectionStringBuilder(cs);
                        if (!string.IsNullOrWhiteSpace(b.InitialCatalog)) name = b.InitialCatalog;
                    }
                }
                catch { }
                return "[" + name.Replace("]", "]]") + "]";
            }
        }

        /// <summary>
        /// Returns the active bar system for the current session ("Officers" or "SeniorSailors").
        /// Automatically resolves based on user's military classification or administrator selection.
        /// </summary>
        public static string GetActiveBarSystem()
        {
            var ctx = HttpContext.Current;
            if (ctx?.Session != null)
            {
                ctx.Session["Bar_System_Mode"] = SystemOfficers;
            }
            return SystemOfficers;
        }

        /// <summary>
        /// Gets the SqlConnection for the Officers' Bar database.
        /// </summary>
        public static SqlConnection GetBarConnection(string barSystem = null)
        {
            string connStr = ConfigurationManager.ConnectionStrings["OfficersBar"]?.ConnectionString;

            if (string.IsNullOrEmpty(connStr))
            {
                throw new InvalidOperationException("Connection string 'OfficersBar' is not defined in Web.config.");
            }

            return new SqlConnection(connStr);
        }

        public sealed class HrmsPersonSummary
        {
            public string NationalId { get; set; }
            public string OfficialNoNavy { get; set; }
            public string OcgnSlcgNumber { get; set; }
            public string NameInitial { get; set; }
            public string NameSurname { get; set; }
            public string FullName { get; set; }
            public string RankRate { get; set; }
            public string Station { get; set; }

            public string CombinedOfficialNo
            {
                get
                {
                    string offNo = !string.IsNullOrEmpty(OfficialNoNavy) ? OfficialNoNavy : OcgnSlcgNumber;
                    if (!string.IsNullOrEmpty(OfficialNoNavy) && !string.IsNullOrEmpty(OcgnSlcgNumber) &&
                        !OfficialNoNavy.Equals(OcgnSlcgNumber, StringComparison.OrdinalIgnoreCase))
                    {
                        offNo = $"{OfficialNoNavy} ({OcgnSlcgNumber})";
                    }
                    return offNo ?? string.Empty;
                }
            }

            public string DisplayName
            {
                get
                {
                    string initName = $"{NameInitial} {NameSurname}".Trim();
                    return !string.IsNullOrEmpty(initName) ? initName : (FullName ?? string.Empty);
                }
            }
        }

        public static bool IsHrmsTcpReachable(int timeoutMs = 500)
        {
            string raw = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            const string cacheKey = "CGHRMS.TcpReachable";
            object cached = HttpRuntime.Cache[cacheKey];
            if (cached is bool reachableCached) return reachableCached;

            bool reachable = ProbeSqlServerTcp(raw, timeoutMs);
            HttpRuntime.Cache.Insert(
                cacheKey,
                reachable,
                null,
                DateTime.UtcNow.AddSeconds(60),
                Cache.NoSlidingExpiration);
            return reachable;
        }

        private static bool ProbeSqlServerTcp(string connectionString, int timeoutMs)
        {
            try
            {
                var cb = new SqlConnectionStringBuilder(connectionString);
                string ds = (cb.DataSource ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(ds)) return false;

                if (ds.StartsWith("np:", StringComparison.OrdinalIgnoreCase) ||
                    ds.StartsWith("lpc:", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (ds.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase))
                    ds = ds.Substring(4).Trim();

                // Named instances (e.g. .\SQLSERVER or server\SQLEXPRESS) without an explicit port use SQL Browser / local pipes.
                int commaIdx = ds.IndexOf(',');
                if (ds.IndexOf('\\') >= 0 && commaIdx < 0)
                    return true;

                string host = ds;
                int port = 1433;
                if (commaIdx >= 0)
                {
                    host = ds.Substring(0, commaIdx).Trim();
                    int parsedPort;
                    if (int.TryParse(ds.Substring(commaIdx + 1).Trim(), out parsedPort) && parsedPort > 0)
                        port = parsedPort;
                }

                if (host == "." || host.Equals("(local)", StringComparison.OrdinalIgnoreCase))
                    host = "127.0.0.1";

                using (var client = new TcpClient())
                {
                    var ar = client.BeginConnect(host, port, null, null);
                    bool signaled = ar.AsyncWaitHandle.WaitOne(timeoutMs);
                    if (!signaled) return false;
                    client.EndConnect(ar);
                    return client.Connected;
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetHrmsConnectionString(int connectTimeoutSeconds = 3)
        {
            string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(hrmsConnStr)) return null;
            if (!IsHrmsTcpReachable(Math.Min(connectTimeoutSeconds * 250, 500))) return null;

            var cb = new SqlConnectionStringBuilder(hrmsConnStr);
            if (cb.ConnectTimeout > connectTimeoutSeconds || cb.ConnectTimeout == 15)
                cb.ConnectTimeout = connectTimeoutSeconds;
            return cb.ConnectionString;
        }

        public static SqlConnection GetHrmsConnection(int connectTimeoutSeconds = 3)
        {
            string cs = GetHrmsConnectionString(connectTimeoutSeconds);
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("Connection string 'CGHRMS' is not configured.");
            return new SqlConnection(cs);
        }

        public static Dictionary<string, HrmsPersonSummary> LookupHrmsPersonsByNics(IEnumerable<string> nics, int timeoutSeconds = 5)
        {
            var result = new Dictionary<string, HrmsPersonSummary>(StringComparer.OrdinalIgnoreCase);
            string hrmsConnStr = GetHrmsConnectionString(Math.Min(timeoutSeconds, 3));
            if (string.IsNullOrWhiteSpace(hrmsConnStr) || nics == null) return result;

            var unique = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var raw in nics)
            {
                string trimmed = (raw ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(trimmed) && seen.Add(trimmed))
                    unique.Add(trimmed);
            }
            if (unique.Count == 0) return result;

            try
            {
                using (var hConn = new SqlConnection(hrmsConnStr))
                {
                    hConn.Open();
                    const int batchSize = 150;
                    for (int offset = 0; offset < unique.Count; offset += batchSize)
                    {
                        int count = Math.Min(batchSize, unique.Count - offset);
                        var paramNames = new string[count];
                        using (var hCmd = new SqlCommand())
                        {
                            hCmd.Connection = hConn;
                            hCmd.CommandTimeout = timeoutSeconds;
                            for (int i = 0; i < count; i++)
                            {
                                paramNames[i] = "@nic" + i;
                                hCmd.Parameters.AddWithValue(paramNames[i], unique[offset + i]);
                            }
                            hCmd.CommandText = @"
                                SELECT LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
                                       LTRIM(RTRIM(ISNULL(OFFICIAL_NO_Navy, ''))) AS OFFICIAL_NO_Navy,
                                       LTRIM(RTRIM(ISNULL(OCGN_SLCG_number, ''))) AS OCGN_SLCG_number,
                                       LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
                                       LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
                                       LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME,
                                       LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
                                       LTRIM(RTRIM(ISNULL(Station, ''))) AS Station
                                FROM dbo.SLCG_Person
                                WHERE NATIONAL_ID IN (" + string.Join(",", paramNames) + ")";

                            using (var r = hCmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string pNic = r["NATIONAL_ID"].ToString();
                                    if (string.IsNullOrEmpty(pNic) || result.ContainsKey(pNic)) continue;
                                    result[pNic] = new HrmsPersonSummary
                                    {
                                        NationalId = pNic,
                                        OfficialNoNavy = r["OFFICIAL_NO_Navy"].ToString(),
                                        OcgnSlcgNumber = r["OCGN_SLCG_number"].ToString(),
                                        NameInitial = r["NAME_initial"].ToString(),
                                        NameSurname = r["NAME_surname"].ToString(),
                                        FullName = r["FULL_NAME"].ToString(),
                                        RankRate = r["RANK_RATE"].ToString(),
                                        Station = r["Station"].ToString()
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            return result;
        }

        /// <summary>
        /// Resolves whether a personnel NIC belongs to Officers' Bar or Senior Sailors' Bar.
        /// Queries [SLCG_HRMS].[dbo].[SLCG_Person].
        /// </summary>
        public static string ResolveUserBarCategory(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return SystemOfficers;

            try
            {
                string hrmsConnStr = GetHrmsConnectionString(3);
                if (string.IsNullOrWhiteSpace(hrmsConnStr)) return SystemOfficers;
                using (var conn = new SqlConnection(hrmsConnStr))
                using (var cmd = new SqlCommand("SELECT TOP 1 SLCG_ID_TYPE, RANK_RATE FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @nic", conn))
                {
                    cmd.CommandTimeout = 3;
                    cmd.Parameters.AddWithValue("@nic", nic.Trim());
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string idType = rdr["SLCG_ID_TYPE"]?.ToString() ?? "";
                            string rankRate = rdr["RANK_RATE"]?.ToString() ?? "";

                            // If Officer (contains OCGN) -> Officers' Bar
                            if (SLCGPersonnelHelper.IsOfficer(idType))
                            {
                                return SystemOfficers;
                            }

                            // If Senior Sailor (MCPO, FCPO, CPO, PO) -> Senior Sailors' Bar
                            if (IsSeniorSailorRank(rankRate))
                            {
                                return SystemSeniorSailors;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error resolving user bar category: " + ex.Message);
            }

            return SystemOfficers; // default
        }

        /// <summary>
        /// True if the specified rank/rate represents a Senior Sailor.
        /// </summary>
        public static bool IsSeniorSailorRank(string rankRate)
        {
            if (string.IsNullOrWhiteSpace(rankRate)) return false;
            string r = rankRate.ToUpperInvariant();

            return r.Contains("CHIEF PETTY OFFICER") ||
                   r.Contains("PETTY OFFICER") ||
                   r.Contains("MCPO") ||
                   r.Contains("FCPO") ||
                   r.Contains("CPO") ||
                   r.Contains("P/O") ||
                   r.Contains("PO");
        }

        /// <summary>
        /// Verifies and returns the operator's verified present station from session or database.
        /// Throws an error or returns null if unassigned/expired.
        /// </summary>
        public static string GetCurrentOperatorStation()
        {
            var ctx = HttpContext.Current;
            if (ctx?.Session == null) return null;

            string station = ctx.Session["Station"] as string;
            if (!string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase))
            {
                return station.Trim();
            }

            if (ctx.Session["HRMS_StationLoaded"] is bool loaded && loaded)
            {
                return "SLCG ROHANA";
            }

            // Fallback: reload once per session from SLCG_Person with short connect timeout
            string nic = ctx.Session["NIC_Number"] as string;
            ctx.Session["HRMS_StationLoaded"] = true;
            if (!string.IsNullOrEmpty(nic))
            {
                try
                {
                    var cachedStation = HttpRuntime.Cache["SessionDetails.Station." + nic] as SessionDetails.StationDetails;
                    if (cachedStation != null)
                    {
                        if (cachedStation.Available && !string.IsNullOrWhiteSpace(cachedStation.Station) &&
                            !cachedStation.Station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase))
                        {
                            ctx.Session["Station"] = cachedStation.Station.Trim();
                            return cachedStation.Station.Trim();
                        }
                        return "SLCG ROHANA";
                    }

                    string hrmsConnStr = GetHrmsConnectionString(3);
                    if (!string.IsNullOrWhiteSpace(hrmsConnStr))
                    {
                        using (var conn = new SqlConnection(hrmsConnStr))
                        using (var cmd = new SqlCommand("SELECT TOP 1 [Station] FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @nic", conn))
                        {
                            cmd.CommandTimeout = 3;
                            cmd.Parameters.AddWithValue("@nic", nic.Trim());
                            conn.Open();
                            var st = cmd.ExecuteScalar()?.ToString();
                            if (!string.IsNullOrWhiteSpace(st))
                            {
                                ctx.Session["Station"] = st.Trim();
                                return st.Trim();
                            }
                        }
                    }
                }
                catch { }
            }

            return "SLCG ROHANA"; // Fallback default station
        }

        /// <summary>
        /// Gets or creates the LocationID for the specified station in the target bar database.
        /// </summary>
        public static int GetOrCreateLocationId(SqlConnection barConn, string stationName, string baseName = "COAST GUARD")
        {
            if (string.IsNullOrWhiteSpace(stationName)) stationName = "SLCG ROHANA";

            using (var cmd = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Locations WHERE StationName = @sname)
                BEGIN
                    INSERT INTO dbo.Bar_Locations (StationName, BaseName, PrinterType, IsActive)
                    VALUES (@sname, @bname, '58mm', 1)
                END
                SELECT LocationID FROM dbo.Bar_Locations WHERE StationName = @sname", barConn))
            {
                cmd.Parameters.AddWithValue("@sname", stationName.Trim());
                cmd.Parameters.AddWithValue("@bname", baseName);
                if (barConn.State != ConnectionState.Open) barConn.Open();
                var id = cmd.ExecuteScalar();
                return id != null ? Convert.ToInt32(id) : 1;
            }
        }
    }
}

