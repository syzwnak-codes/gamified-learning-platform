using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class ManageQuizzes : System.Web.UI.Page
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFilterDropdowns();
                //LoadTopicDropdowns();
                LoadQuizzes();
            }
        }

        private void LoadTopicDropdowns()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT Code, Title FROM TOPICS_T WHERE DeleteInd IS NULL ORDER BY Title";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                ddlTopicCode.Items.Clear();
                ddlTopicCode.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Topic --", ""));

                while (rdr.Read())
                {
                    string code = rdr["Code"].ToString();
                    string title = rdr["Title"].ToString();
                    ddlTopicCode.Items.Add(new System.Web.UI.WebControls.ListItem($"{title} ({code})", code));
                }

                con.Close();
            }
        }

        private void LoadQuizzes()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM QUIZZES_T WHERE DeleteInd IS NULL";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                if (!string.IsNullOrEmpty(ddlFilterTopic.SelectedValue))
                {
                    query += " AND TopicCode = @TopicCode";
                    cmd.Parameters.AddWithValue("@TopicCode", ddlFilterTopic.SelectedValue);
                }

                if (!string.IsNullOrEmpty(ddlFilterSet.SelectedValue))
                {
                    query += " AND SetCode = @SetCode";
                    cmd.Parameters.AddWithValue("@SetCode", ddlFilterSet.SelectedValue);
                }

                query += " ORDER BY CreatedDt DESC";
                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptQuizzes.DataSource = dt;
                rptQuizzes.DataBind();
            }
        }

        private void LoadFilterDropdowns()
        {
            // Load topics
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string topicQuery = "SELECT Code, Title FROM TOPICS_T WHERE DeleteInd IS NULL ORDER BY Title";
                SqlCommand cmd = new SqlCommand(topicQuery, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                ddlFilterTopic.Items.Clear();
                ddlTopicCode.Items.Clear();
                ddlFilterTopic.Items.Add(new ListItem("-- All Topics --", ""));
                while (rdr.Read())
                {
                    ddlFilterTopic.Items.Add(new ListItem($"{rdr["Title"]} ({rdr["Code"]})", rdr["Code"].ToString()));
                    ddlTopicCode.Items.Add(new ListItem($"{rdr["Title"]} ({rdr["Code"]})", rdr["Code"].ToString()));
                }
                con.Close();
            }

            LoadSetCodes();
            LoadSetCodesForAdd();
        }

        private void LoadSetCodes()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT SetCode FROM QUIZZES_T WHERE DeleteInd IS NULL";
                if (!string.IsNullOrEmpty(ddlFilterTopic.SelectedValue))
                {
                    query += " AND TopicCode = @TopicCode";
                }
                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(ddlFilterTopic.SelectedValue))
                {
                    cmd.Parameters.AddWithValue("@TopicCode", ddlFilterTopic.SelectedValue);
                }

                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                ddlFilterSet.Items.Clear();
                ddlFilterSet.Items.Add(new ListItem("-- All Sets --", ""));
                while (rdr.Read())
                {
                    ddlFilterSet.Items.Add(new ListItem(rdr["SetCode"].ToString(), rdr["SetCode"].ToString()));
                }
                con.Close();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadQuizzes(); // reload with filters
        }

        protected void ddlFilterTopic_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSetCodes(); // reload SetCodes when topic changes
        }

        protected void btnAddQuiz_Click(object sender, EventArgs e)
        {
            string topicCode = ddlTopicCode.SelectedValue;

            string setCode = ddlSetCode.SelectedValue;
            if (string.IsNullOrEmpty(setCode) || setCode == "NEW")
            {
                // Generate new set code if none selected
                setCode = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            }

            string code = "Q" + DateTime.Now.Ticks.ToString(); // Unique quiz code
            string question = txtQuestion.Text.Trim();
            string a = txtAnswerA.Text.Trim();
            string b = txtAnswerB.Text.Trim();
            string c = txtAnswerC.Text.Trim();
            string d = txtAnswerD.Text.Trim();
            string correct = ddlCorrectAnswer.SelectedValue;
            int xp = int.TryParse(txtExpPoints.Text, out int points) ? points : 1;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO QUIZZES_T (Code, TopicCode, SetCode, Question, AnswerA, AnswerB, AnswerC, AnswerD, CorrectAnswer, ExpPoints)
                         VALUES (@Code, @TopicCode, @SetCode, @Question, @A, @B, @C, @D, @Correct, @XP)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Code", code);
                cmd.Parameters.AddWithValue("@TopicCode", topicCode);
                cmd.Parameters.AddWithValue("@SetCode", setCode);
                cmd.Parameters.AddWithValue("@Question", question);
                cmd.Parameters.AddWithValue("@A", a);
                cmd.Parameters.AddWithValue("@B", b);
                cmd.Parameters.AddWithValue("@C", c);
                cmd.Parameters.AddWithValue("@D", d);
                cmd.Parameters.AddWithValue("@Correct", correct);
                cmd.Parameters.AddWithValue("@XP", xp);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            ClearForm();
            LoadQuizzes();
        }

        protected void ddlTopicCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSetCodesForAdd();

            //ScriptManager.RegisterStartupScript(this, GetType(), "reopenAccordion", "reopenAddQuizAccordion();", true);
        }


        private void LoadSetCodesForAdd()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT SetCode FROM QUIZZES_T WHERE DeleteInd IS NULL";
                if (!string.IsNullOrEmpty(ddlTopicCode.SelectedValue))
                {
                    query += " AND TopicCode = @TopicCode";
                }
                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(ddlTopicCode.SelectedValue))
                {
                    cmd.Parameters.AddWithValue("@TopicCode", ddlTopicCode.SelectedValue);
                }

                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                ddlSetCode.Items.Clear();
                while (rdr.Read())
                {
                    ddlSetCode.Items.Add(new ListItem(rdr["SetCode"].ToString(), rdr["SetCode"].ToString()));
                }
                con.Close();
            }

            // Optionally: Add an option to create new set
            ddlSetCode.Items.Add(new ListItem("➕ Create New Set", "NEW"));
        }

        private void ClearForm()
        {
            txtQuestion.Text = txtAnswerA.Text = txtAnswerB.Text = txtAnswerC.Text = txtAnswerD.Text = "";
            ddlCorrectAnswer.SelectedIndex = 0;
            ddlTopicCode.SelectedIndex = 0;
            txtExpPoints.Text = "1";
        }

        protected void rptQuizzes_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int quizId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditQuiz")
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM QUIZZES_T WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", quizId);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {
                        hfEditQuizId.Value = rdr["Id"].ToString();
                        txtEditQuestion.Text = rdr["Question"].ToString();
                        txtEditAnswerA.Text = rdr["AnswerA"].ToString();
                        txtEditAnswerB.Text = rdr["AnswerB"].ToString();
                        txtEditAnswerC.Text = rdr["AnswerC"].ToString();
                        txtEditAnswerD.Text = rdr["AnswerD"].ToString();
                        ddlEditCorrectAnswer.SelectedValue = rdr["CorrectAnswer"].ToString();
                        txtEditExpPoints.Text = rdr["ExpPoints"].ToString();
                    }
                    con.Close();
                }

                // Show modal using JS
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal", "var editModal = new bootstrap.Modal(document.getElementById('editQuizModal')); editModal.show();", true);
            }
            else if (e.CommandName == "DeleteQuiz")
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "UPDATE QUIZZES_T SET DeleteInd = 'X' WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", quizId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                LoadQuizzes();
            }
        }

        protected void btnSaveQuizChanges_Click(object sender, EventArgs e)
        {
            int quizId = int.Parse(hfEditQuizId.Value);
            string question = txtEditQuestion.Text.Trim();
            string a = txtEditAnswerA.Text.Trim();
            string b = txtEditAnswerB.Text.Trim();
            string c = txtEditAnswerC.Text.Trim();
            string d = txtEditAnswerD.Text.Trim();
            string correct = ddlEditCorrectAnswer.SelectedValue;
            int xp = int.TryParse(txtEditExpPoints.Text, out int points) ? points : 1;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"UPDATE QUIZZES_T 
                                 SET Question = @Question, AnswerA = @A, AnswerB = @B, AnswerC = @C, AnswerD = @D, 
                                     CorrectAnswer = @Correct, ExpPoints = @XP, UpdatedDt = GETDATE()
                                 WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Question", question);
                cmd.Parameters.AddWithValue("@A", a);
                cmd.Parameters.AddWithValue("@B", b);
                cmd.Parameters.AddWithValue("@C", c);
                cmd.Parameters.AddWithValue("@D", d);
                cmd.Parameters.AddWithValue("@Correct", correct);
                cmd.Parameters.AddWithValue("@XP", xp);
                cmd.Parameters.AddWithValue("@Id", quizId);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            LoadQuizzes();

            // Close modal using JS
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideEditModal", "$('#editQuizModal').modal('hide'); $('.modal-backdrop').remove();", true);
        }
    }
}
