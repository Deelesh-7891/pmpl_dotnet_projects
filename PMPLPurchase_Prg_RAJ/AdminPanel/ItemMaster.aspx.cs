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

public partial class Admin_Masters_ItemMaster : System.Web.UI.Page
{
    MyProfile myProfile;
    DB db = new DB();
    DataSet ds = new DataSet();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/AdminLogin.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        if (myProfile == null)
        {
            Response.Redirect("~/AdminLogin.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin)
        {
            Response.Redirect("~/AdminLogin.aspx");
        }
        if (!Page.IsPostBack)
        {
          this.SetUserAuthentication();
         lbtn_DeleteItm.Attributes.Add("onClick", "return ConfirmDelete();");
        fldSetAddUpdate.Visible = false;
        ViewState["SortField"] = "cat_name";
        ViewState["SortDir"] = "ASC";
        clsDropDownList.FillDDL(ddl_ItemGroup, Constants.tblItemGroup, "id", "cat_name");
        clsDropDownList.FillDDL(ddl_Denomination, Constants.tblItemGroup1, "DenId", "DenominationName");
            this.bindGridView();
            if (ViewState["ProductCode"] == null)
            {
                txt_ProductCode.Enabled = true;
            }
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiItem);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Item.Visible = false;
                lbtn_DeleteItm.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Item.Visible = true;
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
        List<Item> itemlist = new List<Item>();
        ItemComponent objitem = new ItemComponent();
        //itemlist = objitem.GetItemData();
        //itemlist.Sort(new ItemComparer(sortExpression));
        ds = db.GetData("SELECT I.stock_code,I.name,I.cat_id,I.denom,I.price,IG.cat_name,I.GST,I.piamges,I.des,I.Status FROM [stock_master] I INNER JOIN stock_category IG ON I.cat_id = IG.id ORDER BY I.name");
        gv_Item.DataSource = ds;
        gv_Item.DataBind();
        if (gv_Item.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_Item.Visible = false;
        }
        else
        {
            gv_Item.Visible = true;
        }
    }
    private void clearData()
    {
        txt_ProductCode.Text = string.Empty;
        txt_ProductName.Text = string.Empty;
        txt_Price.Text = string.Empty;
        txt_vat.Text = string.Empty;
        txt_MinQty.Text = string.Empty;
      //  ddl_Denomination.SelectedItem.Text = string.Empty;
        txt_Description.Text = string.Empty;
        Utility.SetDDLValue(ddl_ItemGroup, "0");
        Utility.SetDDLValue(ddl_Denomination, "0");
        //chk_ManageBy.Checked = false;
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        txt_ProductCode.Enabled = true;
        // txt_ItemNo.Text = string.Empty;
        // chk_ManageBy.Enabled = true;
        if (ViewState["stock_code"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            txt_ProductCode.Enabled = true;
            ViewState["stock_code"] = null;
            // chk_ManageBy.Enabled = false;
        }
    }
    private void addupdateItem(string Itmcode)
    {
        Item objitm = new Item();
        objitm.ProductCode = Itmcode.ToUpper();
        objitm.ProductName = txt_ProductName.Text.Trim().ToUpper();
       objitm.ProductCategory = Convert.ToInt32(ddl_ItemGroup.SelectedValue);
        objitm.Price = Convert.ToDecimal(txt_Price.Text.Trim()); 
        objitm.Vat = Convert.ToDecimal(txt_vat.Text.Trim());
        objitm.Denomination = ddl_Denomination.SelectedValue;
        objitm.MinQty = txt_MinQty.Text.Trim();
        objitm.Description = txt_Description.Text.Trim();
       // CheckBox chk = (CheckBox)gv_Item.SelectedRow.Cells[5].FindControl("chk_ManageBy"); 
       //Ratan  if (chk_ManageBy.Checked)
       // {
          // objitm.ManageBy = true;
       // }
      //  else
        {
            //  objitm.ManageBy = false;
        }
        if (ViewState["ProductCode"] == null)
        {
            objitm.TransMode = 'I';
        }
        else
        {
            objitm.TransMode = 'U';
        }
        objitm.TransBy = myProfile.UserID;
        ItemComponent objItmComp = new ItemComponent();
        int result = objItmComp.AddUpdateItem(objitm);
        if (result == 1)
        {
           // this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (objitm.TransMode == 'I')
                lbl_Msg.Text = "Item added successfully.";
            else
                lbl_Msg.Text = "Item updated successfully.";

            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Item Code already exists!";
        }
        else if (result == 3)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Item Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Item not added/updated!";
        }
    }

    //private void changeStatus(string ItmCode, string ItmGpCode, int status)
    //{
    //    Item objItem = new Item();
    //    objItem.ItemCode = ItmCode;
    //    objItem.ItemGroup = ItmGpCode;
    //    objItem.Status = status;
    //    objItem.TransBy = myProfile.UserID;

    //    ItemComponent objItemComp = new ItemComponent();
    //    int result = objItemComp.Status_Item(objItem);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "Item Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Item Deactivated Successfully.";
    //    }
    //    else if (result == 2)
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Item can not be activated, first activate ItemGroup.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Item not activated/deactivated";
    //    }
    //}

    private void DeleteItem(string itm)
    {
        int result = ItemDB.DeleteItem(itm);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Item Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Item already in use. Item can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Item not Deleted";
        }
    }
    #endregion
        
