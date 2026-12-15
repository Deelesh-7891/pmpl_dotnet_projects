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
            refreshdata();
            FillInsuComp();
        }
    }
    private void refreshdata()
    {
        Lbl_CustId.Text = txt_CustId.Text;
        Lbl_CustName.Text = txt_CustName.Text;
        if (DrpInsuComp.SelectedIndex > 0)
        {
            Lbl_InsuName.Text = DrpInsuComp.SelectedItem.Text;
        }
        if (ddl_PaymentMode.SelectedIndex > 0)
        {
            Lbl_PaymentMode.Text = ddl_PaymentMode.SelectedItem.Text;
        }
        Lbl_PolicyNo.Text = txtPolicyNo.Text;
        Lbl_Amount.Text = txtAmount.Text;
    }

    public void FillInsuComp()
    {
        DrpInsuComp.Items.Clear();
        DrpInsuComp.DataSource = db.GetData("select * from InsuranceMaster order by InsuName");
        DrpInsuComp.DataTextField = "InsuName";
        DrpInsuComp.DataValueField = "InsuId";
        DrpInsuComp.DataBind();
        DrpInsuComp.Items.Insert(0, "SELECT INSURER");
    }
    protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    {
        WizardStepType t = Wizard1.WizardSteps[e.NextStepIndex].StepType;
        if (e.NextStepIndex == 3)
        {
            refreshdata();
        }
        if (t == WizardStepType.Finish)
        {
            string strdlt = "Insert into Trans_Details(Cust_Id,TransDate,InsurerName,ModeOfPayment,CardNumber,CustomerName,PolicyNumber,RecAmount) Values";
            strdlt += "('" + txt_CustId.Text.Trim() + "',getdate(), '" + DrpInsuComp.SelectedItem.Text + "','" + ddl_PaymentMode.SelectedItem.Text + "','" + txt_TransNum.Text.Trim() + "', '" + txt_CustName.Text.Trim() + "','" + txtPolicyNo.Text.Trim() + "', " + Convert.ToDecimal(txtAmount.Text) + ")";
            db.ExecuteData(strdlt);
        }
    }
}