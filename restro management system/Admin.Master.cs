using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace restro_management_system
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                if (Session["Username"] != null)
                {
                    lblUser.Text = Session["Username"].ToString();
                }
                else
                {
               
                    Response.Redirect("Home.aspx");
                }
            }
        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminDashboard.aspx");
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
        protected void btnCustomizeMenu_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("~/CustomizeMenu.aspx");
        }

        protected void btnMenuHistory_Click(object sender, EventArgs e)
        {
            Response.Redirect("MenuHistory.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
         
            Session.Clear();
            Session.Abandon();

            
            if (Request.Cookies[".ASPXAUTH"] != null)
            {
                HttpCookie cookie = new HttpCookie(".ASPXAUTH");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

        
            Response.Redirect("Home.aspx");
        }
    }
}