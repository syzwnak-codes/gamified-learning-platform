<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="Achievements.aspx.cs" Inherits="MathAppPrototype01.Achievements" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .achievement-card {
            transition: 0.2s ease;
            border: 1px solid #e0e0e0;
            border-radius: 15px;
        }

            .achievement-card:hover {
                background-color: #f9fafb;
                box-shadow: 0 4px 10px rgba(0, 0, 0, 0.05);
            }

        .badge-img {
            width: 100px;
            height: 100px;
            object-fit: contain;
            padding: 4px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <asp:Repeater ID="rptAchievements" runat="server" OnItemCommand="rptAchievements_ItemCommand" OnItemDataBound="rptAchievements_ItemDataBound">
            <ItemTemplate>
                <div class="achievement-card p-3 shadow-sm mb-3">
                    <div class="d-flex align-items-center">
                        <img src='<%# GetBadgeImage(Eval("UnlockedImage"), Eval("CurrentProgress"), Eval("Goal")) %>'
                            alt="Badge" class="badge-img me-3" />
                        <div class="w-100 pe-3">
                            <div class="d-flex flex-row justify-content-between"><h6 class="mb-1 fw-bold"><%# Eval("Title") %></h6><small class="text-primary">💎 <strong><%# Eval("RewardDiamonds") %> </strong></small></div>
                            <small class="text-muted"><%# Eval("Description") %></small><br /><br />
                            
                        </div>
                    </div>

                    <div class="progress mt-2" style="height: 8px;">
                        <div class="progress-bar bg-warning" role="progressbar"
                            style='<%# "width:" + (Math.Min(Convert.ToInt32(Eval("CurrentProgress")), Convert.ToInt32(Eval("Goal"))) * 100 / Convert.ToInt32(Eval("Goal"))) + "%;" %>'>
                        </div>
                    </div>

                    <div class="d-flex justify-content-between align-items-center mt-2">
                        <small class="text-muted"><%# Eval("CurrentProgress") %> / <%# Eval("Goal") %></small>
                        <div>
                            <asp:Label ID="lblRewardStatus" runat="server" CssClass="badge bg-secondary me-2" />
                            <asp:Button ID="btnClaim" runat="server" Text="Claim 🎁"
                                CommandName="Claim" CssClass="btn btn-warning btn-sm" Visible="false" />
                        </div>
                    </div>
                </div>
            </ItemTemplate>


        </asp:Repeater>

    </div>
</asp:Content>
