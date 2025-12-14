using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Learn : System.Web.UI.Page
    {
        private readonly List<string> LevelLabels = new List<string>
        {
            "Easy",
            "Moderate",
            "Intermediate",
            "Challenging",
            "Hard"
        };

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
                string topicCode = Session["LearnTopicCode"].ToString();
                if (!string.IsNullOrEmpty(topicCode))
                {
                    LoadLevelButtons(topicCode);
                }
                else
                {
                    // Handle missing session or redirect
                    Response.Redirect("Topics.aspx");
                }
                //LoadUserProfiles(userCode);
                LoadLearnData(topicCode);
            }
        }

        private void LoadLearnData(string topicCode)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = "SELECT Title, Description FROM TOPICS_T WHERE Code = @LearnTopicCode";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@LearnTopicCode", topicCode);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblTitle.Text = reader["Title"].ToString();
                        // Optional: lblDescription.Text = reader["Description"].ToString();
                    }
                }
            }
        }

        private void LoadLevelButtons(string topicCode)
        {
            string userCode = Session["UserCode"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
        WITH AllSets AS (
            SELECT DISTINCT SetCode
            FROM QUIZZES_T
            WHERE TopicCode = @TopicCode AND DeleteInd IS NULL AND SetCode IS NOT NULL
        ),
        Progress AS (
            SELECT SetCode, Completed, HighestScore
            FROM STUDENT_QUIZ_PROGRESS_T
            WHERE UserCode = @UserCode AND TopicCode = @TopicCode
        )
        SELECT a.SetCode,
               ISNULL(p.Completed, 0) AS Completed,
               ISNULL(p.HighestScore, 0) AS HighestScore
        FROM AllSets a
        LEFT JOIN Progress p ON a.SetCode = p.SetCode
        ORDER BY a.SetCode;
    ";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TopicCode", topicCode);
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    dt.Columns.Add("IsEnabled", typeof(bool));
                    dt.Columns.Add("Label", typeof(string));

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (i < LevelLabels.Count)
                        {
                            dt.Rows[i]["Label"] = LevelLabels[i];
                        }
                        else
                        {
                            dt.Rows[i]["Label"] = "Level " + (i + 1); // fallback
                        }
                    }

                    bool nextUnlocked = false;

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        bool isCompleted = Convert.ToBoolean(dt.Rows[i]["Completed"]);

                        if (isCompleted)
                        {
                            dt.Rows[i]["IsEnabled"] = true;
                        }
                        else if (!nextUnlocked)
                        {
                            dt.Rows[i]["IsEnabled"] = true;
                            nextUnlocked = true;
                        }
                        else
                        {
                            dt.Rows[i]["IsEnabled"] = false;
                        }
                    }
                }
            }

            rptLevels.DataSource = dt;
            rptLevels.DataBind();
        }

        protected void btnLevel_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string setCode = btn.CommandArgument;
            Session["SetCode"] = setCode;
            Session["QuizReferrer"] = "learn";
            Response.Redirect("Quiz.aspx");
        }

        protected string GetLevelButtonClass(object completedValue)
        {
            string status = completedValue.ToString();
            if (status == "True") return "level-node completed";
            if (status == "NEXT") return "level-node next";
            return "level-node disabled";
        }

        protected bool IsLevelEnabled(object completedValue)
        {
            string status = completedValue.ToString();
            return status == "True" || status == "NEXT";
        }

    }
}