using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for LevelComponent
/// </summary>
public class LevelComponent
{
	public LevelComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Level data
    /// </summary>
    /// <returns></returns>
    public List<Level> GetLevelData()
    {
        List<Level> levellist = new List<Level>();
        DataSet ds =LevelDB.GetLevelData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int levelid = Convert.ToInt32(row["LevelID"]);
            string levelname = row["LevelName"].ToString();
            string  leveldesc = row["LevelDesc"].ToString();
            levellist.Add(new Level(levelid, levelname, leveldesc));
        }
        return levellist;
    }
    /// <summary>
    /// To retireve level  data by level id
    /// </summary>
    /// <param name="plid"></param>
    /// <returns></returns>
    public List<Level> GetLevelData(int levelid)
    {
        List<Level> levellist = new List<Level>();
        DataSet ds =LevelDB.GetLevelData(levelid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int  levelId = Convert.ToInt32(row["LevelID"]);
            string levelname = row["LevelName"].ToString();
            string leveldesc = row["LevelDesc"].ToString();
            levellist.Add(new Level(levelId, levelname, leveldesc));
        }       
        return levellist;
    }
    /// <summary>
    /// To add/update level
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateLevel(Level a)
    {
        return LevelDB.AddUpdateLevel(a);
    }
    /// <summary>
    /// To Delete Level Records
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Delete_Level(int levelid)
    {
        return LevelDB.Delete_Level(levelid);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class LevelComparer : IComparer<Level>
{
    private string _sortColumn;
    private bool _reverse;

    public LevelComparer(string sortExpression)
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

    public int Compare(Level a, Level b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "LevelName":
                retVal = String.Compare(a.LevelName, b.LevelName, StringComparison.InvariantCultureIgnoreCase);
                break;
           
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
