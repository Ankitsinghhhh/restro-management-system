using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace restro_management_system
{
    public partial class Menu : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["sid"] == null)
                {
                    Session["sid"] = Guid.NewGuid().ToString();
                }

                LoadMenuItems();
            }
        }

        private void LoadMenuItems()
        {
            DataTable dtMenu = new DataTable();
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT menu_id, name, price, description, image_url, priority, is_available FROM MenuItems ORDER BY priority ASC";
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dtMenu);
                }
            }

            rptMenu.DataSource = dtMenu;
            rptMenu.DataBind();
        }

        protected void rptMenu_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                string[] data = e.CommandArgument.ToString().Split('|');
                string item = data[0];
                decimal price = Convert.ToDecimal(data[1]);
                string sid = Session["sid"].ToString();

                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();

                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Cart WHERE OrderSessionID=@OrderSessionID AND Item=@Item", con);
                    checkCmd.Parameters.AddWithValue("@OrderSessionID", sid);
                    checkCmd.Parameters.AddWithValue("@Item", item);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "cartmsg", "alert('Item already in cart!');", true);
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand("sp_AddToCart", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@OrderSessionID", sid);
                        cmd.Parameters.AddWithValue("@Item", item);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.ExecuteNonQuery();

                        
                        var masterType = Master;
                        var method = masterType.GetType().GetMethod("UpdateCartCount");
                        method?.Invoke(masterType, null);

                        ClientScript.RegisterStartupScript(this.GetType(), "cartmsg", "alert('Item added to cart!');", true);
                    }
                }
            }
        }
    }
}