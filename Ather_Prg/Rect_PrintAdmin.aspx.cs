using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using RMG;

public partial class Transaction_Voucher_Print : System.Web.UI.Page
{
    DB db = new DB();
    decimal sumFooterValue = 0;
    decimal total = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["LocationCode"] == null)
        //{
        //    Response.Redirect("User_Login.aspx", false);
        //}

        if (!Page.IsPostBack)
        {
            filldetails();
        }
    }

    public void filldetails()
    {
        string str = "select * from Trans_Details where Trans_Details.TransId = " + Request.QueryString["printid"] + "";
        DataSet ds = db.GetData(str);

        lblVRegNo.Text = ds.Tables[0].Rows[0]["VehRegNo"].ToString();
        lblRecNo.Text = ds.Tables[0].Rows[0]["RectNo"].ToString();
        lblRecDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["TransDate"]).ToShortDateString();
        lblPolicyNo.Text = ds.Tables[0].Rows[0]["PolicyNumber"].ToString();
        lblcustId.Text = ds.Tables[0].Rows[0]["CustId"].ToString();
        lblCustName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        lblInsurerName.Text = ds.Tables[0].Rows[0]["InsurerName"].ToString();
        lblInsutype.Text = ds.Tables[0].Rows[0]["InsuType"].ToString();
        lblPayMode.Text = ds.Tables[0].Rows[0]["ModeOfPayment"].ToString();
        lblTransNo.Text = ds.Tables[0].Rows[0]["TransNumber"].ToString();
        //lblChqDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["ChequeDate"]).ToShortDateString(); 
        lblDrawerBank.Text = ds.Tables[0].Rows[0]["DrawerBank"].ToString();
        lblDepositerBank.Text = ds.Tables[0].Rows[0]["DepositBank"].ToString();
        lblRemarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
        lblAmount.Text = ds.Tables[0].Rows[0]["RecAmount"].ToString();
        lblInstype.Text = ds.Tables[0].Rows[0]["InstrumentNumber"].ToString();
        lblRefNo.Text = ds.Tables[0].Rows[0]["RefID"].ToString();
        lblBankAccNo.Text = ds.Tables[0].Rows[0]["HSBCActNo"].ToString();
    }

    public static string ConvertNumbertoWords(int number)
    {
        if (number == 0)
            return "ZERO";
        if (number < 0)
            return "minus " + ConvertNumbertoWords(Math.Abs(number));
        string words = "";

        if ((number / 1000000000) > 0)
        {
            words += ConvertNumbertoWords(number / 1000000000) + " Billion ";
            number %= 1000000000;
        }

        if ((number / 10000000) > 0)
        {
            words += ConvertNumbertoWords(number / 10000000) + " Crore ";
            number %= 10000000;
        }

        if ((number / 1000000) > 0)
        {
            words += ConvertNumbertoWords(number / 1000000) + " MILLION ";
            number %= 1000000;
        }
        if ((number / 1000) > 0)
        {
            words += ConvertNumbertoWords(number / 1000) + " THOUSAND ";
            number %= 1000;
        }
        if ((number / 100) > 0)
        {
            words += ConvertNumbertoWords(number / 100) + " HUNDRED ";
            number %= 100;
        }
        if (number > 0)
        {
            if (words != "")
                words += "AND ";
            var unitsMap = new[] { "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN" };
            var tensMap = new[] { "ZERO", "TEN", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY" };

            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += " " + unitsMap[number % 10];
            }
        }
        return words;
    }


}