using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class StudentProfile : System.Web.UI.Page
    {
        public string CurrentProfilePicture
        {
            get => ViewState["CurrentProfilePicture"]?.ToString() ?? "";
            set => ViewState["CurrentProfilePicture"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Force browser to not cache this page
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // 🔐 Prevent access if session expired
            if (Session["UserCode"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string userCode = Session["UserCode"].ToString();
                LoadUserProfile(userCode);
                LoadQuizProgress(userCode);
                LoadAchievementsSummary(userCode);
            }
        }

        private void LoadUserProfile(string userCode)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string query = @"
SELECT S.Name, S.Username, S.Email, S.Password, S.ParentsEmail,
       P.ProfilePicture, S.Diamond, S.ExpPoints, 
       S.CurrentStreak, S.LastLearnedCode
FROM STUDENTS_T S
LEFT JOIN PROFILE_PICTURES_T P ON S.ProfilePicture = P.Id
WHERE S.UserCode = @UserCode";


                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblName.Text = reader["Name"].ToString();
                    txtEditName.Text = reader["Name"].ToString();
                    lblUsername.Text = reader["Username"].ToString();
                    imgProfilePicture.ImageUrl = reader["ProfilePicture"].ToString();
                    lblDiamonds.Text = reader["Diamond"].ToString();
                    lblExp.Text = reader["ExpPoints"].ToString();
                    lblStreak.Text = reader["CurrentStreak"].ToString();
                    lblLastLearned.Text = reader["LastLearnedCode"].ToString();
                    CurrentProfilePicture = reader["ProfilePicture"].ToString();
                    hfEditProfilePic.Value = CurrentProfilePicture;
                    txtEditUsername.Text = reader["Username"].ToString();
                    txtEditEmail.Text = reader["Email"].ToString();
                    txtEditParentsEmail.Text = reader["ParentsEmail"].ToString();


                    LoadProfilePictures();
                }
            }
        }

        private void LoadProfilePictures()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = "SELECT Id, ProfilePicture FROM PROFILE_PICTURES_T WHERE DeleteInd IS NULL\r\n";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptEditProfilePictures.DataSource = dt;
            rptEditProfilePictures.DataBind();
        }

        protected void btnEditProfile_Click(object sender, EventArgs e)
        {
            txtEditName.Text = lblName.Text;
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", @"
                setTimeout(function () {
                    var modalEl = document.getElementById('editProfileModal');
                    var existingModal = bootstrap.Modal.getInstance(modalEl);

                    if (!existingModal) {
                        existingModal = new bootstrap.Modal(modalEl);
                    }

                    if (!modalEl.classList.contains('show')) {
                        existingModal.show();
                    }
                }, 100);
            ", true);
        }

        protected void SelectProfilePicture(object sender, CommandEventArgs e)
        {
            hfEditProfilePic.Value = e.CommandArgument.ToString();
            LoadProfilePictures(); // Optional — only if needed
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", @"
                setTimeout(function () {
                    var modalEl = document.getElementById('editProfileModal');
                    var modal = bootstrap.Modal.getInstance(modalEl) || new bootstrap.Modal(modalEl);
                    document.querySelectorAll('.modal-backdrop').forEach(b => b.remove()); // Clean old ones
                    modal.show();
                }, 100); // Delay allows DOM updates to settle
            ", true);

        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            string userCode = Session["UserCode"].ToString();
            string newName = txtEditName.Text.Trim();
            string newUsername = txtEditUsername.Text.Trim();
            string newEmail = txtEditEmail.Text.Trim();
            string newParentsEmail = txtEditParentsEmail.Text.Trim();
            string selectedPic = hfEditProfilePic.Value;

            // --- Validate Required Fields ---
            if (string.IsNullOrEmpty(newName) || string.IsNullOrEmpty(newUsername) ||
                string.IsNullOrEmpty(newEmail) || string.IsNullOrEmpty(newParentsEmail))
            {
                ShowSweetAlert("Missing Fields", "Please complete all fields before saving.", "warning");
                LoadUserProfile(userCode);
                return;
            }

            // --- Validate Email Format ---
            if (!IsValidEmail(newEmail) || !IsValidEmail(newParentsEmail))
            {
                ShowSweetAlert("Invalid Email", "Please enter valid email addresses.", "error");
                LoadUserProfile(userCode);
                return;
            }

            // --- Validate Profile Picture Selection ---
            if (string.IsNullOrEmpty(selectedPic))
            {
                ShowSweetAlert("Profile Picture", "Please select a profile picture.", "info");
                LoadUserProfile(userCode);
                return;
            }

            // --- Validate Username/Email Uniqueness ---
            if (!IsUsernameUnique(newUsername, userCode))
            {
                ShowSweetAlert("Username Taken", "The username is already in use. Try another.", "error");
                LoadUserProfile(userCode);
                return;
            }

            if (!IsEmailUnique(newEmail, userCode))
            {
                ShowSweetAlert("Email Taken", "The email is already in use by another account.", "error");
                LoadUserProfile(userCode);
                return;
            }

            int profilePicId = GetProfilePictureId(selectedPic);

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string update = @"
            UPDATE STUDENTS_T
            SET Name = @Name,
                Username = @Username,
                Email = @Email,
                ParentsEmail = @ParentsEmail,
                ProfilePicture = @Pic,
                UpdatedDt = GETDATE()
            WHERE UserCode = @UserCode";

                SqlCommand cmd = new SqlCommand(update, conn);
                cmd.Parameters.AddWithValue("@Name", newName);
                cmd.Parameters.AddWithValue("@Username", newUsername);
                cmd.Parameters.AddWithValue("@Email", newEmail);
                cmd.Parameters.AddWithValue("@ParentsEmail", newParentsEmail);
                cmd.Parameters.AddWithValue("@Pic", profilePicId);
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                conn.Open();
                cmd.ExecuteNonQuery();

                int userId = GetUserIdFromStudent(userCode);

                string updateUser = @"
            UPDATE USERS_T
            SET Email = @Email,
                UpdatedDt = GETDATE()
            WHERE Id = @UserId";

                SqlCommand userCmd = new SqlCommand(updateUser, conn);
                userCmd.Parameters.AddWithValue("@Email", newEmail);
                userCmd.Parameters.AddWithValue("@UserId", userId);
                userCmd.ExecuteNonQuery();

                ScriptManager.RegisterStartupScript(UpdatePanelEditProfile, UpdatePanelEditProfile.GetType(), "profileUpdated", @"
            Swal.fire({
                icon: 'success',
                title: 'Profile Edited',
                text: 'Your profile has been updated!'
            }).then(function () {
                window.location.href = 'StudentProfile.aspx';
            });
        ", true);
            }

            ((StudentDashboard)Master).RefreshStudentDetails();
            LoadUserProfile(userCode);
        }


        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsUsernameUnique(string username, string currentUserCode)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM STUDENTS_T WHERE Username = @Username AND UserCode != @UserCode AND DeleteInd IS NULL";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@UserCode", currentUserCode);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count == 0;
            }
        }

        private bool IsEmailUnique(string email, string currentUserCode)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string query = @"
            SELECT COUNT(*)
            FROM USERS_T u
            WHERE u.Email = @Email
              AND u.Id != (
                    SELECT UserId 
                    FROM STUDENTS_T 
                    WHERE UserCode = @UserCode
              )
              AND u.DeleteInd IS NULL";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@UserCode", currentUserCode);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count == 0;
            }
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


        private void LoadQuizProgress(string usercode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = @"SELECT TopicCode, SetCode, HighestScore, Completed 
                     FROM STUDENT_QUIZ_PROGRESS_T 
                     WHERE UserCode = @UserCode 
                     AND SetCode != 'LEAGUE'";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserCode", usercode);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Add a computed ScorePercentage column
                    dt.Columns.Add("ScorePercentage", typeof(int));
                    foreach (DataRow row in dt.Rows)
                    {
                        int score = Convert.ToInt32(row["HighestScore"]);
                        row["ScorePercentage"] = (int)((score / 10.0) * 100); // Scale to 100%
                    }

                    rptQuizProgress.DataSource = dt;
                    rptQuizProgress.DataBind();
                }
            }
        }

        private void LoadAchievementsSummary(string usercode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = @"
        SELECT 
            (SELECT COUNT(*) FROM ACHIEVEMENTS_T) AS Total,
            (SELECT COUNT(*) 
             FROM STUDENT_ACHIEVEMENTS_T 
             WHERE UserCode = @UserCode
               AND RewardClaimed = 1) AS Claimed";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserCode", usercode);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                    int claimed = reader["Claimed"] != DBNull.Value ? Convert.ToInt32(reader["Claimed"]) : 0;
                    lblAchievementsSummary.Text = $"Achievements claimed: {claimed} / {total}";
                }
            }
        }

        private int GetUserIdFromStudent(string userCode)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string query = "SELECT UserId FROM STUDENTS_T WHERE UserCode = @UserCode";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        protected void btnConfirmPasswordChange_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string userCode = Session["UserCode"].ToString();

            if (newPassword != confirmPassword)
            {
                lblPasswordChangeMessage.Text = "New passwords do not match.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                conn.Open();
                string getPwdQuery = "SELECT Password FROM STUDENTS_T WHERE UserCode = @UserCode";
                SqlCommand getPwdCmd = new SqlCommand(getPwdQuery, conn);
                getPwdCmd.Parameters.AddWithValue("@UserCode", userCode);
                string storedHash = getPwdCmd.ExecuteScalar()?.ToString();

                if (storedHash == null || !SecurityHelper.VerifyPassword(currentPassword, storedHash))
                {
                    string errorScript = @"
                        Swal.fire({
                            icon: 'error',
                            title: 'Wrong Password',
                            text: 'Incorrect current password!'
                        }).then(function () {
                            window.location.href = 'StudentProfile.aspx';
                        });";

                    ScriptManager.RegisterStartupScript(UpdatePanelEditPassword, UpdatePanelEditPassword.GetType(), "wrongPassword", errorScript, true); return;
                }

                int userId = GetUserIdFromStudent(userCode);

                string newHashed = SecurityHelper.HashPassword(newPassword);
                string updatePwdQuery = "UPDATE STUDENTS_T SET Password = @Password WHERE UserCode = @UserCode";

                string updateUser = @"
    UPDATE USERS_T
    SET Password = @Password,
        UpdatedDt = GETDATE()
    WHERE Id = @UserId";

                SqlCommand userCmd = new SqlCommand(updateUser, conn);
                userCmd.Parameters.AddWithValue("@Password", newHashed);
                userCmd.Parameters.AddWithValue("@UserId", userId);
                userCmd.ExecuteNonQuery();

                SqlCommand updateCmd = new SqlCommand(updatePwdQuery, conn);
                updateCmd.Parameters.AddWithValue("@Password", newHashed);
                updateCmd.Parameters.AddWithValue("@UserCode", userCode);
                updateCmd.ExecuteNonQuery();


                string successScript = @"
                        Swal.fire({
                            icon: 'success',
                            title: 'Password Updated',
                            text: 'Password changed successfully!'
                        }).then(function () {
                            window.location.href = 'StudentProfile.aspx';
                        });";

                ScriptManager.RegisterStartupScript(UpdatePanelEditPassword, UpdatePanelEditPassword.GetType(), "passwordUpdated", successScript, true);
            }
        }

        private void ShowSweetAlert(string title, string message, string icon)
        {
            string script = $@"
        Swal.fire({{
            icon: '{icon}',
            title: '{title}',
            text: '{message}'
        }});
    ";

            ScriptManager.RegisterStartupScript(UpdatePanelEditProfile, UpdatePanelEditProfile.GetType(), Guid.NewGuid().ToString(), script, true);
        }


    }
}