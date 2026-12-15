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

public partial class Admin_ViewSchedule : System.Web.UI.Page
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
            ViewState["SortField"] = "TaskTitle";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
            this.hln_NewSchedule.Focus();
            if (myProfile.RoleID != Constants.roleAdmin)
            {
                hln_NewSchedule.Visible = false;
            }
            else
            {
                hln_NewSchedule.Visible = true;
            }
        }
    }

    #region method definition
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<ScheduleTask> schlist = new List<ScheduleTask>();
        ScheduleTaskComponent objsch = new ScheduleTaskComponent();
        schlist = objsch.GetScheduleTaskList(myProfile.RoleID,myProfile.UserID);
        schlist.Sort(new ScheduleTaskComparer(sortExpression));
        gv_Schedule.DataSource = schlist;
        gv_Schedule.DataBind();
        if (gv_Schedule.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Schedule.Visible = false;
        }
        else
        {
            gv_Schedule.Visible = true;
        }
    }
    private void DeleteSchedule(int schid)
    {
        int result = ScheduleTaskDB.DeleteSchedular(schid);

        this.bindGridView();
        if (result > 0)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Schedule Deleted";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Schedule Not Deleted !";
        }
    }
    #endregion
    protected void gv_Schedule_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[9].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_Schedule_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_Schedule_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Schedule_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int schid = Convert.ToInt32(gv_Schedule.DataKeys[e.RowIndex].Value);
        //
        this.DeleteSchedule(schid);
    }
    protected void gv_Schedule_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Schedule.PageIndex =e.NewPageIndex;
        this.bindGridView();
    }
}
