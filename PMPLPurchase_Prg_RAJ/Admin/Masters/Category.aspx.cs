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

public partial class Admin_Masters_Category : System.Web.UI.Page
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
            lbtn_DeleteCat.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            //if (myProfile.RoleID != Constants.roleAdmin)
            //{
            //    btnfalse.Visible = false;
            //}
            //else
            //{
            //    btnfalse.Visible = true;
            //}
            ViewState["SortField"] = "Category";
            ViewState["SortDir"] = "ASC";
            string qrytech = "Select UserID AS 'ID',EmpName AS 'Name' from UserMaster where RoleID='"+ Constants.roleSvcEngineer +"'"; 
            //clsDropDownList.FillDDL(ddl_Tech, qrytech);
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiCategory);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewCat.Visible = false;
                lbtn_DeleteCat.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewCat.Visible = true;
                lbtn_DeleteCat.Visible = true;
                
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
        List<Category> categorylist = new List<Category>();
        CategoryComponent objcategory = new CategoryComponent();
        categorylist = objcategory.GetCategoryData();
        categorylist.Sort(new CategoryComparer(sortExpression));
        gv_Category.DataSource = categorylist;
        gv_Category.DataBind();
        if (gv_Category.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_Category.Visible = false;
        }
        else
        {
            gv_Category.Visible = true;
        }
    }
    private void clearData()
    {
        txt_Category.Text = string.Empty;
        txt_Desc.Text = string.Empty;
        //Utility.SetDDLValue(ddl_Tech, "0");
        lbtn_Add.Enabled = true;
        lbtn_Update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["CatID"] != null)
        {
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["CatID"] = null;
        }
    }
    private void addupdateCategory(int catid)
    {
        Category objcategory = new Category();
        objcategory.CatID = catid;
        objcategory.CatName = txt_Category.Text.Trim().ToUpper();
        objcategory.CatDesc = txt_Desc.Text.Trim().ToUpper();
        objcategory.TransBy = myProfile.UserID;
        CategoryComponent objcatcomp = new CategoryComponent();
        int result = objcatcomp.AddUpdateCategory(objcategory);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (catid == 0)
             lbl_Msg.Text = "Category added successfully.";
            else
                lbl_Msg.Text = "Category updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Category Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Category not added/updated!";
        }
    }
    private void DeleteCategory(int catId)
    {
        Hashtable ht = new Hashtable();
        ht.Add("CatID", catId);
        CategoryComponent objCatComp = new CategoryComponent();
        int result = objCatComp.DeleteCategory(ht);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Category Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Category already in use. Category can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Category not Deleted";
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
        // Add new Category
        this.addupdateCategory(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["CatID"] != null)
        {
            // Update Plant
            int cid = Convert.ToInt32(ViewState["CatID"].ToString());
            this.addupdateCategory(cid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_NewCat_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Category";
        this.clearData();
    }

    protected void gv_Category_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Do you want to delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            //if (ViewState["Roleid"].ToString() != Constants.roleAdmin)
            //{
            //    e.Row.Cells[4].Visible = false;
            //    e.Row.Cells[5].Visible = false;
            //}
            //else
            //{
            //    e.Row.Cells[4].Visible = true;
            //    e.Row.Cells[5].Visible = true;
            //}
            //e.Row.Cells[4].Visible = false;           

        }
    }
    protected void gv_Category_RowDataBound(object sender, GridViewRowEventArgs e)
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
        //    if (e.Row.Cells[4].Text == "0")
        //    {
        //        e.Row.Cells[4].Text = string.Empty;
        //    }
        //}
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
            }
        }
    }
    protected void gv_Category_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Category_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Category";
        ViewState["CatID"] = gv_Category.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Category.Text = gv_Category.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Desc.Text = gv_Category.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        lbtn_Add.Enabled = false;
        lbtn_Update.Enabled = true;
        txt_Category.Focus();
    }
    protected void gv_Category_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int catId = Convert.ToInt32(gv_Category.DataKeys[e.RowIndex].Value);
        //
        this.DeleteCategory(catId);
    }
    protected void gv_Category_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Category.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }

    protected void lbtn_DeleteCat_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Category.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Category
            int j = 0;
            Category[] objCat = new Category[arrSelectedValues.Count];

            for (int r = 0; r < gv_Category.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Category.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objCat[j] = new Category();
                    objCat[j].CatID = Convert.ToInt32(gv_Category.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = CategoryDB.RemoveCategory(objCat);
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
