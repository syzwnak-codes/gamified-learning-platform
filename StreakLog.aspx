<%@ Page Title="Streak Log" Language="C#" MasterPageFile="~/ParentsDashboard.Master" AutoEventWireup="true" CodeBehind="StreakLog.aspx.cs" Inherits="MathAppPrototype01.StreakLog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- FullCalendar CSS -->
<link href="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.10/index.global.min.css" rel="stylesheet" />
<!-- FullCalendar JS -->
<script src="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.10/index.global.min.js"></script>
    
    <link rel="shortcut icon" href="/Graphics/Favicon/Favicon2.ico" />
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />
<style>
    :root {
    --green: #2e7d32;
    --red: #c62828;
    --bg-green: #e6f9ed;
    --bg-red: #ffe6e6;
    --light-gray: #f8f9fa;
    --shadow: rgba(0, 0, 0, 0.05);
    --text: #333;
}

body {
    font-family: 'Segoe UI', sans-serif;
}

.streak-section {
    margin: 40px 0;
    padding: 0 20px;
}

.streak-title {
    font-size: 1.75rem;
    font-weight: 700;
    color: var(--text);
    margin-bottom: 30px;
    text-align: center;
}

/* === Calendar Box === */
#calendar {
    background-color: white;
    border-radius: 16px;
    padding: 20px;
    box-shadow: 0 4px 12px var(--shadow);
    max-width: 900px;
    margin: 0 auto 40px;
}

/* === Table Styling (if used) === */
.streak-table {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0;
    border-radius: 14px;
    overflow: hidden;
    box-shadow: 0 4px 10px var(--shadow);
    background-color: white;
    margin-top: 20px;
}

.streak-table th, .streak-table td {
    padding: 16px 18px;
    text-align: center;
    font-size: 0.95rem;
}

.streak-table th {
    background-color: var(--light-gray);
    font-weight: 600;
    border-bottom: 2px solid #e0e0e0;
}

.streak-table tr:nth-child(even) td {
    background-color: #fcfcfc;
}

.streak-table tr:hover td {
    background-color: #f1f1f1;
    transition: background-color 0.2s;
}

/* === Status Badges === */
.streak-ok, .streak-broken {
    font-size: 0.85rem;
    font-weight: 600;
    padding: 6px 14px;
    border-radius: 20px;
    display: inline-block;
}

.streak-ok {
    background-color: var(--bg-green);
    color: var(--green);
}

.streak-broken {
    background-color: var(--bg-red);
    color: var(--red);
}

/* === Mobile Friendly === */
@media screen and (max-width: 768px) {
    .streak-title {
        font-size: 1.4rem;
    }

    .streak-table th, .streak-table td {
        padding: 10px;
        font-size: 0.9rem;
    }

    #calendar {
        padding: 15px;
    }
}

</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="streak-section">
    <h3 class="mb-4">Streak Log Overview</h3>
    <div id="calendar" style="max-width: 900px; margin: 0 auto;"></div>
</div>
    <script>
    document.addEventListener('DOMContentLoaded', function () {
        var calendarEl = document.getElementById('calendar');
        var calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,listMonth'
            },
            views: {
                listMonth: {
                    buttonText: 'List',
                    displayEventTime: false,
                    allDaySlot: true
                }
            },
            events: <%= StreakJson %>,
    noEventsContent: 'No streak logs this month',
    eventDidMount: function (info) {
        if (info.view.type === 'listMonth') {
            info.el.style.backgroundColor = info.event.backgroundColor || info.event.color;
            info.el.style.color = 'white';
            info.el.style.borderRadius = '5px';
        }
    }
});


        calendar.render();
    });
    </script>


</asp:Content>
