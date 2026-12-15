using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for SystemTypeComponent
/// </summary>
public class SystemTypeComponent
{
	public SystemTypeComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    
    /// <summary>
    /// To retrieve all SystemType   data
    /// </summary>
    /// <returns></returns>
    public List<SystemType> GetSystemData()
    {
        List<SystemType> SysTypeList = new List<SystemType>();
        DataSet ds =SystemTypeDB.GetSystemtypeData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int typeid = Convert.ToInt32(row["TypeID"]);
            string TypeDesc = Convert.ToString(row["TypeDesc"]);
            int status = Convert.ToInt32(row["Status"]);
            SysTypeList.Add(new SystemType(typeid, TypeDesc, status));
        }
       
        return SysTypeList;
    }
    /// <summary>
    /// To retireve system type data by typeid
    ///     
    /// </summary>
    /// <param name="typeid"></param>
    /// <returns></returns>
    public List<SystemType> GetSystemData(int typeid)
    {
        List<SystemType> systemtypeList = new List<SystemType>();
        DataSet ds =SystemTypeDB.GetSystemTypeData(typeid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int typeiD= Convert.ToInt32(row["TypeID"]);
            string typedesc = Convert.ToString(row["TypeDesc"]);
            int status = Convert.ToInt32(row["Status"]);
            systemtypeList.Add(new SystemType(typeiD, typedesc, status));
        }
        //authors.Sort(new AuthorComparer(sortExpression));
        return systemtypeList;
    }
    /// <summary>
    /// To add/update system type  data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateSysType(SystemType a)
    {
        return SystemTypeDB.AddUpdateSysType(a);
    }
    /// <summary>
    /// To activate/deactivate system type
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public static int SetsystemtypeStatus(Hashtable ht)
    {
        return  SystemTypeDB.SetSystemTypeStatus(ht);
    }
    public int Delete_Systype(int typeid)
    {
        return SystemTypeDB.Delete_Systype(typeid);
    }
}
/// <summary>
/// Summary description for System type Comparer
/// </summary>
public class SysTypeComparer : IComparer<SystemType>
{
    private string _sortColumn;
    private bool _reverse;

    public SysTypeComparer(string sortExpression)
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

    public int Compare(SystemType a, SystemType b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "TypeDesc":
                retVal = String.Compare(a.TypeDesc, b.TypeDesc, StringComparison.InvariantCultureIgnoreCase);
                break;
         }
        return (retVal * (_reverse ? -1 : 1));
    }
}
