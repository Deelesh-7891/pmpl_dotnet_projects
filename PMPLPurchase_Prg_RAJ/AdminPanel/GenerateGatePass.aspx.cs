using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Drawing;
using System.Web;

public partial class Admin_Masters_GenerateGatePass : System.Web.UI.Page
{
    DB db = new DB();
    DataTable tbl = new DataTable();
    DataSet ds = new DataSet();
    DataSet ds1 = new DataSet();
    DataSet ds2 = new DataSet();
    SqlCommand cmd = new SqlCommand();
    decimal sumFooterValue = 0;
    decimal total = 0;
    private object textBox1;
    public long text { get; private set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LocationCode"] == null)
        {
          //  Response.Redirect("GenerateGatePass.aspx", false);
        }

        if (!Page.IsPostBack)
        {
            filldetailsnew();


        }
    }

    public void btn_Whatsapp_click(object sender, EventArgs e)
    {
     //   Process.Start("https://api.whatsapp.com/send?phone=91" + lblmobile.Text);


        //Process.Start("whatsapp://send?phone="+ lblmobile.Text);


    }


    public void filldetailsnew()
    {
        string str = "";
        string str1 = "";
        Document document = new Document(PageSize.A4, 88f, 88f, 10f, 10f);
        iTextSharp.text.Font NormalFont = FontFactory.GetFont("Arial", 12, BaseColor.BLACK);
        using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
        {
            PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
            Phrase phrase = null;
            PdfPCell cell = null;
            PdfPTable table = null;

            document.Open();

            //Header Table
            table = new PdfPTable(2);
            table.TotalWidth = 550f;
            table.LockedWidth = true;
            table.SetWidths(new float[] { 1f, 1f });

             str1 = "Select stock_transaction.id,source_loc, loc_name, dest_loc, remark, rec_by, issu_by, stock_transaction.rec_date,gatepass_date,stock_transaction.added_on,ack_status,stock_transaction_qty.qty,Trans_id From stock_transaction";
             str1 += "INNER JOIN stock_location ON stock_transaction.source_loc = stock_location.loc_id ";
             str1 += "INNER JOIN stock_transaction_qty ON stock_transaction.id = stock_transaction_qty.trans_id ";
            str1 += "where stock_transaction.id = '" + Request.QueryString["printid"] + "'";
              DataSet ds = db.GetData(str1);


              cell = ImageCell("~/images/pmpllogo.png", 30f, PdfPCell.ALIGN_LEFT);
              cell.Colspan = 2;
             table.AddCell(cell);


            phrase = new Phrase();
            // phrase.Add(new Chunk("\n", FontFactory.GetFont("Arial", 18, BaseColor.BLACK)));
            //phrase.Add(new Chunk("(Authorised Maruti Suzuki Dealer)", FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            //phrase.Add(new Chunk("\n"));
            //phrase.Add(new Chunk("Location Code :", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            //  phrase.Add(new Chunk(Session["LocationCode"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.BorderWidthBottom = 1f;
             cell.Colspan = 2;
            //  cell.Padding = 13;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("StockOut/Material Gate Pass\n", FontFactory.GetFont("Arial", 13, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.BorderWidthTop = 1f;
            cell.BorderWidthBottom = 1f;
            cell.Colspan = 2;
            // cell.Padding = 5;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Transaction Id:       ", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
           // phrase.Add(new Chunk(ds.Tables[0].Rows[0]["id"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Source Location:           ", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            //phrase.Add(new Chunk(ds.Tables[0].Rows[0]["ConsumerOffer"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Destination Location:         ", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
          //  phrase.Add(new Chunk(ds.Tables[0].Rows[0]["ExchangeOffer"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Remark:          ", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
          //  phrase.Add(new Chunk(ds.Tables[0].Rows[0]["CorporateOffer"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Received By:          ", FontFactory.GetFont("Arial", 12, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
         //   phrase.Add(new Chunk(Totdis, FontFactory.GetFont("Arial", 12, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Received Date:       ", FontFactory.GetFont("Arial", 12, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
         //   phrase.Add(new Chunk(CostofVeh, FontFactory.GetFont("Arial", 12, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Create Date:       ", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
          //  phrase.Add(new Chunk(ds.Tables[0].Rows[0]["Insurance"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Created By:", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
          //  phrase.Add(new Chunk(ds.Tables[0].Rows[0]["ExtendedWarranty"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);


            phrase = new Phrase();
            phrase.Add(new Chunk("Status:", FontFactory.GetFont("Arial", 10, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
          //  phrase.Add(new Chunk(ds.Tables[0].Rows[0]["Accessories"].ToString(), FontFactory.GetFont("Arial", 10, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Product Code.\n", FontFactory.GetFont("Arial", 13, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.BorderWidthTop = 1f;
            //cell.Colspan = 2;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("Qty Transfer.\n", FontFactory.GetFont("Arial", 13, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_RIGHT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.BorderWidthTop = 1f;
            //cell.Colspan = 2;
            table.AddCell(cell);

         

            phrase = new Phrase();
            phrase.Add(new Chunk("For(Prem Motors Pvt. Ltd.)\n", FontFactory.GetFont("Arial", 12, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_RIGHT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.BorderWidthTop = 1f;
            cell.BorderWidthBottom = 1f;
            cell.PaddingTop = 20;
            cell.Colspan = 2;
            table.AddCell(cell);

            phrase = new Phrase();
            phrase.Add(new Chunk("DELHI -HARYANA -MADHYA PRADESH -RAJASTHAN -UTTARAKHAND -UTTAR PRADESH", FontFactory.GetFont("Arial", 12, BaseColor.BLUE)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_CENTER);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.BorderWidthTop = 1f;
            cell.BorderWidthBottom = 1f;
            cell.Padding = 5;
            cell.Colspan = 2;
            cell.BackgroundColor = BaseColor.YELLOW;
            table.AddCell(cell);

            document.Add(table);
            PdfContentByte content = writer.DirectContent;
            iTextSharp.text.Rectangle rectangle = new iTextSharp.text.Rectangle(document.PageSize);
            rectangle.Top -= document.TopMargin;
            rectangle.Bottom += document.BottomMargin;
            content.SetColorStroke(BaseColor.GRAY);
            content.Rectangle(rectangle.Left, rectangle.Bottom, rectangle.Width, rectangle.Height);
            content.Stroke();

            document.Close();
            byte[] bytes = memoryStream.ToArray();
            memoryStream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Employee.pdf");
            Response.ContentType = "application/pdf";
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();

        }


        string str5 = "select * from LocAddressDetail where DMS_Code = '" + Session["LocationCode"] + "'";
        ds1 = db.GetData(str);


        //lblAdd1.Text = ds1.Tables[0].Rows[0]["Add1"].ToString();
        //lblAdd2.Text = ds1.Tables[0].Rows[0]["Add2"].ToString();
        //lblLocCity.Text = ds1.Tables[0].Rows[0]["LocCity"].ToString();
        //lblPincode.Text = ds1.Tables[0].Rows[0]["Pincode"].ToString();
        //lblContactNo.Text = ds1.Tables[0].Rows[0]["ContactNo"].ToString();
        //lblLocEmail.Text = ds1.Tables[0].Rows[0]["LocEmail"].ToString();

    }

    protected void vcrdetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    public void filldetailsnew1()
    {
        string id = "1234567";
        string address = "Jaipur, Rajasthan";
        string dob = "09/13/80";
        Document document = new Document(PageSize.A4, 88f, 88f, 10f, 10f);
        iTextSharp.text.Font NormalFont = FontFactory.GetFont("Arial", 12, BaseColor.BLACK);
        //Font NormalFont = FontFactory.GetFont("Arial", 12, Font.NORMAL, Color.BLACK);
        using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
        {
            PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
            Phrase phrase = null;
            PdfPCell cell = null;
            PdfPTable table = null;
            //Color color = null;

            document.Open();

            //Header Table
            table = new PdfPTable(2);
            table.TotalWidth = 500f;
            table.LockedWidth = true;
            table.SetWidths(new float[] { 0.3f, 0.7f });

            phrase = new Phrase();
            phrase.Add(new Chunk("Excelasoft Pvt Ltd\n\n", FontFactory.GetFont("Arial", 16, BaseColor.RED)));
            phrase.Add(new Chunk("Goregaon,\n", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)));
            phrase.Add(new Chunk("Mumbai,\n", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)));
            phrase.Add(new Chunk("Maharashtra, India", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(2);
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.SetWidths(new float[] { 0.3f, 1f });
            table.SpacingBefore = 20f;

            //Employee Details
            cell = PhraseCell(new Phrase("Employee Record", FontFactory.GetFont("Arial", 12, BaseColor.BLACK)), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            table.AddCell(cell);
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 30f;
            table.AddCell(cell);

            table = new PdfPTable(2);
            table.SetWidths(new float[] { 0.5f, 2f });
            table.TotalWidth = 340f;
            table.LockedWidth = true;
            table.SpacingBefore = 20f;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;

            table.AddCell(PhraseCell(new Phrase("Name:", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            table.AddCell(PhraseCell(new Phrase("variable", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);

            table.AddCell(PhraseCell(new Phrase("Designation:", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            table.AddCell(PhraseCell(new Phrase("Software Engineer", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);

            //Employee Id
            table.AddCell(PhraseCell(new Phrase("Employee code:", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            table.AddCell(PhraseCell(new Phrase("000" + id, FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);


            //Address
            table.AddCell(PhraseCell(new Phrase("Address:", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            phrase = new Phrase(new Chunk(address + "\n", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)));
            phrase.Add(new Chunk("Mumbai" + "\n", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)));
            phrase.Add(new Chunk("Maharashtra" + " " + "India" + " " + "400097", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)));
            table.AddCell(PhraseCell(phrase, PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);

            //Date of Birth
            table.AddCell(PhraseCell(new Phrase("Date of Birth:", FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            table.AddCell(PhraseCell(new Phrase(Convert.ToDateTime(dob).ToString(), FontFactory.GetFont("Arial", 8, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);
            document.Add(table);
            document.Close();
            byte[] bytes = memoryStream.ToArray();
            memoryStream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Employee.pdf");
            Response.ContentType = "application/pdf";
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
        }
    }


    private static void DrawLine(PdfWriter writer, float x1, float y1, float x2, float y2, Color color)
    {
        PdfContentByte contentByte = writer.DirectContent;
        //contentByte.SetColorStroke(color);
        contentByte.MoveTo(x1, y1);
        contentByte.LineTo(x2, y2);
        contentByte.Stroke();
    }

    private static PdfPCell PhraseCell(Phrase phrase, int align)
    {
        PdfPCell cell = new PdfPCell(phrase);
        cell.BorderColor = BaseColor.GRAY;
        cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
        cell.HorizontalAlignment = align;
        //cell.BorderWidthBottom = 1f;
        cell.PaddingBottom = 2f;
        cell.PaddingTop = 0f;
        return cell;
    }


    private static PdfPCell ImageCell(string path, float scale, int align)
    {
        //path = "~/images/Arena.jpg";
        iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(HttpContext.Current.Server.MapPath(path));
        image.ScalePercent(scale);
        PdfPCell cell = new PdfPCell(image);
        cell.BorderColor = BaseColor.WHITE;
        cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
        cell.HorizontalAlignment = align;
        cell.PaddingBottom = 0f;
        cell.PaddingTop = 0f;
        return cell;
    }




}