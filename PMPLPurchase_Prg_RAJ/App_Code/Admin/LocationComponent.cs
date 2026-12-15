using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for LocationComponent
/// </summary>
public class LocationComponent
{
	public LocationComponent()
	{
	}
    /// <summary>
    /// To retrieve all Location data
    /// </summary>
    /// <returns></returns>
    public List<Location> GetLocationData()
    {
        List<Location> locationlist = new List<Location>();
        DataSet ds = LocationDB.GetLocationData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string LcCode = row["LocName"].ToString();
            string lcname = row["LocDesc"].ToString();
            string LcAddress = row["LocDesc"].ToString();
            string LcCity = row["LocDesc"].ToString();
            string LcState = row["LocDesc"].ToString();
            string LocStatus = row["loc_status"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            locationlist.Add(new Location(LcCode, lcname, LcAddress, LcCity, LcState, LocStatus, status));
        }
        return locationlist;
    }
    /// <summary>
    /// To retireve Location data by Location id
    /// </summary>
    /// <param name="locid"></param>
    /// <returns></returns>
    public List<Location> GetLocationData(int locid)
    {
        List<Location> locationlist = new List<Location>();
        DataSet ds = LocationDB.GetLocationData(locid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string LcCode = row["LocName"].ToString();
            string lcname = row["LocDesc"].ToString();
            string LcAddress = row["LocDesc"].ToString();
            string LcCity = row["LocDesc"].ToString();
            string LcState = row["LocDesc"].ToString();
            string LocStatus = row["loc_status"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            locationlist.Add(new Location( LcCode, lcname, LcAddress, LcCity, LcState, LocStatus, status));
        }
        return locationlist;
    }
    /// <summary>
    /// To add/update Location
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateLocation(Location a)
    {
        return LocationDB.AddUpdateLocation(a);
    }
    /// <summary>
    /// To update Location status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_Location(Location a)
    {
        return LocationDB.Status_Location(a);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class LocationComparer : IComparer<Location>
{
    private string _sortColumn;
    private bool _reverse;

    public LocationComparer(string sortExpression)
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

    public int Compare(Location a, Location b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "LocationCode":
                retVal = String.Compare(a.LocationCode, b.LocationCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Name":
                retVal = String.Compare(a.Name, b.Name, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Address":
                retVal = String.Compare(a.Address, b.Address, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "City":
                retVal = String.Compare(a.City, b.City, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "State":
                retVal = String.Compare(a.State, b.State, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "LocationStatus":
                retVal = String.Compare(a.LocationStatus, b.LocationStatus, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
