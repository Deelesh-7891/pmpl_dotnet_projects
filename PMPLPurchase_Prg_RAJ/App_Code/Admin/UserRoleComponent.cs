using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for UserRoleComponent
/// </summary>
public class UserRoleComponent
{
	public UserRoleComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<UserRole> GetRoleList()
    {
        List<UserRole> roleList = new List<UserRole>();
        DataSet ds = UserRoleDB.GetUserRoleList();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            roleList.Add(new UserRole((String)row["RoleID"], (String)row["RoleName"]));
        }
        roleList.Insert(0, new UserRole("0", "---- Select ----"));
        return roleList;
    }
    /// <summary>
    /// To retrieve all user roles data
    /// </summary>
    /// <returns></returns>
    public List<UserRole> GetUserRolesData()
    {
        List<UserRole> userRole = new List<UserRole>();
        DataSet ds = UserRoleDB.GetUserRoles();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string roleCode = row["RoleID"].ToString();
            string roleName = row["RoleName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            //int transBy = Convert.ToInt32(row["Status"]);
            userRole.Add(new UserRole(roleCode, roleName, status));
        }
        //authors.Sort(new AuthorComparer(sortExpression));
        return userRole;
    }
    /// <summary>
    /// To retireve user role data by role id
    /// </summary>
    /// <param name="userRoleId"></param>
    /// <returns></returns>
    public List<UserRole> GetUserRolesData(int roleId)
    {
        List<UserRole> userRole = new List<UserRole>();
        DataSet ds = UserRoleDB.GetUserRoles(roleId);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string roleCode = row["RoleID"].ToString();
            string roleName = row["RoleName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            //int transBy = Convert.ToInt32(row["Status"]);
            userRole.Add(new UserRole(roleCode, roleName, status));
        }
        //authors.Sort(new AuthorComparer(sortExpression));
        return userRole;
    }

    public int AddUpdateUserRole(UserRole a)
    {
        return UserRoleDB.AddUpdateUserRole(a);
    }
}
