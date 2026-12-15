using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RMG;
using System.Data;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection();
    DB db = new DB();
    DataSet ds = new DataSet();
    SqlCommand cmd = new SqlCommand();
    SqlDataReader dr;
    DataTable tbl = new DataTable();
    public int SNO = 0;
    public int SNO1 = 0;
    string ModelCode = "";
    string ModCode = "";
    string maxid = "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LocationCode"] == null)
        {
            Response.Redirect("SignIn.aspx", false);
        }

        if (!IsPostBack)
        {
            GetChkId();
            Init();
            txtChkListNo.Enabled = false;
            FillTitle();
            FillCustomerType();
            FillRelation();
            FillFinancer();
            FillLoanType();
            FillAccInsu();
            FillDSE();
            FillCorpName1();
            FillVehGroupCode();
            FillModel();
            FillColorType();
            FillInsType();
            FillTCS();
            FillEWType();
            FillCCPType();
            FillRTOType();
            FillMGAScheme();
            FillPaymentMode();
            ViewState["LocationCode"] = Session["LocationCode"];
            ViewState["FYId"] = Session["FYId"];
            ViewState["FYCode"] = Session["FYCode"];
        }
    }


    public string GetChkId()
    {
        if(!string.IsNullOrEmpty(Session["LocationCode"] as string))
        { 
        string chkno = Session["LocationCode"].ToString();
        chkno += "/" + Session["FYCode"].ToString() + "/";
        ds = db.GetData("Select count(*) as MaxNo from CHKMaster where Location_Code = '" + Session["LocationCode"] + "' and FYId = "+ Session["FYId"]+"");
        chkno += (Convert.ToInt32(ds.Tables[0].Rows[0]["MaxNo"]) + 1).ToString();
        txtChkListNo.Text = chkno;
        txtChkDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        txtDMSInvDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        return chkno;
        }
        else
        {
            Response.Redirect("SignIn.aspx");
            return null;
        }
    }

    public void Init()
    {
        txtOnRoadPrice.Text = "0.00";
        txtExShowroom.Text = "0.00";
        txtInsAmount.Text = "0.00";
        txtEWAmount.Text = "0.00";
        txtRTOAmount.Text = "0.00";
        txtMGAAmt.Text = "0.00";
        txtAutoCard.Text = "0.00"; 
        txtAntiTheft.Text = "0.00";
        //txtFastTag.Text = "0.00";
        txtMCPCharges.Text = "0.00";
        txtHPNCharges.Text = "0.00";
    }
    
    public void FillTitle()
    {
        DrpTitle.Items.Add("Mr.");
        DrpTitle.Items.Add("Brig.");
        DrpTitle.Items.Add("Capt.");
        DrpTitle.Items.Add("Col.");
        DrpTitle.Items.Add("Dr..");
        DrpTitle.Items.Add("Gen.");
        DrpTitle.Items.Add("Lessor.");
        DrpTitle.Items.Add("Lt.");
        DrpTitle.Items.Add("Lt.Col.");
        DrpTitle.Items.Add("Lt.Gen.");
        DrpTitle.Items.Add("M/s.");
        DrpTitle.Items.Add("Maj.");
        DrpTitle.Items.Add("Maj.Gen.");
        DrpTitle.Items.Add("Miss.");
        DrpTitle.Items.Add("Mrs.");
        DrpTitle.Items.Add("MS.");
        DrpTitle.Items.Add("Prof.");
        DrpTitle.Items.Add("Smt.");
        DrpTitle.Items.Add("The");
        DrpFTitle.Items.Add("S/O");
        DrpFTitle.Items.Add("D/O");
        DrpFTitle.Items.Add("Exe.");
        DrpFTitle.Items.Add("Guar.");
        DrpFTitle.Items.Add("Mgr.");
        DrpFTitle.Items.Add("Prof.");
        DrpFTitle.Items.Add("W/O");
    }

    public void FillFinancer()
    {
        DrpFinancerName.DataSource = db.GetDataTest("select * from CHK_FinancerName order by FiaancerName");
        DrpFinancerName.DataTextField = "FiaancerName";
        DrpFinancerName.DataValueField = "FinId";
        DrpFinancerName.DataBind();
        DrpFinancerName.Items.Insert(0, "Select Financer");
    }
    public void FillDSE()
    {
        DrpDSE1.DataSource = db.GetDataTest("select distinct * from CHK_Team_Structure where Location_Code = '" + Session["LocationCode"] +"' order by Name");
        DrpDSE1.DataTextField = "Name";
        DrpDSE1.DataValueField = "EmpId";
        DrpDSE1.DataBind();
        DrpDSE1.Items.Insert(0, "Select DSE/RM Name");
    }
    public void FillCorpName1()
    {
        DrpCorpName.DataSource = db.GetDataTest("select * from CHK_ISL_RMK_Master order by CorporateName");
        DrpCorpName.DataTextField = "CorporateName";
        DrpCorpName.DataValueField = "ISLRMKId";
        DrpCorpName.DataBind();
        DrpCorpName.Items.Insert(0, "Corporate Name");
    }
    
    public void FillLoanType()
    {
        DrpTypeOfLoan.Items.Add("Self");
        DrpTypeOfLoan.Items.Add("Inhouse");
        DrpTypeOfLoan.Items.Add("Cash");
        DrpTypeOfLoan.Items.Insert(0, "Loan Type");
    }

    public void FillAccInsu()
    {
        DrpAccInsu.Items.Add("Yes");
        DrpAccInsu.Items.Add("No");
        DrpAccInsu.Items.Insert(0, "Select");
    }
    public void FillCustomerType()
    {
        DrpCustomerType.Items.Insert(0, "Individual");
        DrpCustomerType.Items.Add("CSD Customer");
        //DrpCustomerType.Items.Add("Individual");
        DrpCustomerType.Items.Add("BSF Customer");
        DrpCustomerType.Items.Add("CPC Customers");
        DrpCustomerType.Items.Add("Handicapped vehicle");
        DrpCustomerType.Items.Add("HUF/Corporate/Institution");
        DrpCustomerType.Items.Add("INCS CUSTOMER");
        DrpCustomerType.Items.Add("Leasing Customers");
        DrpCustomerType.Items.Add("N2N Customers");
    }
    public void FillRelation()
    {
        DrpRelation.Items.Add("Mother");
        DrpRelation.Items.Add("Wife");
        DrpRelation.Items.Add("Father");
        DrpRelation.Items.Add("Son");
        DrpRelation.Items.Add("Daughter");
        DrpRelation.Items.Add("Sibling");
        DrpRelation.Items.Add("Friend");
        DrpRelation.Items.Insert(0, "Relation");
        DrpRelation.Items.Add("Aunt");
        DrpRelation.Items.Add("Brorther-in-Law");
        DrpRelation.Items.Add("Brother");
        DrpRelation.Items.Add("Colleague");
        DrpRelation.Items.Add("Cousin");
        DrpRelation.Items.Add("Daughter-in-Law");
        DrpRelation.Items.Add("Father-in-Law");
        DrpRelation.Items.Add("Fiance");
        DrpRelation.Items.Add("Grand-Daughter");
        DrpRelation.Items.Add("GrandFather");
        DrpRelation.Items.Add("GrandMather");
        DrpRelation.Items.Add("Grand-Son");
        DrpRelation.Items.Add("Guardin");
        DrpRelation.Items.Add("Husband");
        DrpRelation.Items.Add("Mother-in-Law");
        DrpRelation.Items.Add("Nephew");
        DrpRelation.Items.Add("Niece");
        DrpRelation.Items.Add("Sister");
        DrpRelation.Items.Add("Sister-in-Law");
        DrpRelation.Items.Add("Son-in-Law");
        DrpRelation.Items.Add("Uncle");
    }
    
    public void FillInsType()
    {
        DrpInsType.Items.Add("1Yr OD and 3Yr TP");
        DrpInsType.Items.Add("1Yr OD and 3Yr TP_EPRTI");
        DrpInsType.Items.Add("Commercial");
        DrpInsType.Items.Add("None");
        DrpInsType.Items.Insert(0, "Select");
    }

    public void FillTCS()
    {
        drpTcs.Items.Add("None");
        drpTcs.Items.Add("1%");
        drpTcs.Items.Add("5%");
        drpTcs.Items.Insert(0, "TCS Rate");
    }
    public void FillEWType()
    {
        DrpEWType.Items.Add("Royal Platinum (5th Yr.)");
        DrpEWType.Items.Add("Platinum (4th Yr.)");
        DrpEWType.Items.Add("None");
        DrpEWType.Items.Insert(0, "Select");
    }

    public void FillCCPType()
    {
        DrpCCPtype.Items.Add("CCP Gold");
        DrpCCPtype.Items.Add("CCP Platinum");
        DrpCCPtype.Items.Add("CCP Royal Platinum");
        DrpCCPtype.Items.Add("None");
        DrpCCPtype.Items.Insert(0, "Select");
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
        DrpPaymentMode.Items.Add("Inter Branch Receipt");
        DrpPaymentMode.Items.Add("Old Car Value");
        DrpPaymentMode.Items.Add("Purchase Order");
        DrpPaymentMode.Items.Add("RTGS");
        DrpPaymentMode.Items.Add("UPI Payment");
        DrpPaymentMode.Items.Insert(0, "Select");
    }
    public void FillMGAScheme()
    {
        DrpMGAScheme.Items.Add("Additional");
        DrpMGAScheme.Items.Add("Basic");
        DrpMGAScheme.Items.Add("Basic+Additional");
        DrpMGAScheme.Items.Add("None");
        DrpMGAScheme.Items.Insert(0, "Select");
    }
    public void FillVehGroupCode()
    {
        DrpVehGroupCode.DataSource = db.GetDataTest("select distinct Model_Group from CHKPriceList_Normal order by Model_Group");
        DrpVehGroupCode.DataTextField = "Model_Group";
        DrpVehGroupCode.DataBind();
        DrpVehGroupCode.Items.Insert(0, "Select Model");
    }
    public void FillModel()
    {
        ds = db.GetDataTest("select distinct Model_Code,CONCAT(Description, ' / ', Color_Type, ' / ', Model_Code) AS Model_Code1 from CHKPriceList_Normal where Model_Group = '" + DrpVehGroupCode.SelectedItem.Text + "' order by Model_Code");
        DrpModel.DataSource = ds;
        DrpModel.DataTextField = "Model_Code1";
        DrpModel.DataBind();
        DrpModel.Items.Insert(0, "Select Variant Description");
    }

    public void FillColorType()
    {
        DrpColorType.Items.Add("(D)");
        DrpColorType.Items.Insert(0, "(M)");
    }
    protected void txtCustId_TextChanged(object sender, EventArgs e)
    {
        ClearAll();
        DrpTitle.Items.Add("Mr.");
        bool chk = db.Exist("select CustomerId from CHK_Booking_Master where CustomerId = '" + txtCustId.Text + "'");
        if (chk)
        {
            //ds = db.GetData("select CHK_Booking_Master.*,CHKPriceList_Normal.* from CHK_Booking_Master left outer join CHKPriceList_Normal on CHK_Booking_Master.VariantCode = CHKPriceList_Normal.Model_Code where CustomerId = '" + txtCustId.Text + "' and CHK_Booking_Master.Location_Code = '" + ViewState["LocationCode"] + "' and CHKPriceList_Normal.IsActive = 'True'");
            ds = db.GetData("select * from CHK_Booking_Master  where CustomerId = '" + txtCustId.Text + "' and CHK_Booking_Master.Location_Code = '" + ViewState["LocationCode"] + "'");
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtname.Text = ds.Tables[0].Rows[0]["CUSTOMER_NAME"].ToString();
                txtAddress.Text = (ds.Tables[0].Rows[0]["Add1"].ToString() + ds.Tables[0].Rows[0]["Add2"].ToString() + ds.Tables[0].Rows[0]["Add3"]).ToString();
                txtCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                txtPincode.Text = ds.Tables[0].Rows[0]["Pincode"].ToString();
                txtMobile.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();
                txtState.Text = ds.Tables[0].Rows[0]["State_Name"].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtPANNo.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
                txtGSTIN.Text = ds.Tables[0].Rows[0]["GSTIN"].ToString();
                txtNominee.Text = ds.Tables[0].Rows[0]["NomineeName"].ToString();
                DrpRelation.SelectedItem.Text = ds.Tables[0].Rows[0]["NomineeRelation"].ToString();
                txtNomineeDOB.Text = ds.Tables[0].Rows[0]["NomineeDOB"].ToString();
                //ViewState["ModelCode"] = ds.Tables[0].Rows[0]["Model_with_Type"].ToString();
                DrpDSE1.SelectedItem.Text = ds.Tables[0].Rows[0]["EMP_NAME"].ToString();
                txtTL.Text = ds.Tables[0].Rows[0]["TEAM_LEAD_NAME"].ToString();
              
                string strdlt = "select * from CHK_Customer_Receipts where CustomerId like '" + txtCustId.Text + "%'";
                DataSet ds2 = db.GetData(strdlt);
                Grd.DataSource = ds2;
                Grd.DataBind();
                CalcTotReceipts();
                CalcOnRoadPrice();
                txtname.Focus();
            }
            else
                Functions.MsgBox("Price List Not Updated");
        }
        else
        {
            Functions.MsgBox("Customer Not Found");
        }
        
    }
    public void ClearAll()
    {
        txtname.Text = "";
        txtFileNo.Text = "";
        txtDMSInvNo.Text = "";
        txtname.Text = "";
        txtFatherName.Text = "";
        txtAddress.Text = "";
        txtCity.Text = "";
        txtState.Text = "";
        txtPincode.Text = "";
        txtEmail.Text = "";
        txtMobile.Text = "";
        txtPANNo.Text = "";
        txtGSTIN.Text = "";
        txtNominee.Text = "";
        DrpRelation.SelectedIndex = 0;
        txtNomineeDOB.Text = "";
        txtRemarks.Text = "";
        DrpModel.SelectedIndex = 0;
        txtChasisNo.Text = "";
        txtColorDes.Text = "";
        txtEngineNo.Text = "";
        txtKeyNumber.Text = "";
        txtCorpScheme.Text = "";
        DrpCorpName.SelectedIndex = 0;
        txtCorpOffer.Text = "0.00";
        txtConsOffer.Text = "0";
        txtExchOffer.Text = "0";
        txtAddnlOffer.Text = "0";
        txtMSSFOffer.Text = "0";
        txtTotOffer.Text = "0";
        DrpDSE1.Items.Clear();
        FillDSE();
        txtDSEMobileNo.Text = "";
        txtTL.Text = "";
        txtDSE2.Text = "";
        DrpFinancerName.SelectedIndex = 0;
        DrpBranch.Text = "";
        DrpTypeOfLoan.SelectedIndex = 0;
        txtDONumber.Text = "";
        txtExShowroom.Text = "";
        txtTDSDeduction.Text = "0";
        DrpInsType.SelectedIndex = 0;
        txtInsAmount.Text = "0";
        DrpEWType.SelectedIndex = 0;
        txtEWAmount.Text = "0";
        DrpRTOType.SelectedIndex = 0;
        txtRTOAmount.Text = "0";
        DrpMGAScheme.SelectedIndex = 0;
        txtMGAAmt.Text = "0";
        CHKAutoCard.Checked = false;
        txtAutoCard.Text = "0";
        txtMCPCharges.Text = "0";
        
        txtAntiTheft.Text = "0";
        txtHPNCharges.Text = "0";
        chkFastTag.Checked = false;
        txtTAGAmount.Text = "0";
        //txtFastTag.Text = "0";
        txtCostofVech.Text = "0";
        txtOnRoadPrice.Text = "0";
        txtTotRecAmt.Text = "0";
        txtBalAmt.Text = "0";
        Offerdetails.DataSource = null;
        Offerdetails.DataBind();
        Grd.DataSource = null;
        Grd.DataBind();
        ViewState["tbl"] = null;
        DrpVehGroupCode.Items.Clear();
        FillVehGroupCode();
        DrpColorType.SelectedIndex = 0;
        //DrpModel.SelectedIndex = 0;
        drpTcs.SelectedIndex = 0;
        txtPayoutAmount.Text = "";
        txtDoAmount.Text = "";
        DrpCCPtype.SelectedIndex = 0;
        DrpAccInsu.SelectedIndex = 0;
        //txtInsAmount.Text = "";

        
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string pid = "",chkno = GetChkId();
        if (Grd.Rows.Count > 0)
        {
            string str = "insert into CHKMaster(CHKListNo,CHKListDate,Location_Code,FileNo,CustId,DMSInvoiceNo,DMSInvoiceDate,CustomerType,SALUTATION,CUSTOMER_NAME,FTitle,Father_NAME,Add1,City,Pincode,StateName,MobileNo,Email,PANNo,GSTIN,NomineeName,NomineeRelation,NomineeDOB1,FINANCER,FINANCERBranch,LoanType,PayoutAmount,DONumber,Model_Group,VariantCode,VariantDescription,ChassisNumber,EngineNumber,KeyNumber,ColorDescription,Corp_Code,Corp_Description,Corp_Amount,Cons_Offer,Exch_Offer,Addnl_Offer,DSE_1,DSE_MobileNo,Team_Leader,DSE_2,Ex_Showroom,TCS_Deduction,Insu_Type,Insu_Amount,EW_Type,EW_Amount,RTP_Type,RTO_Amount,MGA_Scheme,MGA_Amount,IsAutoCard,AutoCard_Amount,MCP_Charges,IsFastTag,FastTag_Amount,Cost_OfVehicle,OnRoad_Amount,CHKDescription,CHKStatus,Month_Name,Year_Name,IsActive,IsDelete,FYId,VIN,MSSFOffer,MCDParkChrg,HPNchrg,DOAmount,IsAccInsu,AccInsu,CCPType) values ";
            str += "(@CHKListNo,@CHKListDate,@Location_Code,@FileNo,@CustId,@DMSInvoiceNo,@DMSInvoiceDate,@CustomerType,@SALUTATION,@CUSTOMER_NAME,@FTitle,@Father_NAME,@Add1,@City,@Pincode,@StateName,@MobileNo,@Email,@PANNo,@GSTIN,@NomineeName,@NomineeRelation,@NomineeDOB1,@FINANCER,@FINANCERBranch,@LoanType,@PayoutAmount,@DONumber,@Model_Group,@VariantCode,@VariantDescription,@ChassisNumber,@EngineNumber,@KeyNumber,@ColorDescription,@Corp_Code,@Corp_Description,@Corp_Amount,@Cons_Offer,@Exch_Offer,@Addnl_Offer,@DSE_1,@DSE_MobileNo,@Team_Leader,@DSE_2,@Ex_Showroom,@TCS_Deduction,@Insu_Type,@Insu_Amount,@EW_Type,@EW_Amount,@RTP_Type,@RTO_Amount,@MGA_Scheme,@MGA_Amount,@IsAutoCard,@AutoCard_Amount,@MCP_Charges,@IsFastTag,@FastTag_Amount,@Cost_OfVehicle,@OnRoad_Amount,@CHKDescription,@CHKStatus,@Month_Name,@Year_Name,@IsActive,@IsDelete,@FYId,@VIN,@MSSFOffer,@MCDParkChrg,@HPNchrg,@DOAmount,@IsAccInsu,@AccInsu,@CCPType)";
            
            con.ConnectionString = db.GetConnectionString();
            con.Open();
            cmd.CommandText = str;
            cmd.Connection = con;
            
            cmd.Parameters.AddWithValue("@CHKListNo", chkno);
            cmd.Parameters.AddWithValue("@CHKListDate", txtChkDate.Text);
            cmd.Parameters.AddWithValue("@Location_Code", Session["LocationCode"]);
            cmd.Parameters.AddWithValue("@FileNo", txtFileNo.Text.Trim());
            cmd.Parameters.AddWithValue("@CustId", txtCustId.Text.Trim());
            cmd.Parameters.AddWithValue("@DMSInvoiceNo", txtDMSInvNo.Text.Trim());
            cmd.Parameters.AddWithValue("@DMSInvoiceDate", txtDMSInvDate.Text.Trim());
            cmd.Parameters.AddWithValue("@CustomerType", DrpCustomerType.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@SALUTATION", DrpTitle.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@CUSTOMER_NAME", txtname.Text.Trim());
            cmd.Parameters.AddWithValue("@FTitle", DrpFTitle.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@Father_NAME", txtFatherName.Text.Trim());
            cmd.Parameters.AddWithValue("@Add1", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim());
            cmd.Parameters.AddWithValue("@Pincode", txtPincode.Text.Trim());
            cmd.Parameters.AddWithValue("@StateName", txtState.Text.Trim());
            cmd.Parameters.AddWithValue("@MobileNo", txtMobile.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@PANNo", txtPANNo.Text.Trim());
            cmd.Parameters.AddWithValue("@GSTIN", txtGSTIN.Text.Trim());
            cmd.Parameters.AddWithValue("@NomineeName", txtNominee.Text.Trim());
            cmd.Parameters.AddWithValue("@NomineeRelation", DrpRelation.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@NomineeDOB1", txtNomineeDOB.Text);
            cmd.Parameters.AddWithValue("@FINANCER", DrpFinancerName.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@FINANCERBranch", DrpBranch.Text.Trim());
            cmd.Parameters.AddWithValue("@LoanType", DrpTypeOfLoan.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@PayoutAmount", txtPayoutAmount.Text.Trim());
            cmd.Parameters.AddWithValue("@DONumber", txtDONumber.Text.Trim());
            cmd.Parameters.AddWithValue("@Model_Group", DrpVehGroupCode.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@VariantCode", DrpModel.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@VariantDescription", DrpModel.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@ChassisNumber", txtChasisNo.Text.Trim());
            cmd.Parameters.AddWithValue("@EngineNumber", txtEngineNo.Text.Trim());
            cmd.Parameters.AddWithValue("@KeyNumber", txtKeyNumber.Text.Trim());
            cmd.Parameters.AddWithValue("@ColorDescription", txtColorDes.Text.Trim());
            cmd.Parameters.AddWithValue("@Corp_Code", txtCorpScheme.Text.Trim());
            cmd.Parameters.AddWithValue("@Corp_Description", DrpCorpName.SelectedItem.Text.Trim());
            cmd.Parameters.AddWithValue("@Corp_Amount", Convert.ToDecimal(txtCorpOffer.Text));
            cmd.Parameters.AddWithValue("@Cons_Offer", Convert.ToDecimal(txtConsOffer.Text));
            cmd.Parameters.AddWithValue("@Exch_Offer", Convert.ToDecimal(txtExchOffer.Text));
            cmd.Parameters.AddWithValue("@Addnl_Offer", Convert.ToDecimal(txtAddnlOffer.Text));
            cmd.Parameters.AddWithValue("@DSE_1", DrpDSE1.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@DSE_MobileNo", txtDSEMobileNo.Text.Trim());
            cmd.Parameters.AddWithValue("@Team_Leader", txtTL.Text.Trim());
            cmd.Parameters.AddWithValue("@DSE_2", txtDSE2.Text.Trim());
            cmd.Parameters.AddWithValue("@Ex_Showroom", Convert.ToDecimal(txtExShowroom.Text));
            cmd.Parameters.AddWithValue("@TCS_Deduction", Convert.ToDecimal(txtTDSDeduction.Text));
            cmd.Parameters.AddWithValue("@Insu_Type", DrpInsType.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@Insu_Amount", Convert.ToDecimal(txtInsAmount.Text));
            cmd.Parameters.AddWithValue("@EW_Type", DrpEWType.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@EW_Amount", Convert.ToDecimal(txtEWAmount.Text));
            cmd.Parameters.AddWithValue("@RTP_Type", DrpRTOType.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@RTO_Amount", Convert.ToDecimal(txtRTOAmount.Text));
            cmd.Parameters.AddWithValue("@MGA_Scheme", DrpMGAScheme.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@MGA_Amount", Convert.ToDecimal(txtMGAAmt.Text));
            cmd.Parameters.AddWithValue("@IsAutoCard", CHKAutoCard.Checked);
            cmd.Parameters.AddWithValue("@AutoCard_Amount", Convert.ToDecimal(txtAutoCard.Text));
            cmd.Parameters.AddWithValue("@MCP_Charges", Convert.ToDecimal(txtMCPCharges.Text));
            cmd.Parameters.AddWithValue("@IsFastTag", chkFastTag.Checked);
            cmd.Parameters.AddWithValue("@FastTag_Amount", Convert.ToDecimal(txtTAGAmount.Text));
            //cmd.Parameters.AddWithValue("@TAG_Number", txtFastTag.Text.Trim());
            cmd.Parameters.AddWithValue("@Cost_OfVehicle", Convert.ToDecimal(txtCostofVech.Text));
            cmd.Parameters.AddWithValue("@OnRoad_Amount", Convert.ToDecimal(txtOnRoadPrice.Text));
            cmd.Parameters.AddWithValue("@CHKDescription", txtRemarks.Text.Trim());
            cmd.Parameters.AddWithValue("@CHKStatus", "Open");
            cmd.Parameters.AddWithValue("@Month_Name", "May");
            cmd.Parameters.AddWithValue("@Year_Name", "2021");
            cmd.Parameters.AddWithValue("@IsActive", 1);
            cmd.Parameters.AddWithValue("@IsDelete", 0);
            cmd.Parameters.AddWithValue("@FYId", Session["FYId"]);  
            cmd.Parameters.AddWithValue("@VIN", ViewState["VIN"]);
            cmd.Parameters.AddWithValue("@MSSFOffer", Convert.ToDecimal(txtMSSFOffer.Text));
            cmd.Parameters.AddWithValue("@MCDParkChrg", Convert.ToDecimal(txtAntiTheft.Text));
            cmd.Parameters.AddWithValue("@HPNchrg", Convert.ToDecimal(txtHPNCharges.Text));
            cmd.Parameters.AddWithValue("@DOAmount", Convert.ToDecimal(txtDoAmount.Text));
            cmd.Parameters.AddWithValue("@IsAccInsu", DrpAccInsu.SelectedItem.Text.Trim());
            cmd.Parameters.AddWithValue("@AccInsu", Convert.ToDecimal(txtAccInsu.Text));
            cmd.Parameters.AddWithValue("@CCPType", DrpCCPtype.SelectedItem.Text);

            SqlParameter pr = new SqlParameter("@return", SqlDbType.Int);
            pr.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(pr);
            int res = cmd.ExecuteNonQuery();

            if (res == 1)
            {
                string query = "select max(CHKId) as MaxChkId from CHKMaster";
                dr = db.datareader(query);
                if (dr.Read())
                {
                    pid = dr["MaxChkId"].ToString();
                    ViewState["print_id"] = pid;
                }
                for (int i = 0; i < Grd.Rows.Count; i++)
                {
                    Label RecNo = (Label)Grd.Rows[i].FindControl("RecNo");
                    Label RecDate = (Label)Grd.Rows[i].FindControl("RecDate");
                    Label PaymentMode = (Label)Grd.Rows[i].FindControl("PaymentMode");
                    Label RecAmt = (Label)Grd.Rows[i].FindControl("RecAmt");

                    DateTime dt = DateTime.Parse(RecDate.Text);
                    string date = dt.ToString("yyyy-MM-dd");

                    string strdlt = "insert into CHKPaymentDtl(CHKId,ReceiptNo,ReceiptDate,PaymentMode,PaymentAmount,IsActive,IsDelete) values ";
                    strdlt += "('" + pid + "','" + RecNo.Text.Trim() + "','" + date + "', '" + PaymentMode.Text.Trim() + "','" + RecAmt.Text.Trim() + "',1,0)";
                    db.ExecuteData(strdlt);
                }
                for (int i = 0; i < Offerdetails.Rows.Count; i++)
                {
                    CheckBox chk = (CheckBox)Offerdetails.Rows[i].FindControl("chk");
                    Label lbl = (Label)Offerdetails.Rows[i].FindControl("lblid");
                    Label lblitemtotal = (Label)Offerdetails.Rows[i].FindControl("lblitemtotal");
                    Label lblOffer_Header = (Label)Offerdetails.Rows[i].FindControl("lblOffer_Header");
                    Label Offer_Des = (Label)Offerdetails.Rows[i].FindControl("Offer_Des");

                    if (chk.Checked)
                    {
                        string strdlt1 = "insert into CHK_Offer_Dtl(CHKId,OfferId,Total_Offer,Offer_Header,Offer_Description) values ";
                        strdlt1 += "('" + pid + "','" + lbl.Text + "'," + Convert.ToDecimal(lblitemtotal.Text) + ",'" + lblOffer_Header.Text.Trim() + "','" + Offer_Des.Text.Trim() + "')";
                        db.ExecuteData(strdlt1);
                    }
                    db.ExecuteData("Update CHK_Vechile_Purchase set IsActive = 0 where ChassisNumber = '"+txtChasisNo.Text+"'");
                }
                ClearAll();
                txtCustId.Text = "";
                GetChkId();
                Functions.MsgBox("Check List Saved Sucessfully");
                Response.Redirect("Reports/CheckList_Details.aspx");
            }
        }
        else
        {
            Functions.MsgBox("There is no Receipts Entered!");
        }
    }

    protected void DrpVehGroupCode_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillModel();
    }
    public void ClearValue()
    {
        txtExShowroom.Text = "0";
        txtCorpOffer.Text = "0";
        txtConsOffer.Text = "0";
        txtExchOffer.Text = "0";
        txtAddnlOffer.Text = "0";
        txtMSSFOffer.Text = "0";
        txtTDSDeduction.Text = "0";
        txtInsAmount.Text = "0";
        txtRTOAmount.Text = "0";
        txtEWAmount.Text = "0";
        txtMGAAmt.Text = "0";
        txtCostofVech.Text = "0";
        txtOnRoadPrice.Text = "0";
    }

    protected void txtChasisNo_TextChanged(object sender, EventArgs e)
    {
        DataSet ds1 = new DataSet();
        
        if (DrpCustomerType.SelectedItem.Text == "Individual")
        {
            ds = db.GetData("select * from CHK_Vechile_Purchase inner join CHKPriceList_Normal on CHK_Vechile_Purchase.VariantCode = CHKPriceList_Normal.Model_Code where ChassisNumber = '" + txtChasisNo.Text + "' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "' and Color_Type = '" + DrpColorType.SelectedItem.Text + "' and CHKPriceList_Normal.IsActive = 'True' and CHK_Vechile_Purchase.IsActive = 'True'");
        }
        else
        {
            ds = db.GetData("select * from CHK_Vechile_Purchase inner join CHKPriceList_CSD on CHK_Vechile_Purchase.VariantCode = CHKPriceList_CSD.Model_Code where ChassisNumber = '" + txtChasisNo.Text + "' and CHKPriceList_CSD.Location_Code = '" + ViewState["LocationCode"] + "' and Color_Type = '" + DrpColorType.SelectedItem.Text + "' and CHKPriceList_CSD.IsActive = 'True' and CHK_Vechile_Purchase.IsActive = 'True'");
        }
        if (ds.Tables[0].Rows.Count > 0)
        {
            txtEngineNo.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString();
            txtColorDes.Text = ds.Tables[0].Rows[0] ["ColorDescription"].ToString();
            txtKeyNumber.Text = ds.Tables[0].Rows[0]["KeyNumber"].ToString();
            DrpVehGroupCode.SelectedItem.Text = ds.Tables[0].Rows[0]["Model_Group"].ToString();
            ModelCode = ds.Tables[0].Rows[0]["Model_Code"].ToString();
            ViewState["VIN"] = ds.Tables[0].Rows[0]["VIN"].ToString();
            //DrpModel.Items.Insert(0, "Select Variant Description");
            DrpModel.SelectedItem.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            ViewState["ModelCode"] = ds.Tables[0].Rows[0]["Model_with_Type"].ToString();

            if (DrpCustomerType.SelectedItem.Text == "Individual")
            {
                ds1 = db.GetData("select * from CHKPriceList_Normal where Model_with_Type like '" + ViewState["ModelCode"] + "%' and Location_Code = '" + Session["LocationCode"] + "' and CHKPriceList_Normal.IsActive = 'True'");
            }
            else
            {
                ds1 = db.GetData("select * from CHKPriceList_CSD where Model_with_Type like '" + ViewState["ModelCode"] + "%' and Location_Code = '" + Session["LocationCode"] + "' and CHKPriceList_CSD.IsActive = 'True'");
            }
            if (ds1.Tables[0].Rows.Count > 0)
            {
                string strdlt = "select * from CHK_Consumer_Offer where CHK_Consumer_Offer.Model_Code like '" + ModelCode + "%' and Valid_From <= '" + txtDMSInvDate.Text.Trim() + "' and Valid_UPTO >= '" + txtDMSInvDate.Text.Trim() + "' and Location_Code = '" + Session["LocationCode"] + "'";
                DataSet ds2 = db.GetData(strdlt);
                if (ds2.Tables[0].Rows.Count > 0)
                {
                    Offerdetails.DataSource = ds2;
                    Offerdetails.DataBind();
                    CalcTotRctAmt();
                    txtExShowroom.Text = ds1.Tables[0].Rows[0]["Ex_Showroom"].ToString();
                    CalcCostOfVeh();
                    CalcOnRoadPrice();
                }
                btnSubmit.Visible = true;
            }
        }
        else
        {
            ClearValue();
            Functions.MsgBox("Price List not updated!");
        }
    }
    protected void DrpInsType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpCustomerType.SelectedItem.Text == "Individual")
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type like '" + ViewState["ModelCode"] + "' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        else
        {
            ds = db.GetData("select * from CHKPriceList_CSD where Model_with_Type like '" + ViewState["ModelCode"] + "' and CHKPriceList_CSD.IsActive = 'True' and CHKPriceList_CSD.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
            if (ds.Tables[0].Rows.Count > 0)
            {
                switch (DrpInsType.Text)
                {
                    case "1Yr OD and 3Yr TP":
                        txtInsAmount.Text = ds.Tables[0].Rows[0]["Insurance_1Plus3"].ToString();
                        break;
                    case "1Yr OD and 3Yr TP_EPRTI":
                        txtInsAmount.Text = ds.Tables[0].Rows[0]["Insurance_1Plus3_withEPRT"].ToString();
                        break;
                    case "Commercial":
                        txtInsAmount.Text = ds.Tables[0].Rows[0]["Commercial"].ToString();
                    break;

                case "None":
                        txtInsAmount.Text = "0";
                        break;
            }
                CalcOnRoadPrice();
        }
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        if (ViewState["print_id"] != null)
        {
            string redirect = "<script>window.open('Chk_Print.aspx?printid= " + ViewState["print_id"] + "');</script>";
            Response.Write(redirect);
        }
    }

    protected void btnadd_Click(object sender, EventArgs e)
    {
        Literal1.Text = "<script>jQuery(document).ready(function() {$(\"#alogin\").trigger('click');event.preventDefault();});</script>";
    }

    protected void DrpDSE1_SelectedIndexChanged(object sender, EventArgs e)
    {
        ds = db.GetData("Select * from CHK_Team_Structure where Name = '" + DrpDSE1.SelectedItem.Text + "'");
        if (ds.Tables[0].Rows.Count > 0)
        {
            txtDSEMobileNo.Text = ds.Tables[0].Rows[0]["Mobile_No"].ToString();
            txtTL.Text = ds.Tables[0].Rows[0]["Team_Leader"].ToString();
        }
        else
        {
            txtDSEMobileNo.Text = "";
            txtTL.Text = "";
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        if (DrpPaymentMode.SelectedItem.Text == "Credit Note")
        {
            ShowExchOffer();
        }
        if (Grd.Rows.Count > 0)
        {
            if (Grd.Rows.Count != 0)
            {
                //Forloop for header
                for (int i = 0; i < Grd.HeaderRow.Cells.Count; i++)
                {
                    tbl.Columns.Add(Grd.HeaderRow.Cells[i].Text);
                }
                    for (int j = 0; j < Grd.Rows.Count; j++)
                    {
                        DataRow dr = tbl.NewRow();
                        
                        Label RECEIPT_NO = (Label)Grd.Rows[j].FindControl("RecNo");
                        Label RECEIPT_DATE = (Label)Grd.Rows[j].FindControl("RecDate");
                        Label PAYMENT_MODE = (Label)Grd.Rows[j].FindControl("PaymentMode");
                        Label RECEIPT_AMOUNT = (Label)Grd.Rows[j].FindControl("RecAmt");

                        dr["RECEIPT_NO"] = RECEIPT_NO.Text;
                        dr["RECEIPT_DATE"] = RECEIPT_DATE.Text;
                        dr["PAYMENT_MODE"] = PAYMENT_MODE.Text;
                        dr["RECEIPT_AMOUNT"] = RECEIPT_AMOUNT.Text;
                        tbl.Rows.Add(dr);
                    }
                tbl.TableName = "tbl";
            }

            Grd.DataSource = tbl;
            Grd.DataBind();
            ViewState["tbl"] = tbl;
        }

        if (DrpPaymentMode.SelectedIndex > 0)
        {
            if (ViewState["tbl"] != null)
            {
                tbl = (DataTable)ViewState["tbl"];
                SNO = tbl.Rows.Count;
                DataRow dtrow = tbl.NewRow();
                dtrow["SNO"] = SNO + 1;
                dtrow["RECEIPT_NO"] = txtRecNo.Text;
                dtrow["RECEIPT_DATE"] = txtRecDate.Text;
                dtrow["PAYMENT_MODE"] = DrpPaymentMode.SelectedItem.Text;
                dtrow["RECEIPT_AMOUNT"] = txtRecAmt.Text;
                tbl.Rows.Add(dtrow);
                Grd.DataSource = tbl;
                Grd.DataBind();
            }
            else
            {
                SNO = 1;
                DataColumn cl1 = new DataColumn();
                cl1.ColumnName = "SNO";
                DataColumn cl2 = new DataColumn();
                cl2.ColumnName = "RECEIPT_NO";
                DataColumn cl3 = new DataColumn();
                cl3.ColumnName = "RECEIPT_DATE";
                DataColumn cl4 = new DataColumn();
                cl4.ColumnName = "PAYMENT_MODE";
                DataColumn cl5 = new DataColumn();
                cl5.ColumnName = "RECEIPT_AMOUNT";

                tbl.Columns.Add(cl1);
                tbl.Columns.Add(cl2);
                tbl.Columns.Add(cl3);
                tbl.Columns.Add(cl4);
                tbl.Columns.Add(cl5);

                DataRow dtrow = tbl.NewRow();
                dtrow["SNO"] = SNO;
                dtrow["RECEIPT_NO"] = txtRecNo.Text;
                dtrow["RECEIPT_DATE"] = txtRecDate.Text;
                dtrow["PAYMENT_MODE"] = DrpPaymentMode.SelectedItem.Text;
                dtrow["RECEIPT_AMOUNT"] = txtRecAmt.Text;

                tbl.Rows.Add(dtrow);
                Grd.DataSource = tbl;
                Grd.DataBind();
                ViewState["tbl"] = tbl;
            }
            DrpPaymentMode.SelectedIndex = 0;
            txtRecNo.Text = "";
            txtRecDate.Text = "";
            txtRecAmt.Text = "";
            CalcTotReceipts();
            CalcOnRoadPrice();
        }
        else
        {
            Functions.MsgBox("Please Select Payment Mode!");
        }
    }
    protected void Grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Grd.PageIndex = e.NewPageIndex;
        tbl = (DataTable)ViewState["tbl"];
        Grd.DataSource = tbl;
        Grd.DataBind();
        
    }
    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Ed")
        {
            //DataSet ds = db.GetData("select * from SalesTax where CatId=" + e.CommandArgument + "");
            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    //hd.Value = e.CommandArgument.ToString();
            //    //txtName.Text = ds.Tables[0].Rows[0]["CatName"].ToString();
            //    //BtnSubmit.Text = "Update";
            //}
        }
        if (e.CommandName == "De")
        {
            //db.ExecuteData("delete from Category where CatId=" + e.CommandArgument + "");
            //clear();
            //FillGrid();
            if (e.CommandName == "De")
            {
                string cartitemid = e.CommandArgument.ToString();
                string preid = "";
                DataTable tbl = (DataTable)ViewState["tbl"];
                for (int k = 0; k < tbl.Rows.Count; k++)
                {
                    preid = k.ToString();
                    if (cartitemid == preid)
                    {
                        if (tbl.Rows[k]["PAYMENT_MODE"].ToString() == "Credit Note")
                        {
                            txtExchOffer.Text = "0";
                            CalcOffer();
                            CalcCostOfVeh();
                            CalcOnRoadPrice();
                        }
                        tbl.Rows[k].Delete();
                    }
                }
                Grd.DataSource = tbl;
                Grd.DataBind();
                CalcTotReceipts();
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        bool msg = false;
        txtConsOffer.Text = "0.00";
        for (int i = 0; i < Offerdetails.Rows.Count; i++)
        {
            CheckBox chk = (CheckBox)Offerdetails.Rows[i].FindControl("chk");
            Label lbl = (Label)Offerdetails.Rows[i].FindControl("lblid");
            Label lblitemtotal = (Label)Offerdetails.Rows[i].FindControl("lblitemtotal");
            if (chk.Checked)
            {
                txtConsOffer.Text = (Convert.ToDouble(txtConsOffer.Text) + Convert.ToDouble(lblitemtotal.Text)).ToString();
                CalcOffer();
                CalcCostOfVeh();
                CalcOnRoadPrice();
                txtCorpScheme.Focus();
                msg = true;
            }
        }
        if (msg == false)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), UniqueID, "alert('Select Products that you want to delete !!')", true);
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearAll();
        txtCustId.Text = "";
        FillVehGroupCode();
    }
    protected void btnClose_Click(object sender, EventArgs e)
    {
        Response.Redirect("SignIn.aspx");
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Response.Redirect("Reports/CheckList_Details.aspx");
    }
    
    public void ShowExchOffer()
    {
            string strdlt = "select Total_Offer from CHK_Exchange_Offer where Model_with_Type like '" + ViewState["ModelCode"] + "%' and Valid_From <= '" + txtChkDate.Text + "' and Valid_UPTO >= '" + txtChkDate.Text + "' and Location_Code = '" + Session["LocationCode"] + "'";
            DataSet ds2 = db.GetData(strdlt);
            if (ds2.Tables[0].Rows.Count > 0)
            {
                txtExchOffer.Text = ds2.Tables[0].Rows[0]["Total_Offer"].ToString();
                CalcOffer();
                CalcCostOfVeh();
            }
            else
                txtExchOffer.Text = "0.00".ToString();
    }

    protected void DrpEWType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpCustomerType.SelectedItem.Text == "Individual")
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type = '" + ViewState["ModelCode"] + "' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        else
        {
            ds = db.GetData("select * from CHKPriceList_CSD where Model_with_Type = '" + ViewState["ModelCode"] + "' and CHKPriceList_CSD.IsActive = 'True' and CHKPriceList_CSD.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        if (ds.Tables[0].Rows.Count > 0)
        {
            switch ( DrpEWType.Text)
            {
                case "Royal Platinum (5th Yr.)":
                    txtEWAmount.Text = ds.Tables[0].Rows[0]["EW_Royal_5th_Year"].ToString();
                    break;
                case "Platinum (4th Yr.)":
                    txtEWAmount.Text = ds.Tables[0].Rows[0]["EW_Platinum_4th_Year"].ToString();
                    break;
                case "None":
                    txtEWAmount.Text = "0";
                    break;
            }
            CalcOnRoadPrice();
        }
    }

    protected void DrpRTOType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpCustomerType.SelectedItem.Text == "Individual")
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type like '" + ViewState["ModelCode"] + "%' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        else
        {
            ds = db.GetData("select * from CHKPriceList_CSD where Model_with_Type like '" + ViewState["ModelCode"] + "%' and CHKPriceList_CSD.IsActive = 'True' and CHKPriceList_CSD.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        if (ds.Tables[0].Rows.Count > 0)
        {
            switch (DrpRTOType.Text)
            {
                case "Parmanent":
                    if(DrpTypeOfLoan.SelectedItem.Text == "Self")
                    {
                        txtRTOAmount.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["RTO_Permanent"]) - 1500).ToString();
                    }
                    txtRTOAmount.Text = ds.Tables[0].Rows[0]["RTO_Permanent"].ToString();
                    break;
                case "Temporary":
                    if (DrpTypeOfLoan.SelectedItem.Text == "Self")
                    {
                        txtRTOAmount.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["RTO_Temporary"]) - 1500).ToString();
                    }
                        txtRTOAmount.Text = ds.Tables[0].Rows[0]["RTO_Temporary"].ToString();
                    break;
                case "RTO + TRC(Both)":
                    txtRTOAmount.Text = (Convert.ToDecimal(ds.Tables[0].Rows[0]["RTO_Permanent"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["RTO_Temporary"])).ToString();
                    break;
                case "Commercial":
                    txtRTOAmount.Text = "0";
                    break;
                case "None":
                    txtRTOAmount.Text = "0";
                    break;
            }
            CalcOnRoadPrice();
        }
    }

    protected void DrpMGAScheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpCustomerType.SelectedItem.Text == "Individual")
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type like '" + ViewState["ModelCode"] + "' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        else
        {
            ds = db.GetData("select * from CHKPriceList_CSD where Model_with_Type like '" + ViewState["ModelCode"] + "' and CHKPriceList_CSD.IsActive = 'True' and CHKPriceList_CSD.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        if (ds.Tables[0].Rows.Count > 0)
        {
            switch (DrpMGAScheme.Text)
            {
                case "Basic":
                    txtMGAAmt.Text = ds.Tables[0].Rows[0]["MGA_Basic"].ToString();
                    break;
                case "Additional":
                    txtMGAAmt.Text = "0";
                    break;
                case "None":
                    txtMGAAmt.Text = "0";
                    break;
            }
            CalcOnRoadPrice();
        }
    }

    public void CalcTotRctAmt()
    {
        txtTotOffer.Text = (Convert.ToDecimal(txtCorpOffer.Text) + Convert.ToDecimal(txtConsOffer.Text) + Convert.ToDecimal(txtExchOffer.Text) + Convert.ToDecimal(txtAddnlOffer.Text) + +Convert.ToDecimal(txtMSSFOffer.Text)).ToString();
    }

    public void CalcTotReceipts()
    {
        Double TotRct = 0;
        if (Grd.Rows.Count > 0)
        {
            for (int i = 0; i < Grd.Rows.Count; i++)
            {
                Label RecAmt = (Label)Grd.Rows[i].FindControl("RecAmt");
                TotRct = TotRct + Convert.ToDouble(RecAmt.Text);
            }
            txtTotRecAmt.Text = TotRct.ToString();
            txtBalAmt.Text = (Convert.ToDecimal(txtTotRecAmt.Text) - Convert.ToDecimal(txtOnRoadPrice.Text)).ToString();
        }
        else
        {
            txtTotRecAmt.Text = "0";
            txtBalAmt.Text = (Convert.ToDecimal(txtTotRecAmt.Text) - Convert.ToDecimal(txtOnRoadPrice.Text)).ToString();
        }
    }

    public void CalcOffer()
    {
        txtTotOffer.Text = (Convert.ToDecimal(txtCorpOffer.Text) + Convert.ToDecimal(txtConsOffer.Text) + Convert.ToDecimal(txtExchOffer.Text) + Convert.ToDecimal(txtAddnlOffer.Text) + +Convert.ToDecimal(txtMSSFOffer.Text)).ToString();
    }

    public void CalcOnRoadPrice()
    {
        txtOnRoadPrice.Text = (Convert.ToDecimal(txtCostofVech.Text) + Convert.ToDecimal(txtInsAmount.Text) + Convert.ToDecimal(txtEWAmount.Text) + Convert.ToDecimal(txtRTOAmount.Text) + Convert.ToDecimal(txtMGAAmt.Text) + Convert.ToDecimal(txtAutoCard.Text) + Convert.ToDecimal(txtAntiTheft.Text) + Convert.ToDecimal(txtTAGAmount.Text) + Convert.ToDecimal(txtMCPCharges.Text) + Convert.ToDecimal(txtHPNCharges.Text) + Convert.ToDecimal(txtAccInsu.Text) + Convert.ToDecimal(txtTDSDeduction.Text)).ToString();
        //txtOnRoadPrice.Text = (Convert.ToDecimal(txtCostofVech.Text) + Convert.ToDecimal(txtInsAmount.Text) + Convert.ToDecimal(txtEWAmount.Text) + Convert.ToDecimal(txtRTOAmount.Text) + Convert.ToDecimal(txtMGAAmt.Text) + Convert.ToDecimal(txtAutoCard.Text) + Convert.ToDecimal(txtAntiTheft.Text)).ToString();
        txtBalAmt.Text = (Convert.ToDecimal(txtTotRecAmt.Text) - Convert.ToDecimal(txtOnRoadPrice.Text)).ToString();
       if (Convert.ToDouble(txtBalAmt.Text) > 0)
        {
            txtBalAmt.Style.Add("background-color", "Green");
            lblmsg.Text = "Excess";
        }
        else
        {
            txtBalAmt.Style.Add("background-color", "Red");
            lblmsg.Text = "Short";
        }
    }

    public void CalcCostOfVeh()
    {
        txtCostofVech.Text = "";
        txtCostofVech.Text = (Convert.ToDecimal(txtExShowroom.Text) - Convert.ToDecimal(txtTotOffer.Text)).ToString();
        //txtCostofVech.Text = (Convert.ToDecimal(txtCostofVech.Text) + Convert.ToDecimal(txtTDSDeduction.Text)).ToString();
    }
    protected void txtAddnlOffer_TextChanged(object sender, EventArgs e)
    {
        CalcOffer();
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }
    protected void DrpCorpName_SelectedIndexChanged(object sender, EventArgs e)
    {
        ds = db.GetData("Select CHK_ISL_RMK_Master.*,CHK_ISL_Offer.* from CHK_ISL_RMK_Master inner join CHK_ISL_Offer on CHK_ISL_RMK_Master.Scheme_Group = CHK_ISL_Offer.Scheme_Group where ISLRMKId = " + DrpCorpName.SelectedValue + " and Model_Group = '"+ DrpVehGroupCode.SelectedItem.Text + "' and Month_Code = MONTH(getDATE()) and Year_code = YEAR(getDATE())");
        txtCorpScheme.Text = ds.Tables[0].Rows[0]["Code"].ToString();
        txtCorpOffer.Text = ds.Tables[0].Rows[0]["Total_Offer"].ToString();
        CalcOffer();
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }

    protected void txtCorpScheme_TextChanged(object sender, EventArgs e)
    {
        ds = db.GetData("Select CHK_ISL_RMK_Master.*,CHK_ISL_Offer.* from CHK_ISL_RMK_Master inner join CHK_ISL_Offer on CHK_ISL_RMK_Master.Scheme_Group = CHK_ISL_Offer.Scheme_Group where CHK_ISL_RMK_Master.Code = '" + txtCorpScheme.Text + "' and Model_Group = '"+DrpVehGroupCode.SelectedItem.Text+ "' and Month_Code = MONTH(getDATE()) and Year_code = YEAR(getDATE())");
        if (ds.Tables[0].Rows.Count > 0)
        {
            DrpCorpName.SelectedItem.Text = ds.Tables[0].Rows[0]["CorporateName"].ToString();
            txtCorpOffer.Text = ds.Tables[0].Rows[0]["Total_Offer"].ToString();
        }
        else
        {
            DrpCorpName.SelectedItem.Text = "None";
            txtCorpOffer.Text = "0";
        }
        CalcOffer();
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }

    protected void txtMGAAmt_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtMCPCharges_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtInsAmount_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtRTOAmount_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void btnTransfer_Click(object sender, EventArgs e)
    {
        Response.Redirect("Sales_MonitoringRpt_Users.aspx");
    }

    protected void txtTAGAmount_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtEWAmount_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void chkFastTag_CheckedChanged(object sender, EventArgs e)
    {
        if (chkFastTag.Checked)
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type = '" + ViewState["ModelCode"] + "' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
            txtTAGAmount.Text = ds.Tables[0].Rows[0]["FastTag"].ToString();
            CalcOnRoadPrice();
        }
        else
        {
            txtTAGAmount.Text = 0.ToString();
            CalcOnRoadPrice();
        }
    }

    protected void CHKAutoCard_CheckedChanged(object sender, EventArgs e)
    {
        //if (CHKAutoCard.Checked)
        //{
        //    txtAutoCard.Text = "0.00";
        //    CalcOnRoadPrice();
        //}
        //else
        //{
        //    txtAutoCard.Text = "0.00";
        //    CalcOnRoadPrice();
        //}
    }

    protected void txtHPNCharges_TextChanged(object sender, EventArgs e)
    {
        CalcOnRoadPrice();
    }

    protected void txtAntiTheft_TextChanged(object sender, EventArgs e)
    {
        txtAntiTheft.Text = "0.00";
        CalcOnRoadPrice();
    }

    protected void btnGenGatePass_Click(object sender, EventArgs e)
    {
        Response.Redirect("Gen_GatePass.aspx");
    }

    public void sendmailtoNew()
    {
        string htmlTable = " <table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 1300 + "><tr style='background-color:green; color: White;'><th>Location</th><th>Invoice No.</th><th>Invoice Date</th><th>Invoice Amount</th><th>RTO</th><th>Comment</th><th>RTO Amount</th></tr>";
        DataSet ds = db.GetData("SELECT * FROM CHKMaster where CHKId = " + ViewState["print_id"] +"");

        if (!object.Equals(ds.Tables[0], null))
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    htmlTable += "<tr><td>" + ds.Tables[0].Rows[i]["Location_Code"] + "</td><td> " + ds.Tables[0].Rows[i]["DMSInvoiceNo"] + "</td><td> " + Convert.ToDateTime(ds.Tables[0].Rows[i]["DMSInvoiceDate"]).ToShortDateString() + "</td><td> " + ds.Tables[0].Rows[i]["OnRoad_Amount"] + "</td><td> " + ds.Tables[0].Rows[i]["RTO_Amount"] + "</td><td> " + ds.Tables[0].Rows[i]["CHKDescription"] + "</td><td> " + ds.Tables[0].Rows[i]["Cost_OfVehicle"] + "</td></tr>";
                }
                htmlTable += "</table>";
            }
        }
        string str = "Dear Concern,<br/><br/>";
        str += "Please note that a new billing has been arrised. Please do the needful as per the details below. Please : &nbsp;<b>Go To </b>&nbsp;<a href='http://premerp/sales/SignIn.aspx'>Update</a> <br/><br/><b>Note:</b> This is auto generated mail Thus, No need to reply on this.<br/><br/>";
        str += htmlTable;

        util.mail mail = new util.mail();
       
        mail.To = "erp.manager@premmotors.com";
        mail.CC = "erp.manager@premmotors.com";
        mail.BCC = "erp.manager@premmotors.com";

        mail.Subject = "ERP Pending point as on " + System.DateTime.Now.ToShortDateString() + "";
        mail.Message = str;

        mail.sendMail();
        //ScriptManager.RegisterStartupScript(this, typeof(Page), UniqueID, "alert('Pending List sent successfully !!')", true);
    }

    protected void drpTcs_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Convert.ToDecimal(txtCostofVech.Text) >= 1000000)
        {
            if(drpTcs.SelectedItem.Text == "1%")
            {
                txtTDSDeduction.Text = (Convert.ToDecimal("1.00") * Convert.ToDecimal(txtCostofVech.Text) / 100).ToString("#.##");
            }
            else if(drpTcs.SelectedItem.Text == "5%")
            {
                txtTDSDeduction.Text = (Convert.ToDecimal("5.00") * Convert.ToDecimal(txtCostofVech.Text) / 100).ToString("#.##");
            }
            else
                txtTDSDeduction.Text = "0.00";
        }
        else
            txtTDSDeduction.Text = "0.00";
            CalcCostOfVeh();
            CalcOnRoadPrice();

    }

    protected void DrpFinancerName_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpFinancerName.SelectedItem.Text == "CASH")
        {
            DrpTypeOfLoan.SelectedIndex = 3;
            txtPayoutAmount.Text = "0";
            txtDoAmount.Text = "0";
        }
        else
        DrpTypeOfLoan.SelectedIndex = 0;
    }

    protected void DrpAccInsu_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpAccInsu.SelectedItem.Text == "Yes")
        {
            txtAccInsu.Enabled = true;
            RequiredFieldValidator validator = new RequiredFieldValidator();
            validator.ID = "txtAccInsu" + new Random().Next(100, 1000);
            validator.ControlToValidate = ((TextBox)this.Form.FindControl("MainContent").FindControl("txtAccInsu")).ID;
            validator.EnableClientScript = true;
            validator.ErrorMessage = "";
            validator.Text = "*";
            validator.ValidationGroup = "save";
            validator.Display = ValidatorDisplay.Dynamic;

            this.Controls.Add(validator);
            txtAccInsu.Text = "0.00";
        }
        else
            txtAccInsu.Text = "0.00";
            txtAccInsu.Enabled = false;
    }



    protected void DrpCCPtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtAntiTheft.Text = "0.00";
        if (DrpCustomerType.SelectedItem.Text == "Individual")
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type = '" + ViewState["ModelCode"] + "' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        else
        {
            ds = db.GetData("select * from CHKPriceList_CSD where Model_with_Type = '" + ViewState["ModelCode"] + "' and CHKPriceList_CSD.IsActive = 'True' and CHKPriceList_CSD.Location_Code = '" + ViewState["LocationCode"] + "'");
        }
        if (ds.Tables[0].Rows.Count > 0)
        {
            switch (DrpCCPtype.Text)
            {
                case "CCP Gold":
                    txtAntiTheft.Text = ds.Tables[0].Rows[0]["CCPGold"].ToString();
                    break;
                case "CCP Platinum":
                    txtAntiTheft.Text = ds.Tables[0].Rows[0]["CCPPlatinum"].ToString();
                    break;
                case "CCP Royal Platinum":
                    txtAntiTheft.Text = ds.Tables[0].Rows[0]["CCPRoyalPlatinum"].ToString();
                    break;
                case "None":
                    txtAntiTheft.Text = "0";
                    break;
            }
            CalcOnRoadPrice();
        }
    }

    protected void CHKAutoCard_CheckedChanged1(object sender, EventArgs e)
    {
        if (CHKAutoCard.Checked)
        {
            ds = db.GetData("select * from CHKPriceList_Normal where Model_with_Type = '" + ViewState["ModelCode"] + "' and CHKPriceList_Normal.IsActive = 'True' and CHKPriceList_Normal.Location_Code = '" + ViewState["LocationCode"] + "'");
            txtAutoCard.Text = ds.Tables[0].Rows[0]["Auto_Card"].ToString();
            CalcOnRoadPrice();
        }
        else
        {
            txtAutoCard.Text = 0.ToString();
            CalcOnRoadPrice();
        }
    }

    protected void txtMSSFOffer_TextChanged(object sender, EventArgs e)
    {
        CalcOffer();
        CalcCostOfVeh();
        CalcOnRoadPrice();
    }
}