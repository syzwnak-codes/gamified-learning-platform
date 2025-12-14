<%@ Page Title="" Language="C#" MasterPageFile="~/Welcome.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MathAppPrototype01.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <style>
        .login-card {
            width: 100%;
            max-width: 400px;
            padding: 2rem;
            border-radius: 1rem;
            /*box-shadow: 0 0 20px rgba(0,0,0,0.1);*/
        }
        .login-title {
            font-size: 1.5rem;
            font-weight: bold;
            margin-bottom: 1rem;
        }
        .form-link {
            font-size: 0.9rem;
        }
        .slateblue{
            background: slateblue;
            color: white;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-card bg-white d-flex flex-column justify-content-center align-items-center">
        <div class="login-title text-center">Welcome Back!</div>
        <br />
        <div class="w-100 mb-3">
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" />
        </div>
        <div class="w-100 mb-3">
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password" />
        </div>

        <div class="w-100 text-end mb-3">
            <a href="ForgotPassword.aspx" class="form-link">Forgot password?</a>
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="slateblue btn btn-outline-dark w-100 mb-3" OnClick="btnLogin_Click" />

        <div class="text-center">
            <span class="form-link">Don't have an account? <a href="Register.aspx">Register</a></span>
        </div>
    </div>
</asp:Content>

