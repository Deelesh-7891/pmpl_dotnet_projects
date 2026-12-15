using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Text;

public partial class Admin_ViewSvcReq : System.Web.UI.Page
{
    MyProfile myProfile;
    string m_ReqType = string.Empty;
    string srid = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        ViewState["Role"] = myProfile.RoleID;
        if (myProfile == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase && myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (Request.QueryString["req"] != null)
            m_ReqType = Request.QueryString["req"].ToString();
        if (!Page.IsPostBack)
        {
            lbtn_DeleteReq.Attributes.Add("onclick", "javascript:return confirm('Do you want to delete the selected request(s)?');");
            ViewState["SortField"] = "CreatedOn";
            ViewState["SortDir"] = "DESC";//"ASC";
            this.Fill_DDLs();
            SetUserAuthentication();
            this.bindGridView();
            this.ddl_ReqStatus.Focus();
        }
    }
    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnTicketing, Constants.MiViewRequest);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewReq.Visible = false;
                //lbtn_EditReq.Visible = false;
                lbtn_DeleteReq.Visible = false;
                //lbtn_Assign.Visible = false;
                hideass.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                if (myProfile.RoleID == Constants.roleAdmin)
                {
                    lbtn_NewReq.Visible = true;
                    //lbtn_EditReq.Visible = true;
                    lbtn_DeleteReq.Visible = true;
                    //lbtn_Assign.Visible = true;
                    hideass.Visible = true;
                }
                else if (myProfile.RoleID == Constants.roleEmployee)
                {
                    lbtn_NewReq.Visible = true;
                    //lbtn_EditReq.Visible = true;
                    lbtn_DeleteReq.Visible = false;
                    //lbtn_Assign.Visible = false;
                    hideass.Visible = false;
                }
                else if (myProfile.RoleID == Constants.roleSvcEngineer)
                {
                    lbtn_NewReq.Visible = true;
                    if (m_ReqType == "ass")
                    {
                        //lbtn_EditReq.Visible = false;
                    }
                    else
                    {
                        //lbtn_EditReq.Visible = true;
                    }
                    
                    lbtn_DeleteReq.Visible = false;
                    //lbtn_Assign.Visible = false;
                    hideass.Visible = false;
                }
                else if (myProfile.RoleID == Constants.rolePurchase)
                {
                    lbtn_NewReq.Visible = true;
                    //lbtn_EditReq.Visible = true;
                    lbtn_DeleteReq.Visible = false;
                    //lbtn_Assign.Visible = false;
                    hideass.Visible = false;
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
        else
        {
            Response.Write("This page is not allowed to view.");
            Response.End();
        }
    }
    private void Fill_DDLs()
    {
        clsDropDownList.FillDDLAll(ddl_Priority, Constants.tblPriority, "PrID", "PrName");
        clsDropDownList.FillDDLAll(ddl_ReqStatus, Constants.tblStatus, "StatusID", "StatusName");
        clsDropDownList.FillDDLAll(ddl_Dept, Constants.tblDepartment, "DeptID", "DeptName");
        string sqlQry = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' ( '+ EmpCode+' )' AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
        clsDropDownList.FillDDL(ddl_SvcEngineer, sqlQry);
        clsDropDownList.FillDDLList(ddl_AssignTo, sqlQry);
        ddl_AssignTo.Items.Insert(0, new ListItem("---- Select Technician ----", "0"));
        ddl_AssignTo.SelectedIndex = 0;
    }
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        StringBuilder sbCond = new StringBuilder();
        if (m_ReqType == "my")
        {
            sbCond.Append(" AND UserID=" + myProfile.UserID);
        }
        else if (m_ReqType == "ass")
        {
            sbCond.Append(" AND AssignedTo=" + myProfile.UserID);
        }
        if (ddl_ReqStatus.SelectedIndex > 0)
        {
            sbCond.Append(" AND ReqStatusID=" + ddl_ReqStatus.SelectedValue);
        }
        if (ddl_Priority.SelectedIndex > 0)
        {
            sbCond.Append(" AND PrID=" + ddl_Priority.SelectedValue);
        }
        if (ddl_Dept.SelectedIndex > 0)
        {
            sbCond.Append(" AND DeptID=" + ddl_Dept.SelectedValue);
        }
        if (ddl_SvcEngineer.SelectedIndex > 0)
        {
            sbCond.Append(" AND AssignedTo=" + ddl_SvcEngineer.SelectedValue);
        }
        sbCond.Append(" ORDER BY " + sortExpression);
        DataSet ds = new DataSet();
        SvcRequestComponent objReqComp = new SvcRequestComponent();
        ds = objReqComp.GetSvcReqList(sbCond);
        //gv_SvcRequest1.DataSource = ds;
       // gv_SvcRequest1.DataBind();
        gv_SvcRequest.DataSource = ds;
        gv_SvcRequest.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_SvcRequest.Visible = false;
        }
        else
        {
            gv_SvcRequest.Visible = true;
            lbl_Msg.Text = string.Empty;
        }
    }
    #endregion
    protected void lbtn_Go_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }
    protected void lbtn_NewReq_Click(object sender, EventArgs e)
    {
        Response.Redirect("ServiceReq.aspx?req=n");
    }
    protected void lbtn_EditReq_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_SvcRequest.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg1.Text = "No row selected to edit request";
            return;
        }
        //
        foreach (GridViewRow row in gv_SvcRequest.Rows)
        {
            CheckBox checkbox = (CheckBox)row.FindControl("chk");

            //Check if the checkbox is checked.
            if (checkbox.Checked)
            {
                //
                 srid = gv_SvcRequest.DataKeys[row.RowIndex].Value.ToString();
                //SvcRequestDB.DeleteSvcReqData(srid);
            }
        }
        Response.Redirect("ServiceReq.aspx?srid=" + srid);
    }
    protected void lbtn_DeleteReq_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_SvcRequest.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg1.Text = "No row selected to delete request";
            return;
        }
        //
        int result = 0;
        foreach (GridViewRow row in gv_SvcRequest.Rows)
        {
            CheckBox checkbox = (CheckBox)row.FindControl("chk");
            //Check if the checkbox is checked.
            if (checkbox.Checked)
            {
                //
                string srid = gv_SvcRequest.DataKeys[row.RowIndex].Value.ToString();
                result += SvcRequestDB.DeleteSvcRequest(srid);
                if (arrSelectedValues.Count == 1)
                {
                    lbl_Msg.ForeColor = Color.Red;
                    lbl_Msg.Text = "Data could not be deleted it is in use";
                }
            }
        }
        if (result == arrSelectedValues.Count)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Selected Request(s) Deleted Successfully.";
        }
    }
    //protected void lbtn_CloseReq_Click(object sender, EventArgs e)
    //{
    //    ArrayList arrSelectedValues = gv_SvcRequest.GetSelectedItems("chk");
    //    if (arrSelectedValues == null || arrSelectedValues.Count == 0)
    //    {
    //        lbl_Msg1.Text = "No row selected to close request(s)";
    //        return;
    //    }
    //    // Check whether reqeust has been closed
    //    string srIDs = string.Empty;
    //    foreach (GridViewRow row in gv_SvcRequest.Rows)
    //    {
    //        CheckBox checkbox = (CheckBox)row.FindControl("chk");
    //        //Check if the checkbox is checked.
    //        if (checkbox.Checked)
    //        {
    //            //
    //            string srId = gv_SvcRequest.DataKeys[row.RowIndex].Value.ToString();
    //            string status = gv_SvcRequest.Rows[row.RowIndex].Cells[6].Text;
    //            if (status == Constants.closedStatus || status == Constants.resolvedStatus)
    //            {
    //                if (srIDs == string.Empty)
    //                    srIDs = srId;
    //                else
    //                    srIDs += "," + srId;
    //            }
    //        }
    //    }
    //    if (srIDs != string.Empty)
    //    {
    //        lbl_Msg1.Text = "Reqest No '" + srIDs + "' already closed/resoled";
    //        return;
    //    }
    //    //
    //}
    protected void lbtn_Assign_Click(object sender, EventArgs e)
    {
        if (ddl_AssignTo.SelectedIndex <= 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg1.Text = "Please Select Service Engineer";
            return;
        }       
        ArrayList arrSelectedValues = gv_SvcRequest.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg1.Text = "No row selected to assign request";
            return;
        }
        //
        int rowCount = 0;
        foreach (GridViewRow row in gv_SvcRequest.Rows)
        {
            CheckBox checkbox = (CheckBox)row.FindControl("chk");
            //Check if the checkbox is checked. 
            if (checkbox.Checked)
            {
                //
                string srId = gv_SvcRequest.DataKeys[row.RowIndex].Value.ToString();
                int assinedToID =Convert.ToInt32(ddl_AssignTo.SelectedValue);
                DataSet ds1 = new DataSet();
                ds1 = SvcRequestDB.GetSLAName(srId);
                string slaname = ds1.Tables[0].Rows[0]["slaname"].ToString();
                DataSet ds = new DataSet();
                if (slaname != string.Empty)
                {
                    ds = SvcRequestDB.GetRespResTime(slaname);
                    DateTime RespDueByTime = Convert.ToDateTime(ds.Tables[0].Rows[0]["RespDueByTime"]);
                    DateTime DueByTime = Convert.ToDateTime(ds.Tables[0].Rows[0]["DueByTime"]);
                    int transBy = myProfile.UserID;
                    int rowsAffected = SvcRequestDB.AssignSvcReqData(assinedToID, srId, RespDueByTime, DueByTime, transBy);
                    if (rowsAffected > 0)
                        rowCount++;
                }
                else
                {
                    lbl_Msg1.Text = "Request Can Not assigned, SLA Not Defined";
                }
            }
        }
        if (rowCount == arrSelectedValues.Count)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg1.Text = "Request assigned successfully";
        }
    }
    protected void gv_SvcRequest_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            //e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[10].Visible = false;
        }
    }
    protected void gv_SvcRequest_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_SvcRequest_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
            {
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
                
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
            {
                if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
                {
                    if (myProfile.RoleID == Constants.roleEmployee)
                    {
                        if (e.Row.Cells[6].Text.Trim() == "Open")
                        {
                            chk.Enabled = true;
                        }
                        else
                        {
                            chk.Enabled = false;
                        }
                    }
                }
            }
        }
    }
    protected void gv_SvcRequest_RowCreated1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            //e.Row.Cells[1].Visible = false;
            if (ViewState["Role"].ToString() != Constants.roleAdmin)
            {
                e.Row.Cells[0].Enabled = false;
            }
            else
            {
                e.Row.Cells[0].Visible = true;
            }
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
        }
    }
    protected void gv_SvcRequest_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[10].Text.ToLower()== Constants.openStatus.ToLower())
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFD1FF");
            }
            else if (e.Row.Cells[10].Text.ToLower() == Constants.assignedStatus.ToLower())
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#ACEAFF");                
            }
            else if (e.Row.Cells[10].Text.ToLower() == Constants.pendingStatus.ToLower())
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFF49A");
            }
            else if (e.Row.Cells[10].Text.ToLower() == Constants.resolvedStatus.ToLower())
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#A3ECB9");              
            }
            else if (e.Row.Cells[10].Text.ToLower() == Constants.respondedStatus.ToLower())
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFBA77");
            }
        }
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
            {
              chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
            }        
            
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
            {
                if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
                {
                    if (myProfile.RoleID == Constants.roleEmployee)
                    {
                        if (e.Row.Cells[6].Text.Trim() == "Open")
                        {
                            chk.Enabled = true;
                        }
                        else
                        {
                            chk.Enabled = false;
                        }
                    }
                }
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //int value=(int)DataBinder.Eval(e.Row.DataItem,e.Row.Cells[11].Text);
            if (e.Row.Cells[11].Text.ToString()=="1")
            {
                e.Row.Cells[12].BackColor = System.Drawing.Color.Green;
            }
            else if (e.Row.Cells[11].Text.ToString() == "0")
            {
                e.Row.Cells[12].BackColor = System.Drawing.Color.Red;//.ColorTranslator.FromHtml("#A3ECB9");
            }
        }

    }
    protected void gv_SvcRequest_Sorting2(object sender, GridViewSortEventArgs e)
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
    protected void gv_SvcRequest_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_SvcRequest.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_CloseReq_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
   
}
