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

public partial class Admin_Masters_SubCategory : System.Web.UI.Page
{
    MyProfile myProfile;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        ViewState["Roleid"] = myProfile.RoleID;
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
            lbtn_DeleteSubCat.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            //if (myProfile.RoleID != Constants.roleAdmin)
            //{
            //    btnfalse.Visible = false;
            //}
            //else
            //{
            //    btnfalse.Visible = true;
            //}
            ViewState["SortField"] = "SubCatName";
            ViewState["SortDir"] = "ASC";
            string qrysubcat = "Select CatID AS 'ID',Category AS 'Name' from CategoryMaster";
            clsDropDownList.FillDDL(ddl_Cat, qrysubcat);
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiSubCategory);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewSubCat.Visible = false;
                lbtn_DeleteSubCat.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewSubCat.Visible = true;
                lbtn_DeleteSubCat.Visible = true;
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
        List<SubCategory> subcategorylist = new List<SubCategory>();
        SubCategoryComponent objsubcategory = new SubCategoryComponent();
        subcategorylist = objsubcategory.GetSubCategoryData();
        subcategorylist.Sort(new SubCategoryComparer(sortExpression));
        gv_SubCategory.DataSource = subcategorylist;
        gv_SubCategory.DataBind();
        if (gv_SubCategory.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_SubCategory.Visible = false;
        }
        else
        {
            gv_SubCategory.Visible = true;
        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add SubCategory";
        txt_SubCategory.Text = string.Empty;
        txt_Desc.Text = string.Empty;
        Utility.SetDDLValue(ddl_Cat, "0");
        lbtn_Add.Enabled = true;
        lbtn_Update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["SubCatID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["SubCatID"] = null;
        }
    }
    private void addupdateSubCategory(int subcatid)
    {
        SubCategory objsubcategory = new SubCategory();
        objsubcategory.SubCatID = subcatid;
        objsubcategory.SubCatName = txt_SubCategory.Text.Trim().ToUpper();
        objsubcategory.SubCatDesc = txt_Desc.Text.Trim().ToUpper();
        objsubcategory.CatID = Convert.ToInt32(ddl_Cat.SelectedValue);
        objsubcategory.TransBy = myProfile.UserID;
        SubCategoryComponent objsubcatcomp = new SubCategoryComponent();
        int result = objsubcatcomp.AddUpdateSubCategory(objsubcategory);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (subcatid == 0)
                lbl_Msg.Text = "SubCategory added successfully.";
            else
                lbl_Msg.Text = "SubCategory updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "SubCategory already exists for the given Category!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "SubCategory not added/updated!";
        }
    }
    private void DeleteSubCat(int subCatId)
    {
        Hashtable ht = new Hashtable();
        ht.Add("SubCatID", subCatId);
        SubCategoryComponent objsubCatComp = new SubCategoryComponent();
        int result = objsubCatComp.DeleteSubCategory(ht);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "SubCategory Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "SubCategory already in use. SubCategory can not be deleted.";
        }
        else 
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "SubCategory not Deleted";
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
        // Add new SubCategory
        this.addupdateSubCategory(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["SubCatID"] != null)
        {
            // Update Plant
            int scid = Convert.ToInt32(ViewState["SubCatID"].ToString());
            this.addupdateSubCategory(scid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_NewSubCat_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        this.clearData();
    }

    protected void gv_SubCategory_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[5].Visible = false;
            //if (ViewState["Roleid"].ToString() != Constants.roleAdmin)
            //{
            //    e.Row.Cells[6].Visible = false;
            //    e.Row.Cells[7].Visible = false;
            //}
            //else
            //{
            //    e.Row.Cells[6].Visible = true;
            //    e.Row.Cells[7].Visible = true;
            //}
        }
    }
    protected void gv_SubCategory_RowDataBound(object sender, GridViewRowEventArgs e)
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
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
            }
        }
    }
    protected void gv_SubCategory_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_SubCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ltl_Head.Text = "Edit SubCategory";
        ViewState["SubCatID"] = gv_SubCategory.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_SubCategory.Text = gv_SubCategory.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Desc.Text = gv_SubCategory.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_Cat, gv_SubCategory.SelectedRow.Cells[5].Text.Trim());
        lbtn_Add.Enabled = false;
        lbtn_Update.Enabled = true;
        txt_SubCategory.Focus();
    }
    protected void gv_SubCategory_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int subCatId = Convert.ToInt32(gv_SubCategory.DataKeys[e.RowIndex].Value);
        //
        this.DeleteSubCat(subCatId);
    }
    protected void gv_SubCategory_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_SubCategory.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_DeleteSubCat_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_SubCategory.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove SubCategory
            int j = 0;
            SubCategory[] objSubCat = new SubCategory[arrSelectedValues.Count];

            for (int r = 0; r < gv_SubCategory.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_SubCategory.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objSubCat[j] = new SubCategory();
                    objSubCat[j].SubCatID = Convert.ToInt32(gv_SubCategory.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = SubCategoryDB.RemoveSubCategory(objSubCat);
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
    }
}
