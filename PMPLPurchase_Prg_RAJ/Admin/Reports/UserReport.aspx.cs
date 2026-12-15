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

public partial class Admin_Reports_UserReport : System.Web.UI.Page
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
            clsDropDownList.FillDDL(ddl_Role, Constants.tblRoleMaster, "RoleId", "RoleName");
            clsDropDownList.FillDDL(ddl_Designation, Constants.tblDesignation, "DesigId", "DesigName");
            clsDropDownList.FillDDL(ddl_Department, Constants.tblDepartment, "DeptId", "DeptName");
            clsDropDownList.FillDDL(ddl_Location, Constants.tblLocation, "LocID", "LocName");
            pnl_Print.Visible = false;                        
        }
    }

    public void bindGridView()
    {
        StringBuilder sbCond = new StringBuilder();
        if (txt_SearchName.Text.Trim()!=string.Empty)
        {
            sbCond.Append(" AND V.FullName='" + txt_SearchName.Text + "'");
        }
        if (ddl_Designation.SelectedIndex > 0)
        {
            sbCond.Append(" AND V.DesigID='" + ddl_Designation.SelectedValue + "'");
        }
        if (ddl_Department.SelectedIndex > 0)
        {
            sbCond.Append(" AND V.DeptID='" + ddl_Department.SelectedValue + "'");
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            sbCond.Append(" AND V.LocID='" + ddl_Location.SelectedValue + "'");
        }
        if (ddl_Role.SelectedIndex > 0)
        {
            sbCond.Append(" AND V.RoleID='" + ddl_Role.SelectedValue + "'");
        }
        //sbCond.Append(" order by V.FullName");
        DataSet ds = new DataSet();
        ds = UserDB.GetUserReportData(sbCond);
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

    protected void txt_SearchName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //lbl_Msg1.Text = string.Empty;
            if (txt_SearchName.Text.Trim() != string.Empty)
            {
                string[] arrVend = txt_SearchName.Text.Trim().Split('|');
                if (arrVend.Length == 2)
                {
                    txt_SearchName.Text = arrVend[0].Trim();
                   
                }
                else
                {
                  
                }
            }
            else
            {
                
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=User Report.xls";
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
}
