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

public partial class Admin_Masters_DesignationMaster : System.Web.UI.Page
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
            lbtn_DeleteDesig.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "DesigName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiDesignation);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewDesignation.Visible = false;
                lbtn_DeleteDesig.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewDesignation.Visible = true;
                lbtn_DeleteDesig.Visible = true;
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
        List<Designation> desiglist = new List<Designation>();
        DesignationComponent objDesig = new DesignationComponent();
        desiglist = objDesig.GetDesignationData();
        desiglist.Sort(new DesignationComparer(sortExpression));
        gv_Designation.DataSource=desiglist;
        gv_Designation.DataBind();
        if (gv_Designation.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Designation.Visible = false;
        }
        else
        {
            gv_Designation.Visible = true;
        }
    }
    private void clearData()
    {
        txt_Designation.Text = string.Empty;        
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["DesigID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["DesigID"] = null;
        }
    }
    private void addupdateDesignation(int dsgid)
    {
        Designation objDesig = new Designation();
        objDesig.DesigID = dsgid;
        objDesig.DesigName = txt_Designation.Text.Trim().ToUpper();
        objDesig.TransBy = myProfile.UserID;
        DesignationComponent objDesigComp = new DesignationComponent();
        int result = objDesigComp.AddUpdateDesignation(objDesig);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (dsgid == 0)
                lbl_Msg.Text = "Designation added successfully.";
            else
                lbl_Msg.Text = "Designation updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Designation Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Designation not added/updated!";
        }
    }
    //private void changeStatus(int desigid, int status, int transby)
    //{
    //    Hashtable ht = new Hashtable();
    //    ht.Add("desigID", desigid);
    //    ht.Add("transby", transby);
    //    ht.Add("status", status);

    //    int result = DesignationComponent.SetDesignationStatus(ht);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "Designation Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Designation Deactivated Successfully.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Designation not activated/deactivated";
    //    }
    //}

    private void DeleteDesignation(int desigid)
    {
        int result = DesignationDB.DeleteDesignation(desigid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Designation Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Designation already in use. Designation can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Designation not Deleted";
        }
    }
    #endregion

    protected void gv_Designation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[6].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {            
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false; 
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_Designation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    //if (e.Row.Cells[3].Text == "0")
        //    //{
        //    //    e.Row.Cells[4].Enabled = false;
        //    //    e.Row.Cells[5].Visible = false;
        //    //    e.Row.Cells[6].Visible = true;
        //    //    e.Row.ForeColor = System.Drawing.Color.Gray;
        //    //}
        //    //else
        //    //{
        //    //    e.Row.Cells[4].Enabled = true;
        //    //    e.Row.Cells[5].Visible = true;
        //    //    e.Row.Cells[6].Visible = false;
        //    //}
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
    protected void gv_Designation_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_NewDesignation_Click(object sender, EventArgs e)
    {        
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Designation";
        this.clearData();
    }
    protected void gv_Designation_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Designation";
        ViewState["DesigID"] = gv_Designation.SelectedRow.Cells[1].Text;
        txt_Designation.Text = gv_Designation.SelectedRow.Cells[2].Text;
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_Designation.Focus();
    }
    protected void gv_Designation_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int dsgid = Convert.ToInt32(gv_Designation.DataKeys[e.RowIndex].Value);
        //int status = Convert.ToInt32(gv_Designation.Rows[e.RowIndex].Cells[3].Text.Trim());
        //int transby = myProfile.UserID;
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        //
        //this.changeStatus(dsgid, status, transby); 
        DeleteDesignation(dsgid);
    }
    protected void gv_Designation_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Designation.PageIndex = e.NewPageIndex;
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
        // Add new Designation
        this.addupdateDesignation(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["DesigID"] != null)
        {
            // Update Designation
            int dsgid = Convert.ToInt32(ViewState["DesigID"].ToString());
            this.addupdateDesignation(dsgid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeleteDesig_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Designation.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Designation
            int j = 0;
            Designation[] objDesig = new Designation[arrSelectedValues.Count];

            for (int r = 0; r < gv_Designation.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Designation.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objDesig[j] = new Designation();
                    objDesig[j].DesigID = Convert.ToInt32(gv_Designation.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = DesignationDB.RemoveDesignation(objDesig);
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
