using System;
using System.Data;
using System.Configuration;
using System.Linq;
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
/// Summary description for ScheduleTaskComponent
/// </summary>
public class ScheduleTaskComponent
{
	public ScheduleTaskComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<ScheduleTask> GetScheduleTaskList(string role, int uid)
    {
        List<ScheduleTask> scllist = new List<ScheduleTask>();
        DataSet ds = ScheduleTaskDB.GetScheduleTaskList(role, uid);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int tskid = Convert.ToInt32(row["TaskID"]);
            string tasktitle = row["TaskTitle"].ToString();
            string tskdesc = row["TaskDesc"].ToString();
            string schstart = row["ScheduleStart"].ToString();
            string schend = row["ScheduleEnd"].ToString();
            int tec = Convert.ToInt32(row["TechnicianID"]);
            string schstatus = row["SchStatus"].ToString();
            string empname = row["EmpName"].ToString();
            scllist.Add(new ScheduleTask(tskid, tasktitle, tskdesc, schstart, schend, tec, schstatus, empname));
        }
        return scllist;
    }    
}

public class ScheduleTaskComparer : IComparer<ScheduleTask>
{
    private string _sortColumn;
    private bool _reverse;

    public ScheduleTaskComparer(string sortExpression)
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

    public int Compare(ScheduleTask a, ScheduleTask b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "TaskTitle":
                retVal = String.Compare(a.TaskTitle, b.TaskTitle, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "EmpName":
                retVal = String.Compare(a.EmpName, b.EmpName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
