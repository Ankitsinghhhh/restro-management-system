using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace restro_management_system
{
    public partial class CustomizeMenu : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMenuItems();
            }
        }

        private void LoadMenuItems()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connString))
            {
                string q = "SELECT * FROM MenuItems ORDER BY priority ASC";
                using (SqlDataAdapter da = new SqlDataAdapter(q, con))
                {
                    da.Fill(dt);
                }
            }
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk = (CheckBox)e.Row.FindControl("chkAvailable");
                bool available = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "is_available"));
                chk.Checked = available;
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                if (e.CommandName == "DeleteMenu")
                {
                    try
                    {

                        using (SqlCommand cmd = new SqlCommand("DeleteMenuItem", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MenuID", id);

                            cmd.ExecuteNonQuery();
                        }


                        lblError.Text = "";
                        LoadMenuItems();
                    }
                    catch (SqlException ex)
                    {

                        string script = $"alert('{ex.Message.Replace("'", "\\'")}');";
                        ClientScript.RegisterStartupScript(this.GetType(), "ErrorPopup", script, true);
                    }
                }

                else if (e.CommandName == "EditMenu")
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM MenuItems WHERE menu_id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hfMenuID.Value = id.ToString();
                                txtName.Text = r["name"].ToString();
                                txtPrice.Text = r["price"].ToString();
                                txtDescription.Text = r["description"].ToString();
                                txtPriority.Text = r["priority"].ToString();
                                txtImageURL.Text = r["image_url"].ToString();
                                chkIsAvailable.Checked = Convert.ToBoolean(r["is_available"]);
                                pnlForm.Visible = true;
                            }
                        }
                    }
                }
            }
        }


        protected void chkAvailable_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chk.NamingContainer;
            int menuID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();


                SqlCommand oldCmd = new SqlCommand("SELECT is_available FROM MenuItems WHERE menu_id=@id", con);
                oldCmd.Parameters.AddWithValue("@id", menuID);
                bool oldAvail = Convert.ToBoolean(oldCmd.ExecuteScalar());


                SqlCommand cmd = new SqlCommand("UPDATE MenuItems SET is_available=@av WHERE menu_id=@id", con);
                cmd.Parameters.AddWithValue("@av", chk.Checked);
                cmd.Parameters.AddWithValue("@id", menuID);
                cmd.ExecuteNonQuery();


                SqlCommand logCmd = new SqlCommand(
                    "INSERT INTO MenuPriceHistory(menu_id, old_available, new_available, action_type, changed_by) " +
                    "VALUES(@menu_id, @old_avail, @new_avail, 'AVAIL_CHANGE', 'Admin')", con);
                logCmd.Parameters.AddWithValue("@menu_id", menuID);
                logCmd.Parameters.AddWithValue("@old_avail", oldAvail);
                logCmd.Parameters.AddWithValue("@new_avail", chk.Checked);
                logCmd.ExecuteNonQuery();
            }

            LoadMenuItems();
        }

        protected void txtImageURL_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtImageURL.Text))
            {
                imgPreview.ImageUrl = txtImageURL.Text.Trim();
                imgPreview.Visible = true;
            }
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            if (fuImage.HasFile)
            {
                string temp = "~/MenuImages/temp_" + fuImage.FileName;
                string path = Server.MapPath(temp);
                fuImage.SaveAs(path);
                imgPreview.ImageUrl = temp;
                imgPreview.Visible = true;
            }
        }

        protected void btnNewItem_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = true;
            hfMenuID.Value = "";
            txtName.Text = "";
            txtPrice.Text = "";
            txtDescription.Text = "";
            txtPriority.Text = "";
            txtImageURL.Text = "";
            chkIsAvailable.Checked = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Clear old messages
            lblNameError.Text = "";
            lblPriceError.Text = "";
            lblDescError.Text = "";
            lblPriorityError.Text = "";
            lblImageError.Text = "";

            bool hasError = false;

            // -----------------------------
            // NAME Validation
            // -----------------------------
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblNameError.Text = "Name is required!";
                hasError = true;
            }

            // -----------------------------
            // DESCRIPTION Validation
            // -----------------------------
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                lblDescError.Text = "Description is required!";
                hasError = true;
            }

            // -----------------------------
            // PRICE Validation
            // -----------------------------
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                lblPriceError.Text = "Enter a valid price!";
                hasError = true;
            }

            // -----------------------------
            // PRIORITY Validation
            // -----------------------------
            if (!int.TryParse(txtPriority.Text.Trim(), out int priority))
            {
                lblPriorityError.Text = "Enter valid numeric priority!";
                hasError = true;
            }

            // -----------------------------
            // IMAGE Validation
            // -----------------------------
            bool isNew = string.IsNullOrEmpty(hfMenuID.Value);
            string imageUrl = txtImageURL.Text.Trim();

          

            if (!isNew && !fuImage.HasFile && string.IsNullOrWhiteSpace(imageUrl))
            {
                lblImageError.Text = "Upload image or keep existing URL.";
                hasError = true;
            }

            // STOP if any error
            if (hasError) return;

            // ------------ No Errors -> Continue ------------
            if (fuImage.HasFile)
            {
                string folderPath = Server.MapPath("~/MenuImages/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = DateTime.Now.Ticks + "_" + Path.GetFileName(fuImage.FileName);
                string savePath = Path.Combine(folderPath, fileName);
                fuImage.SaveAs(savePath);

                imageUrl = "~/MenuImages/" + fileName;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SaveMenuItem", con);
                cmd.CommandType = CommandType.StoredProcedure;

                object menuID = isNew ? (object)DBNull.Value : Convert.ToInt32(hfMenuID.Value);

                cmd.Parameters.AddWithValue("@MenuID", menuID);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                cmd.Parameters.AddWithValue("@Priority", priority);
                cmd.Parameters.AddWithValue("@IsAvailable", chkIsAvailable.Checked);

                cmd.ExecuteScalar();
            }

            pnlForm.Visible = false;
            LoadMenuItems();
        }

    }
}