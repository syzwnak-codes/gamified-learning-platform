<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="Learn.aspx.cs" Inherits="MathAppPrototype01.Learn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .learn-body {
            /*background-image: url('/Graphics/Backgrounds/WhiteGrayRandomBg.jpg') !important;*/
            background-size: auto; /* Scales the image to cover the whole page */
            background-repeat: no-repeat;
            background-attachment: fixed; /* Optional: keeps background fixed while scrolling */
            background-position: center center;
            background-blend-mode: luminosity;
        }

        .header {
            border: 1px solid #e2e6ea;
            border-radius: 16px;
            padding: 1.75rem;
            background-color: wheat;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.04);
            transition: all 0.25s ease-in-out;
            gap: 20px;
        }

            .header a {
                color: black;
                font-weight: bold;
                border: 1px solid #9fb3b5;
                background: white;
                text-decoration: none;
                padding: 0.3rem 1rem;
                border-radius: 0.5rem;
                transition: background-color 0.2s;
                margin-bottom: 0.3rem !important;
            }

                .header a:hover {
                    background: #c1d9dc;
                }

        .level-path {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 2rem; /* consistent spacing */
        }

        .level-row {
            height: 100px; /* consistent vertical space */
            position: relative;
            width: 100%;
            display: flex;
            justify-content: center;
        }

        .level-node {
            width: 110px;
            height: 80px;
            border-radius: 50%;
            background-color: #c1d9dc;
            color: black;
            font-size: 0.9rem;
            border: none;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: transform 0.2s;
            z-index: 1;
            position: absolute;
            text-align: center;
            padding: 0.5rem;
            line-height: 1.1;
            word-wrap: break-word;
            white-space: normal;
        }

            .level-node:hover {
                border: 1px solid #9fb3b5;
            }

            /* Completed Level */
            .level-node.completed {
                background-color: #a3d9a5; /* soft green */
                color: white;
                position: absolute;
            }

                .level-node.completed::after {
                    content: "✔";
                    font-size: 1.5rem;
                    color: white;
                    position: absolute;
                }

            /* Next Level (unlocked and ready to attempt) */
            .level-node.next {
                background-color: #fdd835; /* bright yellow */
                color: black;
                box-shadow: 0 0 10px rgba(253, 216, 53, 0.6);
                transform: scale(1.05);
                z-index: 2;
            }

            /* Disabled Level */
            .level-node.disabled {
                background-color: #e0e0e0;
                color: #aaa;
                cursor: not-allowed;
                opacity: 0.6;
                pointer-events: none;
            }


        .level-row:nth-child(4n+1) .level-wrapper {
            transform: translateX(-80px);
        }

        .level-row:nth-child(4n+2) .level-wrapper {
            transform: translateX(0px);
        }

        .level-row:nth-child(4n+3) .level-wrapper {
            transform: translateX(80px);
        }

        .level-row:nth-child(4n+4) .level-wrapper {
            transform: translateX(0px);
        }


        @keyframes pulse-glow {
            0% {
                box-shadow: 0 0 0 0 rgba(253, 216, 53, 0.7);
            }

            70% {
                box-shadow: 0 0 0 10px rgba(253, 216, 53, 0);
            }

            100% {
                box-shadow: 0 0 0 0 rgba(253, 216, 53, 0);
            }
        }

        .level-node.next {
            background-color: #fdd835;
            color: black;
            animation: pulse-glow 1.5s infinite;
            transform: scale(1.05);
            border: 2px solid #fbc02d;
            z-index: 2;
        }

        .level-score {
            margin-top: -25px;
            font-size: 0.85rem;
            color: #666;
        }


        .level-wrapper {
            display: flex;
            flex-direction: column;
            align-items: center;
            position: absolute;
        }

        /*@media (max-width: 576px) {
            .level-node {
                position: static;
                transform: none !important;
            }

            .level-row {
                height: auto;
                justify-content: center;
            }
        }*/
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="learn-body" style="min-height: 100vh;">
        <div class="container py-4">
            <!-- Title Card -->
            <div class="mb-4">
                <div class="header card-body d-flex justify-content-between align-items-center">
                    <a href="Topics.aspx" class="btn mb-0">&larr;</a>
                    <h5 class="mb-0">
                        <asp:Label ID="lblTitle" runat="server" />
                    </h5>
                    <div style="width: 60px;"></div>
                    <!-- Empty div to balance flex layout -->
                </div>
            </div>

            <!-- Wavy Levels -->
            <div class="level-path">
                <asp:Repeater ID="rptLevels" runat="server">
                    <ItemTemplate>
                        <div class="level-row text-center">
                            <div class="level-wrapper">
                                <asp:Button
                                    ID="btnLevel"
                                    runat="server"
                                    Text='<%# Eval("Label") %>'
                                    CssClass='<%# "level-node " + 
                    ((bool)Eval("Completed") ? "completed" : 
                     ((bool)Eval("IsEnabled") ? "next" : "disabled")) %>'
                                    CommandArgument='<%# Eval("SetCode") %>'
                                    OnClick="btnLevel_Click" />

                                <div class="level-score">
                                    <%# (Convert.ToInt32(Eval("HighestScore")) * 10).ToString() + " %" %>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>

                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
