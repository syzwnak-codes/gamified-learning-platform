<%@ Page Title="Overview" Language="C#" MasterPageFile="~/ParentsDashboard.Master" AutoEventWireup="true" CodeBehind="Overview.aspx.cs" Inherits="MathAppPrototype01.Overview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <link rel="shortcut icon" href="/Graphics/Favicon/Favicon2.ico" />
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />
    <style>
        :root {
            --card-bg: #ffffff;
            --card-shadow: rgba(0, 0, 0, 0.05);
            --primary: #007bff;
            --accent: #4caf50;
            --light-gray: #f1f3f5;
        }

        .summary-card {
            background-color: var(--card-bg);
            border-radius: 12px;
            padding: 24px;
            margin-bottom: 24px;
            box-shadow: 0 4px 10px var(--card-shadow);
            transition: box-shadow 0.2s ease;
        }

            .summary-card:hover {
                box-shadow: 0 6px 16px rgba(0, 0, 0, 0.1);
            }

        .student-info {
            display: flex;
            align-items: center;
            gap: 20px;
        }

            .student-info img {
                width: 80px;
                height: 80px;
                border-radius: 50%;
            }

            .student-info h2 {
                margin: 0;
                font-size: 1.5rem;
            }

            .student-info p {
                margin: 4px 0;
                font-size: 0.95rem;
                color: #666;
            }

        .stats {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
            gap: 24px;
        }

        .stat-item {
            background-color: var(--light-gray);
            padding: 16px;
            border-radius: 10px;
            text-align: center;
        }

            .stat-item h4 {
                margin: 0;
                font-size: 0.95rem;
                color: #555;
            }

            .stat-item h3 {
                margin-top: 8px;
                font-size: 1.4rem;
                color: #111;
            }

        .section-title {
            font-size: 1.2rem;
            font-weight: 600;
            margin-bottom: 16px;
            color: #333;
        }

        .quiz-progress-item {
            margin-bottom: 20px;
        }

        .quiz-title {
            font-weight: 600;
            margin-bottom: 4px;
        }

        .progress-bar {
            width: 100%;
            background-color: #e0e0e0;
            border-radius: 6px;
            overflow: hidden;
            height: 18px;
            margin-bottom: 6px;
        }

        .progress-fill {
            height: 100%;
            background-color: var(--accent);
            transition: width 0.5s ease-in-out;
        }

        .score-label {
            font-size: 0.9rem;
            color: #444;
        }

        .delete-btn{
            background: #ff9f9f;
        }

        .delete-btn:hover{
                        background: #de6565;

        }

        .no-quiz-message {
    padding: 10px;
    color: #888;
    font-style: italic;
}


    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="summary-card d-flex flex-row justify-content-sm-between">
        <div class="student-info">
            <asp:Image ID="imgProfile" runat="server" />
            <div>
                <h2>
                    <asp:Label ID="lblStudentName" runat="server" Text="Student Name" /></h2>
                <p>Username:
                    <asp:Label ID="lblUsername" runat="server" /></p>
                <p>Last Active:
                    <asp:Label ID="lblLastActive" runat="server" /></p>
            </div>
        </div>
        <div class="d-flex flex-column">
                    <asp:Button ID="btnEditProfile" runat="server" Text="Edit Profile"
            CssClass="btn custom-button mb-2 mt-2"
            OnClientClick="showEditStudentModal(); return false;" />
                    <asp:Button ID="btnDeleteProfile" runat="server" Text="Delete Profile"
    CssClass="btn custom-button delete-btn mb-2 mt-2"
    UseSubmitBehavior="false"
    OnClientClick="confirmDeleteProfile(); return false;" />
            <asp:Button ID="btnConfirmDelete" runat="server" OnClick="btnDeleteProfile_Click" Style="display: none;" />
        </div>
    </div>

    <div class="summary-card">
        <div class="stats">
            <div class="stat-item">
                <h4>XP Points</h4>
                <h3>
                    <asp:Label ID="lblXP" runat="server" /></h3>
            </div>
            <div class="stat-item">
                <h4>Diamonds</h4>
                <h3>
                    <asp:Label ID="lblDiamonds" runat="server" /></h3>
            </div>
            <div class="stat-item">
                <h4>Current Streak</h4>
                <h3>
                    <asp:Label ID="lblCurrentStreak" runat="server" /></h3>
            </div>
            <div class="stat-item">
                <h4>Longest Streak</h4>
                <h3>
                    <asp:Label ID="lblLongestStreak" runat="server" /></h3>
            </div>
        </div>
    </div>

