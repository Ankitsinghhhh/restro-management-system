using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace restro_management_system
{
    public partial class PaymentSuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["OrderID"] != null)
                    lblOrderID.Text = Request.QueryString["OrderID"];
                else
                    lblOrderID.Text = "N/A";
            }
        }
        protected void btnDownloadBill_Click(object sender, EventArgs e)
        {
            string orderId = lblOrderID.Text;
            if (string.IsNullOrEmpty(orderId) || orderId == "N/A")
                return;

            string cs = ConfigurationManager.ConnectionStrings["myconnection"].ConnectionString;
            DataTable dtOrder = new DataTable();


            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("GenerateOrderBill", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@OrderId", Convert.ToInt32(orderId)); 
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtOrder);
                }
            }

            if (dtOrder.Rows.Count == 0) return;

            using (MemoryStream ms = new MemoryStream())
            {
                Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);
                pdfDoc.Open();

                BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                Font restFont = new Font(bf, 22, Font.BOLD, BaseColor.BLUE);
                Font titleFont = new Font(bf, 16, Font.BOLD, BaseColor.BLACK);
                Font headerFont = new Font(bf, 12, Font.BOLD, BaseColor.BLACK);
                Font bodyFont = new Font(bf, 12, Font.NORMAL, BaseColor.BLACK);

                Paragraph restaurant = new Paragraph("🍽️  My Restaurant  🍽️", restFont);
                restaurant.Alignment = Element.ALIGN_CENTER;
                restaurant.SpacingAfter = 15f;
                pdfDoc.Add(restaurant);

              
                Paragraph title = new Paragraph("BILL RECEIPT", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                pdfDoc.Add(title);

              
                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 70;
                table.HorizontalAlignment = Element.ALIGN_CENTER;
                table.SpacingAfter = 20f;

                table.AddCell(new PdfPCell(new Phrase("Order ID", headerFont)));
                table.AddCell(new PdfPCell(new Phrase(dtOrder.Rows[0]["OrderID"].ToString(), bodyFont)));

                table.AddCell(new PdfPCell(new Phrase("Order Date", headerFont)));
                table.AddCell(new PdfPCell(new Phrase(Convert.ToDateTime(dtOrder.Rows[0]["OrderDate"]).ToString("dd MMM yyyy"), bodyFont)));

                table.AddCell(new PdfPCell(new Phrase("Total Amount", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("₹ " + dtOrder.Rows[0]["TotalAmount"].ToString(), bodyFont)));

                table.AddCell(new PdfPCell(new Phrase("Payment Method", headerFont)));
                table.AddCell(new PdfPCell(new Phrase(dtOrder.Rows[0]["PaymentMethod"].ToString(), bodyFont)));

                pdfDoc.Add(table);

             
                Paragraph itemHeader = new Paragraph("🧾 Items Purchased:", titleFont);
                itemHeader.Alignment = Element.ALIGN_LEFT;
                itemHeader.SpacingAfter = 8f;
                pdfDoc.Add(itemHeader);

                Paragraph items = new Paragraph(dtOrder.Rows[0]["Items"].ToString(), bodyFont);
                items.Alignment = Element.ALIGN_LEFT;
                items.SpacingAfter = 15f;
                pdfDoc.Add(items);

              
                pdfDoc.Add(new LineSeparator());

           
                Paragraph footer = new Paragraph("\n🙏 Thank you for visiting, Visit Again! 🙏", titleFont);
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingBefore = 20f;
                pdfDoc.Add(footer);

                pdfDoc.Close();
                writer.Close();

                
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", $"attachment;filename=Restaurant_Bill_{orderId}.pdf");
                Response.BinaryWrite(ms.ToArray());
                Response.Flush();
                Response.Close();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
    }

}