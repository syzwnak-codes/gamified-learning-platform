<%@ Page Title="Quiz Progress" Language="C#" MasterPageFile="~/ParentsDashboard.Master" AutoEventWireup="true" CodeBehind="QuizProgress.aspx.cs" Inherits="MathAppPrototype01.QuizProgress" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    
    <link rel="shortcut icon" href="/Graphics/Favicon/Favicon2.ico" />
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />
<style>
    :root {
    --green: #4caf50;
    --orange: #ff9800;
    --light-gray: #f8f9fa;
    --border-color: #e0e0e0;
    --text-color: #333;
    --shadow: rgba(0, 0, 0, 0.05);
}

body {
    font-family: 'Segoe UI', sans-serif;
}

.quiz-section {
    margin: 40px 0;
    padding: 0 20px;
}

.quiz-title {
    font-size: 1.75rem;
    font-weight: 700;
    color: var(--text-color);
    margin-bottom: 24px;
}

/* === Chart Container === */
.canvas {
    max-width: 800px;
    margin: 0 auto;
    background-color: white;
    padding: 20px;
    border-radius: 14px;
    box-shadow: 0 4px 10px var(--shadow);
}

/* === Table Styling === */
.quiz-table {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0;
    margin-top: 20px;
    border-radius: 12px;
    overflow: hidden;
    box-shadow: 0 4px 10px var(--shadow);
    background-color: white;
}

.quiz-table th, .quiz-table td {
    padding: 16px 18px;
    text-align: center;
    font-size: 0.95rem;
}

.quiz-table th {
    background-color: var(--light-gray);
    font-weight: 600;
    color: var(--text-color);
    border-bottom: 2px solid var(--border-color);
}

.quiz-table tr:nth-child(even) td {
    background-color: #fcfcfc;
}

.quiz-table tr:hover td {
    background-color: #f1f1f1;
    transition: background-color 0.2s;
}

/* === Status Badges === */
.status-badge {
    display: inline-block;
    padding: 6px 12px;
    border-radius: 20px;
    font-size: 0.8rem;
    font-weight: 600;
    color: white;
}

.status-complete {
    background-color: var(--green);
}

.status-inprogress {
    background-color: var(--orange);
}

/* === Mobile Responsive === */
@media screen and (max-width: 768px) {
    .quiz-table th, .quiz-table td {
        padding: 10px 6px;
        font-size: 0.85rem;
    }

    .canvas {
        padding: 15px;
    }

    .quiz-title {
        font-size: 1.4rem;
    }
}

</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="quiz-section">
    <h3 class="mb-4">Quiz Progress Overview</h3>
    <div style="margin-bottom: 30px;">
    <canvas id="quizProgressChart" class="canvas" width="400" height="250"></canvas>
</div>

    <asp:GridView ID="gvQuizProgress" runat="server" AutoGenerateColumns="False" CssClass="quiz-table" EmptyDataText="No quiz data found.">
        <Columns>
            <asp:BoundField HeaderText="Topic" DataField="TopicCode" />
            <asp:BoundField HeaderText="Set" DataField="SetCode" />
            <asp:BoundField HeaderText="Score (%)" DataField="HighestScore" />
            <asp:TemplateField HeaderText="Status">
                <ItemTemplate>
                    <span class='status-badge <%# Convert.ToBoolean(Eval("Completed")) ? "status-complete" : "status-inprogress" %>'>
                        <%# Convert.ToBoolean(Eval("Completed")) ? "Completed" : "In Progress" %>
                    </span>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Last Attempt" DataField="LastUpdated" DataFormatString="{0:dd MMM yyyy}" />
        </Columns>
    </asp:GridView>
</div>
    <script>
    document.addEventListener('DOMContentLoaded', () => {
        const chartData = JSON.parse('<%= QuizChartDataJson %>');

        const ctx = document.getElementById('quizProgressChart').getContext('2d');

        new Chart(ctx, {
            type: 'bar',
            data: {
                labels: chartData.labels,
                datasets: [{
                    label: 'Highest Score by Topic',
                    data: chartData.data,
                    backgroundColor: '#4caf50'
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: {
                        beginAtZero: true,
                        max: 100
                    }
                },
                plugins: {
                    legend: {
                        display: false
                    },
                    tooltip: {
                        callbacks: {
                            label: context => context.raw + '%'
                        }
                    }
                }
            }
        });
    });
    </script>

</asp:Content>
