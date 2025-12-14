<%@ Page Title="Manage Flashcards" Language="C#" MasterPageFile="~/TeacherDashboard.master" AutoEventWireup="true" CodeBehind="ManageFlashcards.aspx.cs" Inherits="MathAppPrototype01.ManageFlashcards" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />
    <style>
        .flashcard-form input, .flashcard-form textarea, .flashcard-form select {
            margin-bottom: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:UpdatePanel ID="upFlashcards" runat="server">
        <ContentTemplate>
            <div class="container mt-4">
                <h4 class="mb-4">🧠 Manage Flashcards</h4>

                <!-- Accordion Add Flashcard -->
                <div class="accordion mb-4" id="accordionAddFlashcard">
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="headingFlashcard">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseAddFlashcard" aria-expanded="false" aria-controls="collapseAddFlashcard">
                                ➕ Add New Flashcard
                            </button>
                        </h2>
                        <div id="collapseAddFlashcard" class="accordion-collapse collapse" aria-labelledby="headingFlashcard" data-bs-parent="#accordionAddFlashcard">
                            <div class="accordion-body flashcard-form">
                                <asp:DropDownList ID="ddlTopicFlashcard" runat="server" CssClass="form-select mb-2" />
                                <asp:TextBox ID="txtFlashcardQuestion" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Question" />
                                <asp:TextBox ID="txtFlashcardAnswer" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Answer" />
                                <asp:Button ID="btnAddFlashcard" runat="server" CssClass="btn btn-primary mt-2" Text="Add Flashcard" OnClick="btnAddFlashcard_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Filter by Topic -->
                <div class="row mb-3">
                    <div class="col-md-6">
                        <asp:DropDownList ID="ddlFilterFlashcardTopic" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterFlashcardTopic_SelectedIndexChanged" />
                    </div>
                </div>

                <!-- Flashcard List -->
                <div class="card p-4">
                    <h5 class="mb-3">📇 Existing Flashcards (<%= rptFlashcards.Items.Count %>)</h5>
<asp:Repeater ID="rptFlashcards" runat="server" OnItemCommand="rptFlashcards_ItemCommand">
    <ItemTemplate>
        <div class="border-bottom py-2">
            <strong>Topic: <%# Eval("TopicCode") %></strong><br />
            <em>Q:</em> <%# Eval("Question") %><br />
            <strong>A:</strong> <%# Eval("Answer") %><br />

            <asp:Button ID="btnEdit" runat="server" CommandName="EditFlashcard" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-warning me-2" Text="Edit" />
            <asp:Button ID="btnDelete" runat="server" CommandName="DeleteFlashcard" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-danger" Text="Delete" OnClientClick="return confirm('Delete this flashcard?');" />
        </div>
    </ItemTemplate>
</asp:Repeater>

                </div>


            </div>
            <!-- Edit Flashcard Modal -->
<div class="modal fade" id="editFlashcardModal" tabindex="-1" aria-labelledby="editFlashcardLabel" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div class="modal-content p-3">
            <div class="modal-header">
                <h5 class="modal-title" id="editFlashcardLabel">Edit Flashcard</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body flashcard-form">
                <asp:HiddenField ID="hfEditFlashcardId" runat="server" />
                <asp:TextBox ID="txtEditFlashcardQuestion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                <asp:TextBox ID="txtEditFlashcardAnswer" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnSaveFlashcardChanges" runat="server" CssClass="btn btn-success" Text="Save Changes" OnClick="btnSaveFlashcardChanges_Click" />
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
            </div>
        </div>
    </div>
</div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
