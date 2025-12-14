<%@ Page Title="Manage Quizzes" Language="C#" MasterPageFile="~/TeacherDashboard.master" AutoEventWireup="true" CodeBehind="ManageQuizzes.aspx.cs" Inherits="MathAppPrototype01.ManageQuizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />

    <style>
        .quiz-form input, .quiz-form textarea, .quiz-form select {
            margin-bottom: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:UpdatePanel ID="upQuizzes" runat="server">
        <ContentTemplate>
            <div class="container mt-4">
                <h4 class="mb-4">Manage Quizzes</h4>

                <!-- Accordion Add Quiz -->
                <div class="accordion mb-4" id="accordionAddQuiz">
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="headingQuiz">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseAddQuiz" aria-expanded="false" aria-controls="collapseAddQuiz">
                                ➕ Add New Quiz Question
                            </button>
                        </h2>
                        <div id="collapseAddQuiz" class="accordion-collapse collapse" aria-labelledby="headingQuiz" data-bs-parent="#accordionAddQuiz">
                            <div class="accordion-body quiz-form">
                                <asp:DropDownList ID="ddlTopicCode" runat="server" CssClass="form-select mb-2" OnSelectedIndexChanged="ddlTopicCode_SelectedIndexChanged" />
                                <asp:DropDownList ID="ddlSetCode" runat="server" CssClass="form-select mb-2" />
                                <asp:TextBox ID="txtQuestion" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Question" />
                                <asp:TextBox ID="txtAnswerA" runat="server" CssClass="form-control" placeholder="Answer A" />
                                <asp:TextBox ID="txtAnswerB" runat="server" CssClass="form-control" placeholder="Answer B" />
                                <asp:TextBox ID="txtAnswerC" runat="server" CssClass="form-control" placeholder="Answer C" />
                                <asp:TextBox ID="txtAnswerD" runat="server" CssClass="form-control" placeholder="Answer D" />
                                <asp:DropDownList ID="ddlCorrectAnswer" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Select Correct Answer" Value="" />
                                    <asp:ListItem Text="A" Value="A" />
                                    <asp:ListItem Text="B" Value="B" />
                                    <asp:ListItem Text="C" Value="C" />
                                    <asp:ListItem Text="D" Value="D" />
                                </asp:DropDownList>
                                <asp:TextBox ID="txtExpPoints" runat="server" CssClass="form-control" Text="1" placeholder="XP Points" />
                                <asp:Button ID="btnAddQuiz" runat="server" CssClass="btn btn-primary mt-2" Text="Add Quiz" OnClick="btnAddQuiz_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row mb-3">
                    <div class="col-md-4">
                        <asp:DropDownList ID="ddlFilterTopic" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterTopic_SelectedIndexChanged" />
                    </div>
                    <div class="col-md-4">
                        <asp:DropDownList ID="ddlFilterSet" runat="server" CssClass="form-select" />
                    </div>
                    <div class="col-md-4">
                        <asp:Button ID="btnFilter" runat="server" Text="Filter Quizzes" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
                    </div>
                </div>


                <!-- Quiz List -->
                <div class="card p-4">
                    <h5 class="mb-3">📋 Existing Quiz Questions (<%= rptQuizzes.Items.Count %>)</h5>
                    <asp:Repeater ID="rptQuizzes" runat="server" OnItemCommand="rptQuizzes_ItemCommand">
                        <ItemTemplate>
                            <div class="border-bottom py-2">
                                <strong>Topic: <%# Eval("TopicCode") %></strong><br />
                                <em>Q:</em> <%# Eval("Question") %><br />
                                A. <%# Eval("AnswerA") %> | 
                                B. <%# Eval("AnswerB") %> | 
                                C. <%# Eval("AnswerC") %> | 
                                D. <%# Eval("AnswerD") %>
                                <br />
                                <span>✅ Correct: <%# Eval("CorrectAnswer") %> | XP: <%# Eval("ExpPoints") %></span><br />
                                <asp:Button ID="btnEdit" runat="server" CommandName="EditQuiz" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-warning me-2" Text="Edit" />
                                <asp:Button ID="btnDelete" runat="server" CommandName="DeleteQuiz" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-danger" Text="Delete" OnClientClick="return confirm('Delete this quiz?');" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- Edit Modal -->
            <div class="modal fade" id="editQuizModal" tabindex="-1" aria-labelledby="editQuizLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content p-3">
                        <div class="modal-header">
                            <h5 class="modal-title" id="editQuizLabel">Edit Quiz</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body quiz-form">
                            <asp:HiddenField ID="hfEditQuizId" runat="server" />
                            <asp:TextBox ID="txtEditQuestion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            <asp:TextBox ID="txtEditAnswerA" runat="server" CssClass="form-control" />
                            <asp:TextBox ID="txtEditAnswerB" runat="server" CssClass="form-control" />
                            <asp:TextBox ID="txtEditAnswerC" runat="server" CssClass="form-control" />
                            <asp:TextBox ID="txtEditAnswerD" runat="server" CssClass="form-control" />
                            <asp:DropDownList ID="ddlEditCorrectAnswer" runat="server" CssClass="form-select">
                                <asp:ListItem Text="A" Value="A" />
                                <asp:ListItem Text="B" Value="B" />
                                <asp:ListItem Text="C" Value="C" />
                                <asp:ListItem Text="D" Value="D" />
                            </asp:DropDownList>
                            <asp:TextBox ID="txtEditExpPoints" runat="server" CssClass="form-control" />
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnSaveQuizChanges" runat="server" CssClass="btn btn-success" Text="Save Changes" OnClick="btnSaveQuizChanges_Click" />
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
