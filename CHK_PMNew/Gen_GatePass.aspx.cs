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
    DB db = new DB();
    public int SNO = 0;
    public int SNO1 = 0;
    string pid = "";
    DataTable tbl = new DataTable();
    SqlDataReader dr;
    SqlConnection con = new SqlConnection();
    SqlCommand cmd = new SqlCommand();
    public static string tpId = "";
    string Folder = "../upload/";
    string filename1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
       
    }
       

    public void clearall()
    {
        txtChasisNo.Text = "";
        txtLocation.Text = "";
        txtVariantCode.Text = "";
        txtEngineNumber.Text = "";
        txtKeyNumber.Text = "";
        txtColorCode.Text = "";
        txtColorDescription.Text = "";
        txtREmarks.Text = "";
        
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        
        if (txtChasisNo.Text != "")
        {
            DataSet ds = db.GetData("select * from CHK_Vechile_Purchase inner join CHKMaster on CHK_Vechile_Purchase.ChassisNumber = CHKMaster.ChassisNumber where CHKMaster.ChassisNumber = '" + txtChasisNo.Text + "'");
            if(ds.Tables[0].Rows.Count > 0)
            {
                txtLocation.Text = ds.Tables[0].Rows[0]["Location_Code"].ToString();
                txtVariantCode.Text = ds.Tables[0].Rows[0]["VariantCode"].ToString();
                txtEngineNumber.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString();
                txtKeyNumber.Text = ds.Tables[0].Rows[0]["KeyNumber"].ToString();
                txtColorCode.Text = ds.Tables[0].Rows[0]["ColorCode"].ToString();
                txtColorDescription.Text = ds.Tables[0].Rows[0]["ColorDescription"].ToString();
                lblChkListNo.Text = ds.Tables[0].Rows[0]["CHKListNo"].ToString();
                lblCustName.Text = ds.Tables[0].Rows[0]["CUSTOMER_NAME"].ToString();
                lblInvNo.Text = ds.Tables[0].Rows[0]["DMSInvoiceNo"].ToString();
                lblInvDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["DMSInvoiceDate"]).ToString("dd/MM/yyy");
                lblDSEname.Text = ds.Tables[0].Rows[0]["DSE_1"].ToString(); 
                lblChkId.Text = ds.Tables[0].Rows[0]["CHKId"].ToString();
            }
        }
    }

    protected void btnTransfer_Click(object sender, EventArgs e)
    {
        string printid = "";
        ViewState["GPNo"] = GetChkId();

        //btnSubmit.Enabled = false;
        //if (txtChqDate.Text == "")
        //{
        //    ChequeDate = "";
        //}

        string strdlt = "Insert into CHK_GatePassDetails(GPNo,GPDate,CHKId,Location_Code,IsActive,IsDelete,UserId,CreatedOn) Values";
        strdlt += "('" + ViewState["GPNo"] + "',getdate()," + Convert.ToInt32(lblChkId.Text) + ",'" + Session["LocationCode"] + "',1,0," + Session["recid"] + ",getdate())";

        db.ExecuteData(strdlt);
        //Init();
        printid = db.GetData("select max(GPId) as printid from CHK_GatePassDetails").Tables[0].Rows[0]["printid"].ToString();

        Response.Redirect("GatePass_Print.aspx?printid=" + printid + "");
        //Response.Redirect("GatePass_Print.aspx");
    }



    public string GetChkId()
    {
        DataSet ds = new DataSet();
        if (!string.IsNullOrEmpty(Session["LocationCode"] as string))
        {
            string recno = "GP";
            recno += Session["LocationCode"].ToString();
            recno += "/" + Session["FYCode"].ToString() + "/";
            ds = db.GetData("Select count(*) as MaxNo from CHK_GatePassDetails where Location_Code = '" + Session["LocationCode"] + "'");
            recno += (Convert.ToInt32(ds.Tables[0].Rows[0]["MaxNo"]) + 1).ToString();
            return recno;
        }
        else
        {
            Response.Redirect("SignIn.aspx");
            return null;
        }
    }
}