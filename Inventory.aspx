<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDashboard.Master" AutoEventWireup="true" CodeBehind="Inventory.aspx.cs" Inherits="MathAppPrototype01.Inventory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .inventory-container {
            max-width: 900px;
        }

        .inventory-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 20px;
        }

        .inventory-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
            gap: 16px;
        }

        .inventory-card {
            background: white;
            border: 1px solid #ddd;
            border-radius: 12px;
            padding: 16px;
            text-align: center;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.03);
            transition: 0.2s;
            position: relative;
        }

            .inventory-card:hover {
                box-shadow: 0 6px 14px rgba(0, 0, 0, 0.05);
                transform: translateY(-2px);
            }

            .inventory-card img {
                width: 64px;
                height: 64px;
                object-fit: contain;
                margin-bottom: 10px;
            }

        .item-name {
            font-weight: 600;
            margin-bottom: 4px;
        }

        .item-desc {
            font-size: 14px;
            color: #555;
            margin-bottom: 8px;
        }

        .item-qty {
            position: absolute;
            top: 10px;
            right: 10px;
            background-color: #d1ecf1;
            color: #0c5460;
            padding: 4px 8px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
        }

        .feedback-label {
            margin-top: 20px;
            font-weight: bold;
            color: #333;
        }

        .empty-inventory {
    text-align: center;
    padding: 60px 20px;
    color: #777;
    font-size: 18px;
    font-weight: 500;
    margin-top: 40px;
    animation: fadeIn 0.5s ease-in-out;
}

.empty-inventory i {
    font-size: 48px;
    color: #ccc;
    margin-bottom: 16px;
    display: block;
}

@keyframes fadeIn {
    from { opacity: 0; transform: translateY(10px); }
    to { opacity: 1; transform: translateY(0); }
}

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="inventory-container">

        <div class="inventory-grid">
            <asp:Repeater ID="rptInventory" runat="server" OnItemCommand="rptInventory_ItemCommand">
                <ItemTemplate>
                    <div class="inventory-card">
                        <div class="item-qty">x<%# Eval("Quantity") %></div>
                        <img src='<%# Eval("ImageUrl") %>' alt="Item Image" />
                        <div class="item-name"><%# Eval("Name") %></div>
                        <div class="item-desc"><%# Eval("Description") %></div>

                        <asp:Button ID="btnUse" runat="server" Text="Use"
    CssClass='<%# Eval("ItemId").ToString() == "1" ? "btn btn-success btn-sm mt-2" : "d-none" %>'
    CommandName="Use"
    CommandArgument='<%# Eval("ItemId") %>' />

                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div class="w-100 d-flex justify-content-center align-content-center" style="height: 3rem;">
<asp:Label ID="lblMessage" runat="server" CssClass="empty-inventory" />

        </div>
    </div>

</asp:Content>
