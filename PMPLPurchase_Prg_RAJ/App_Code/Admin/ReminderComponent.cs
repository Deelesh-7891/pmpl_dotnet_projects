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
/// Summary description for ReminderComponent
/// </summary>
public class ReminderComponent
{
	public ReminderComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<Reminder> GetReminderList()
    {
        List<Reminder> remlist = new List<Reminder>();
        DataSet ds = ReminderDB.GetReminderList();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int remid = Convert.ToInt32(row["RMID"]);
            string remname = row["ReminderName"].ToString();
            string remdesc = row["ReminderDesc"].ToString();
            string remdate = row["ReminderDate"].ToString();
            remlist.Add(new Reminder(remid, remname, remdesc, remdate));
        }
        return remlist;
    }
}

public class ReminderComparer : IComparer<Reminder>
{
    private string _sortColumn;
    private bool _reverse;

    public ReminderComparer(string sortExpression)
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

    public int Compare(Reminder a, Reminder b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ReminderName":
                retVal = String.Compare(a.ReminderName, b.ReminderName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ReminderDesc":
                retVal = String.Compare(a.ReminderDesc, b.ReminderDesc, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
