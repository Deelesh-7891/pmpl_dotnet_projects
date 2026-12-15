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

public partial class Admin_Reports_AMCHistory : System.Web.UI.Page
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
            //this.ddl_TaskStatus.Focus();
        }
    }
    private void Fill_Date()
    {
        //img_FromDate.Attributes.Add("onclick", "displayCalendar(" + txt_FromDate.ClientID + ",'dd/mm/yyyy'," + txt_FromDate.ClientID + ")");
        //img_ToDate.Attributes.Add("onclick", "displayCalendar(" + txt_ToDate.ClientID + ",'dd/mm/yyyy'," + txt_ToDate.ClientID + ")");
    }
    private void Fill_DDLs()
    {
        string sqlQry = "SELECT DISTINCT AMC_CODE AS 'ID',AMC_CODE AS 'Name' FROM AMC_History";
        clsDropDownList.FillDDL(ddl_AMCCode, sqlQry);
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        bindGridView();
    }
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=AMCHistory Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter stw = new StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        form.Controls.Add(gdv_Report);
        this.Controls.Add(form);
        form.RenderControl(htextw);
        Response.Write(stw.ToString());
        Response.End();
    }
    private void bindGridView()
    {        
        StringBuilder sbCond = new StringBuilder();
        if (ddl_AMCCode.SelectedIndex > 0)
        {
            sbCond.Append(" AND AMC_CODE='" + ddl_AMCCode.SelectedValue + "'");
        }
        if (txt_FromDate.Text != string.Empty)
        {
            sbCond.Append(" AND AMC_From>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
            
        }
        if (txt_ToDate.Text != string.Empty)
        {
                sbCond.Append(" AND AMC_To<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
        }
        DataSet ds = AMCDB.GetAmcHistoryReport(sbCond);
        gdv_Report.DataSource = ds;
        gdv_Report.DataBind();
        if (gdv_Report.Rows.Count == 0)
        {
            lbl_Status.ForeColor = System.Drawing.Color.Red;
            lbl_Status.Text = "No Record Found!";
            gdv_Report.Visible = false;
            pnl_Print.Visible = false;
        }
        else
        {
            lbl_Status.Text = string.Empty;
            gdv_Report.Visible = true;
            pnl_Print.Visible = true;
        }
    }
    protected void gdv_Report_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[0].Visible = false;
        }
    
    }
}
