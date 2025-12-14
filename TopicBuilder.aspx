<%@ Page Title="Topic Builder" Language="C#" MasterPageFile="~/TeacherDashboard.master" AutoEventWireup="true" CodeBehind="TopicBuilder.aspx.cs" Inherits="MathAppPrototype01.TopicBuilder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="icon" href="/Graphics/Favicon/Favicon2.ico" type="image/x-icon" />

    <style>
        .topic-form input, .topic-form textarea {
            margin-bottom: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:UpdatePanel ID="upTopics" runat="server">
        <ContentTemplate>
            <div class="container mt-4">

                <h4 class="mb-4">🧩 Topic Builder</h4>

                <div class="accordion mb-4" id="accordionAddTopic">
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="headingOne">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseAddTopic" aria-expanded="false" aria-controls="collapseAddTopic">
                                ➕ Add New Topic
                            </button>
                        </h2>
                        <div id="collapseAddTopic" class="accordion-collapse collapse" aria-labelledby="headingOne" data-bs-parent="#accordionAddTopic">
                            <div class="accordion-body topic-form">
                                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="Title (e.g., Fractions Basics)" MaxLength="100" />
                                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Description (optional)" />
                                <asp:Button ID="btnAddTopic" runat="server" CssClass="btn btn-primary mt-2" Text="Add Topic" OnClick="btnAddTopic_Click" />
                            </div>
                        </div>
                    </div>
                </div>


                <div class="card p-4">
                    <h5 class="mb-3">Existing Topics</h5>
                    <asp:Repeater ID="rptTopics" runat="server" OnItemCommand="rptTopics_ItemCommand">
                        <ItemTemplate>
                            <div class="border-bottom py-2 d-flex justify-content-between align-items-center">
                                <div>
                                    <strong><%# Eval("Title") %></strong><br />
                                    <small><%# Eval("Code") %> | <%# Eval("Description") %></small>
                                </div>
                                <div>
                                    <asp:Button ID="btnEdit" runat="server" CommandName="EditTopic" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-warning" Text="Edit" />
                                    <asp:Button ID="btnDelete" runat="server" CommandName="DeleteTopic" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-danger" Text="Delete" OnClientClick="return confirm('Are you sure to delete this topic?');" />
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

            </div>
            <!-- Modal -->
            <div class="modal fade" id="editTopicModal" tabindex="-1" aria-labelledby="editTopicLabel" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content p-3">
                        <div class="modal-header">
                            <h5 class="modal-title" id="editTopicLabel">Edit Topic</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfEditTopicId" runat="server" />
                            <asp:TextBox ID="txtEditTitle" runat="server" CssClass="form-control mb-2" placeholder="Title" />
                            <asp:TextBox ID="txtEditDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Description" />
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnSaveChanges" runat="server" CssClass="btn btn-success" Text="Save Changes" OnClick="btnSaveChanges_Click" />
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
