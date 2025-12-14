<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="StudentProfile.aspx.cs" Inherits="MathAppPrototype01.StudentProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .profile-container {
            max-width: 600px;
            margin: auto;
        }

        .profile-picture {
            width: 120px;
            height: 120px;
            border-radius: 50%;
            object-fit: cover;
            border: 3px solid #ddd;
        }

        .stat-card {
            /*background-color: #c1d9dc;*/
            border: 1px solid #9fb3b5;
            border-radius: 15px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
            text-align: center;
        }

        .stat-icon {
            font-size: 32px;
        }

        .stat-label {
            font-weight: 600;
            margin-top: 5px;
            color: #555;
        }

        .stat-value {
            font-size: 20px;
            font-weight: bold;
            margin-top: 8px;
            color: #007bff;
        }

        .custom-button {
            color: black;
            font-weight: bold;
            border: 1px solid #9fb3b5;
            background: #c1d9dc;
            text-decoration: none;
            padding: 0.3rem 1rem;
            border-radius: 0.5rem;
            transition: background-color 0.2s;
        }

            .custom-button:hover {
                background: #9fb3b5;
            }

        .modal-backdrop-custom {
            position: fixed;
            top: 0;
            left: 0;
            z-index: 1050;
            width: 100vw;
            height: 100vh;
            background-color: rgba(0, 0, 0, 0.4);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .modal-dialog-custom {
            max-width: 450px;
            width: 90%;
            animation: fadeIn 0.3s ease-in-out;
        }

        .modal-card {
            background-color: #fff;
            border-radius: 16px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.15);
        }

        .close-icon {
            font-size: 24px;
            cursor: pointer;
            color: #666;
            transition: 0.2s;
        }

            .close-icon:hover {
                color: #000;
            }

        .profile-pic-option {
            transition: border 0.2s ease;
            cursor: pointer;
        }

            .profile-pic-option:hover {
                border-color: #007bff !important;
                opacity: 0.9;
            }

            .profile-pic-option.selected {
                border-color: #4CAF50 !important;
                box-shadow: 0 0 10px rgba(76, 175, 80, 0.6);
            }

        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: scale(0.95);
            }

            to {
                opacity: 1;
                transform: scale(1);
            }
        }
    </style>
    <style>
        :root {
            --card-bg: #ffffff;
            --card-shadow: rgba(0, 0, 0, 0.05);
            --primary: #007bff;
            --accent: #4caf50;
            --light-gray: #f1f3f5;
        }

        .summary-card {
            border: 1px solid #9fb3b5;
            border-radius: 15px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
            text-align: initial;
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="profile-container text-center">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <!-- Profile Info -->
        <asp:Image ID="imgProfilePicture" runat="server" CssClass="profile-picture mb-3" />
        <h3 class="fw-bold">
            <asp:Label ID="lblName" runat="server" /></h3>
        <p class="text-muted">@<asp:Label ID="lblUsername" runat="server" /></p>
        <asp:Button ID="btnEditProfile" runat="server" Text="Edit Profile"
            CssClass="btn custom-button mb-4"
            OnClientClick="showEditStudentModal(); return false;" />
        <asp:Button ID="btnChangePassword" runat="server" Text="Change Password"
            CssClass="btn custom-button mb-4"
            OnClientClick="showChangePasswordModal(); return false;" />


        <div class="row g-3 mb-4">
            <div class="col-6">
                <div class="stat-card">
                    <div class="stat-icon">💎</div>
                    <div class="stat-label">Diamonds</div>
                    <div class="stat-value">
                        <asp:Label ID="lblDiamonds" runat="server" />
                    </div>
                </div>
            </div>
            <div class="col-6">
                <div class="stat-card">
                    <div class="stat-icon">🔥</div>
                    <div class="stat-label">Streak</div>
                    <div class="stat-value">
                        <asp:Label ID="lblStreak" runat="server" />
                    </div>
                </div>
            </div>
            <div class="col-6">
                <div class="stat-card">
                    <div class="stat-icon">⭐</div>
                    <div class="stat-label">EXP</div>
                    <div class="stat-value">
                        <asp:Label ID="lblExp" runat="server" />
                    </div>
                </div>
            </div>
            <div class="col-6">
                <div class="stat-card">
                    <div class="stat-icon">📘</div>
                    <div class="stat-label">Last Topic</div>
                    <div class="stat-value">
                        <asp:Label ID="lblLastLearned" runat="server" />
                    </div>
                </div>
            </div>
        </div>

        <div class="summary-card mb-4">
            <div class="section-title">Quiz Progress</div>
            <asp:Repeater ID="rptQuizProgress" runat="server">
                <ItemTemplate>
                    <div class="quiz-progress-item">
                        <div class="quiz-title">
                            <%# Eval("TopicCode") %> - <%# Eval("SetCode") %>: 
                    <%# Convert.ToBoolean(Eval("Completed")) ? "✅ Completed" : "🕒 In Progress" %>
                        </div>
                        <div class="progress-bar">
                            <div class="progress-fill" style="width: <%# Eval("ScorePercentage") %>%" title="Progress: <%# Eval("ScorePercentage") %>%"></div>
                        </div>
                        <div class="score-label">Highest score: <%# Eval("HighestScore") %> / 10</div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <div class="summary-card mb-4">
            <div class="section-title">Achievements Earned</div>
            <asp:Label ID="lblAchievementsSummary" runat="server" />
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="feedback-label" />
    </div>
    <asp:UpdatePanel ID="UpdatePanelEditProfile" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="editStudentModal" class="modal-backdrop-custom" style="display: none;">
                <div class="modal-dialog-custom" style="max-width: 700px;">
                    <div class="modal-card p-4">
                        <!-- Header -->
                        <div class="d-flex justify-content-between align-items-center mb-4 border-bottom pb-2">
                            <h4 class="fw-bold m-0">Edit Profile</h4>
                            <span class="close-icon" onclick="hideEditStudentModal()">&times;</span>
                        </div>

                        <!-- Form Grid -->
                        <div class="row g-4">
                            <!-- Text Inputs -->
                            <div class="col-md-6">
                                <label class="fw-semibold mb-1">Name:</label>
                                <asp:TextBox ID="txtEditName" runat="server" CssClass="form-control" placeholder="Name" />

                                <label class="fw-semibold mt-3 mb-1">Username:</label>
                                <asp:TextBox ID="txtEditUsername" runat="server" CssClass="form-control" placeholder="Username" />

                                <label class="fw-semibold mt-3 mb-1">Email:</label>
                                <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" placeholder="Email" />

                                <label class="fw-semibold mt-3 mb-1">Parent's Email:</label>
                                <asp:TextBox ID="txtEditParentsEmail" runat="server" CssClass="form-control" placeholder="Parent's Email" />
                            </div>

                            <!-- Profile Picture Selection -->
                            <div class="col-md-6">
                                <label class="fw-semibold mb-2 d-block">Select Profile Picture:</label>
                                <div class="d-flex flex-wrap gap-2 justify-content-start">
                                    <asp:Repeater ID="rptEditProfilePictures" runat="server">
                                        <ItemTemplate>
                                            <label class="pic-select-label position-relative">
                                                <input
                                                    type="radio"
                                                    name="editProfilePic"
                                                    value='<%# Eval("ProfilePicture") %>'
                                                    style="display: none;"
                                                    <%# (Eval("ProfilePicture").ToString() == CurrentProfilePicture) ? "checked='checked'" : "" %>
                                                    onclick="selectEditProfilePicture('<%# Eval("ProfilePicture") %>')" />
                                                <img
                                                    src='<%# Eval("ProfilePicture") %>'
                                                    width="64"
                                                    height="64"
                                                    class='profile-pic-option img-thumbnail rounded-circle border border-2 <%# (Eval("ProfilePicture").ToString() == CurrentProfilePicture) ? "selected" : "" %>' />
                                            </label>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </div>

                        <asp:HiddenField ID="hfEditProfilePic" runat="server" />

                        <!-- Save Button -->
                        <div class="mt-4">
                            <asp:Button ID="btnUpdateProfile" runat="server" Text="Save Changes"
                                CssClass="btn custom-button w-100" OnClick="btnUpdateProfile_Click" />
                        </div>
                    </div>

                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanelEditPassword" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="changePasswordModal" class="modal-backdrop-custom" style="display: none;">
                <div class="modal-dialog-custom">
                    <div class="modal-card p-4">
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <h4 class="fw-bold m-0">Change Password</h4>
                            <span class="close-icon" onclick="hideChangePasswordModal()">&times;</span>
                        </div>

                        <asp:Label ID="lblPasswordChangeMessage" runat="server" CssClass="text-danger mb-2 d-block" />

                        <div class="mb-3">
                            <label class="fw-semibold">Current Password:</label>
                            <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" />
                        </div>
                        <div class="mb-3">
                            <label class="fw-semibold">New Password:</label>
                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" />
                        </div>
                        <div class="mb-4">
                            <label class="fw-semibold">Confirm New Password:</label>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" />
                        </div>

                        <asp:Button ID="btnConfirmPasswordChange" runat="server" Text="Change Password"
                            CssClass="btn custom-button w-100" OnClick="btnConfirmPasswordChange_Click" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>



    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        function showEditStudentModal() {
            document.getElementById("editStudentModal").style.display = "flex";
        }

        function hideEditStudentModal() {
            document.getElementById("editStudentModal").style.display = "none";
        }

        function selectEditProfilePicture(picUrl) {
            document.getElementById('<%= hfEditProfilePic.ClientID %>').value = picUrl;

            document.querySelectorAll("input[name='editProfilePic'] + img").forEach(img => {
                img.style.border = "2px solid transparent";
            });

            const selectedImg = Array.from(document.querySelectorAll("input[name='editProfilePic']")).find(r => r.value === picUrl)?.nextElementSibling;
            if (selectedImg) {
                selectedImg.style.border = "2px solid #007bff";
            }
        }

        function selectEditProfilePicture(url) {
            document.getElementById('<%= hfEditProfilePic.ClientID %>').value = url;

            // remove 'selected' from all
            document.querySelectorAll('.profile-pic-option').forEach(img => {
                img.classList.remove('selected');
            });

            // add 'selected' to clicked one
            const selectedInput = document.querySelector('input[name="editProfilePic"][value="' + url + '"]');
            if (selectedInput) {
                selectedInput.nextElementSibling.classList.add('selected'); // next is <img>
            }
        }

    </script>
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
        function showChangePasswordModal() {
            document.getElementById("changePasswordModal").style.display = "flex";
        }

        function hideChangePasswordModal() {
            document.getElementById("changePasswordModal").style.display = "none";
        }
    </script>

</asp:Content>
