<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuizResult.aspx.cs" Inherits="MathAppPrototype01.QuizResult" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Quiz Results</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background-color: #f2f6fc;
            font-family: 'Segoe UI', sans-serif;
        }

        .result-card {
            max-width: 840px;
            margin: 2rem auto;
            border-radius: 1rem;
        }

        .result-header {
            text-align: center;
            padding: 2rem;
            background: linear-gradient(135deg, #6f42c1, #6610f2);
            color: white;
            border-top-left-radius: 1rem;
            border-top-right-radius: 1rem;
        }

            .result-header h2 {
                font-size: 2.2rem;
                font-weight: bold;
            }

        .summary-label {
            font-size: 1.2rem;
            background-color: #e7f1ff;
            padding: 1rem;
            border-radius: 0.75rem;
            margin-bottom: 1.5rem;
        }

        .question-card {
            background-color: white;
            border: 1px solid #ddd;
            border-radius: 0.75rem;
            padding: 1rem 1.25rem;
            margin-bottom: 1rem;
            box-shadow: 0 1px 6px rgba(0, 0, 0, 0.05);
        }

        .question-text {
            font-weight: 600;
            margin-bottom: 0.5rem;
        }

        .correct {
            color: #198754;
            font-weight: bold;
        }

        .incorrect {
            color: #dc3545;
            font-weight: bold;
        }

        .answer-line {
            margin-left: 1rem;
        }

        .back-btn {
            margin-top: 2rem;
        }

        .icon {
            font-size: 1.3rem;
            vertical-align: middle;
            margin-right: 0.4rem;
        }

                .custom-button {
            color: black;
            background: #c1d9dc;
            text-decoration: none;
            padding: 0.3rem 1rem;
            transition: background-color 0.2s;
            padding: 15px;
            font-size: 1.1rem;
            border-radius: 15px;
            border: 2px solid #9fb3b5;
        }

            .custom-button:hover {
                background: #9fb3b5;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="card result-card shadow">
                <!-- Header -->
                <div class="result-header">
                    <h2>🎉 Quiz Results</h2>
                    <p class="lead">Here’s how you did!</p>
                </div>

                <!-- Body -->
                <div class="card-body">

                    <!-- Summary -->
                    <asp:Label ID="lblSummary" runat="server" CssClass="summary-label d-block text-center" />

                    <!-- Questions & Answers -->
                    <div>
                        <asp:Literal ID="litAllResults" runat="server" />
                    </div>

                    <!-- Back Button -->
                    <div class="text-center back-btn">
                        <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" Text="Back to Learn" CssClass="custom-button" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
