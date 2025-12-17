using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


  

    namespace restro_management_system
{
    
    public partial class Customer : System.Web.UI.MasterPage
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UpdateCartCount(); 
            }
        }

        public void UpdateCartCount()
        {
            if (Session["sid"] == null)
            {
                lblCartCount.Text = "0";
                return;
            }


            string sid = Session["sid"].ToString();
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Cart WHERE OrderSessionID=@sid", con);
                cmd.Parameters.AddWithValue("@sid", sid);
                int count = (int)cmd.ExecuteScalar();
                lblCartCount.Text = count.ToString();
            }
        }
            protected void btnAdminLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

    }

}


