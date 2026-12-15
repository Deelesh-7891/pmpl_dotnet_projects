using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for SolnComponent
/// </summary>
public class SolnComponent
{
	public SolnComponent()
	{
		//
	}    

    /// <summary>
    /// To get solution data
    /// </summary>
    /// <param name="solnId"></param>
    /// <returns></returns>
    public static DataSet GetSolutionData(int solnId)
    {
        return SolnDB.GetSolnData(solnId);
    }
    public static DataSet GetSolutionData(string status,string keysearch)
    {
        return SolnDB.GetSolnData(status,keysearch);
    }
    /// <summary>
    /// To add/update solution details
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateSoln(Solution a)
    {
        return SolnDB.AddUpdateSoln(a);
    }
    /// <summary>
    /// To add solution attachment data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateKbAttach(KBAttachment a)
    {
        return SolnDB.AddUpdateKBAttach(a);
    }
    /// <summary>
    /// To delete solution attachment
    /// </summary>
    /// <param name="attachId"></param>
    /// <returns></returns>
    public int DeleteKBAttach(string attachId)
    {
        return SolnDB.DeleteKBAttach(attachId);
    }
}

/// <summary>
/// Class to sort the data
/// </summary>    
public class SolutionComparer : IComparer<Solution>
{
    private string _sortColumn;
    private bool _reverse;

    public SolutionComparer(string sortExpression)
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
    public int Compare(Solution a,Solution b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            //case "SolID":
            //    retVal = String.Compare(a.SolID, b.SolID, StringComparison.InvariantCultureIgnoreCase);
            //    break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}


