using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.SessionState;

namespace CG_Dashboard
{
    /// <summary>
    /// Serves personnel photograph from SLCG_HRMS (dbo.SLCG_Person.HRMS_PHOTO) with SVG placeholder fallback.
    /// </summary>
    public sealed class KitPersonPhoto : IHttpHandler, IReadOnlySessionState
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

            string nic = (context.Request.QueryString["nic"] ?? string.Empty).Trim();
            string off = (context.Request.QueryString["off"] ?? string.Empty).Trim();

            byte[] photoBytes = null;

            if (!string.IsNullOrEmpty(nic) || !string.IsNullOrEmpty(off))
            {
                string hrmsConn = BarDatabaseHelper.GetHrmsConnectionString(3);
                if (!string.IsNullOrWhiteSpace(hrmsConn))
                {
                    try
                    {
                        using (var con = new SqlConnection(hrmsConn))
                        using (var cmd = new SqlCommand(@"
SELECT TOP 1 HRMS_PHOTO
FROM dbo.SLCG_Person
WHERE (@nic <> '' AND LTRIM(RTRIM(NATIONAL_ID)) = @nic)
   OR (@off <> '' AND (LTRIM(RTRIM(OFFICIAL_NO_Navy)) = @off OR LTRIM(RTRIM(OCGN_SLCG_number)) = @off))
ORDER BY CASE WHEN @nic <> '' AND LTRIM(RTRIM(NATIONAL_ID)) = @nic THEN 0 ELSE 1 END", con))
                        {
                            cmd.CommandTimeout = 5;
                            cmd.Parameters.Add("@nic", SqlDbType.VarChar, 50).Value = nic;
                            cmd.Parameters.Add("@off", SqlDbType.VarChar, 50).Value = off;
                            con.Open();
                            object raw = cmd.ExecuteScalar();
                            if (raw != null && raw != DBNull.Value)
                            {
                                photoBytes = raw as byte[];
                            }
                        }
                    }
                    catch
                    {
                        photoBytes = null;
                    }
                }
            }

            context.Response.Cache.SetCacheability(HttpCacheability.Private);
            context.Response.Cache.SetMaxAge(TimeSpan.FromMinutes(5));

            if (photoBytes != null && photoBytes.Length > 4)
            {
                context.Response.ContentType = DetectImageMimeType(photoBytes);
                context.Response.BinaryWrite(photoBytes);
                return;
            }

            WritePlaceholderSvg(context);
        }

        private static string DetectImageMimeType(byte[] data)
        {
            if (data.Length >= 8 && data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
                return "image/png";
            if (data.Length >= 3 && data[0] == 0x47 && data[1] == 0x49 && data[2] == 0x46)
                return "image/gif";
            if (data.Length >= 2 && data[0] == 0x42 && data[1] == 0x4D)
                return "image/bmp";
            return "image/jpeg";
        }

        private static void WritePlaceholderSvg(HttpContext context)
        {
            const string svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 160 190'>" +
                               "<rect width='160' height='190' rx='10' fill='#e9f1f7'/>" +
                               "<circle cx='80' cy='66' r='32' fill='#9bb6cc'/>" +
                               "<path d='M28 164c0-28.7 23.3-52 52-52s52 23.3 52 52' fill='#9bb6cc'/>" +
                               "<text x='80' y='182' text-anchor='middle' font-family='Segoe UI, Arial, sans-serif' font-size='11' fill='#536e85'>No Photo</text>" +
                               "</svg>";
            context.Response.ContentType = "image/svg+xml; charset=utf-8";
            context.Response.Write(svg);
        }
    }
}