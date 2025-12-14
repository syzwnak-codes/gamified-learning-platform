using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public class QuizQuestion
    {
        public string Code { get; set; }
        public string Question { get; set; }
        public string AnswerA { get; set; }
        public string AnswerB { get; set; }
        public string AnswerC { get; set; }
        public string AnswerD { get; set; }
        public string CorrectAnswer { get; set; }
        public int ExpPoints { get; set; }

        public string SelectedAnswer { get; set; } // ✅ Add this line
    }

    public partial class Quiz : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Force browser to not cache this page
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // Prevent access if session expired
            if (Session["UserCode"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string userCode = Session["UserCode"].ToString();
                string setCode = Session["SetCode"].ToString();
                if (!string.IsNullOrEmpty(setCode))
                {
                    //Session["SetCode"] = setCode;
                }
                else
                {
                    Response.Redirect("Learn.aspx");
                    return;
                }

                CheckHintAvailability();
                LoadQuizQuestions(setCode);
                Session["QuizIndex"] = 0;
                DisplayQuestion(0);
            }
        }

        private void LoadQuizQuestions(string setCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query;
            if (setCode == "LEAGUE")
            {
                // Fetch 10 random questions from all non-deleted entries
                query = @"
                SELECT TOP 10 Code, Question, AnswerA, AnswerB, AnswerC, AnswerD, CorrectAnswer, ExpPoints
                FROM QUIZZES_T
                WHERE DeleteInd IS NULL
                ORDER BY NEWID()";
            }
            else
            {
                // Fetch all questions from the given set
                query = @"
                SELECT Code, Question, AnswerA, AnswerB, AnswerC, AnswerD, CorrectAnswer, ExpPoints
                FROM QUIZZES_T
                WHERE SetCode = @SetCode AND DeleteInd IS NULL
                ORDER BY NEWID()";
            }

            List<QuizQuestion> questions = new List<QuizQuestion>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (setCode != "LEAGUE")
                {
                    cmd.Parameters.AddWithValue("@SetCode", setCode);
                }

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    questions.Add(new QuizQuestion
                    {
                        Code = reader["Code"].ToString(),
                        Question = reader["Question"].ToString(),
                        AnswerA = reader["AnswerA"].ToString(),
                        AnswerB = reader["AnswerB"].ToString(),
                        AnswerC = reader["AnswerC"].ToString(),
                        AnswerD = reader["AnswerD"].ToString(),
                        CorrectAnswer = reader["CorrectAnswer"].ToString(),
                        ExpPoints = reader["ExpPoints"] != DBNull.Value ? Convert.ToInt32(reader["ExpPoints"]) : 1
                    });
                }
            }

            Session["QuizQuestions"] = questions;
        }

        private void DisplayQuestion(int index)
        {
            var questions = Session["QuizQuestions"] as List<QuizQuestion>;
            if (questions == null || index >= questions.Count)
            {
                SaveQuizResults();
                Response.Redirect("QuizResult.aspx");
                return;
            }

            var q = questions[index];

            lblQuestion.Text = q.Question;
            btnAnswer1.Text = "A. " + q.AnswerA;
            btnAnswer2.Text = "B. " + q.AnswerB;
            btnAnswer3.Text = "C. " + q.AnswerC;
            btnAnswer4.Text = "D. " + q.AnswerD;

            btnAnswer1.CommandArgument = "A";
            btnAnswer2.CommandArgument = "B";
            btnAnswer3.CommandArgument = "C";
            btnAnswer4.CommandArgument = "D";

            hfSelectedAnswer.Value = "";

            // Always reset all buttons to visible first
            btnAnswer1.Visible = true;
            btnAnswer2.Visible = true;
            btnAnswer3.Visible = true;
            btnAnswer4.Visible = true;

            // Apply per-question hint hiding if any
            if (ViewState["HiddenHints"] is Dictionary<int, List<string>> hiddenHints &&
                hiddenHints.ContainsKey(index))
            {
                foreach (string opt in hiddenHints[index])
                {
                    switch (opt)
                    {
                        case "A": btnAnswer1.Visible = false; break;
                        case "B": btnAnswer2.Visible = false; break;
                        case "C": btnAnswer3.Visible = false; break;
                        case "D": btnAnswer4.Visible = false; break;
                    }
                }
            }

            // Reset UI
            imgFeedback.Src = "";
            lblFeedback.Text = "";
            btnCheck.Visible = true;
            btnContinue.Visible = false;

            UpdateProgressBar(index + 1, questions.Count);
            Page.DataBind();
        }

        protected string GetAnswerButtonClass(string option)
        {
            string baseClass = "btn ";
            string selected = hfSelectedAnswer.Value;
            bool isDisabled = ViewState["IsChecked"] != null && (bool)ViewState["IsChecked"];

            if (selected == option)
            {
                baseClass += "custom-button-selected "; // highlight selected
            }
            else
            {
                baseClass += "custom-button ";
            }

            if (isDisabled)
            {
                baseClass += "disabled";
            }

            return baseClass;
        }


        protected string SelectedAnswer;

        protected void Answer_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            hfSelectedAnswer.Value = btn.CommandArgument;
            ViewState["IsChecked"] = false;
            Page.DataBind(); // refresh button styles
        }


        protected void btnCheck_Click(object sender, EventArgs e)
        {
            var questions = Session["QuizQuestions"] as List<QuizQuestion>;
            int index = (int)Session["QuizIndex"];

            if (questions == null || index >= questions.Count)
                return;

            string selected = hfSelectedAnswer.Value;
            var currentQuestion = questions[index];
            currentQuestion.SelectedAnswer = selected;

            if (selected == currentQuestion.CorrectAnswer)
            {
                imgFeedback.Src = "~/Graphics/Icons/CorrectFull.png";
                lblFeedback.Text = "<span class='text-success'>Correct!</span>";
            }
            else
            {
                imgFeedback.Src = "~/Graphics/Icons/WrongFull.png";
                lblFeedback.Text = "<span class='text-danger'>Wrong. Correct answer: " + currentQuestion.CorrectAnswer + "</span>";
            }

            ViewState["IsChecked"] = true; // ✅ mark as checked
            btnCheck.Visible = false;
            btnContinue.Visible = true;

            Page.DataBind(); // ✅ re-bind UI to apply disabled styles
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            ViewState["IsChecked"] = false; // ❗ Reset checked state

            int index = (int)Session["QuizIndex"];
            index++;
            Session["QuizIndex"] = index;

            CheckHintAvailability();
            DisplayQuestion(index);
        }


        private void UpdateProgressBar(int current, int total)
        {
            progressBar.Text = $"<div class='progress'><div class='progress-bar bg-success' role='progressbar' style='width:{(100 * current / total)}%'>{current}/{total}</div></div>";
        }

        private void SaveQuizResults()
        {
            var questions = Session["QuizQuestions"] as List<QuizQuestion>;
            string userCode = Session["UserCode"].ToString();
            string topicCode = Session["LearnTopicCode"].ToString();
            string setCode = Session["SetCode"].ToString();
            bool hasExpBoost = IsExpBoostActive(userCode);

            int correct = 0;
            int totalPoints = 0;
            List<string> wrongQuestions = new List<string>();

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                foreach (var q in questions)
                {
                    string selected = q.SelectedAnswer; // You must already be storing this in the object
                    bool isCorrect = selected == q.CorrectAnswer;
                    int earned = isCorrect ? q.ExpPoints : 0;

                    if (isCorrect && hasExpBoost)
                    {
                        earned *= 2;
                        correct++;
                        totalPoints += earned;
                        UpdateAchievementProgress(userCode, "A0005", 1);
                    }
                    else if (isCorrect && !hasExpBoost)
                    {
                        correct++;
                        totalPoints += earned;
                        UpdateAchievementProgress(userCode, "A0005", 1);
                    }
                    else
                    {
                        wrongQuestions.Add(q.Question); // or q.Code
                    }

                    // INSERT the result into DB
                    SqlCommand cmd = new SqlCommand(@"
                INSERT INTO STUDENT_QUIZ_ANSWERS_T 
                (UserCode, QuizCode, SelectedAnswer, CorrectAnswer, IsCorrect, PointsEarned)
                VALUES 
                (@StudentId, @QuizCode, @Selected, @Correct, @IsCorrect, @Points)", conn);

                    cmd.Parameters.AddWithValue("@StudentId", userCode);
                    cmd.Parameters.AddWithValue("@QuizCode", q.Code);
                    cmd.Parameters.AddWithValue("@Selected", selected ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Correct", q.CorrectAnswer);
                    cmd.Parameters.AddWithValue("@IsCorrect", isCorrect);
                    cmd.Parameters.AddWithValue("@Points", earned);

                    cmd.ExecuteNonQuery();

                }

                conn.Close();
            }

            // Store in session for result display
            Session["QuizResultCorrect"] = correct;
            Session["QuizResultTotal"] = questions.Count;
            Session["QuizResultPoints"] = totalPoints;
            Session["QuizResultWrongQs"] = wrongQuestions;
            Session["QuizResultQuestions"] = questions;


            bool gotPerfect = correct == questions.Count;


            UpdateDailyMissionProgress(userCode, correct, questions.Count, totalPoints, gotPerfect);
            UpdateExpPoint(userCode, totalPoints);
            UpdateAchievementProgress(userCode, "A0002", 1);
            MarkSetAsCompleted(userCode, topicCode, setCode, correct, questions.Count);

            LogStreakIfNotExists(userCode);

            int currentStreak = GetCurrentStreak(userCode);
            if (currentStreak > 0)
            {
                // Add progress or just set once if >= 7
                UpdateAchievementProgress(userCode, "A0004", 1);
            }

            if (setCode == "LEAGUE")
            {
                SaveToWeeklyLeaderboard(userCode, totalPoints);
            }


        }

        private void LogStreakIfNotExists(string userCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM STUDENT_STREAK_LOG_T 
            WHERE UserCode = @UserCode AND StreakDate = CAST(GETDATE() AS DATE)", conn);
                checkCmd.Parameters.AddWithValue("@UserCode", userCode);

                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    SqlCommand insertCmd = new SqlCommand(@"
                INSERT INTO STUDENT_STREAK_LOG_T (UserCode, StreakDate, GotStreak)
                VALUES (@UserCode, CAST(GETDATE() AS DATE), 1)", conn);
                    insertCmd.Parameters.AddWithValue("@UserCode", userCode);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        private void UpdateDailyMissionProgress(string studentId, int correct, int total, int pointsEarned, bool gotPerfect)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Get today’s active missions
                SqlCommand getMissions = new SqlCommand(@"
            SELECT sdm.Id, dm.Type, dm.Target, sdm.Progress, sdm.Completed
            FROM STUDENT_DAILY_MISSIONS_T sdm
            JOIN DAILY_MISSIONS_T dm ON sdm.MissionId = dm.MissionId
            WHERE sdm.UserCode = @StudentId AND sdm.Date = @Today", conn);
                getMissions.Parameters.AddWithValue("@StudentId", studentId);
                getMissions.Parameters.AddWithValue("@Today", DateTime.Today);

                var reader = getMissions.ExecuteReader();
                var missions = new List<(int Id, string Type, int Target, int Progress, bool Completed)>();
                while (reader.Read())
                {
                    missions.Add((
                        (int)reader["Id"],
                        reader["Type"].ToString(),
                        (int)reader["Target"],
                        (int)reader["Progress"],
                        (bool)reader["Completed"]
                    ));
                }
                reader.Close();

                foreach (var mission in missions)
                {
                    if (mission.Completed) continue;

                    int increment = 0;
                    switch (mission.Type)
                    {
                        case "EXP": increment = pointsEarned; break;
                        case "QuizzesPlayed": increment = 1; break;
                        case "PerfectScore": increment = gotPerfect ? 1 : 0; break;
                    }

                    int newProgress = mission.Progress + increment;
                    bool completed = newProgress >= mission.Target;

                    SqlCommand update = new SqlCommand(@"
                UPDATE STUDENT_DAILY_MISSIONS_T
                SET Progress = @Progress, Completed = @Completed
                WHERE Id = @Id", conn);
                    update.Parameters.AddWithValue("@Progress", newProgress);
                    update.Parameters.AddWithValue("@Completed", completed);
                    update.Parameters.AddWithValue("@Id", mission.Id);
                    update.ExecuteNonQuery();

                    // Add diamonds if completed for first time
                    if (completed)
                    {
                        SqlCommand reward = new SqlCommand(@"
                    UPDATE STUDENTS_T
                    SET Diamond = Diamond + (
                        SELECT RewardDiamonds FROM DAILY_MISSIONS_T WHERE MissionId = (
                            SELECT MissionId FROM STUDENT_DAILY_MISSIONS_T WHERE Id = @Id
                        )
                    )
                    WHERE UserCode = @StudentId", conn);
                        reward.Parameters.AddWithValue("@Id", mission.Id);
                        reward.Parameters.AddWithValue("@StudentId", studentId);
                        reward.ExecuteNonQuery();
                    }
                }
            }
        }

        private void UpdateExpPoint(string userCode, int expPoint)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand update = new SqlCommand(@"
                UPDATE STUDENTS_T
                SET ExpPoints = ExpPoints + @expPoint
                WHERE UserCode = @userCode", conn);
                update.Parameters.AddWithValue("@expPoint", expPoint);
                update.Parameters.AddWithValue("@userCode", userCode);
                update.ExecuteNonQuery();

            }
        }

        public static void UpdateAchievementProgress(string userCode, string achievementCode, int progressToAdd)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Step 1: Check if record exists
                string checkQuery = @"SELECT COUNT(*) FROM STUDENT_ACHIEVEMENTS_T WHERE UserCode = @UserCode AND AchievementCode = @AchievementCode";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserCode", userCode);
                checkCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    // Step 2a: Update existing
                    string updateQuery = @"
                UPDATE STUDENT_ACHIEVEMENTS_T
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
                    // Step 2b: Insert new
                    string insertQuery = @"
                INSERT INTO STUDENT_ACHIEVEMENTS_T (UserCode, AchievementCode, CurrentProgress, RewardClaimed)
                VALUES (@UserCode, @AchievementCode, @Add, 0)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@UserCode", userCode);
                    insertCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);
                    insertCmd.Parameters.AddWithValue("@Add", progressToAdd);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        private int GetCurrentStreak(string userCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
            SELECT StreakDate
            FROM STUDENT_STREAK_LOG_T
            WHERE UserCode = @UserCode
            ORDER BY StreakDate DESC", conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                SqlDataReader reader = cmd.ExecuteReader();

                List<DateTime> dates = new List<DateTime>();
                while (reader.Read())
                {
                    dates.Add(((DateTime)reader["StreakDate"]).Date);
                }

                int streak = 0;
                DateTime current = DateTime.Today;

                foreach (var date in dates)
                {
                    if (date == current)
                    {
                        streak++;
                        current = current.AddDays(-1);
                    }
                    else if (date == current.AddDays(-1)) // Allow one-day delay
                    {
                        // skip, let current move back 2 days
                        current = current.AddDays(-1);
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }

                return streak;
            }
        }

        private void MarkSetAsCompleted(string userCode, string topicCode, string setCode, int newScore, int totalQuestion)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
            MERGE STUDENT_QUIZ_PROGRESS_T AS target
            USING (SELECT @UserCode AS UserCode, @TopicCode AS TopicCode, @SetCode AS SetCode) AS source
            ON (target.UserCode = source.UserCode AND target.TopicCode = source.TopicCode AND target.SetCode = source.SetCode)
            WHEN MATCHED THEN 
                UPDATE SET 
                    Completed = 1,
                    CompletedDt = GETDATE(),
                    HighestScore = CASE 
                        WHEN @NewScore > ISNULL(target.HighestScore, 0) THEN @NewScore
                        ELSE target.HighestScore
                    END
            WHEN NOT MATCHED THEN
                INSERT (UserCode, TopicCode, SetCode, Completed, CompletedDt, HighestScore)
                VALUES (@UserCode, @TopicCode, @SetCode, 1, GETDATE(), @NewScore);";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                cmd.Parameters.AddWithValue("@TopicCode", topicCode);
                cmd.Parameters.AddWithValue("@SetCode", setCode);
                cmd.Parameters.AddWithValue("@NewScore", newScore);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void SaveToWeeklyLeaderboard(string userCode, int expPoints)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            DateTime today = DateTime.Today;
            // Assuming weeks start on Monday
            DateTime weekStart = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
            if (today.DayOfWeek == DayOfWeek.Sunday)
                weekStart = today.AddDays(-6); // Sunday is end of week, go back to previous Monday

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // First, check if user already has an entry for this week
                SqlCommand checkCmd = new SqlCommand(@"
            SELECT Id, ExpPoints 
            FROM WEEKLY_LEADERBOARD_T
            WHERE WeekStartDate = @WeekStart AND UserCode = @UserCode", conn);
                checkCmd.Parameters.AddWithValue("@WeekStart", weekStart);
                checkCmd.Parameters.AddWithValue("@UserCode", userCode);

                SqlDataReader reader = checkCmd.ExecuteReader();
                int existingId = -1;
                int existingPoints = 0;

                if (reader.Read())
                {
                    existingId = (int)reader["Id"];
                    existingPoints = (int)reader["ExpPoints"];
                }
                reader.Close();

                if (existingId != -1)
                {
                    // Update existing
                    SqlCommand updateCmd = new SqlCommand(@"
                UPDATE WEEKLY_LEADERBOARD_T
                SET ExpPoints = @ExpPoints
                WHERE Id = @Id", conn);
                    updateCmd.Parameters.AddWithValue("@ExpPoints", existingPoints + expPoints);
                    updateCmd.Parameters.AddWithValue("@Id", existingId);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    // Insert new entry with placeholder rank (you can calculate it later)
                    SqlCommand insertCmd = new SqlCommand(@"
                INSERT INTO WEEKLY_LEADERBOARD_T (WeekStartDate, UserCode, Rank, ExpPoints)
                VALUES (@WeekStart, @UserCode, 0, @ExpPoints)", conn);
                    insertCmd.Parameters.AddWithValue("@WeekStart", weekStart);
                    insertCmd.Parameters.AddWithValue("@UserCode", userCode);
                    insertCmd.Parameters.AddWithValue("@ExpPoints", expPoints);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        private bool IsExpBoostActive(string userCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM STUDENT_ITEM_USAGE_T
            WHERE UserCode = @UserCode 
              AND ItemId = 1 -- EXP Boost
              AND IsActive = 1 
              AND ExpiresAt > GETDATE()", conn);

                cmd.Parameters.AddWithValue("@UserCode", userCode);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        protected void btnUseHint_Click(object sender, EventArgs e)
        {
            string userCode = Session["UserCode"].ToString();

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            int quantity = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if the user has Hint Pass (ItemId = 3)
                SqlCommand cmd = new SqlCommand(@"
            SELECT Quantity FROM STUDENT_INVENTORY_T
            WHERE UserCode = @UserCode AND ItemId = 3", conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                object result = cmd.ExecuteScalar();
                if (result != null)
                    quantity = Convert.ToInt32(result);
            }

            if (quantity <= 0)
            {
                btnUseHint.Enabled = false;
                btnUseHint.CssClass += " disabled"; // Optional: add Bootstrap styling for disabled look
                return;
            }

            // 🔄 Decrease Hint Pass quantity
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
            UPDATE STUDENT_INVENTORY_T
            SET Quantity = Quantity - 1
            WHERE UserCode = @UserCode AND ItemId = 3", conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                cmd.ExecuteNonQuery();
            }

            // ✅ Get current question
            var questions = Session["QuizQuestions"] as List<QuizQuestion>;
            int index = Convert.ToInt32(Session["QuizIndex"]);
            var q = questions[index];

            // ❌ Randomly hide 2 incorrect options
            List<string> options = new List<string> { "A", "B", "C", "D" };
            options.Remove(q.CorrectAnswer); // remove correct one
            Random rand = new Random();
            List<string> toHide = options.OrderBy(x => rand.Next()).Take(2).ToList();

            // Store in ViewState to hide them during rendering
            Dictionary<int, List<string>> hiddenHints = ViewState["HiddenHints"] as Dictionary<int, List<string>> ?? new Dictionary<int, List<string>>();
            hiddenHints[index] = toHide;
            ViewState["HiddenHints"] = hiddenHints;

            // Redisplay the question with hidden options
            DisplayQuestion(index);
        }

        private void CheckHintAvailability()
        {
            string userCode = Session["UserCode"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
    SELECT Quantity FROM STUDENT_INVENTORY_T
    WHERE UserCode = @UserCode AND ItemId = 3", conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                object result = cmd.ExecuteScalar();
                int qty = result != null ? Convert.ToInt32(result) : 0;

                btnUseHint.Visible = qty > 0;
                btnUseHint.Enabled = qty > 0;

                if (qty <= 0)
                {
                    btnUseHint.CssClass += " disabled"; // visually mark it disabled
                }
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            string backUrl = Session["QuizReferrer"].ToString();
            if(backUrl == "learn")
            {
                Response.Redirect("Learn.aspx");
            }
            else if(backUrl == "league")
            {
                Response.Redirect("League.aspx");
            }
        }
    }
}