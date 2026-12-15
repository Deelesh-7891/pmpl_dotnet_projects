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
using CrystalDecisions.CrystalReports.Engine;
using System.Text;
using System.Web.UI.DataVisualization.Charting;
using System.Collections.Generic;

public partial class Admin_Home : System.Web.UI.Page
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

        #region Commeted by Satish; On Date:13 Jan 2012; Reason: No Need to write after commenting all records

        //if(myProfile.RoleID==Constants.roleAdmin)
        //{
        //    //if (RbtnLst_InvType.SelectedValue == "Pie Charts")
        //    //{
        //    //    try
        //    //    {
        //    //        DataTable dt = new DataTable();
        //    //        DataTable dt1 = new DataTable();
        //    //        StringBuilder sbCond = new StringBuilder();
        //    //        sbCond.Append("");
        //    //        //dt = SvcRequestDB.GetSvcReportData(sbCond).Tables[0];  
        //    //        dt = SvcRequestDB.GetSvcReportData_Home().Tables[0];
        //    //        if (dt.Rows.Count > 0)
        //    //        {
        //    //            ReportDocument RptDoc = new ReportDocument();
        //    //            RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/CrystalReport.rpt"));  //your crystal Report name
        //    //            RptDoc.SetDataSource(dt);
        //    //            CrystalReportViewer1.ReportSource = RptDoc;
        //    //            CrystalReportViewer1.DataBind();
        //    //        }
        //    //    }
        //    //    catch (Exception ex)
        //    //    {

        //    //    }

        //    //}
        //    //else if (RbtnLst_InvType.SelectedValue == "Bar Charts")
        //    //{
        //    //    try
        //    //    {
        //    //        DataTable dt = new DataTable();
        //    //        DataTable dt1 = new DataTable();
        //    //        StringBuilder sbCond = new StringBuilder();
        //    //        sbCond.Append("");
        //    //        //dt = SvcRequestDB.GetSvcReportData(sbCond).Tables[0];  
        //    //        dt = SvcRequestDB.GetSvcReportData_Home().Tables[0];
        //    //        if (dt.Rows.Count > 0)
        //    //        {
        //    //            ReportDocument RptDoc = new ReportDocument();
        //    //            RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/DashBoardcrptBarGraph.rpt"));  //your crystal Report name
        //    //            RptDoc.SetDataSource(dt);
        //    //            CrystalReportViewer1.ReportSource = RptDoc;
        //    //            CrystalReportViewer1.DataBind();
        //    //        }
        //    //    }
        //    //    catch (Exception ex)
        //    //    {

        //    //    }
        //    //}
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        DataTable dt1 = new DataTable();
        //        StringBuilder sbCond = new StringBuilder();
        //        sbCond.Append("");
        //        //dt = SvcRequestDB.GetSvcReportData(sbCond).Tables[0];  
        //        dt = SvcRequestDB.GetSvcReportData_Home().Tables[0];
        //        if (dt.Rows.Count > 0)
        //        { 
        //            //ReportDocument RptDoc = new ReportDocument();
        //            //if (RbtnLst_InvType.SelectedValue.Trim() == "Pie Charts")
        //            //{
        //            //    RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/AllAsignComplaints.rpt"));  //your crystal Report name
        //            //}
        //            //else if (RbtnLst_InvType.SelectedValue.Trim() == "Bar Charts")
        //            //{
        //            //    RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/DashBoardcrptBarGraph.rpt"));  //your crystal Report name
        //            //}
        //            //RptDoc.SetDataSource(dt);
        //            //CrystalReportViewer1.ReportSource = RptDoc;
        //            //CrystalReportViewer1.DataBind();
                    
        //            //Grid G = new Grid();
        //            //Button B = new Button();
        //            //TextBlock TB = new TextBlock();
        //            //TB.Text = "Hello World";
        //            //Image IMG = new Image();
        //            //G.Children.Add(IMG);
        //            //G.Children.Add(TB);
        //            //B.Content = G;
        //      }
        //    }
        //    catch (Exception ex)
        //    {

        //    }  
        //}

        //if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID !=Constants.rolePurchase)
        //{
        //    Response.Redirect("~/Login.aspx");
        //}
        #endregion

        if (!Page.IsPostBack)
        {
            pnl_Print.Visible = true;
            //DisplayDBIcon(true);
            //UserControl userControl = (UserControl)Page.LoadControl("~/Admin/UserControls/ucTicketMenu.ascx");
            //PlaceHolder phUc = (PlaceHolder)Page.Master.FindControl("phTopLeft");
            //phUc.Controls.Clear();
            //phUc.Controls.Add(userControl);


           // if (RbtnLst_InvType.SelectedValue == " Pie Charts ")
           // {
           //     DisplayDBIcon(true);
           // }
           // else if (RbtnLst_InvType.SelectedValue == " Bar Charts ")
           // {
           //     DisplayDBIcon(false);
           //}
        }

        //if (RbtnLst_InvType.SelectedValue == " Pie Charts ")
        //{
        //    ChAssignComp.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=p&ic=0','900','600');");
        //    ChPlantWise.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=p&ic=1','900','600');");
        //    ChCatWise.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=p&ic=2','900','600');");
        //    ChCompStatus.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=p&ic=3','900','600');");
        //}
        //else if (RbtnLst_InvType.SelectedValue == " Bar Charts ")
        //{
        //    ChAssignComp.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=b&ic=0','900','600');");
        //    ChPlantWise.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=b&ic=1','900','600');");
        //    ChCatWise.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=b&ic=2','900','600');");
        //    ChCompStatus.Attributes.Add("OnClick", "javascript:OpenWin('DashboardReportViewer_G.aspx?rpt=b&ic=3','900','600');");
        //}
    }

    #region Commented Code
    //private void DisplayReportIcons()
    //{
    //    if (RbtnLst_InvType.SelectedValue == " Pie Charts ")
    //    {
    //        //imgIcon1.ImageUrl = "~/Admin/images/pie-chart.png";
    //        imgIcon2.ImageUrl = "~/Admin/images/pie-chart.png";
    //        imgIcon3.ImageUrl = "~/Admin/images/pie-chart.png";
    //        //imgIcon4.ImageUrl = "~/Admin/images/pi32.png";
    //        imgIcon5.ImageUrl = "~/Admin/images/pie-chart.png";
    //        //imgIcon6.ImageUrl = "~/Admin/images/pi32.png";
    //        //ChAssignComp.Series[0].ChartType = SeriesChartType.Pie;
    //        DisplayDBIcon(true);
    //    }
    //    else if (RbtnLst_InvType.SelectedValue == " Bar Charts ")
    //    {
    //        //imgIcon1.ImageUrl = "~/Admin/images/graph.PNG";
    //        imgIcon2.ImageUrl = "~/Admin/images/graph.PNG";
    //        imgIcon3.ImageUrl = "~/Admin/images/graph.PNG";
    //        //imgIcon4.ImageUrl = "~/Admin/images/bar32.gif";
    //        imgIcon5.ImageUrl = "~/Admin/images/graph.PNG";
    //        //imgIcon6.ImageUrl = "~/Admin/images/bar32.gif";
    //        //ChAssignComp.Series[0].ChartType = SeriesChartType.Bar;
    //        DisplayDBIcon(false);
    //    }
    //}
    #endregion

    private void DisplayDBIcon(Boolean IsPie)
    {
        try
        {
            string[] strQry, strXField, strYField, strControlID;
            strQry = new string[4];
            strXField = new string[4];
            strYField = new string[4];
            strControlID = new string[4];

            //Four queries stored in string array to run defined loop

            if (myProfile.RoleID == "ADM")
            {
                strQry[0] = "Select  AssignedToName,Count (AssignedToName) As AssignedToNameCount From vwSVCRequest Group By AssignedToName";
                strQry[1] = "Select  LocationMaster.LocName, Count(vwSVCRequest.SRID) As SRID From LocationMaster Left JOIN vwSVCRequest ON LocationMaster.LocID = vwSVCRequest.LocID Group By LocationMaster.LocName, vwSVCRequest.LocID Order by SRID DESC";
                strQry[2] = "Select  CatName, Count (SRID) As SRID From vwSVCRequest Group By CatName";
                if (IsPie)
                {
                    strQry[3] = "Select  StatusMaster.StatusName, Count(ReqStatusName) As ReqStatusNameCount From StatusMaster LEFT JOIN vwSVCRequest ON StatusMaster.StatusID = vwSVCRequest.ReqStatusID Group By StatusMaster.StatusName, StatusMaster.StatusID  having Count(ReqStatusName)>0";
                }
                else
                {
                    strQry[3] = "Select  StatusMaster.StatusName, Count(ReqStatusName) As ReqStatusNameCount From StatusMaster LEFT JOIN vwSVCRequest ON StatusMaster.StatusID = vwSVCRequest.ReqStatusID Group By StatusMaster.StatusName, StatusMaster.StatusID";

                }
            }
            else
            {
                strQry[0] = "Select  AssignedToName,Count (AssignedToName) As AssignedToNameCount From vwSVCRequest where  userid="+ myProfile.UserID +" Group By AssignedToName";
                strQry[1] = "Select  LocationMaster.LocName, Count(vwSVCRequest.SRID) As SRID From LocationMaster Left JOIN vwSVCRequest ON LocationMaster.LocID = vwSVCRequest.LocID where  userid=" + myProfile.UserID + " Group By LocationMaster.LocName, vwSVCRequest.LocID   Order by SRID DESC";
                strQry[2] = "Select  CatName, Count (SRID) As SRID From vwSVCRequest where userid=18  Group By CatName";
                if (IsPie)
                {
                    strQry[3] = "Select  StatusMaster.StatusName, Count(ReqStatusName) As ReqStatusNameCount From StatusMaster LEFT JOIN vwSVCRequest ON StatusMaster.StatusID = vwSVCRequest.ReqStatusID where  userid=" + myProfile.UserID + " Group By StatusMaster.StatusName, StatusMaster.StatusID  having Count(ReqStatusName)>0";
                }
                else
                {
                    strQry[3] = "Select  StatusMaster.StatusName, Count(ReqStatusName) As ReqStatusNameCount From StatusMaster LEFT JOIN vwSVCRequest ON StatusMaster.StatusID = vwSVCRequest.ReqStatusID where  userid=" + myProfile.UserID + " Group By StatusMaster.StatusName, StatusMaster.StatusID";

                }
            }

            //Settings of fields for X-axis
            strXField[0] = "AssignedToName";
            strXField[1] = "LocName";
            strXField[2] = "CatName";
            strXField[3] = "StatusName";

            //Settings of fields for Y-axis
            strYField[0] = "AssignedToNameCount";
            strYField[1] = "SRID";
            strYField[2] = "SRID";
            strYField[3] = "ReqStatusNameCount";

            strControlID[0] = "ChAssignComp";
            strControlID[1] = "ChPlantWise";
            strControlID[2] = "ChCatWise";
            strControlID[3] = "ChCompStatus";

            Chart chartID = new Chart();
            Legend legend1 = new Legend();
            chartID.Legends.Clear();
            for (int i = 0; i < strQry.Length; i++)
            {
                DataTable dt = new DataTable();
                dt = SvcRequestDB.GetSvcReportData_Home(strQry[i]).Tables[0];
                ContentPlaceHolder C = (ContentPlaceHolder)this.Page.Master.FindControl("cphAdmin");
                chartID = (Chart)C.FindControl(strControlID[i]);

                // Set series members names for the X and Y values
                chartID.Series[0].XValueMember = strXField[i];
                chartID.Series[0].YValueMembers = strYField[i];

                // Data bind to the selected data source
                chartID.DataSource = dt;
                chartID.DataBind();

                //Common Code used in both Graph
                chartID.Series[0].Label = "#VALY";
                chartID.Series[0].Font = new System.Drawing.Font("Default", 8, System.Drawing.FontStyle.Regular);
                chartID.Series[0].ToolTip = "#VALX {#VALY}";
                chartID.ChartAreas[0].Area3DStyle.Enable3D = true;
                chartID.Series[0].Palette = ChartColorPalette.SeaGreen;

                if (IsPie)
                {
                    chartID.Series[0].ChartType = SeriesChartType.Pie;
                    chartID.ChartAreas[0].Area3DStyle.PointDepth = 90;
                    chartID.ChartAreas[0].Area3DStyle.Rotation = 170;
                    legend1 = new Legend("Legend" + i);
                    chartID.Legends.Add(legend1);
                    chartID.Legends[0].IsDockedInsideChartArea = true;
                    chartID.Series[0].LegendText = "#VALX {#VALY}";
                    chartID.Legends[0].Docking = Docking.Bottom;
                    chartID.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
                    //chartID.Legends[0].Font.Size = FontSize.Small;
                    legend1.Font = new System.Drawing.Font("Default", 7, System.Drawing.FontStyle.Regular);
                    //chartID.Legends[0].AutoFitMinFontSize = 8;
                }
                else
                {
                    chartID.Series[0].ChartType = SeriesChartType.Column;
                    chartID.ChartAreas[0].Area3DStyle.PointDepth = 8;
                    chartID.ChartAreas[0].Area3DStyle.WallWidth = 0;
                    chartID.ChartAreas[0].BackColor = System.Drawing.Color.Transparent;
                    chartID.Series[0].BackSecondaryColor = System.Drawing.Color.Yellow;
                    chartID.ChartAreas[0].AxisY.Enabled = AxisEnabled.False;
                    chartID.ChartAreas[0].AxisX.LineColor = System.Drawing.Color.Gray;
                    chartID.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                    chartID.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
                    chartID.Width = new Unit(400, UnitType.Pixel);
                    chartID.Height = new Unit(300, UnitType.Pixel);
                    chartID.ChartAreas[0].AxisX.LabelStyle.Font = new System.Drawing.Font("Default", 7, System.Drawing.FontStyle.Regular);
                    chartID.ChartAreas[0].AxisX.TextOrientation = TextOrientation.Horizontal;

                    for (int j = 0; j < chartID.Series[0].Points.Count; j++)
                    {
                        chartID.Series[0].Points[j].Font = new System.Drawing.Font("Default", 7.5F, System.Drawing.FontStyle.Regular);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void RbtnLst_InvType_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (RbtnLst_InvType.SelectedValue == " Pie Charts ")
        //{
        //    DisplayDBIcon(true);
        //}
        //else if (RbtnLst_InvType.SelectedValue == " Bar Charts ")
        //{
        //    DisplayDBIcon(false);
        //}

        #region Commented Code
        //DisplayReportIcons();
        //if (RbtnLst_InvType.SelectedValue == "Pie Charts")
        //{
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        DataTable dt1 = new DataTable();
        //        StringBuilder sbCond = new StringBuilder();
        //        sbCond.Append("");
        //        //dt = SvcRequestDB.GetSvcReportData(sbCond).Tables[0];  
        //        dt = SvcRequestDB.GetSvcReportData_Home().Tables[0];
        //        if (dt.Rows.Count > 0)
        //        {
        //            ReportDocument RptDoc = new ReportDocument();
        //            RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/CrystalReport.rpt"));  //your crystal Report name
        //            RptDoc.SetDataSource(dt);
        //            CrystalReportViewer1.ReportSource = RptDoc;
        //            CrystalReportViewer1.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }  

        //}
        //else if (RbtnLst_InvType.SelectedValue == "Bar Charts")
        //{
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        DataTable dt1 = new DataTable();
        //        StringBuilder sbCond = new StringBuilder();
        //        sbCond.Append("");
        //        //dt = SvcRequestDB.GetSvcReportData(sbCond).Tables[0];  
        //        dt = SvcRequestDB.GetSvcReportData_Home().Tables[0];
        //        if (dt.Rows.Count > 0)
        //        {
        //            ReportDocument RptDoc = new ReportDocument();
        //            RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/DashBoardcrptBarGraph.rpt"));  //your crystal Report name
        //            RptDoc.SetDataSource(dt);
        //            CrystalReportViewer1.ReportSource = RptDoc;
        //            CrystalReportViewer1.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }  
        //}---
        #endregion
    }
}
