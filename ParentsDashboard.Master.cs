using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace MathAppPrototype01
{
    public partial class ParentsDashboard : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent caching
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // Prevent access if not logged in
            if (Session["Email"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string email = Session["Email"].ToString();

            if (!IsPostBack)
            {
                // 👇 Set session on initial load
                if (Session["SelectedStudentUserName"] == null)
                {
                    SelectFirstStudentAsDefault(email);
                }

                // 👇 THEN bind profiles AFTER session is definitely set
                LoadProfilePictures();
                LoadStudentProfiles(email);

                HighlightActiveSidebarLink(Page.AppRelativeVirtualPath);
            }
            else
            {
                // Rebind in postbacks too, in case profiles are added
                LoadProfilePictures();
                LoadStudentProfiles(email);
            }
        }

        private void LoadStudentProfiles(string email)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
SELECT s.UserCode, s.Username, s.Name, p.ProfilePicture
FROM STUDENTS_T s
LEFT JOIN PROFILE_PICTURES_T p ON s.ProfilePicture = p.Id
WHERE s.ParentsEmail = @Email AND (s.DeleteInd IS NULL OR s.DeleteInd <> 'X')";



            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            rptStudentProfiles.DataSource = dt;
            rptStudentProfiles.DataBind();
        }

        private void SelectFirstStudentAsDefault(string email)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT TOP 1 Username FROM STUDENTS_T WHERE ParentsEmail = @Email AND (DeleteInd IS NULL OR DeleteInd <> 'X') ORDER BY CreatedDt ASC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Session["SelectedStudentUserName"] = result.ToString();
                }
            }
        }

        protected void rptStudentProfiles_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                Session["SelectedStudentUserName"] = e.CommandArgument.ToString();
                Response.Redirect(Request.RawUrl); // Reload current page
            }
        }

        //protected void rptStudentProfiles_ItemDataBound(object sender, RepeaterItemEventArgs e)
        //{
        //    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //    {
        //        string currentUserCode = DataBinder.Eval(e.Item.DataItem, "Username").ToString();
        //        string selected = Session["SelectedStudentUserName"]?.ToString();

        //        if (selected != null && currentUserCode.Trim() == selected.Trim())
        //        {
        //            LinkButton btn = (LinkButton)e.Item.FindControl("btnSelectStudent");
        //            btn.CssClass += " selected-profile"; // Class should be applied now
        //        }
        //    }
        //}

        protected string GetProfileButtonCss(object usernameObj)
        {
            string username = usernameObj?.ToString()?.Trim() ?? "";
            string selected = Session["SelectedStudentUserName"]?.ToString()?.Trim() ?? "";

            return username == selected ? "profile-button selected-profile" : "profile-button";
        }


        private static string GenerateUserCode()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        protected void btnSubmitStudent_Click(object sender, EventArgs e)
        {
            string name = txtNewName1.Text.Trim();
            string username = txtNewUsername1.Text.Trim();
            string email = txtNewEmail1.Text.Trim();
            string password = txtNewPassword1.Text.Trim(); // This is plain; hash it before saving
            int profilePic = GetProfilePictureId(hfSelectedProfilePic1.Value);
            string userCode = GenerateUserCode(); // Your custom user code generator
            DateTime now = DateTime.Now;

            // Input validation
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ScriptManager.RegisterStartupScript(UpdatePanelAddStudent, UpdatePanelAddStudent.GetType(), "emptyFields",
                    "Swal.fire({ icon: 'warning', title: 'Missing Fields', text: 'Please fill in all required fields.' });", true);
                return;
            }

            // Email format validation
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ScriptManager.RegisterStartupScript(UpdatePanelAddStudent, UpdatePanelAddStudent.GetType(), "invalidEmail",
                    "Swal.fire({ icon: 'error', title: 'Invalid Email', text: 'Please enter a valid email address.' });", true);
                return;
            }

            // Password length check (example: min 6 characters)
            if (password.Length < 6)
            {
                ScriptManager.RegisterStartupScript(UpdatePanelAddStudent, UpdatePanelAddStudent.GetType(), "shortPassword",
                    "Swal.fire({ icon: 'error', title: 'Weak Password', text: 'Password must be at least 6 characters long.' });", true);
                return;
            }

            string hashedPassword = SecurityHelper.HashPassword(password); // Implement or reuse your hashing method


            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check if Username already exists
                string usernameCheck = "SELECT COUNT(*) FROM STUDENTS_T WHERE Username = @Username AND ISNULL(DeleteInd, '') <> 'X'";
                using (SqlCommand checkCmd = new SqlCommand(usernameCheck, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int existingUsername = (int)checkCmd.ExecuteScalar();
                    if (existingUsername > 0)
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanelAddStudent, UpdatePanelAddStudent.GetType(), "usernameTaken",
                            "Swal.fire({ icon: 'error', title: 'Oops...', text: 'Username is already taken!' });", true);
                        return;
                    }
                }

                // Check if Email already exists in USERS_T
                string emailCheck = "SELECT COUNT(*) FROM USERS_T WHERE Email = @Email AND ISNULL(DeleteInd, '') <> 'X'";
                using (SqlCommand emailCmd = new SqlCommand(emailCheck, conn))
                {
                    emailCmd.Parameters.AddWithValue("@Email", email);
                    int existingEmail = (int)emailCmd.ExecuteScalar();
                    if (existingEmail > 0)
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanelAddStudent, UpdatePanelAddStudent.GetType(), "emailTaken",
                            "Swal.fire({ icon: 'error', title: 'Oops...', text: 'Email is already registered!' });", true);
                        return;
                    }
                }

                // Insert into USERS_T
                string insertUserQuery = @"
            INSERT INTO USERS_T (Email, Password, UserType, CreatedDt, UpdatedDt, DeleteInd)
            VALUES (@Email, @Password, 'Student', @CreatedDt, @UpdatedDt, NULL);
            SELECT SCOPE_IDENTITY();";

                int newUserId;
                using (SqlCommand userCmd = new SqlCommand(insertUserQuery, conn))
                {
                    userCmd.Parameters.AddWithValue("@Email", email);
                    userCmd.Parameters.AddWithValue("@Password", hashedPassword);
                    userCmd.Parameters.AddWithValue("@CreatedDt", now);
                    userCmd.Parameters.AddWithValue("@UpdatedDt", now);

                    newUserId = Convert.ToInt32(userCmd.ExecuteScalar()); // Get newly created UserId
                }

                // Insert into STUDENTS_T
                string insertStudentQuery = @"
            INSERT INTO STUDENTS_T 
            (UserCode, Name, Email, Password, ParentsEmail, Username, ProfilePicture, CreatedDt, UpdatedDt, DeleteInd, UserId)
            VALUES 
            (@UserCode, @Name, @Email, @Password, @ParentsEmail, @Username, @ProfilePic, @CreatedDt, @UpdatedDt, NULL, @UserId);";

                using (SqlCommand studentCmd = new SqlCommand(insertStudentQuery, conn))
                {
                    studentCmd.Parameters.AddWithValue("@UserCode", userCode);
                    studentCmd.Parameters.AddWithValue("@Name", name);
                    studentCmd.Parameters.AddWithValue("@Email", email);
                    studentCmd.Parameters.AddWithValue("@Password", hashedPassword);
                    studentCmd.Parameters.AddWithValue("@ParentsEmail", Session["Email"].ToString());
                    studentCmd.Parameters.AddWithValue("@Username", username);
                    studentCmd.Parameters.AddWithValue("@ProfilePic", profilePic);
                    studentCmd.Parameters.AddWithValue("@CreatedDt", now);
                    studentCmd.Parameters.AddWithValue("@UpdatedDt", now);
                    studentCmd.Parameters.AddWithValue("@UserId", newUserId);

                    studentCmd.ExecuteNonQuery();
                }

                Session["UserCode"] = userCode;

                // Optional: Reload students list
                LoadStudentProfiles(email);

                // Show success alert and redirect
                string successScript = @"
            Swal.fire({
                icon: 'success',
                title: 'New Profile Created!',
                text: 'New student account has been created!'
            }).then(function () {
                window.location.href = 'Overview.aspx';
            });";
                ScriptManager.RegisterStartupScript(UpdatePanelAddStudent, UpdatePanelAddStudent.GetType(), "accountCreated", successScript, true);
            }
        }

        [System.Web.Services.WebMethod]
        public static bool IsUsernameTaken(string username)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM STUDENTS_T WHERE Username = @Username AND DeleteInd IS NULL";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        //-------------
        private void ShowAlert(string message)
        {
            string script = $"Swal.fire({{text: '{message}', icon: 'info'}});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
        }

        private void LoadProfilePictures()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = "SELECT ProfilePicture FROM PROFILE_PICTURES_T WHERE  (DeleteInd IS NULL OR DeleteInd <> 'X') ";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptProfilePictures.DataSource = dt;
            rptProfilePictures.DataBind();
        }

        private int GetProfilePictureId(string profilePictureUrl)
        {
            if (string.IsNullOrWhiteSpace(profilePictureUrl))
                return 1; // default

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string query = "SELECT Id FROM PROFILE_PICTURES_T WHERE ProfilePicture = @Url";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Url", profilePictureUrl);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 1; // fallback to default
            }
        }

        private void HighlightActiveSidebarLink(string currentPage)
        {
            // Reset all buttons to default first
            lnkOverview.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkAchievements.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkQuizProgress.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkStreakLog.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkMission.Attributes["class"] = "d-flex btn align-items-center mb-3";

            // Apply active style
            if (currentPage.EndsWith("Overview.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkOverview.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("StudentAchievements.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkAchievements.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("QuizProgress.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkQuizProgress.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("StreakLog.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkStreakLog.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("Missions.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkMission.Attributes["class"] += " active-sidebar";
            }
        }
    }
}