using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using RMG;
using System.Globalization;

public partial class Customer_Receipts : System.Web.UI.Page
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
            Response.Redirect("SignIn.aspx", false);
        }
       
        if (!IsPostBack)
        {
            FillBank();
            FillDrawerBank();
            FillModel();
            FillSalesP();
            rdpSale.Checked = true;
            receiptNo.Text = GetChkId();
        }
    }

    public void FillBank()
    {
        deposit_bank.Items.Clear();
       
            deposit_bank.DataSource = db.GetDataTest("select * from BankMaster order by BankName");
            deposit_bank.DataTextField = "BankName";
            deposit_bank.DataValueField = "BankId";
            deposit_bank.DataBind();
            deposit_bank.Items.Insert(0, "Select Bank Name");
    }

    public void FillDrawerBank()
    {
        drawer_bank.Items.Clear();
        drawer_bank.DataSource = db.GetDataTest("select * from FinancerMaster order by FiaancerName");
        drawer_bank.DataTextField = "FiaancerName";
        drawer_bank.DataValueField = "FinId";
        drawer_bank.DataBind();
        drawer_bank.Items.Insert(0, "Select Bank Name");
    }

    public void FillModel()
    {
        DrpModel.Items.Clear();
        DrpModel.DataSource = db.GetDataTest("select * from ModelMaster order by Model_Cd");
        DrpModel.DataTextField = "Model_Cd";
        DrpModel.DataValueField = "ModelId";
        DrpModel.DataBind();
        DrpModel.Items.Insert(0, "Select Model");
    }

    public void FillSalesP()
    {
        DrpSalesPerson.Items.Clear();
        DrpSalesPerson.DataSource = db.GetDataTest("select * from SalesPersonMaster order by EmpName");
        DrpSalesPerson.DataTextField = "EmpName";
        DrpSalesPerson.DataValueField = "SPId";
        DrpSalesPerson.DataBind();
        DrpSalesPerson.Items.Insert(0, "Select Sales Person");
    }

    public string GetChkId()
    {
        string recno = "";
        string rectype = "";
        if (!string.IsNullOrEmpty(Session["LocationCode"] as string))
        {
            if (rdpSale.Checked)
            {
                recno = "REC";
                rectype = "Sale";
                order_id.Visible = true;
                customer_id.Visible = true;
                VINNo.Visible = false;
                VehNo.Visible = false;
                lblOrder.Text = "Order Id";
                lblCustId.Text = "Customer Id";
            }
            else if (rdpService.Checked)
            {
                recno = "RCP";
                rectype = "Service";
                order_id.Visible = false;
                customer_id.Visible = false;
                VINNo.Visible = true;
                VehNo.Visible = true;
                lblOrder.Text = "VIN No.";
                lblCustId.Text = "Vehicle No.&nbsp;";
            }
            else
            {
                recno = "INS";
                rectype = "Insurance";
                order_id.Visible = false;
                customer_id.Visible = false;
                VINNo.Visible = true;
                VehNo.Visible = true;
            }
            
            recno += ""+ Session["FYCode"].ToString() +"";

            // Get current count from DB
            ds = db.GetData("SELECT COUNT(*) AS MaxNo FROM Rect_Details WHERE LocationId = '" + Session["LocationCode"] + "' AND FYId = " + Session["FYCode"] + " and REC_TYPE = '" + rectype +"'  ");

            // Increment count
            int nextNo = Convert.ToInt32(ds.Tables[0].Rows[0]["MaxNo"]) + 1;

            // Format number part as 5 digits (with leading zeros)
            recno += nextNo.ToString("D5"); // "D5" = pad to 5 digits with leading zeros

            // Set date and return recno
            //receipt_date.Text = DateTime.Now.ToString("dd/MM/yyyy");
            receipt_date.Text = DateTime.Now.ToString("MM/dd/yyyy");

            
            return recno;
        }
        else
        {
            Response.Redirect("SignIn.aspx");
            return null;
        }
    }

    //hs
    //public string GetChkId()
    //{
    //    if (!string.IsNullOrEmpty(Session["LocationCode"] as string))
    //    {
    //        string recno = "REC";
    //        recno += "/" + Session["FYCode"].ToString() + "/";

    //        ds = db.GetData("Select count(*) as MaxNo from Rect_Details where LocationId = '"
    //                         + Session["LocationCode"] + "' and FYId = " + Session["FYCode"]);

    //        int nextNo = Convert.ToInt32(ds.Tables[0].Rows[0]["MaxNo"]) + 1;

    //        // Format as 4-digit number with leading zeros
    //        recno += nextNo.ToString("D4");

    //        return recno;
    //    }
    //    else
    //    {
    //        Response.Redirect("User_Login.aspx");
    //        return null;
    //    }
    //}

    //hs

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
        string chequeDate = string.Empty;
        string TransNumber = string.Empty;
        string REC_TYPE = string.Empty;

        ViewState["RecNo"] = GetChkId();
        //btnSubmit.Enabled = false;
        //if (txtChqDate.Text == "")
        //{
        //    ChequeDate = "";
        //}
        //ChequeDate = txtChqDate.Text;
        //if (txt_CustId.Text == "")
        //{
        //    Cust_Id = "";
        //}
        //Cust_Id = txt_CustId.Text;

        //if (txtVehRegNo.Text == "")
        //{
        //    VehRegNo = "";
        //}
        //VehRegNo = txtVehRegNo.Text.ToUpper();
        if (rdpSale.Checked)
        {
            REC_TYPE = "Sale";
        }
        else if (rdpService.Checked)
        {
            REC_TYPE = "Service";
        }
        else
        {
            REC_TYPE = "Insurance";
        }
        
        if (dd_cheque_no.Text != "")
        {
            TransNumber = dd_cheque_no.Text;
        }
        else if (utr_no.Text != "")
        {
            TransNumber = utr_no.Text;
        }
        else
        {
            TransNumber = credit_card_no.Text;
        }


        //Remarks = txtEndorsement.Text;

        //if (RadioButton3.Checked)
        //{
        //    InstrumentNumber = "New";
        //}
        //else if (RadioButton4.Checked)
        //{
        //    InstrumentNumber = "Renewal";
        //}

        //if (RadioButton1.Checked)
        //{
        //    InsuType = "HSBC Auto Debit";
        //}
        //else
        //{
        //    InsuType = "ICICI Credit Card";
        //}
        //if (DrpBankName.SelectedIndex > 0)
        //{
        //    DrwaerBank = DrpBankName.SelectedItem.Text;
        //}
        //else
        //    DrwaerBank = "";
        if (deposit_bank.SelectedIndex > 0)
        {
            DepositBank = deposit_bank.SelectedItem.Text;
        }
        else
            DepositBank = "";

        if (drawer_bank.SelectedIndex > 0)
        {
            DrwaerBank = drawer_bank.SelectedItem.Text;
        }
        else
            DrwaerBank = "";

        //dd_cheque_date.Text = "1900-00-00";
        //DateTime dt1 = DateTime.Parse(dd_cheque_date.Text);
        // string Chqdate = dt1.ToString("yyyy-MM-dd");

      

        //DateTime date = DateTime.ParseExact(
        //    receipt_date.Text.Trim(),
        //    "dd/MM/yyyy",
        //    CultureInfo.InvariantCulture
        //);



        //DateTime dt = DateTime.Parse(receipt_date.Text);
        //string date = dt.ToString("yyyy-MM-dd");

        // DateTime dt = DateTime.ParseExact(receipt_date.Text, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture);
        // string date = dt.ToString("yyyy-MM-dd");
        
        if (Convert.ToDecimal(receipt_amount.Text) <= 200000)
        {
            string strdlt = "Insert into Rect_Details (RectNo,RecDate,OrderId,CustId,CustomerName,Add1,Cust_GSTNo,Cust_PANNo,City,State,Pin,ChassisNo,ModeOfPayment,DrawerBank,DepositBank,TransNumber,RecAmount,Remarks,LocationId,IsActive,IsDelete,CreatedOn,CreatedBy,FYID,PhoneNo,REC_TYPE,VehNo,VINNo,InvoiceNo,ModelId,SalPerId) Values ";
            strdlt += "('" + ViewState["RecNo"] + "','" + receipt_date.Text + "','" + order_id.Text + "','" + customer_id.Text + "','" + customer_name.Text + "','" + address1.Text + "','" + gst_no.Text + "','" + pan_no.Text + "','" + city.Text + "','" + state.Text + "','" + pin_code_no.Text + "','" + chassis_no.Text + "', '" + payMode.Items[payMode.SelectedIndex].Text + "','" + DrwaerBank +"','" + DepositBank + "','" + TransNumber + "'," + Convert.ToDecimal(receipt_amount.Text) + ", '" + remarks.Text + "','" + Session["LocationCode"] + "',1,0,getdate()," + Session["recid"] + ",25,'" + phone_no.Text + "','" + REC_TYPE + "','" + VehNo.Text + "','" + VINNo.Text + "','" + txtInvNo.Text + "'," + DrpModel.SelectedValue + "," + DrpSalesPerson.SelectedValue + ")";

            db.ExecuteData(strdlt);
            Init();
            printid = db.GetData("select max(TransId) as printid from Rect_Details").Tables[0].Rows[0]["printid"].ToString();
            receiptNo.Text = GetChkId();
            string url = "Rect_Print.aspx?printid=" + printid;

            // 3️⃣ Inject JS to open new tab AFTER server processing is done
            string script = "window.open('" + url + "', '_blank');";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenNewTab", script, true);
        }
        else
        {
            Functions.MsgBox("You can not received amount more then 2 lacs.");
        }
        //Response.Redirect("Rect_Print.aspx?printid=" + printid + "");
        //}
    }

    public void Init()
    {
        order_id.Text = "";
        customer_id.Text = "";
        customer_name.Text = "";
        gst_no.Text = "";
        payMode.SelectedIndex = 0;
        pan_no.Text = "";
        phone_no.Text = "";
        address1.Text = "";
        city.Text = "";
        state.Text = "";
        pin_code_no.Text = "";
        chassis_no.Text = "";
        remarks.Text = "";
        deposit_bank.SelectedIndex = 0;
        drawer_bank.SelectedIndex = 0;
        VINNo.Text = "";
        VehNo.Text = "";
        dd_cheque_no.Text = "";
        dd_cheque_date.Text = "";
        receipt_amount.Text = "";
        credit_card_no.Text = "";
        utr_no.Text = "";
        txtInvNo.Text = "";
        DrpModel.SelectedIndex = 0;
        DrpSalesPerson.SelectedIndex = 0;


    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Init();
    }




    protected void rdpSale_CheckedChanged(object sender, EventArgs e)
    {
        receiptNo.Text = GetChkId();
        ClientScript.RegisterStartupScript(this.GetType(), "callJS", "togglePaymentFields();", true);
    }



    protected void rdpService_CheckedChanged(object sender, EventArgs e)
    {
        receiptNo.Text = GetChkId();
        ClientScript.RegisterStartupScript(this.GetType(), "callJS", "togglePaymentFields();", true);
    }

    protected void rdpIns_CheckedChanged(object sender, EventArgs e)
    {
        receiptNo.Text = GetChkId();
        ClientScript.RegisterStartupScript(this.GetType(), "callJS", "togglePaymentFields();", true);
    }
}