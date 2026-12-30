using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        private string username;
        public static string PCGDASHBOARD => ConfigurationManager.ConnectionStrings["CGDash"]?.ConnectionString ?? string.Empty;
        public static string PCGHRMS => BarDatabaseHelper.GetHrmsConnectionString(3) ?? ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString ?? string.Empty;

        public static SqlConnection GetCGDashboardConnection() => new SqlConnection(PCGDASHBOARD);
        public static SqlConnection GetCGHRMSConnection() => new SqlConnection(PCGHRMS);

        public string getUserName => username;

        protected string PortalDisplayName
        {
            get
            {
                var file = System.IO.Path.GetFileName(Request.Path);
                if (file.StartsWith("Kit_", StringComparison.OrdinalIgnoreCase))
                    return "Kit Management System";
                if (file.StartsWith("Bill_", StringComparison.OrdinalIgnoreCase))
                    return "Bill Management System";
                if (file.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase) ||
                    file.Equals("Officers_Bar_Quick_Access.aspx", StringComparison.OrdinalIgnoreCase) ||
                    file.Equals("Officer_Bar_Stock_Authorization.aspx", StringComparison.OrdinalIgnoreCase) ||
                    file.StartsWith("Stock_Authorization_", StringComparison.OrdinalIgnoreCase))
                    return "Bar Management System";
                return "Internal System Management Portal";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Response.ContentEncoding = System.Text.Encoding.UTF8;
                Response.Charset = "utf-8";
            }
            catch { }

            bool isHomePage = string.Equals(System.IO.Path.GetFileName(Request.Path),
                "Home.aspx", StringComparison.OrdinalIgnoreCase);
            frameworkAssets.Visible = true;
            legacyNavigationScripts.Visible = true;
            siteBody.Attributes["class"] = isHomePage ? "slcg-app home-dashboard" : "slcg-app";
            homePlatformTitle.Visible = true;
            homePlatformTitle.InnerText = "SLCG " + PortalDisplayName.ToUpperInvariant();
            homeLinksToggle.Visible = false;
            homeProfile.Visible = false;

            try
            {
                var path = Request.RawUrl;
                var tmpFile = System.IO.Path.GetFileName(path ?? string.Empty);
                var file = (tmpFile ?? string.Empty).ToLowerInvariant();

                bool isPublicPage = file == "userlogin.aspx"
                                    || file == "usersignup.aspx"
                                    || string.IsNullOrEmpty(file)
                                    || !file.Contains(".");

                var nic = Session?["NIC_Number"] as string;
                bool isAuthenticated = !string.IsNullOrWhiteSpace(nic);

                if (!isPublicPage && !isAuthenticated)
                {
                    Response.Redirect("~/UserLogin.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }
            catch { }

            SetDefaultNavbarVisibility();

            try
            {
                if (Session["User_type"] != null && !string.IsNullOrEmpty(Session["User_type"].ToString()))
                {
                    userInfoPanel.Visible = true;
                    PopulateUserInfo();

                    if (AccessControlService.IsAdministratorForCurrentUser())
                    {
                        ShowAdminLoggedInNavbar();
                        ShowAdminSidebarMenu();
                    }
                    else
                    {
                        ShowUserLoggedInNavbar();
                        FilterSidebarLinks();
                    }
                }
                else
                {
                    ShowLoggedOutNavbar();
                    HideAllSidebarMenus();
                    userInfoPanel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowLoggedOutNavbar();
                HideAllSidebarMenus();
                userInfoPanel.Visible = false;
                System.Diagnostics.Debug.WriteLine("Error in Page_Load: " + ex.Message);
            }

            try
            {
                var path = Request.RawUrl;
                if (!string.IsNullOrEmpty(path))
                {
                    var lower = path.ToLowerInvariant();
                    if (!lower.EndsWith("/accessdenied.aspx") && !lower.EndsWith("/userlogin.aspx") && !lower.EndsWith("/usersignup.aspx"))
                    {
                        if (!PermissionManager.CanAccessUrlForCurrentUser(path))
                        {
                            Response.Redirect("~/AccessDenied.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;
                        }
                    }
                }
            }
            catch { }

            try
            {
                var canActions = CanPerformActionsForCurrentUserLocal(Request.RawUrl);
                var script = $"window.canPerformActionsOnPage = {(canActions ? "true" : "false")};";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "permActionsFlag", script, true);
            }
            catch { }

            if (isHomePage)
            {
                homeProfile.Visible = false;
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            PrepareSessionDetails();
        }

        private void PrepareSessionDetails()
        {
            if (Session?["NIC_Number"] == null || !AccessControlService.HasAccess("Home.aspx"))
            {
                liNotifications.Visible = false;
                return;
            }

            // Optional databases are loaded after the dashboard has rendered.
            userInfoPanel.Attributes["data-session-details-url"] = ResolveUrl("~/SessionDetails.ashx");
            Label14.Text = "Loading...";
            Label16.Text = "Loading...";
            Label14.Attributes["data-session-station"] = "true";
            Label16.Attributes["data-session-base"] = "true";

            bool registrations = AccessControlService.HasAccess("Member_Management.aspx");
            bool passwords = AccessControlService.HasAccess("Password_Management.aspx");
            bool bills = AccessControlService.HasAccess("Bill_Approval.aspx");
            liNotifications.Visible = registrations || passwords || bills;
            lnkNotifRegRequests.Visible = registrations;
            lnkNotifPwdRequests.Visible = passwords;
            lnkNotifBillApprovals.Visible = bills;
            lblNotifTotalBadge.Visible = true;
            lblNotifTotalBadge.Style["display"] = "none";
            lblNotifTotalBadge.Attributes["data-pending-total"] = "true";
            lblNotifRegCount.Attributes["data-pending-count"] = "Registrations";
            lblNotifPwdCount.Attributes["data-pending-count"] = "Passwords";
            lblNotifBillCount.Attributes["data-pending-count"] = "Bills";
            lblNotifRegPreview.Attributes["data-pending-preview"] = "Registrations";
            lblNotifPwdPreview.Attributes["data-pending-preview"] = "Passwords";
            lblNotifBillPreview.Attributes["data-pending-preview"] = "Bills";
            lblNotifRegCount.Text = lblNotifPwdCount.Text = lblNotifBillCount.Text = "Loading...";
            lblNotifRegPreview.Text = lblNotifPwdPreview.Text = lblNotifBillPreview.Text = "Loading requests...";
            lnkMemberManagement.Attributes["data-pending-menu"] = "Registrations";
            lnkPasswordManagement.Attributes["data-pending-menu"] = "Passwords";
            lnkBillApproval.Attributes["data-pending-menu"] = "Bills";
        }

        private void FilterSidebarLinks()
        {
            try
            {
                var sidebarAnchors = new HtmlAnchor[]
                {
                    lnkOfficersQuickAccess, lnkOfficersPOS, lnkOfficersQuickSearch, lnkOfficersStock,
                    lnkOfficersPurchases, lnkOfficersSettlement, lnkOfficersReports,
                    lnkBillQuickAccess, lnkBillRegister, lnkBillPayment, lnkBillApproval,
                    lnkBillDashboard, lnkBillReports, lnkBillSearch, lnkBillOfficerSetup, lnkBillManageLocation,
                    lnkKitQuickAccess, lnkKitRegister, lnkKitOncharge, lnkKitIssue, lnkKitLossDamage, lnkKitDashboard, lnkKitReports, lnkKitAdjustStock,
                    lnkMemberManagement, lnkManageUserRoles, lnkManageUserAccess, lnkAssignSpeedButtons, lnkPasswordManagement, lnkUserActivityLog
                };

                foreach (var anchor in sidebarAnchors)
                {
                    if (anchor == null) continue;
                    var href = anchor.HRef ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(href)) { anchor.Visible = false; continue; }
                    href = href.Trim();
                    if (href.StartsWith("javascript", StringComparison.OrdinalIgnoreCase) || href.StartsWith("#")) { anchor.Visible = false; continue; }

                    bool allowed = false;
                    try { allowed = CanAccessUrlForCurrentUserLocal(href); } catch { }
                    anchor.Visible = allowed;
                }

                try
                {
                    bool billVisible = (lnkBillQuickAccess != null && lnkBillQuickAccess.Visible) ||
                                       (lnkBillRegister != null && lnkBillRegister.Visible) ||
                                       (lnkBillPayment != null && lnkBillPayment.Visible) ||
                                       (lnkBillApproval != null && lnkBillApproval.Visible) ||
                                       (lnkBillDashboard != null && lnkBillDashboard.Visible) ||
                                       (lnkBillReports != null && lnkBillReports.Visible) ||
                                       (lnkBillSearch != null && lnkBillSearch.Visible) ||
                                       (lnkBillOfficerSetup != null && lnkBillOfficerSetup.Visible) ||
                                       (lnkBillManageLocation != null && lnkBillManageLocation.Visible);
                    if (billManagementMainMenu != null) billManagementMainMenu.Visible = billVisible;
                }
                catch { }

                try
                {
                    bool kitVisible = (lnkKitQuickAccess != null && lnkKitQuickAccess.Visible) ||
                                      (lnkKitRegister != null && lnkKitRegister.Visible) ||
                                      (lnkKitOncharge != null && lnkKitOncharge.Visible) ||
                                      (lnkKitIssue != null && lnkKitIssue.Visible) ||
                                      (lnkKitLossDamage != null && lnkKitLossDamage.Visible) ||
                                      (lnkKitDashboard != null && lnkKitDashboard.Visible) ||
                                      (lnkKitReports != null && lnkKitReports.Visible) ||
                                      (lnkKitAdjustStock != null && lnkKitAdjustStock.Visible);
                    if (kitManagementMainMenu != null) kitManagementMainMenu.Visible = kitVisible;
                }
                catch { }

                try
                {
                    bool itVisible = (lnkMemberManagement != null && lnkMemberManagement.Visible) ||
                                     (lnkManageUserRoles != null && lnkManageUserRoles.Visible) ||
                                     (lnkManageUserAccess != null && lnkManageUserAccess.Visible) ||
                                     (lnkAssignSpeedButtons != null && lnkAssignSpeedButtons.Visible) ||
                                     (lnkPasswordManagement != null && lnkPasswordManagement.Visible) ||
                                     (lnkUserActivityLog != null && lnkUserActivityLog.Visible);
                    if (itMainMenu != null) itMainMenu.Visible = itVisible;
                }
                catch { }
            }
            catch { }
        }

        public bool UserHasPageAccess(string href = null)
        {
            try
            {
                if (string.IsNullOrEmpty(href)) href = Request.RawUrl;
                return CanAccessUrlForCurrentUserLocal(href);
            }
            catch { return false; }
        }

        public bool UserHasActionPermission(string href = null)
        {
            try
            {
                if (string.IsNullOrEmpty(href)) href = Request.RawUrl;
                return CanPerformActionsForCurrentUserLocal(href);
            }
            catch { return false; }
        }

        private bool CanAccessUrlForCurrentUserLocal(string href)
        {
            return AccessControlService.HasAccess(href);
        }

        private bool CanPerformActionsForCurrentUserLocal(string href)
        {
            return AccessControlService.HasActions(href);
        }

        private void SetDefaultNavbarVisibility()
        {
            liLogin.Visible = false;
            liSignUp.Visible = false;
            liNewUser.Visible = false;
            liLogout.Visible = false;
        }

        private void ShowLoggedOutNavbar()
        {
            liLogin.Visible = true;
            liSignUp.Visible = true;
            liNewUser.Visible = false;
            liLogout.Visible = false;
        }

        private void ShowUserLoggedInNavbar()
        {
            liLogin.Visible = false;
            liSignUp.Visible = false;
            liNewUser.Visible = true;
            liLogout.Visible = true;
        }

        private void ShowAdminLoggedInNavbar()
        {
            liLogin.Visible = false;
            liSignUp.Visible = false;
            liNewUser.Visible = true;
            liLogout.Visible = true;
        }

        private void PopulateUserInfo()
        {
            try
            {
                if (Session["Login_ID"] != null)
                {
                    Label1.Text = Session["Login_ID"].ToString();
                    Label7.Visible = true;
                    Label1.Visible = true;
                }
                if (Session["NIC_Number"] != null)
                {
                    Label2.Text = Session["NIC_Number"].ToString();
                    Label8.Visible = true;
                    Label2.Visible = true;
                }
                if (Session["User_type"] != null)
                {
                    Label3.Text = PermissionManager.IsProtectedSuperAdminNic(Convert.ToString(Session["NIC_Number"]))
                        ? "Super Admin" : Session["User_type"].ToString();
                    Label9.Visible = true;
                    Label3.Visible = true;
                }
                if (Session["Clearance_level"] != null)
                {
                    Label4.Text = Session["Clearance_level"].ToString();
                    Label10.Visible = false;
                    Label4.Visible = false;
                }
                if (Session["U_Status"] != null)
                {
                    Label5.Text = Session["U_Status"].ToString();
                    Label11.Visible = true;
                    Label5.Visible = true;
                }
                if (Session["Name_with_Initials"] != null)
                {
                    Label6.Text = Session["Name_with_Initials"].ToString();
                    Label12.Visible = true;
                    Label6.Visible = true;
                }

                if (Session["User_type"] != null)
                {
                    var role = Session["User_type"].ToString();
                    if (PermissionManager.IsSuperAdminNic(Convert.ToString(Session["NIC_Number"])) ||
                        string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(role, "System Administrator", StringComparison.OrdinalIgnoreCase))
                        LinkButton4.Text = "Hello System Admin";
                    else if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                        LinkButton4.Text = "Hello Admin";
                    else
                        LinkButton4.Text = "Hello " + (Session["Name_with_Initials"]?.ToString() ?? "User");
                }
            }
            catch { }
        }

        private void HideAllSidebarMenus()
        {
            try { itMainMenu.Visible = false; } catch { }
            try { officersBarMainMenu.Visible = false; } catch { }
            try { billManagementMainMenu.Visible = false; } catch { }
            try { kitManagementMainMenu.Visible = false; } catch { }
        }

        private void ShowUserSidebarMenu()
        {
            try
            {
                itMainMenu.Visible = CanAccessUrlForCurrentUserLocal("Member_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Permission_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Manage_User_Access.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Password_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("User_Activity_Log.aspx");
            }
            catch { }
            ConfigureBarMenuVisibility(false);
            ConfigureBillMenuVisibility(false);
            ConfigureKitMenuVisibility(false);
        }

        private void ShowAdminSidebarMenu()
        {
            try { itMainMenu.Visible = true; } catch { }
            ConfigureBarMenuVisibility(true);
            ConfigureBillMenuVisibility(true);
            ConfigureKitMenuVisibility(true);
        }

        private void ConfigureKitMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    kitManagementMainMenu.Visible = true;
                    return;
                }

                kitManagementMainMenu.Visible =
                    CanAccessUrlForCurrentUserLocal("Kit_Management_Quick_Access.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Register.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Oncharge.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Issue.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Loss_Damage.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Dashboard.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Reports.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Adjust_Stock.aspx");
            }
            catch
            {
                kitManagementMainMenu.Visible = false;
            }
        }

        private void ConfigureBillMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    billManagementMainMenu.Visible = true;
                    return;
                }

                billManagementMainMenu.Visible =
                    CanAccessUrlForCurrentUserLocal("Bill_Management_Quick_Access.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Register.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Payment.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Approval.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Analysis_Dashboard.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Reports.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Search.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Officer_Setup.aspx");
            }
            catch
            {
                billManagementMainMenu.Visible = false;
            }
        }

        private void ConfigureBarMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    officersBarMainMenu.Visible = true;
                    return;
                }

                string nic = Session["NIC_Number"] as string;
                if (string.IsNullOrEmpty(nic))
                {
                    officersBarMainMenu.Visible = false;
                    return;
                }

                bool hasOfficersPerm = AccessControlService.HasAnyBarGrantForCurrentUser() ||
                    AccessControlService.HasAccess("Officer_Bar_Stock_Authorization.aspx");
                officersBarMainMenu.Visible = hasOfficersPerm;
            }
            catch
            {
                officersBarMainMenu.Visible = false;
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserLogin.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserSignup.aspx");
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            Response.Redirect("PersonalProfile.aspx");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            PermissionManager.LogUserActivity(
                Convert.ToString(Session["NIC_Number"]),
                "UserLogout",
                "User signed out from system",
                Request.RawUrl,
                Convert.ToString(Session["Login_ID"]));
            Session.Clear();
            Session.Abandon();
            if (Request.Cookies["ASP.NET_SessionId"] != null)
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
            string clearStorageScript = @"
            <script>
                localStorage.removeItem('CG_Dashboard_MenuStates');
                localStorage.removeItem('sidebarVisible');
            </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "ClearStorage", clearStorageScript);
            Response.Redirect("UserLogin.aspx");
        }
    }
}
