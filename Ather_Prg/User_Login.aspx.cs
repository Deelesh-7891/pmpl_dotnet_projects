using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Data;
//using RMG;

public partial class Inc_Login : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["logout"] != null)
        {
            FormsAuthentication.SignOut();
            Session["AdminId"] = "";
        }

    
        if (!Page.IsPostBack)
        {
            FillLocation();
        }
    }


    public void FillLocation()
    {
        DrpSalePoint.DataSource = db.GetData("select * from Location where DMS_Code != '' order by LocationName");
        DrpSalePoint.DataTextField = "LocationName";
        DrpSalePoint.DataValueField = "LocationId";
        DrpSalePoint.DataBind();
        DrpSalePoint.Items.Insert(0, "Select Location");
    }


    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        DataSet ds = db.GetData("select UserLogins.*,Location.* from UserLogins inner join Location on UserLogins.LocationId = Location.LocationId where UserId='" + txtUserName.Text.Trim() + "' and Pass='" + txtPassword.Text.Trim() + "' and Location.LocationId = " + DrpSalePoint.SelectedValue + "");
        //DataSet ds = db.GetData("select UserLogins.* from UserLogins where UserId='" + txtUserName.Text.Trim() + "' and Pass='" + txtPassword.Text.Trim() + "' and UserType = 'Insurance User'");
        if (ds.Tables[0].Rows.Count > 0)
        {
            Session["recid"] = ds.Tables[0].Rows[0]["RLoginId"].ToString();
            Session["LocationCode"] = ds.Tables[0].Rows[0]["DMS_Code"].ToString();
            Session["FYCode"] = "23";
            //Session["FYCode"] = DrpFYear.SelectedItem.Text;
            //lblsession.Text = Session["LocationCode"].ToString();

            Session["recname"] = ds.Tables[0].Rows[0]["UserName"].ToString();
            Session["UserId"] = ds.Tables[0].Rows[0]["UserId"].ToString();
            FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
          
            Response.Redirect("InsReceipts.aspx");

            //if (Convert.ToBoolean(ds.Tables[0].Rows[0]["IsActive"]))
            //    Response.Redirect("adminpanel/Branch_Interest_Report.aspx");
            //else
            //    Response.Redirect("adminpanel/Erp_Dashboard.aspx");
        }
        else
        {
            //Functions.MsgBox("Invalid LoginId and Password !");
        }
    }
}