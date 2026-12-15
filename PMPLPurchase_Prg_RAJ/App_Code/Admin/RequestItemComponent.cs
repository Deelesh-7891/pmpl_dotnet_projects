using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for RequestItemComponent
/// </summary>
public class RequestItemComponent
{
	public RequestItemComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<RequestItem> GetRequestItemData()
    {
        List<RequestItem> subreqitemlist = new List<RequestItem>();
        DataSet ds = RequestItemDB.GetRequestItemData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int reqitmid = Convert.ToInt32(row["ReqItmID"]);
            string reqitem = row["ReqItem"].ToString();
            int catid = Convert.ToInt32(row["CatID"].ToString());
            string catname = row["Category"].ToString();
            int subcatid = Convert.ToInt32(row["SubCatID"]);
            string subcatname = row["SubCatName"].ToString();
            subreqitemlist.Add(new RequestItem(reqitmid, reqitem, catid, catname, subcatid, subcatname));
        }
        return subreqitemlist;
    }
    public List<RequestItem> GetRequestItemData(int rid)
    {
        List<RequestItem> subreqitemlist = new List<RequestItem>();
        DataSet ds = RequestItemDB.GetRequestItemData(rid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int reqitmid = Convert.ToInt32(row["ReqItmID"]);
            string reqitem = row["ReqItem"].ToString();
            int catid = Convert.ToInt32(row["CatID"].ToString());
            string catname = row["Category"].ToString();
            int subcatid = Convert.ToInt32(row["SubCatID"]);
            string subcatname = row["SubCatName"].ToString();
            subreqitemlist.Add(new RequestItem(reqitmid, reqitem, catid, catname, subcatid, subcatname));
        }
        return subreqitemlist;
    }
    public int AddUpdateRequestItem(RequestItem a)
    {
        return RequestItemDB.AddUpdateRequestItem(a);
    }
    public int DeleteRequestItem(Hashtable ht)
    {
        return RequestItemDB.DeleteRequestItem(ht);
    }
}

public class RequestItemComparer : IComparer<RequestItem>
{
    private string _sortColumn;
    private bool _reverse;

    public RequestItemComparer(string sortExpression)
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

    public int Compare(RequestItem a, RequestItem b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ReqItem":
                retVal = String.Compare(a.ReqItem, b.ReqItem, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "SubCatName":
                retVal = String.Compare(a.SubCatName, b.SubCatName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Category":
                retVal = String.Compare(a.Category, b.Category, StringComparison.InvariantCultureIgnoreCase);
                break;
            //case "PlantName":
            //    retVal = String.Compare(a.PlantName, b.PlantName, StringComparison.InvariantCultureIgnoreCase);
            //    break;
            //case "LocName":
            //    retVal = String.Compare(a.LocName, b.LocName, StringComparison.InvariantCultureIgnoreCase);
            //    break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
