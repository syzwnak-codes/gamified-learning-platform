using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class Welcome : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Path);

            if (!IsPostBack)
            {
                // Reset both first (remove 'disabled' class if exists)
                liLogin.Attributes["class"] = liLogin.Attributes["class"].Replace("disabled", "").Trim();
                liRegister.Attributes["class"] = liRegister.Attributes["class"].Replace("disabled", "").Trim();

                // Disable only the current page's nav item
                if (currentPage.Equals("Login.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    liLogin.Attributes["class"] += " disabled";
                }
                else if (currentPage.Equals("Register.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    liRegister.Attributes["class"] += " disabled";
                }
            }
        }

    }
}