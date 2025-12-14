<%@ Page Title="Missions" Language="C#" MasterPageFile="~/ParentsDashboard.Master" AutoEventWireup="true" CodeBehind="Mission.aspx.cs" Inherits="MathAppPrototype01.Mission" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    
    <link rel="shortcut icon" href="/Graphics/Favicon/Favicon2.ico" />
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />
    <style>
        :root {
            --green: #4caf50;
            --orange: #ff9800;
            --blue: #2196f3;
            --bg-light: #f9f9f9;
            --text-dark: #333;
            --text-muted: #777;
            --shadow: rgba(0, 0, 0, 0.06);
        }

        body {
            font-family: 'Segoe UI', sans-serif;
        }

        .missions-section {
            margin-top: 40px;
            padding: 0 20px;
        }

        .mission-title-main {
            font-size: 1.8rem;
            font-weight: 700;
            text-align: center;
            color: var(--text-dark);
            margin-bottom: 40px;
        }

        /* Layout for chart and mission list */
        .mission-content-wrapper {
            display: flex;
            gap: 30px;
            padding: 0 50px;
            flex-wrap: wrap;
            justify-content: center;
        }

.chart-box {
    flex: 0 0 350px;
    max-width: 350px;
    min-height: 350px;
    display: flex;
    justify-content: center;
    align-items: center;
    padding: 20px;
}


.mission-list {
    flex: 1;
    min-width: 300px;
}

        /* Mission Card */
        .mission-card {
            background-color: #fff;
            border-radius: 14px;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 4px 10px var(--shadow);
            transition: transform 0.2s ease, box-shadow 0.2s ease;
        }

            .mission-card:hover {
                transform: translateY(-4px);
                box-shadow: 0 6px 14px var(--shadow);
            }

        .mission-title {
            font-size: 1.2rem;
            font-weight: 600;
            color: var(--text-dark);
            margin-bottom: 4px;
        }

        .mission-desc {
            font-size: 0.95rem;
            color: var(--text-muted);
            margin-bottom: 12px;
        }

        /* Progress Bar */
        .progress-bar {
            background-color: #eaeaea;
            border-radius: 12px;
            height: 20px;
            overflow: hidden;
            margin-bottom: 12px;
        }

        .progress-fill {
            background: linear-gradient(90deg, #66bb6a, #43a047);
            height: 100%;
            color: #fff;
            font-size: 0.8rem;
            font-weight: 600;
            text-align: center;
            white-space: nowrap;
            transition: width 0.4s ease;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        /* Status Badge */
        .status-badge {
            display: inline-block;
            font-size: 0.85rem;
            font-weight: 600;
            padding: 6px 14px;
            border-radius: 20px;
            color: #fff;
        }

        .status-completed {
            background-color: var(--green);
        }

        .status-inprogress {
            background-color: var(--orange);
        }

        /* Claim Button (future use) */
        .claim-btn {
            margin-top: 15px;
            padding: 8px 16px;
            border: none;
            background-color: var(--blue);
            color: #fff;
            font-weight: 600;
            border-radius: 25px;
            cursor: pointer;
            transition: background-color 0.3s;
        }

            .claim-btn:hover {
                background-color: #1976d2;
            }

        /* Responsive */
        @media screen and (max-width: 768px) {
            .mission-content-wrapper {
                flex-direction: column;
                padding: 0 20px;
            }

            .mission-title {
                font-size: 1.05rem;
            }

            .progress-fill {
                font-size: 0.75rem;
            }

            .claim-btn {
                width: 100%;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="missions-section">
        <h3 class="mb-3">Daily Missions Overview</h3>
        <div class="mission-content-wrapper">
    <div class="chart-box">
<canvas id="missionsChart" style="width: 100%; height: auto; max-width: 280px;"></canvas>
    </div>

    <div class="mission-list">
        <asp:Repeater ID="rptMissions" runat="server" OnItemCommand="rptMissions_ItemCommand">
            <ItemTemplate>
                <div class="mission-card">
                    <div class="mission-title"><%# Eval("Title") %></div>
                    <div class="mission-desc"><%# Eval("Description") %></div>

                    <div class="progress-bar">
                        <div class="progress-fill" style='width:<%# Eval("ProgressPercent") %>%'>
                            <%# Eval("Progress") %> / <%# Eval("Target") %>
                        </div>
                    </div>

                    <div class="status-badge <%# Convert.ToBoolean(Eval("Completed")) ? "status-completed" : "status-inprogress" %>">
                        <%# Convert.ToBoolean(Eval("Completed")) ? "✅ Completed" : "⏳ In Progress" %>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>



    </div>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            var chartData = <%= MissionChartJson %>;

        var ctx = document.getElementById('missionsChart').getContext('2d');
        new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: chartData.labels,
                datasets: [{
                    data: chartData.data,
                    backgroundColor: ['#4caf50', '#ff9800'],
                    borderWidth: 1
                }]
            },
            options: {
                plugins: {
                    legend: {
                        position: 'bottom'
                    }
                }
            }
        });
    });
    </script>

</asp:Content>