    protected void lbtn_Item_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Item";
        this.clearData();
    }
    protected void gv_Item_RowCreated(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    //e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
        //    //e.Row.Cells[9].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        //}
        //if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        //{
        //    e.Row.Cells[3].Visible = false;
        //    e.Row.Cells[7].Visible = false;
        //    e.Row.Cells[8].Visible = false;
        //    e.Row.Cells[9].Visible = false;
        //    e.Row.Cells[10].Visible = false;
        //    //e.Row.Cells[9].Visible = false;            
        //}
    }
    protected void gv_Item_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    if (e.Row.Cells[6].Text == "0")
        //    {
        //        e.Row.Cells[7].Enabled = false;
        //        e.Row.Cells[8].Visible = false;
        //        e.Row.Cells[9].Visible = true;
        //        e.Row.ForeColor = System.Drawing.Color.Gray;
        //    }
        //    else
        //    {
        //        e.Row.Cells[7].Enabled = true;
        //        e.Row.Cells[8].Visible = true;
        //        e.Row.Cells[9].Visible = false;
        //    }
        //}
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                //e.Row.Cells[7].Visible = false;
                //e.Row.Cells[8].Visible = false;
                //e.Row.Cells[9].Visible = false;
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
    protected void gv_Item_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Item_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Item";
        ViewState["ProductCode"] = gv_Item.SelectedRow.Cells[1].Text.Trim();
        txt_ProductCode.Text = gv_Item.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_ProductName.Text = gv_Item.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Price.Text = gv_Item.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_vat.Text = gv_Item.SelectedRow.Cells[5].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
       // ddl_Denomination.Text = gv_Item.SelectedRow.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_MinQty.Text = gv_Item.SelectedRow.Cells[7].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Description.Text = gv_Item.SelectedRow.Cells[8].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_ItemGroup, gv_Item.SelectedRow.Cells[9].Text.Trim());
        Utility.SetDDLValue(ddl_Denomination, gv_Item.SelectedRow.Cells[6].Text.Trim());
       // CheckBox chk = (CheckBox)gv_Item.SelectedRow.Cells[10].FindControl("chk_ManageBy");
        //Ratan chk_ManageBy.Enabled = false;
        //if (chk.Checked)
        //{
        //    chk_ManageBy.Checked = true;
        //}
        //else
        //{
        //    chk_ManageBy.Checked=false;
        //}
        //chk_ManageBy.Enabled = false;
        //chk_ManageBy.Checked = Convert.ToBoolean(gv_Item.SelectedRow.Cells[5].Text);
        txt_ProductCode.Enabled = false;
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_ProductName.Focus();

    }
    protected void gv_Item_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
            this.clearData();
            fldSetAddUpdate.Visible = false;
            //
            string ItmCode = Convert.ToString(gv_Item.DataKeys[e.RowIndex].Value);
            //string ItmGpCode = Convert.ToString(gv_Item.Rows[e.RowIndex].Cells[3].Text.Trim());
            //int status = Convert.ToInt32(gv_Item.Rows[e.RowIndex].Cells[6].Text.Trim());
            //if (status == 0)
            //    status = 1;
            //else if (status == 1)
            //    status = 0;
            ////
            //this.changeStatus(ItmCode, ItmGpCode, status); 
            DeleteItem(ItmCode);   
        }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Item
        string itmcode = txt_ProductCode.Text.Trim();
        this.addupdateItem(itmcode);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["ItemCode"] != null)
        {
            // Update Item
            string itmcode = ViewState["ItemCode"].ToString();
            this.addupdateItem(itmcode);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeleteItm_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Item.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Item
            int j = 0;
            Item[] objItm = new Item[arrSelectedValues.Count];

            for (int r = 0; r < gv_Item.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Item.Rows[r].FindControl("chk");
                LinkButton lbtn = (LinkButton)gv_Item.Rows[r].Cells[0].FindControl("lnk_ItemCode");
                if (chk != null && chk.Checked)
                {
                    objItm[j] = new Item();
                    //objItm[j].ItemCode = gv_Item.Rows[r].Cells[1].Text.Trim();
                    if (lbtn != null)
                    {
                        objItm[j].ProductCode = lbtn.Text.Trim();
                    }
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = ItemDB.RemoveItem(objItm);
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
    protected void gv_Item_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Item.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lnk_ItemCode_Click(object sender, EventArgs e)
    {
        LinkButton lnk_itcode = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_itcode.NamingContainer);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            lbl_Msg.Text = string.Empty;
            fldSetAddUpdate.Visible = true;
            ld.InnerText = "Edit Item";
            //ViewState["ItemCode"] = gv_Item.Rows[rowNum].Cells[1].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            if (lnk_itcode != null)
            {
                ViewState["ProductCode"] = lnk_itcode.Text.Trim();
                txt_ProductCode.Text = lnk_itcode.Text.Trim();
            }            
            txt_ProductName.Text = gv_Item.Rows[rowNum].Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Price.Text = gv_Item.Rows[rowNum].Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_vat.Text = gv_Item.Rows[rowNum].Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            //ddl_Denomination.Text = gv_Item.Rows[rowNum].Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_MinQty.Text = gv_Item.Rows[rowNum].Cells[5].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Description.Text = gv_Item.Rows[rowNum].Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            Utility.SetDDLValue(ddl_ItemGroup, gv_Item.Rows[rowNum].Cells[7].Text.Trim());
            Utility.SetDDLValue(ddl_Denomination, gv_Item.Rows[rowNum].Cells[4].Text.Trim());
            CheckBox chk = (CheckBox)gv_Item.Rows[rowNum].Cells[8].FindControl("chk_ManageBy");
            //if (chk.Checked)
            //{
            //    chk_ManageBy.Checked = true;
            //}
            //else
            //{
            //    chk_ManageBy.Checked = false;
            //}
            //chk_ManageBy.Enabled = false;
            txt_ProductCode.Enabled = false;
            //txt_ItemCode.Attributes.Add("readonly", "true");
            lbtn_add.Enabled = false;
            lbtn_update.Enabled = true;
            txt_ProductName.Focus();
        }
    }
}

