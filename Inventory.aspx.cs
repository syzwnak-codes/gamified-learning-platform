using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace MathAppPrototype01
{
    public partial class Inventory : System.Web.UI.Page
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
                LoadInventory();
            }
        }

        private void LoadInventory()
        {
            string userCode = Session["UserCode"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
SELECT si.Quantity, s.ItemId, s.Name, s.Description, s.ImageUrl
                    FROM STUDENT_INVENTORY_T si
                    INNER JOIN SHOP_ITEMS_T s ON si.ItemId = s.ItemId
                    WHERE si.UserCode = @UserCode AND si.Quantity > 0", conn);

                cmd.Parameters.AddWithValue("@UserCode", userCode);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptInventory.DataSource = dt;
                rptInventory.DataBind();

                if (dt.Rows.Count == 0)
                {
                    lblMessage.Text = "<i class='fas fa-box-open'></i>You don’t own any items yet!";
                }
                else
                {
                    lblMessage.Text = ""; // Hide when inventory exists
                }
            }
        }

        protected void rptInventory_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Use")
            {
                string userCode = Session["UserCode"].ToString();
                int itemId = Convert.ToInt32(e.CommandArgument);

                // Only process EXP Boost (you can expand later)
                if (itemId == 1) // EXP Boost ID
                {
                    string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();

                        // Step 1: Insert into usage table
                        SqlCommand insertCmd = new SqlCommand(@"
                    INSERT INTO STUDENT_ITEM_USAGE_T (UserCode, ItemId, ActivatedAt, ExpiresAt, IsActive)
                    VALUES (@UserCode, @ItemId, GETDATE(), DATEADD(DAY, 1, GETDATE()), 1)", conn);

                        insertCmd.Parameters.AddWithValue("@UserCode", userCode);
                        insertCmd.Parameters.AddWithValue("@ItemId", itemId);
                        insertCmd.ExecuteNonQuery();

                        // Step 2: Decrease quantity from inventory
                        SqlCommand updateQtyCmd = new SqlCommand(@"
                    UPDATE STUDENT_INVENTORY_T
                    SET Quantity = Quantity - 1
                    WHERE UserCode = @UserCode AND ItemId = @ItemId", conn);

                        updateQtyCmd.Parameters.AddWithValue("@UserCode", userCode);
                        updateQtyCmd.Parameters.AddWithValue("@ItemId", itemId);
                        updateQtyCmd.ExecuteNonQuery();

                        // When boost is activated
                        Session["BoostStartTime"] = DateTime.Now;
                        Session["BoostDurationMinutes"] = 30; // or 60, depending on item

                    }

                    // Optional: Show SweetAlert — done via JS
                    ScriptManager.RegisterStartupScript(this, GetType(), "boostActivated",
                        "Swal.fire('EXP Boost Activated!', 'You now earn double EXP for the next 24 hours.', 'success');", true);

                    LoadInventory();
                }
            }
        }

    }
}
