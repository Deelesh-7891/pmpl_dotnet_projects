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
using System.Collections.Generic;

public partial class Admin_ChangePswd : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.rolePurchase && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {

            this.SetUserAuthentication();
            string query = "select UserID as id, fullName + ' ( '+empcode +' )' as Name  from VW_UserDetails";
            clsDropDownList.FillDDL(ddl_User,query);// Constants.tblUser, "UserId", "LoginName");
            Utility.SetDDLValue(ddl_User, myProfile.UserID.ToString());
            ddl_User.Enabled = false;
            this.txt_CurrentPswd.Focus();
            if (myProfile.RoleID == "ADM")
            {
                currentpwd.Visible = false;
                ddl_User.Enabled = true;
            }
        }
    }

    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnUtility, Constants.MiChangePassword);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_ChangePswd.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_ChangePswd.Visible = true;
            }
            else
            {
                Response.Write("This page is not allowed to view.");
                Response.End();
            }
        }
        else
        {
            Response.Write("This page is not allowed to view.");
            Response.End();
        }
    }

    protected void Page_PreInit(object sender, EventArgs e)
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
            this.MasterPageFile = "~/MasterPage.master";
        }
    }

    #region Methods Definition
    /// <summary>
    /// To change password
    /// </summary>
    /// <param name="userId"></param>
    private void changeMyPassword(string roleid)
    {
        User objUser = new User();
        objUser.UserId = Convert.ToInt32(ddl_User.SelectedValue);//myProfile.UserID;
        objUser.Flag_pwd = true;
        if (roleid == Constants.roleAdmin)
        {
            objUser.CurrentPswd = SimpleHash.encryptPassword(txt_NewPswd.Text.Trim());
        }
        else
        {
            objUser.CurrentPswd = SimpleHash.encryptPassword(txt_CurrentPswd.Text.Trim());
        }
        objUser.NewPswd = SimpleHash.encryptPassword(txt_NewPswd.Text.Trim());
        objUser.TransBy = myProfile.UserID;
        UserComponent objUserBll = new UserComponent();
        int result = 0;
        if (roleid == Constants.roleAdmin)
        {
             result = objUserBll.ChangeUserPswdadmin(objUser);
        }
        else
        {
             result = objUserBll.ChangeUserPswd(objUser);
        }
        if (result == 1)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Password has been changed successfully.";
            Session["result"] = "1";           
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Current password is incorrect!";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Password not changed!";
        }
    }
    #endregion

    protected void lbtn_ChangePswd_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (myProfile != null)
        {
            // Change my password
            this.changeMyPassword(myProfile.RoleID);
        }
    }
}
