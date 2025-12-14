using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();
                Session.Abandon();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowSweetAlert("Missing Fields", "Please enter both email and password", "warning");
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Password, UserType FROM USERS_T WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string dbHashedPassword = reader["Password"].ToString();
                    string userType = reader["UserType"].ToString();
                    int userId = Convert.ToInt32(reader["Id"]);

                    bool isValid = SecurityHelper.VerifyPassword(password, dbHashedPassword);

                    if (isValid)
                    {
                        // Store general session
                        Session["Email"] = email;
                        Session["UserType"] = userType;
                        Session["UserId"] = userId;

                        if (userType == "Student")
                        {
                            reader.Close();

                            // Get UserCode and LastLearnedCode from STUDENTS_T
                            string studentQuery = "SELECT UserCode, LastLearnedCode FROM STUDENTS_T WHERE Email = @Email AND DeleteInd IS NULL";
                            using (SqlCommand studentCmd = new SqlCommand(studentQuery, conn))
                            {
                                studentCmd.Parameters.AddWithValue("@Email", email);

                                using (SqlDataReader studentReader = studentCmd.ExecuteReader())
                                {
                                    if (studentReader.Read())
                                    {
                                        string userCode = studentReader["UserCode"].ToString();
                                        string lastLearnedCode = studentReader["LastLearnedCode"]?.ToString() ?? "";

                                        Session["UserCode"] = userCode;
                                        Session["LearnTopicCode"] = lastLearnedCode;

                                        Response.Redirect("Learn.aspx");
                                    }
                                    else
                                    {
                                        ShowSweetAlert("Error", "Student profile not found.", "error");
                                    }
                                }
                            }
                        }
                        else if (userType == "Parent")
                        {
                            // Redirect to overview or account selector
                            Response.Redirect("Overview.aspx");
                        }
                        else if (userType == "Teacher")
                        {
                            // Redirect to overview or account selector
                            Response.Redirect("TopicBuilder.aspx");
                        }
                        else
                        {
                            ShowSweetAlert("Unknown Role", "This account does not have a recognized role.", "error");
                        }
                    }
                    else
                    {
                        ShowSweetAlert("Invalid password", "Please check and try again", "error");
                    }
                }
                else
                {
                    ShowSweetAlert("Invalid email", "No account found with this email", "error");
                }

                reader.Close();
            }
        }

        private void ShowSweetAlert(string title, string message, string icon)
        {
            string script = $@"
        Swal.fire({{
            title: '{title}',
            text: '{message}',
            icon: '{icon}',
            confirmButtonText: 'OK'
        }});";

            ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
        }


    }
}