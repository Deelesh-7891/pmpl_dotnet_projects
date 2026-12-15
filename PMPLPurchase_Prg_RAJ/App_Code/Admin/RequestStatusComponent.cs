using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for RequestStatusComponent
/// </summary>
public class RequestStatusComponent
{
	public RequestStatusComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all RequestStatus data
    /// </summary>
    /// <returns></returns>
    public List<RequestStatus> GetRequestStatusData()
    {
        List<RequestStatus> requeststatuslist = new List<RequestStatus>();
        DataSet ds = RequestStatusDB.GetRequestStatusData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int statid = Convert.ToInt32(row["StatusID"]);
            string statusname = row["StatusName"].ToString();
            string statusdesc = row["StatusDesc"].ToString();
            requeststatuslist.Add(new RequestStatus(statid, statusname, statusdesc));
        }
        return requeststatuslist;
    }
    /// <summary>
    /// To retireve RequestStatus data by statusid
    /// </summary>
    /// <param name="stid"></param>
    /// <returns></returns>
    public List<RequestStatus> GetRequestStatusData(int stid)
    {
        List<RequestStatus> requeststatuslist = new List<RequestStatus>();
        DataSet ds = RequestStatusDB.GetRequestStatusData(stid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int statid = Convert.ToInt32(row["StatusID"]);
            string statusname = row["StatusName"].ToString();
            string statusdesc = row["StatusDesc"].ToString();
            requeststatuslist.Add(new RequestStatus(statid, statusname, statusdesc));
        }
        return requeststatuslist;
    }
    /// <summary>
    /// To add/update RequestStatus
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateRequestStatus(RequestStatus a)
    {
        return RequestStatusDB.AddUpdateRequestStatus(a);
    }
    /// <summary>
    /// To delete RequestStatus
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    //public static int DeleteRequestStatus(Hashtable htUser)
    //{
    //    return RequestStatusDB.DeleteRequestStatus(htUser);
    //}
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class RequestStatusComparer : IComparer<RequestStatus>
{
    private string _sortColumn;
    private bool _reverse;

    public RequestStatusComparer(string sortExpression)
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

    public int Compare(RequestStatus a, RequestStatus b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "StatusName":
                retVal = String.Compare(a.StatusName, b.StatusName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "StatusDesc":
                retVal = String.Compare(a.StatusDesc, b.StatusDesc, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
