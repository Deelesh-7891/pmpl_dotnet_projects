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
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for ScheduleLeaveComponent
/// </summary>
public class ScheduleLeaveComponent
{
	public ScheduleLeaveComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<ScheduleLeave> GetScheduleLeaveList()
    {
        List<ScheduleLeave> leavelist = new List<ScheduleLeave>();
        DataSet ds = ScheduleLeaveDB.GetScheduleLeaveList();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int lsid = Convert.ToInt32(row["LSID"]);
            string ltype = row["LeaveType"].ToString();
            string frdate = row["FromDate"].ToString();
            string todate = row["ToDate"].ToString();
            int tec = Convert.ToInt32(row["TechnicianID"]);
            string empname = row["EmpName"].ToString();
            leavelist.Add(new ScheduleLeave(lsid, ltype, frdate, todate, tec, empname));
        }
        return leavelist;
    }
}


public class ScheduleLeaveComparer : IComparer<ScheduleLeave>
{
    private string _sortColumn;
    private bool _reverse;

    public ScheduleLeaveComparer(string sortExpression)
    {
        _reverse = sortExpression.ToLowerInvariant().EndsWith(" desc");
        if (_reverse)
        {
            _sortColumn = sortExpression.Substring(0, sortExpression.Length - 5);
        }
        else
        {
            _sortColumn = sortExpression;
        }
    }

    public int Compare(ScheduleLeave a, ScheduleLeave b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "EmpName":
                retVal = String.Compare(a.EmpName, b.EmpName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "LeaveType":
                retVal = String.Compare(a.LeaveType, b.LeaveType, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
