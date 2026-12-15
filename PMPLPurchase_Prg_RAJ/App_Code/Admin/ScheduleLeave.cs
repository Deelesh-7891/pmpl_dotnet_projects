using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for ScheduleLeave
/// </summary>
public class ScheduleLeave
{
    #region ScheduleLeave Properties
    public int LSID { get;set; }
    public int TechnicianID { get;set; }
    public string LeaveType { get;set; }
    public string FromDate { get;set; }
    public string ToDate { get;set; }
    public string Comments { get; set; }
    public string EmpName { get; set; }
    public int TransBy { get; set; }
    #endregion
    public ScheduleLeave()
	{
        LSID=0;
        TechnicianID=0;
        LeaveType=string.Empty;
        FromDate=string.Empty;
        ToDate=string.Empty;
        Comments = string.Empty;
        TransBy = 0;
	}
    public ScheduleLeave(int lsid,string ltype,string frdate,string todate,int tec,string empname)
    {
        LSID = lsid;
        LeaveType = ltype;
        FromDate = frdate;
        ToDate = todate;
        TechnicianID = tec;
        EmpName = empname;
    }
}
