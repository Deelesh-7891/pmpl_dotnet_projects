using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
/// <summary>
/// Summary description for AMCMasterComponent
/// </summary>
public class AMCMasterComponent
{
	public AMCMasterComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
/// <summary>
///  To get AMCMaster data w.r.to aid
/// </summary>
/// <param name="aid"></param>
/// <returns></returns>
    public static DataSet GetAMCMasterData(int aid)
    {
        return AMCMasterDB.GetAMCMasterData(aid);
    }    
    /// <summary>
    /// To add/update AMCMaster details
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateAMCMAster(AMCMaster[] a)
    {
        return AMCMasterDB.AddUpdateAMCMaster(a);
    }
    /// <summary>
    /// To add solution AMC attachment
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateAMCAttach(AMCAttachment a)
    {
        return AMCMasterDB.AddUpdateAMCAttach(a);
    }
    public int Delete_AMC(int amcid)
    {
        return AMCMasterDB.Delete_AMC(amcid);
    }
    /// <summary>
    /// To delete solution attachment
    /// </summary>
    /// <param name="attachId"></param>
    /// <returns></returns>
    public int DeleteAmcAttach(string attachId)
    {
        return AMCMasterDB.DeleteAMCAttach(attachId);
    }
}

/// <summary>
/// Class to sort the data
/// </summary>    
public class AMCMasterComparer : IComparer<AMCMaster>
{
    private string _sortColumn;
    private bool _reverse;

    public AMCMasterComparer(string sortExpression)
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
    public int Compare(AMCMaster a, AMCMaster b)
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


