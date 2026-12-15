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

public partial class Admin_Masters_RequestItem : System.Web.UI.Page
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
            lbtn_DeleteItm.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "ReqItem";
            ViewState["SortDir"] = "ASC";
            string qryCat = "SELECT CatID AS 'ID',Category AS 'Name' FROM CategoryMaster";
            clsDropDownList.FillDDL(ddl_Category, qryCat);
            ddl_Category_SelectedIndexChanged(new object(), new EventArgs());
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiRequestItem);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_ReqItem.Visible = false;
                lbtn_DeleteItm.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_ReqItem.Visible = true;
                lbtn_DeleteItm.Visible = true;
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
        List<RequestItem> requestitemlist = new List<RequestItem>();
        RequestItemComponent objreqitem = new RequestItemComponent();
        requestitemlist = objreqitem.GetRequestItemData();
        requestitemlist.Sort(new RequestItemComparer(sortExpression));
        gv_RequestItem.DataSource = requestitemlist;
        gv_RequestItem.DataBind();
        if (gv_RequestItem.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_RequestItem.Visible = false;
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            gv_RequestItem.Visible = true;
        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add Request Item";
        Utility.SetDDLValue(ddl_Category, "0");
        Utility.SetDDLValue(ddl_SubCategory, "0");
        txt_ReqItem.Text = string.Empty;
        lbl_Msg.Text = string.Empty;
        if (ViewState["ReqItmID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["ReqItmID"] = null;
        }
    }
    private void DisableControls(bool bVal)
    {
        lbtn_add.Enabled = bVal;
        lbtn_update.Enabled = !bVal;
    }
    private void addupdateRequestItem(int reqid)
    {
        RequestItem objReqItm = new RequestItem();
        objReqItm.ReqItmID = reqid;
        objReqItm.ReqItem =txt_ReqItem.Text.Trim().ToUpper();
        objReqItm.CatID = Convert.ToInt32(ddl_Category.SelectedValue);
        objReqItm.SubCatID = Convert.ToInt32(ddl_SubCategory.SelectedValue);
        objReqItm.TransBy = myProfile.UserID;
        RequestItemComponent objreqitmcomp = new RequestItemComponent();
        int result = objreqitmcomp.AddUpdateRequestItem(objReqItm);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (reqid == 0)
                lbl_Msg.Text = "Request Item added Successfully.";
            else
                lbl_Msg.Text = "Request Item updated Successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Request Item Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Request Item not added/updated!";
        }
    }
    private void DeleteRequestItem(int rqitmid,int catid, int subcatid)
    {
        Hashtable ht = new Hashtable();
        ht.Add("ReqItmID", rqitmid);
        ht.Add("CatID", catid);
        ht.Add("SubCatID", subcatid);
        //RequestItemComponent objReqItmComp = new RequestItemComponent();
        int result = RequestItemDB.DeleteRequestItem(ht);        
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Request Item Deleted Successfully";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Request Item already in use. Item can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Item not Deleted";
        }
    }
    #endregion

    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new RequestItem
        this.addupdateRequestItem(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["ReqItmID"] != null)
        {
            // Update Request Item
            int reqid = Convert.ToInt32(ViewState["ReqItmID"].ToString());
            this.addupdateRequestItem(reqid);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_ReqItem_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        this.clearData();
        this.DisableControls(true);
    }
    protected void ddl_Category_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_SubCategory.Items.Clear();
        if (ddl_Category.SelectedIndex > 0)
        {
            string sqlQry = "SELECT SubCatID AS 'ID',SubCatName AS 'Name' FROM SubCategoryMaster WHERE CatID=" + ddl_Category.SelectedValue;
            clsDropDownList.FillDDL(ddl_SubCategory, sqlQry);
        }
        else
        {
            ddl_SubCategory.Items.Insert(0, new ListItem("---- Select ----", "0"));
        }
        Utility.SetDDLValue(ddl_SubCategory, "0");
    }

    protected void gv_RequestItem_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Do you want to delete this record permanently?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_RequestItem_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = false;
            }
        }
    }
    protected void gv_RequestItem_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_RequestItem_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ltl_Head.Text = "Edit Request Item";
        this.DisableControls(false);
        ViewState["ReqItmID"] = gv_RequestItem.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_ReqItem.Text = gv_RequestItem.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_Category, gv_RequestItem.SelectedRow.Cells[5].Text.Trim());
        ddl_Category_SelectedIndexChanged(new object(), new EventArgs());
        Utility.SetDDLValue(ddl_SubCategory, gv_RequestItem.SelectedRow.Cells[6].Text.Trim());
        txt_ReqItem.Focus();
    }
    protected void gv_RequestItem_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int reqitmid = Convert.ToInt32(gv_RequestItem.DataKeys[e.RowIndex].Value);
        int catid = Convert.ToInt32(gv_RequestItem.Rows[e.RowIndex].Cells[5].Text.Trim());
        int subcatid = Convert.ToInt32(gv_RequestItem.Rows[e.RowIndex].Cells[6].Text.Trim());
        //

        this.DeleteRequestItem(reqitmid, catid, subcatid);
    }
    protected void gv_RequestItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_RequestItem.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_DeleteItm_Click(object sender, EventArgs e)
    {

        ArrayList arrSelectedValues = gv_RequestItem.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Request Item
            int j = 0;
            RequestItem[] objReqItm = new RequestItem[arrSelectedValues.Count];

            for (int r = 0; r < gv_RequestItem.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_RequestItem.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objReqItm[j] = new RequestItem();
                    objReqItm[j].ReqItmID = Convert.ToInt32(gv_RequestItem.Rows[r].Cells[1].Text.Trim());
                    objReqItm[j].CatID = Convert.ToInt32(gv_RequestItem.Rows[r].Cells[5].Text.Trim());
                    objReqItm[j].SubCatID = Convert.ToInt32(gv_RequestItem.Rows[r].Cells[6].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = RequestItemDB.RemoveItem(objReqItm);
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


        //ArrayList arrSelectedValues = gv_RequestItem.GetSelectedItems("chk");
        //if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        //{
        //    //lbl_Msg.Text = "No row selected to delete request";
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
        //    return;
        //}

        //try
        //{
        //    #region Delete Request Item
        //    string selecteditm = string.Empty;
        //    //foreach (int itm in arrSelectedValues)
        //    //{
        //    //    selecteditm += itm + ",";
        //    //}
        //    for (int itm = 0; itm < arrSelectedValues.Count;itm++ )
        //    {
        //        selecteditm += Convert.ToInt32(arrSelectedValues[itm]) + ",";
        //    }
        //    if (selecteditm != string.Empty)
        //    {
        //        selecteditm = selecteditm.Remove(selecteditm.Length - 1, 1);
        //    }
        //    else
        //    {
        //        lbl_Msg.Text = "There is No Items To Scrap";
        //        return;
        //    }

        //    int result = RequestItemDB.RemoveItem(selecteditm);
            
        //    if (result > 0)
        //    {

        //        string alertmsg = "alert('" + result + " Records deleted Successfully');";
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);
        //        bindGridView();
        //        return;
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No Records Deleted!');", true);
        //        return;
        //    }

        //    #endregion
        //}
        //catch (Exception ex)
        //{
        //    Response.Write(ex.Message);
        //    Response.End();
        //}
    }
}
