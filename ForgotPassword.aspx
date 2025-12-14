<%@ Page Title="" Language="C#" MasterPageFile="~/Welcome.Master" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="MathAppPrototype01.ForgotPassword" %>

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

        .slateblue {
            background: slateblue;
            color: white;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-card bg-white d-flex flex-column">
        <div>
            <a href="Login.aspx" type="button" class="btn btn-outline-dark float-start">&larr; Back</a>
        </div>
        <br />
        <div>
            <div class="login-title text-center">Forgot password</div>
            <p class="text-muted text-center">We will send you instruction on how to reset your password by email.</p>
        </div>
        <br />
        <div class="w-100 mb-3">
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" />
        </div>
        <br />
        <asp:Button ID="btnForgot" runat="server" Text="Submit" CssClass="slateblue btn btn-outline-dark w-100 mb-3" OnClick="btnForgot_Click" />

    </div>
</asp:Content>
