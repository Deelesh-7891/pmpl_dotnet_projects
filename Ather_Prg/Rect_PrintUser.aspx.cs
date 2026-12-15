using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;

using System.Text.RegularExpressions;
using System.Globalization;

public partial class Rect_Print : System.Web.UI.Page
{
    DB db = new DB();
    decimal sumFooterValue = 0;
    decimal total = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["recname"] == null)
        {
            Response.Redirect("SignIn.aspx", false);
        }
        if (!Page.IsPostBack)
        {
            filldetails();
        }
    }

    public void filldetails()
    {
        string str = "select * from Rect_Details left outer join SalesPersonMaster on SalPerId = SPId where Rect_Details.TransId = " + Request.QueryString["printid"] + "";
        DataSet ds = db.GetData(str);

        string str1 = "select * from Location where DMS_Code = '" + Session["LocationCode"] + "'";
        DataSet ds1 = db.GetData(str1);

        lblLocAdd.Text = ds1.Tables[0].Rows[0]["LocAddress"].ToString();
        lblRecNo.Text = ds.Tables[0].Rows[0]["RectNo"].ToString();
        //lblRecDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["RecDate"]).ToShortDateString();
        lblRecDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["RecDate"]).ToString("dd/MM/yyyy");
        //lblOrderId.Text = ds.Tables[0].Rows[0]["OrderId"].ToString();
        //lblcustId.Text = ds.Tables[0].Rows[0]["CustId"].ToString();
        lblcustId.Text = ds.Tables[0].Rows[0]["CustId"].ToString() + ds.Tables[0].Rows[0]["VINNo"].ToString().ToUpper();
        lblCustName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        lblInvNo.Text = ds.Tables[0].Rows[0]["InvoiceNo"].ToString();
        lblPhoneNo.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
        lblPincode.Text = ds.Tables[0].Rows[0]["Pin"].ToString();
        lblCustGSTIN.Text = ds.Tables[0].Rows[0]["Cust_GSTNo"].ToString();
        lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
        lblTransNo.Text = ds.Tables[0].Rows[0]["TransNumber"].ToString();
        lblDepositerBank.Text = ds.Tables[0].Rows[0]["DepositBank"].ToString();
        lblRemarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
        lblPayMode.Text = ds.Tables[0].Rows[0]["ModeOfPayment"].ToString();
        lblSP.Text = ds.Tables[0].Rows[0]["EmpName"].ToString();
        //lblAmount.Text = ds.Tables[0].Rows[0]["RecAmount"].ToString();
        //amount_in_words.Text = ConvertNumberToWords(Convert.ToInt32(lblAmount.Text)).ToUpper() + " ONLY";


        object dbVal = ds.Tables[0].Rows[0]["RecAmount"];
        string raw = dbVal == DBNull.Value ? "0" : dbVal.ToString().Trim();

        lblAmount.Text = raw;                             // show raw value
        amount_in_words.Text = ConvertAmountTextToWords(raw);  // convert & show words
        //string script = $"convertAmountToWords('{lblAmount.Text}');";
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "amountWords", script, true);

    }

    private string ConvertAmountTextToWords(string amountText)
    {
        if (string.IsNullOrWhiteSpace(amountText)) return string.Empty;

        decimal amount;
        var styles = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;

        // Try parsing with current culture and invariant culture
        if (!decimal.TryParse(amountText, styles, CultureInfo.CurrentCulture, out amount)
            && !decimal.TryParse(amountText, styles, CultureInfo.InvariantCulture, out amount))
        {
            // last resort: remove everything except digits, dot and minus
            string cleaned = Regex.Replace(amountText, @"[^\d\.\-]", "");
            if (!decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                return "INVALID AMOUNT";
        }

        long rupees = (long)Math.Truncate(amount);
        int paise = (int)Math.Round((amount - rupees) * 100);

        string words = ConvertNumberToWords(rupees).ToUpperInvariant();

        if (paise > 0)
            words += " AND " + ConvertNumberToWords(paise).ToUpperInvariant() + " PAISE ONLY";
        else
            words += " ONLY";

        return words;
    }

    public static string ConvertNumberToWords(long number)
    {
        if (number == 0) return "ZERO";
        if (number < 0) return "MINUS " + ConvertNumberToWords(Math.Abs(number));

        string words = "";

        if ((number / 10000000) > 0)
        {
            words += ConvertNumberToWords(number / 10000000) + " CRORE ";
            number %= 10000000;
        }
        if ((number / 100000) > 0)
        {
            words += ConvertNumberToWords(number / 100000) + " LAKH ";
            number %= 100000;
        }
        if ((number / 1000) > 0)
        {
            words += ConvertNumberToWords(number / 1000) + " THOUSAND ";
            number %= 1000;
        }
        if ((number / 100) > 0)
        {
            words += ConvertNumberToWords(number / 100) + " HUNDRED ";
            number %= 100;
        }

        if (number > 0)
        {
            if (words != "") words += "AND ";
            string[] unitsMap = { "", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN" };
            string[] tensMap = { "", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY" };

            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += " " + unitsMap[number % 10];
            }
        }

        return words.Trim();
    }



}