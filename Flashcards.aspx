<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="Flashcards.aspx.cs" Inherits="MathAppPrototype01.Flashcards" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        #flashcard-container {
            width: 100%;
            max-width: 480px;
            height: 300px;
            margin: 2rem auto;
            perspective: 1200px;
        }

        .flashcard-inner {
            position: relative;
            width: 100%;
            height: 100%;
            text-align: center;
            transition: transform 0.8s cubic-bezier(0.68, -0.55, 0.27, 1.55);
            transform-style: preserve-3d;
            border-radius: 1.5rem;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.08);
            background: #ffffff;
            border: 1px solid #9fb3b5;
        }

        .flashcard.flipped .flashcard-inner {
            transform: rotateY(180deg);
        }

        .flashcard-front, .flashcard-back {
            position: absolute;
            width: 100%;
            height: 100%;
            backface-visibility: hidden;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            font-size: 1.25rem;
            font-weight: 500;
            padding: 2rem;
            border-radius: 1.5rem;
            transition: background-color 0.3s ease;
        }

        .flashcard-front {
            background-color: #f0f4f8;
            color: #333;
        }

        .flashcard-back {
            background-color: #dff8eb;
            color: #205e3c;
            transform: rotateY(180deg);
        }

        .btn-next {
            margin-top: 1rem;
        }

                .btn-next {
            color: black;
            font-weight: bold;
            border: 1px solid #9fb3b5;
            background: #c1d9dc;
            text-decoration: none;
            padding: 0.3rem 1rem;
            border-radius: 0.5rem;
            transition: background-color 0.2s;
        }

            .btn-next:hover {
                background: #9fb3b5;
            }

        .progress-info {
            text-align: center;
            font-size: 0.95rem;
            color: #666;
            margin-bottom: 1rem;
        }

        .card-title {
            font-size: 1.25rem;
            font-weight: bold;
            margin: 7px !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-4" style="height: 100%; display: flex; flex-flow: column;">
        <div class="card mb-4 shadow-sm rounded-4">
            <div class="card-body text-center">
                <a href="Revision.aspx" class="btn btn-outline-secondary float-start">✕</a>
                <h2 class="card-title mb-0">
                    <asp:Label ID="lblTitle" runat="server" /></h2>
            </div>
        </div>

        <!-- Flashcard Progress -->
        <div class="progress-info" id="progressIndicator">Flashcard 1 / ?</div>

        <!-- Flashcard -->
        <div id="flashcard-container" class="flashcard" onclick="flipCard()">
            <div class="flashcard-inner">
                <div class="flashcard-front" id="flashcard-question">
                    Click to show answer
                </div>
                <div class="flashcard-back" id="flashcard-answer">
                    Answer will appear here.
                </div>
            </div>
        </div>

        <!-- Next Button -->
        <div class="text-center">
            <button class="btn btn-next" type="button" onclick="showNextCard()">Next Flashcard</button>
        </div>
    </div>

    <script type="text/javascript">
        let flashcards = <%= FlashcardsJson %>;
    </script>

<script>
    let currentIndex = 0;
    let isFlipped = false;

    function showCard() {
        const flashcard = document.getElementById("flashcard-container");
        const questionEl = document.getElementById("flashcard-question");
        const answerEl = document.getElementById("flashcard-answer");
        const progressIndicator = document.getElementById("progressIndicator");

        if (!flashcard || !questionEl || !answerEl || !progressIndicator) return;

        isFlipped = false;
        flashcard.classList.remove("flipped");

        if (!flashcards || flashcards.length === 0) {
            questionEl.innerHTML = "No flashcards available.";
            answerEl.innerHTML = "";
            progressIndicator.innerHTML = "";
            return;
        }

        const current = flashcards[currentIndex];
        questionEl.innerHTML = `<strong>Q:</strong> ${current.Question}`;
        answerEl.innerHTML = `<strong>A:</strong> ${current.Answer}`;
        progressIndicator.innerHTML = `Flashcard ${currentIndex + 1} / ${flashcards.length}`;
    }

    function flipCard() {
        isFlipped = !isFlipped;
        document.getElementById("flashcard-container").classList.toggle("flipped", isFlipped);
    }

    function showNextCard() {
        currentIndex = (currentIndex + 1) % flashcards.length;
        showCard();
    }

    document.addEventListener("DOMContentLoaded", function () {
        showCard();
    });
</script>
</asp:Content>
