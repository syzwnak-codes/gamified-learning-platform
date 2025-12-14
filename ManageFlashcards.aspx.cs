using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class ManageFlashcards : System.Web.UI.Page
    {
        private string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTopicDropdowns();
                LoadFlashcards();
            }
        }

        private void LoadTopicDropdowns()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT Code, Title FROM TOPICS_T WHERE DeleteInd IS NULL ORDER BY Title ASC";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader rdr = cmd.ExecuteReader();
                ddlTopicFlashcard.Items.Clear();
                ddlFilterFlashcardTopic.Items.Clear();

                ddlTopicFlashcard.Items.Add(new ListItem("-- Select Topic --", ""));
                ddlFilterFlashcardTopic.Items.Add(new ListItem("-- All Topics --", ""));

                while (rdr.Read())
                {
                    string code = rdr["Code"].ToString();
                    string title = rdr["Title"].ToString();

                    ddlTopicFlashcard.Items.Add(new ListItem($"{title} ({code})", code));
                    ddlFilterFlashcardTopic.Items.Add(new ListItem($"{title} ({code})", code));
                }

                con.Close();
            }
        }

        protected void btnAddFlashcard_Click(object sender, EventArgs e)
        {
            string topicCode = ddlTopicFlashcard.SelectedValue;
            string question = txtFlashcardQuestion.Text.Trim();
            string answer = txtFlashcardAnswer.Text.Trim();

            if (!string.IsNullOrEmpty(topicCode) && !string.IsNullOrEmpty(question) && !string.IsNullOrEmpty(answer))
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "INSERT INTO FLASHCARDS_T (TopicCode, Question, Answer) VALUES (@TopicCode, @Question, @Answer)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@TopicCode", topicCode);
                    cmd.Parameters.AddWithValue("@Question", question);
                    cmd.Parameters.AddWithValue("@Answer", answer);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                // Clear inputs and reload
                txtFlashcardQuestion.Text = "";
                txtFlashcardAnswer.Text = "";
                LoadFlashcards();
            }
        }

        protected void ddlFilterFlashcardTopic_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFlashcards();
        }

        private void LoadFlashcards()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string topicFilter = ddlFilterFlashcardTopic.SelectedValue;
                string query = "SELECT Id, TopicCode, Question, Answer FROM FLASHCARDS_T WHERE DeleteInd IS NULL";

                if (!string.IsNullOrEmpty(topicFilter))
                {
                    query += " AND TopicCode = @TopicCode";
                }

                query += " ORDER BY Id DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(topicFilter))
                {
                    cmd.Parameters.AddWithValue("@TopicCode", topicFilter);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptFlashcards.DataSource = dt;
                rptFlashcards.DataBind();
            }
        }

        protected void rptFlashcards_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int flashcardId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditFlashcard")
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT Question, Answer FROM FLASHCARDS_T WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", flashcardId);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.Read())
                    {
                        hfEditFlashcardId.Value = flashcardId.ToString();
                        txtEditFlashcardQuestion.Text = rdr["Question"].ToString();
                        txtEditFlashcardAnswer.Text = rdr["Answer"].ToString();
                    }
                    con.Close();
                }

                // Show modal
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal", "$('#editFlashcardModal').modal('show');", true);
            }
            else if (e.CommandName == "DeleteFlashcard")
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "UPDATE FLASHCARDS_T SET DeleteInd = 'Y' WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", flashcardId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                LoadFlashcards();
            }
        }

        protected void btnSaveFlashcardChanges_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfEditFlashcardId.Value);
            string updatedQuestion = txtEditFlashcardQuestion.Text.Trim();
            string updatedAnswer = txtEditFlashcardAnswer.Text.Trim();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "UPDATE FLASHCARDS_T SET Question = @Question, Answer = @Answer WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Question", updatedQuestion);
                cmd.Parameters.AddWithValue("@Answer", updatedAnswer);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            LoadFlashcards();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideEditModal", "$('#editFlashcardModal').modal('hide'); $('.modal-backdrop').remove();", true);

        }

    }
}
