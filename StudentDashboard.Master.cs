using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlTypes;

namespace MathAppPrototype01
{
    public partial class StudentDashboard : System.Web.UI.MasterPage
    {
        protected string apiKey;

        protected void Page_Load(object sender, EventArgs e)
        {
            apiKey = ConfigurationManager.AppSettings["Sekolah"];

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

            string currentPage = Page.AppRelativeVirtualPath;
            if (currentPage.EndsWith("Flashcards.aspx", StringComparison.OrdinalIgnoreCase))
            {
                rightsidebar.Visible = false;
                leftsidebar.Visible = false;
                maincontent.Attributes["class"] = "vh-100 w-100 d-flex justify-content-center align-items-center";

            }

            if (!IsPostBack)
            {
                string userCode = Session["UserCode"].ToString();
                LoadStudentData(userCode);
                LoadStreakDetails(userCode);
                EnsureDailyMissionsGenerated(userCode);
                LoadDailyMissions(userCode);
                UpdateAchievementProgress(userCode, "A0001", 1);

                DateTime? boostStartTime = Session[$"BoostStartTime_{userCode}"] as DateTime?;
                int boostDurationMinutes = Convert.ToInt32(Session[$"BoostDurationMinutes_{userCode}"] ?? 0);

                if (!boostStartTime.HasValue || boostDurationMinutes == 0)
                {
                    var boostInfo = GetActiveBoostFromDB(userCode);
                    if (boostInfo != null)
                    {
                        boostStartTime = boostInfo.StartTime;
                        boostDurationMinutes = boostInfo.DurationMinutes;

                        Session[$"BoostStartTime_{userCode}"] = boostStartTime;
                        Session[$"BoostDurationMinutes_{userCode}"] = boostDurationMinutes;
                    }
                }

                if (boostStartTime.HasValue && boostDurationMinutes > 0)
                {
                    DateTime endTime = boostStartTime.Value.AddMinutes(boostDurationMinutes);
                    TimeSpan remaining = endTime - DateTime.Now;

                    if (remaining.TotalSeconds > 0)
                    {
                        hiddenBoostEndTime.Value = endTime.ToString("o");
                        boostTimerWrapper.Visible = true;
                    }
                    else
                    {
                        boostTimerWrapper.Visible = false;
                        Session[$"BoostStartTime_{userCode}"] = null;
                        Session[$"BoostDurationMinutes_{userCode}"] = null;
                    }
                }
                else
                {
                    boostTimerWrapper.Visible = false;
                }

            }
            HighlightActiveLink(currentPage);
        }

        private void LoadStudentData(string userCode)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = @"
        SELECT S.Username, P.ProfilePicture, S.Diamond, S.ExpPoints, S.CurrentStreak
        FROM STUDENTS_T S
        INNER JOIN PROFILE_PICTURES_T P ON S.ProfilePicture = P.Id
        WHERE S.UserCode = @UserCode AND S.DeleteInd IS NULL";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserCode", userCode);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string profilePicUrl = reader["ProfilePicture"] != DBNull.Value
                            ? reader["ProfilePicture"].ToString()
                            : "/Graphics/Profile_Picture/Profile8.png"; // fallback default
                        string diamonds = reader["Diamond"]?.ToString() ?? "0";
                        string exp = reader["ExpPoints"]?.ToString() ?? "0";
                        string streaks = reader["CurrentStreak"]?.ToString() ?? "0";

