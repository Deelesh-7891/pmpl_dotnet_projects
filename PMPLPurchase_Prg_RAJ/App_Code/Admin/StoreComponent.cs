using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for StoreComponent
/// </summary>
public class StoreComponent
{
	public StoreComponent()
	{
        //
	}
    /// <summary>
    /// To retrieve all Store data
    /// </summary>
    /// <returns></returns>
    public List<Store> GetStoreData()
    {
        List<Store> storelist = new List<Store>();
        DataSet ds = StoreDB.GetStoreData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int storeid = Convert.ToInt32(row["StoreID"]);
            string storename = row["StoreName"].ToString();
            int locid = Convert.ToInt32(row["LocId"]);
            string locname = row["LocName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            storelist.Add(new Store(storeid, storename, locid, locname, status));
        }
        return storelist;
    }
    /// <summary>
    /// To retireve store data by strid
    /// </summary>
    /// <param name="strid"></param>
    /// <returns></returns>
    public List<Store> GetStoreData(int strid)
    {
        List<Store> storelist = new List<Store>();
        DataSet ds = StoreDB.GetStoreData(strid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int storeid = Convert.ToInt32(row["StoreID"]);
            string storename = row["StoreName"].ToString();
            int locid = Convert.ToInt32(row["LocId"]);
            string locname = row["LocName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            storelist.Add(new Store(storeid, storename, locid, locname, status));
        }
        return storelist;
    }
    /// <summary>
    /// To add/update store
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateStore(Store a)
    {
        return StoreDB.AddUpdateStore(a);
    }
    /// <summary>
    /// To update store status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_Store(Store a)
    {
        return StoreDB.Status_Store(a);
    }
    public int Delete_Store(int storeid)
    {
        return StoreDB.Delete_Store(storeid);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class StoreComparer : IComparer<Store>
{
    private string _sortColumn;
    private bool _reverse;

    public StoreComparer(string sortExpression)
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

    public int Compare(Store a, Store b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "StoreName":
                retVal = String.Compare(a.StoreName, b.StoreName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "LocName":
                retVal = String.Compare(a.LocName, b.LocName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
