using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Mission : System.Web.UI.Page
    {
        public string MissionChartJson = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SelectedStudentUserName"] == null)
            {
                Response.Redirect("ManageProfiles.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadMissions();
                LoadMissionChart();
            }
        }

        private void LoadMissionChart()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
                SELECT sdm.Completed
                FROM STUDENT_DAILY_MISSIONS_T sdm
                INNER JOIN DAILY_MISSIONS_T dm ON sdm.MissionId = dm.MissionId
                WHERE sdm.UserCode = (SELECT UserCode FROM STUDENTS_T WHERE Username = @Username)
                  AND sdm.Date = CAST(GETDATE() AS DATE)
            ";

            int completed = 0;
            int inProgress = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bool isCompleted = Convert.ToBoolean(reader["Completed"]);
                        if (isCompleted)
                            completed++;
                        else
                            inProgress++;
                    }
                }
            }

            var chartData = new
            {
                labels = new[] { "Completed", "In Progress" },
                data = new[] { completed, inProgress }
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            MissionChartJson = js.Serialize(chartData);
        }

        private void LoadMissions()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Step 1: Get UserCode
                string userCode = "";
                using (SqlCommand cmd = new SqlCommand("SELECT UserCode FROM STUDENTS_T WHERE Username = @Username", conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    userCode = cmd.ExecuteScalar()?.ToString();
                }

                if (string.IsNullOrEmpty(userCode)) return;

                // Step 2: Check if missions already exist for today
                string checkQuery = @"
            SELECT COUNT(*) FROM STUDENT_DAILY_MISSIONS_T
            WHERE UserCode = @UserCode AND Date = CAST(GETDATE() AS DATE)";

                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserCode", userCode);
                    int count = (int)cmd.ExecuteScalar();

                    // Step 3: If no missions, assign 3 random ones
                    if (count == 0)
                    {
                        string insertQuery = @"
                    INSERT INTO STUDENT_DAILY_MISSIONS_T (UserCode, MissionId, Date)
                    SELECT TOP 3 @UserCode, MissionId, CAST(GETDATE() AS DATE)
                    FROM DAILY_MISSIONS_T
                    ORDER BY NEWID()"; // random
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@UserCode", userCode);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                // Step 4: Load missions
                string missionQuery = @"
            SELECT sdm.Id, dm.Title, dm.Description, dm.Target,
                   sdm.Progress, sdm.Completed, sdm.RewardClaimed
            FROM STUDENT_DAILY_MISSIONS_T sdm
            INNER JOIN DAILY_MISSIONS_T dm ON sdm.MissionId = dm.MissionId
            WHERE sdm.UserCode = @UserCode
              AND sdm.Date = CAST(GETDATE() AS DATE)";

                using (SqlCommand cmd = new SqlCommand(missionQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserCode", userCode);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Add calculated column
                        dt.Columns.Add("ProgressPercent", typeof(string));
                        foreach (DataRow row in dt.Rows)
                        {
                            int progress = Convert.ToInt32(row["Progress"]);
                            int target = Convert.ToInt32(row["Target"]);
                            int percent = target > 0 ? Math.Min(100, (int)((progress * 100.0) / target)) : 0;
                            row["ProgressPercent"] = percent.ToString();
                        }

                        rptMissions.DataSource = dt;
                        rptMissions.DataBind();
                    }
                }
            }
        }

        protected void rptMissions_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ClaimReward")
            {
                int missionLogId = Convert.ToInt32(e.CommandArgument);
                string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("UPDATE STUDENT_DAILY_MISSIONS_T SET RewardClaimed = 1 WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", missionLogId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadMissions(); // Refresh after claiming
            }
        }
    }
}
