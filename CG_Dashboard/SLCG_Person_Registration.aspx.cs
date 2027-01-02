using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_Person_Registration : System.Web.UI.Page
    {
        private string HrmsConnectionString =>
            BarDatabaseHelper.GetHrmsConnectionString(3)
            ?? ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString
            ?? string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrWhiteSpace(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!SLCG_User_Registration_Quick_Access.CanUseFeature(nic, "register"))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadLookupDropdowns();
                ToggleCategoryPanels();
            }
        }

        protected void rblCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleCategoryPanels();
            HideStatus();
        }

        private void ToggleCategoryPanels()
        {
            bool isOfficer = string.Equals(rblCategory.SelectedValue, "OFFICER", StringComparison.OrdinalIgnoreCase);
            pnlRank.Visible = isOfficer;
            pnlRate.Visible = !isOfficer;
        }

        private void LoadLookupDropdowns()
        {
            string connStr = HrmsConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                lblHrmsStatus.Text = "SLCG_HRMS Disconnected";
                ShowStatus("SLCG_HRMS connection string is not configured.", isSuccess: false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();

                    ddlRank.Items.Clear();
                    ddlRank.Items.Add(new ListItem("-- Select Rank --", ""));
                    using (var cmd = new SqlCommand("SELECT Rank_NAME FROM dbo.ORank ORDER BY Rank_CODE", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string rank = Convert.ToString(rdr["Rank_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(rank))
                            {
                                ddlRank.Items.Add(new ListItem(rank, rank));
                            }
                        }
                    }

                    ddlRate.Items.Clear();
                    ddlRate.Items.Add(new ListItem("-- Select Rate --", ""));
                    using (var cmd = new SqlCommand("SELECT Rate_NAME FROM dbo.SRate ORDER BY Rate_CODE", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string rate = Convert.ToString(rdr["Rate_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(rate))
                            {
                                ddlRate.Items.Add(new ListItem(rate, rate));
                            }
                        }
                    }

                    ddlBaseShip.Items.Clear();
                    ddlBaseShip.Items.Add(new ListItem("-- Select Base / Ship --", ""));
                    using (var cmd = new SqlCommand("SELECT Base_NAME FROM dbo.Base ORDER BY Base_NAME", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string baseName = Convert.ToString(rdr["Base_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(baseName))
                            {
                                ddlBaseShip.Items.Add(new ListItem(baseName, baseName));
                            }
                        }
                    }

                    ddlBloodGroup.Items.Clear();
                    ddlBloodGroup.Items.Add(new ListItem("-- Select Blood Group --", ""));
                    using (var cmd = new SqlCommand("SELECT BLOOD_GROOP_NAME FROM dbo.BLOOD_GROOP ORDER BY BLOOD_GROOP_CODE", con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string bg = Convert.ToString(rdr["BLOOD_GROOP_NAME"])?.Trim();
                            if (!string.IsNullOrEmpty(bg))
                            {
                                ddlBloodGroup.Items.Add(new ListItem(bg, bg));
                            }
                        }
                    }
                }

                lblHrmsStatus.Text = "SLCG_HRMS Connected";
            }
            catch (Exception ex)
            {
                lblHrmsStatus.Text = "SLCG_HRMS Error";
                ShowStatus("Unable to load lookup lists from SLCG_HRMS: " + HttpUtility.HtmlEncode(ex.Message), isSuccess: false);
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string category = (rblCategory.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            bool isOfficer = string.Equals(category, "OFFICER", StringComparison.OrdinalIgnoreCase);
            string rankOrRate = (isOfficer ? ddlRank.SelectedValue : ddlRate.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();

            string officialNoSLN = (txtOfficialNoSLN.Text ?? string.Empty).Trim().ToUpperInvariant();
            string scgnNo = (txtScgnNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            string baseShip = (ddlBaseShip.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();

            string initials = (txtInitials.Text ?? string.Empty).Trim().ToUpperInvariant();
            string firstName = (txtFirstName.Text ?? string.Empty).Trim().ToUpperInvariant();
            string surname = (txtSurname.Text ?? string.Empty).Trim().ToUpperInvariant();
            string nameDenoted = (txtNameDenotedByInitials.Text ?? string.Empty).Trim().ToUpperInvariant();
            string gender = (rblGender.SelectedValue ?? "MALE").Trim().ToUpperInvariant();

            string nicNew = (txtNICNew.Text ?? string.Empty).Trim().ToUpperInvariant();
            string nicOld = (txtNICOld.Text ?? string.Empty).Trim().ToUpperInvariant();
            string primaryNic = !string.IsNullOrEmpty(nicNew) ? nicNew : nicOld;

            string dobText = (txtDOB.Text ?? string.Empty).Trim();
            string bloodGroup = (ddlBloodGroup.SelectedValue ?? string.Empty).Trim().ToUpperInvariant();
            string heightText = (txtHeight.Text ?? string.Empty).Trim();
            string eyeColor = (txtEyeColor.Text ?? string.Empty).Trim().ToUpperInvariant();
            string identificationMark = (txtIdentificationMark.Text ?? string.Empty).Trim().ToUpperInvariant();
            string permanentAddress = (txtPermanentAddress.Text ?? string.Empty).Trim().ToUpperInvariant();
            string nearestTown = (txtNearestTown.Text ?? string.Empty).Trim().ToUpperInvariant();
            string emailAddress = (txtEmailAddress.Text ?? string.Empty).Trim();

            var contactList = (hfContactNumbers.Value ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();
            string allContacts = string.Join(", ", contactList);
            string primaryMobile = contactList.Count > 0 ? contactList[0] : string.Empty;
            string secondaryTel = contactList.Count > 1 ? contactList[1] : string.Empty;

            if (string.IsNullOrEmpty(category) || (category != "OFFICER" && category != "SAILOR"))
            {
                ShowStatus("Please select a User Category (Officer or Sailor).", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(rankOrRate))
            {
                ShowStatus(isOfficer ? "Please select a Rank." : "Please select a Rate.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(officialNoSLN) || !Regex.IsMatch(officialNoSLN, @"^\d+\s*[A-Z]+$"))
            {
                ShowStatus("Official Number (SLN) must contain a number followed by letters in CAPS (e.g. 2860 NRT).", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(baseShip))
            {
                ShowStatus("Please select a Base / Ship.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(initials))
            {
                ShowStatus("Please enter Initials.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(firstName))
            {
                ShowStatus("Please enter First Name.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(surname))
            {
                ShowStatus("Please enter Surname.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(nameDenoted))
            {
                ShowStatus("Please enter Name Denoted by the Initials.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(nicNew) && string.IsNullOrEmpty(nicOld))
            {
                ShowStatus("Please enter New NIC (if available) or Old NIC.", isSuccess: false);
                return;
            }
            if (!string.IsNullOrEmpty(nicNew) && !Regex.IsMatch(nicNew, @"^\d{12}$"))
            {
                ShowStatus("New NIC must be exactly 12 digits (e.g. 198824000000).", isSuccess: false);
                return;
            }
            if (!string.IsNullOrEmpty(nicOld) && !Regex.IsMatch(nicOld, @"^\d{9}[VX]$"))
            {
                ShowStatus("Old NIC must be 9 digits followed by V or X (e.g. 882400000V).", isSuccess: false);
                return;
            }
            if (!DateTime.TryParseExact(dobText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
            {
                ShowStatus("Please enter a valid Date of Birth.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(bloodGroup))
            {
                ShowStatus("Please select a Blood Group.", isSuccess: false);
                return;
            }
            if (!double.TryParse(heightText, NumberStyles.Float, CultureInfo.InvariantCulture, out double heightVal) || heightVal <= 0)
            {
                ShowStatus("Please enter a valid numeric Height.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(eyeColor))
            {
                ShowStatus("Please enter Color of Eyes.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(identificationMark))
            {
                ShowStatus("Please enter Identification Mark.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(permanentAddress))
            {
                ShowStatus("Please enter Permanent Address.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(nearestTown))
            {
                ShowStatus("Please enter Nearest Town to Residence.", isSuccess: false);
                return;
            }
            if (string.IsNullOrEmpty(emailAddress) || !Regex.IsMatch(emailAddress, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowStatus("Please enter a valid Email Address.", isSuccess: false);
                return;
            }
            if (contactList.Count == 0)
            {
                ShowStatus("Please enter at least one Contact Number.", isSuccess: false);
                return;
            }
            foreach (var phone in contactList)
            {
                if (!Regex.IsMatch(phone, @"^[0-9+\-\s]{7,20}$"))
                {
                    ShowStatus("Invalid contact number format: <strong>" + HttpUtility.HtmlEncode(phone) + "</strong>.", isSuccess: false);
                    return;
                }
            }

            string savedPhotoPath = null;
            if (fuPhoto.HasFile)
            {
                string ext = (Path.GetExtension(fuPhoto.FileName) ?? string.Empty).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    ShowStatus("Personnel photo must be a JPG, JPEG, or PNG image.", isSuccess: false);
                    return;
                }
                if (fuPhoto.PostedFile != null && fuPhoto.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    ShowStatus("Personnel photo size must not exceed 2 MB.", isSuccess: false);
                    return;
                }

                const string photosFolder = @"C:\Uploads\Photos";
                Directory.CreateDirectory(photosFolder);
                string safeNic = Regex.Replace(primaryNic, @"[^A-Za-z0-9_-]", "_");
                string fileName = safeNic + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ext;
                savedPhotoPath = Path.Combine(photosFolder, fileName);
                fuPhoto.SaveAs(savedPhotoPath);
            }

            string connStr = HrmsConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                ShowStatus("SLCG_HRMS connection string is not configured.", isSuccess: false);
                return;
            }

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();

                    using (var chkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.SLCG_Person WHERE UPPER(LTRIM(RTRIM(ISNULL(NATIONAL_ID, '')))) = @NIC", con))
                    {
                        chkCmd.Parameters.AddWithValue("@NIC", primaryNic);
                        int existing = Convert.ToInt32(chkCmd.ExecuteScalar());
                        if (existing > 0)
                        {
                            ShowStatus("A personnel record with NIC <strong>" + HttpUtility.HtmlEncode(primaryNic) + "</strong> already exists in SLCG_HRMS.", isSuccess: false);
                            return;
                        }
                    }

                    const string insertSql = @"
INSERT INTO dbo.SLCG_Person
    (NATIONAL_ID, NIC_OLD, OFFICIAL_NO_Navy, OCGN_SLCG_number, PersonType, RANK_RATE, FIRST_NAME, NAME_initial, NAME_surname, FULL_NAME, GENDER,
     BASE, Station, DATE_OF_BIRTH, BLOOD_GROUP, HEIGHT, EYE_COLOR, IdentificationMarks,
     PERMANENT_ADDRESS, NEAREST_TOWN, EMAIL_ADDRESS, mobile, PERMANENT_TELEPHONE, CONTACT_NUMBERS, PHOTO_PATH, AVAILABILITY)
VALUES
    (@NIC, @NICOld, @OfficialNoSLN, @ScgnNo, @PersonType, @RankRate, @FirstName, @Initials, @Surname, @FullName, @Gender,
     @BaseShip, @BaseShip, @DOB, @BloodGroup, @Height, @EyeColor, @IdentificationMarks,
     @PermanentAddress, @NearestTown, @EmailAddress, @Mobile, @Telephone, @ContactNumbers, @PhotoPath, 'AVAILABLE');";

                    using (var insCmd = new SqlCommand(insertSql, con))
                    {
                        insCmd.Parameters.AddWithValue("@NIC", Truncate(primaryNic, 30));
                        insCmd.Parameters.AddWithValue("@NICOld", string.IsNullOrEmpty(nicOld) ? (object)DBNull.Value : Truncate(nicOld, 30));
                        insCmd.Parameters.AddWithValue("@OfficialNoSLN", Truncate(officialNoSLN, 30));
                        insCmd.Parameters.AddWithValue("@ScgnNo", string.IsNullOrEmpty(scgnNo) ? (object)DBNull.Value : Truncate(scgnNo, 30));
                        insCmd.Parameters.AddWithValue("@PersonType", Truncate(category, 10));
                        insCmd.Parameters.AddWithValue("@RankRate", Truncate(rankOrRate, 50));
                        insCmd.Parameters.AddWithValue("@FirstName", Truncate(firstName, 100));
                        insCmd.Parameters.AddWithValue("@Initials", Truncate(initials, 10));
                        insCmd.Parameters.AddWithValue("@Surname", Truncate(surname, 30));
                        insCmd.Parameters.AddWithValue("@FullName", Truncate(nameDenoted, 800));
                        insCmd.Parameters.AddWithValue("@Gender", Truncate(gender, 10));
                        insCmd.Parameters.AddWithValue("@BaseShip", Truncate(baseShip, 50));
                        insCmd.Parameters.AddWithValue("@DOB", dob.Date);
                        insCmd.Parameters.AddWithValue("@BloodGroup", Truncate(bloodGroup, 10));
                        insCmd.Parameters.AddWithValue("@Height", heightVal);
                        insCmd.Parameters.AddWithValue("@EyeColor", Truncate(eyeColor, 30));
                        insCmd.Parameters.AddWithValue("@IdentificationMarks", Truncate(identificationMark, 200));
                        insCmd.Parameters.AddWithValue("@PermanentAddress", Truncate(permanentAddress, 600));
                        insCmd.Parameters.AddWithValue("@NearestTown", Truncate(nearestTown, 100));
                        insCmd.Parameters.AddWithValue("@EmailAddress", Truncate(emailAddress, 150));
                        insCmd.Parameters.AddWithValue("@Mobile", Truncate(primaryMobile, 15));
                        insCmd.Parameters.AddWithValue("@Telephone", string.IsNullOrEmpty(secondaryTel) ? (object)DBNull.Value : Truncate(secondaryTel, 20));
                        insCmd.Parameters.AddWithValue("@ContactNumbers", Truncate(allContacts, 250));
                        insCmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrEmpty(savedPhotoPath) ? (object)DBNull.Value : Truncate(savedPhotoPath, 500));
                        insCmd.ExecuteNonQuery();
                    }
                }

                ShowStatus(
                    "Successfully registered <strong>" + HttpUtility.HtmlEncode(rankOrRate + " " + initials + " " + surname) +
                    "</strong> (SLN: <strong>" + HttpUtility.HtmlEncode(officialNoSLN) +
                    "</strong>, NIC: <strong>" + HttpUtility.HtmlEncode(primaryNic) +
                    "</strong>, Base/Ship: <strong>" + HttpUtility.HtmlEncode(baseShip) +
                    "</strong>) into SLCG_HRMS.",
                    isSuccess: true);

                ClearForm();
            }
            catch (Exception ex)
            {
                ShowStatus("Error registering personnel record: " + HttpUtility.HtmlEncode(ex.Message), isSuccess: false);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            HideStatus();
        }

        private void ClearForm()
        {
            rblCategory.SelectedValue = "OFFICER";
            rblGender.SelectedValue = "MALE";
            ToggleCategoryPanels();
            if (ddlRank.Items.Count > 0) ddlRank.SelectedIndex = 0;
            if (ddlRate.Items.Count > 0) ddlRate.SelectedIndex = 0;
            if (ddlBaseShip.Items.Count > 0) ddlBaseShip.SelectedIndex = 0;
            if (ddlBloodGroup.Items.Count > 0) ddlBloodGroup.SelectedIndex = 0;

            txtOfficialNoSLN.Text = string.Empty;
            txtScgnNo.Text = string.Empty;
            txtInitials.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtSurname.Text = string.Empty;
            txtNameDenotedByInitials.Text = string.Empty;
            txtNICNew.Text = string.Empty;
            txtNICOld.Text = string.Empty;
            txtDOB.Text = string.Empty;
            txtHeight.Text = string.Empty;
            txtEyeColor.Text = string.Empty;
            txtIdentificationMark.Text = string.Empty;
            txtPermanentAddress.Text = string.Empty;
            txtNearestTown.Text = string.Empty;
            txtEmailAddress.Text = string.Empty;
            hfContactNumbers.Value = string.Empty;
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void ShowStatus(string htmlMessage, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success mb-4 shadow-sm" : "alert alert-danger mb-4 shadow-sm";
            litStatus.Text = htmlMessage;
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            litStatus.Text = string.Empty;
        }
    }
}
