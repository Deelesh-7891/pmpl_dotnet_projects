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

public partial class Admin_Masters_Store : System.Web.UI.Page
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
            lbtn_DeleteStore.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "StoreName";
            ViewState["SortDir"] = "ASC";
            clsDropDownList.FillDDL(ddl_Location, Constants.tblLocation, "LocID", "LocName");
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiStore);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Store.Visible = false;
                lbtn_DeleteStore.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Store.Visible = true;
                lbtn_DeleteStore.Visible = true;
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
        List<Store> storelist = new List<Store>();
        StoreComponent objstore = new StoreComponent();
        storelist = objstore.GetStoreData();
        storelist.Sort(new StoreComparer(sortExpression));
        gv_Store.DataSource = storelist;
        gv_Store.DataBind();
        if (gv_Store.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Store.Visible = false;
        }
        else
        {
            gv_Store.Visible = true;
        }
    }
    private void clearData()
    {
        txt_Store.Text = string.Empty;
        Utility.SetDDLValue(ddl_Location, "0");
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["StoreID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["StoreID"] = null;
        }
    }
    private void DeleteStore(int storeid)
    {
        StoreComponent objStoreComp = new StoreComponent();
        int result = objStoreComp.Delete_Store(storeid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Store deleted successfully.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Store deleted successfully!');", true);
            return;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Store already in use. Store can not be deleted.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Store already in use. Level can not be deleted');", true);
            return;
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Store not deleted!";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Store not deleted!');", true);
            return;
        }
    }
    private void addupdateStore(int strid)
    {
        Store objstore = new Store();
        objstore.StoreID = strid;
        objstore.StoreName = txt_Store.Text.Trim().ToUpper();
        objstore.LocID = Convert.ToInt32(ddl_Location.SelectedValue);
        objstore.TransBy = myProfile.UserID;
        StoreComponent objstorecomp = new StoreComponent();
        int result = objstorecomp.AddUpdateStore(objstore);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (strid == 0)
                lbl_Msg.Text = "Store added successfully.";
            else
                lbl_Msg.Text = "Store updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Store Name already exists for given location!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Store not added/updated!";
        }
    }
    private void changeStatus(int strid, int lcid, int status)
    {
        Store objstore = new Store();
        objstore.StoreID = strid;
        objstore.LocID = lcid;
        objstore.Status = status;
        objstore.TransBy = myProfile.UserID;

        StoreComponent objStoreComp = new StoreComponent();
        int result = objStoreComp.Status_Store(objstore);

        this.bindGridView();
        if (result == 1)
        {
            lbl_Msg.ForeColor = Color.Green;
            if (status == 1)
                lbl_Msg.Text = "Store Activated Successfully.";
            else if (status == 0)
                lbl_Msg.Text = "Store Deactivated Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Store can not be activated, first activate location.";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Store not activated/deactivated";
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
        // Add new Store
        this.addupdateStore(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["StoreID"] != null)
        {
            // Update Store
            int strid = Convert.ToInt32(ViewState["StoreID"].ToString());
            this.addupdateStore(strid);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_Store_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Store";
        this.clearData();
    }

    protected void gv_Store_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[8].Visible = false;
        }
    }
    protected void gv_Store_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    if (e.Row.Cells[5].Text == "0")
        //    {
        //        e.Row.Cells[6].Enabled = false;
        //        e.Row.Cells[7].Visible = false;
        //        e.Row.Cells[8].Visible = true;
        //        e.Row.ForeColor = System.Drawing.Color.Gray;
        //    }
        //    else
        //    {
        //        e.Row.Cells[6].Enabled = true;
        //        e.Row.Cells[7].Visible = true;
        //        e.Row.Cells[8].Visible = false;
        //    }
        //}
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                //e.Row.Cells[8].Visible = false;
            }
        }
    }
    protected void gv_Store_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Store_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Store";
        ViewState["StoreID"] = gv_Store.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Store.Text = gv_Store.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_Location, gv_Store.SelectedRow.Cells[3].Text.Trim());
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_Store.Focus();
    }
    protected void gv_Store_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int storeId = Convert.ToInt32(gv_Store.DataKeys[e.RowIndex].Value);
        // Delete Holiday
        this.DeleteStore(storeId);
    }
    protected void gv_Store_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Store.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_DeleteStore_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Store.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }
        try
        {
            #region Remove Store
            int j = 0;

            Store[] objStore = new Store[arrSelectedValues.Count];
            for (int r = 0; r < gv_Store.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Store.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objStore[j] = new Store();
                    objStore[j].StoreID = Convert.ToInt32(gv_Store.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = StoreDB.RemoveStore(objStore);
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
    protected void gv_Store_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        gv_Store.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
}
