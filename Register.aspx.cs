using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) return;

            string role = hfRole.Value;
            string step = hfCurrentStep.Value;
            string script = "";

            if (step == "2")
            {
                if (role == "Student")
                {
                    script = $@"
<script>
document.addEventListener('DOMContentLoaded', function () {{
    document.getElementById('step1').classList.remove('flex');
    document.getElementById('step1').classList.add('hidden');
    document.getElementById('step2').classList.remove('hidden');
    document.getElementById('step2').classList.add('flex');

    document.getElementById('lblStudentProfile').style.display = 'block';
    document.getElementById('lblParentProfile').style.display = 'none';
    document.getElementById('lblParentNote').style.display = 'none';

    document.getElementById('{txtname.ClientID}').placeholder = 'Name';
    document.getElementById('{txtUsername.ClientID}').placeholder = 'Username';
    document.getElementById('{txtEmail.ClientID}').placeholder = 'Parent\\'s Email';
}});
</script>";
                }
                else if (role == "Parent")
                {
                    script = $@"
<script>
document.addEventListener('DOMContentLoaded', function () {{
    document.getElementById('step1').classList.remove('flex');
    document.getElementById('step1').classList.add('hidden');
    document.getElementById('step2').classList.remove('hidden');
    document.getElementById('step2').classList.add('flex');

    document.getElementById('lblStudentProfile').style.display = 'none';
    document.getElementById('lblParentProfile').style.display = 'block';
    document.getElementById('lblParentNote').style.display = 'block';

    document.getElementById('{txtname.ClientID}').placeholder = 'Student Name';
    document.getElementById('{txtUsername.ClientID}').placeholder = 'Student Username';
    document.getElementById('{txtEmail.ClientID}').placeholder = 'Email';
}});
</script>";
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "restoreStepAndRole", script, false);
            }
        }

        private static string GenerateUserCode()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string role = hfRole.Value;
            string email = txtEmail.Text.Trim();
            string parentsEmail = txtParentsEmail.Text.Trim();
            string plainPassword = txtPassword.Text.Trim();
            string hashedPassword = SecurityHelper.HashPassword(plainPassword);
            DateTime now = DateTime.Now;

            string name = txtname.Text.Trim();
            string username = txtUsername.Text.Trim();

            if (role == "Parent")
            {
                // Parent only requires email and password
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(plainPassword))
                {
                    ShowAlert("Missing Fields", "Please fill in email and password.", "warning");
                    return;
                }
            }
            else if (role == "Student")
            {
                // Student requires all fields
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(plainPassword))
                {
                    ShowAlert("Missing Fields", "Please fill in all required fields.", "warning");
                    return;
                }

                if (!email.Contains("@") || !email.Contains("."))
                {
                    ShowAlert("Invalid Email", "Please enter a valid email address.", "error");
                    return;
                }

                if (plainPassword.Length < 6)
                {
                    ShowAlert("Weak Password", "Password must be at least 6 characters long.", "info");
                    return;
                }
            }

            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check email existence in USERS_T
                string checkUserEmail = "SELECT COUNT(*) FROM USERS_T WHERE Email = @Email";
                using (SqlCommand checkCmd = new SqlCommand(checkUserEmail, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Email", email);
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        ShowAlert("Email Exists", "An account with this email already exists.", "error");
                        return;
                    }
                }

                // Insert into USERS_T
                string insertUser = @"
            INSERT INTO USERS_T (Email, Password, UserType, CreatedDt)
            VALUES (@Email, @Password, @UserType, @CreatedDt);
            SELECT SCOPE_IDENTITY();";

                int newUserId;
                using (SqlCommand cmd = new SqlCommand(insertUser, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", hashedPassword);
                    cmd.Parameters.AddWithValue("@UserType", role);
                    cmd.Parameters.AddWithValue("@CreatedDt", now);
                    newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (role == "Student")
                {
                    // Check if username is taken
                    string checkUsername = "SELECT COUNT(*) FROM STUDENTS_T WHERE Username = @Username";
                    using (SqlCommand cmd = new SqlCommand(checkUsername, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            ShowAlert("Username Exists", "That username is already taken.", "error");
                            return;
                        }
                    }

                    // Insert into STUDENTS_T
                    string userCode = GenerateUserCode();
                    string insertStudent = @"
                INSERT INTO STUDENTS_T 
                (UserCode, Name, Email, Password, ParentsEmail, Username, ProfilePicture, LastLearnedCode, CreatedDt, UpdatedDt, DeleteInd, UserId)
                VALUES 
                (@UserCode, @Name, @Email, @Password, @ParentsEmail, @Username, 1, 'T0001', @CreatedDt, @UpdatedDt, NULL, @UserId)";

                    using (SqlCommand cmd = new SqlCommand(insertStudent, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserCode", userCode);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", hashedPassword);
                        cmd.Parameters.AddWithValue("@ParentsEmail", parentsEmail);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@CreatedDt", now);
                        cmd.Parameters.AddWithValue("@UpdatedDt", now);
                        cmd.Parameters.AddWithValue("@UserId", newUserId);
                        cmd.ExecuteNonQuery();

                        Session["UserCode"] = userCode;
                    }
                }

                // Show success and redirect to login
                string successScript = $@"
        Swal.fire({{
            icon: 'success',
            title: 'Account Created',
            text: 'You can now log in!'
        }}).then(function () {{
            window.location.href = 'Login.aspx';
        }});";

                ScriptManager.RegisterStartupScript(this, GetType(), "accountCreated", successScript, true);
            }
        }

        private void ShowAlert(string title, string message, string icon)
        {
            string script = $@"Swal.fire({{
        title: '{title}',
        text: '{message}',
        icon: '{icon}'
    }});";
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }

        [System.Web.Services.WebMethod]
        public static bool IsUsernameTaken(string username)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM STUDENTS_T WHERE Username = @Username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
