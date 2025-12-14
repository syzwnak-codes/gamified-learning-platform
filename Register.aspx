<%@ Page Title="" Language="C#" MasterPageFile="~/Welcome.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MathAppPrototype01.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .register-card {
            width: 100%;
            max-width: 450px;
            padding: 2rem;
            border-radius: 1rem;
            /*box-shadow: 0 0 20px rgba(0,0,0,0.1);*/
        }

        .register-title {
            font-size: 1.5rem;
            font-weight: bold;
            margin-bottom: 1rem;
            text-align: center;
        }

        .form-link {
            font-size: 0.9rem;
        }

        .slateblue {
            background: slateblue;
            color: white;
        }

        .crimson {
            background: crimson;
            color: white;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="register-card bg-white d-flex flex-column justify-content-center align-items-center">

        <!-- STEP 1 -->
        <div id="step1" class="w-100 flex flex-column justify-content-center align-items-center">
            <div class="register-title">Let's Get Started!</div>
            <label class="mb-3">Are you a...</label>
            <br />
            <div class="d-flex justify-content-center gap-2 w-100 mb-3" style="height: 150px;">
                <button id="btnStudent" type="button" class="btn btn-outline-dark slateblue" style="width: 100px;">Student</button>
                <button id="btnParent" type="button" class="btn btn-outline-dark crimson" style="width: 100px;">Parent</button>
            </div>
            <asp:HiddenField ID="hfRole" runat="server" Value="Student" />
        </div>

        <!-- STEP 2 -->
        <div id="step2" class="hidden w-100 flex-column">
            <div>
                <button id="btnBack" type="button" class="btn btn-outline-dark float-start">&larr; Back</button>
            </div>
            <asp:HiddenField ID="hfCurrentStep" runat="server" Value="1" />
            <br />
            <div class="register-title" id="lblStudentProfile">Create Your Profile</div>
            <p id="lblParentNote" class="text-muted text-center" style="display: none;">(You can always create more later)</p>
            <br />
            <div class="mb-3">
                <asp:TextBox ID="txtname" runat="server" CssClass="form-control" placeholder="Name" />
            </div>
            <div class="mb-3">
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Username" />
            </div>
            <div class="mb-3">
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" />
            </div>
            <div class="mb-3">
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password" />
            </div>
            <div class="mb-3">
                <asp:TextBox ID="txtParentsEmail" runat="server" CssClass="form-control" placeholder="Parent's Email" />
            </div>

            <asp:Button ID="btnCreateAccount" runat="server" Text="Create Account" CssClass="slateblue btn btn-outline-dark w-100" OnClick="btnCreateAccount_Click" />
        </div>

        <!-- Already have an account -->
        <div class="text-center mt-3">
            <span class="form-link">Already have an account? <a href="Login.aspx">Login</a></span>
        </div>
    </div>

    <script>
        const step1 = document.getElementById("step1");
        const step2 = document.getElementById("step2");

        const subLabel = document.getElementById("lblParentProfile");
        const noteText = document.getElementById("lblParentNote");

        const txtName = document.getElementById("<%= txtname.ClientID %>");
        const txtUsername = document.getElementById("<%= txtUsername.ClientID %>");
        const txtEmail = document.getElementById("<%= txtEmail.ClientID %>");
        const txtPassword = document.getElementById("<%= txtPassword.ClientID %>");
        const txtParentsEmail = document.getElementById("<%= txtParentsEmail.ClientID %>");

        document.getElementById("btnStudent").addEventListener("click", function () {
            // Show student fields
            txtName.parentElement.style.display = "block";
            txtUsername.parentElement.style.display = "block";

            txtName.placeholder = "Name";
            txtUsername.placeholder = "Username";

            document.getElementById("<%= hfRole.ClientID %>").value = "Student";
            document.getElementById("<%= hfCurrentStep.ClientID %>").value = "2";

            step1.classList.replace("flex", "hidden");
            step2.classList.replace("hidden", "flex");
        });

        document.getElementById("btnParent").addEventListener("click", function () {
            // Hide student fields
            txtName.parentElement.style.display = "none";
            txtUsername.parentElement.style.display = "none";
            txtParentsEmail.parentElement.style.display = "none";

            document.getElementById("<%= hfRole.ClientID %>").value = "Parent";
    document.getElementById("<%= hfCurrentStep.ClientID %>").value = "2";

    step1.classList.replace("flex", "hidden");
    step2.classList.replace("hidden", "flex");
});


        document.getElementById("btnBack").addEventListener("click", function () {
            step2.classList.remove("flex");
            step2.classList.add("hidden");
            step1.classList.remove("hidden");
            step1.classList.add("flex");

            document.getElementById("<%= hfCurrentStep.ClientID %>").value = "1";
        });
    </script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
