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

public partial class Admin_DashboardReportViewer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            StringBuilder sbCond = new StringBuilder();
            sbCond.Append("");
            //dt = SvcRequestDB.GetSvcReportData(sbCond).Tables[0];  
            dt = SvcRequestDB.GetSvcReportData_Home().Tables[0];
            if (dt.Rows.Count > 0)
            {
                ReportDocument RptDoc = new ReportDocument();
                if (Convert.ToString(Request.QueryString["rpt"]) == "p")
                {
                    if (Convert.ToString(Request.QueryString["ic"]) == "1")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/AllAsignComplaints.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "2")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/PlantWiseComplaints.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "3")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/CategoryWiseComplaints.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "4")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/SystemReportTypeWiseComplaints.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "5")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/ComplaintsStatus.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "6")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/ServiceReqPriorityWise.rpt"));
                    }
                }
                else if (Convert.ToString(Request.QueryString["rpt"]) == "b")              
                {
                    if (Convert.ToString(Request.QueryString["ic"]) == "1")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/AllAssignedComplaintsBar.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "2")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/PlantWiseComplaintsBar.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "3")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/CategoryWiseComplaintsBar.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "4")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/SystemReportTypeWiseBar.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "5")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/ComplaintsStatusBar.rpt"));
                    }
                    else if (Convert.ToString(Request.QueryString["ic"]) == "6")
                    {
                        RptDoc.Load(Server.MapPath("~/Admin/DashBoardReport/ServiceRequestPriorityWiseBar.rpt"));
                    }

                }
                RptDoc.SetDataSource(dt);
                CrystalReportViewer1.ReportSource = RptDoc;
                CrystalReportViewer1.DataBind();
            }
        }
        catch (Exception ex)
        {

        }  
    }
}
