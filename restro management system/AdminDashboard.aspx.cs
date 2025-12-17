using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace restro_management_system
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["username"] == null)
                    Response.Redirect("Login.aspx");

                ViewState["CurrentView"] = "All";
                BindOrders();
                BindOrderSummary();
            }
        }

        #region Grid Bind

        private void BindOrders()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                SELECT 
                    o.OrderID, o.OrderDate, o.TotalAmount, o.PaymentMethod, o.OrderStatus,
                    ISNULL(STRING_AGG(CONCAT(oi.Item, ' (', oi.quantity, ')'), ', '), '') AS Items
                FROM Orders o
                LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                GROUP BY o.OrderID, o.OrderDate, o.TotalAmount, o.PaymentMethod, o.OrderStatus
                ORDER BY o.OrderDate DESC";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvOrders.DataSource = dt;
                    gvOrders.DataBind();
                }
            }
        }

        private void BindTodayOrders()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                SELECT 
                    o.OrderID, o.OrderDate, o.TotalAmount, o.PaymentMethod, o.OrderStatus,
                    ISNULL(STRING_AGG(CONCAT(oi.Item, ' (', oi.quantity, ')'), ', '), '') AS Items
                FROM Orders o
                LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                WHERE CAST(o.OrderDate AS DATE) = CAST(GETDATE() AS DATE)
                GROUP BY o.OrderID, o.OrderDate, o.TotalAmount, o.PaymentMethod, o.OrderStatus
                ORDER BY o.OrderDate DESC";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvOrders.DataSource = dt;
                    gvOrders.DataBind();
                }
            }
        }



        private void BindOrderSummary()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
SELECT
    COUNT(CASE WHEN OrderStatus = 'Preparing' THEN 1 END) AS PendingCount,
    COUNT(CASE WHEN OrderStatus = 'Completed' THEN 1 END) AS CompletedCount,
    COUNT(CASE WHEN OrderStatus = 'Cancelled' THEN 1 END) AS CancelledCount,

 
    ISNULL(SUM(CASE WHEN OrderStatus <> 'Cancelled'
            AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)
            THEN TotalAmount END), 0) AS RevenueToday,

   
    ISNULL(SUM(CASE WHEN OrderStatus <> 'Cancelled'
            THEN TotalAmount END), 0) AS RevenueTotal
FROM Orders;
";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblPending.Text = dr["PendingCount"]?.ToString() ?? "0";
                            lblCompleted.Text = dr["CompletedCount"]?.ToString() ?? "0";
                            lblCancelled.Text = dr["CancelledCount"]?.ToString() ?? "0";
                            decimal revenueToday = Convert.ToDecimal(dr["RevenueToday"]);
                            decimal revenueTotal = Convert.ToDecimal(dr["RevenueTotal"]);

                            lblRevenueToday.Text = "₹" + revenueToday.ToString("0.00");
                            lblRevenueTotal.Text = "₹" + revenueTotal.ToString("0.00");
                        }
                    }
                }
            }
        }




        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int orderId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                
                using (SqlCommand checkCmd = new SqlCommand("SELECT OrderStatus FROM Orders WHERE OrderID=@id", con))
                {
                    checkCmd.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
                    string status = checkCmd.ExecuteScalar()?.ToString();

                    
                    if (status != null && status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    
                    if (status != null && status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }

                
                using (SqlCommand cmd = con.CreateCommand())
                {
                    if (e.CommandName == "CompleteOrder")
                        cmd.CommandText = "UPDATE Orders SET OrderStatus='Completed' WHERE OrderID=@id";
                    else if (e.CommandName == "CancelOrder")
                        cmd.CommandText = "UPDATE Orders SET OrderStatus='Cancelled' WHERE OrderID=@id";

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
                    cmd.ExecuteNonQuery();
                }
            }

         
            if (ViewState["CurrentView"]?.ToString() == "Today")
                BindTodayOrders();
            else
                BindOrders();

          
            BindOrderSummary();
        }


        protected void btnAll_Click(object sender, EventArgs e)
        {
            ViewState["CurrentView"] = "All";
            BindOrders();
        }

        protected void btnToday_Click(object sender, EventArgs e)
        {
            ViewState["CurrentView"] = "Today";
            BindTodayOrders();
        }

        #endregion

        #region Timer

        protected void gvOrders_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DateTime orderDate = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "OrderDate"));
                Label lblTimer = (Label)e.Row.FindControl("lblTimer");

                string status = DataBinder.Eval(e.Row.DataItem, "OrderStatus").ToString();

                if (lblTimer != null)
                {
                    if (status == "Preparing")
                    {
                        TimeSpan diff = DateTime.Now - orderDate;
                        lblTimer.Text = $"Live: {(int)diff.TotalMinutes} min ⏳";
                        lblTimer.ForeColor = System.Drawing.Color.Blue;
                    }
                    else if (status == "Completed")
                    {
                        lblTimer.Text = "Timer Stopped  (Order Completed)";
                        lblTimer.ForeColor = System.Drawing.Color.Green;
                    }
                    else if (status == "Cancelled")
                    {
                        lblTimer.Text = "Timer Stopped  (Order Cancelled)";
                        lblTimer.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        lblTimer.Text = "-";
                    }
                }
            }
        }

        #endregion
    }
}
