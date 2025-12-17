using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace restro_management_system
{
    public partial class Payment : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["sid"] == null)
                    Response.Redirect("Cart.aspx");

                BindPaymentSummary(Session["sid"].ToString());
            }
        }

        private void BindPaymentSummary(string sessionID)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Item, Price, Quantity, (Price*Quantity) AS Total FROM Cart WHERE OrderSessionID=@sid", con);
                cmd.Parameters.AddWithValue("@sid", sessionID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvPayment.DataSource = dt.Rows.Count > 0 ? dt : null;
                gvPayment.DataBind();

                decimal grandTotal = 0;
                foreach (DataRow row in dt.Rows)
                    grandTotal += Convert.ToDecimal(row["Total"]);

                lblTotalPayment.Text = grandTotal.ToString("0.00");
            }
        }

        protected void btnConfirmPay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rblPayment.SelectedValue))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "paymsg", "alert('Select payment method!');", true);
                return;
            }

            string sessionID = Session["sid"].ToString();
            decimal totalAmount = Convert.ToDecimal(lblTotalPayment.Text);
            int orderID;

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

              
                SqlCommand cmdOrder = new SqlCommand(
                    "INSERT INTO Orders(TotalAmount, PaymentMethod) VALUES(@total,@pay); SELECT SCOPE_IDENTITY()", con);
                cmdOrder.Parameters.AddWithValue("@total", totalAmount);
                cmdOrder.Parameters.AddWithValue("@pay", rblPayment.SelectedValue);
                orderID = Convert.ToInt32(cmdOrder.ExecuteScalar());
                Session["lastOrderID"] = orderID;

               
                SqlCommand cmdTransfer = new SqlCommand(
                    "INSERT INTO OrderItems(OrderID, Item, Price, quantity) " +
                    "SELECT @OrderID, Item, Price , quantity FROM Cart WHERE OrderSessionID=@sid", con);
                cmdTransfer.Parameters.AddWithValue("@OrderID", orderID);
                cmdTransfer.Parameters.AddWithValue("@sid", sessionID);
                cmdTransfer.ExecuteNonQuery();

           
                SqlCommand cmdClear = new SqlCommand("DELETE FROM Cart WHERE OrderSessionID=@sid", con);
                cmdClear.Parameters.AddWithValue("@sid", sessionID);
                cmdClear.ExecuteNonQuery();
            }

            Session["sid"] = Guid.NewGuid().ToString();

           
            Response.Redirect($"PaymentSuccess.aspx?OrderID={orderID}");
        }
    }
}