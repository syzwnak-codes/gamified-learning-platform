using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace MathAppPrototype01
{
    public partial class TopicBuilder : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadTopics();
        }

        private void LoadTopics()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT Id, Code, Title, Description FROM TOPICS_T WHERE DeleteInd IS NULL ORDER BY Id ASC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptTopics.DataSource = dt;
                rptTopics.DataBind();
            }
        }

        protected void btnAddTopic_Click(object sender, EventArgs e)
        {
            string newCode = GenerateNextTopicCode();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "INSERT INTO TOPICS_T (Code, Title, Description) VALUES (@Code, @Title, @Description)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Code", newCode);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ClearFields();
            LoadTopics();
        }

        protected void rptTopics_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int topicId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "DeleteTopic")
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "UPDATE TOPICS_T SET DeleteInd = 'X', UpdatedDt = GETDATE() WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", topicId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadTopics();
            }
            else if (e.CommandName == "EditTopic")
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT Title, Description FROM TOPICS_T WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", topicId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hfEditTopicId.Value = topicId.ToString();
                        txtEditTitle.Text = reader["Title"].ToString();
                        txtEditDescription.Text = reader["Description"].ToString();
                    }
                }

                // Trigger modal open using JS
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal", "$('#editTopicModal').modal('show');", true);
            }
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            int topicId = int.Parse(hfEditTopicId.Value);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "UPDATE TOPICS_T SET Title = @Title, Description = @Description, UpdatedDt = GETDATE() WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", topicId);
                cmd.Parameters.AddWithValue("@Title", txtEditTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtEditDescription.Text.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadTopics();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideEditModal",
                @"var modalEl = document.getElementById('editTopicModal');
      var modal = bootstrap.Modal.getInstance(modalEl);
      if (modal) modal.hide();
      document.body.classList.remove('modal-open');
      document.querySelectorAll('.modal-backdrop').forEach(el => el.remove());", true);
        }

        private string GenerateNextTopicCode()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT MAX(Code) FROM TOPICS_T WHERE Code LIKE 'T%'";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && result != null)
                {
                    string lastCode = result.ToString(); // e.g., "T0042"
                    int number = int.Parse(lastCode.Substring(1)); // "0042" → 42
                    number++;
                    return "T" + number.ToString("D4"); // "T0043"
                }
                else
                {
                    return "T0001"; // First ever code
                }
            }
        }

        private void ClearFields()
        {
            txtTitle.Text = "";
            txtDescription.Text = "";
        }
    }
}
