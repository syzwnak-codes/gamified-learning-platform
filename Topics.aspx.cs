using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Topics : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Prevent caching
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // 🔐 Prevent unauthorized access
            if (Session["UserCode"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string userCode = Session["UserCode"].ToString();
                LoadTopics();
            }
        }

        private void LoadTopics()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            string query = @"
                SELECT Code, Title, Description
                FROM TOPICS_T
                WHERE DeleteInd IS NULL OR DeleteInd <> 'x'
            ";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            rptTopics.DataSource = dt;
            rptTopics.DataBind();
        }

        protected void rptTopics_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "LearnTopic")
            {
                string topicCode = e.CommandArgument.ToString();
                Session["LearnTopicCode"] = topicCode;

                string userCode = Session["UserCode"].ToString();
                string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

                string updateQuery = @"
                    UPDATE STUDENTS_T
                    SET LastLearnedCode = @TopicCode, UpdatedDt = GETDATE()
                    WHERE UserCode = @UserCode
                ";

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TopicCode", topicCode);
                    cmd.Parameters.AddWithValue("@UserCode", userCode);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                Response.Redirect("Learn.aspx");
            }
        }
    }
}
