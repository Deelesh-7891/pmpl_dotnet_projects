using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using RMG;
using System.Web.Security;

public partial class SignIn : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["logout"] != null)
        {
            FormsAuthentication.SignOut();
            Session["recid"] = "";
        }
        if(!Page.IsPostBack)
        { 
            FillFYear();
            FillLocation();
        }
    }

    public void FillFYear()
    {
        DrpFYear.DataSource = db.GetData("select * from CHK_FYear order by FYName");
        DrpFYear.DataTextField = "FYName";
        DrpFYear.DataValueField = "FYId";
        DrpFYear.DataBind();
        DrpFYear.Items.Insert(0, "Select F.Year");
        DrpFYear.SelectedIndex = 7;
    }

    public void FillLocation()
    {
        DrpSalePoint.DataSource = db.GetData("select * from Location where AppType = 'SALES' and  DMS_Code != '' order by LocationName");
        DrpSalePoint.DataTextField = "LocationName";
        DrpSalePoint.DataValueField = "LocationId";
        DrpSalePoint.DataBind();
        DrpSalePoint.Items.Insert(0, "Select Location");
    }

    protected void BtnLogin_Click(object sender, EventArgs e)
    {
        DataSet ds = db.GetData("select UserLogins.*,Location.* from UserLogins inner join Location on UserLogins.LocationId = Location.LocationId where UserId='" + txtUserName.Text.Trim() + "' and Pass='" + txtPassword.Text.Trim() + "' and Location.LocationId = " + DrpSalePoint.SelectedValue + "");
        if (ds.Tables[0].Rows.Count > 0)
        {
            Session["recid"] = ds.Tables[0].Rows[0]["RLoginId"].ToString();
            Session["LocationCode"] = ds.Tables[0].Rows[0]["DMS_Code"].ToString();
            Session["FYId"] = DrpFYear.SelectedValue;
            Session["FYCode"] = DrpFYear.SelectedItem.Text;
            lblsession.Text = Session["LocationCode"].ToString();

            Session["recname"] = ds.Tables[0].Rows[0]["UserName"].ToString();
            Session["UserId"] = ds.Tables[0].Rows[0]["UserId"].ToString();
            FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
            if (Session["UserId"].ToString() == "Admin")
            {
                Response.Redirect("adminpanel/Default.aspx");
            }
            else
                Response.Redirect("Check_List_Add.aspx");

            //if (Convert.ToBoolean(ds.Tables[0].Rows[0]["IsActive"]))
            //    Response.Redirect("adminpanel/Branch_Interest_Report.aspx");
            //else
            //    Response.Redirect("adminpanel/Erp_Dashboard.aspx");
        }
        else
        {
            Functions.MsgBox("Invalid LoginId and Password !");
        }
    }
}