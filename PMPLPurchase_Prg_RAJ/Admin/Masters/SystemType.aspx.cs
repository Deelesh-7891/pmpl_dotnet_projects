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

public partial class Admin_Masters_SystemType : System.Web.UI.Page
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
            this.SetUserAuthentication();
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "TypeDesc";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiSystemType);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewMode.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewMode.Visible = true;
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
        List<SystemType> SysTypeList = new List<SystemType>();
        SystemTypeComponent objSysType = new SystemTypeComponent();
        SysTypeList = objSysType.GetSystemData();
        SysTypeList.Sort(new SysTypeComparer(sortExpression));
        gv_SysType.DataSource = SysTypeList;
        gv_SysType.DataBind();
        if (gv_SysType.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_SysType.Visible = false;
        }
        else
        {
            gv_SysType.Visible = true;

        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add System Type";
        txt_TypeDesc.Text = string.Empty;
        if (ViewState["TypeID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["TypeID"] = null;
        }
    }
    private void DisableControls(bool bVal)
    {
        lbtn_add.Enabled = bVal;
        lbtn_update.Enabled = !bVal;
    }
    private void addupdateSysType(int typeId)
    {
        SystemType objSysType = new SystemType();
        objSysType.TypeID = typeId;
        objSysType.TypeDesc = txt_TypeDesc.Text.Trim().ToUpper();
        SystemTypeComponent objSystypeBll = new SystemTypeComponent();
        int result = objSystypeBll.AddUpdateSysType(objSysType);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (typeId == 0)
                lbl_Msg.Text = "System Type added successfully.";
            else
                lbl_Msg.Text = "System Type updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "System Type already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "System Type added/updated!";
        }
    }
    #endregion

    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new System type Description
        this.addupdateSysType(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["TypeID"] != null)
        {
            // Update System type Description
            int typeId = Convert.ToInt32(ViewState["TypeID"].ToString());
            this.addupdateSysType(typeId);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        this.DisableControls(true);
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_NewMode_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        this.clearData();
        this.DisableControls(true);
    }

    protected void gv_SysType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ltl_Head.Text = "Edit System Type";
        this.DisableControls(false);
        ViewState["TypeID"] = gv_SysType.SelectedRow.Cells[1].Text;
        txt_TypeDesc.Text = gv_SysType.SelectedRow.Cells[2].Text.ToUpper();
        txt_TypeDesc.Focus();
    }
    protected void gv_SysType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_SysType.PageIndex = e.NewPageIndex;
        bindGridView();
    }
    private void DeleteSysType(int typeid)
    {
        SystemTypeComponent objSysTypeComp = new SystemTypeComponent();
        int result = objSysTypeComp.Delete_Systype(typeid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "System Type deleted successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "System Type already in use. Level can not be deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "System Type not deleted!";
        }
    }
    protected void gv_SysType_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int SysTypeId = Convert.ToInt32(gv_SysType.DataKeys[e.RowIndex].Value);
        // Delete SystemType
        this.DeleteSysType(SysTypeId);    

    }
    protected void gv_SysType_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            e.Row.Cells[6].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[5].Visible = true;
            e.Row.Cells[6].Visible = false;
        }

    }
    protected void gv_SysType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[3].Text == "0")
            {
                e.Row.Cells[4].Enabled = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[4].Enabled = true;
                e.Row.Cells[5].Visible = true;
                e.Row.Cells[6].Visible = false;
            }
        }

    }
    protected void gv_SysType_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_DeleteSystype_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_SysType.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove SystemType
            int j = 0;
            SystemType[] objSystemType = new SystemType[arrSelectedValues.Count];

            for (int r = 0; r < gv_SysType.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_SysType.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objSystemType[j] = new SystemType();
                    objSystemType[j].TypeID = Convert.ToInt32(gv_SysType.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = SystemTypeDB.RemoveSysType(objSystemType);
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
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);

                        bindGridView();
                        return;

                        //lbl_Msg.Text = msg;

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
