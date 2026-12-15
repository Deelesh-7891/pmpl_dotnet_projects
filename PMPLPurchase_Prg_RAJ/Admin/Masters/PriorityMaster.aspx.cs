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

public partial class Admin_Masters_PriorityMaster : System.Web.UI.Page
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
            lbtn_DeletePriority.Attributes.Add("onClick", "return ConfirmDelete();");
            txt_PriColor.Attributes.Add("readonly", "true");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "PrName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiPriority);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewPriority.Visible = false;
                lbtn_DeletePriority.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewPriority.Visible = true;
                lbtn_DeletePriority.Visible = true;
            }
            else
            {
                Response.Write("This page is not allowed to view.");
                Response.End();
            }
        }
    }
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<Priority> prioritylist = new List<Priority>();
        priorityComponent   objpriority = new priorityComponent();
        prioritylist = objpriority.GetPriorityData();
        prioritylist.Sort(new PriorityComparer(sortExpression));
        gv_Priority.DataSource = prioritylist;
        gv_Priority.DataBind();
        if (gv_Priority.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Priority.Visible = false;
        }
        else
        {
            gv_Priority.Visible = true;
        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add Priority";
        txt_PrName.Text = string.Empty;
        txt_PriDesc.Text = string.Empty;
        txt_PriColor.Text = string.Empty;
        lbtn_Add.Enabled = true;
        lbtn_Update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["PrID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["PrID"] = null;
        }
    }
    private void addupdatePriority(int prid)
    {
        Priority objpriority = new Priority();
        objpriority.PrID = prid;
        objpriority.PrName =txt_PrName.Text.Trim().ToUpper();
        objpriority.PrDesc = txt_PriDesc.Text.Trim().ToUpper();
        objpriority.PrColor = txt_PriColor.Text.Trim().ToUpper();
        objpriority.TransBy = 0;
        priorityComponent objprcomp = new priorityComponent();
        int result = objprcomp.AddUpdatePriority(objpriority);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (prid == 0)
                lbl_Msg.Text = "Priority added successfully.";
            else
                lbl_Msg.Text = "Priority updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Priority Name already exists for given location!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Priority not added/updated!";
        }
    }
    private void DeletePriority(int priorityid)
    {
        priorityComponent objPriComp = new priorityComponent();
        int result = objPriComp.Delete_Priority(priorityid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Priority deleted successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Priority already in use. Priority can not be deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Priority not deleted!";
        }
    }
    private void DisableControls(bool bVal)
    {
        lbtn_Add.Enabled = bVal;
        lbtn_Update.Enabled = !bVal;
    }
    #endregion

    protected void gv_Priority_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
    }
    protected void gv_Priority_RowDataBound(object sender, GridViewRowEventArgs e)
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
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string ccode = "#" + e.Row.Cells[4].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
            if (ccode.Trim() != "#")
            {
                e.Row.Cells[5].BackColor = System.Drawing.ColorTranslator.FromHtml(ccode);
            }
            else
            {
                e.Row.Cells[5].BackColor = System.Drawing.Color.White;
            }
           
        }
    }
    protected void gv_Priority_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int prId = Convert.ToInt32(gv_Priority.DataKeys[e.RowIndex].Value);
        // Delete priority
        this.DeletePriority(prId);    
    }
    protected void gv_Priority_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ltl_Head.Text = "Edit Priority";
        this.DisableControls(false);
        ViewState["PrID"] =gv_Priority.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_PrName.Text = gv_Priority.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_PriDesc.Text = gv_Priority.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_PriColor.Text = gv_Priority.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_PrName.Focus();
    }
    protected void gv_Priority_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_NewPriority_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        this.clearData();
        this.DisableControls(true);
    }
    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Priority
        this.addupdatePriority(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["PrID"] != null)
        {
            // Update Priority
            int prid = Convert.ToInt32(ViewState["PrID"].ToString());
            this.addupdatePriority(prid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeletePriority_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Priority.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Priority
            int j = 0;
            Priority[] objPriority = new Priority[arrSelectedValues.Count];

            for (int r = 0; r < gv_Priority.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Priority.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objPriority[j] = new Priority();
                    objPriority[j].PrID = Convert.ToInt32(gv_Priority.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = PriorityDB.RemovePriority(objPriority);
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
    protected void gv_Priority_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Priority.PageIndex = e.NewPageIndex;
        bindGridView();
    }
}
