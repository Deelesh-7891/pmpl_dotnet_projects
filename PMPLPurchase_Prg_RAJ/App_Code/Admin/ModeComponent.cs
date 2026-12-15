using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for ModeComponent
/// </summary>
public class ModeComponent
{
	public ModeComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// To retrieve all mode data
    /// </summary>
    /// <returns></returns>
    public List<Mode> GetModeData()
    {
        List<Mode> Modelist = new List<Mode>();
        DataSet ds =ModeDB.GetModeData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int Modeid = Convert.ToInt32(row["ModeID"]);
            string Modename = row["ModeName"].ToString();
            string  Modedesc = row["ModeDesc"].ToString();
            Modelist.Add(new Mode(Modeid, Modename, Modedesc));
        }
        return Modelist;
    }
    /// <summary>
    /// To retireve Mode  data by Mode id
    /// </summary>
    /// <param name="Modeid"></param>
    /// <returns></returns>
    public List<Mode> GetModeData(int Modeid)
    {
        List<Mode> Modelist = new List<Mode>();
        DataSet ds =ModeDB.GetModeData(Modeid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int  modeid = Convert.ToInt32(row["ModeID"]);
            string Modename = row["ModeName"].ToString();
            string Modedesc = row["ModeDesc"].ToString();
            Modelist.Add(new Mode(modeid, Modename, Modedesc));
        }       
        return Modelist;
    }
    /// <summary>
    /// To add/update Mode
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateMode(Mode a)
    {
        return ModeDB.AddUpdateMode(a);
    }
    /// <summary>
    /// To Delete Mode 
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int DeleteMode(int modeid)
    {
        return ModeDB.Delete_Mode(modeid);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class ModeComparer : IComparer<Mode>
{
    private string _sortColumn;
    private bool _reverse;

    public ModeComparer(string sortExpression)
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

    public int Compare(Mode a, Mode b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ModeName":
                retVal = String.Compare(a.ModeName, b.ModeName, StringComparison.InvariantCultureIgnoreCase);
                break;
           
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
