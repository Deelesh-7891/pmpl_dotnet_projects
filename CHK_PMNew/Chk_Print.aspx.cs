using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using RMG;

public partial class Transaction_Voucher_Print : System.Web.UI.Page
{
    DB db = new DB();
    decimal sumFooterValue = 0;
    decimal total = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LocationCode"] == null)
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
        //lblCompanyName.Text = (db.GetData("select CompanyName from CompanySetup").Tables[0].Rows[0][0]).ToString();
        string str = "select CHKMaster.* from CHKMaster where CHKMaster.CHKId = " + Request.QueryString["printid"] + " ";
        DataSet ds = db.GetData(str);

        string str1 = "select CHKMaster.*,CHKPriceList_Normal.* from CHKMaster inner join CHKPriceList_Normal on CHKPriceList_Normal.Model_Code = CHKMaster.VariantCode ";
        str1 += " where CHKMaster.CHKId = " + Request.QueryString["printid"] + "";
        DataSet ds1 = db.GetData(str1);

        lblCustName.Text = ds.Tables[0].Rows[0]["CUSTOMER_NAME"].ToString();
        lblFName.Text = ds.Tables[0].Rows[0]["Father_NAME"].ToString();
        lblFtitle.Text = ds.Tables[0].Rows[0]["FTitle"].ToString();
        lblInvNo.Text = ds.Tables[0].Rows[0]["DMSInvoiceNo"].ToString();
        lblInvDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["DMSInvoiceDate"]).ToString("dd/MM/yyyy");
        lblAdd.Text = ds.Tables[0].Rows[0]["Add1"].ToString();
        lblCHKNo.Text = ds.Tables[0].Rows[0]["CHKListNo"].ToString();
        lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
        lblPAN.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
        lblCustId.Text = ds.Tables[0].Rows[0]["CustId"].ToString();
        lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
        lblPin.Text = ds.Tables[0].Rows[0]["Pincode"].ToString();
        lblDOB.Text = ds.Tables[0].Rows[0]["DoAmount"].ToString();
        lblMobileNo.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();
        lblPhone.Text = ds.Tables[0].Rows[0]["GSTIN"].ToString();
        lblNominee.Text = ds.Tables[0].Rows[0]["NomineeName"].ToString();
        lblDOM.Text = ds.Tables[0].Rows[0]["CustomerType"].ToString();
        lblNomineeRelation.Text = ds.Tables[0].Rows[0]["NomineeRelation"].ToString();
        //if (ds.Tables[0].Rows[0]["NomineeDOB"] < '2019-04-01')
        //{
            lblNomineeAge.Text = ds.Tables[0].Rows[0]["NomineeDOB1"].ToString();
        //}
        lblFinancier.Text = ds.Tables[0].Rows[0]["FINANCER"].ToString();
        lblFinancierBranch.Text = ds.Tables[0].Rows[0]["FINANCERBranch"].ToString();
        lblLoanType.Text = ds.Tables[0].Rows[0]["LoanType"].ToString();
        lblPayoutAmt.Text = ds.Tables[0].Rows[0]["PayoutAmount"].ToString();
        lblVehModel.Text = ds.Tables[0].Rows[0]["VariantCode"].ToString();
        lblCorpName.Text = ds.Tables[0].Rows[0]["Corp_Description"].ToString();
        //lblCorpName.Text = ds.Tables[0].Rows[0]["Corp_Description"].ToString();
        lblCorpCode.Text = ds.Tables[0].Rows[0]["Corp_Code"].ToString();
        lblexchOffer.Text = ds.Tables[0].Rows[0]["Exch_Offer"].ToString();
        lblConsOffer.Text = ds.Tables[0].Rows[0]["Cons_Offer"].ToString();
        lblAddnlOffer.Text = ds.Tables[0].Rows[0]["Addnl_Offer"].ToString();
        lblMSSFOffer.Text = ds.Tables[0].Rows[0]["MSSFOffer"].ToString();
        lblCorpOffer.Text = ds.Tables[0].Rows[0]["Corp_Amount"].ToString();
        lblTotalOffer.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["Corp_Amount"])+ Convert.ToDecimal(ds.Tables[0].Rows[0]["Cons_Offer"])+ Convert.ToDecimal(ds.Tables[0].Rows[0]["Exch_Offer"])+ Convert.ToDecimal(ds.Tables[0].Rows[0]["Addnl_Offer"])+ Convert.ToDecimal(ds.Tables[0].Rows[0]["MSSFOffer"])).ToString();
        lblFastTag.Text = ds.Tables[0].Rows[0]["FastTag_Amount"].ToString();
        lblTCSChrg.Text = ds.Tables[0].Rows[0]["TCS_Deduction"].ToString();
        lblInvAmt.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["Cost_OfVehicle"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["TCS_Deduction"])).ToString();
        lblMCPChrg.Text = ds.Tables[0].Rows[0]["MCP_Charges"].ToString();
        lblInsComm.Text = ds.Tables[0].Rows[0]["Insu_Amount"].ToString();
        lblInsType.Text = ds.Tables[0].Rows[0]["Insu_Type"].ToString();
        lblIsAccInsu.Text = ds.Tables[0].Rows[0]["IsAccInsu"].ToString();
        lblAccInsu.Text = ds.Tables[0].Rows[0]["AccInsu"].ToString();
        lblExtdWarr.Text = ds.Tables[0].Rows[0]["EW_Amount"].ToString();
        lblEWType.Text = ds.Tables[0].Rows[0]["EW_Type"].ToString();
        lblAccess.Text = ds.Tables[0].Rows[0]["MGA_Amount"].ToString();
        lblRTOCharges.Text = ds.Tables[0].Rows[0]["RTO_Amount"].ToString();
        lblRTOType.Text = ds.Tables[0].Rows[0]["RTP_Type"].ToString();
        lblNexaAuto.Text = ds.Tables[0].Rows[0]["AutoCard_Amount"].ToString();
        lblTotAmt.Text = ds.Tables[0].Rows[0]["OnRoad_Amount"].ToString();

        
        lblChassis.Text = ds.Tables[0].Rows[0]["ChassisNumber"].ToString();
        //lblPayoutAmt.Text = ds.Tables[0].Rows[0][""].ToString();
        lblEngineNo.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString();
        lblKey.Text = ds.Tables[0].Rows[0]["KeyNumber"].ToString();
        lblColor.Text = ds.Tables[0].Rows[0]["ColorDescription"].ToString();
        lblCostofVeh.Text = ds.Tables[0].Rows[0]["Cost_OfVehicle"].ToString();
        lblExShowroom.Text = ds.Tables[0].Rows[0]["Ex_Showroom"].ToString();

        //lblDiffAmt.Text = ds.Tables[0].Rows[0]["Ex_Showroom"].ToString();
        //lblInsComm.Text = ds1.Tables[0].Rows[0]["Insurance_1Plus3"].ToString();
        lblExtdWarr.Text = ds.Tables[0].Rows[0]["EW_Amount"].ToString();
        lblExecutiveName.Text = ds.Tables[0].Rows[0]["DSE_1"].ToString();
        lblSDSE.Text = ds.Tables[0].Rows[0]["DSE_2"].ToString();
        lblPreparedBy.Text = ds.Tables[0].Rows[0]["Team_Leader"].ToString();
        lblRemarks.Text = ds.Tables[0].Rows[0]["CHKDescription"].ToString();
        lblMCDcharge.Text = ds.Tables[0].Rows[0]["MCDParkChrg"].ToString();
        lblHPNcharge.Text = ds.Tables[0].Rows[0]["HPNchrg"].ToString();
        lblCCPType.Text = ds.Tables[0].Rows[0]["CCPType"].ToString();

        //string word = ConvertNumbertoWords(Convert.ToInt32(ds.Tables[0].Rows[0]["NetValue"]));

        //lblvno.Text = ds.Tables[0].Rows[0]["InvNo"].ToString();

        //lblvdate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["InvDate"]).ToShortDateString();
        //if (ds.Tables[0].Rows[0]["CustName"] != "")
        //{
        //    //lblmkt.Visible = true;
        //    lblCustomer.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        //    //lblMktplace.Text = ds.Tables[0].Rows[0]["MktplaceName"].ToString();
        //}
        //else
        //{
        //    lblCustomer.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        //}
        //lblqty.Text = ds.Tables[0].Rows[0]["TotInvQty"].ToString();
        //lbltotal.Text = ds.Tables[0].Rows[0]["TotInvValue"].ToString();
        //lbltax.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["TTax"]) / 2).ToString();
        //lblSGST.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["TTax"]) / 2).ToString();
        //if (Convert.ToDouble(ds.Tables[0].Rows[0]["TDis"]) > 0)
        //{
        //    vcrdetails.Columns[5].Visible = true;
        //    vcrdetails.Columns[6].Visible = true;
        //    cap.Visible = true;
        //    lblDis.Visible = true;
        //    lblDis.Text = ds.Tables[0].Rows[0]["TDis"].ToString();
        //}

        //if (Convert.ToDouble(ds.Tables[0].Rows[0]["CreditNoteAmt"]) > 0)
        //{
        //    capcreditnote.Visible = true;
        //    lblCreditNote.Visible = true;
        //    lblCreditNote.Text = ds.Tables[0].Rows[0]["CreditNoteAmt"].ToString();
        //}

        //lblGtotal.Text = ds.Tables[0].Rows[0]["NetValue"].ToString();
        //lblamountwords.Text = word.ToString();

        string strdlt = "select CHKPaymentDtl.* from CHKPaymentDtl inner join CHKMaster on CHKPaymentDtl.CHKId = CHKMaster.CHKId where CHKPaymentDtl.CHKId = " + Request.QueryString["printid"] + "";
        //DataSet ds2 = db.GetData(strdlt);
        //vcrdetails.DataSource = ds2;
        //vcrdetails.DataBind();


        string constr = "Data Source=192.168.2.222;initial catalog=PMPL_AMSDB;User Id = sa;Password = #Jiya%Kaise^Jaaye@you!Bin;";
        //string constr = ConfigurationManager.ConnectionStrings["cis1"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            using (SqlCommand cmd = new SqlCommand(strdlt))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    using (DataTable dt = new DataTable())
                    {
                        sda.Fill(dt);
                        vcrdetails.DataSource = dt;
                        vcrdetails.DataBind();

                        //Calculate Sum and display in Footer Row
                        total = dt.AsEnumerable().Sum(row => row.Field<decimal>("PaymentAmount"));
                        vcrdetails.FooterRow.Cells[3].Text = "Total Recd. Amount";
                        vcrdetails.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                        vcrdetails.FooterRow.Cells[4].Text = total.ToString("N2");
                        vcrdetails.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Right;
                    }
                }
            }
        }

        lblDiffAmt.Text = (total - Convert.ToDecimal(lblTotAmt.Text)).ToString();


        string strdlt1 = "select CHK_Offer_Dtl.* from CHK_Offer_Dtl inner join CHKMaster on CHK_Offer_Dtl.CHKId = CHKMaster.CHKId where CHK_Offer_Dtl.CHKId = " + Request.QueryString["printid"] + "";
        //DataSet ds = new DataSet();
        ds = db.GetData(strdlt1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(strdlt1))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            GrdOffer.DataSource = dt;
                            GrdOffer.DataBind();

                            //Calculate Sum and display in Footer Row
                            total = dt.AsEnumerable().Sum(row => row.Field<decimal>("Total_Offer"));
                            GrdOffer.FooterRow.Cells[1].Text = "Total";
                            GrdOffer.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                            GrdOffer.FooterRow.Cells[2].Text = total.ToString("N2");
                        }
                    }
                }
            }
        }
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

    protected void vcrdetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    string lblitemtotal = ((Label)e.Row.FindControl("lblitemtotal")).Text;
        //    decimal totalvalue = Convert.ToDecimal(lblitemtotal);
        //    e.Row.Cells[4].Text = totalvalue.ToString();
        //    sumFooterValue += totalvalue;
        //}


        //if (e.Row.RowType == DataControlRowType.Footer)
        //{
        //    Label lbl = (Label)e.Row.FindControl("lblGtotal");
        //    lbl.Text = sumFooterValue.ToString();
        //}
    }
}