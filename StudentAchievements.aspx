<%@ Page Title="Achievements" Language="C#" MasterPageFile="~/ParentsDashboard.Master" AutoEventWireup="true" CodeBehind="StudentAchievements.aspx.cs" Inherits="MathAppPrototype01.StudentAchievements" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <link rel="shortcut icon" href="/Graphics/Favicon/Favicon2.ico" />
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />
    <style>
        :root {
            --bg: #ffffff;
            --card-shadow: rgba(0, 0, 0, 0.05);
            --primary: #007bff;
            --success: #4caf50;
            --warning: #ffc107;
            --danger: #f44336;
            --claimed: #cce5ff;
            --progress-height: 20px;
        }

        body {
            font-family: 'Segoe UI', sans-serif;
        }

        h2 {
            font-weight: 700;
            color: #333;
            padding-left: 10px;
        }

        .canvas {
            padding: 0 30px;
        }

        /* === Achievement Card === */
        .achievement-card {
            background-color: var(--bg);
            border-radius: 16px;
            padding: 24px;
            margin-bottom: 24px;
            box-shadow: 0 6px 14px var(--card-shadow);
            transition: transform 0.2s ease;
            position: relative;
        }

            .achievement-card:hover {
                transform: translateY(-3px);
            }

        /* === Title & Description === */
        .achievement-title {
            font-size: 1.25rem;
            font-weight: 700;
            color: #222;
            margin-bottom: 6px;
        }

        .achievement-description {
            font-size: 0.95rem;
            color: #555;
            margin-bottom: 12px;
        }

        /* === Progress Bar === */
        .progress-bar {
            width: 100%;
            background-color: #e0e0e0;
            border-radius: 10px;
            height: var(--progress-height);
            overflow: hidden;
            margin-bottom: 10px;
        }

        .progress-fill {
            height: 100%;
            background: linear-gradient(90deg, #81c784, #4caf50);
            transition: width 0.6s ease-in-out;
        }

        /* === Status Tags === */
        .status-line {
            font-size: 0.9rem;
            color: #333;
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            align-items: center;
        }

        .status-tag {
            padding: 5px 10px;
            border-radius: 999px;
            font-size: 0.75rem;
            font-weight: 600;
            display: inline-block;
        }

        .completed {
            background-color: #d4edda;
            color: #155724;
        }

        .inprogress {
            background-color: #fff3cd;
            color: #856404;
        }

        .claimed {
            background-color: #e3f2fd;
            color: #1565c0;
        }

        .not-claimed {
            background-color: #fdecea;
            color: #c62828;
        }

        /* === Chart Section === */
        #achievementCompletionChart {
            max-width: 900px;
            margin: 0 auto 30px auto;
            border-radius: 12px;
            background-color: white;
            padding: 20px;
            box-shadow: 0 4px 10px var(--card-shadow);
        }

        /* Responsive Tweaks */
        @media (max-width: 768px) {
            .canvas {
                padding: 0 15px;
            }

            .achievement-card {
                padding: 16px;
            }
        }
    </style>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <h3 class="mb-4">Achievement Completion Overview</h3>

        <div style="margin-bottom: 40px;">
            <div class="canvas">

                <div id="achievementCompletionChartContainer">
                    <canvas id="achievementCompletionChart" width="400" height="250"></canvas>
                </div>
            </div>
        </div>
        <div>
            <asp:Repeater ID="rptAchievements" runat="server">
                <ItemTemplate>
                    <div class="achievement-card">
                        <div class="achievement-title"><%# Eval("Title") %></div>
                        <div class="achievement-description"><%# Eval("Description") %></div>

                        <div class="progress-bar">
                            <div class="progress-fill" style="width: <%# Eval("ProgressPercent") %>%"></div>
                        </div>

                        <div class="status-line">
                            <span>Progress: <%# Eval("CurrentProgress") %> / <%# Eval("Goal") %></span>

                            <%# Convert.ToBoolean(Eval("Completed")) 
                    ? "<span class='status-tag completed'>✅ Completed</span>" 
                    : "<span class='status-tag inprogress'>⏳ In Progress</span>" %>

                            <%# Convert.ToBoolean(Eval("RewardClaimed")) 
                    ? "<span class='status-tag claimed'>🎁 Claimed</span>" 
                    : "<span class='status-tag not-claimed'>❌ Not Claimed</span>" %>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

    </div>

    <script>
        document.addEventListener('DOMContentLoaded', () => {
            document.querySelectorAll('.progress-fill').forEach(bar => {
                const target = bar.style.width;
                bar.style.width = '0%';
                setTimeout(() => {
                    bar.style.width = target;
                }, 100);
            });
        });
    </script>
    <script>
        document.addEventListener('DOMContentLoaded', () => {
            const chartData = JSON.parse('<%= ChartDataJson %>'); // ✅ safer
            console.log("Chart Data:", chartData); // See what's actually passed

            const ctx = document.getElementById('achievementCompletionChart').getContext('2d');

            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: chartData.labels,
                    datasets: [{
                        label: 'Achievement Stats',
                        data: chartData.data,
                        backgroundColor: [
                            '#4caf50',
                            '#ffc107',
                            '#2196f3'
                        ]
                    }]
                },
                options: {
                    responsive: true,
                    plugins: {
                        legend: {
                            display: false
                        }
                    }
                }
            });
        });
    </script>


</asp:Content>
