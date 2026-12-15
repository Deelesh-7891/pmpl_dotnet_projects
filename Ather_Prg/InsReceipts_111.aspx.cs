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
        if (!IsPostBack)
        {
            //refreshdata();
            FillInsComp();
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

    public void FillInsuComp()
    {
        //DrpInsuComp.Items.Clear();
        //DrpInsuComp.DataSource = db.GetData("select * from InsuranceMaster order by InsuName");
        //DrpInsuComp.DataTextField = "InsuName";
        //DrpInsuComp.DataValueField = "InsuId";
        //DrpInsuComp.DataBind();
        //DrpInsuComp.Items.Insert(0, "SELECT INSURER");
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

    protected void btnNext_Click(object sender, EventArgs e)
    {
        div1.Visible = false;
        div2.Visible = true;
        div3.Visible = false;
       
        btnNext.Visible = false;
        btnNext1.Visible = true;
        btnPrev.Visible = true;
        
    }

    protected void btnNext1_Click(object sender, EventArgs e)
    {
        div1.Visible = false;
        div2.Visible = false;
        div3.Visible = true;
        
        btnNext.Visible = false;
        btnNext1.Visible = false;
        btnPrev.Visible = true;
        btnSubmit.Visible = true;
    }

    protected void btnNext2_Click(object sender, EventArgs e)
    {
        //div1.Visible = false;
        //div2.Visible = false;
        //div3.Visible = false;
       
        //btnNext.Visible = false;
        //btnNext1.Visible = false;
        
        //btnSubmit.Visible = true;
        //btnPrev.Visible = true;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string InsuType = string.Empty;
        if (RadioButton1.Checked)
        {
            InsuType = "HSBC Auto Debit";
        }
        else if (RadioButton2.Checked)
        {
            InsuType = "ICICI Credit Card";
        }
        string strdlt = "Insert into Trans_Details(Cust_Id,TransDate,InsurerName,ModeOfPayment,CardNumber,CustomerName,PolicyNumber,RecAmount,InsuType) Values";
        strdlt += "('" + txt_CustId.Text.Trim() + "',getdate(), '" + DrpInsuComp.SelectedItem.Text + "','" + ddl_PaymentMode.SelectedItem.Text + "','" + txt_TransNum.Text.Trim() + "', '" + txt_CustName.Text.Trim() + "','" + txtPolicyNo.Text.Trim() + "', " + Convert.ToDecimal(txtAmount.Text) + ", '"+ InsuType +"' )";
        db.ExecuteData(strdlt);
        Response.Redirect("Rect_Print.aspx");
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        if(btnSubmit.Visible == true)
        {
            div1.Visible = false;
            div2.Visible = false;
            div3.Visible = true;
            btnNext.Visible = false;
            btnNext1.Visible = false;
            btnPrev.Visible = true;
            btnSubmit.Visible = false;
        }
        //else if(btnNext2.Visible == true)
        //{
        //    div1.Visible = false;
        //    div2.Visible = false;
        //    div3.Visible = true;
            
        //    btnNext.Visible = false;
        //    btnNext1.Visible = true;
        //    btnNext2.Visible = false;
        //    btnPrev.Visible = true;
        //}
        else
        {
            div1.Visible = false;
            div2.Visible = false;
            div3.Visible = true;
            
            btnNext.Visible = true;
            btnNext1.Visible = false;
            //btnNext2.Visible = false;
            btnPrev.Visible = true;
        }

    }

    public void FillInsComp()
    {
        DrpInsuComp.Items.Clear();
        DrpInsuComp.DataSource = db.GetData("select * from InsuranceMaster order by InsuName");
        DrpInsuComp.DataTextField = "InsuName";
        DrpInsuComp.DataValueField = "InsuId";
        DrpInsuComp.DataBind();
        DrpInsuComp.Items.Insert(0, "SELECT INSURER");
    }

    protected void ddl_PaymentMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddl_PaymentMode.SelectedItem.Text == "CHEQUE")
        {
            txt_TransNum.Attributes["placeholder"] = "CHEQUE NUMBER";
        }
        else if(ddl_PaymentMode.SelectedItem.Text == "RTGS/NEFT")
        {
            txt_TransNum.Attributes["placeholder"] = "UTR NUMBER";
        }
        else if (ddl_PaymentMode.SelectedItem.Text == "CREDIT/DEBIT CARD")
        {
            txt_TransNum.Attributes["placeholder"] = "UTR NUMBER";
        }
        else
        {
            txt_TransNum.Attributes["placeholder"] = "TRANS NUMBER";
        }
    }
}