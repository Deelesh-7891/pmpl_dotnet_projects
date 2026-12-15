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

public partial class Admin_Masters_ItemGroupMaster : System.Web.UI.Page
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
          //  this.SetUserAuthentication();
            lbtn_DeleteItmGrp.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "ItemGrpName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
            if (ViewState["ItemGrpCode"] == null)
            {
                txt_IgCode.Enabled = true;
            }
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiItemGroup);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_ItemGroup.Visible = false;
                lbtn_DeleteItmGrp.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_ItemGroup.Visible = true;
                lbtn_DeleteItmGrp.Visible = true;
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
        List<ItemGroup> itemgrouplist = new List<ItemGroup>();
        ItemGroupComponent objitemgp = new ItemGroupComponent();
        itemgrouplist = objitemgp.GetItemGroupData();
        itemgrouplist.Sort(new ItemGroupComparer(sortExpression));
        gv_ItemGroup.DataSource = itemgrouplist;
        gv_ItemGroup.DataBind();
        if (gv_ItemGroup.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_ItemGroup.Visible = false;
        }
        else
        {
            gv_ItemGroup.Visible = true;
        }
    }
    private void clearData()
    {
        txt_IgCode.Text = string.Empty;
        txt_IgName.Text = string.Empty;
       
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        txt_IgCode.Enabled = true;
        if (ViewState["CategoryCode"] != null)
        {
           
            lbl_Msg.ForeColor = Color.Red;
            txt_IgCode.Enabled = true;
            lbl_Msg.Text = "Update Transaction Canceled";
            txt_IgCode.Enabled = true;
            ViewState["CategoryCode"] = null;
        }
       
    }
    private void addupdateItemGroup(string itgpcode)
    {
        ItemGroup objitgp = new ItemGroup();
        objitgp.CategoryCode = itgpcode.ToUpper();
        objitgp.CategoryName = txt_IgName.Text.Trim().ToUpper();
        if (ViewState["CategoryCode"] == null)
        {
            objitgp.TransMode = 'I';
        }
        else
        {
            objitgp.TransMode = 'U';
        }
        objitgp.TransBy = myProfile.UserID;
        ItemGroupComponent objItmgpComp = new ItemGroupComponent();
        int result = objItmgpComp.AddUpdateItemGroup(objitgp);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (objitgp.TransMode == 'I')
                lbl_Msg.Text = "ItemGroup added successfully.";
            else
                lbl_Msg.Text = "ItemGroup updated successfully.";
            
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "ItemGroup Code already exists!";
        }
        else if (result == 3)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "ItemGroup Name already exists!";
        }
        else
        {
             lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "ItemGroup not added/updated!";
        }
    }
    //private void changeStatus(string itgp, int status)
    //{
    //    ItemGroup objItemGp = new ItemGroup();
    //    objItemGp.ItemGrpCode = itgp;
    //    objItemGp.Status = status;
    //    objItemGp.TransBy = myProfile.UserID;

    //    ItemGroupComponent objItemGpComp = new ItemGroupComponent();
    //    int result = objItemGpComp.Status_ItemGroup(objItemGp);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "ItemGroup Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "ItemGroup Deactivated Successfully.";
    //    }
    //    else if (result == 2)
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "ItemGroup already in use. ItemGroup can not be deactivated.";
    //    }
    //    else 
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "ItemGroup not activated/deactivated";
    //    }
    //}

    private void DeleteItemGroup(string itmgrp)
    {
        int result = ItemGroupDB.DeleteItemGroup(itmgrp);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "ItemGroup Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "ItemGroup already in use. ItemGroup can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "ItemGroup not Deleted";
        }
    }
    #endregion

    protected void lbtn_ItemGroup_Click(object sender, EventArgs e)
    {
       
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Item Group";
        this.clearData();
    }
    protected void gv_ItemGroup_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[6].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {            
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_ItemGroup_RowDataBound(object sender, GridViewRowEventArgs e)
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
                //e.Row.Cells[4].Visible = false;
                //e.Row.Cells[5].Visible = false;
                //e.Row.Cells[6].Visible = false;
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
    protected void gv_ItemGroup_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_ItemGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Item Group";
        ViewState["ItemGrpCode"] = gv_ItemGroup.SelectedRow.Cells[1].Text.Trim();
        txt_IgCode.Text = gv_ItemGroup.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_IgName.Text = gv_ItemGroup.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_IgCode.Enabled = false;
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_IgCode.Focus();
    }
    protected void gv_ItemGroup_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        string itgpid = Convert.ToString(gv_ItemGroup.DataKeys[e.RowIndex].Value);
        //int status = Convert.ToInt32(gv_ItemGroup.Rows[e.RowIndex].Cells[3].Text.Trim());
        //int transby = myProfile.UserID;

        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        ////

        //this.changeStatus(itgpid, status); 
        DeleteItemGroup(itgpid);
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new ItemGroup
        string itgpcode = txt_IgCode.Text.Trim();
        this.addupdateItemGroup(itgpcode);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["ItemGrpCode"] != null)
        {
            // Update ItemGroup
            string itmgrp = ViewState["ItemGrpCode"].ToString();
            this.addupdateItemGroup(itmgrp);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeleteItmGrp_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_ItemGroup.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove ItemGroup
            int j = 0;
            ItemGroup[] objItmGrp = new ItemGroup[arrSelectedValues.Count];

            for (int r = 0; r < gv_ItemGroup.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_ItemGroup.Rows[r].FindControl("chk");

                if (chk != null && chk.Checked)
                {
                    LinkButton lbtn = (LinkButton)gv_ItemGroup.Rows[r].Cells[0].FindControl("lnk_ItemGrCode");
                    objItmGrp[j] = new ItemGroup();
                    if (lbtn != null)
                    {
                        objItmGrp[j].CategoryCode = lbtn.Text.Trim();
                    }
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = ItemGroupDB.RemoveItemGroup(objItmGrp);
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
    protected void gv_ItemGroup_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_ItemGroup.PageIndex = e.NewPageIndex;
        bindGridView();
    }
    protected void lnk_ItemGrCode_Click(object sender, EventArgs e)
    {
        LinkButton lnk_itgrcode = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_itgrcode.NamingContainer);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {

            lbl_Msg.Text = string.Empty;
            fldSetAddUpdate.Visible = true;
            ld.InnerText = "Edit Item Group";
            if (lnk_itgrcode != null)
            {
                ViewState["CategoryCode"] = lnk_itgrcode.Text.Trim();
                txt_IgCode.Text = lnk_itgrcode.Text.Trim();
            }
            //txt_IgCode.Text = gv_ItemGroup.Rows[rowNum].Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_IgName.Text = gv_ItemGroup.Rows[rowNum].Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_IgCode.Enabled = false;
            lbtn_add.Enabled = false;
            lbtn_update.Enabled = true;
            txt_IgCode.Focus();

        }
    }
}
