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
//using RMG;

public partial class SignIn : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["logout"] != null)
        {
            FormsAuthentication.SignOut();
            Session["AdminId"] = "";
        }
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        DataSet DsCheck = db.GetData("select * from Admin where Username='" + txtUserName.Text.ToString().Replace("'", "") + "' and Password='" + txtPassword.Text.ToString().Replace("'", "") + "'");
        if (DsCheck.Tables[0].Rows.Count > 0)
        {
            if (DsCheck.Tables[0].Rows[0]["seckey"].ToString() == "@123@")
            {
                Session["AdminId"] = DsCheck.Tables[0].Rows[0]["Username"].ToString();
                FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
            }
        }
        else
        {
            //Functions.MsgBox("Invalid LoginId and Password !");
        }
    }
}
