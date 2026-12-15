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
        if(!IsPostBack)
        {
            FillLocation();

        }
    }

    public void FillLocation()
    {
        DrpToLocation.DataSource = db.GetDataTest("select * from Location order by LocationName");
        DrpToLocation.DataTextField = "DMS_Code";
        DrpToLocation.DataValueField = "LocationId";
        DrpToLocation.DataBind();
        DrpToLocation.Items.Insert(0, "Select Location");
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
        DrpToLocation.SelectedIndex = 0;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtChasisNo.Text != "")
        {
            DataSet ds = db.GetData("select * from CHK_Vechile_Purchase where ChassisNumber = '" + txtChasisNo.Text + "'");
            txtLocation.Text = ds.Tables[0].Rows[0]["Location_Code"].ToString();
            txtVariantCode.Text = ds.Tables[0].Rows[0]["VariantCode"].ToString();
            txtEngineNumber.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString();
            txtKeyNumber.Text = ds.Tables[0].Rows[0]["KeyNumber"].ToString();
            txtColorCode.Text = ds.Tables[0].Rows[0]["ColorCode"].ToString();
            txtColorDescription.Text = ds.Tables[0].Rows[0]["ColorDescription"].ToString();
        }
    }

    protected void btnTransfer_Click(object sender, EventArgs e)
    {
        db.ExecuteData("update CHK_Vechile_Purchase set Location_Code = '" + DrpToLocation.SelectedItem.Text + "' where ChassisNumber = '" + txtChasisNo.Text + "'");
        clearall();
        lblMsgnew.Text = "Chasis Transfers Sucessfully";
    }

}