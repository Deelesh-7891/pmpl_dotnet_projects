using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for priorityComponent
/// </summary>
public class priorityComponent
{
	public priorityComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Priority data
    /// </summary>
    /// <returns></returns>
    public List<Priority> GetPriorityData()
    {
        List<Priority> Prioritylist = new List<Priority>();
        DataSet ds =PriorityDB.GetPriorityData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int prid = Convert.ToInt32(row["PrID"]);
            string prname = row["PrName"].ToString();
            string  prdesc = row["PrDesc"].ToString();
            string prcolor = row["PrColor"].ToString();
            Prioritylist.Add(new Priority(prid, prname, prdesc, prcolor));
        }
        return Prioritylist;
    }
    /// <summary>
    /// To retireve Priority  data by Priority id
    /// </summary>
    /// <param name="plid"></param>
    /// <returns></returns>
    public List<Priority> GetPriorityData(int Priorityid)
    {
        List<Priority> Prioritylist = new List<Priority>();
        DataSet ds =PriorityDB.GetPriorityData(Priorityid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int prid = Convert.ToInt32(row["PrID"]);
            string prname = row["PrName"].ToString();
            string prdesc = row["PrDesc"].ToString();
            string prcolor = row["PrColor"].ToString();
            Prioritylist.Add(new Priority(prid, prname, prdesc, prcolor));
        }       
        return Prioritylist;
    }
    /// <summary>
    /// To add/update Priority
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdatePriority(Priority a)
    {
        return PriorityDB.AddUpdatePriority(a);
    }
    /// <summary>
    /// To Delete Priority Records
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Delete_Priority(int Priorityid)
    {
        return PriorityDB.Delete_Priority(Priorityid);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class PriorityComparer : IComparer<Priority>
{
    private string _sortColumn;
    private bool _reverse;

    public PriorityComparer(string sortExpression)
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

    public int Compare(Priority a, Priority b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "PrName":
                retVal = String.Compare(a.PrName, b.PrName, StringComparison.InvariantCultureIgnoreCase);
                break;
           
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
