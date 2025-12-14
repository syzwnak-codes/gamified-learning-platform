using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace MathAppPrototype01
{
    public partial class QuizProgress : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SelectedStudentUserName"] == null)
            {
                Response.Redirect("Logout.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadQuizProgress();
                LoadQuizChartData();
            }
        }

        protected string QuizChartDataJson = "";

        private void LoadQuizChartData()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string getUserCodeQuery = "SELECT UserCode FROM STUDENTS_T WHERE Username = @Username";

            string mainQuery = @"
    SELECT 
        t.Code AS TopicCode,
        ISNULL(SUM(CASE WHEN sqp.SetCode <> 'LEAGUE' THEN sqp.HighestScore ELSE 0 END), 0) AS TotalScore,
        ISNULL(SUM(CASE WHEN sqp.SetCode <> 'LEAGUE' THEN 1 ELSE 0 END), 0) AS SetCount
    FROM TOPICS_T t
    LEFT JOIN STUDENT_QUIZ_PROGRESS_T sqp 
        ON t.Code = sqp.TopicCode 
        AND sqp.UserCode = @UserCode
    GROUP BY t.Code
    ORDER BY t.Code
";


            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Get UserCode
                string userCode = null;
                using (SqlCommand cmd = new SqlCommand(getUserCodeQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    object result = cmd.ExecuteScalar();
                    if (result == null) return;
                    userCode = result.ToString();
                }

                // Fetch chart data
                using (SqlCommand cmd = new SqlCommand(mainQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserCode", userCode);

                    var labels = new List<string>();
                    var percentages = new List<int>();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string topicCode = reader["TopicCode"].ToString();
                            int totalScore = Convert.ToInt32(reader["TotalScore"]);
                            int setCount = Convert.ToInt32(reader["SetCount"]);
                            int totalPossible = setCount * 10;

                            int percentage = (totalPossible > 0)
                                ? (int)Math.Round((double)totalScore / totalPossible * 100)
                                : 0;

                            labels.Add(topicCode);
                            percentages.Add(percentage);
                        }
                    }

                    var chartData = new
                    {
                        labels = labels,
                        data = percentages
                    };

                    QuizChartDataJson = new JavaScriptSerializer().Serialize(chartData);
                }
            }
        }

        private void LoadQuizProgress()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
                SELECT 
                    sqp.TopicCode, 
                    sqp.SetCode, 
                    sqp.HighestScore, 
                    sqp.Completed, 
                    ISNULL(sqp.UpdatedDt, GETDATE()) AS LastUpdated
                FROM STUDENT_QUIZ_PROGRESS_T sqp
                WHERE sqp.UserCode = (
                    SELECT UserCode FROM STUDENTS_T WHERE Username = @Username
                ) AND sqp.SetCode <> 'LEAGUE'
                ORDER BY sqp.TopicCode, sqp.SetCode
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvQuizProgress.DataSource = dt;
                    gvQuizProgress.DataBind();
                }
            }
        }
    }
}
