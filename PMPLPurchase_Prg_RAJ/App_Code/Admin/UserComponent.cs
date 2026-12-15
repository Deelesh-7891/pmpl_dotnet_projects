using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for UserComponent
/// </summary>
public class UserComponent
{
	public UserComponent()
	{
		//
	}

    /// <summary>
    /// To retrieve all users  data
    /// </summary>
    /// <returns></returns>
    public List<User> GetUserData()
    {
        List<User> userList = new List<User>();
        DataSet ds = UserDB.GetUserData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int userId = Convert.ToInt32(row["UserID"]);
            string loginName = row["LoginName"].ToString();
            string pswd = row["Password"].ToString();
            string roleId = row["RoleID"].ToString();
            string roleName = row["RoleName"].ToString();
            string empCode = row["EmpCode"].ToString();
            string empName = row["EmpName1"].ToString();
            string per1mn = row["Person1MN"].ToString();
            string per1ln = row["Person1LN"].ToString();
            string fullname = row["EmpName"].ToString();
            int desigId = Convert.ToInt32(row["DesigID"]);
            string desigName = row["DesigName"].ToString();
            int deptID = Convert.ToInt32(row["DeptID"]);
            string deptName = row["DeptName"].ToString();
            string contactNo = row["ContactNo"].ToString();
            string extn = row["Extn"].ToString();
            string mobile = row["Mobile"].ToString();
            string otherNo = row["Other"].ToString();
            string emailId = row["EmailID"].ToString();
            string viewReq = row["ViewRequest"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            int locid = Convert.ToInt32(row["LocID"]);
            userList.Add(new User(userId, loginName, pswd, roleId, roleName, empCode, empName, desigId, desigName, deptID, deptName, contactNo, extn, mobile, otherNo, emailId, viewReq, status, locid, per1mn, per1ln, fullname));
        }
        //userList.Sort(new UserComparer(sortExpression));
        return userList;
    }

    public List<User> GetUserData(string ccode, string cname)
    {
        List<User> userList = new List<User>();
        DataSet ds = UserDB.GetUserData(ccode,cname);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int userId = Convert.ToInt32(row["UserID"]);
            string loginName = row["LoginName"].ToString();
            string pswd = row["Password"].ToString();
            string roleId = row["RoleID"].ToString();
            string roleName = row["RoleName"].ToString();
            string empCode = row["EmpCode"].ToString();
            string empName = row["EmpName1"].ToString();
            string per1mn = row["Person1MN"].ToString();
            string per1ln = row["Person1LN"].ToString();
            string fullname = row["EmpName"].ToString();
            int desigId = Convert.ToInt32(row["DesigID"]);
            string desigName = row["DesigName"].ToString();
            int deptID = Convert.ToInt32(row["DeptID"]);
            string deptName = row["DeptName"].ToString();
            string contactNo = row["ContactNo"].ToString();
            string extn = row["Extn"].ToString();
            string mobile = row["Mobile"].ToString();
            string otherNo = row["Other"].ToString();
            string emailId = row["EmailID"].ToString();
            string viewReq = row["ViewRequest"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            int locid = Convert.ToInt32(row["LocID"]);
            userList.Add(new User(userId, loginName, pswd, roleId, roleName, empCode, empName, desigId, desigName, deptID, deptName, contactNo, extn, mobile, otherNo, emailId, viewReq, status, locid, per1mn, per1ln, fullname));
        }
        //userList.Sort(new UserComparer(sortExpression));
        return userList;
    }

