using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MathAppPrototype01
{
    public partial class TeacherDashboard : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent caching
            Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // Prevent access if not logged in
            if (Session["Email"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string email = Session["Email"].ToString();

            if (!IsPostBack)
            {
                // 👇 Set session on initial load
                //if (Session["SelectedStudentUserName"] == null)
                //{
                //    SelectFirstStudentAsDefault(email);
                //}

                // 👇 THEN bind profiles AFTER session is definitely set
                //LoadProfilePictures();
                //LoadStudentProfiles(email);

                HighlightActiveSidebarLink(Page.AppRelativeVirtualPath);
            }
            else
            {
                // Rebind in postbacks too, in case profiles are added
                //LoadProfilePictures();
                //LoadStudentProfiles(email);
            }
        }

        private void HighlightActiveSidebarLink(string currentPage)
        {
            // Reset all buttons to default first
            lnkTopicsBuilder.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkManageQuiz.Attributes["class"] = "d-flex btn align-items-center mb-3";
            lnkManageFlashcards.Attributes["class"] = "d-flex btn align-items-center mb-3";

            // Apply active style
            if (currentPage.EndsWith("TopicBuilder.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkTopicsBuilder.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("ManageQuizzes.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkManageQuiz.Attributes["class"] += " active-sidebar";
            }
            else if (currentPage.EndsWith("ManageFlashcards.aspx", StringComparison.OrdinalIgnoreCase))
            {
                lnkManageFlashcards.Attributes["class"] += " active-sidebar";
            }
        }

    }
}