                        imgProfile.ImageUrl = profilePicUrl;
                        lblDiamonds.Text = diamonds;
                        lblEXP.Text = exp;
                        lblStreaks.Text = streaks;
                    }
                }
            }
        }

        private void LoadStreakDetails(string userCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand logCmd = new SqlCommand(@"
            SELECT StreakDate, GotStreak 
            FROM STUDENT_STREAK_LOG_T 
            WHERE UserCode = @UserCode 
            ORDER BY StreakDate DESC", conn);
                logCmd.Parameters.AddWithValue("@UserCode", userCode);

                List<(DateTime Date, bool GotStreak)> logs = new List<(DateTime, bool)>();
                using (SqlDataReader reader = logCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        logs.Add((
                            Convert.ToDateTime(reader["StreakDate"]).Date,
                            Convert.ToBoolean(reader["GotStreak"])
                        ));
                    }
                }

                // ✅ Calculate current and longest streaks (same logic)
                int currentStreak = 0;
                DateTime today = DateTime.Today;
                DateTime cursor = today;

                bool hasToday = logs.Any(l => l.Date == today && l.GotStreak);
                if (!hasToday)
                    cursor = today.AddDays(-1);

                foreach (var log in logs.Where(l => l.GotStreak).OrderByDescending(l => l.Date))
                {
                    if (log.Date == cursor)
                    {
                        currentStreak++;
                        cursor = cursor.AddDays(-1);
                    }
                    else if (log.Date < cursor)
                    {
                        break;
                    }
                }

                int longestStreak = 0;
                int tempStreak = 0;
                DateTime? lastDate = null;

                foreach (var log in logs.OrderBy(l => l.Date))
                {
                    if (log.GotStreak)
                    {
                        if (lastDate == null || log.Date == lastDate.Value.AddDays(1))
                        {
                            tempStreak++;
                        }
                        else
                        {
                            tempStreak = 1;
                        }
                        longestStreak = Math.Max(longestStreak, tempStreak);
                        lastDate = log.Date;
                    }
                    else
                    {
                        tempStreak = 0;
                        lastDate = null;
                    }
                }

                SqlCommand updateCmd = new SqlCommand(@"
            UPDATE STUDENTS_T
            SET CurrentStreak = @CurrentStreak,
                LastStreak = @LastStreak,
                LongestStreak = CASE WHEN @CurrentStreak > LongestStreak THEN @CurrentStreak ELSE LongestStreak END
            WHERE UserCode = @UserCode", conn);

                updateCmd.Parameters.AddWithValue("@CurrentStreak", currentStreak);
                var streakLog = logs.FirstOrDefault(l => l.GotStreak);
                DateTime lastStreakDate = (streakLog != default) ? streakLog.Date : (DateTime)SqlDateTime.MinValue.Value;
                updateCmd.Parameters.AddWithValue("@LastStreak", lastStreakDate);
                updateCmd.Parameters.AddWithValue("@UserCode", userCode);
                updateCmd.ExecuteNonQuery();

                // ✅ Update UI
                lblCurrentStreak.Text = $"{currentStreak}";
                lblLongestStreak.Text = $"{longestStreak} days";

                Dictionary<DateTime, bool> streakMap = logs
                    .Where(l => l.Date >= today.AddDays(-6))
                    .ToDictionary(l => l.Date, l => l.GotStreak);

                List<object> weeklyStreak = new List<object>();
                for (int i = 6; i >= 0; i--)
                {
                    DateTime day = today.AddDays(-i);
                    string dayName = day.ToString("ddd");
                    bool done = streakMap.ContainsKey(day) && streakMap[day];
                    weeklyStreak.Add(new { Day = dayName, Done = done });
                }

                rptWeeklyStreak.DataSource = weeklyStreak;
                rptWeeklyStreak.DataBind();
            }
        }

        void EnsureDailyMissionsGenerated(string userCode)
        {
            DateTime today = DateTime.Today;
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if already generated today
                SqlCommand checkCmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM STUDENT_DAILY_MISSIONS_T 
            WHERE UserCode = @UserCode AND Date = @Today", conn);
                checkCmd.Parameters.AddWithValue("@UserCode", userCode);
                checkCmd.Parameters.AddWithValue("@Today", today);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0) return; // Already generated

                // Randomly pick 3 missions
                SqlCommand getMissions = new SqlCommand(@"
            SELECT TOP 3 MissionId FROM DAILY_MISSIONS_T ORDER BY NEWID()", conn);
                SqlDataReader reader = getMissions.ExecuteReader();
                var missionIds = new List<int>();
                while (reader.Read())
                {
                    missionIds.Add((int)reader["MissionId"]);
                }
                reader.Close();

                // Assign to student
                foreach (int missionId in missionIds)
                {
                    SqlCommand insert = new SqlCommand(@"
                INSERT INTO STUDENT_DAILY_MISSIONS_T (UserCode, MissionId, Date)
                VALUES (@UserCode, @MissionId, @Today)", conn);
                    insert.Parameters.AddWithValue("@UserCode", userCode);
                    insert.Parameters.AddWithValue("@MissionId", missionId);
                    insert.Parameters.AddWithValue("@Today", today);
                    insert.ExecuteNonQuery();
                }
            }
        }

        private void LoadDailyMissions(string userCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            List<object> missions = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
    SELECT dm.Title, dm.Description, dm.Target, dm.RewardDiamonds, sdm.Progress
    FROM STUDENT_DAILY_MISSIONS_T sdm
    JOIN DAILY_MISSIONS_T dm ON sdm.MissionId = dm.MissionId
    WHERE sdm.UserCode = @UserCode AND sdm.Date = @Today", conn);

                cmd.Parameters.AddWithValue("@UserCode", userCode);
                cmd.Parameters.AddWithValue("@Today", DateTime.Today);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int progress = (int)reader["Progress"];
                    int target = (int)reader["Target"];

                    int percent = target == 0 ? 100 : Math.Min(100, (int)((progress * 100.0) / target));

                    missions.Add(new
                    {
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        ProgressPercent = percent,
                        RewardDiamonds = Convert.ToInt32(reader["RewardDiamonds"])
                    });

                }
                reader.Close();
            }

            rptDailyMissions.DataSource = missions;
            rptDailyMissions.DataBind();
        }

        public void RefreshStudentDetails()
        {
            string userCode = Session["UserCode"]?.ToString();
            if (string.IsNullOrEmpty(userCode)) return;

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT s.Name, s.Username, s.Diamond, s.ExpPoints, s.ProfilePicture, 
                   s.CurrentStreak, s.LastLearnedCode, p.ProfilePicture AS PictureUrl
            FROM STUDENTS_T s
            LEFT JOIN PROFILE_PICTURES_T p ON s.ProfilePicture = p.Id
            WHERE s.UserCode = @UserCode";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblDiamonds.Text = reader["Diamond"].ToString();
                    lblEXP.Text = reader["ExpPoints"].ToString();
                    lblStreaks.Text = reader["CurrentStreak"].ToString();
                    imgProfile.ImageUrl = reader["PictureUrl"].ToString();
                }
            }
        }

        public static void UpdateAchievementProgress(string userCode, string achievementCode, int progressToAdd)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if achievement already exists for the user
                string checkQuery = @"SELECT COUNT(*) FROM STUDENT_ACHIEVEMENTS_T 
                              WHERE UserCode = @UserCode AND AchievementCode = @AchievementCode";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserCode", userCode);
                checkCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    // Update progress
                    string updateQuery = @"UPDATE STUDENT_ACHIEVEMENTS_T
                                   SET CurrentProgress = CurrentProgress + @Add
                                   WHERE UserCode = @UserCode AND AchievementCode = @AchievementCode";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@Add", progressToAdd);
                    updateCmd.Parameters.AddWithValue("@UserCode", userCode);
                    updateCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    // Insert new record
                    string insertQuery = @"INSERT INTO STUDENT_ACHIEVEMENTS_T (UserCode, AchievementCode, CurrentProgress, RewardClaimed)
                                   VALUES (@UserCode, @AchievementCode, @Add, 0)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@UserCode", userCode);
                    insertCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);
                    insertCmd.Parameters.AddWithValue("@Add", progressToAdd);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        private void HighlightActiveLink(string currentPage)
        {
            // Reset all buttons to default first
            lnkLearn.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkRevision.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkLeague.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkAchievements.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkShop.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkInventory.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkProfile.Attributes["class"] = "d-flex btn align-items-center mb-3";

            // Apply active style
            if (currentPage.EndsWith("Learn.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkLearn.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("StudentProfile.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkProfile.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("Revision.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkRevision.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("League.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkLeague.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("Achievements.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkAchievements.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("Shop.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkShop.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("Inventory.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkInventory.Attributes["class"] += " active-sidebar";
            }
        }

        public class BoostInfo
        {
            public DateTime StartTime { get; set; }
            public int DurationMinutes { get; set; }
        }

        public BoostInfo GetActiveBoostFromDB(string userCode)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT TOP 1 ActivatedAt, ExpiresAt
            FROM STUDENT_ITEM_USAGE_T
            WHERE UserCode = @UserCode
              AND ItemId = @BoostItemId
              AND IsActive = 1
              AND GETDATE() < ExpiresAt
            ORDER BY ActivatedAt DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                cmd.Parameters.AddWithValue("@BoostItemId", 1); // change this if your Boost item ID is different

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    DateTime startTime = reader.GetDateTime(0);
                    DateTime endTime = reader.GetDateTime(1);
                    int duration = (int)(endTime - startTime).TotalMinutes;

                    return new BoostInfo
                    {
                        StartTime = startTime,
                        DurationMinutes = duration
                    };
                }
            }

            return null; // No active boost
        }

    }
}