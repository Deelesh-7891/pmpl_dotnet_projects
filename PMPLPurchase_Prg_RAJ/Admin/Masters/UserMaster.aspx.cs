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
using System.Drawing;

public partial class Admin_Masters_UserMaster : System.Web.UI.Page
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
        if (!Page.IsPostBack)
        {
            WaterMark();
            this.SetUserAuthentication();
            lbtn_DeleteUser.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            fldSetSearch.Visible = false;
            ViewState["SortField"] = "LoginName";
            ViewState["SortDir"] = "ASC";
            clsDropDownList.FillDDL(ddl_Role, Constants.tblRoleMaster, "RoleId", "RoleName");
            clsDropDownList.FillDDL(ddl_Desig, Constants.tblDesignation, "DesigId", "DesigName");
            clsDropDownList.FillDDL(ddl_Dept, Constants.tblDepartment, "DeptId", "DeptName");
            clsDropDownList.FillDDL(ddl_Loc, Constants.tblLocation, "LocID", "LocName");
            this.bindGridView();
            ddl_Role.Attributes.Add("onchange", "javascript:ChangeValue(this,'" + txt_Pswd.ClientID + "' , '" + txt_ConfirmPswd.ClientID + "');");
                  
        }
    }
    #region Methods Definition
    //private void fill_DDL()
    //{
    //    List<UserRole> roleList = new List<UserRole>();
    //    UserRoleComponent objRole = new UserRoleComponent();
    //    roleList = objRole.GetRoleList();
    //    ddl_Role.DataSource = roleList; 
    //    ddl_Role.DataTextField = "URoleName";
    //    ddl_Role.DataValueField = "URoleId";
    //    ddl_Role.DataBind();
    //    Utility.SetDDLValue(ddl_Role, "0");
    //}
    private void WaterMark()
    {
        txt_EmpName.Text = "FIRST NAME";
        txt_Emp_MName.Text = "MIDDLE NAME";
        txt_Emp_LName.Text = "LAST NAME";

        txt_EmpName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_EmpName.Attributes.Add("onblur", "WatermarkBlur(this, 'F');");
        txt_Emp_MName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_Emp_MName.Attributes.Add("onblur", "WatermarkBlur(this,'M');");
        txt_Emp_LName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_Emp_LName.Attributes.Add("onblur", "WatermarkBlur(this,'L');");

    }
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiUser);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                //lbtn_NewUser.Visible = false;
                //lbtn_DeleteUser.Visible = false;
                btnfalse.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                //lbtn_NewUser.Visible = true;
                //lbtn_DeleteUser.Visible = true;
                btnfalse.Visible = true;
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
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<User> userList = new List<User>();
        UserComponent objUser = new UserComponent();
        userList = objUser.GetUserData();
        userList.Sort(new UserComparer(sortExpression));
        gv_User.DataSource = userList;
        gv_User.DataBind();
        if (gv_User.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_User.Visible = false;
        }
        else
        {
            gv_User.Visible = true;
            //lbl_Msg.Text = string.Empty;
        }
    }
    private void bindGridView(string ccode, string cname)
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<User> userlist = new List<User>();
        UserComponent objuser = new UserComponent();
        userlist = objuser.GetUserData(ccode, cname);
        userlist.Sort(new UserComparer(sortExpression));
        gv_User.DataSource = userlist;
        gv_User.DataBind();
        if (gv_User.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_User.Visible = false;
        }
        else
        {
            gv_User.Visible = true;
        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add User";
        txt_UserName.Text = string.Empty;
        txt_Pswd.Text = string.Empty;
        txt_ConfirmPswd.Text = string.Empty;
        Utility.SetDDLValue(ddl_Role, "0");
        txt_EmpCode.Text = string.Empty;
        txt_EmpName.Text = string.Empty;
        txt_Emp_MName.Text = string.Empty;
        txt_Emp_LName.Text = string.Empty;
        Utility.SetDDLValue(ddl_Desig, "0");
        Utility.SetDDLValue(ddl_Dept, "0");
        txt_Contact.Text = string.Empty;
        Utility.SetDDLValue(ddl_Loc, "0");
        txt_Extn.Text = string.Empty;
        txt_Mobile.Text = string.Empty;
        txt_Other.Text = string.Empty;
        txt_Email.Text = string.Empty;
        //Utility.SetDDLValue(ddl_ViewRequest, "UserID");
        lbl_Msg.Text = string.Empty;
        if (ViewState["UserId"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["UserId"] = null;
        }
    }
    private void DisableControls(bool bVal)
    {
        txt_Pswd.ReadOnly = !bVal;
        txt_ConfirmPswd.ReadOnly = !bVal;
        rfv_Pswd.Enabled = bVal;
        rfv_ConfirmPswd.Enabled = bVal;
        lbtn_Add.Enabled = bVal;
        lbtn_Update.Enabled = !bVal;
    }
    private void addupdateUser(int userId)
    {
        User objUser = new User();
        objUser.UserId = userId;
        objUser.LoginName = txt_UserName.Text.Trim().ToUpper();
        if (userId == 0)
            objUser.CurrentPswd = SimpleHash.encryptPassword(txt_Pswd.Text.Trim());
        else
            objUser.CurrentPswd = string.Empty;
        objUser.RoleId = ddl_Role.SelectedValue;
        objUser.EmpCode = txt_EmpCode.Text.Trim().ToUpper();
        //objUser.EmpName = txt_EmpName.Text.Trim();

        if (txt_EmpName.Text != "FIRST NAME")
            objUser.EmpName = txt_EmpName.Text.Trim().ToUpper();
        else
            objUser.EmpName = string.Empty;

        if (txt_Emp_MName.Text != "MIDDLE NAME")
            objUser.Person1MN = txt_Emp_MName.Text.Trim().ToUpper();
        else
            objUser.Person1MN = string.Empty;

        if (txt_Emp_LName.Text != "LAST NAME")
            objUser.Person1LN = txt_Emp_LName.Text.Trim().ToUpper();
        else
            objUser.Person1LN = string.Empty;

        objUser.DesigId = Convert.ToInt32(ddl_Desig.SelectedValue);
        objUser.DeptId = Convert.ToInt32(ddl_Dept.SelectedValue);
        objUser.LocID = Convert.ToInt32(ddl_Loc.SelectedValue);
        objUser.ContactNo = txt_Contact.Text.Trim();
        objUser.Extn = txt_Extn.Text.Trim();
        objUser.Mobile = txt_Mobile.Text.Trim();
        objUser.OtherNo = txt_Other.Text.Trim();
        objUser.EmailId = txt_Email.Text.Trim();
        objUser.ViewRequest = ddl_ViewRequest.SelectedValue;
        objUser.TransBy = myProfile.UserID;
        UserComponent objUserBll = new UserComponent();
        int result = objUserBll.AddUpdateUser(objUser);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (userId == 0)
            {
                lbl_Msg.Text = string.Empty;//"User added successfully.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('User added successfully.');", true);
                //return;
            }
            else
            {
                lbl_Msg.Text = string.Empty;//"User updated successfully.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('User updated successfully.');", true);
                //return;
            }
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "User Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "User not added/updated!";
        }
    }
    #endregion
    //protected void gv_User_RowCreated(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        e.Row.Cells[19].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
    //        //e.Row.Cells[20].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
    //    }
    //    if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
    //    {
    //        e.Row.Cells[1].Visible = false;
    //        e.Row.Cells[3].Visible = false;
    //        e.Row.Cells[4].Visible = false;
    //        e.Row.Cells[8].Visible = false;
    //        e.Row.Cells[10].Visible = false;
    //        e.Row.Cells[17].Visible = false;
    //        e.Row.Cells[20].Visible = false;
    //        e.Row.Cells[21].Visible = false;
    //        e.Row.Cells[22].Visible = false;
    //        e.Row.Cells[23].Visible = false;
    //        e.Row.Cells[24].Visible = false;
    //    }
    //}
    //protected void gv_User_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    //if (e.Row.RowType == DataControlRowType.DataRow)
    //    //{
    //    //    e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
    //    //    if (e.Row.Cells[17].Text == "0")
    //    //    {
    //    //        e.Row.Cells[18].Enabled = false;
    //    //        e.Row.Cells[19].Visible = false;
    //    //        e.Row.Cells[20].Visible = true;
    //    //        e.Row.ForeColor = System.Drawing.Color.Gray;
    //    //    }
    //    //    else
    //    //    {
    //    //        e.Row.Cells[18].Enabled = true;
    //    //        e.Row.Cells[19].Visible = true;
    //    //        e.Row.Cells[20].Visible = false;
    //    //    }
    //    //}
    //    if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
    //    {
    //        if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
    //        {
    //            e.Row.Cells[18].Visible = false;
    //            e.Row.Cells[19].Visible = false;
    //            e.Row.Cells[20].Visible = false;
    //        }
    //    }
    //    if ((e.Row.RowType == DataControlRowType.Header))
    //    {
    //        //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
    //        CheckBox chk = (CheckBox)e.Row.FindControl("chk");
    //        if (chk != null)
    //            chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
    //    }
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        ViewState["Data1"] = e.Row.Cells[1].Text;
    //        ViewState["Data2"] = e.Row.Cells[2].Text;
    //        ViewState["Data3"] = e.Row.Cells[3].Text;
    //        ViewState["Data4"] = e.Row.Cells[4].Text;
    //        ViewState["Data5"] = e.Row.Cells[5].Text;
    //        ViewState["Data6"] = e.Row.Cells[6].Text;
    //        ViewState["Data7"] = e.Row.Cells[7].Text;
    //        ViewState["Data8"] = e.Row.Cells[8].Text;
    //        ViewState["Data9"] = e.Row.Cells[9].Text;
    //        ViewState["Data10"] = e.Row.Cells[10].Text;
    //        ViewState["Data11"] = e.Row.Cells[11].Text;
    //        ViewState["Data12"] = e.Row.Cells[12].Text;
    //        ViewState["Data13"] = e.Row.Cells[13].Text;
    //        ViewState["Data14"] = e.Row.Cells[14].Text;
    //        ViewState["Data15"] = e.Row.Cells[15].Text;
    //        ViewState["Data16"] = e.Row.Cells[16].Text;
    //        ViewState["Data17"] = e.Row.Cells[16].Text;

    //        if (e.Row.Cells[1].Text.Length >= 10)
    //        {
    //            e.Row.Cells[1].Text = e.Row.Cells[1].Text.Substring(0);
    //            e.Row.Cells[1].ToolTip = ViewState["Data1"].ToString();
    //        }
    //        if (e.Row.Cells[2].Text.Length >= 10)
    //        {
    //            e.Row.Cells[2].Text = e.Row.Cells[2].Text.Substring(0);
    //            e.Row.Cells[2].ToolTip = ViewState["Data2"].ToString();
    //        }
    //        if (e.Row.Cells[3].Text.Length >= 10)
    //        {
    //            e.Row.Cells[3].Text = e.Row.Cells[3].Text.Substring(0);
    //            e.Row.Cells[3].ToolTip = ViewState["Data3"].ToString();
    //        }
    //        if (e.Row.Cells[4].Text.Length >= 10)
    //        {
    //            e.Row.Cells[4].Text = e.Row.Cells[4].Text.Substring(0);
    //            e.Row.Cells[4].ToolTip = ViewState["Data4"].ToString();
    //        }
    //        if (e.Row.Cells[5].Text.Length >= 10)
    //        {
    //            e.Row.Cells[5].Text = e.Row.Cells[5].Text.Substring(0);
    //            e.Row.Cells[5].ToolTip = ViewState["Data5"].ToString();
    //        }
    //        if (e.Row.Cells[6].Text.Length >= 10)
    //        {
    //            e.Row.Cells[6].Text = e.Row.Cells[6].Text.Substring(0);
    //            e.Row.Cells[6].ToolTip = ViewState["Data6"].ToString();
    //        }
    //        if (e.Row.Cells[7].Text.Length >= 10)
    //        {
    //            e.Row.Cells[7].Text = e.Row.Cells[7].Text.Substring(0);
    //            e.Row.Cells[7].ToolTip = ViewState["Data7"].ToString();
    //        }
    //        if (e.Row.Cells[8].Text.Length >= 10)
    //        {
    //            e.Row.Cells[8].Text = e.Row.Cells[8].Text.Substring(0);
    //            e.Row.Cells[8].ToolTip = ViewState["Data8"].ToString();
    //        }
    //        if (e.Row.Cells[9].Text.Length >= 10)
    //        {
    //            e.Row.Cells[9].Text = e.Row.Cells[9].Text.Substring(0);
    //            e.Row.Cells[9].ToolTip = ViewState["Data9"].ToString();
    //        }
    //        if (e.Row.Cells[10].Text.Length >= 10)
    //        {
    //            e.Row.Cells[10].Text = e.Row.Cells[10].Text.Substring(0);
    //            e.Row.Cells[10].ToolTip = ViewState["Data10"].ToString();
    //        }
    //        if (e.Row.Cells[11].Text.Length >= 10)
    //        {
    //            e.Row.Cells[11].Text = e.Row.Cells[11].Text.Substring(0);
    //            e.Row.Cells[11].ToolTip = ViewState["Data11"].ToString();
    //        }
    //        if (e.Row.Cells[12].Text.Length >= 10)
    //        {
    //            e.Row.Cells[12].Text = e.Row.Cells[12].Text.Substring(0);
    //            e.Row.Cells[12].ToolTip = ViewState["Data12"].ToString();
    //        }
    //        if (e.Row.Cells[13].Text.Length >= 10)
    //        {
    //            e.Row.Cells[13].Text = e.Row.Cells[13].Text.Substring(0);
    //            e.Row.Cells[13].ToolTip = ViewState["Data13"].ToString();
    //        }
    //        if (e.Row.Cells[14].Text.Length >= 10)
    //        {
    //            e.Row.Cells[14].Text = e.Row.Cells[14].Text.Substring(0);
    //            e.Row.Cells[14].ToolTip = ViewState["Data14"].ToString();
    //        }
    //        if (e.Row.Cells[15].Text.Length >= 10)
    //        {
    //            e.Row.Cells[15].Text = e.Row.Cells[15].Text.Substring(0);
    //            e.Row.Cells[15].ToolTip = ViewState["Data15"].ToString();
    //        }
    //        if (e.Row.Cells[16].Text.Length >= 10)
    //        {
    //            e.Row.Cells[16].Text = e.Row.Cells[16].Text.Substring(0);
    //            e.Row.Cells[16].ToolTip = ViewState["Data16"].ToString();
    //        }
    //        if (e.Row.Cells[17].Text.Length >= 10)
    //        {
    //            e.Row.Cells[17].Text = e.Row.Cells[17].Text.Substring(0);
    //            e.Row.Cells[17].ToolTip = ViewState["Data17"].ToString();
    //        }

    //    }
    //}
    protected void gv_User_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (e.SortExpression == ViewState["SortField"].ToString())
        {
            switch (ViewState["SortDir"].ToString())
            {
                case "ASC":
                    ViewState["SortDir"] = "DESC";
                    break;
                case "DESC":
                    ViewState["SortDir"] = "ASC";
                    break;
            }
        }
        else
        {
            ViewState["SortField"] = e.SortExpression;
            ViewState["SortDir"] = "ASC";
        }
        this.bindGridView();
    }
    protected void lbtn_NewUser_Click(object sender, EventArgs e)
    {
        //this.fill_DDL();
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        fldSetSearch.Visible = false;
        this.clearData();
        WaterMark();
        this.DisableControls(true);
    }
    //protected void gv_User_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    lbl_Msg.Text = string.Empty;
    //    fldSetAddUpdate.Visible = true;
    //    ltl_Head.Text = "Edit User";
    //    this.DisableControls(false);
    //    ViewState["UserId"] = gv_User.SelectedRow.Cells[1].Text;
    //    txt_UserName.Text = gv_User.SelectedRow.Cells[2].Text;
    //    txt_Pswd.Text = SimpleHash.decryptPassword(gv_User.SelectedRow.Cells[3].Text.Replace("&nbsp;", ""));
    //    txt_ConfirmPswd.Text = SimpleHash.decryptPassword(gv_User.SelectedRow.Cells[3].Text.Replace("&nbsp;", ""));
    //    Utility.SetDDLValue(ddl_Role, gv_User.SelectedRow.Cells[4].Text);
    //    txt_EmpCode.Text = gv_User.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
    //    txt_EmpName.Text = gv_User.SelectedRow.Cells[7].Text.Replace("&nbsp;", " ");
    //    Utility.SetDDLValue(ddl_Desig, gv_User.SelectedRow.Cells[8].Text);
    //    Utility.SetDDLValue(ddl_Dept, gv_User.SelectedRow.Cells[10].Text);
    //    txt_Mobile.Text = gv_User.SelectedRow.Cells[12].Text.Replace("&nbsp;", "");
    //    txt_Contact.Text = gv_User.SelectedRow.Cells[13].Text.Replace("&nbsp;", "");
    //    txt_Extn.Text = gv_User.SelectedRow.Cells[14].Text.Replace("&nbsp;", "");
    //    txt_Email.Text = gv_User.SelectedRow.Cells[15].Text.Replace("&nbsp;", "");
    //    txt_Other.Text = gv_User.SelectedRow.Cells[16].Text.Replace("&nbsp;", "");
    //    //Utility.SetDDLValue(ddl_ViewRequest, gv_User.SelectedRow.Cells[21].Text);
    //    Utility.SetDDLValue(ddl_Loc, gv_User.SelectedRow.Cells[22].Text);

    //    txt_Emp_MName.Text = gv_User.SelectedRow.Cells[23].Text.Replace("&nbsp;", "");
    //    txt_Emp_LName.Text = gv_User.SelectedRow.Cells[24].Text.Replace("&nbsp;", "");
    //}
    //protected void gv_User_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //    this.clearData();
    //    fldSetAddUpdate.Visible = false;
    //    //
    //    int userId = Convert.ToInt32(gv_User.DataKeys[e.RowIndex].Value);
    //    //string status = gv_User.Rows[e.RowIndex].Cells[17].Text;
    //    //if (status == "0")
    //    //    status = "1";
    //    //else if (status == "1")
    //    //    status = "0";
    //    ////
    //    //Hashtable ht = new Hashtable();
    //    //ht.Add("uid", userId);
    //    //ht.Add("status", status);
    //    //ht.Add("transby", myProfile.UserID);
    //    //int result = UserComponent.SetUserStatus(ht);
    //    //if (result == 1)
    //    //{
    //    //    this.bindGridView();
    //    //    lbl_Msg.ForeColor = Color.Green;
    //    //    if (status == "1")
    //    //        lbl_Msg.Text = "User Activated Successfully.";
    //    //    else if (status == "0")
    //    //        lbl_Msg.Text = "User Deactivated Successfully.";
    //    //}
    //    //else
    //    //{
    //    //    lbl_Msg.ForeColor = Color.Red;
    //    //    lbl_Msg.Text = "User not activated/deactivated";
    //    //}

    //    int result = UserDB.DeleteUser(userId);
    //    if (result == 1)
    //    {
    //        this.bindGridView();
    //        lbl_Msg.ForeColor = System.Drawing.Color.Green;
    //        lbl_Msg.Text = "User Deleted Successfully.";
    //    }
    //    else if (result == 2)
    //    {
    //        lbl_Msg.ForeColor = System.Drawing.Color.Red;
    //        lbl_Msg.Text = "User already in use. User can not Deleted.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = System.Drawing.Color.Red;
    //        lbl_Msg.Text = "User not Deleted";
    //    }
    //}
    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        if (txt_EmpName.Text == "FIRST NAME")
        {
            txt_EmpName.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Employee First Name cannot be Empty !');", true);
            return;
        }
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new user
        this.addupdateUser(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        if (txt_EmpName.Text == "FIRST NAME")
        {
            txt_EmpName.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Employee First Name cannot be Empty !');", true);
            return;
        }
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["UserId"] != null)
        {
            // Update User
            int userId = Convert.ToInt32(ViewState["UserId"].ToString());
            this.addupdateUser(userId);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        this.DisableControls(true);
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeleteUser_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_User.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove User
            int j = 0;
            User[] objUser = new User[arrSelectedValues.Count];

            for (int r = 0; r < gv_User.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_User.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objUser[j] = new User();
                    objUser[j].UserId = Convert.ToInt32(gv_User.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = UserDB.RemoveUser(objUser);
                if (ht != null)
                {
                    int count_delete = Convert.ToInt32(ht["count_delete"].ToString());
                    int count_Inuse = Convert.ToInt32(ht["count_Inuse"].ToString());
                    if (count_delete == 0 && count_Inuse == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Records Not Deleted !');", true);
                        return;
                    }
                    else
                    {
                        string msg = string.Empty;
                        if (count_delete >= 0)
                        {
                            msg = count_delete + " Records Deleted";
                        }
                        if (count_Inuse >= 0)
                        {
                            msg += " and " + count_Inuse + " Records are in Use";
                        }
                        string alertmsg = "alert('" + msg + "');";
                        lbl_Msg.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);

                        bindGridView();
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void gv_User_RowCreated1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[19].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[20].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[18].Visible = false;
            e.Row.Cells[19].Visible = false;
            e.Row.Cells[17].Visible = false;
            e.Row.Cells[20].Visible = false;
            e.Row.Cells[21].Visible = false;
            e.Row.Cells[22].Visible = false;
            e.Row.Cells[23].Visible = false;
            e.Row.Cells[24].Visible = false;
            e.Row.Cells[25].Visible = false;
        }
    }
    protected void gv_User_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    if (e.Row.Cells[17].Text == "0")
        //    {
        //        e.Row.Cells[18].Enabled = false;
        //        e.Row.Cells[19].Visible = false;
        //        e.Row.Cells[20].Visible = true;
        //        e.Row.ForeColor = System.Drawing.Color.Gray;
        //    }
        //    else
        //    {
        //        e.Row.Cells[18].Enabled = true;
        //        e.Row.Cells[19].Visible = true;
        //        e.Row.Cells[20].Visible = false;
        //    }
        //}
        //if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        //{
        //    if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
        //    {
        //        e.Row.Cells[18].Visible = false;
        //        e.Row.Cells[19].Visible = false;
        //        e.Row.Cells[20].Visible = false;
        //    }
        //}
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton hlnk_ucode = (LinkButton)e.Row.Cells[2].FindControl("lnk_LoginName");
            if (hlnk_ucode != null)
            {
                if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
                {
                    //lbtn_NewUser.Visible = false;
                    //lbtn_DeleteUser.Visible = false;
                    hlnk_ucode.Enabled = false;
                }
                else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
                {
                    //lbtn_NewUser.Visible = true;
                    //lbtn_DeleteUser.Visible = true;
                    hlnk_ucode.Enabled = true;
                }
            }

            ViewState["Data1"] = e.Row.Cells[1].Text;
            ViewState["Data2"] = e.Row.Cells[2].Text;
            //ViewState["Data3"] = e.Row.Cells[3].Text;
            ViewState["Data4"] = e.Row.Cells[4].Text;
            ViewState["Data5"] = e.Row.Cells[5].Text;
            ViewState["Data6"] = e.Row.Cells[6].Text;
            ViewState["Data7"] = e.Row.Cells[7].Text;
            ViewState["Data8"] = e.Row.Cells[8].Text;
            ViewState["Data9"] = e.Row.Cells[9].Text;
            ViewState["Data10"] = e.Row.Cells[10].Text;
            ViewState["Data11"] = e.Row.Cells[11].Text;
            ViewState["Data12"] = e.Row.Cells[12].Text;
            ViewState["Data13"] = e.Row.Cells[13].Text;
            ViewState["Data14"] = e.Row.Cells[14].Text;
            ViewState["Data15"] = e.Row.Cells[15].Text;
            ViewState["Data16"] = e.Row.Cells[16].Text;

            if (e.Row.Cells[1].Text.Length >= 10)
            {
                e.Row.Cells[1].Text = e.Row.Cells[1].Text.Substring(0);
                e.Row.Cells[1].ToolTip = ViewState["Data1"].ToString();
            }
            if (e.Row.Cells[2].Text.Length >= 10)
            {
                e.Row.Cells[2].Text = e.Row.Cells[2].Text.Substring(0);
                e.Row.Cells[2].ToolTip = ViewState["Data2"].ToString();
            }
            //if (e.Row.Cells[3].Text.Length >= 10)
            //{
            //    e.Row.Cells[3].Text = e.Row.Cells[3].Text.Substring(0);
            //    e.Row.Cells[3].ToolTip = ViewState["Data3"].ToString();
            //}
            if (e.Row.Cells[4].Text.Length >= 10)
            {
                e.Row.Cells[4].Text = e.Row.Cells[4].Text.Substring(0);
                e.Row.Cells[4].ToolTip = ViewState["Data4"].ToString();
            }
            if (e.Row.Cells[5].Text.Length >= 10)
            {
                e.Row.Cells[5].Text = e.Row.Cells[5].Text.Substring(0);
                e.Row.Cells[5].ToolTip = ViewState["Data5"].ToString();
            }
            if (e.Row.Cells[6].Text.Length >= 10)
            {
                e.Row.Cells[6].Text = e.Row.Cells[6].Text.Substring(0);
                e.Row.Cells[6].ToolTip = ViewState["Data6"].ToString();
            }
            if (e.Row.Cells[7].Text.Length >= 10)
            {
                e.Row.Cells[7].Text = e.Row.Cells[7].Text.Substring(0);
                e.Row.Cells[7].ToolTip = ViewState["Data7"].ToString();
            }
            if (e.Row.Cells[8].Text.Length >= 10)
            {
                e.Row.Cells[8].Text = e.Row.Cells[8].Text.Substring(0);
                e.Row.Cells[8].ToolTip = ViewState["Data8"].ToString();
            }
            if (e.Row.Cells[9].Text.Length >= 10)
            {
                e.Row.Cells[9].Text = e.Row.Cells[9].Text.Substring(0);
                e.Row.Cells[9].ToolTip = ViewState["Data9"].ToString();
            }
            if (e.Row.Cells[10].Text.Length >= 10)
            {
                e.Row.Cells[10].Text = e.Row.Cells[10].Text.Substring(0);
                e.Row.Cells[10].ToolTip = ViewState["Data10"].ToString();
            }
            if (e.Row.Cells[11].Text.Length >= 10)
            {
                e.Row.Cells[11].Text = e.Row.Cells[11].Text.Substring(0);
                e.Row.Cells[11].ToolTip = ViewState["Data11"].ToString();
            }
            if (e.Row.Cells[12].Text.Length >= 10)
            {
                e.Row.Cells[12].Text = e.Row.Cells[12].Text.Substring(0);
                e.Row.Cells[12].ToolTip = ViewState["Data12"].ToString();
            }
            if (e.Row.Cells[13].Text.Length >= 10)
            {
                e.Row.Cells[13].Text = e.Row.Cells[13].Text.Substring(0);
                e.Row.Cells[13].ToolTip = ViewState["Data13"].ToString();
            }
            if (e.Row.Cells[14].Text.Length >= 10)
            {
                e.Row.Cells[14].Text = e.Row.Cells[14].Text.Substring(0);
                e.Row.Cells[14].ToolTip = ViewState["Data14"].ToString();
            }
            if (e.Row.Cells[15].Text.Length >= 10)
            {
                e.Row.Cells[15].Text = e.Row.Cells[15].Text.Substring(0);
                e.Row.Cells[15].ToolTip = ViewState["Data15"].ToString();
            }
            if (e.Row.Cells[16].Text.Length >= 10)
            {
                e.Row.Cells[16].Text = e.Row.Cells[16].Text.Substring(0);
                e.Row.Cells[16].ToolTip = ViewState["Data16"].ToString();
            }
            //if (e.Row.Cells[17].Text.Length >= 10)
            //{
            //    e.Row.Cells[17].Text = e.Row.Cells[17].Text.Substring(0);
            //    e.Row.Cells[17].ToolTip = ViewState["Data17"].ToString();
            //}

           
        }
    }
    protected void gv_User_RowDeleting1(object sender, GridViewDeleteEventArgs e)
    {

        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int userId = Convert.ToInt32(gv_User.DataKeys[e.RowIndex].Value);
        //string status = gv_User.Rows[e.RowIndex].Cells[17].Text;
        //if (status == "0")
        //    status = "1";
        //else if (status == "1")
        //    status = "0";
        ////
        //Hashtable ht = new Hashtable();
        //ht.Add("uid", userId);
        //ht.Add("status", status);
        //ht.Add("transby", myProfile.UserID);
        //int result = UserComponent.SetUserStatus(ht);
        //if (result == 1)
        //{
        //    this.bindGridView();
        //    lbl_Msg.ForeColor = Color.Green;
        //    if (status == "1")
        //        lbl_Msg.Text = "User Activated Successfully.";
        //    else if (status == "0")
        //        lbl_Msg.Text = "User Deactivated Successfully.";
        //}
        //else
        //{
        //    lbl_Msg.ForeColor = Color.Red;
        //    lbl_Msg.Text = "User not activated/deactivated";
        //}

        int result = UserDB.DeleteUser(userId);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "User Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "User already in use. User can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "User not Deleted";
        }
    }
    protected void gv_User_SelectedIndexChanged1(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        fldSetSearch.Visible = false;
        ltl_Head.Text = "Edit User";
        this.DisableControls(false);
        ViewState["UserId"] = gv_User.SelectedRow.Cells[1].Text;
        txt_UserName.Text = gv_User.SelectedRow.Cells[2].Text;
        txt_Pswd.Text = SimpleHash.decryptPassword(gv_User.SelectedRow.Cells[3].Text.Replace("&nbsp;", ""));
        txt_ConfirmPswd.Text = SimpleHash.decryptPassword(gv_User.SelectedRow.Cells[3].Text.Replace("&nbsp;", ""));
        Utility.SetDDLValue(ddl_Role, gv_User.SelectedRow.Cells[4].Text);
        txt_EmpCode.Text = gv_User.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
        txt_EmpName.Text = gv_User.SelectedRow.Cells[25].Text.Replace("&nbsp;", " ");
        Utility.SetDDLValue(ddl_Desig, gv_User.SelectedRow.Cells[8].Text);
        Utility.SetDDLValue(ddl_Dept, gv_User.SelectedRow.Cells[10].Text);
        txt_Mobile.Text = gv_User.SelectedRow.Cells[12].Text.Replace("&nbsp;", "");
        txt_Contact.Text = gv_User.SelectedRow.Cells[13].Text.Replace("&nbsp;", "");
        txt_Extn.Text = gv_User.SelectedRow.Cells[14].Text.Replace("&nbsp;", "");
        txt_Email.Text = gv_User.SelectedRow.Cells[15].Text.Replace("&nbsp;", "");
        txt_Other.Text = gv_User.SelectedRow.Cells[16].Text.Replace("&nbsp;", "");
        //Utility.SetDDLValue(ddl_ViewRequest, gv_User.SelectedRow.Cells[21].Text);
        Utility.SetDDLValue(ddl_Loc, gv_User.SelectedRow.Cells[22].Text);

        txt_Emp_MName.Text = gv_User.SelectedRow.Cells[23].Text.Replace("&nbsp;", "");
        txt_Emp_LName.Text = gv_User.SelectedRow.Cells[24].Text.Replace("&nbsp;", "");
    }
    protected void gv_User_Sorting1(object sender, GridViewSortEventArgs e)
    {
        if (e.SortExpression == ViewState["SortField"].ToString())
        {
            switch (ViewState["SortDir"].ToString())
            {
                case "ASC":
                    ViewState["SortDir"] = "DESC";
                    break;
                case "DESC":
                    ViewState["SortDir"] = "ASC";
                    break;
            }
        }
        else
        {
            ViewState["SortField"] = e.SortExpression;
            ViewState["SortDir"] = "ASC";
        }
        this.bindGridView();
    }
    protected void gv_User_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_User.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_SearchUser_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = false;
        fldSetSearch.Visible = true;
        txt_SearchCode.Text = string.Empty;
        txt_SearchName.Text = string.Empty;
    }
    protected void lbtn_Search_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        string code = txt_SearchCode.Text.Trim().ToUpper();
        string name = txt_SearchName.Text.Trim().ToUpper();
        bindGridView(code, name);
    }
    protected void lbtn_SearchCancel_Click(object sender, EventArgs e)
    {
        txt_SearchCode.Text = string.Empty;
        txt_SearchName.Text = string.Empty;
        fldSetSearch.Visible = false;
    }
    protected void txt_SearchName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //lbl_Msg1.Text = string.Empty;
            if (txt_SearchName.Text.Trim() != string.Empty)
            {
                string[] arrVend = txt_SearchName.Text.Trim().Split('|');
                if (arrVend.Length == 2)
                {                    
                    txt_SearchName.Text = arrVend[0].Trim();
                    txt_SearchCode.Text = arrVend[1].Trim();
                }
                else
                {
                    txt_SearchCode.Text = string.Empty;
                }
            }
            else
            {
                txt_SearchCode.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void lnk_LoginName_Click(object sender, EventArgs e)
    {
        LinkButton lnk_logname = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_logname.NamingContainer);
        int rowNum = gvr.RowIndex;

        if (rowNum >= 0)
        {
            lbl_Msg.Text = string.Empty;
            fldSetAddUpdate.Visible = true;
            fldSetSearch.Visible = false;
            ltl_Head.Text = "Edit User";
            this.DisableControls(false);
            //ViewState["UserId"] = gv_User.Rows[rowNum].Cells[1].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");//gv_Supplier.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

            if (lnk_logname != null)
            {
                ViewState["UserId"] = gv_User.Rows[rowNum].Cells[1].Text.Replace("&nbsp;", "");//lnk_logname.Text.Trim();
                txt_UserName.Text = lnk_logname.Text.Trim();
            }
            //txt_Pswd.Text = SimpleHash.decryptPassword(gv_User.SelectedRow.Cells[3].Text.Replace("&nbsp;", ""));
            txt_Pswd.Text = SimpleHash.decryptPassword(gv_User.Rows[rowNum].Cells[3].Text.Replace("&nbsp;", ""));
            txt_ConfirmPswd.Text = SimpleHash.decryptPassword(gv_User.Rows[rowNum].Cells[3].Text.Replace("&nbsp;", ""));
            Utility.SetDDLValue(ddl_Role, gv_User.Rows[rowNum].Cells[4].Text);
            txt_EmpCode.Text = gv_User.Rows[rowNum].Cells[6].Text.Replace("&nbsp;", "");
            txt_EmpName.Text = gv_User.Rows[rowNum].Cells[25].Text.Replace("&nbsp;", " ");
            Utility.SetDDLValue(ddl_Desig, gv_User.Rows[rowNum].Cells[8].Text);
            Utility.SetDDLValue(ddl_Dept, gv_User.Rows[rowNum].Cells[10].Text);
            txt_Mobile.Text = gv_User.Rows[rowNum].Cells[12].Text.Replace("&nbsp;", "");
            txt_Contact.Text = gv_User.Rows[rowNum].Cells[13].Text.Replace("&nbsp;", "");
            txt_Extn.Text = gv_User.Rows[rowNum].Cells[14].Text.Replace("&nbsp;", "");
            txt_Email.Text = gv_User.Rows[rowNum].Cells[15].Text.Replace("&nbsp;", "");
            txt_Other.Text = gv_User.Rows[rowNum].Cells[16].Text.Replace("&nbsp;", "");
            //Utility.SetDDLValue(ddl_ViewRequest, gv_User.SelectedRow.Cells[21].Text);
            Utility.SetDDLValue(ddl_Loc, gv_User.Rows[rowNum].Cells[22].Text);

            txt_Emp_MName.Text = gv_User.Rows[rowNum].Cells[23].Text.Replace("&nbsp;", "");
            txt_Emp_LName.Text = gv_User.Rows[rowNum].Cells[24].Text.Replace("&nbsp;", "");


            lbtn_Add.Enabled = false;
            lbtn_Update.Enabled = true;
            txt_EmpCode.Focus();
        }
    }
}
