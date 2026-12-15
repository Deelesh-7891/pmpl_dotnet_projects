using System;
using System.Data;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for RoleComponent
/// </summary>
public class RoleComponent
{
	public RoleComponent()
	{
	}
    /// <summary>
    /// To retrieve all Role data
    /// </summary>
    /// <returns></returns>
    public List<Role> GetRoleData()
    {
        //List<Plant> plantlist = new List<User>();
        List<Role> rolelist = new List<Role>();
        DataSet ds = RoleDB.GetRoleData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string roleid = row["RoleID"].ToString();
            string rolename = row["RoleName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            rolelist.Add(new Role(roleid, rolename, status));
        }
        return rolelist;
    }
    /// <summary>
    /// To retireve Role data by plantid
    /// </summary>
    /// <param name="rlid"></param>
    /// <returns></returns>
    public List<Role> GetRoleData(string rlid)
    {
        List<Role> rolelist = new List<Role>();
        DataSet ds = RoleDB.GetRoleData(rlid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string roleid = row["RoleID"].ToString();
            string rolename = row["RoleName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            rolelist.Add(new Role(roleid, rolename, status));
        }
        return rolelist;
    }
    /// <summary>
    /// To add/update Role
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateRole(Role a)
    {
        return RoleDB.AddUpdateRole(a);
    }
    /// <summary>
    /// To update role status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetRoleStatus(Hashtable htUser)
    {
        return RoleDB.SetRoleStatus(htUser);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class RoleComparer : IComparer<Role>
{
    private string _sortColumn;
    private bool _reverse;

    public RoleComparer(string sortExpression)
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

    public int Compare(Role a, Role b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "RoleID":
                retVal = String.Compare(a.RoleID, b.RoleID, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "RoleName":
                retVal = String.Compare(a.RoleName, b.RoleName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
