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
using System.Collections.Generic;

/// <summary>
/// Summary description for SystemAllocationComponent
/// </summary>
public class SystemAllocationComponent
{
	public SystemAllocationComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<SystemAllocation> GetAllocatedSystem(string sysid)
    {
        List<SystemAllocation> systemlist = new List<SystemAllocation>();
        DataSet ds = SystemAllocationDB.GetAllocatedSystem(sysid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int sysallid = Convert.ToInt32(row["SysAllID"]);
            int userid = Convert.ToInt32(row["UserID"]);
            string systemid = row["SystemID"].ToString();
            int locid = Convert.ToInt32(row["LocId"]);
            string locname = row["LocName"].ToString();
            string allocDate = row["AllocDate"].ToString();
            int deptid = Convert.ToInt32(row["DeptID"]);
            string deptname = row["DeptName"].ToString();
          // int allocDate = Convert.ToInt32(row["AllocDate"]);
            string empcode = row["EmpName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            systemlist.Add(new SystemAllocation(sysallid, userid, systemid, locid,locname, deptid, deptname,empcode, allocDate,status));
        }
        return systemlist;
    }
}

public class SystemAllocationComparer : IComparer<SystemAllocation>
{
    private string _sortColumn;
    private bool _reverse;

    public SystemAllocationComparer(string sortExpression)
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
    public int Compare(SystemAllocation a, SystemAllocation b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "EmpCode":
                retVal = String.Compare(a.EmpCode, b.EmpCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "DeptName":
                retVal = String.Compare(a.DeptName, b.DeptName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
