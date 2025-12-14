using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class League : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();


            if (Session["UserCode"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string userCode = Session["UserCode"]?.ToString();
                LoadLeaderboard(userCode);

                DateTime now = DateTime.Now; // or use DateTime.UtcNow + offset if needed
                int daysUntilMonday = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
                DateTime nextMonday = now.Date.AddDays(daysUntilMonday).AddHours(0); // 12 AM Monday

                // Pass this to JavaScript
                Page.ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "SetCountdown",
                    $"var leagueResetTime = new Date('{nextMonday.ToString("yyyy-MM-ddTHH:mm:ss")}');",
                    true
                );

            }
        }

        private void LoadLeaderboard(string userCode)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            string query = @"
                WITH RankedLeaderboard AS (
                    SELECT 
                        wl.UserCode,
                        s.Username,
                        p.ProfilePicture, -- NEW: picture URL
                        wl.ExpPoints,
                        RANK() OVER (ORDER BY wl.ExpPoints DESC) AS Rank
                    FROM WEEKLY_LEADERBOARD_T wl
                    INNER JOIN STUDENTS_T s ON wl.UserCode = s.UserCode
                    LEFT JOIN PROFILE_PICTURES_T p ON s.ProfilePicture = p.Id -- NEW: join to get image
                    WHERE wl.WeekStartDate = (
                        SELECT MAX(WeekStartDate) FROM WEEKLY_LEADERBOARD_T
                    )
                ),
                Top10 AS (
                    SELECT * FROM RankedLeaderboard ORDER BY Rank ASC OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY
                ),
                CurrentUser AS (
                    SELECT * FROM RankedLeaderboard WHERE UserCode = @UserCode
                )
                SELECT * FROM Top10
                UNION
                SELECT * FROM CurrentUser
                WHERE UserCode NOT IN (SELECT UserCode FROM Top10)
                ORDER BY Rank;

                ";


            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                DataTable dt = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                gvLeaderboard.DataSource = dt;
                gvLeaderboard.DataBind();
            }
        }

        protected void gvLeaderboard_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string rowUser = DataBinder.Eval(e.Row.DataItem, "Username").ToString();
                string currentUser = Session["Username"]?.ToString(); // or compare by UserCode

                if (rowUser == currentUser)
                {
                    //e.Row.BackColor = System.Drawing.Color.LightGoldenrodYellow;
                    //e.Row.Font.Bold = true;
                    e.Row.CssClass = "highlight-row";
                }

                string rowUserCode = DataBinder.Eval(e.Row.DataItem, "UserCode").ToString();
                string currentUserCode = Session["UserCode"]?.ToString();

                if (rowUserCode == currentUserCode)
                {
                    e.Row.CssClass = "highlight-row";
                }

            }
        }


        protected void btnTakeQuiz_Click(object sender, EventArgs e)
        {
            Session["SetCode"] = "LEAGUE";
            Session["QuizReferrer"] = "league";
            Response.Redirect("Quiz.aspx");
        }
    }
}
