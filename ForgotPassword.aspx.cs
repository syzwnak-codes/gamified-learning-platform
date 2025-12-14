using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace MathAppPrototype01
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void btnForgot_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowSweetAlert("Missing Fields", "Please enter your email", "warning");
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // ✅ Updated table name to STUDENTS_T
                string sql = "SELECT * FROM USERS_T WHERE Email = @Email AND DeleteInd IS NULL";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string resetToken = Guid.NewGuid().ToString();
                    string resetLink = $"https://localhost:44399/ResetPassword.aspx?email={HttpUtility.UrlEncode(email)}&token={resetToken}";

                    // Optional: Store token in temporary table or session

                    SendResetEmail(email, resetLink);

                    ShowSweetAlert("Email Sent", "Reset password instructions have been sent to your email.", "success");
                }
                else
                {
                    ShowSweetAlert("Email Not Found", "Please check and try again.", "error");
                }
            }
        }

        private void SendResetEmail(string toEmail, string resetLink)
        {
            string subject = "Reset Your Password - Sekolah";
            string body = $@"
            <html>
            <body style='font-family: Arial, sans-serif; text-align: center; padding: 30px;'>
                <h2 style='color: #5a9bd5;'>Sekolah</h2>
                <h3>Good Day!</h3>
                <p>Forgot your password? Let’s set up a new one!</p>
                <a href='{resetLink}' style='display: inline-block; background: slateblue; padding: 10px 20px; text-decoration: none; color: white; font-weight: bold; border-radius: 5px;'>Reset Password</a>
                <p style='margin-top: 30px; color: #888;'>If this is not you, please ignore this email.</p>
            </body>
            </html>";

            MailMessage message = new MailMessage();
            message.From = new MailAddress("syazwinakarmila3000@gmail.com", "Sekolah App");
            message.To.Add(toEmail);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("syazwinakarmila3000@gmail.com", "slns toam eljs dfsk");
            smtp.EnableSsl = true;

            smtp.Send(message);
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
