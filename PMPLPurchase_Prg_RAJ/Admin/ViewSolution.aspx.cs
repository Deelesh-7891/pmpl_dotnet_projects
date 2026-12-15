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

public partial class Admin_ViewSolution : System.Web.UI.Page
{
    MyProfile myProfile;
    string status = "0";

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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase && myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }  
        if (!Page.IsPostBack)
        {
            lbtn_Delete.Attributes.Add("onclick", "javascript:return confirm('Do you want to delete the selected solution(s)?');");
            this.Fill_DDL();
            SetUserAuthentication();
            if (myProfile.RoleID != Constants.roleAdmin)
            {
                status = "Approved";
            }
            ViewState["status"] = status;
            this.bindGridView(ViewState["status"].ToString(), "");
            this.ddl_Status.Focus();
            
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnKnowledegeBase, Constants.MiViewSolution);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbl_filtby.Visible = false;
                ddl_Status.Visible = false;
                lbtn_NewSolution.Visible = false;
                lbtn_Delete.Visible = false;
                ddl_Approve.Visible = false;
                lbtn_Approve.Visible = false;

                //lbtn_NewCat.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                if (myProfile.RoleID == Constants.roleAdmin)
                {
                    lbl_filtby.Visible = true;
                    ddl_Status.Visible = true;
                    lbtn_NewSolution.Visible = true;
                    lbtn_Delete.Visible = true;
                    ddl_Approve.Visible = true;
                    lbtn_Approve.Visible = true;
                }
                else if (myProfile.RoleID == Constants.roleEmployee)
                {
                    lbl_filtby.Visible = false;
                    ddl_Status.Visible = false;
                    lbtn_NewSolution.Visible = false;
                    lbtn_Delete.Visible = false;
                    ddl_Approve.Visible = false;
                    lbtn_Approve.Visible = false;

                }
                else if (myProfile.RoleID == Constants.roleSvcEngineer)
                {
                    lbl_filtby.Visible = false;
                    ddl_Status.Visible = false;
                    lbtn_NewSolution.Visible = true;
                    lbtn_Delete.Visible = false;
                    ddl_Approve.Visible = false;
                    lbtn_Approve.Visible = false;

                }
                else if (myProfile.RoleID == Constants.rolePurchase)
                {
                    lbl_filtby.Visible = false;
                    ddl_Status.Visible = false;
                    lbtn_NewSolution.Visible = false;
                    lbtn_Delete.Visible = false;
                    ddl_Approve.Visible = false;
                    lbtn_Approve.Visible = false;

                }
                else
                {
                    Response.Write("This page is not allowed to view.");
                    Response.End();
                }
                //lbtn_NewCat.Visible = true;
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
    private void Fill_DDL()
    {
        string sqlQry = "SELECT StatusCode AS 'Id',StatusName AS 'Name' FROM SolutionStatus ORDER BY ViewOrder;";
        clsDropDownList.FillDDLList(ddl_Status, sqlQry);
        ddl_Status.Items.Insert(0, new ListItem("---- All Solutions ----", "0"));
        //ddl_Status.Items.Add(new ListItem("Approve", "Approved"));
        //ddl_Status.Items.Add(new ListItem("Reject", "Rejected"));
        //ddl_Status.Items.Add(new ListItem("Pending", "Pending"));
        ddl_Approve.Items.Add(new ListItem("Approve", "Approved"));
        ddl_Approve.Items.Add(new ListItem("Reject", "Rejected"));
        ddl_Approve.Items.Add(new ListItem("Pending", "Pending"));
        ddl_Approve.Items.Insert(0, new ListItem("---- Select ----", "0"));
    }
    private void bindGridView(string status,string keysearch)
    {
        DataSet ds = new DataSet();
        ds = SolnDB.GetSolnData(status,keysearch);
        gv_Soln.DataSource = ds;
        gv_Soln.DataBind();
    }
    #endregion

    protected void ddl_Status_SelectedIndexChanged(object sender, EventArgs e)
    {
        string status = "0";
        if (ddl_Status.SelectedIndex > 0)
        {
            status = ddl_Status.SelectedValue;
        }
        ViewState["status"] = status;
        this.bindGridView(status,"");
    }
    protected void lbtn_NewSolution_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/Solution.aspx");
    }
    protected void lbtn_Delete_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Soln.GetSelectedItems("chk_Select");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            lbl_Msg.Text = "No row selected to delete solution";
            return;
        }
        int result = 0;
        // Looping through all the rows in the GridView
        foreach (GridViewRow row in gv_Soln.Rows)
        {
            CheckBox checkbox = (CheckBox)row.FindControl("chk_Select");
            //Check if the checkbox is checked.
            if (checkbox.Checked)
            {
                //
                int solId = Convert.ToInt32(gv_Soln.DataKeys[row.RowIndex].Value);
                result += SolnDB.DeleteSolnData(solId);
            }
        }
        if (result == arrSelectedValues.Count)
        {
            bindGridView("0","");
            lbl_Msg.Text = "Solution(s) deleted successfully.";
        }
    }
    protected void gv_Soln_SelectedIndexChanged(object sender, EventArgs e)
    {
        int solId = Convert.ToInt32(gv_Soln.SelectedRow.Cells[1].Text);
        Response.Redirect("~/Admin/Solution.aspx?solid=" + solId);
    }
    protected void gv_Soln_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox 
            CheckBox chk = (CheckBox)e.Row.Cells[0].FindControl("chk_SelectAll");
            chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hlnk = (HyperLink)e.Row.Cells[0].FindControl("hlnk_Title");
            if (hlnk != null)
            {
                string solId = e.Row.Cells[1].Text;
                hlnk.NavigateUrl = "~/Admin/Solution.aspx?solid=" + solId;
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[7].Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                if (myProfile.RoleID == Constants.roleAdmin)
                {
                    e.Row.Cells[7].Visible = true;
                }
                else if (myProfile.RoleID == Constants.roleEmployee)
                {
                    e.Row.Cells[7].Visible = false;
                }
                else if (myProfile.RoleID == Constants.roleSvcEngineer)
                {
                    e.Row.Cells[7].Visible = false;
                }
                else if (myProfile.RoleID == Constants.rolePurchase)
                {
                    e.Row.Cells[7].Visible = false;
                }
                else
                {
                    Response.Write("This page is not allowed to view.");
                    Response.End();
                }
            }
        }
    }
    protected void lbtn_Approve_Click1(object sender, EventArgs e)
    {
        if (ddl_Approve.SelectedIndex <= 0)
        {
            lbl_Msg.Text = "Please Select Approve/Reject";
            return;
        }
        ArrayList arrSelectedValues = gv_Soln.GetSelectedItems("chk_Select");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            lbl_Msg.Text = "No row selected to approve solution";
            return;
        }
        // Submit Approval
        int rowCount = 0;
        foreach (GridViewRow row in gv_Soln.Rows)
        {
            CheckBox chkbox = (CheckBox)row.Cells[0].FindControl("chk_Select");
            //Check if the checkbox is checked.
            if (chkbox != null && chkbox.Checked)
            {
                //
                int solId = Convert.ToInt32(gv_Soln.DataKeys[row.RowIndex].Value);
                string status = ddl_Approve.SelectedValue;
                int transBy = myProfile.UserID;
                int rowsAffected = SolnDB.ApproveSolnData(status, solId, transBy);
                if (rowsAffected > 0)
                    rowCount++;
            }
        }
        if (rowCount == arrSelectedValues.Count)
        {
            this.bindGridView("0","");
            lbl_Msg.Text = "Solution approval submitted successfully.";
        }
    }
    protected void gv_Soln_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
        }
    }
    protected void gv_Soln_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Soln.PageIndex = e.NewPageIndex;
        bindGridView(ViewState["status"].ToString(), "");
      
    }
    protected void lbtn_Go_Click(object sender, EventArgs e)
    {
        string status = "0";
        if (myProfile.RoleID != Constants.roleAdmin)
        {
            status = "Approved";
        }
        if (ddl_Status.SelectedIndex > 0)
        {
            status = ddl_Status.SelectedValue;
        }
        this.bindGridView(status, txt_keyword.Text.Trim());
    }
}
