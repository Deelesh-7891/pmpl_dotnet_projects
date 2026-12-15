using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using iTextSharp.text;
using System.Web;

public partial class Transaction_Voucher_Print : System.Web.UI.Page
{
    DB db = new DB();
    DataTable tbl = new DataTable();
    DataSet ds = new DataSet();
    DataSet ds1 = new DataSet();
    SqlCommand cmd = new SqlCommand();
    decimal sumFooterValue = 0;
    decimal total = 0;
    private object textBox1;

    public long text { get; private set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LocationCode"] == null)
        {
            Response.Redirect("SignIn.aspx", false);
        }
        if (!Page.IsPostBack)
        {
            filldetails();


            ////Initialize HTML to PDF converter 
            //HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);
            //WebKitConverterSettings settings = new WebKitConverterSettings();
            ////Set WebKit path
            //settings.WebKitPath = Server.MapPath("~/QtBinaries");
            ////Assign WebKit settings to HTML converter
            //htmlConverter.ConverterSettings = settings;
            ////Get the current URL
            //string url = HttpContext.Current.Request.Url.AbsoluteUri;
            ////Convert URL to PDF
            //PdfDocument document = htmlConverter.Convert(url);
            ////Save the document
            //document.Save("Output.pdf", HttpContext.Current.Response, HttpReadType.Save);

        }
    }
    public void btn_Whatsapp_click (object sender, EventArgs e)
    {
         Process.Start("https://api.whatsapp.com/send?phone=91" + lblmobile.Text);

        ////Initialize HTML to PDF converter
        //HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);
        //WebKitConverterSettings settings = new WebKitConverterSettings();
        //// Set WebKit path
        //settings.WebKitPath = Server.MapPath("~/QtBinaries");
        //// Assign WebKit settings to HTML converter
        //htmlConverter.ConverterSettings = settings;
        //// Get the current URL
        //string url = HttpContext.Current.Request.Url.AbsolutePath;
        //// Convert URL to PDF
        //PdfDocument document = htmlConverter.Convert(url);
        //// Save the document
        //document.Save("Output.pdf", HttpContext.Current.Response, HttpReadType.Save);


    }
    public void filldetails()
    {
     // Ratan  //string str = "select * from LocAddressDetail where DMS_Code = '" + Session["LocationCode"] + "'";
        //ds1 = db.GetData(str);
        //lblAdd1.Text = ds1.Tables[0].Rows[0]["Add1"].ToString();
        //lblAdd2.Text = ds1.Tables[0].Rows[0]["Add2"].ToString();
        //lblLocCity.Text = ds1.Tables[0].Rows[0]["LocCity"].ToString();
        //lblPincode.Text = ds1.Tables[0].Rows[0]["Pincode"].ToString();
        //lblContactNo.Text = ds1.Tables[0].Rows[0]["ContactNo"].ToString();
        //lblLocEmail.Text = ds1.Tables[0].Rows[0]["LocEmail"].ToString();
        //String Str1 = "Select CustName,PhoneNo,City,Variant,Colour,Model,FeaulType,FinancierType,ExpDeliveryDate,Email,VariantCode,ExShowroomPrice,Insurance,ExtendedWarranty,Accessories,RTO,LoyaltyCard,ConsumerOffer,ExchangeOffer,CustomerQuotationHeader.CorporateOffer From CustomerQuotationHeader ";
        //Str1 += "INNER JOIN CustomerQuotationDetail on CustomerQuotationHeader.CustID = CustomerQuotationDetail.CustID ";
        //   // Str1 += "where CustID = '" + Request.QueryString["printid"] + "'";
        //     Str1 += "where CustomerQuotationHeader.CustID = '" + Request.QueryString["printid"] + "'";
        //    DataSet ds = db.GetData(Str1);

        ////Header
        //lblCustName.Text = ds.Tables[0].Rows[0]["CustName"].ToString();
        //lblmobile.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
        //lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
        //lblVariant.Text = ds.Tables[0].Rows[0]["Variant"].ToString();
        //lblColour.Text = ds.Tables[0].Rows[0]["Colour"].ToString();
        //lblModel.Text = ds.Tables[0].Rows[0]["Model"].ToString();
        //lblfueltype.Text = ds.Tables[0].Rows[0]["FeaulType"].ToString();
        //lblFinancier.Text = ds.Tables[0].Rows[0]["FinancierType"].ToString();
        //lblDate.Text = ds.Tables[0].Rows[0]["ExpDeliveryDate"].ToString();
        //lblEmailID.Text = ds.Tables[0].Rows[0]["Email"].ToString();

        ////Details
        //lblexshowroomprice.Text = ds.Tables[0].Rows[0]["ExShowroomPrice"].ToString();
        //lblinsurance.Text = ds.Tables[0].Rows[0]["Insurance"].ToString();
        //lblextendedwarranty.Text = ds.Tables[0].Rows[0]["ExtendedWarranty"].ToString();
        //lblAccessories.Text = ds.Tables[0].Rows[0]["Accessories"].ToString();
        //lblRTO.Text = ds.Tables[0].Rows[0]["RTO"].ToString();
        //lblloyaltyCard.Text = ds.Tables[0].Rows[0]["LoyaltyCard"].ToString();
        //lblConsOffer.Text = ds.Tables[0].Rows[0]["ConsumerOffer"].ToString();
        //lblExchangeoffer.Text = ds.Tables[0].Rows[0]["ExchangeOffer"].ToString();
        //lblCorporoffer.Text = ds.Tables[0].Rows[0]["CorporateOffer"].ToString();
        //lbldiscount.Text = (db.GetData("Select SUM (ConsumerOffer+CorporateOffer+ExchangeOffer) AS Addedvalues from CustomerQuotationDetail where CustID = '" + Request.QueryString["printid"] + "'").Tables[0].Rows[0]["Addedvalues"]).ToString();
        //lblcostofVehicle.Text = (db.GetData("Select (ExShowroomPrice-ConsumerOffer-CorporateOffer-ExchangeOffer) AS BasicValue from CustomerQuotationDetail where CustID = '" + Request.QueryString["printid"] + "'").Tables[0].Rows[0]["BasicValue"]).ToString();
        //lbltotalamount.Text = (db.GetData("Select SUM(ExShowroomPrice-ConsumerOffer-CorporateOffer+Insurance+ExtendedWarranty+Accessories+RTO+LoyaltyCard) AS BasicValue from CustomerQuotationDetail where CustID = '" + Request.QueryString["printid"] + "'").Tables[0].Rows[0]["BasicValue"]).ToString();

    }
   
    protected void vcrdetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
        }

}