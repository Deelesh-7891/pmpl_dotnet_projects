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
using RMG;

public partial class SignIn : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Request.QueryString["logout"] != null)
        //{
        //    FormsAuthentication.SignOut();
        //    Session["AdminId"] = "";
        //}

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["logout"] != null)
            {
                FormsAuthentication.SignOut();
                Session["AdminId"] = "";
            }
            txt_Login.Focus();
        }
    }

    //protected void BtnSubmit_Click(object sender, EventArgs e)
    //{
    //    DataSet DsCheck = db.GetData("select * from Admin where Username='" + txtUserName.Text.ToString().Replace("'", "") + "' and Password='" + txtPassword.Text.ToString().Replace("'", "") + "'");
    //    if (DsCheck.Tables[0].Rows.Count > 0)
    //    {
    //        if (DsCheck.Tables[0].Rows[0]["seckey"].ToString() == "@123@")
    //        {
    //            Session["AdminId"] = DsCheck.Tables[0].Rows[0]["Username"].ToString();
    //            FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
    //        }
    //    }
    //    else
    //    {
    //        Functions.MsgBox("Invalid LoginId and Password !");
    //    }
    //}


    protected void btn_login_Click(object sender, EventArgs e)
    {
        if (txt_Login.Text.Trim() == string.Empty)
        {
            lbl_Msg.Text = "Login Name can not be left blank";
            return;
        }
        Hashtable ht = new Hashtable();
        ht.Add("uid", txt_Login.Text);
        ht.Add("pswd", txt_Password.Text);
        MyProfile myProfile = new MyProfile();
        Session["AdminId"] = txt_Login.Text;
        myProfile = MyProfileComponent.AuthenticateUser(ht);
        if (myProfile != null)
        {
            if (myProfile.Status == 1)
            {
                Session["My_Profile"] = myProfile;
                DataSet ds = new DataSet();
                ds = UserDB.GetFlag_PWD(myProfile.UserID);
                if (myProfile.RoleID.Equals(Constants.roleAdmin))
                {
                    if (ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "False" || ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "")
                    {
                        Response.Redirect("~/Admin/ChangePswd.aspx");
                    }
                    else
                    {
                        FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
                        Response.Redirect("~/AdminPanel/Default.aspx");
                    }
                }
                else if (myProfile.RoleID.Equals(Constants.rolePurchase))
                {
                    if (ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "False" || ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "")
                    {
                        Response.Redirect("~/Admin/ChangePswd.aspx");
                    }
                    else
                    {
                        FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
                        Response.Redirect("~/AdminPanel/Default.aspx");
                    }
                }
                else if (myProfile.RoleID.Equals(Constants.roleManager))
                {
                    if (ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "False" || ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "")
                    {
                        Response.Redirect("~/Admin/ChangePswd.aspx");
                    }
                    else
                    {
                        FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
                        Response.Redirect("~/AdminPanel/Default.aspx");
                    }
                }
                else if (myProfile.RoleID.Equals(Constants.roleSvcEngineer))
                {
                    if (ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "False" || ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "")
                    {
                        Response.Redirect("~/Admin/ChangePswd.aspx");
                    }
                    else
                    {
                        FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
                        Response.Redirect("~/AdminPanel/Default.aspx");
                    }
                }
                else if (myProfile.RoleID.Equals(Constants.roleEmployee))
                {
                    if (ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "False" || ds.Tables[0].Rows[0]["Flag_pwd"].ToString() == "")
                    {
                        Response.Redirect("~/Admin/ChangePswd.aspx");
                    }
                    else
                    {
                        FormsAuthentication.RedirectFromLoginPage("adminpanel", true);
                        Response.Redirect("~/AdminPanel/Default.aspx");
                    }
                }
            }
            else if (myProfile.Status == 2)
            {
                lbl_Msg.Text = "Incorrect Login Name!";
            }
            else if (myProfile.Status == 3)
            {
                lbl_Msg.Text = "Incorrect Password!";
            }
            else if (myProfile.Status == 4)
            {
                lbl_Msg.Text = "Incorrect Login Name and/or Password!";
            }
            else
            {
                lbl_Msg.Text = "Authentication Error!";
            }
        }
    }
}
