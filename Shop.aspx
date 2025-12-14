<%@ OutputCache Duration="1" Location="None" NoStore="true" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="Shop.aspx.cs" Inherits="MathAppPrototype01.Shop" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .shop-container {
            max-width: 900px;
        }

        .shop-header {
            display: flex;
            justify-content: end;
            align-items: center;
            margin-bottom: 20px;
        }

        .diamond-balance {
            font-size: 18px;
            background-color: #fff3cd;
            border: 1px solid #ffeeba;
            padding: 8px 16px;
            border-radius: 8px;
            color: #856404;
            font-weight: bold;
        }

        .shop-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(240px, 1fr));
            gap: 16px;
        }

        .shop-card {
            background: white;
            border: 1px solid #ddd;
            border-radius: 12px;
            padding: 15px;
            text-align: center;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.03);
            transition: 0.2s;
        }

            .shop-card:hover {
                box-shadow: 0 6px 14px rgba(0, 0, 0, 0.05);
                transform: translateY(-2px);
            }

            .shop-card img {
                width: 64px;
                height: 64px;
                object-fit: contain;
                margin-bottom: 10px;
            }

        .shop-item-name {
            font-weight: 600;
            margin-bottom: 4px;
        }

        .shop-item-desc {
            font-size: 14px;
            color: #555;
            margin-bottom: 8px;
        }

        .shop-price {
            color: #444;
            margin-bottom: 8px;
        }

        .buy-button {
            background-color: #ffc107;
            color: black;
            border: none;
            padding: 6px 12px;
            border-radius: 6px;
            font-weight: bold;
            cursor: pointer;
        }

            .buy-button:hover {
                background-color: #e0a800;
            }


        .feedback-label {
            margin-top: 15px;
            font-weight: bold;
            color: #333;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="shop-container">
        <div class="shop-header">
            <asp:Label ID="lblDiamonds" runat="server" CssClass="diamond-balance" />
        </div>

        <div class="shop-grid">
            <asp:Repeater ID="rptShopItems" runat="server" OnItemCommand="rptShopItems_ItemCommand">
                <ItemTemplate>
                    <div class="shop-card">
                        <img src='<%# Eval("ImageUrl") %>' alt="Item Image" />
                        <div class="shop-item-name"><%# Eval("Name") %></div>
                        <div class="shop-item-desc"><%# Eval("Description") %></div>
                        <div class="shop-price">💎 <%# Eval("PriceDiamonds") %></div>
                        <asp:Button ID="btnBuy" runat="server" Text="Buy" CommandName="BuyItem"
                            CommandArgument='<%# Eval("ItemId") %>' CssClass="buy-button" />
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="feedback-label"></asp:Label>
    </div>

    <%--    <div class="shop-container">
        <h2>💎 Shop</h2>
        <asp:Label ID="lblDiamonds" runat="server" CssClass="balance-label"></asp:Label>




        <asp:Label ID="lblMessage" runat="server" CssClass="feedback-label"></asp:Label>
    </div>--%>
</asp:Content>
