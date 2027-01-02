using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class SLCG_User_Registration_Quick_Access : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = (Session["NIC_Number"] as string ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }
            if (!PermissionManager.CanAccessUrlForCurrentUser("SLCG_User_Registration_Quick_Access.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            bool isAdmin = AccessControlService.IsAdministratorForCurrentUser();
            divRegisterCard.Visible = CanUseFeature(nic, "register");
            divSearchCard.Visible = CanUseFeature(nic, "search");
            divPrintIdCard.Visible = CanUseFeature(nic, "printid");
            divTrainingCard.Visible = CanUseFeature(nic, "training");
            divViewTrainingCard.Visible = CanUseFeature(nic, "viewtraining");
            if (divMarkAvailabilityCard != null) divMarkAvailabilityCard.Visible = CanUseFeature(nic, "markavailability");
            divAdminCard.Visible = isAdmin;
        }

        public static bool HasAnyModuleAccess(string nic)
        {
            return !string.IsNullOrWhiteSpace(GetAssignedAccessLevel(nic));
        }

        private static string GetAssignedAccessLevel(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return string.Empty;

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["CGDash"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(connStr)) return string.Empty;

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 AccessLevel FROM dbo.SLCG_Registration_User_Access WHERE UPPER(LTRIM(RTRIM(UserNIC))) = UPPER(LTRIM(RTRIM(@NIC)));", con))
                {
                    cmd.CommandTimeout = 5;
                    cmd.Parameters.AddWithValue("@NIC", nic.Trim());
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    return val == null || val == DBNull.Value ? string.Empty : Convert.ToString(val).Trim();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string GetUserModuleAccess(string nic)
        {
            if (AccessControlService.IsAdministratorForCurrentUser()) return "Admin";
            return GetAssignedAccessLevel(nic);
        }

        public static bool CanUseFeature(string nic, string feature)
        {
            string level = GetUserModuleAccess(nic);
            if (string.Equals(level, "Admin", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(level, "Full Access", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (string.Equals(level, "Standard Full", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "register" || feature == "search" || feature == "printid" || feature == "training" || feature == "viewtraining" || feature == "markavailability" || feature == "edit_person";
            }
            if (string.Equals(level, "Person CRUD", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "register" || feature == "search" || feature == "edit_person" || feature == "markavailability";
            }
            if (string.Equals(level, "Register & Search", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(level, "Register Only", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "register" || feature == "search";
            }
            if (string.Equals(level, "Print ID", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "printid" || feature == "search";
            }
            if (string.Equals(level, "Training CRUD", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "training" || feature == "viewtraining" || feature == "training_crud";
            }
            if (string.Equals(level, "Training", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "training" || feature == "viewtraining";
            }
            if (string.Equals(level, "Search & Training", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "search" || feature == "training" || feature == "viewtraining";
            }
            if (string.Equals(level, "View Training", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "viewtraining";
            }
            if (string.Equals(level, "View Only", StringComparison.OrdinalIgnoreCase))
            {
                return feature == "search" || feature == "viewtraining";
            }
            return false;
        }
    }
}
