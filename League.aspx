<%@ Page Title="League" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="League.aspx.cs" Inherits="MathAppPrototype01.League" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .league-card {
            background-color: #ffffff;
            border-radius: 15px;
            padding: 20px;
            margin-bottom: 30px;
            border: 1px solid #e0e0e0;
            transition: 0.2s ease;
        }

            .league-card:hover {
                background-color: #f9fafb;
                box-shadow: 0 4px 10px rgba(0, 0, 0, 0.05);
            }

        .league-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
            flex-direction: column;
            gap: 20px;
            padding: 30px;
        }

        .quiz-btn {
            padding: 10px 20px;
            background-color: #c53a3a;
            color: white;
            font-weight: bold;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: background 0.2s ease;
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

        .quiz-btn.pulse {
            animation: pulse-glow 1.5s infinite;
            background-color: #fdd835 !important; /* Optional: match other pulse color */
            color: black;
            transform: scale(1.05);
            border: 2px solid #fbc02d;
        }


        .quiz-btn:hover {
            background-color: #e0a800;
        }

        .leaderboard-table {
            width: 100%;
            border-collapse: collapse;
        }

            .leaderboard-table th,
            .leaderboard-table td {
                padding: 14px;
                text-align: left;
                border-bottom: 1px solid #f0f0f0;
            }

            .leaderboard-table th {
                background-color: #fafafa;
                font-weight: bold;
            }

        .leaderboard-row:hover {
            background-color: #f9f9f9;
        }

        .rank-badge {
            font-weight: bold;
            font-size: 1rem;
        }

        .top1 {
            color: gold;
        }

        .top2 {
            color: silver;
        }

        .top3 {
            color: #cd7f32;
        }

        .student-profile {
            display: flex;
            align-items: center;
            gap: 12px;
        }

            .student-profile img {
                width: 40px;
                height: 40px;
                border-radius: 50%;
                object-fit: cover;
                border: 2px solid #ddd;
            }

        .highlight-row {
            background-color: #fff8dc !important; /* light golden yellow */
            font-weight: bold;
            box-shadow: inset 0 0 0 9999px rgba(255, 215, 0, 0.1);
            border-left: 4px solid #ffc107;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="league-card shadow-sm">

        <div class="league-header">
            <div>
                <h5 class="fw-bold mb-1">League Leaderboard</h5>
            </div>
            <div class="d-flex flex-column align-items-center">
                <small class="text-muted">Current League ends in:</small>
                <span id="countdown" class="fw-semibold text-primary mt-1">3 Days 18h 35m 20s</span>
            </div>
            <asp:Button ID="btnTakeQuiz" runat="server" Text="Answer League Question" CssClass="quiz-btn pulse" OnClick="btnTakeQuiz_Click" />
        </div>

        <asp:GridView ID="gvLeaderboard" runat="server" CssClass="leaderboard-table" AutoGenerateColumns="False" OnRowDataBound="gvLeaderboard_RowDataBound" ShowHeader="true" GridLines="None">
            <Columns>
                <asp:TemplateField HeaderText="Rank">
                    <ItemTemplate>
                        <span class='rank-badge <%# Eval("Rank").ToString() == "1" ? "top1" : Eval("Rank").ToString() == "2" ? "top2" : Eval("Rank").ToString() == "3" ? "top3" : "" %>'>
                            <%# Eval("Rank") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Student">
                    <ItemTemplate>
                        <div class="student-profile">
                            <img src='<%# Eval("ProfilePicture") %>' alt="Profile" />
                            <span><%# Eval("Username") %></span>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="ExpPoints" HeaderText="EXP Points" />
            </Columns>
        </asp:GridView>
    </div>
   <script>
       function getNextMondayMidnight(fromDate) {
           const date = new Date(fromDate);
           const day = date.getDay();
           const diffToMonday = (8 - day) % 7 || 7;
           date.setDate(date.getDate() + diffToMonday);
           date.setHours(0, 0, 0, 0);
           return date;
       }

       window.addEventListener("DOMContentLoaded", function () {
           const countdownEl = document.getElementById("countdown");

           // Use server-passed value or fallback to JS
           let nextReset = typeof leagueResetTime !== "undefined"
               ? new Date(leagueResetTime)
               : getNextMondayMidnight(new Date());

           function updateCountdown() {
               const now = new Date();
               if (now >= nextReset) {
                   nextReset = getNextMondayMidnight(now);
               }

               const distance = nextReset - now;
               if (distance <= 0) {
                   countdownEl.textContent = "League reset!";
                   return;
               }

               const days = Math.floor(distance / (1000 * 60 * 60 * 24));
               const hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
               const minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
               const seconds = Math.floor((distance % (1000 * 60)) / 1000);

               countdownEl.textContent = `${days} Days ${hours}h ${minutes}m ${seconds}s`;
           }

           updateCountdown();
           setInterval(updateCountdown, 1000);
       });
   </script>
</asp:Content>
