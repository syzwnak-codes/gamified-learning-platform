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
    public partial class Flashcards : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Disable browser cache
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // 🔐 Session check
            if (Session["UserCode"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string userCode = Session["UserCode"].ToString();
                string topicCode = Session["RevisionTopicCode"]?.ToString();
                if (!string.IsNullOrEmpty(topicCode))
                {
                    LoadTopicTitle(topicCode);
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string topicCode = Session["RevisionTopicCode"]?.ToString();
            if (!string.IsNullOrEmpty(topicCode))
            {
                LoadFlashcards(topicCode);
            }
        }

        private void LoadTopicTitle(string topicCode)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            // ✅ Table updated from "Topics" to "TOPICS_T"
            string query = "SELECT Title FROM TOPICS_T WHERE Code = @Code AND DeleteInd IS NULL";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Code", topicCode);
                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lblTitle.Text = result.ToString();
                }
            }
        }

        public string FlashcardsJson { get; private set; }

        private void LoadFlashcards(string topicCode)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            // ✅ Table updated from "Flashcards" to "FLASHCARDS_T"
            string query = "SELECT Question, Answer FROM FLASHCARDS_T WHERE TopicCode = @TopicCode AND DeleteInd IS NULL";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TopicCode", topicCode);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            var flashcards = dt.AsEnumerable()
                .Select(row => new
                {
                    Question = row.Field<string>("Question"),
                    Answer = row.Field<string>("Answer")
                }).ToList();

            FlashcardsJson = new System.Web.Script.Serialization.JavaScriptSerializer()
                .Serialize(flashcards)
                .Replace("</script>", "<\\/script>"); // escape edge cases
        }
    }
}
