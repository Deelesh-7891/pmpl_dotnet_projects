using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class Admin_ChangeLogo : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            //
        }
    }
}
