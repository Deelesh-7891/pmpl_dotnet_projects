using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for SlaMasterComp
/// </summary>
public class SlaMasterComp
{
	public SlaMasterComp()
	{
		//
	}
    /// <summary>
    /// To get  SlaMaster Data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public static DataSet GetSlaData()
    {
        return SlaMasterDB.GetSLAData();
    }
    /// <summary>
    /// To add/update Sla
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateSla(SlaMaster a)
    {
        return SlaMasterDB.AddUpdateSla(a);
    }
    public static int SetSlaStatus(Hashtable htsla)
    {
        return SlaMasterDB.SetSlaStatus(htsla);
    }
    public string DeleteSLA(string SLAName)
    {
        return SlaMasterDB.DeleteSLA(SLAName);
    }
}
public class SlaComparer : IComparer<SlaMaster>
{
    private string _sortColumn;
    private bool _reverse;

    public SlaComparer(string sortExpression)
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
    public int Compare(SlaMaster a, SlaMaster b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "SLAName":
                retVal = String.Compare(a.SLAName, b.SLAName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
public class SlaruleComp
{
    public SlaruleComp()
    {

    }
    /// <summary>
    /// To add/update SlaRule
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateSlarule(SlaRules[] a)
    {
        return SlaRulesDB.AddUpdateSlaRule(a);
    }
}


