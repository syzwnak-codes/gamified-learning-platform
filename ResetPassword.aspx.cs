using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace MathAppPrototype01
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Request.QueryString["email"];
                string token = Request.QueryString["token"];

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
                {
                    lblMessage.Text = "Invalid or expired reset link.";
                    btnReset.Enabled = false;
                }
                // Optional: You can validate token if implementing a password reset token system
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            string email = Request.QueryString["email"] ?? string.Empty;
            string newPassword = txtNewPassword?.Text?.Trim();
            string confirmPassword = txtConfirmPassword?.Text?.Trim();

            // 🔒 Strong null check before proceeding
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "emptyFields",
                    "Swal.fire({ icon: 'warning', title: 'Missing Fields', text: 'Please fill in both password fields.' });", true);
                return;
            }

            if (newPassword.Length < 6)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "shortPassword",
                    "Swal.fire({ icon: 'info', title: 'Weak Password', text: 'Password must be at least 6 characters long.' });", true);
                return;
            }

            if (newPassword != confirmPassword)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "passwordMismatch",
                    "Swal.fire({ icon: 'error', title: 'Mismatch', text: 'Passwords do not match.' });", true);
                return;
            }

            // ✅ Nothing past this point will run if validations above fail
            string hashedPassword = SecurityHelper.HashPassword(newPassword);

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    UPDATE USERS_T
                    SET Password = @Password, UpdatedDt = GETDATE()
                    WHERE Email = @Email AND DeleteInd IS NULL
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Password", hashedPassword);
                    cmd.Parameters.AddWithValue("@Email", email);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        string sql2 = @"
                            UPDATE STUDENTS_T
                            SET Password = @Password, UpdatedDt = GETDATE()
                            WHERE Email = @Email AND DeleteInd IS NULL
                        ";

                        using (SqlCommand cmd2 = new SqlCommand(sql2, conn))
                        {
                            cmd2.Parameters.AddWithValue("@Password", hashedPassword);
                            cmd2.Parameters.AddWithValue("@Email", email);

                            int rowsAffected2 = cmd2.ExecuteNonQuery();

                            if (rowsAffected2 > 0)
                            {
                                string script = @"
                                Swal.fire({
                                    icon: 'success',
                                    title: 'Password Reset',
                                    text: 'Your password has been successfully updated.'
                                }).then(function() {
                                    window.location.href = 'Login.aspx';
                                });";
                                ScriptManager.RegisterStartupScript(this, GetType(), "success", script, true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "failUpdate",
                                    "Swal.fire({ icon: 'error', title: 'Error', text: 'Failed to update password. Please try again.' });", true);
                            }

                        }

                    }

                }
            }
        }
    }
}
