using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.Script.Serialization;
using System.Collections.Generic;

namespace MathAppPrototype01
{
    public partial class StreakLog : Page
    {
        protected string StreakJson = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SelectedStudentUserName"] == null)
            {
                Response.Redirect("Logout.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStreakLog();
            }
        }

        private void LoadStreakLog()
        {
            string username = Session["SelectedStudentUserName"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
                SELECT 
                    ssl.StreakDate,
                    ssl.GotStreak
                FROM STUDENT_STREAK_LOG_T ssl
                INNER JOIN STUDENTS_T s ON ssl.UserCode = s.UserCode
                WHERE s.Username = @Username
                ORDER BY ssl.StreakDate DESC
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    var events = new List<object>();
                    foreach (DataRow row in dt.Rows)
                    {
                        bool gotStreak = Convert.ToBoolean(row["GotStreak"]);
                        string statusText = gotStreak ? "🔥 Streak" : "❌ Missed";
                        string bgColor = gotStreak ? "#81c784" : "#e57373";

                        events.Add(new
                        {
                            title = statusText,
                            start = Convert.ToDateTime(row["StreakDate"]).ToString("yyyy-MM-dd"),
                            allDay = true,
                            backgroundColor = bgColor
                        });
                    }

                    JavaScriptSerializer js = new JavaScriptSerializer();
                    StreakJson = js.Serialize(events);
                }
            }
        }
    }
}
