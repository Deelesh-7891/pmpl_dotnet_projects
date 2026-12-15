using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;


/// <summary>
/// Summary description for PlantComponent
/// </summary>
public class PlantComponent
{
	public PlantComponent()
	{
	}    
    /// <summary>
    /// To retrieve all Plant data
    /// </summary>
    /// <returns></returns>
    public List<Plant> GetPlantData()
    {
        List<Plant> plantlist=new List<Plant>();
        DataSet ds = PlantDB.GetPlantData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int plantid = Convert.ToInt32(row["PlantID"]);
            string plantname = row["PlantName"].ToString();
            int locid = Convert.ToInt32(row["LocID"]);
            string locname = row["LocName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            plantlist.Add(new Plant(plantid, plantname, locid, locname, status));
        }
        return plantlist;
    }
    /// <summary>
    /// To retireve plant data by plant id
    /// </summary>
    /// <param name="plid"></param>
    /// <returns></returns>
    public List<Plant> GetPlantData(int plid)
    {
        List<Plant> plantlist = new List<Plant>();
        DataSet ds = PlantDB.GetPlantData(plid);//UserData.GetUserData(userId);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int plantid = Convert.ToInt32(row["PlantID"]);
            string plantname = row["PlantName"].ToString();
            int locid = Convert.ToInt32(row["LocID"]);
            string locname = row["LocName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            plantlist.Add(new Plant(plantid, plantname, locid, locname, status));
        }
        //authors.Sort(new AuthorComparer(sortExpression));
        return plantlist;
    }
    /// <summary>
    /// To add/update Plant
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdatePlant(Plant a)
    {
        return PlantDB.AddUpdatePlant(a);
    }
    /// <summary>
    /// To update plant status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_Plant(Plant a)
    {
        return PlantDB.Status_Plant(a);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class PlantComparer : IComparer<Plant>
{
    private string _sortColumn;
    private bool _reverse;

    public PlantComparer(string sortExpression)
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

    public int Compare(Plant a, Plant b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "PlantName":
                retVal = String.Compare(a.PlantName, b.PlantName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "LocName":
                retVal = String.Compare(a.LocName, b.LocName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
