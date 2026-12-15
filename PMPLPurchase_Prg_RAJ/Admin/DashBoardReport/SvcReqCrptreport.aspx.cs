using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.IO;
using CrystalDecisions.Shared;

public partial class Admin_DashBoardReport_SvcReqCrptreport : System.Web.UI.Page
{
    MyProfile myProfile;
    static int flag = 0;
    string ShowLabel = string.Empty;
    StringBuilder sbCond1 = new StringBuilder();
    StringBuilder sbCond2 = new StringBuilder();

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["My_Profile"] == null)
        //{
        //    Response.Redirect("~/Login.aspx");
        //}
        //myProfile = (MyProfile)Session["My_Profile"];
        //if (myProfile == null)
        //{
        //    Response.Redirect("~/Login.aspx");
        //}
        //if (myProfile.RoleID != Constants.roleAdmin)
        //{
        //    Response.Redirect("~/Login.aspx");
        //}
        if (!Page.IsPostBack)
        {
            ViewState["flag"] = 0;
            string sqlQry_req = "SELECT (empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' ( '+ EmpCode+' )' AS 'Name' FROM UserMaster order by [Name]";
            clsDropDownList.FillDDL(ddl_Requester, sqlQry_req);
            clsDropDownList.FillDDLAll(ddl_Category, Constants.tblCategory, "CatID", "Category");
            clsDropDownList.FillDDLAll(ddl_Priority, Constants.tblPriority, "PrID", "PrName");
            clsDropDownList.FillDDLAll(ddl_Location, Constants.tblLocation, "LocID", "LocName");
            clsDropDownList.FillDDLAll(ddl_Status, Constants.tblStatus, "StatusID", "StatusName");

            DateTime mnthlastDate;
            int year = DateTime.Today.Year;
            int month = DateTime.Today.Month;
            //string mnm = DateTime.Today.ToString("MMMM");
            int day = 27;
            do
            {
                day++;
                DateTime dtTemp = new DateTime(year, month, day);
                dtTemp = dtTemp.AddDays(1);
                month = dtTemp.Month;
                // day = dtTemp.Day;
            } while (day < 31 && month == DateTime.Today.Month);
            mnthlastDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, day);
            //txt_FromDate.Text = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("dd/MM/yyyy");
            //txt_ToDate.Text = mnthlastDate.ToString("dd/MM/yyyy");

            img_FromDate.Attributes.Add("onclick", "displayCalendar(" + txt_FromDate.ClientID + ",'dd/mm/yyyy'," + txt_FromDate.ClientID + ")");
            img_ToDate.Attributes.Add("onclick", "displayCalendar(" + txt_ToDate.ClientID + ",'dd/mm/yyyy'," + txt_ToDate.ClientID + ")");
            string sqlQry = "SELECT (empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' ( '+ EmpCode+' )' AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'"; //"SELECT UserID AS 'ID',EmpName AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
            clsDropDownList.FillDDL(ddl_SvcEngg, sqlQry);
            ddl_Store.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---- Select ----", "0")); 
            txt_FromDate.Attributes.Add("readOnly", "true");
            txt_ToDate.Attributes.Add("readonly", "true");
            //pnl_Print.Visible = false;
            //divlb.Visible = false;
        }

        if (Convert.ToInt32(ViewState["flag"]) == 1)
        {
            ShowReport();
          
            //flag = 0;
        }
    }
    private void ShowLabelValue()
    {
        // Category
        if (ddl_Category.SelectedIndex > 0)
        {
            sbCond1.Append("  CATEGORY : " + ddl_Category.SelectedItem.Text + "");
         
        }
        // Status
        if (ddl_Status.SelectedIndex > 0)
        {
            sbCond1.Append("   STATUS : " + ddl_Status.SelectedItem.Text + "");
          
        }
        // Priority
        if (ddl_Priority.SelectedIndex > 0)
        {
            sbCond1.Append("  PRIORITY : " + ddl_Priority.SelectedItem.Text + "");

        }
        // Service Engg.
        if (ddl_SvcEngg.SelectedIndex > 0)
        {
            sbCond1.Append("   SERVICE ENGG. : " + ddl_SvcEngg.SelectedItem.Text + "");

        }
        // requester
        if (ddl_Requester.SelectedIndex > 0)
        {
            sbCond1.Append("   REQUESTER : " + ddl_Requester.SelectedItem.Text + "");

        }
        // Location
        if (ddl_Location.SelectedIndex > 0)
        {
            sbCond1.Append("   LOCATION : " + ddl_Location.SelectedItem.Text + "");

        }
        //Store
        if (ddl_Store.SelectedIndex > 0)
        {
            sbCond1.Append("   STORE : " + ddl_Store.SelectedItem.Text + "");

        }
        // From date
        if (txt_FromDate.Text != string.Empty)
        {
            DateTime dtFrom = Convert.ToDateTime(Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text));
            sbCond2.Append(dtFrom.ToString("MMM-yyyy"));

        }
        // To date
        if (txt_ToDate.Text != string.Empty)
        {
            DateTime dtTo = Convert.ToDateTime(Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text));
            sbCond2.Append(" to " + dtTo.ToString("MMM-yyyy"));
        }
        ViewState["A1"] = sbCond1;
        ViewState["A2"] = sbCond2;
        //if (ddl_Priority.SelectedIndex > 0)
        //{
        //    //trpr.Visible = true;
        //    //lbl_Pr_val.Text = ddl_Priority.SelectedItem.Text;
        //    //ViewState["A3"] = lbl_Pr_hd.Text + lbl_Pr_val.Text;
        //}
        //else
        //{
        //    //            trpr.Visible = false;
        //}
        //if (ddl_SvcEngg.SelectedIndex > 0)
        //{
        //    //trsreng.Visible = true;
        //    //lbl_SrEng_val.Text = ddl_SvcEngg.SelectedItem.Text;
        //    //ViewState["A4"] = lbl_SrEng_hd.Text + lbl_SrEng_val.Text;
        //}
        //else
        //{
        //    //            trsreng.Visible = false;
        //}
        //if (ddl_Requester.SelectedIndex > 0)
        //{
        //    //trreq.Visible = true;
        //    //lbl_Req_val.Text = ddl_Requester.SelectedItem.Text;
        //    //ViewState["A5"] = lbl_Req_hd.Text + lbl_Req_val.Text;
        //}
        //else
        //{
        //    trreq.Visible = false;
        //}
        //if (ddl_Location.SelectedIndex > 0)
        //{
        //    //trloc.Visible = true;
        //    //lbl_Loc_val.Text = ddl_Location.SelectedItem.Text;
        //    //ViewState["A6"] = lbl_Loc_hd.Text + lbl_Loc_val.Text;
        //}
        //else
        //{
        //    trloc.Visible = false;
        //}
        //if (ddl_Store.SelectedIndex > 0)
        //{
        //    //trstr.Visible = true;
        //    //lbl_Str_val.Text = ddl_Store.SelectedItem.Text;
        //    //ViewState["A7"] = lbl_Str_hd.Text + lbl_Str_val.Text;
        //}
        //else
        //{
        //    trstr.Visible = false;
        //}
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        ShowLabelValue();
        ShowReport();
        //pnl_Print.Visible = true;
        //divlb.Visible = true;        
        ViewState["flag"] = 1;
    }
    protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Store.Items.Clear();
        if (ddl_Location.SelectedIndex > 0)
        {
            this.bindStoreDDL();
        }
        ddl_Store.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---- Select ----", "0"));      
    }
    private void bindStoreDDL()
    {
        DataSet dsStore = new DataSet();
        int locId = Convert.ToInt32(ddl_Location.SelectedValue);
        dsStore = InventoryDB.GetStoreList(locId);
        if (dsStore != null && dsStore.Tables[0].Rows.Count > 0)
        {
            ddl_Store.DataSource = dsStore;
            ddl_Store.DataTextField = "StoreName";
            ddl_Store.DataValueField = "StoreID";
            ddl_Store.DataBind();
        }
    }
    private void ShowReport()
    {
        //string sortExpression = ViewState["SortField"].ToString();
        //if (ViewState["SortDir"].ToString() == "DESC")
        //    sortExpression += " DESC";
        bool bCond = false;
        StringBuilder sbCond = new StringBuilder();
        if (ddl_Status.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" WHERE S.ReqStatusName='" + ddl_Status.SelectedItem + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.ReqStatusName='" + ddl_Status.SelectedItem + "'");
                bCond = true;
            }

        }
        if (ddl_Category.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.CatID='" + ddl_Category.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.CatID='" + ddl_Category.SelectedValue + "'");
                bCond = true;
            }
        }
        //if (ddl_Level.SelectedIndex>0)
        //{
        //    if (bCond)
        //    {
        //        sbCond.Append(" AND S.LevelID='" + ddl_Level.SelectedValue + "'");
        //    }
        //    else
        //    {
        //        sbCond.Append(" WHERE S.LevelID='" + ddl_Level.SelectedValue + "'");
        //        bCond = true;
        //    }
        //}
        if (ddl_Priority.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.PrID='" + ddl_Priority.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.PrID='" + ddl_Priority.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_SvcEngg.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.AssignedToName='" + ddl_SvcEngg.SelectedValue.ToString() + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.AssignedToName='" + ddl_SvcEngg.SelectedValue.ToString() + "'");
                bCond = true;
            }
        }
        if (ddl_Requester.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.RequesterName='" + ddl_Requester.SelectedValue.ToString() + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.RequesterName='" + ddl_Requester.SelectedValue.ToString() + "'");
                bCond = true;
            }
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND L.LocID='" + ddl_Location.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE L.LocID='" + ddl_Location.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_Store.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND ST.StoreID='" + ddl_Store.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE ST.StoreID='" + ddl_Store.SelectedValue + "'");
                bCond = true;
            }
        }
        if (txt_FromDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.CreatedON>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.CreatedON>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        if (txt_ToDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.CreatedON<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.CreatedON<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        //sbCond.Append(" ORDER BY ");
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        dt = SvcRequestDB.GetSvcReportcrptData(sbCond).Tables[0];
        ReportDocument rpt = new ReportDocument();    
        if (lrbtn_graph.SelectedItem.Text == "PieChart")
        {
            #region commneted code
            //if (ddl_Report.SelectedItem.ToString() == "Ticketing Report")
            //{
            //    rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreport.rpt"));
            //    //CrystalReportViewer1.RefreshReport();
            //    //ParameterFields paramFields = new ParameterFields();
            //    //ParameterField pfItem = new ParameterField();
            //    //pfItem.ParameterFieldName = "SRID"; //ReqStatusName is Crystal Report Parameter name.
            //    //ParameterDiscreteValue dcItem = new ParameterDiscreteValue();
            //    ////dcItem.Value = ddl_Priority.SelectedValue;
            //    //pfItem.CurrentValues.Add(dcItem);

            //    //pfItem = new ParameterField();
            //    //pfItem.ParameterFieldName = "AssinedToName"; //ReqStatusName is Crystal Report Parameter name.
            //    //dcItem = new ParameterDiscreteValue();
            //    ////dcItem.Value = ddl_Priority.SelectedValue;
            //    //pfItem.CurrentValues.Add(dcItem);

            //    //pfItem = new ParameterField();
            //    //pfItem.ParameterFieldName = "ReqStatusName"; //ReqStatusName is Crystal Report Parameter name.
            //    //dcItem = new ParameterDiscreteValue();
            //    ////dcItem.Value = ddl_Priority.SelectedValue;
            //    //pfItem.CurrentValues.Add(dcItem);

            //    //paramFields.Add(pfItem);
            //    //CrystalReportViewer1.ParameterFieldInfo = paramFields;
            //}

            //rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreport.rpt"));
            //rpt.SetDataSource(dt);
            //CrystalReportViewer1.ReportSource = rpt;
            //CrystalReportViewer1.DataBind();
            #endregion
            if (ddl_Report.SelectedValue == "Ticketing Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreport.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Service Request(Location)")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/LocationWiseReqReport.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Issue Type")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/IssueTypeReport.rpt"));
            }
            else if (ddl_Report.SelectedValue == "PriorityWiseReport")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PriortyWisePieReport.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Requester Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/requesterWiseTickets.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Service Engg. Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/ServiceEnggwiseReport.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Store Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/StoreWiseReport.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Performance Summary Status")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PerformanceSummaryStausPie.rpt"));
            }
        }
        else if (lrbtn_graph.SelectedItem.Text == "BarGraph")
        {
            if (ddl_Report.SelectedValue == "Ticketing Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreportBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Service Request(Location)")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/LocationWiseReqReportBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Issue Type")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/IssueTypeReportBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "PriorityWiseReport")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PriorityWiseTicketsBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Requester Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/requesterWiseTicketsBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Service Engg. Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/ServiceEnggwiseReportBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Store Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/StoreWiseReportBar.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Performance Summary Status")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PerformanceSummaryStatusBar.rpt"));
            }
        }
        else if (lrbtn_graph.SelectedItem.Text == "LineGraph")
        {
            if (ddl_Report.SelectedValue == "Ticketing Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreportLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Service Request(Location)")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/LocationWiseReqReportLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Issue Type")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/IssueTypeReportLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "PriorityWiseReport")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PriorityWiseTicketsLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Requester Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/requesterWiseTicketsLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Service Engg. Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/ServiceEnggwiseReportLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Store Wise Report")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/StoreWiseReportLine.rpt"));
            }
            else if (ddl_Report.SelectedValue == "Performance Summary Status")
            {
                rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PerformanceSummaryStatusLine.rpt"));
            }
        }

        rpt.SetDataSource(dt);
        if (ViewState["A1"] != null)
        {
            ((TextObject)rpt.ReportDefinition.ReportObjects["a1"]).Text = ViewState["A1"].ToString();
        }
        if (ViewState["A2"] != null)
        {
            ((TextObject)rpt.ReportDefinition.ReportObjects["a2"]).Text = ViewState["A2"].ToString();
        }        
        CrystalReportViewer1.ReportSource = rpt;
        CrystalReportViewer1.DataBind();
    }
    protected void Imgbtn_pdf_Click(object sender, ImageClickEventArgs e)
    {
        bool bCond = false;
        StringBuilder sbCond = new StringBuilder();
        if (ddl_Status.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" WHERE S.ReqStatusName='" + ddl_Status.SelectedItem + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.ReqStatusName='" + ddl_Status.SelectedItem + "'");
                bCond = true;
            }

        }
        if (ddl_Category.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.CatID='" + ddl_Category.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.CatID='" + ddl_Category.SelectedValue + "'");
                bCond = true;
            }
        }
        //if (ddl_Level.SelectedIndex>0)
        //{
        //    if (bCond)
        //    {
        //        sbCond.Append(" AND S.LevelID='" + ddl_Level.SelectedValue + "'");
        //    }
        //    else
        //    {
        //        sbCond.Append(" WHERE S.LevelID='" + ddl_Level.SelectedValue + "'");
        //        bCond = true;
        //    }
        //}
        if (ddl_Priority.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.PrID='" + ddl_Priority.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.PrID='" + ddl_Priority.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_SvcEngg.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.AssignedToName='" + ddl_SvcEngg.SelectedValue.ToString() + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.AssignedToName='" + ddl_SvcEngg.SelectedValue.ToString() + "'");
                bCond = true;
            }
        }
        if (ddl_Requester.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.RequesterName='" + ddl_Requester.SelectedValue.ToString() + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.RequesterName='" + ddl_Requester.SelectedValue.ToString() + "'");
                bCond = true;
            }
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND L.LocID='" + ddl_Location.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE L.LocID='" + ddl_Location.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_Store.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND ST.StoreID='" + ddl_Store.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE ST.StoreID='" + ddl_Store.SelectedValue + "'");
                bCond = true;
            }
        }
        if (txt_FromDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.CreatedON>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.CreatedON>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        if (txt_ToDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND S.CreatedON<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE S.CreatedON<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        //sbCond.Append(" ORDER BY ");
        DataSet ds = new DataSet();
        ds = SvcRequestDB.GetSvcReportcrptData(sbCond);
        ReportDocument rpt = new ReportDocument();
        if (ddl_Report.SelectedValue == "Ticketing Report")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreport.rpt"));
        }
        else if (ddl_Report.SelectedValue == "Service Request(Location)")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/LocationWiseReqReport.rpt"));
        }
        else if (ddl_Report.SelectedValue == "Issue Type")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/IssueTypeReport.rpt"));
        }
        else if (ddl_Report.SelectedValue == "PriorityWiseReport")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PriorityWiseTickets.rpt"));
        }
        else if (ddl_Report.SelectedValue == "Requester Wise Report")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/requesterWiseTickets.rpt"));
        }
        else if (ddl_Report.SelectedValue == "Service Engg. Wise Report")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/ServiceEnggwiseReport.rpt"));
        }
        else if (ddl_Report.SelectedValue == "Store Wise Report")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/StoreWiseReport.rpt"));
        }
        else if (ddl_Report.SelectedValue == "Performance Summary Status")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/PerformanceSummaryStatus.rpt"));
        }
        //rpt.Load(Server.MapPath("~/Admin/DashBoardReport/LocationWiseReqReport.rpt"));
        //rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreport.rpt"));        
        //rpt.Load(Server.MapPath("~/Admin/DashBoardReport/LocationWiseReqReport.rpt"));
        rpt.SetDataSource(ds.Tables[0]);
        if (ViewState["A1"] != null)
        {
            ((TextObject)rpt.ReportDefinition.ReportObjects["a1"]).Text = ViewState["A1"].ToString();
        }
        //if (ViewState["A2"] != null)
        //{
        //    ((TextObject)rpt.ReportDefinition.ReportObjects["a2"]).Text = ViewState["A2"].ToString();
        //}
        //if (ViewState["A3"] != null)
        //{
        //    ((TextObject)rpt.ReportDefinition.ReportObjects["a3"]).Text = ViewState["A3"].ToString();
        //}
        //if (ViewState["A4"] != null)
        //{
        //    ((TextObject)rpt.ReportDefinition.ReportObjects["a4"]).Text = ViewState["A4"].ToString();
        //}
        //if (ViewState["A5"] != null)
        //{
        //    ((TextObject)rpt.ReportDefinition.ReportObjects["a5"]).Text = ViewState["A5"].ToString();
        //}
        //if (ViewState["A6"] != null)
        //{
        //    ((TextObject)rpt.ReportDefinition.ReportObjects["a6"]).Text = ViewState["A6"].ToString();
        //}
        //if (ViewState["A7"] != null)
        //{
        //    ((TextObject)rpt.ReportDefinition.ReportObjects["a7"]).Text = ViewState["A7"].ToString();
        //}
        CrystalReportViewer1.ReportSource = rpt;
        CrystalReportViewer1.DataBind();

        if (lrbtn_graph.SelectedItem.Text == "PieChart")
        {
            //CrystalReportViewer1.ShowNthPage(0);
            //tblmain.Visible = false;
        }
        else if (lrbtn_graph.SelectedItem.Text.ToString() == "BarGraph")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreportBar.rpt"));
           // CrystalReportViewer1.ShowNthPage(2);
           //tblmain.Visible = false;
        }
        else if (lrbtn_graph.SelectedItem.Text.ToString() == "LineGraph")
        {
            rpt.Load(Server.MapPath("~/Admin/DashBoardReport/svccrptreportLine.rpt"));
            //CrystalReportViewer1.ShowNthPage(3);
            //tblmain.Visible = false;
        }

        MemoryStream oStream; // using System.IO
        oStream = (MemoryStream)
        rpt.ExportToStream(
        CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
        Response.Clear();
        Response.Buffer = true;


        //rpt.ExportToStream(
        //CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

        string attachment = "attachment; filename=Article.pdf";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/pdf";


        //StringWriter stw = new StringWriter();
        //HtmlTextWriter htextw = new HtmlTextWriter(stw);
        ////CrystalReportViewer1.RenderControl(htextw);
        //divlb.RenderControl(htextw);
        //Document document = new Document();
        //PdfWriter.GetInstance(document, Response.OutputStream);
        //document.Open();
        //StringReader str = new StringReader(stw.ToString());
        //HTMLWorker htmlworker = new HTMLWorker(document);
        //htmlworker.Parse(str);
        //document.Close();
        //Response.Write(document);




        //Response.ContentType = "application/pdf";
        Response.BinaryWrite(oStream.ToArray());
        Response.End();



        //string attachment = "attachment; filename=Article.pdf";

        //Response.ClearContent();

        //Response.AddHeader("content-disposition", attachment);

        //Response.ContentType = "application/pdf";

        //StringWriter stw = new StringWriter();

        //ShowReport();
        //HtmlTextWriter htextw = new HtmlTextWriter(stw);
        //CrystalReportViewer1.RenderControl(htextw);
        ////divrp.RenderControl(htextw);

        //Document document = new Document();

        //PdfWriter.GetInstance(document, Response.OutputStream);

        //document.Open();

        //StringReader str = new StringReader(stw.ToString());

        //HTMLWorker htmlworker = new HTMLWorker(document);

        //htmlworker.Parse(str);

        //document.Close();

        //Response.Write(document);

        //Response.End();
    }
    protected void ddl_Interval_SelectedIndexChanged(object sender, EventArgs e)
    {
        //http://www.codeproject.com/KB/cs/csdatetimelibrary.aspx
        
        int year = DateTime.Today.Year;
        int quarter = Convert.ToInt32(ddl_Interval.SelectedValue);
        DateTime firstdate_quarter = new DateTime();
        DateTime lastdate_quarter = new DateTime();

        if (ddl_Interval.SelectedIndex == 0)
        {
            txt_FromDate.Text = string.Empty;
            txt_ToDate.Text = string.Empty;
        }
        else
        {
            if (Convert.ToInt32(ddl_Interval.SelectedValue) != 5)
            {
                firstdate_quarter = Utility.GetStartOfQuarter(year, quarter);
                txt_FromDate.Text = firstdate_quarter.ToString("dd/MM/yyyy");

                lastdate_quarter = Utility.GetEndOfQuarter(year, quarter);
                txt_ToDate.Text = lastdate_quarter.ToString("dd/MM/yyyy");
            }
            else
            {
                txt_FromDate.Text = Utility.GetStartOfYear(year).ToString("dd/MM/yyyy");
                txt_ToDate.Text = Utility.GetEndOfYear(year).ToString("dd/MM/yyyy");
            }
        }
       
    }
    protected void CrystalReportViewer1_Init(object sender, EventArgs e)
    {

    }
}
