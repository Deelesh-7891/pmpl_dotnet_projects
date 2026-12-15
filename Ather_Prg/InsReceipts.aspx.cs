using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Wizard : System.Web.UI.Page    
{
    DB db = new DB();
    SqlConnection con = new SqlConnection();
    SqlDataAdapter adp = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataSet ds = new DataSet();
    DataTable tb = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["recname"] == null)
        {
            Response.Redirect("User_Login.aspx", false);
        }
        if (!IsPostBack)
        {
            //refreshdata();
            FillInsComp();
            fillPaymentMode();
            fillBankName();
            RadioButton4.Checked = true;
            RadioButton1.Checked = true;
            FillAccountNo();
            ViewState["LocationCode"] = Session["LocationCode"];
            btnSubmit.Enabled = true;
            
        }
    }

    public string GetChkId()
    {
        if (!string.IsNullOrEmpty(Session["LocationCode"] as string))
        {
            string recno = "INS";
            recno += Session["LocationCode"].ToString();
            recno += "/" + Session["FYCode"].ToString() + "/";
            ds = db.GetData("Select count(*) as MaxNo from Rect_Details where LocationId = '" + Session["LocationCode"] + "' and FYId = " + Session["FYCode"] + "");
            recno += (Convert.ToInt32(ds.Tables[0].Rows[0]["MaxNo"]) + 1).ToString();
            return recno;
        }
        else
        {
            Response.Redirect("User_Login.aspx");
            return null;
        }
    }

    //private void refreshdata()
    //{
    //    Lbl_CustId.Text = txt_CustId.Text;
    //    Lbl_CustName.Text = txt_CustName.Text;
    //    if (DrpInsuComp.SelectedIndex > 0)
    //    {
    //        Lbl_InsuName.Text = DrpInsuComp.SelectedItem.Text;
    //    }
    //    if (ddl_PaymentMode.SelectedIndex > 0)
    //    {
    //        Lbl_PaymentMode.Text = ddl_PaymentMode.SelectedItem.Text;
    //    }
    //    Lbl_PolicyNo.Text = txtPolicyNo.Text;
    //    Lbl_Amount.Text = txtAmount.Text;
    //}

    public void fillBankName()
    {
        //DrpBankName.Items.Clear();
        //DrpBankName.DataSource = db.GetData("select * from CHK_FinancerName order by FiaancerName");
        //DrpBankName.DataTextField = "FiaancerName";
        //DrpBankName.DataValueField = "FinId";
        //DrpBankName.DataBind();
        //DrpBankName.Items.Insert(0, "SELECT BANK NAME");

        //DrpBankName2.Items.Clear();
        //DrpBankName2.DataSource = db.GetData("select * from CHK_FinancerName order by FiaancerName");
        //DrpBankName2.DataTextField = "FiaancerName";
        //DrpBankName2.DataValueField = "FinId";
        //DrpBankName2.DataBind();
        //DrpBankName2.Items.Insert(0, "SELECT BANK NAME");
    }

    //protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    //{
    //    WizardStepType t = Wizard1.WizardSteps[e.NextStepIndex].StepType;
    //    if (e.NextStepIndex == 3)
    //    {
    //        refreshdata();
    //    }
    //    if (t == WizardStepType.Finish)
    //    {
    //        string strdlt = "Insert into Trans_Details(Cust_Id,TransDate,InsurerName,ModeOfPayment,CardNumber,CustomerName,PolicyNumber,RecAmount) Values";
    //        strdlt += "('" + txt_CustId.Text.Trim() + "',getdate(), '" + DrpInsuComp.SelectedItem.Text + "','" + ddl_PaymentMode.SelectedItem.Text + "','" + txt_TransNum.Text.Trim() + "', '" + txt_CustName.Text.Trim() + "','" + txtPolicyNo.Text.Trim() + "', " + Convert.ToDecimal(txtAmount.Text) + ")";
    //        db.ExecuteData(strdlt);
    //    }
    //}

    public void fillPaymentMode()
    {
        ddl_PaymentMode.Items.Add("CASH");
        ddl_PaymentMode.Items.Add("CHEQUE");
        ddl_PaymentMode.Items.Add("CREDIT/DEBIT CARD");
        ddl_PaymentMode.Items.Add("RTGS/NEFT");
        ddl_PaymentMode.Items.Add("UPI");
        ddl_PaymentMode.Items.Add("PAYTM");
        ddl_PaymentMode.Items.Add("INSTA MOJO");
        ddl_PaymentMode.Items.Insert(0, "SELECT PAYMENT MODE");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string InsuType = string.Empty;
        string Cust_Id = string.Empty;
        string ChequeDate = string.Empty;
        string VehRegNo = string.Empty;
        string Remarks = string.Empty;
        string printid = string.Empty;
        string DrwaerBank = string.Empty;
        string DepositBank = string.Empty;
        string InstrumentNumber = string.Empty;  

        //ViewState["RecNo"] = GetChkId();
        btnSubmit.Enabled = false;
            if (txtChqDate.Text == "")
            {
                ChequeDate = "";
            }
            ChequeDate = txtChqDate.Text;
            if (txt_CustId.Text == "")
            {
                Cust_Id = "";
            }
            Cust_Id = txt_CustId.Text;

            if (txtVehRegNo.Text == "")
            {
                VehRegNo = "";
            }
            VehRegNo = txtVehRegNo.Text.ToUpper();

            if (txtEndorsement.Text == "")
            {
                Remarks = "";
            }
            Remarks = txtEndorsement.Text;

            if (RadioButton3.Checked)
            {
                InstrumentNumber = "New";
            }
            else if(RadioButton4.Checked)
            {
                InstrumentNumber = "Renewal";
            }

            if (RadioButton1.Checked)
            {
                InsuType = "HSBC Auto Debit";
            }
            else
            {
                InsuType = "ICICI Credit Card";
            }
            if (DrpBankName.SelectedIndex > 0)
            {
                DrwaerBank = DrpBankName.SelectedItem.Text;
            }
            else
                DrwaerBank = "";
            if (DrpBankName2.SelectedIndex > 0)
            {
                DepositBank = DrpBankName2.SelectedItem.Text;
            }
            else
                DepositBank = "";

            string strdlt = "Insert into Rect_Details(CustId,RectNo,VehRegNo,TransDate,InsurerName,ModeOfPayment,TransNumber,ChequeDate,DrawerBank,DepositBank,LastDigitCC,CustomerName,PolicyNumber,InstrumentNumber,RecAmount,Remarks,LocationId,InsuType,HSBCActNo,ICICIActNo,IsActive,IsDelete,CreatedOn,CreatedBy,FYID,RefID) Values";
            strdlt += "('" + Cust_Id + "','" + ViewState["RecNo"] + "','" + VehRegNo + "',getdate(),'" + DrpInsuComp.SelectedItem.Text + "','" + ddl_PaymentMode.SelectedItem.Text + "','" + txt_TransNum.Text.Trim() + "','" + ChequeDate + "','" + DrwaerBank + "','" + DepositBank + "','" + txtCCdigit.Text + "','" + txt_CustName.Text + "','" + txtPolicyNo.Text + "', '"+InstrumentNumber+"',"+Convert.ToDecimal(txtAmount.Text) + ",'"+txtEndorsement.Text+ "','"+ViewState["LocationCode"]+"','"+ InsuType + "','"+ DrpBankAccountNo.SelectedItem.Text + "','" + DrpBankAccountNo.SelectedItem.Text + "',1,0,getdate(),"+Session["recid"]+",23,'" + txtReq_Id.Text+"')";

            db.ExecuteData(strdlt);
            Init(); 
            printid = db.GetData("select max(TransId) as printid from Trans_Details").Tables[0].Rows[0]["printid"].ToString();
            
            Response.Redirect("Rect_Print.aspx?printid=" + printid + "");
        //}
    }


    public void FillInsComp()
    {
        //DrpInsuComp.Items.Clear();
        //DrpInsuComp.DataSource = db.GetData("select * from InsuranceMaster order by InsuName");
        //DrpInsuComp.DataTextField = "InsuName";
        //DrpInsuComp.DataValueField = "InsuId";
        //DrpInsuComp.DataBind();
        //DrpInsuComp.Items.Insert(0, "SELECT INSURER");
    }

    protected void ddl_PaymentMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddl_PaymentMode.SelectedItem.Text == "CHEQUE")
        {
            txt_TransNum.Visible = true;
            txt_TransNum.Attributes["placeholder"] = "CHEQUE NUMBER";
            txtChqDate.Visible = true;
            lblDrawerBank.Visible = true;
            lblDepositBank.Visible = true;
            DrpBankName.Visible = true;
            DrpBankName2.Visible = true;
            txtCCdigit.Visible = false;
        }
        else if(ddl_PaymentMode.SelectedItem.Text == "RTGS/NEFT")
        {
            txt_TransNum.Visible = true;
            txt_TransNum.Attributes["placeholder"] = "UTR NUMBER";
            txtChqDate.Visible = false;
            lblDrawerBank.Visible = false;
            lblDepositBank.Visible = false;
            DrpBankName.Visible = false;
            DrpBankName2.Visible = false;
            txtCCdigit.Visible = false;
        }
        else if (ddl_PaymentMode.SelectedItem.Text == "CREDIT/DEBIT CARD")
        {
            txt_TransNum.Visible = true;
            txt_TransNum.Attributes["placeholder"] = "TID NO.";
            txtCCdigit.Visible = true;
            txtChqDate.Visible = false;
            lblDrawerBank.Visible = false;
            lblDepositBank.Visible = false;
            DrpBankName.Visible = false;
            DrpBankName2.Visible = false;
        }
        else if (ddl_PaymentMode.SelectedItem.Text == "CASH")
        {
            txt_TransNum.Visible = false;
            txtChqDate.Visible = false;
            lblDrawerBank.Visible = false;
            lblDepositBank.Visible = false;
            DrpBankName.Visible = false;
            DrpBankName2.Visible = false;
            txtCCdigit.Visible = false;
        }
        else
        {
            txt_TransNum.Visible = true;
            txt_TransNum.Attributes["placeholder"] = "TRANS NUMBER";
            txtChqDate.Visible = false;
            lblDrawerBank.Visible = false;
            lblDepositBank.Visible = false;
            DrpBankName.Visible = false;
            DrpBankName2.Visible = false;
            txtCCdigit.Visible = false;
        }
    }

    protected void RadioButton3_CheckedChanged(object sender, EventArgs e)
    {
        txt_CustId.Visible = true;
        txtVehRegNo.Visible = false;
        ddl_PaymentMode.Items.Clear();
        ddl_PaymentMode.Items.Add("DEBIT TO CUSTOMER");
    }

    protected void RadioButton4_CheckedChanged(object sender, EventArgs e)
    {
        txt_CustId.Visible = false;
        txtVehRegNo.Visible = true;
        ddl_PaymentMode.Items.Clear();
        fillPaymentMode();
    }

    protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
    {
        DrpBankAccountNo.Visible = true;
        FillAccountNo();
    }

    protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
    {
        DrpBankAccountNo.Visible = true;
        FillAccountNo();
    }

    public void FillAccountNo()
    {
        if(RadioButton1.Checked)
        {
            //DrpBankAccountNo.DataSource = db.GetData("select * from Insutype where InsuTypeName='HSBC'");
            //DrpBankAccountNo.DataTextField = "AccountNumber";
            //DrpBankAccountNo.DataValueField = "IntypeId";
            //DrpBankAccountNo.DataBind();
            //DrpBankAccountNo.Items.Insert(0, "Select Account No");
        }
        else
        {
            //DrpBankAccountNo.DataSource = db.GetData("select * from Insutype where InsuTypeName='ICICI'");
            //DrpBankAccountNo.DataTextField = "AccountNumber";
            //DrpBankAccountNo.DataValueField = "IntypeId";
            //DrpBankAccountNo.DataBind();
            //DrpBankAccountNo.Items.Insert(0, "Select Account No");
        }
    }

    public void Init()
    {
        txt_CustId.Text = "";
        txt_CustName.Text = "";
        txtVehRegNo.Text = "";
        txtEndorsement.Text = "";
        ddl_PaymentMode.SelectedIndex = 0;
        txt_TransNum.Text = "";
        txtChqDate.Text = "";
        //DrpBankAccountNo.SelectedIndex = 0;
        DrpInsuComp.SelectedIndex = 0;
        txtReq_Id.Text = "";
        txtPolicyNo.Text = "";
        txtEndorsement.Text = "";
        txtAmount.Text = "";
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Init();
    }
}