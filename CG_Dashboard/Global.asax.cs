using System;
using System.Web;

namespace CG_Dashboard
{
    public class Global : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var path = Request.AppRelativeCurrentExecutionFilePath;
            if (!string.IsNullOrEmpty(path) &&
                (path.EndsWith(".css", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".js", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".woff2", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".ico", StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }
            try
            {
                Response.ContentEncoding = System.Text.Encoding.UTF8;
                Response.Charset = "utf-8";
                Response.HeaderEncoding = System.Text.Encoding.UTF8;
                Request.ContentEncoding = System.Text.Encoding.UTF8;
            }
            catch { }
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            var ctx = HttpContext.Current;
            if (ctx == null) return;
            if (ctx.Request.AppRelativeCurrentExecutionFilePath == "~/" ||
                string.Equals(ctx.Request.AppRelativeCurrentExecutionFilePath, "~", StringComparison.Ordinal))
            {
                ctx.Response.Redirect("~/UserLogin.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            var page = AccessControlService.NormalizeUrl(ctx.Request.RawUrl);
            if (page == null) return;

            var anonymous = page.Equals("/UserLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                page.Equals("/UserSignup.aspx", StringComparison.OrdinalIgnoreCase) ||
                page.Equals("/AccessDenied.aspx", StringComparison.OrdinalIgnoreCase) ||
                page.Equals("/Error.aspx", StringComparison.OrdinalIgnoreCase);
            if (!anonymous)
            {
                ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                ctx.Response.Cache.SetNoStore();
                ctx.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            }
            var nic = Convert.ToString(ctx.Session == null ? null : ctx.Session["NIC_Number"]);
            if (!anonymous && string.IsNullOrWhiteSpace(nic))
            {
                ctx.Response.Redirect("~/UserLogin.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!AccessControlService.HasAccess(ctx.Request.RawUrl))
            {
                PermissionManager.AuditAccessDenied(nic, ctx.Request.RawUrl, "Page access");
                ctx.Response.Redirect("~/AccessDenied.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            if (AccessControlService.IsQuickActivationUrl(ctx.Request.RawUrl) &&
                !AccessControlService.IsQuickActivationPostback(ctx.Request))
            {
                PermissionManager.AuditAccessDenied(nic, ctx.Request.RawUrl, "Quick activation only");
                ctx.Response.Redirect("~/AccessDenied.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            if (string.Equals(ctx.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) &&
                !AccessControlService.HasActions(ctx.Request.RawUrl) &&
                !AccessControlService.IsReadOnlyPostback(ctx.Request))
            {
                PermissionManager.AuditAccessDenied(nic, ctx.Request.RawUrl, "Action postback");
                ctx.Response.Redirect("~/AccessDenied.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            var page = Context.CurrentHandler as System.Web.UI.Page;
            if (page != null)
                page.PreRenderComplete += (source, args) => AccessControlService.EnforceActions(page);
        }

        private static readonly object ErrorLogLock = new object();

        protected void Application_Error(object sender, EventArgs e)
        {
            try
            {
                Exception ex = Server.GetLastError();
                if (ex == null) return;

                Exception baseEx = ex.GetBaseException();
                if (baseEx is System.Threading.ThreadAbortException) return;

                string refId = DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
                var ctx = HttpContext.Current;
                string rawUrl = ctx?.Request?.RawUrl ?? "(unknown)";
                string nic = string.Empty;
                string loginId = string.Empty;
                try
                {
                    if (ctx?.Session != null)
                    {
                        nic = Convert.ToString(ctx.Session["NIC_Number"]);
                        loginId = Convert.ToString(ctx.Session["Login_ID"]);
                    }
                }
                catch { }

                string entry = string.Format(
                    "[{0:yyyy-MM-dd HH:mm:ss} UTC] Ref={1} Url={2} User={3}/{4}{5}{6}{5}------------------------------------------------------------{5}",
                    DateTime.UtcNow, refId, rawUrl, loginId, nic, Environment.NewLine, ex);

                System.Diagnostics.Trace.TraceError(entry);

                try
                {
                    if (ctx?.Session != null)
                    {
                        ctx.Session["LastErrorRef"] = refId;
                        ctx.Session["LastErrorSummary"] = baseEx.GetType().Name + ": " + baseEx.Message;
                    }
                }
                catch { }

                try
                {
                    if (ctx?.Server != null)
                    {
                        string logDir = ctx.Server.MapPath("~/App_Data/Logs");
                        if (!System.IO.Directory.Exists(logDir))
                            System.IO.Directory.CreateDirectory(logDir);
                        string logFile = System.IO.Path.Combine(logDir, "error-" + DateTime.UtcNow.ToString("yyyy-MM-dd") + ".log");
                        lock (ErrorLogLock)
                        {
                            System.IO.File.AppendAllText(logFile, entry, System.Text.Encoding.UTF8);
                        }
                    }
                }
                catch { }
            }
            catch { }
        }
    }
}
