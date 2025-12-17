using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace restro_management_system
{
    public partial class Cart : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["sid"] == null)
                    Session["sid"] = Guid.NewGuid().ToString();

                BindCart();
            }
        }

        private void BindCart()
        {
            string sid = Session["sid"].ToString();
            using (SqlConnection con = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetCartItems", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@OrderSessionID", sid);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    
                    if (!dt.Columns.Contains("Total"))
                        dt.Columns.Add("Total", typeof(decimal));

                    decimal grandTotal = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        int qty = Convert.ToInt32(row["Quantity"]);
                        decimal price = Convert.ToDecimal(row["Price"]);
                        row["Total"] = qty * price;
                        grandTotal += qty * price;
                    }

                    gvCart.DataSource = dt.Rows.Count > 0 ? dt : null;
                    gvCart.DataBind();

                    lblTotal.Text = grandTotal.ToString("0.00");
                }
            }
        }

        protected void RemoveItem_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int cartID = Convert.ToInt32(btn.CommandArgument);
            string sid = Session["sid"].ToString();

            using (SqlConnection con = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Cart WHERE CartID=@CartID AND OrderSessionID=@sid", con))
                {
                    cmd.Parameters.AddWithValue("@CartID", cartID);
                    cmd.Parameters.AddWithValue("@sid", sid);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            BindCart();
        }

        protected void IncreaseQuantity_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int cartID = Convert.ToInt32(btn.CommandArgument);
            UpdateQuantity(cartID, 1);
        }

        protected void DecreaseQuantity_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int cartID = Convert.ToInt32(btn.CommandArgument);
            UpdateQuantity(cartID, -1);
        }

        private void UpdateQuantity(int cartID, int change)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Cart SET Quantity = CASE WHEN Quantity + @change < 1 THEN 1 ELSE Quantity + @change END WHERE CartID=@CartID", con);
                cmd.Parameters.AddWithValue("@change", change);
                cmd.Parameters.AddWithValue("@CartID", cartID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            BindCart();
        }

        protected void btnProceedPay_Click(object sender, EventArgs e)
        {
            if (gvCart.Rows.Count == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "msg", "alert('⚠ Cart is empty!');", true);
                return;
            }

            Response.Redirect($"Payment.aspx?SessionID={Session["sid"].ToString()}");
        }
    }
}
