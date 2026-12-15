using System;
using System.Data.SqlClient;

/// <summary>
/// Summary description for UserRole
/// </summary>
public class UserRole
{
	public string RoleCode { get; set; }
    public string RoleName { get; set; }
    //public bool ViewPerm { get; set; }
    //public bool AddPerm { get; set; }
    //public bool EditPerm { get; set; }
    //public bool DelPerm { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }

    public UserRole()
    {
        this.RoleCode = string.Empty;
        this.RoleName = string.Empty;
        //this.ViewPerm = false;
        //this.AddPerm = false;
        //this.EditPerm = false;
        //this.DelPerm = false;
        this.Status = 1;
    }
    public UserRole(string roleCode, string roleName)
    {
        this.RoleCode = roleCode;
        this.RoleName = roleName;
    }
    public UserRole(string roleCode, string roleName, int status)
    {
        this.RoleCode = roleCode;
        this.RoleName = roleName;
        this.Status = status;
    }
    public UserRole(string roleCode, string roleName, int status, int transBy)
    {
        this.RoleCode = roleCode;
        this.RoleName = roleName;
        this.Status = status;
        this.TransBy = transBy;
    }
}
