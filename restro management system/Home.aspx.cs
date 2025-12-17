using Microsoft.SqlServer.Server;
using System;
using System.Web.UI;

namespace restro_management_system
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

     
        protected void btnExploreMenu_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("Menu.aspx");
        }
      
    }
}
