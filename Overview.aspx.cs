using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Overview : Page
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
            if (Session["Email"] == null)
            {
                Response.Redirect("Logout.aspx");
                return;
            }

            string email = Session["Email"].ToString();
            if (Session["SelectedStudentUserName"] == null)
            {
                SelectFirstStudentAsDefault(email);
            }

            if (!IsPostBack)
            {
                LoadStudentSummary();
                LoadQuizProgress();
                LoadAchievementsSummary();
            }
        }

        private void SelectFirstStudentAsDefault(string email)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT TOP 1 Username FROM STUDENTS_T WHERE ParentsEmail = @Email AND DeleteInd IS NULL ORDER BY CreatedDt ASC";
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

        private void LoadStudentSummary()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT Name, Username, 
                        (SELECT ProfilePicture FROM PROFILE_PICTURES_T WHERE Id = s.ProfilePicture) AS ProfilePicture,
                        ExpPoints, Diamond, CurrentStreak, LongestStreak, UpdatedDt 
                 FROM STUDENTS_T s 
                 WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblStudentName.Text = reader["Name"].ToString();
                        lblUsername.Text = reader["Username"].ToString();
                        txtEditName.Text = reader["Name"].ToString();
                        imgProfile.ImageUrl = reader["ProfilePicture"].ToString();
                        lblXP.Text = reader["ExpPoints"].ToString();
                        lblDiamonds.Text = reader["Diamond"].ToString();
                        lblCurrentStreak.Text = reader["CurrentStreak"].ToString();
                        lblLongestStreak.Text = reader["LongestStreak"].ToString();
                        lblLastActive.Text = Convert.ToDateTime(reader["UpdatedDt"]).ToString("dd MMM yyyy");
                        CurrentProfilePicture = reader["ProfilePicture"].ToString();
                        hfEditProfilePic.Value = CurrentProfilePicture;

                        LoadProfilePictures();

                    }
                }
            }
        }

        private void LoadProfilePictures()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = "SELECT ProfilePicture FROM PROFILE_PICTURES_T WHERE  (DeleteInd IS NULL OR DeleteInd <> 'X')";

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

        private void LoadQuizProgress()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = @"SELECT TopicCode, SetCode, HighestScore, Completed 
                     FROM STUDENT_QUIZ_PROGRESS_T 
                     WHERE UserCode = (SELECT UserCode FROM STUDENTS_T WHERE Username = @Username) 
                     AND SetCode != 'LEAGUE'";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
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

                    // Show/hide based on data availability
                    pnlQuizProgress.Visible = dt.Rows.Count > 0;
                    lblNoQuizProgress.Visible = dt.Rows.Count == 0;

                }
            }
        }

        private void LoadAchievementsSummary()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = @"
        SELECT 
            (SELECT COUNT(*) FROM ACHIEVEMENTS_T) AS Total,
            (SELECT COUNT(*) 
             FROM STUDENT_ACHIEVEMENTS_T 
             WHERE UserCode = (SELECT UserCode FROM STUDENTS_T WHERE Username = @Username) 
               AND RewardClaimed = 1) AS Claimed";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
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
            string username = Session["SelectedStudentUserName"].ToString();
            string newName = txtEditName.Text;
            int profilePicId = GetProfilePictureId(hfEditProfilePic.Value);

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string update = @"UPDATE STUDENTS_T 
                  SET Name = @Name, 
                      ProfilePicture = @Pic,
                      UpdatedDt = GETDATE()
                  WHERE Username = @Username";

                SqlCommand cmd = new SqlCommand(update, conn);
                cmd.Parameters.AddWithValue("@Name", newName);
                cmd.Parameters.AddWithValue("@Pic", profilePicId);
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                cmd.ExecuteNonQuery();

                // Show success alert
                string successScript = @"
                        Swal.fire({
                            icon: 'success',
                            title: 'Profile Edited',
                            text: 'Your profile has been updated!'
                        }).then(function () {
                            window.location.href = 'Overview.aspx';
                        });";

                ScriptManager.RegisterStartupScript(UpdatePanelEditProfile, UpdatePanelEditProfile.GetType(), "accountCreated", successScript, true);
            }

            LoadStudentSummary();
            lblMessage.Text = "✅ Profile updated!";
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

        protected void btnDeleteProfile_Click(object sender, EventArgs e)
        {
            string username = Session["SelectedStudentUserName"].ToString();

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString))
            {
                string update = @"UPDATE STUDENTS_T 
                          SET DeleteInd = 'X'
                          WHERE Username = @Username";

                SqlCommand cmd = new SqlCommand(update, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                cmd.ExecuteNonQuery();

                // Show success alert after soft delete
                string successScript = @"
            Swal.fire({
                icon: 'success',
                title: 'Profile Deleted',
                text: 'The student profile has been deleted.'
            }).then(function () {
                window.location.href = 'Overview.aspx';
            });";

                ScriptManager.RegisterStartupScript(this, this.GetType(), "deleteSuccess", successScript, true);
            }

            string email = Session["Email"].ToString();
            SelectFirstStudentAsDefault(email);
            LoadStudentSummary();
            LoadQuizProgress();
            LoadAchievementsSummary();
        }

    }
}
