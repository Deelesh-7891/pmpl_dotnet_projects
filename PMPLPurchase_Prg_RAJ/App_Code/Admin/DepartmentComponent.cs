using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for DepartmentComponent
/// </summary>
public class DepartmentComponent
{
	public DepartmentComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// To retrieve all Department data
    /// </summary>
    /// <returns></returns>
    public List<Department> GetDepartmentData()
    {
        List<Department> departmentlist = new List<Department>();
        DataSet ds = DepartmentDB.GetDepartmentData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            //int locid = 0;
            //int plantid = 0;
            string deptdesc = string.Empty;
            int deptid = Convert.ToInt32(row["DeptID"]);
            string deptname = row["DeptName"].ToString();
            //string deptdesc = row["DeptDesc"].ToString();
            if (row["DeptDesc"] == System.DBNull.Value)
            {
                deptdesc = string.Empty;
            }
            else
            {
                deptdesc = row["DeptDesc"].ToString();
            }
            //if (row["LocID"] == System.DBNull.Value)
            //{
            //    locid = 0;
            //}
            //else
            //{
            //    locid = Convert.ToInt32(row["LocID"]);
            //}
            //string locname = row["LocName"].ToString();
            //if (row["PlantID"] == System.DBNull.Value)
            //{
            //    plantid = 0;
            //}
            //else
            //{
            //    plantid = Convert.ToInt32(row["PlantID"]);
            //}
            //string plantname = row["PlantName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            departmentlist.Add(new Department(deptid, deptname, deptdesc,status));
            //departmentlist.Add(new Department(deptid, deptname, deptdesc, locid, locname, plantid, plantname, status));
        }
        return departmentlist;
    }
    /// <summary>
    /// To retireve department data by department id
    /// </summary>
    /// <param name="dpid"></param>
    /// <returns></returns>
    public List<Department> GetDepartmentData(int dpid)
    {
        List<Department> departmentlist = new List<Department>();
        DataSet ds = DepartmentDB.GetDepartmentData(dpid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string deptdesc = string.Empty;
            int deptid = Convert.ToInt32(row["DeptID"]);
            string deptname = row["DeptName"].ToString();
            //string deptdesc = row["DeptDesc"].ToString();
            if (row["DeptDesc"] == System.DBNull.Value)
            {
                deptdesc = string.Empty;
            }
            else
            {
                deptdesc = row["DeptDesc"].ToString();
            }
            //int locid = Convert.ToInt32(row["LocID"]);
            //string locname = row["LocName"].ToString();
            //int plantid = Convert.ToInt32(row["PlantID"]);
            //string plantname = row["PlantName"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            departmentlist.Add(new Department(deptid, deptname, deptdesc, status));
            //departmentlist.Add(new Department(deptid, deptname, deptdesc, locid, locname, plantid, plantname, status));
        }
        return departmentlist;
    }
    /// <summary>
    /// To add/update Department
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateDepartment(Department a)
    {
        return DepartmentDB.AddUpdateDepartment(a);
    }
    /// <summary>
    /// To update department status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetDepartmentStatus(Hashtable htUser)
    {
        return DepartmentDB.SetDepartmentStatus(htUser);
    }
}

/// <summary>
/// Class to sort the data
/// </summary>    
public class DepartmentComparer : IComparer<Department>
{
    private string _sortColumn;
    private bool _reverse;

    public DepartmentComparer(string sortExpression)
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

    public int Compare(Department a, Department b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "DeptName":
                retVal = String.Compare(a.DeptName, b.DeptName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "DeptDesc":
                retVal = String.Compare(a.DeptDesc, b.DeptDesc, StringComparison.InvariantCultureIgnoreCase);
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
