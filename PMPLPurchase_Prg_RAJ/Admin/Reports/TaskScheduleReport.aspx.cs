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
using System.Text;
using System.IO;
using System.Collections.Generic;

public partial class Admin_Reports_TaskScheduleReport : System.Web.UI.Page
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
            txt_FromDate.Attributes.Add("readonly", "true");
            txt_ToDate.Attributes.Add("readonly", "true");
            pnl_Print.Visible = false;
            this.Fill_DDLs();
            this.Fill_Date();
            this.ddl_TaskStatus.Focus();
        }
    }
    private void bindGridView()
    {
        bool bCond = false;
        StringBuilder sbCond = new StringBuilder();
        if (ddl_TaskStatus.SelectedIndex > 0)
        {
            sbCond.Append(" AND SchStatus='" + ddl_TaskStatus.SelectedValue + "'");
        }
        if (ddl_Technician.SelectedIndex > 0)
        {
            sbCond.Append(" AND TechnicianID='" + ddl_Technician.SelectedValue + "'");
        }
        if (txt_FromDate.Text!=string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND SchStrtDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE SchStrtDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
                bCond = true;
            }
            //sbCond.Append(" AND SchStrtDate='" + txt_FromDate.Text + "'");
        }
        if (txt_ToDate.Text!=string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND SchEndDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE SchEndDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
                bCond = true;
            }
            //sbCond.Append(" AND SchEndDate='" + txt_ToDate.Text + "'");
        }
        DataSet ds =ScheduleTaskDB.GetScheduleTaskReport(sbCond);        
        gv_Schedule.DataSource = ds;
        gv_Schedule.DataBind();
        if (gv_Schedule.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Schedule.Visible = false;
            pnl_Print.Visible = false;
        }
        else
        {
            lbl_Msg.Text = string.Empty;
            gv_Schedule.Visible = true;
            pnl_Print.Visible = true;
        }
    }
    private void Fill_Date()
    {
        //img_FromDate.Attributes.Add("onclick", "displayCalendar(" + txt_FromDate.ClientID + ",'dd/mm/yyyy'," + txt_FromDate.ClientID + ")");
        //img_ToDate.Attributes.Add("onclick", "displayCalendar(" + txt_ToDate.ClientID + ",'dd/mm/yyyy'," + txt_ToDate.ClientID + ")");
    }
    private void Fill_DDLs()
    {
        string sqlQry = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'"; //"SELECT UserID AS 'ID',EmpName AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";//"SELECT UserID AS 'ID',EmpName AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
        clsDropDownList.FillDDL(ddl_Technician, sqlQry);
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        this.bindGridView();
    }
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=ScheduleTask Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter stw = new StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        form.Controls.Add(gv_Schedule);
        this.Controls.Add(form);
        form.RenderControl(htextw);
        Response.Write(stw.ToString());
        Response.End();
    }
    protected void gv_Schedule_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[5].Visible = false;
        }
    }
}