<div class="summary-card">
    <div class="section-title">Quiz Progress</div>

    <asp:Panel ID="pnlQuizProgress" runat="server" Visible="false">
        <asp:Repeater ID="rptQuizProgress" runat="server">
            <ItemTemplate>
                <div class="quiz-progress-item">
                    <div class="quiz-title">
                        <%# Eval("TopicCode") %> - <%# Eval("SetCode") %>: 
                        <%# Convert.ToBoolean(Eval("Completed")) ? "✅ Completed" : "🕒 In Progress" %>
                    </div>
                    <div class="progress-bar">
                        <div class="progress-fill" style='width: <%# Eval("ScorePercentage") %>%' 
                             title='Progress: <%# Eval("ScorePercentage") %>%'></div>
                    </div>
                    <div class="score-label">Score: <%# Eval("HighestScore") %> / 10</div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </asp:Panel>

    <asp:Label ID="lblNoQuizProgress" runat="server" CssClass="no-quiz-message" 
               Text="This student has never completed a quiz yet." Visible="false" />
</div>


    <div class="summary-card">
        <div class="section-title">Achievements Earned</div>
        <asp:Label ID="lblAchievementsSummary" runat="server" />
    </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="feedback-label" />


    <asp:UpdatePanel ID="UpdatePanelEditProfile" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
    <ContentTemplate>
        <div id="editStudentModal" class="modal-backdrop-custom" style="display: none;">
            <div class="modal-dialog-custom">
                <div class="modal-card p-4">
                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <h4 class="fw-bold m-0">Edit Profile</h4>
                        <span class="close-icon" onclick="hideEditStudentModal()">&times;</span>
                    </div>

                    <asp:TextBox ID="txtEditName" runat="server" placeholder="Name" CssClass="form-control mb-3" />

                    <label class="fw-semibold mb-2 d-block">Select Profile Picture:</label>
                    <div class="d-flex flex-wrap justify-content-center mb-3">
                        <asp:Repeater ID="rptEditProfilePictures" runat="server">
                            <ItemTemplate>
                                <label class="pic-select-label m-2">
                                    <input
                                        type="radio"
                                        name="editProfilePic"
                                        value='<%# Eval("ProfilePicture") %>'
                                        style="display: none;"
                                        <%# (Eval("ProfilePicture").ToString() == CurrentProfilePicture) ? "checked='checked'" : "" %>
                                        onclick="selectEditProfilePicture('<%# Eval("ProfilePicture") %>')" />
                                    <img
                                        src='<%# Eval("ProfilePicture") %>'
                                        width="60"
                                        height="60"
                                        class='profile-pic-option img-thumbnail rounded-circle border border-2 <%# (Eval("ProfilePicture").ToString() == CurrentProfilePicture) ? "selected" : "" %>' />

                                </label>
                            </ItemTemplate>
                        </asp:Repeater>

                    </div>

                    <asp:HiddenField ID="hfEditProfilePic" runat="server" />

                    <asp:Button ID="btnUpdateProfile" runat="server" Text="Save Changes"
                        CssClass="btn custom-button-delete w-100" OnClick="btnUpdateProfile_Click" />
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
    
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script>
        document.addEventListener('DOMContentLoaded', () => {
            document.querySelectorAll('.progress-fill').forEach(bar => {
                const width = bar.style.width;
                bar.style.width = '0';
                setTimeout(() => {
                    bar.style.width = width;
                }, 200);
            });
        });
    </script>
    <script>
        function showEditStudentModal() {
            document.getElementById("editStudentModal").style.display = "flex";
        }

        function hideEditStudentModal() {
            document.getElementById("editStudentModal").style.display = "none";
        }
    </script>
    <script type="text/javascript">
        function selectEditProfilePicture(pictureUrl) {
            document.getElementById('<%= hfEditProfilePic.ClientID %>').value = pictureUrl;

            // Optional: Add visual effect for selection
            document.querySelectorAll('.profile-pic-option').forEach(img => {
                img.classList.remove('selected');
            });
            const selectedImg = Array.from(document.querySelectorAll('.profile-pic-option')).find(img => img.src.includes(pictureUrl));
            if (selectedImg) selectedImg.classList.add('selected');
        }
    </script>
    <script>
        function confirmDeleteProfile() {
            Swal.fire({
                title: 'Are you sure?',
                text: "This will delete the student's profile.",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#aaa',
                confirmButtonText: 'Yes, delete it!'
            }).then((result) => {
                if (result.isConfirmed) {
                    // Trigger hidden server-side button
                    document.getElementById('<%= btnConfirmDelete.ClientID %>').click();
            }
        });
        }
    </script>

</asp:Content>
