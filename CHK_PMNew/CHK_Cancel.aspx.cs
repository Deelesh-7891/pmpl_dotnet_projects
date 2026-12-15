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
    DataSet ds = new DataSet();
    public static string tpId = "";
    string Folder = "../upload/";
    string filename1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if(Request.QueryString != null)
        {
            FillDetails();
        }
    }

    public void FillDetails()
    {
        ds = db.GetDataTest("select * from CHKMaster where CHKId = '" + Request.QueryString["CHKId"] +"'");
        txtChklistNo.Text = ds.Tables[0].Rows[0]["CHKListNo"].ToString(); 
        txtChassisNo.Text = ds.Tables[0].Rows[0]["ChassisNumber"].ToString(); 
        txtEngineNo.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString(); 
    }

    public void clearall()
    {
        //txtChasisNo.Text = "";
       
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //if (txtChasisNo.Text != "")
        //{
            //DataSet ds = db.GetData("select * from CHK_Vechile_Purchase where ChassisNumber = '" + txtChasisNo.Text + "'");
            //txtLocation.Text = ds.Tables[0].Rows[0]["Location_Code"].ToString();
            //txtVariantCode.Text = ds.Tables[0].Rows[0]["VariantCode"].ToString();
            //txtEngineNumber.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString();
            //txtKeyNumber.Text = ds.Tables[0].Rows[0]["KeyNumber"].ToString();
            //txtColorCode.Text = ds.Tables[0].Rows[0]["ColorCode"].ToString();
            //txtColorDescription.Text = ds.Tables[0].Rows[0]["ColorDescription"].ToString();
       // }
    }

    protected void btnTransfer_Click(object sender, EventArgs e)
    {
        //db.ExecuteData("update CHK_Vechile_Purchase set Location_Code = '" + DrpToLocation.SelectedItem.Text + "' where ChassisNumber = '" + txtChasisNo.Text + "'");
        //clearall();
        //lblMsgnew.Text = "Chasis Transfers Sucessfully";
    }


    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (txtPass.Text == "pm@9812$")
        {
            db.ExecuteData("update CHKMaster set chkstatus = 'Cancel' where CHKId = '" + Request.QueryString["CHKId"] + "'");
            db.ExecuteData("update CHK_Vechile_Purchase set isactive = 1 where ChassisNumber = '" + txtChassisNo.Text + "'");
            Response.Redirect("Reports/CheckList_Details.aspx");

        }
        else
            lblMsg.Text = "You are not Authorize to Cancel Checklist!";
    }
}