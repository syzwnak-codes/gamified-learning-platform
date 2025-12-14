<%@ Page Title="Reset Password" Language="C#" MasterPageFile="~/Welcome.Master" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="MathAppPrototype01.ResetPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .reset-card {
            max-width: 400px;
            margin: auto;
            padding: 2rem;
            border-radius: 1rem;
        }
        .slateblue {
            background: slateblue;
            color: white;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="reset-card bg-white">
        <h3 class="text-center mb-4">Reset Your Password</h3>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger mb-2 d-block"></asp:Label>

        <div class="form-group mb-3">
            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="New Password" />
        </div>
        <div class="form-group mb-4">
            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm Password" />
        </div>

        <asp:Button ID="btnReset" runat="server" Text="Reset Password" CssClass="slateblue btn w-100" OnClick="btnReset_Click" />
    </div>
</asp:Content>
