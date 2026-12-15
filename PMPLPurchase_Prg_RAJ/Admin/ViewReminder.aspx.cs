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

public partial class Admin_ViewReminder : System.Web.UI.Page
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
            ViewState["SortField"] = "ReminderName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }
    #region method definition
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<Reminder> remlist = new List<Reminder>();
        ReminderComponent objrem = new ReminderComponent();
        remlist = objrem.GetReminderList();
        remlist.Sort(new ReminderComparer(sortExpression));
        gv_Reminder.DataSource = remlist;
        gv_Reminder.DataBind();
        if (gv_Reminder.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_Reminder.Visible = false;
        }
        else
        {
            gv_Reminder.Visible = true;
        }
    }
    private void DeleteReminder(int rmid)
    {
        int result = ReminderDB.DeleteReminder(rmid);

        this.bindGridView();
        if (result >0)
        {
            lbl_Msg.Text = "Reminder Deleted";
        }
        else
        {
            lbl_Msg.Text = "Reminder Not Deleted !";
        }
    }
    #endregion
    protected void gv_Reminder_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");            
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
    }
    protected void gv_Reminder_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);            
        }
    }
    protected void gv_Reminder_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Reminder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Reminder.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void gv_Reminder_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rmid = Convert.ToInt32(gv_Reminder.DataKeys[e.RowIndex].Value);
        //
        this.DeleteReminder(rmid);
    }
}
