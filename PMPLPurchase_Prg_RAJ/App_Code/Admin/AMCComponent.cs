using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for AMCComponent
/// </summary>
public class AMCComponent
{
	public AMCComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<AMC> GetAMCGroupData()
    {
        List<AMC> Amclist = new List<AMC>();
        DataSet ds =AMCDB.GetAMCGroupData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int amcid =Convert.ToInt32(row["AMCID"].ToString());
            string amc_code = row["AMC_Code"].ToString();
            string amc_from = row["AMC_From"].ToString();
            int vendid = Convert.ToInt32(row["VendID"].ToString());
            string said = row["SAID"].ToString();
            string amc_to = row["AMC_To"].ToString();
            string vendnm = row["VendName"].ToString();
            Amclist.Add(new AMC(amcid, amc_code,amc_from,amc_to,vendid,said,vendnm));
        }
        return Amclist;
    }
    /// <summary>
    ///  To add/update amcgroup data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateAMC(AMC a)
    {
        return AMCDB.AddUpdateAMCGroup(a);
    }
    /// <summary>
    ///  To delete amcgroup 
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public int DeleteAMC(int amcid)
    {
        return AMCDB.DeleteAMCGroup(amcid);
    }
    public static DataSet GetAMCDetails(int amcid,string sysid,string serno)
    {
        return AMCDB.GetAMCDetails(amcid,sysid,serno);
    }   
}
public class AmcComparer : IComparer<AMC>
{
    private string _sortColumn;
    private bool _reverse;
    public AmcComparer(string sortExpression)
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

    public int Compare(AMC a, AMC b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "AMC_Code":
                retVal = String.Compare(a.AMC_Code, b.AMC_Code, StringComparison.InvariantCultureIgnoreCase);
                break;           
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}