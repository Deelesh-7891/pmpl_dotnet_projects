using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;


public partial class Admin_Masters_AdminPage : System.Web.UI.MasterPage
{
    MyProfile myProfile;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        if (myProfile == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        Control c1;
        headerMenu.Controls.Clear();
        if (myProfile.RoleID == Constants.roleAdmin)
        {
            c1 = Page.LoadControl("~/Admin/Masters/urAdmin.ascx");
            headerMenu.Controls.Add(c1);
        }
        else if (myProfile.RoleID == Constants.rolePurchase)
        {
            c1 = Page.LoadControl("~/Admin/urPurchase.ascx");
            headerMenu.Controls.Add(c1);
        }
        else if (myProfile.RoleID == Constants.roleEmployee)
        {
            c1 = Page.LoadControl("~/Admin/urEmployee.ascx");
            headerMenu.Controls.Add(c1);
        }
        else if (myProfile.RoleID == Constants.roleSvcEngineer)
        {
            c1 = Page.LoadControl("~/Admin/Masters/urEngineer.ascx");
            headerMenu.Controls.Add(c1);
        }
        //UserControl userControl = (UserControl)Page.LoadControl("~/Admin/UserControls/ucTicketMenu.ascx");
        //phTopLeft.Controls.Clear();
        //phTopLeft.Controls.Add(userControl);
        if (!Page.IsPostBack)
        {
            lbl_User.Text = "Welcome! " + myProfile.LoginName;
            //
        }
    }
    protected void lbtn_Logout_Click(object sender, EventArgs e)
    {
        if (Session["My_Profile"] != null)
        {
            Session["My_Profile"] = null;
            Response.Redirect("~/Login.aspx");
        }
    }
    //protected void lbtn_Go_Click(object sender, EventArgs e)
    //{
    //    if (txt_Keyword.Text.Trim() == string.Empty)
    //    {
    //        Response.Write("javascript:return alert('Please enter keyword to search');");
    //        return;
    //    }
    //    if (ddl_SearchIn.SelectedValue == "Requests")
    //    {

    //    }
    //    else if (ddl_SearchIn.SelectedValue == "Solutions")
    //    {
    //    }
    //    else if (ddl_SearchIn.SelectedValue == "Requester")
    //    {
    //    }
    //}
}
