using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.Script.Serialization;

namespace MathAppPrototype01
{
    public partial class StudentAchievements : Page
    {
        protected string ChartDataJson = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SelectedStudentUserName"] == null)
            {
                Response.Redirect("Logout.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadAchievements();
                LoadChartData();
            }
        }

        private void LoadChartData()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string getUserCodeQuery = "SELECT UserCode FROM STUDENTS_T WHERE Username = @Username";

            string mainQuery = @"
                SELECT 
                    CASE WHEN sa.CurrentProgress >= a.Goal THEN 1 ELSE 0 END AS Completed,
                    sa.RewardClaimed
FROM ACHIEVEMENTS_T a
LEFT JOIN STUDENT_ACHIEVEMENTS_T sa ON sa.AchievementCode = a.AchievementCode AND sa.UserCode = @UserCode
";

            string userCode = null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Get UserCode
                using (SqlCommand cmd = new SqlCommand(getUserCodeQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    object result = cmd.ExecuteScalar();
                    if (result == null) return;
                    userCode = result.ToString();
                }

                // Get chart data
                using (SqlCommand cmd = new SqlCommand(mainQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserCode", userCode);

                    int completed = 0, claimed = 0, inProgress = 0;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bool isCompleted = !Convert.IsDBNull(reader["Completed"]) && Convert.ToBoolean(reader["Completed"]);
                            bool isClaimed = !Convert.IsDBNull(reader["RewardClaimed"]) && Convert.ToBoolean(reader["RewardClaimed"]);

                            if (isCompleted)
                            {
                                completed++;
                                if (isClaimed) claimed++;
                            }
                            else
                            {
                                inProgress++;
                            }
                        }
                    }

                    var chartData = new
                    {
                        labels = new[] { "Completed", "In Progress", "Claimed" },
                        data = new[] { completed, inProgress, claimed }
                    };

                    ChartDataJson = new JavaScriptSerializer().Serialize(chartData);
                }
            }
        }

        private void LoadAchievements()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
DECLARE @UserCode CHAR(8)

SELECT @UserCode = UserCode FROM STUDENTS_T WHERE Username = @Username

SELECT 
    ISNULL(sa.CurrentProgress, 0) AS CurrentProgress,
    ISNULL(sa.RewardClaimed, 0) AS RewardClaimed,
    a.Title,
    a.Description,
    a.Goal,
    CASE WHEN ISNULL(sa.CurrentProgress, 0) >= a.Goal THEN 1 ELSE 0 END AS Completed
FROM ACHIEVEMENTS_T a
LEFT JOIN STUDENT_ACHIEVEMENTS_T sa 
    ON sa.AchievementCode = a.AchievementCode AND sa.UserCode = @UserCode
ORDER BY a.SortOrder ASC


";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dt.Columns.Add("ProgressPercent", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        int current = Convert.ToInt32(row["CurrentProgress"]);
                        int goal = Convert.ToInt32(row["Goal"]);
                        double percent = (goal == 0) ? 0 : (double)current / goal * 100;
                        row["ProgressPercent"] = Math.Min(100, Math.Round(percent)).ToString();
                    }

                    rptAchievements.DataSource = dt;
                    rptAchievements.DataBind();
                }
            }
        }
    }
}
