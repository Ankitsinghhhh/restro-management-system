using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;



namespace restro_management_system
{
    public partial class MenuHistory : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMenuHistory();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadMenuHistory(txtFromDate.Text, txtToDate.Text);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            LoadMenuHistory();
        }

        private void LoadMenuHistory(string fromDate = "", string toDate = "")
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("GetMenuHistory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (!string.IsNullOrEmpty(fromDate))
                        cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(fromDate));
                    else
                        cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

                    if (!string.IsNullOrEmpty(toDate))
                        cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(toDate).AddDays(1).AddSeconds(-1));
                    else
                        cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                
            }
            }

            gridHistory.DataSource = dt;
            gridHistory.DataBind();
        }
    }
}