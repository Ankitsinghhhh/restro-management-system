using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace restro_management_system
{
    public partial class Login : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_LoginUser", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    Session["username"] = dr["username"].ToString();
                    Response.Redirect("AdminDashboard.aspx");
                }
                else
                {
                    lblError.Text = "⛔ Invalid username or password!";
                }
                
            }
        }
    }
}
