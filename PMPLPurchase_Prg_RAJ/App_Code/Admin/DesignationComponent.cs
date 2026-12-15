using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for DesignationComponent
/// </summary>
public class DesignationComponent
{
	public DesignationComponent()
	{
	}
    /// <summary>
    /// To retrieve all Designation data
    /// </summary>
    /// <returns></returns>
    public List<Designation> GetDesignationData()
    {        
        List<Designation> desiglist = new List<Designation>();
        DataSet ds = DesignationDB.GetDesignationData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int desigid = Convert.ToInt32(row["DesigID"]);
            string designame = row["DesigName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            desiglist.Add(new Designation(desigid, designame, status));
        }
        return desiglist;
    }
    /// <summary>
    /// To retireve Designation data by plant id
    /// </summary>
    /// <param name="plantid"></param>
    /// <returns></returns>
    public List<Designation> GetDesignationData(int dsgid)
    {
        List<Designation> desiglist = new List<Designation>();
        DataSet ds = DesignationDB.GetDesignationData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int desigid = Convert.ToInt32(row["DesigID"]);
            string designame = row["DesigName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            desiglist.Add(new Designation(desigid, designame, status));
        }
        return desiglist;
    }
    /// <summary>
    /// To add/update Designation
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateDesignation(Designation a)
    {
        return DesignationDB.AddUpdateDesignation(a);
    }
    /// <summary>
    /// To update designation status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetDesignationStatus(Hashtable htUser)
    {
        return DesignationDB.SetDesignationStatus(htUser);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class DesignationComparer : IComparer<Designation>
{
    private string _sortColumn;
    private bool _reverse;

    public DesignationComparer(string sortExpression)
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

    public int Compare(Designation a, Designation b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "DesigID":
                retVal = String.Compare(a.DesigID.ToString(), b.DesigID.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "DesigName":
                retVal = String.Compare(a.DesigName, b.DesigName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
