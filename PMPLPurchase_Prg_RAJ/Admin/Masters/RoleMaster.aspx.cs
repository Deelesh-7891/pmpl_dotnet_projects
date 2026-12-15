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

public partial class Admin_Masters_RoleMaster : System.Web.UI.Page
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
            this.SetUserAuthentication();
            lbtn_DeleteRole.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "RoleID";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
            if (ViewState["RoleID"] == null)
            {
                txt_RoleID.Enabled = true;
            }
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiRole);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewRole.Visible = false;
                lbtn_DeleteRole.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewRole.Visible = true;
                lbtn_DeleteRole.Visible = true;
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
        List<Role> rolelist = new List<Role>();
        RoleComponent objrole = new RoleComponent();
        rolelist = objrole.GetRoleData();
        rolelist.Sort(new RoleComparer(sortExpression));
        gv_Role.DataSource = rolelist;
        gv_Role.DataBind();
        if (gv_Role.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Role.Visible = false;
        }
        else
        {
            gv_Role.Visible = true;
        }
    }
    private void clearData()
    {
        txt_RoleID.Text = string.Empty;
        txt_Role.Text = string.Empty;
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        txt_RoleID.Enabled = true;
        if (ViewState["RoleID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            txt_RoleID.Enabled = true;
            ViewState["RoleID"] = null;
        }
    }
    private void addupdateRole(string rlid)
    {
        Role objrole = new Role();
        objrole.RoleID = rlid;
        objrole.RoleName = txt_Role.Text.Trim();
        if (ViewState["RoleID"] == null)
        {
            objrole.TransMode = 'I';
        }
        else
        {
            objrole.TransMode = 'U';
        }
        objrole.TransBy = myProfile.UserID; ;
        RoleComponent objRoleComp = new RoleComponent();
        int result = objRoleComp.AddUpdateRole(objrole);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (objrole.TransMode == 'I')
                lbl_Msg.Text = objrole.RoleName + " added successfully.";
            else
                lbl_Msg.Text = objrole.RoleName + " updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "RoleID already exists!";
        }
        else if (result == 3)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Role Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Role not added/updated!";
        }
    }
    //private void changeStatus(string roleid, int status, int transby)
    //{
    //    Hashtable ht = new Hashtable();
    //    ht.Add("roleid", roleid);
    //    ht.Add("transby", transby);
    //    ht.Add("status", status);

    //    int result = RoleComponent.SetRoleStatus(ht);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        if (status == 1)
    //            lbl_Msg.Text = "Role Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Role Deactivated Successfully.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Role not activated/deactivated";
    //    }
    //}

    private void DeleteRole(string roleid)
    {
        int result = RoleDB.DeleteRole(roleid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Role Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Role already in use. Role can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Role not Deleted";
        }
    }
    #endregion

    protected void gv_Role_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[6].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_Role_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    if (e.Row.Cells[3].Text == "0")
        //    {
        //        e.Row.Cells[4].Enabled = false;
        //        e.Row.Cells[5].Visible = false;
        //        e.Row.Cells[6].Visible = true;
        //        e.Row.ForeColor = System.Drawing.Color.Gray;
        //    }
        //    else
        //    {
        //        e.Row.Cells[4].Enabled = true;
        //        e.Row.Cells[5].Visible = true;
        //        e.Row.Cells[6].Visible = false;
        //    }
        //}
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = false;
            }
        }
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
    }
    protected void gv_Role_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Role_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        txt_RoleID.Enabled = false;
        ld.InnerText = "Edit Role";
        ViewState["RoleID"] = gv_Role.SelectedRow.Cells[1].Text.Trim();
        txt_RoleID.Text = gv_Role.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Role.Text = gv_Role.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_Role.Focus();
    }
    protected void gv_Role_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        string rlid = Convert.ToString(gv_Role.DataKeys[e.RowIndex].Value);
        //int status = Convert.ToInt32(gv_Role.Rows[e.RowIndex].Cells[3].Text.Trim());
        //int transby = myProfile.UserID;
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        //
        //this.changeStatus(rlid, status, transby); 
        DeleteRole(rlid);
    }
    protected void lbtn_NewRole_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Role";
        this.clearData();
    }    
    protected void gv_Role_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Role.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        string roleid = txt_RoleID.Text.Trim();
        // Add new Role
        this.addupdateRole(roleid);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["RoleID"] != null)
        {
            // Update Designation
            string rlid = ViewState["RoleID"].ToString();
            this.addupdateRole(rlid);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeleteRole_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Role.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Role
            int j = 0;
            Role[] objRole = new Role[arrSelectedValues.Count];

            for (int r = 0; r < gv_Role.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Role.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objRole[j] = new Role();
                    objRole[j].RoleID = gv_Role.Rows[r].Cells[1].Text.Trim();
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = RoleDB.RemoveRole(objRole);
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
}
