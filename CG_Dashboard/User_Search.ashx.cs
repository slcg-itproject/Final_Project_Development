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
    public sealed class User_Search : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();

            if (context.Session == null ||
                string.IsNullOrWhiteSpace(Convert.ToString(context.Session["NIC_Number"])) ||
                !AccessControlService.IsAdministratorForCurrentUser())
            {
                context.Response.StatusCode = 403;
                context.Response.Write("{\"error\":\"Unauthorized\"}");
                return;
            }

            string query = (context.Request.QueryString["q"] ?? string.Empty).Trim();
            var items = new List<object>();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var setting = ConfigurationManager.ConnectionStrings["CGDash"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    context.Response.StatusCode = 500;
                    context.Response.Write("{\"error\":\"Database not configured\"}");
                    return;
                }

                const string sql = @"
                    SELECT TOP 25
                        NIC_Number,
                        ISNULL(Login_ID, '') AS Login_ID,
                        ISNULL(Name_with_Initials, '') AS Name_with_Initials,
                        ISNULL(NAVY_Official_Number, '') AS NAVY_Official_Number,
                        ISNULL(SLCG_Official_Number, '') AS SLCG_Official_Number,
                        ISNULL(email, '') AS email,
                        ISNULL(U_Status, '') AS U_Status
                    FROM dbo.Member_Sign_Up
                    WHERE NIC_Number LIKE @q
                       OR Login_ID LIKE @q
                       OR Name_with_Initials LIKE @q
                       OR NAVY_Official_Number LIKE @q
                       OR SLCG_Official_Number LIKE @q
                       OR email LIKE @q
                    ORDER BY Name_with_Initials, Login_ID;";

                using (var conn = new SqlConnection(setting.ConnectionString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 150).Value = "%" + query + "%";
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            items.Add(new
                            {
                                nic = Convert.ToString(rdr["NIC_Number"]),
                                login = Convert.ToString(rdr["Login_ID"]),
                                name = Convert.ToString(rdr["Name_with_Initials"]),
                                navyNo = Convert.ToString(rdr["NAVY_Official_Number"]),
                                slcgNo = Convert.ToString(rdr["SLCG_Official_Number"]),
                                email = Convert.ToString(rdr["email"]),
                                status = Convert.ToString(rdr["U_Status"])
                            });
                        }
                    }
                }
            }

            var serializer = new JavaScriptSerializer();
            context.Response.Write(serializer.Serialize(new { results = items }));
        }
    }
}
