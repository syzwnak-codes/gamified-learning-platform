using System;
using System.Collections.Generic;
using System.Web.UI;

namespace MathAppPrototype01
{
    public partial class QuizResult : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserCode"] == null) Response.Redirect("Login.aspx");

            if (!IsPostBack)
            {
                int correct = (int)(Session["QuizResultCorrect"] ?? 0);
                int total = (int)(Session["QuizResultTotal"] ?? 0);
                int points = (int)(Session["QuizResultPoints"] ?? 0);
                var questions = Session["QuizResultQuestions"] as List<QuizQuestion> ?? new List<QuizQuestion>();

                double percentage = total > 0 ? ((double)correct / total) * 100 : 0;
                lblSummary.Text = $"You got {correct} out of {total} questions correct. Points earned: {points}.<br/>Accuracy: {percentage:F1}%";

                litAllResults.Text = RenderQuestionCards(questions);

                string backUrl = Session["QuizReferrer"].ToString();
                if (backUrl == "learn")
                {
                    btnBack.Text = "Back to Learn";
                }
                else if (backUrl == "league")
                {
                    btnBack.Text = "Back to League";
                }
            }
        }

        private string RenderQuestionCards(List<QuizQuestion> questions)
        {
            string html = "";

            foreach (var q in questions)
            {
                bool isCorrect = q.SelectedAnswer == q.CorrectAnswer;
                string cardBorder = isCorrect ? "border-success" : "border-danger";
                string icon = isCorrect
                    ? "<img src='Graphics/Icons/CorrectFull.png' alt='Correct' style='height: 24px;' />"
                    : "<img src='Graphics/Icons/WrongFull.png' alt='Wrong' style='height: 24px;' />";
                string cardHeaderText = isCorrect ? "Correct" : "Incorrect";

                html += $@"
                        <div class='card shadow-sm mb-4 {cardBorder}' style='border-width: 2px; border-radius: 1rem;'>
                          <div class='card-header d-flex align-items-center justify-content-between bg-light fw-bold'>
                            <span>{icon} {cardHeaderText}</span>
                            <span class='badge bg-secondary'>Question</span>
                          </div>
                          <div class='card-body'>
                            <p class='card-text mb-3'><strong>Q:</strong> {q.Question}</p>
                            <div class='list-group'>";

                                        html += RenderOption("A", q.AnswerA, q.SelectedAnswer, q.CorrectAnswer);
                                        html += RenderOption("B", q.AnswerB, q.SelectedAnswer, q.CorrectAnswer);
                                        html += RenderOption("C", q.AnswerC, q.SelectedAnswer, q.CorrectAnswer);
                                        html += RenderOption("D", q.AnswerD, q.SelectedAnswer, q.CorrectAnswer);

                                        html += @"
                            </div>
                          </div>
                        </div>";
            }

            return html;
        }

        private string RenderOption(string letter, string text, string selected, string correct)
        {
            bool isCorrect = letter == correct;
            bool isSelected = letter == selected;

            string optionClass = "list-group-item list-group-item-action d-flex justify-content-between align-items-center";

            if (isCorrect && isSelected)
            {
                optionClass += " list-group-item-success fw-bold"; // Correct & selected
            }
            else if (isCorrect)
            {
                optionClass += " list-group-item-success"; // Correct but not selected
            }
            else if (isSelected)
            {
                optionClass += " list-group-item-danger"; // Selected but wrong
            }

            string badge = "";
            if (isCorrect) badge += "<span class='badge bg-success'>Correct</span>";
            if (isSelected) badge += "<span class='badge bg-primary ms-2'>Your Pick</span>";

            return $@"
                    <div class='{optionClass}' style='border-radius: 0.5rem;'>
                        <span>({letter}) {text}</span>
                        <span>{badge}</span>
                    </div>";
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            string backUrl = Session["QuizReferrer"].ToString();
            if (backUrl == "learn")
            {
                Response.Redirect("Learn.aspx");
            }
            else if (backUrl == "league")
            {
                Response.Redirect("League.aspx");
            }
        }
    }
}
