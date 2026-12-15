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

public partial class Admin_Reports_SystemReport : System.Web.UI.Page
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
            clsDropDownList.FillDDLAll(ddl_SysType, Constants.tblSystemType, "TypeID", "TypeDesc");
            clsDropDownList.FillDDLAll(ddl_Location, Constants.tblLocation, "LocID", "LocName");
            clsDropDownList.FillDDLAll(ddl_Dept, Constants.tblDepartment, "DeptID", "DeptName");
            //clsDropDownList.FillDDLAll(ddl_Store, Constants.tblStore, "StoreID", "StoreName");
           
            pnl_Print.Visible = false;
            //this.ddl_SysType.Focus();
            ddl_ReportType.Focus();
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }   
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=System Type Report.xls";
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
    public void bindGridView()
    {
        StringBuilder sbCond = new StringBuilder();
        int rtype = Convert.ToInt32(ddl_ReportType.SelectedValue);
        if (ddl_SysType.SelectedIndex > 0)
        {
            sbCond.Append(" AND SH.SystemType='" + ddl_SysType.SelectedValue + "'");
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            sbCond.Append(" AND SH.LocID='" + ddl_Location.SelectedValue + "'");
        }       
        //if (ddl_Store.SelectedIndex > 0)
        //{
        //    sbCond.Append(" AND SC.StoreID='" + ddl_Store.SelectedValue + "'");
        //}
        if (rtype == 0)
        {
            if (ddl_Dept.SelectedIndex > 0)
            {
                sbCond.Append(" AND SA.DeptID='" + ddl_Dept.SelectedValue + "'");
            }
        }
        
        DataSet ds = new DataSet();
        
        if (rtype == 0)
        {
            sbCond.Append(" AND SA.Status=1 ");
        }

        ds =NewSystemDB.GetSystemReportData(sbCond,rtype);

        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            string strSysID = string.Empty;
            string strSysType = string.Empty;
            string strAssigTo = string.Empty;
            string strDept = string.Empty;
            string strLoc = string.Empty;
            string strStore = string.Empty;
            string strConfig = string.Empty;
            int n = 0;
            int row = 1;
            int rowIndex = 1;
            for (int r = 0; r < ds.Tables[0].Rows.Count; r++)
            {
                if (strSysID == ds.Tables[0].Rows[r][1].ToString())
                {
                    ds.Tables[0].Rows[r][1] = string.Empty;
                    ds.Tables[0].Rows[r][0] = string.Empty;
                    //row++;
                    if (strSysType == ds.Tables[0].Rows[r][2].ToString())
                    {
                        ds.Tables[0].Rows[r][2] = string.Empty;
                        //row++;
                        if (strAssigTo == ds.Tables[0].Rows[r][10].ToString())
                        {
                            ds.Tables[0].Rows[r][10] = string.Empty;
                            //row++;
                            if (strDept == ds.Tables[0].Rows[r][11].ToString())
                            {
                                ds.Tables[0].Rows[r][11] = string.Empty;
                                //row++;
                                if (strLoc == ds.Tables[0].Rows[r][8].ToString())
                                {
                                    ds.Tables[0].Rows[r][8] = string.Empty;
                                    //row++;
                                    if (strStore == ds.Tables[0].Rows[r][9].ToString())
                                    {
                                        ds.Tables[0].Rows[r][9] = string.Empty;
                                        //row++;
                                        if (strConfig == ds.Tables[0].Rows[r][12].ToString())
                                        {
                                            ds.Tables[0].Rows[r][12] = string.Empty;
                                            row++;
                                        }
                                        else
                                        {
                                            strSysID = ds.Tables[0].Rows[r][1].ToString();
                                            strSysType = ds.Tables[0].Rows[r][2].ToString();
                                            strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                                            strDept = ds.Tables[0].Rows[r][11].ToString();
                                            strLoc = ds.Tables[0].Rows[r][8].ToString();
                                            strStore = ds.Tables[0].Rows[r][9].ToString();
                                            strConfig = ds.Tables[0].Rows[r][12].ToString();
                                            n++;
                                            ds.Tables[0].Rows[r][0]=n.ToString();
                                            row = 1;
                                        }
                                    }
                                    else
                                    {
                                        strSysID = ds.Tables[0].Rows[r][1].ToString();
                                        strSysType = ds.Tables[0].Rows[r][2].ToString();
                                        strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                                        strDept = ds.Tables[0].Rows[r][11].ToString();
                                        strLoc = ds.Tables[0].Rows[r][8].ToString();
                                        strStore = ds.Tables[0].Rows[r][9].ToString();
                                        strConfig = ds.Tables[0].Rows[r][12].ToString();
                                        n++;
                                        ds.Tables[0].Rows[r][0] = n.ToString();
                                        row = 1;
                                        //strSysID = ds.Tables[0].Rows[r][0].ToString();
                                        //strSysType = ds.Tables[0].Rows[r][1].ToString();
                                        //strAssigTo = ds.Tables[0].Rows[r][9].ToString();
                                        //strDept = ds.Tables[0].Rows[r][10].ToString();
                                        //strLoc = ds.Tables[0].Rows[r][7].ToString();
                                        //strStore = ds.Tables[0].Rows[r][8].ToString();
                                        //strConfig = ds.Tables[0].Rows[r][11].ToString();

                                        //n++;
                                        //ds.Tables[0].Rows[r][12] = n.ToString();
                                        //row = 1;
                                    }
                                }
                                else
                                {
                                    strSysID = ds.Tables[0].Rows[r][1].ToString();
                                    strSysType = ds.Tables[0].Rows[r][2].ToString();
                                    strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                                    strDept = ds.Tables[0].Rows[r][11].ToString();
                                    strLoc = ds.Tables[0].Rows[r][8].ToString();
                                    strStore = ds.Tables[0].Rows[r][9].ToString();
                                    strConfig = ds.Tables[0].Rows[r][12].ToString();
                                    n++;
                                    ds.Tables[0].Rows[r][0] = n.ToString();
                                    row = 1;
                                    //strSysID = ds.Tables[0].Rows[r][0].ToString();
                                    //strSysType = ds.Tables[0].Rows[r][1].ToString();
                                    //strAssigTo = ds.Tables[0].Rows[r][9].ToString();
                                    //strDept = ds.Tables[0].Rows[r][10].ToString();
                                    //strLoc = ds.Tables[0].Rows[r][7].ToString();
                                    //strStore = ds.Tables[0].Rows[r][8].ToString();
                                    //strConfig = ds.Tables[0].Rows[r][11].ToString();

                                    //n++;
                                    //ds.Tables[0].Rows[r][12] = n.ToString();
                                    //row = 1;
                                }
                            }
                            else
                            {
                                strSysID = ds.Tables[0].Rows[r][1].ToString();
                                strSysType = ds.Tables[0].Rows[r][2].ToString();
                                strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                                strDept = ds.Tables[0].Rows[r][11].ToString();
                                strLoc = ds.Tables[0].Rows[r][8].ToString();
                                strStore = ds.Tables[0].Rows[r][9].ToString();
                                strConfig = ds.Tables[0].Rows[r][12].ToString();
                                n++;
                                ds.Tables[0].Rows[r][0] = n.ToString();
                                row = 1;
                                //strSysID = ds.Tables[0].Rows[r][0].ToString();
                                //strSysType = ds.Tables[0].Rows[r][1].ToString();
                                //strAssigTo = ds.Tables[0].Rows[r][9].ToString();
                                //strDept = ds.Tables[0].Rows[r][10].ToString();
                                //strLoc = ds.Tables[0].Rows[r][7].ToString();
                                //strStore = ds.Tables[0].Rows[r][8].ToString();
                                //strConfig = ds.Tables[0].Rows[r][11].ToString();

                                //n++;
                                //ds.Tables[0].Rows[r][12] = n.ToString();
                                //row = 1;
                            }
                            
                        }
                        else
                        {
                            strSysID = ds.Tables[0].Rows[r][1].ToString();
                            strSysType = ds.Tables[0].Rows[r][2].ToString();
                            strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                            strDept = ds.Tables[0].Rows[r][11].ToString();
                            strLoc = ds.Tables[0].Rows[r][8].ToString();
                            strStore = ds.Tables[0].Rows[r][9].ToString();
                            strConfig = ds.Tables[0].Rows[r][12].ToString();
                            n++;
                            ds.Tables[0].Rows[r][0] = n.ToString();
                            row = 1;
                            //strSysID = ds.Tables[0].Rows[r][0].ToString();
                            //strSysType = ds.Tables[0].Rows[r][1].ToString();
                            //strAssigTo = ds.Tables[0].Rows[r][9].ToString();
                            //strDept = ds.Tables[0].Rows[r][10].ToString();
                            //strLoc = ds.Tables[0].Rows[r][7].ToString();
                            //strStore = ds.Tables[0].Rows[r][8].ToString();
                            //strConfig = ds.Tables[0].Rows[r][11].ToString();

                            //n++;
                            //ds.Tables[0].Rows[r][12] = n.ToString();
                            //row = 1;
                        }
                    }
                    else
                    {
                        strSysID = ds.Tables[0].Rows[r][1].ToString();
                        strSysType = ds.Tables[0].Rows[r][2].ToString();
                        strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                        strDept = ds.Tables[0].Rows[r][11].ToString();
                        strLoc = ds.Tables[0].Rows[r][8].ToString();
                        strStore = ds.Tables[0].Rows[r][9].ToString();
                        strConfig = ds.Tables[0].Rows[r][12].ToString();
                        n++;
                        ds.Tables[0].Rows[r][0] = n.ToString();
                        row = 1;
                        //strSysID = ds.Tables[0].Rows[r][0].ToString();
                        //strSysType = ds.Tables[0].Rows[r][1].ToString();
                        //strAssigTo = ds.Tables[0].Rows[r][9].ToString();
                        //strDept = ds.Tables[0].Rows[r][10].ToString();
                        //strLoc = ds.Tables[0].Rows[r][7].ToString();
                        //strStore = ds.Tables[0].Rows[r][8].ToString();
                        //strConfig = ds.Tables[0].Rows[r][11].ToString();

                        //n++;
                        //ds.Tables[0].Rows[r][12] = n.ToString();
                        //row = 1;
                    }
                }
                else
                {
                    strSysID = ds.Tables[0].Rows[r][1].ToString();
                    strSysType = ds.Tables[0].Rows[r][2].ToString();
                    strAssigTo = ds.Tables[0].Rows[r][10].ToString();
                    strDept = ds.Tables[0].Rows[r][11].ToString();
                    strLoc = ds.Tables[0].Rows[r][8].ToString();
                    strStore = ds.Tables[0].Rows[r][9].ToString();
                    strConfig = ds.Tables[0].Rows[r][12].ToString();
                    n++;
                    ds.Tables[0].Rows[r][0] = n.ToString();
                    row = 1;
                    //strSysID = ds.Tables[0].Rows[r][0].ToString();
                    //strSysType = ds.Tables[0].Rows[r][1].ToString();
                    //strAssigTo = ds.Tables[0].Rows[r][9].ToString();
                    //strDept = ds.Tables[0].Rows[r][10].ToString();
                    //strLoc = ds.Tables[0].Rows[r][7].ToString();
                    //strStore = ds.Tables[0].Rows[r][8].ToString();
                    //strConfig = ds.Tables[0].Rows[r][11].ToString();

                    //n++;
                    //ds.Tables[0].Rows[r][12] = n.ToString();
                    //row = 1;
                }
                rowIndex++;
            }
            gdv_Report.DataSource = ds;
            gdv_Report.DataBind();
            lbl_Status.Text = string.Empty;
            pnl_Print.Visible = true;
            gdv_Report.Visible = true;
        }
        else
        {
            gdv_Report.DataSource = null;
            gdv_Report.DataBind();
            lbl_Status.Text = "No Record Found";
            pnl_Print.Visible = false;
            gdv_Report.Visible = false;
        }


        //gdv_Report.DataSource = ds;
        //gdv_Report.DataBind();
        //if (ds.Tables[0].Rows.Count == 0)
        //{
        //    lbl_Status.ForeColor = System.Drawing.Color.Red;
        //    lbl_Status.Text = "No Record Found!";
        //    gdv_Report.Visible = false;
        //    pnl_Print.Visible = false;
        //}
        //else
        //{
        //    lbl_Status.Text = string.Empty;
        //    gdv_Report.Visible = true;
        //    pnl_Print.Visible = true;
        //}
    }
    //protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    ddl_Store.Items.Clear();
    //    if (ddl_Location.SelectedIndex > 0)
    //    {
    //        string sqlQry = "SELECT StoreID AS 'ID',StoreName AS 'Name' FROM StoreMaster WHERE LocID='" + ddl_Location.SelectedValue + "'";
    //        clsDropDownList.FillDDL(ddl_Store, sqlQry);
    //    }
    //        ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));    
        
    //}
    protected void gdv_Report_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToInt32(ddl_ReportType.SelectedValue) == 0)
            {
                e.Row.Cells[8].Visible = true;
                e.Row.Cells[9].Visible = true;
            }
            else
            {
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
            }

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            if (Convert.ToInt32(ddl_ReportType.SelectedValue) == 0)
            {
                e.Row.Cells[8].Visible = true;
                e.Row.Cells[9].Visible = true;
            }
            else
            {
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
            }
        }
    }
}
