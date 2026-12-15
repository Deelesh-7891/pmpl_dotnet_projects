using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for ProblemTypeComponent
/// </summary>
public class ProblemTypeComponent
{
	public ProblemTypeComponent()
	{
	}
    /// <summary>
    /// To retrieve all ProblemType data
    /// </summary>
    /// <returns></returns>
    public List<ProblemType> GetProblemTypeData()
    {
        //List<Plant> plantlist = new List<User>();
        List<ProblemType> probtypelist = new List<ProblemType>();
        DataSet ds = ProblemTypeDB.GetProblemTypeData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int probid = Convert.ToInt32(row["ProbID"]);
            string probdesc = row["ProbDesc"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            probtypelist.Add(new ProblemType(probid, probdesc, status));
        }
        return probtypelist;
    }
    /// <summary>
    /// To retireve plant data by ProblemType id
    /// </summary>
    /// <param name="prtid"></param>
    /// <returns></returns>
    public List<ProblemType> GetProblemTypeData(int prtid)
    {
        List<ProblemType> probtypelist = new List<ProblemType>();
        DataSet ds = ProblemTypeDB.GetProblemTypeData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int probid = Convert.ToInt32(row["ProbID"]);
            string probdesc = row["ProbDesc"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            probtypelist.Add(new ProblemType(probid, probdesc, status));
        }
        //authors.Sort(new AuthorComparer(sortExpression));
        return probtypelist;
    }    
    /// <summary>
    /// To add/update ProblemType
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateProblemType(ProblemType a)
    {
        return ProblemTypeDB.AddUpdateProbType(a);
    }
    /// <summary>
    /// To update problemtype status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetProblemTypeStatus(Hashtable htUser)
    {
        return ProblemTypeDB.SetProblemTypeStatus(htUser);
    }
}
/// <summary>
/// Class to sort the ProblemType data
/// </summary>    
public class ProblemTypeComparer : IComparer<ProblemType>
{
    private string _sortColumn;
    private bool _reverse;

    public ProblemTypeComparer(string sortExpression)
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

    public int Compare(ProblemType a, ProblemType b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ProbID":
                retVal = String.Compare(a.ProbID.ToString(), b.ProbID.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ProbDesc":
                retVal = String.Compare(a.ProbDesc, b.ProbDesc, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
