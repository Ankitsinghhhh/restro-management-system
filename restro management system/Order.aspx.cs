using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace restro_management_system
{
    public partial class Order : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            int orderID;
            if (!int.TryParse(txtOrderID.Text, out orderID))
            {
                lblOrderStatus.Text = "Invalid Order ID!";
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
               string query = @"
SELECT 
    o.OrderID,
    o.OrderDate,
    o.TotalAmount,
    o.PaymentMethod,
    o.OrderStatus,
    ISNULL(
        STRING_AGG(
            CONCAT(oi.Item, ' (', ISNULL(oi.Quantity, 0), ')'),
        ', '), ''
    ) AS Items
FROM Orders o
LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
WHERE CAST(o.OrderDate AS DATE) = CAST(GETDATE() AS DATE)
GROUP BY o.OrderID, o.OrderDate, o.TotalAmount, o.PaymentMethod, o.OrderStatus
ORDER BY o.OrderDate DESC"; 

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblOrderId.Text = "#" + dr["OrderID"].ToString();
                    lblOrderStatus.Text = dr["OrderStatus"].ToString();
                    lblOrderDate.Text = Convert.ToDateTime(dr["OrderDate"]).ToString("dd/MM/yyyy HH:mm");
                    lblTotalAmount.Text = Convert.ToDecimal(dr["TotalAmount"]).ToString("0.00");
                    lblPaymentMethod.Text = dr["PaymentMethod"].ToString();
                    lblItems.Text = dr["Items"].ToString();

                    if (dr["OrderStatus"].ToString() == "Preparing")
                    {
                        DateTime orderDate = Convert.ToDateTime(dr["OrderDate"]);
                        TimeSpan diff = DateTime.Now - orderDate;
                        int remaining = 30 - (int)diff.TotalMinutes;

                        lblRemaining.Text = remaining > 0
                            ? remaining + " min remaining ⏳"
                            : "Delayed >30 min ✅ Complimentary Pasta Added 🍝";
                    }
                    else
                    {
                        lblRemaining.Text = "Order Completed on table ✅";
                    }
                }
                else
                {
                    lblOrderStatus.Text = "Order Not Found!";
                    ClearLabels();
                }
            }
        }

        void ClearLabels()
        {
            lblOrderId.Text = "-";
            lblOrderDate.Text = "-";
            lblTotalAmount.Text = "-";
            lblPaymentMethod.Text = "-";
            lblItems.Text = "-";
            lblRemaining.Text = "-";
        }
    }
}

