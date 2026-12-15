using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.IO;


public partial class Admin_Reports_SoftwareReport : System.Web.UI.Page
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
            pnl_Print.Visible = false;
            clsDropDownList.FillDDLAll(ddl_Software, Constants.tblsoftware, "prodid", "prodname");
            clsDropDownList.FillDDL(ddl_Vendor, "VendorMaster", "VendID", "VendName");
            pnl_Print.Visible = false;
            //ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
            //this.ddl_AllItems.Focus();
        }
    }

    private void BindGridView()
    {
        StringBuilder sbCond = new StringBuilder();

        if (ddl_SoftwareStatus.SelectedIndex > 0)
        {
            if(ddl_SoftwareStatus.SelectedItem.Text == "Active Records")
            {
                sbCond.Append(" AND sa.Status=1");
            }
            else if (ddl_SoftwareStatus.SelectedItem.Text == "InActive Records")
            {
                sbCond.Append(" AND sa.Status=0");
            }
        }
        if (ddl_Software.SelectedIndex > 0)
        {
            sbCond.Append(" AND sa.prodid='" + ddl_Software.SelectedValue + "'");
        }
        if (ddl_Category.SelectedIndex > 0)
        {
            sbCond.Append(" AND sa.swtype='" + ddl_Category.SelectedValue + "'");
        }
        if (ddl_Vendor.SelectedIndex > 0)
        {
            sbCond.Append(" AND sl.vendid='" + ddl_Vendor.SelectedValue + "'");
        }
        if (txt_FromDate.Text != string.Empty)
        {
            sbCond.Append(" AND PurchDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
        }

        if (txt_ToDate.Text != string.Empty)
        {
            sbCond.Append(" AND PurchDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
        }

        
        DataSet ds = new DataSet();
        ds = SwAssetDB.GetSoftwareReportData(sbCond);//InventoryDB.GetInventoryReportData(sbCond);
        gdv_Report.DataSource = ds;
        gdv_Report.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Status.ForeColor = System.Drawing.Color.Red;
            lbl_Status.Text = "No Record Found!";
            //ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
            gdv_Report.Visible = false;
            pnl_Print.Visible = false;
        }
        else
        {
            gdv_Report.Visible = true;
            pnl_Print.Visible = true;
            lbl_Status.Text = string.Empty;
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        this.BindGridView();
    }
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=Software Report.xls";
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
    protected void gdv_Report_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gdv_Report_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
    }
}
