<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Quiz.aspx.cs" Inherits="MathAppPrototype01.Quiz" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sekolah - Quiz</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background-color: white;
            font-family: 'Segoe UI', sans-serif;
        }

        .quiz-container {
            max-width: 800px;
            margin: 40px auto;
            /*background-color: #fff;*/
            border-radius: 20px;
            padding: 30px;
            /*box-shadow: 0 0 10px rgba(0,0,0,0.08);*/
            display: flex;
            flex-direction: column;
            height: 85vh;
            min-height: 85vh;
            justify-content: space-between;
        }

        .quiz-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
        }

        .progress {
            border-radius: 8px;
            background-color: #e0e0e0;
            flex-grow: 1;
        }

.progress-bar-inner {
    height: 100%;
    background-color: #4caf50;
    color: white;
    text-align: center;
    white-space: nowrap;
    line-height: 20px;
    transition: width 0.5s ease-in-out;
    font-size: 0.85rem;
    font-weight: 600;
}


        .quiz-content {
            display: flex;
            align-items: center; /* This vertically centers the children */
        }

        .question {
            font-size: 1.3rem;
            font-weight: 600;
            width: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            text-align: center;
            height: 100%; /* optional if needed */
            padding: 20px;
            margin: 10px;
            border: 2px solid #9fb3b5;
            border-radius: 15px;
        }

        .answer {
            width: 50%;
            height: 100%;
        }

        .quiz-footer {
            margin-top: auto;
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding-top: 20px;
            border-top: 1px solid #e0e0e0;
        }

        .feedback-label {
            font-weight: 500;
            font-size: 1.2rem;
            align-content: center;
        }

        .back-btn {
            font-size: 1.5rem;
            text-decoration: none;
            color: #ff5252;
            font-weight: bold;
            background: none;
            border: none;
        }

        .custom-button-selected {
            color: black;
            font-weight: bold;
            background: #c1d9dc !important;
            border: 2px solid #9fb3b5;
            text-decoration: none;
            padding: 15px;
            border-radius: 15px;
            transition: background-color 0.2s;
        }

        .custom-button {
            color: black;
            background: white;
            text-decoration: none;
            padding: 0.3rem 1rem;
            transition: background-color 0.2s;
            padding: 15px;
            font-size: 1.1rem;
            border-radius: 15px;
            border: 2px solid #9fb3b5;
        }

            .custom-button:hover {
                background: #c1d9dc;
            }

        .custom-button-action {
            color: black;
            font-weight: bold;
            background: #c1d9dc;
            border: 2px solid #9fb3b5;
            text-decoration: none;
            padding: 0.3rem 1rem;
            border-radius: 0.5rem;
            transition: background-color 0.2s;
            padding: 15px;
        }

            .custom-button-action:hover {
                border: 2px solid #9fb3b5;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div id="divQuiz" class="quiz-container" runat="server">

            <!-- Header: Back and Progress -->
            <div class="quiz-header mb-3">
                <asp:Button ID="btnClose" runat="server" OnClick="btnClose_Click" Text="✕" CssClass="back-btn"/>
                <div class="progress w-100 ms-3">
                    <asp:Literal ID="progressBar" runat="server" />
                </div>
            </div>
            <div class="quiz-content">
                <!-- Question -->
                <div class="question">
                    <div class=" question-card text-center">
                        <asp:Label ID="lblQuestion" runat="server" />
                    </div>
                </div>

                <!-- Answer Options -->
                <div class="answer d-grid gap-3">
                    <asp:Button ID="btnAnswer1" runat="server"
                        CssClass='<%# GetAnswerButtonClass("A") %>'
                        CommandArgument="A" OnClick="Answer_Click" />

                    <asp:Button ID="btnAnswer2" runat="server"
                        CssClass='<%# GetAnswerButtonClass("B") %>'
                        CommandArgument="B" OnClick="Answer_Click" />

                    <asp:Button ID="btnAnswer3" runat="server"
                        CssClass='<%# GetAnswerButtonClass("C") %>'
                        CommandArgument="C" OnClick="Answer_Click" />

                    <asp:Button ID="btnAnswer4" runat="server"
                        CssClass='<%# GetAnswerButtonClass("D") %>'
                        CommandArgument="D" OnClick="Answer_Click" />

                    <asp:HiddenField ID="hfSelectedAnswer" runat="server" />
                </div>
            </div>

            <!-- Footer: Feedback + Actions -->
            <div class="quiz-footer mt-4">
                <div class="d-flex gap-2" style="height: 50px;">
                    <img id="imgFeedback" src="~/Graphics/Icons/CorrectFull.png" runat="server" />
                <asp:Label ID="lblFeedback" runat="server" CssClass="feedback-label text-success" />
                </div>
                <div class="d-flex gap-2">
                    <asp:Button ID="btnUseHint" runat="server" Text="Use Hint"
    CssClass="btn custom-button-hint mt-2"
    OnClick="btnUseHint_Click" />

                    <asp:Button ID="btnCheck" runat="server" Text="Check" CssClass="btn custom-button-action px-4" OnClick="btnCheck_Click" />
                    <asp:Button ID="btnContinue" runat="server" Text="Continue" CssClass="btn custom-button-action px-4" OnClick="btnContinue_Click" Visible="false" />
                </div>
            </div>

        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        int currentQuestionIndex = ...; // current index
int totalQuestions = ...;       // total number of questions
int percent = (int)((double)currentQuestionIndex / totalQuestions * 100);

        progressBar.Text = $@"
        <div class='progress-bar-inner' style='width:{percent}%'>
            {percent}%
        </div>";

    </script>
</body>
</html>

