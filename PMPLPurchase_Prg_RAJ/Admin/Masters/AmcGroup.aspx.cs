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

public partial class Admin_Masters_AmcGroup : System.Web.UI.Page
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
        //img_DateFrom.Attributes.Add("onclick", "displayCalendar(" + txt_AMCFrom.ClientID + ",'dd/mm/yyyy'," + txt_AMCFrom.ClientID + ")");
        //img_DateTo.Attributes.Add("onclick", "displayCalendar(" +txt_AMCTo.ClientID + ",'dd/mm/yyyy'," +txt_AMCTo.ClientID + ")");
        if (!Page.IsPostBack)
        {
            //this.SetUserAuthentication();
            clsDropDownList.FillDDL(ddl_Vendor, "VendorMaster", "VendID", "VendName");
            lbtn_DeleteAMC.Attributes.Add("onClick", "return ConfirmDelete();");
            txt_AMCFrom.Attributes.Add("readonly", "true");
            txt_AMCTo.Attributes.Add("readonly", "true");
            fldSetAddUpdate.Visible = false;
            if (myProfile.RoleID != Constants.roleAdmin)
            {
                btnfalse.Visible = false;
            }
            else
            {
                btnfalse.Visible = true;
            }
            ViewState["SortField"] = "AmcID";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }

    }

    //private void SetUserAuthentication()
    //{
    //    DataSet ds = new DataSet();
    //    ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiSubCategory);
    //    if (ds != null && ds.Tables[0].Rows.Count > 0)
    //    {
    //        if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
    //            ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
    //        if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
    //            ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
    //        if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
    //        {
    //            lbtn_NewSubCat.Visible = false;
    //            lbtn_DeleteSubCat.Visible = false;
    //        }
    //        else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
    //        {
    //            lbtn_NewSubCat.Visible = true;
    //            lbtn_DeleteSubCat.Visible = true;
    //        }
    //        else
    //        {
    //            Response.Write("This page is not allowed to view.");
    //            Response.End();
    //        }
    //    }
    //    else
    //    {
    //        Response.Write("This page is not allowed to view.");
    //        Response.End();
    //    }
    //}

    protected void gv_AMC_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_AMC.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void gv_AMC_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[9].Attributes.Add("OnClick", "javascript:return confirm('Do you want to delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[10].Visible = false;
            if (ViewState["Roleid"].ToString() != Constants.roleAdmin)
            {
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
            }
            else
            {
                e.Row.Cells[8].Visible = true;
                e.Row.Cells[9].Visible = true;
            }
            //e.Row.Cells[4].Visible = false;           

        }
    }
    protected void gv_AMC_RowDataBound(object sender, GridViewRowEventArgs e)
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
        //if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        //{
        //    if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
        //    {
        //        e.Row.Cells[5].Visible = false;
        //        e.Row.Cells[6].Visible = false;
        //    }
        //}

    }
    protected void gv_AMC_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int amcid = Convert.ToInt32(gv_AMC.DataKeys[e.RowIndex].Value);
        //
        this.DeleteAMC(amcid);
    }
    protected void gv_AMC_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit AMC Group";
        ViewState["AmcID"] = gv_AMC.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_AMCGr.Text = gv_AMC.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_AMCFrom.Text = gv_AMC.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_AMCTo.Text = gv_AMC.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_SAID.Text = gv_AMC.SelectedRow.Cells[7].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_Vendor, gv_AMC.SelectedRow.Cells[5].Text.Trim());
        lbtn_Add.Enabled = false;
        lbtn_Update.Enabled = true;
        txt_AMCGr.Enabled = false;
        txt_AMCGr.Focus();
    }
    protected void gv_AMC_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new AMC
        this.addupdateAMC(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["AmcID"] != null)
        {
            // Update AMC
            int amcid = Convert.ToInt32(ViewState["AmcID"].ToString());
            this.addupdateAMC(amcid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_NewAMC_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add AMC Group";
        this.clearData();
    }     
    #region Methods Definition
    private void addupdateAMC(int amcid)
    {
        AMC objamc = new AMC();
        objamc.AMCID = amcid;
        objamc.AMC_Code = txt_AMCGr.Text.Trim().ToUpper();
        objamc.AMC_From = txt_AMCFrom.Text.Trim();
        objamc.AMC_To =txt_AMCTo.Text.Trim();
        objamc.VendID = Convert.ToInt32(ddl_Vendor.SelectedValue);
        objamc.SAID = txt_SAID.Text.Trim().ToUpper();
        objamc.TransBy = myProfile.UserID;
        AMCComponent objamccomp = new AMCComponent();
        int result = objamccomp.AddUpdateAMC(objamc);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (amcid == 0)
                lbl_Msg.Text = "AMC Group added successfully.";
            else
                lbl_Msg.Text = "AMC Group updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "AMC Group Name already exists!";
        }
        else if (result == 3)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Service Aggrement ID already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "AMC Group not added/updated!";
        }
    }
    //private void SetUserAuthentication()
    //{
    //    DataSet ds = new DataSet();
    //    ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiCategory);
    //    if (ds != null && ds.Tables[0].Rows.Count > 0)
    //    {
    //        if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
    //            ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
    //        if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
    //            ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
    //        if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
    //        {
    //            lbtn_NewCat.Visible = false;
    //            lbtn_DeleteCat.Visible = false;
    //        }
    //        else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
    //        {
    //            lbtn_NewCat.Visible = true;
    //            lbtn_DeleteCat.Visible = true;
    //        }
    //        else
    //        {
    //            Response.Write("This page is not allowed to view.");
    //            Response.End();
    //        }
    //    }
    //    else
    //    {
    //        Response.Write("This page is not allowed to view.");
    //        Response.End();
    //    }
    //}
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<AMC> AMClist = new List<AMC>();
        AMCComponent objamccomp = new AMCComponent();
        AMClist = objamccomp.GetAMCGroupData();
        AMClist.Sort(new AmcComparer(sortExpression));
        gv_AMC.DataSource = AMClist;
        gv_AMC.DataBind();
        if (gv_AMC.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_AMC.Visible = false;
        }
        else
        {
            gv_AMC.Visible = true;
        }
    }
    private void clearData()
    {
      txt_AMCGr.Text = string.Empty;
      txt_AMCFrom.Text=  string.Empty;
      txt_AMCTo.Text = string.Empty;
      txt_SAID.Text = string.Empty;
      Utility.SetDDLValue(ddl_Vendor, "0");
      txt_AMCGr.Enabled = true;
        lbtn_Add.Enabled = true;
        lbtn_Update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["AmcID"] != null)
        {
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["AmcID"] = null;
            txt_AMCGr.Enabled = true;
        }
    }
    private void DeleteAMC(int amcid)
    {
        //Hashtable ht = new Hashtable();
        //ht.Add("AmcID", amcid);
        this.clearData();
        fldSetAddUpdate.Visible = false;
        AMCComponent objAmcComp = new AMCComponent();
        int result = objAmcComp.DeleteAMC(amcid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "AMC Group Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "AMC Group already in use. AMC Group can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "AMC Group not Deleted";
        }
    }
    #endregion
    protected void lbtn_DeleteAMC_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_AMC.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove AMC Group
            int j = 0;
            AMC[] objamc = new AMC[arrSelectedValues.Count];

            for (int r = 0; r < gv_AMC.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_AMC.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objamc[j] = new AMC();
                    objamc[j].AMCID = Convert.ToInt32(gv_AMC.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = AMCDB.RemoveAMC(objamc);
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
    protected void lnk_history_Click(object sender, EventArgs e)
    {
        LinkButton lnk_his = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_his.NamingContainer);
        
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            //int amcid = Convert.ToInt32(gv_AMC.Rows[rowNum].Cells[1].Text.Trim());
            AMC objAmc = new AMC();
            objAmc.AMCID = Convert.ToInt32(gv_AMC.Rows[rowNum].Cells[1].Text.Trim());
            int result = AMCDB.AddUpdateAMCGroupHistory(objAmc);
            if (result == 1)
            {
                this.bindGridView();
                lbl_Msg.ForeColor = System.Drawing.Color.Green;
                lbl_Msg.Text = "AMC Group Deleted and History Created Successfully.";
            }
            else 
            {
                lbl_Msg.ForeColor = System.Drawing.Color.Red;
                lbl_Msg.Text = "History Not Created.";
            }
        }
    }
    protected void CV_Enddate_ServerValidate1(object source, ServerValidateEventArgs args)
    {
        DateTime startdate = Cls_ValidateDate.Retrive_Date(txt_AMCFrom.Text, "dd/MM/yyyy");
        DateTime enddate = Cls_ValidateDate.Retrive_Date(txt_AMCTo.Text, "dd/MM/yyyy");
        if (enddate.CompareTo(startdate) < 0)
        {
            args.IsValid = false;
            CV_Enddate.ErrorMessage = "AMC To date should be greater than AMC FROM date";
        }      
        else
        {
            args.IsValid = true;
        }
        
    }
}