    /// <summary>
    /// To retireve user data by user id
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public List<User> GetUserData(int userId)
    {
        List<User> userList = new List<User>();
        DataSet ds = UserDB.GetUserData(userId);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            //int userId = Convert.ToInt32(row["UserID"]);
            string loginName = row["LoginName"].ToString();
            string pswd = row["Password"].ToString();
            string roleId = row["RoleID"].ToString();
            string roleName = row["RoleName"].ToString();
            string empCode = row["EmpCode"].ToString();
            string empName = row["EmpName1"].ToString();
            string per1mn = row["Person1MN"].ToString();
            string per1ln = row["Person1LN"].ToString();
            string fullname = row["EmpName"].ToString();
            int desigId = Convert.ToInt32(row["DesigID"]);
            string desigName = row["DesigName"].ToString();
            int deptID = Convert.ToInt32(row["DeptID"]);
            string deptName = row["DeptName"].ToString();
            string contactNo = row["ContactNo"].ToString();
            string extn = row["Extn"].ToString();
            string mobile = row["Mobile"].ToString();
            string otherNo = row["Other"].ToString();
            string emailId = row["EmailID"].ToString();
            string viewReq = row["ViewRequest"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            int locid = Convert.ToInt32(row["LocID"]);
            userList.Add(new User(userId, loginName, pswd, roleId, roleName, empCode, empName, desigId, desigName, deptID, deptName, contactNo, extn, mobile, otherNo, emailId, viewReq, status, locid, per1mn, per1ln, fullname));
        }
        //authors.Sort(new AuthorComparer(sortExpression));
        return userList;
    }
    /// <summary>
    /// To retireve user data by emp code
    /// </summary>
    /// <param name="empCode"></param>
    /// <returns></returns>
    public User GetUserData(string empCode)
    {
        User user = new User();
        DataSet ds = UserDB.GetUserData(empCode);
        if (ds.Tables[0].Rows.Count == 1)
        {
            user.UserId = Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"]);
            user.LoginName = ds.Tables[0].Rows[0]["LoginName"].ToString();
            user.EmpName = ds.Tables[0].Rows[0]["EmpName"].ToString();
            user.DesigId = Convert.ToInt32(ds.Tables[0].Rows[0]["DesigID"]);
            user.DesigName = ds.Tables[0].Rows[0]["DesigName"].ToString();
            user.DeptId = Convert.ToInt32(ds.Tables[0].Rows[0]["DeptID"]);
            user.DeptName = ds.Tables[0].Rows[0]["DeptName"].ToString();
            user.ContactNo = ds.Tables[0].Rows[0]["ContactNo"].ToString();
            user.Extn = ds.Tables[0].Rows[0]["Extn"].ToString();
            user.Mobile = ds.Tables[0].Rows[0]["Mobile"].ToString();
            user.OtherNo = ds.Tables[0].Rows[0]["Other"].ToString();
            user.EmailId = ds.Tables[0].Rows[0]["EmailID"].ToString();
            user.FullName = ds.Tables[0].Rows[0]["FullName"].ToString();
            //user.ViewRequest = ds.Tables[0].Rows[0]["ViewRequest"].ToString();
            user.Status = Convert.ToInt32(ds.Tables[0].Rows[0]["Status"]);
        }
        return user;
    }
    /// <summary>
    /// To add/update user data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateUser(User a)
    {
        return UserDB.AddUpdateUser(a);
    }
    /// <summary>
    /// To activate/deactivate user
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public static int SetUserStatus(Hashtable ht)
    {
        return UserDB.SetUserStatus(ht);
    }
    /// <summary>
    /// To change user password
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int ChangeUserPswd(User a)
    {
        return UserDB.ChangeUserPswd(a);
    }
    public int ChangeUserPswdadmin(User a)
    {
        return UserDB.ChangeUserPswdadmin(a);
    }
}
/// <summary>
/// Summary description for UserComparer
/// </summary>
public class UserComparer : IComparer<User>
{
    private string _sortColumn;
    private bool _reverse;

    public UserComparer(string sortExpression)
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

    public int Compare(User a, User b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "LoginName":
                retVal = String.Compare(a.LoginName, b.LoginName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "EmpCode":
                retVal = String.Compare(a.EmpCode, b.EmpCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "EmpName":
                retVal = String.Compare(a.EmpName, b.EmpName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "RoleName":
                retVal = String.Compare(a.RoleName, b.RoleName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "DesigName":
                retVal = String.Compare(a.DeptName, b.DeptName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "DeptName":
                retVal = String.Compare(a.DeptName, b.DeptName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "EmailID":
                retVal = String.Compare(a.EmailId, b.EmailId, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
