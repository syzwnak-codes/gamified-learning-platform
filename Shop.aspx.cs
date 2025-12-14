using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Shop : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserCode"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserDiamonds();
                LoadShopItems();
            }
        }

        private void LoadUserDiamonds()
        {
            string userCode = Session["UserCode"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Diamond FROM STUDENTS_T WHERE UserCode = @UserCode", conn);
                cmd.Parameters.AddWithValue("@UserCode", userCode);
                int diamonds = (int)cmd.ExecuteScalar();
                lblDiamonds.Text = $"Your Diamonds: 💎 {diamonds}";
            }
        }

        private void LoadShopItems()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ItemId, Name, Description, ImageUrl, PriceDiamonds FROM SHOP_ITEMS_T", conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptShopItems.DataSource = dt;
                rptShopItems.DataBind();
            }
        }

        protected void rptShopItems_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "BuyItem")
            {
                int itemId = Convert.ToInt32(e.CommandArgument);
                string userCode = Session["UserCode"].ToString();
                ProcessPurchase(userCode, itemId);
                LoadUserDiamonds();
                LoadShopItems();
                ((StudentDashboard)this.Master).RefreshStudentDetails();

            }
        }

        private void ProcessPurchase(string userCode, int itemId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Get item price
                SqlCommand getItem = new SqlCommand("SELECT PriceDiamonds FROM SHOP_ITEMS_T WHERE ItemId = @ItemId", conn);
                getItem.Parameters.AddWithValue("@ItemId", itemId);
                object result = getItem.ExecuteScalar();

                if (result == null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "itemNotFound", @"
                Swal.fire({
                    icon: 'error',
                    title: 'Item Not Found',
                    text: 'The selected item does not exist.'
                });", true);
                    return;
                }

                int price = (int)result;

                // Get user balance
                SqlCommand getBalance = new SqlCommand("SELECT Diamond FROM STUDENTS_T WHERE UserCode = @UserCode", conn);
                getBalance.Parameters.AddWithValue("@UserCode", userCode);
                int balance = (int)getBalance.ExecuteScalar();

                if (balance < price)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "notEnoughDiamonds", @"
                Swal.fire({
                    icon: 'warning',
                    title: 'Not Enough Diamonds',
                    text: 'You do not have enough diamonds to buy this item.'
                });", true);
                    return;
                }

                // Deduct balance
                SqlCommand deduct = new SqlCommand("UPDATE STUDENTS_T SET Diamond = Diamond - @Price WHERE UserCode = @UserCode", conn);
                deduct.Parameters.AddWithValue("@Price", price);
                deduct.Parameters.AddWithValue("@UserCode", userCode);
                deduct.ExecuteNonQuery();

                // Add to inventory
                SqlCommand addItem = new SqlCommand(@"
            MERGE STUDENT_INVENTORY_T AS target
            USING (SELECT @UserCode AS UserCode, @ItemId AS ItemId) AS source
            ON target.UserCode = source.UserCode AND target.ItemId = source.ItemId
            WHEN MATCHED THEN 
                UPDATE SET Quantity = Quantity + 1
            WHEN NOT MATCHED THEN
                INSERT (UserCode, ItemId, Quantity) VALUES (@UserCode, @ItemId, 1);", conn);

                addItem.Parameters.AddWithValue("@UserCode", userCode);
                addItem.Parameters.AddWithValue("@ItemId", itemId);
                addItem.ExecuteNonQuery();

                ScriptManager.RegisterStartupScript(this, GetType(), "purchaseSuccess", @"
            Swal.fire({
                icon: 'success',
                title: 'Purchase Complete!',
                text: 'You have successfully bought the item.'
            });", true);
            }
        }
    }
}
