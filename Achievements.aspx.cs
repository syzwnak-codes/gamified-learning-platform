using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Achievements : System.Web.UI.Page
    {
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
                LoadAchievements();
            }
        }

        private void LoadAchievements()
        {
            string userCode = Session["UserCode"]?.ToString();

            if (string.IsNullOrEmpty(userCode))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
        SELECT 
            A.AchievementCode,
            A.Title,
            A.Description,
            A.Goal,
            A.UnlockedImage,
            A.RewardDiamonds,
            ISNULL(UA.CurrentProgress, 0) AS CurrentProgress,
            ISNULL(UA.RewardClaimed, 0) AS RewardClaimed
        FROM ACHIEVEMENTS_T A
        LEFT JOIN STUDENT_ACHIEVEMENTS_T UA ON A.AchievementCode = UA.AchievementCode AND UA.UserCode = @UserCode
        ORDER BY A.SortOrder";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptAchievements.DataSource = dt;
                rptAchievements.DataBind();
            }
        }


        public string GetBadgeImage(object unlockedImageObj, object currentProgressObj, object goalObj)
        {
            int currentProgress = Convert.ToInt32(currentProgressObj);
            int goal = Convert.ToInt32(goalObj);

            if (currentProgress >= goal)
            {
                return unlockedImageObj?.ToString() ?? "/Graphics/Badges/LockedBadge.png";
            }
            else
            {
                return "/Graphics/Badges/LockedBadge.png"; // your default shadow badge image
            }
        }

        protected void rptAchievements_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Claim")
            {
                string userCode = Session["UserCode"]?.ToString();
                string achievementCode = e.CommandArgument.ToString();

                if (string.IsNullOrEmpty(userCode)) return;

                string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string checkQuery = @"
                SELECT UA.CurrentProgress, A.Goal, UA.RewardClaimed, A.RewardDiamonds
                FROM STUDENT_ACHIEVEMENTS_T UA
                INNER JOIN ACHIEVEMENTS_T A ON A.AchievementCode = UA.AchievementCode
                WHERE UA.UserCode = @UserCode AND UA.AchievementCode = @AchievementCode";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@UserCode", userCode);
                    checkCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);

                    using (SqlDataReader reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int progress = Convert.ToInt32(reader["CurrentProgress"]);
                            int goal = Convert.ToInt32(reader["Goal"]);
                            bool claimed = Convert.ToBoolean(reader["RewardClaimed"]);
                            int reward = Convert.ToInt32(reader["RewardDiamonds"]);

                            if (progress >= goal && !claimed)
                            {
                                reader.Close();

                                // Update reward status
                                SqlCommand updateCmd = new SqlCommand(@"
                            UPDATE STUDENT_ACHIEVEMENTS_T
                            SET RewardClaimed = 1
                            WHERE UserCode = @UserCode AND AchievementCode = @AchievementCode", conn);
                                updateCmd.Parameters.AddWithValue("@UserCode", userCode);
                                updateCmd.Parameters.AddWithValue("@AchievementCode", achievementCode);
                                updateCmd.ExecuteNonQuery();

                                SqlCommand diamondsCmd = new SqlCommand(@"
                            UPDATE STUDENTS_T 
                            SET Diamond = ISNULL(Diamond, 0) + @Reward
                            WHERE UserCode = @UserCode", conn);
                                diamondsCmd.Parameters.AddWithValue("@Reward", reward);
                                diamondsCmd.Parameters.AddWithValue("@UserCode", userCode);
                                diamondsCmd.ExecuteNonQuery();

                                // ✅ SweetAlert: success
                                ScriptManager.RegisterStartupScript(this, GetType(), "rewardSuccess",
                                    "Swal.fire('🎉 Reward Claimed!', 'You have received your reward.', 'success');", true);
                            }
                            else if (claimed)
                            {
                                // ⚠️ Already claimed
                                ScriptManager.RegisterStartupScript(this, GetType(), "alreadyClaimed",
                                    "Swal.fire('⚠️ Already Claimed', 'You have already claimed this reward.', 'info');", true);
                            }
                            else
                            {
                                // ❌ Not eligible
                                ScriptManager.RegisterStartupScript(this, GetType(), "notEligible",
                                    "Swal.fire('Oops!', 'You haven’t completed this achievement yet.', 'warning');", true);
                            }
                        }
                    }
                }

                // Refresh
                LoadAchievements();
                ((StudentDashboard)Master).RefreshStudentDetails();
            }
        }

        protected void rptAchievements_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                dynamic achievement = e.Item.DataItem;

                int currentProgress = Convert.ToInt32(DataBinder.Eval(achievement, "CurrentProgress"));
                int goal = Convert.ToInt32(DataBinder.Eval(achievement, "Goal"));
                bool claimed = Convert.ToBoolean(DataBinder.Eval(achievement, "RewardClaimed"));
                string achievementCode = DataBinder.Eval(achievement, "AchievementCode").ToString();

                Label lblRewardStatus = (Label)e.Item.FindControl("lblRewardStatus");
                Button btnClaim = (Button)e.Item.FindControl("btnClaim");

                if (currentProgress >= goal)
                {
                    if (claimed)
                    {
                        lblRewardStatus.Text = "✅ Reward Claimed";
                        lblRewardStatus.CssClass = "text-success";
                        btnClaim.Visible = false;
                    }
                    else
                    {
                        lblRewardStatus.Text = "";
                        btnClaim.Visible = true;
                        btnClaim.CommandArgument = achievementCode;
                    }
                }
                else
                {
                    lblRewardStatus.Text = "🔒 Locked";
                    lblRewardStatus.CssClass = "text-muted";
                    btnClaim.Visible = false;
                }
            }
        }

    }
}