using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Caching;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace CG_Dashboard
{
    // Read-only session access lets navigation continue while optional databases respond.
    public sealed class SessionDetails : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public sealed class StationDetails
        {
            public bool Available { get; set; }
            public string Station { get; set; }
            public string Base { get; set; }
        }

        public sealed class PendingSummary
        {
            public bool Available { get; set; }
            public int Count { get; set; }
            public List<string> Names { get; set; } = new List<string>();
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            if (!string.Equals(context.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 405;
                return;
            }
            if (context.Session == null || !AccessControlService.HasAccess("Home.aspx"))
            {
                context.Response.StatusCode = 403;
                return;
            }

            object result;
            switch (context.Request.QueryString["part"])
            {
                case "station":
                    result = LoadStation(Convert.ToString(context.Session["NIC_Number"]));
                    break;
                case "notifications":
                    // Check permissions before returning even a cached summary.
                    result = new
                    {
                        Registrations = AccessControlService.HasAccess("Member_Management.aspx")
                            ? LoadPending("registrations", "CGDash", @"
SELECT TOP 3 COUNT(*) OVER (),
    COALESCE(NULLIF(LTRIM(RTRIM(Initials + ' ' + SurName)), ''), NIC_Number) +
    ' (' + ISNULL(NULLIF(NAVY_Official_Number,''), NIC_Number) + ')'
FROM dbo.Member_Sign_Up
WHERE LTRIM(RTRIM(ISNULL(U_Status, ''))) = 'Pending'
ORDER BY Name_with_Initials") : null,
                        Passwords = AccessControlService.HasAccess("Password_Management.aspx")
                            ? LoadPending("passwords", "CGDash", @"
IF OBJECT_ID('dbo.PasswordResetRequests','U') IS NOT NULL
    SELECT TOP 3 COUNT(*) OVER (),
        ISNULL(NULLIF(FullName,''), NIC_Number) + ' (' + ISNULL(NULLIF(OfficialNumber,''), NIC_Number) + ')'
    FROM dbo.PasswordResetRequests WHERE RequestStatus = 'Pending' ORDER BY RequestedDate DESC") : null,
                        Bills = AccessControlService.HasAccess("Bill_Approval.aspx")
                            ? LoadPending("bills", "BillManagement", @"
IF OBJECT_ID('dbo.Bill_Payment_Headers','U') IS NOT NULL
    SELECT TOP 3 COUNT(*) OVER (),
        N'#' + CONVERT(NVARCHAR(10), h.PaymentBatchID) + N' ' + t.TypeName + N' (' + s.SubCategoryName + N')' +
        CASE WHEN NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), N'') IS NOT NULL THEN N' - Inv ' + h.MasterInvoiceNo ELSE N'' END
    FROM dbo.Bill_Payment_Headers h
    INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
    INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
    WHERE ISNULL(h.ApprovalStatus, N'Pending') = N'Pending' ORDER BY h.PaymentBatchID DESC") : null
                    };
                    break;
                default:
                    context.Response.StatusCode = 400;
                    return;
            }
            context.Response.Write(new JavaScriptSerializer().Serialize(result));
        }

        private static SqlConnection OpenDetailsConnection(string name)
        {
            if (name == "CGHRMS" && !BarDatabaseHelper.IsHrmsTcpReachable(500))
                throw new TimeoutException("CGHRMS host is unreachable.");

            var connectionString = name == "BillManagement" ? BillDatabase.ConnectionString :
                ConfigurationManager.ConnectionStrings[name].ConnectionString;
            var builder = new SqlConnectionStringBuilder(connectionString) { ConnectTimeout = 3 };
            var connection = new SqlConnection(builder.ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private static StationDetails LoadStation(string nic)
        {
            var key = "SessionDetails.Station." + nic;
            var cached = HttpRuntime.Cache[key] as StationDetails;
            if (cached != null) return cached;
            var result = new StationDetails { Station = "Not Assigned", Base = "Not Assigned" };
            try
            {
                using (var connection = OpenDetailsConnection("CGHRMS"))
                using (var command = new SqlCommand("SELECT TOP 1 Station,BASE FROM dbo.SLCG_Person WHERE NATIONAL_ID=@nic", connection))
                {
                    command.CommandTimeout = 3;
                    command.Parameters.AddWithValue("@nic", nic);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (!string.IsNullOrWhiteSpace(Convert.ToString(reader[0]))) result.Station = Convert.ToString(reader[0]);
                            if (!string.IsNullOrWhiteSpace(Convert.ToString(reader[1]))) result.Base = Convert.ToString(reader[1]);
                        }
                    }
                    result.Available = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Station summary unavailable: {0}", ex.Message);
            }
            CacheResult(key, result, result.Available ? 300 : 60);
            return result;
        }

        private static PendingSummary LoadPending(string kind, string database, string sql)
        {
            var key = "SessionDetails.Pending." + kind;
            var cached = HttpRuntime.Cache[key] as PendingSummary;
            if (cached != null) return cached;
            var result = new PendingSummary();
            try
            {
                using (var connection = OpenDetailsConnection(database))
                using (var command = new SqlCommand(sql, connection))
                {
                    command.CommandTimeout = 3;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Count = Convert.ToInt32(reader[0]);
                            result.Names.Add(Convert.ToString(reader[1]));
                        }
                    }
                    result.Available = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("{0} summary unavailable: {1}", kind, ex.Message);
            }
            CacheResult(key, result, result.Available ? 15 : 10);
            return result;
        }

        private static void CacheResult(string key, object value, int seconds)
        {
            HttpRuntime.Cache.Insert(key, value, null, DateTime.UtcNow.AddSeconds(seconds), Cache.NoSlidingExpiration);
        }
    }
}
