<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="Topics.aspx.cs" Inherits="MathAppPrototype01.Topics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .topic-card {
            border: 1px solid #e2e6ea;
            border-radius: 16px;
            padding: 1.75rem;
            margin-bottom: 1.75rem;
            background-color: wheat;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.04);
            transition: all 0.25s ease-in-out;
        }

            .topic-card:hover {
                box-shadow: 0 6px 16px rgba(0, 0, 0, 0.08);
                transform: translateY(-2px);
            }

        .topic-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .topic-badge {
            background-color: #c1d9dc;
            color: #034048;
            padding: 0.35rem 0.75rem;
            border-radius: 30px;
            font-size: 0.85rem;
            font-weight: 500;
        }

        .topic-title {
            font-size: 1.4rem;
            font-weight: 600;
            color: #212529;
            margin-top: 0.5rem;
        }

        .topic-description {
            color: #6c757d;
            margin-top: 0.25rem;
        }

        .custom-button {
            color: black;
            font-weight: bold;
            background: white;
            border: 1px solid #9fb3b5;
            text-decoration: none;
            padding: 0.3rem 1rem;
            border-radius: 0.5rem;
            transition: background-color 0.2s;
        }

            .custom-button:hover {
                background: #c1d9dc;
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="container py-4">
        <a href="Learn.aspx" class="btn custom-button mb-4">&larr; Back to Learn</a>

        <asp:Repeater ID="rptTopics" runat="server" OnItemCommand="rptTopics_ItemCommand">
            <ItemTemplate>
                <div class="topic-card">
                    <div class="topic-header">
                        <span class="topic-badge">Topic <strong><%# Eval("Code") %></strong></span>
                        <i class="bi bi-lightbulb-fill text-warning fs-4"></i>
                    </div>

                    <div class="topic-title"><%# Eval("Title") %></div>
                    <p class="topic-description"><%# Eval("Description") %></p>

                    <asp:Button
                        ID="btnLearn"
                        runat="server"
                        Text="📘 Start Learning"
                        CssClass="btn custom-button"
                        CommandName="LearnTopic"
                        CommandArgument='<%# Eval("Code") %>' 
                        CausesValidation="false"/>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </section>
</asp:Content>
