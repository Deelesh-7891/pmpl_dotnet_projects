using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using RMG;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public partial class AdminPanel_Product_Add : System.Web.UI.Page
{
    DB db = new DB();
    DataSet ds = new DataSet();
    string filename1 = "";
    string Folder = "../upload/product/";
    string Model_Group = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillFinancer();
            FillDSE();
            FillCorpName();
            FillEWType();
            FillRTOType();
            FillInsType();
            FillMGAScheme();
            FillLoanType();
            FillPaymentMode();
            if (Request.QueryString["id"] != "")
            {
                FillDetails();
            }
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("CHK_Details_All.aspx");
    }

    public void clear()
    {
        //txtName.Text = "";
        //txtCode.Text = "";
        //txtPrice.Text = "";
        //txtCP.Text = "";
        //txtRemarks.Text = "";
    }

    public void FillPaymentMode()
    {
        DrpPaymentMode.Items.Add("Delivery Order");
        DrpPaymentMode.Items.Add("Demand Draft");
        DrpPaymentMode.Items.Add("Cash");
        DrpPaymentMode.Items.Add("Cheque Cleared");
        DrpPaymentMode.Items.Add("Cheque Un-Cleared");
        DrpPaymentMode.Items.Add("Cash");
        DrpPaymentMode.Items.Add("Credit Card/Debit Card");
        DrpPaymentMode.Items.Add("Credit Note");
        DrpPaymentMode.Items.Add("Old Car Value");
        DrpPaymentMode.Items.Add("Purchase Order");
        DrpPaymentMode.Items.Add("RTGS");
        DrpPaymentMode.Items.Add("UPI Payment");
        DrpPaymentMode.Items.Insert(0, "Select");
    }

    public void FillFinancer()
    {
        DrpFinancer.DataSource = db.GetDataTest("select * from CHK_FinancerName order by FiaancerName");
        DrpFinancer.DataTextField = "FiaancerName";
        DrpFinancer.DataValueField = "FinId";
        DrpFinancer.DataBind();
        DrpFinancer.Items.Insert(0, "Select Financer");
    }

    public void FillLoanType()
    {
        DrpLoanType.Items.Add("Self");
        DrpLoanType.Items.Add("Inhouse");
        DrpLoanType.Items.Add("Cash");
        DrpLoanType.Items.Insert(0, "Loan Type");
    }

    public void FillDSE()
    {
        DrpDSEName.DataSource = db.GetDataTest("select distinct * from CHK_Team_Structure order by Name");
        DrpDSEName.DataTextField = "Name";
        DrpDSEName.DataValueField = "EmpId";
        DrpDSEName.DataBind();
        DrpDSEName.Items.Insert(0, "Select DSE Name");
    }


    public void FillCorpName()
    {
       DrpCorpDes.DataSource = db.GetDataTest("select * from CHK_ISL_RMK_Master order by CorporateName");
        DrpCorpDes.DataTextField = "CorporateName";
        DrpCorpDes.DataValueField = "ISLRMKId";
        DrpCorpDes.DataBind();
        DrpCorpDes.Items.Insert(0, "Corporate Name");
    }

    public void FillInsType()
    {
       DrpInsuType.Items.Add("1Plus3");
        DrpInsuType.Items.Add("1Plus3_EPRT");
        DrpInsuType.Items.Add("3Plus3");
        DrpInsuType.Items.Add("3Plus3_EPRT");
        DrpInsuType.Items.Add("Commercial");
        DrpInsuType.Items.Add("None");
        DrpInsuType.Items.Insert(0, "Select");
    }

    public void FillEWType()
    {
        DrpEWType.Items.Add("Royal Platinum (5th Yr.)");
        DrpEWType.Items.Add("Platinum (4th Yr.)");
        DrpEWType.Items.Add("None");
        DrpEWType.Items.Insert(0, "Select");
    }
    public void FillRTOType()
    {
        DrpRTOType.Items.Add("Parmanent");
        DrpRTOType.Items.Add("Temporary");
        DrpRTOType.Items.Add("Commercial");
        DrpRTOType.Items.Add("RTO + TRC(Both)");
        DrpRTOType.Items.Add("None");
        DrpRTOType.Items.Insert(0, "Select");
    }

    public void FillMGAScheme()
    {
       DrpMGAType.Items.Add("Basic");
        DrpMGAType.Items.Add("Additional");
        DrpMGAType.Items.Add("None");
        DrpMGAType.Items.Insert(0, "Select");
    }


    public void FillDetails()
    {
        DataSet ds = db.GetData("select * from CHKMaster where CHKId=" + Request.QueryString["id"] + "");
        if (ds.Tables[0].Rows.Count > 0)
        {
            lblChkListNo.Text = ds.Tables[0].Rows[0]["CHKListNo"].ToString();
            Model_Group = ds.Tables[0].Rows[0]["Model_Group"].ToString();
            txtName.Text = ds.Tables[0].Rows[0]["CUSTOMER_NAME"].ToString();
            txtCustId.Text = ds.Tables[0].Rows[0]["CustId"].ToString();
            txtFatherName.Text = ds.Tables[0].Rows[0]["Father_NAME"].ToString();
            txtAddress.Text = ds.Tables[0].Rows[0]["Add1"].ToString();
            txtPANNo.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
            txtInvNo.Text = ds.Tables[0].Rows[0]["DMSInvoiceNo"].ToString();
            DrpFinancer.SelectedItem.Text = ds.Tables[0].Rows[0]["FINANCER"].ToString();
            txtFinBranch.Text = ds.Tables[0].Rows[0]["FINANCERBranch"].ToString();
            DrpLoanType.SelectedItem.Text = ds.Tables[0].Rows[0]["LoanType"].ToString();
            DrpDSEName.SelectedItem.Text = ds.Tables[0].Rows[0]["DSE_1"].ToString();
            txtTLName.Text = ds.Tables[0].Rows[0]["Team_Leader"].ToString();
            txtCorpCode.Text = ds.Tables[0].Rows[0]["Corp_Code"].ToString();
            DrpCorpDes.SelectedItem.Text = ds.Tables[0].Rows[0]["Corp_Description"].ToString();
            txtEXShowroom.Text = ds.Tables[0].Rows[0]["Ex_Showroom"].ToString();
            txtCorpAmount.Text = ds.Tables[0].Rows[0]["Corp_Amount"].ToString();
            txtDoAmount.Text = ds.Tables[0].Rows[0]["DOAmount"].ToString();
            txtConsOffer.Text = ds.Tables[0].Rows[0]["Cons_Offer"].ToString();
            txtAddnlOffer.Text = ds.Tables[0].Rows[0]["Addnl_Offer"].ToString();
            txtMssfOffer.Text = ds.Tables[0].Rows[0]["MssfOffer"].ToString();
            txtExchOffer.Text = ds.Tables[0].Rows[0]["Exch_Offer"].ToString();
            txtCostofVeh.Text = ds.Tables[0].Rows[0]["Cost_OfVehicle"].ToString();
            DrpInsuType.SelectedItem.Text = ds.Tables[0].Rows[0]["Insu_Type"].ToString();
            txtInsuAmt.Text = ds.Tables[0].Rows[0]["Insu_Amount"].ToString();
            txtAccInsu.Text = ds.Tables[0].Rows[0]["AccInsu"].ToString();
            DrpEWType.SelectedItem.Text = ds.Tables[0].Rows[0]["EW_Type"].ToString();
            txtEWAmt.Text = ds.Tables[0].Rows[0]["EW_Amount"].ToString();
            DrpMGAType.SelectedItem.Text = ds.Tables[0].Rows[0]["MGA_Scheme"].ToString();
            txtMGAAmt.Text = ds.Tables[0].Rows[0]["MGA_Amount"].ToString();
            DrpRTOType.SelectedItem.Text = ds.Tables[0].Rows[0]["RTP_Type"].ToString();
            txtRTO.Text = ds.Tables[0].Rows[0]["RTO_Amount"].ToString();
            txtAutoCard.Text = ds.Tables[0].Rows[0]["AutoCard_Amount"].ToString();
            txtMCDParkCharges.Text = ds.Tables[0].Rows[0]["MCDParkChrg"].ToString();
            txtHPNCharges.Text = ds.Tables[0].Rows[0]["HPNchrg"].ToString();
            txtFastTagAmt.Text = ds.Tables[0].Rows[0]["FastTag_Amount"].ToString();
            txtMCPCharges.Text = ds.Tables[0].Rows[0]["MCP_Charges"].ToString();
            txtTCS.Text = ds.Tables[0].Rows[0]["TCS_Deduction"].ToString();
            txtOnRoadAmt.Text = ds.Tables[0].Rows[0]["OnRoad_Amount"].ToString();
            txtRemarks.Text = ds.Tables[0].Rows[0]["CHKDescription"].ToString();
        }

        DataSet ds1 = db.GetData("select * from CHKPaymentDtl where CHKId=" + Request.QueryString["id"] + "");
        if (ds1.Tables[0].Rows.Count > 0)
        {
            Grd.DataSource = ds1;
            Grd.DataBind();
        }
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        db.ExecuteData("update CHKMaster set CUSTOMER_NAME = '"+ txtName.Text+ "',CustId = '" + txtCustId.Text + "',Father_NAME = '" + txtFatherName.Text + "',Add1 = '" + txtAddress.Text + "',PANNo = '" + txtPANNo.Text + "',DMSInvoiceNo = '" + txtInvNo.Text + "',FINANCER = '" + DrpFinancer.SelectedItem.Text + "', FINANCERBranch = '"+txtFinBranch.Text+"' , LoanType = '" + DrpLoanType.SelectedItem.Text + "',DSE_1 = '" + DrpDSEName.SelectedItem.Text + "', Team_Leader = '" + txtTLName.Text + "', Corp_Code = '" + txtCorpCode.Text + "', Corp_Description = '" + DrpCorpDes.SelectedItem.Text + "', Ex_Showroom = " + txtEXShowroom.Text + ", Corp_Amount = "+ txtCorpAmount.Text+ ", DOAmount =  " + txtDoAmount.Text + ", Cons_Offer = " + txtConsOffer.Text + ", Exch_Offer = " + txtExchOffer.Text + ", Addnl_Offer = " + txtAddnlOffer.Text + ", Cost_OfVehicle = "+txtCostofVeh.Text+", Insu_Type = '" + DrpInsuType.SelectedItem.Text + "', Insu_Amount = " + txtInsuAmt.Text + ", AccInsu = " + txtAccInsu.Text + ",EW_Type = '" + DrpEWType.SelectedItem.Text + "', EW_Amount = " + txtEWAmt.Text + ",RTP_Type = '" + DrpRTOType.SelectedItem.Text + "', RTO_Amount = " + txtRTO.Text + ",MGA_Scheme = '" + DrpMGAType.SelectedItem.Text + "', MGA_Amount = " + txtMGAAmt.Text + ", AutoCard_Amount = " + txtAutoCard.Text + ", FastTag_Amount = " + txtFastTagAmt.Text + ",MCDParkChrg = " + txtMCDParkCharges.Text + ",HPNchrg = " + txtHPNCharges.Text +", TCS_Deduction = " + txtTCS.Text+ ",MCP_Charges = "+ txtMCPCharges.Text + ",OnRoad_Amount = "+txtOnRoadAmt.Text+ ",CHKDescription = '"+ txtRemarks.Text +"' where CHKId=" + Request.QueryString["id"] + "");
        Functions.MsgBox("Check List Updated Successfully !");
        Response.Redirect("../Chk_Print.aspx?printid=" + Request.QueryString["id"] + "");
    }

    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "De")
        {
            db.ExecuteData("delete from CHKPaymentDtl where PaymentId=" + e.CommandArgument.ToString() + "");
            DataSet ds1 = db.GetData("select * from CHKPaymentDtl where CHKId=" + Request.QueryString["id"] + "");
            if (ds1.Tables[0].Rows.Count > 0)
            {
                Grd.DataSource = ds1;
                Grd.DataBind();
            }
        }
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        string strdlt = "insert into CHKPaymentDtl(CHKId,ReceiptNo,ReceiptDate,PaymentMode,PaymentAmount,IsActive) values ";
        strdlt += "('" + Request.QueryString["id"] + "','" + txtRctNo.Text + "','" + txtRctDate.Text + "','" + DrpPaymentMode.SelectedItem.Text + "','" + txtRctAmount.Text + "',1)";
        db.ExecuteData(strdlt);
        DataSet ds1 = db.GetData("select * from CHKPaymentDtl where CHKId=" + Request.QueryString["id"] + "");
        if (ds1.Tables[0].Rows.Count > 0)
        {
            Grd.DataSource = ds1;
            Grd.DataBind();
            clear();
        }
    }

    protected void txtCorpAmount_TextChanged(object sender, EventArgs e)
    {
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }

    protected void txtConsOffer_TextChanged(object sender, EventArgs e)
    {
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }

    protected void txtExchOffer_TextChanged(object sender, EventArgs e)
    {
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }

    protected void txtInsuAmt_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtEWAmt_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtRTO_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtMGAAmt_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtAutoCard_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtFastTagAmt_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtMCPCharges_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtTCS_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }
    
    protected void DrpCorpDes_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ds = db.GetData("Select CHK_ISL_RMK_Master.*,CHK_ISL_Offer.* from CHK_ISL_RMK_Master inner join CHK_ISL_Offer on CHK_ISL_RMK_Master.Scheme_Group = CHK_ISL_Offer.Scheme_Group where ISLRMKId = " + DrpCorpDes.SelectedValue + " and Model_Group = '" + Model_Group + "' and Month_Code = 6 and Year_code = 2020)");
        //txtCorpCode.Text = ds.Tables[0].Rows[0]["Code"].ToString();
        //txtCorpAmount.Text = ds.Tables[0].Rows[0]["Total_Offer"].ToString();
        //CalcCostOfVeh();
        //CalcOnRoadPrice();
    }

    public void CalcCostOfVeh()
    {
        txtCostofVeh.Text = "";
        txtCostofVeh.Text = (Convert.ToDecimal(txtEXShowroom.Text) - Convert.ToDecimal(txtCorpAmount.Text) - Convert.ToDecimal(txtConsOffer.Text) - Convert.ToDecimal(txtExchOffer.Text) - Convert.ToDecimal(txtAddnlOffer.Text) - Convert.ToDecimal(txtMssfOffer.Text)).ToString();
    }

    public void CalcOnRoadPrice()
    {
        txtOnRoadAmt.Text = (Convert.ToDecimal(txtCostofVeh.Text) + Convert.ToDecimal(txtInsuAmt.Text) + Convert.ToDecimal(txtEWAmt.Text) + Convert.ToDecimal(txtRTO.Text) + Convert.ToDecimal(txtMGAAmt.Text) + Convert.ToDecimal(txtAutoCard.Text) + Convert.ToDecimal(txtFastTagAmt.Text) + Convert.ToDecimal(txtTCS.Text) + Convert.ToDecimal(txtMCPCharges.Text) + Convert.ToDecimal(txtMCDParkCharges.Text) + Convert.ToDecimal(txtHPNCharges.Text)).ToString();
    }

    protected void txtAddnlOffer_TextChanged(object sender, EventArgs e)
    {
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }

    protected void txtMCDParkCharges_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtHPNCharges_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtMssfOffer_TextChanged(object sender, EventArgs e)
    {
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }
}