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

public partial class Admin_Masters_RequestStatus : System.Web.UI.Page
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
            lbtn_DeleteReqStatus.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "StatusName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiRequestStatus);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewReqStatus.Visible = false;
                lbtn_DeleteReqStatus.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewReqStatus.Visible = true;
                lbtn_DeleteReqStatus.Visible = true;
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
        List<RequestStatus> reqstatuslist = new List<RequestStatus>();
        RequestStatusComponent objreqstatus = new RequestStatusComponent();
        reqstatuslist = objreqstatus.GetRequestStatusData();
        reqstatuslist.Sort(new RequestStatusComparer(sortExpression));
        gv_ReqStatus.DataSource = reqstatuslist;
        gv_ReqStatus.DataBind();
        if (gv_ReqStatus.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_ReqStatus.Visible = false;
        }
        else
        {
            gv_ReqStatus.Visible = true;
        }
    }
    private void clearData()
    {
        txt_StatusName.Text = string.Empty;
        txt_Desc.Text = string.Empty;
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["StatusID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["StatusID"] = null;
        }
    }
    private void addupdateRequestStatus(int reqstid)
    {
        RequestStatus objreqstatus = new RequestStatus();
        objreqstatus.StatusID = reqstid;
        objreqstatus.StatusName = txt_StatusName.Text.Trim().ToUpper();
        objreqstatus.StatusDesc = txt_Desc.Text.Trim().ToUpper();
        objreqstatus.TransBy = myProfile.UserID;
        RequestStatusComponent objreqstatusComp = new RequestStatusComponent();
        int result = objreqstatusComp.AddUpdateRequestStatus(objreqstatus);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (reqstid == 0)
                lbl_Msg.Text = "RequestStatus added successfully.";
            else
                lbl_Msg.Text = "RequestStatus updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "RequestStatus Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "RequestStatus not added/updated!";
        }
    }
    private void DeleteRequestStatus(int reqstId)
    {
        //Hashtable ht = new Hashtable();
        //ht.Add("sid", reqstId);
        int result = RequestStatusDB.DeleteRequestStatus(reqstId);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "RequestStatus Deleted";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "RequestStatus already in use. Status can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "RequestStatus not Deleted";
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
        // Add new RequestStatus
        this.addupdateRequestStatus(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["StatusID"] != null)
        {
            // Update RequestStatus
            int stid = Convert.ToInt32(ViewState["StatusID"].ToString());
            this.addupdateRequestStatus(stid);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_NewReqStatus_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerHtml = "Add RequestStatus";
        this.clearData();
    }

    protected void gv_ReqStatus_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Do you want to delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;            
        }
    }
    protected void gv_ReqStatus_RowDataBound(object sender, GridViewRowEventArgs e)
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
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
            }
        }
    }
    protected void gv_ReqStatus_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_ReqStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerHtml = "Edit RequestStatus";
        ViewState["StatusID"] = gv_ReqStatus.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_StatusName.Text = gv_ReqStatus.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Desc.Text = gv_ReqStatus.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&"); ;
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_StatusName.Focus();
    }
    protected void gv_ReqStatus_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_ReqStatus.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void gv_ReqStatus_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int stid = Convert.ToInt32(gv_ReqStatus.DataKeys[e.RowIndex].Value);
        //
        this.DeleteRequestStatus(stid); 
    }
    protected void lbtn_DeleteReqStatus_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_ReqStatus.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Request Status
            int j = 0;
            RequestStatus[] objReq = new RequestStatus[arrSelectedValues.Count];

            for (int r = 0; r < gv_ReqStatus.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_ReqStatus.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objReq[j] = new RequestStatus();
                    objReq[j].StatusID = Convert.ToInt32(gv_ReqStatus.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = RequestStatusDB.RemoveRequsetStatus(objReq);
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
