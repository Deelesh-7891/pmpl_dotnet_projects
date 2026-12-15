using System;

/// <summary>
/// Summary description for MyProfile
/// </summary>
public class MyProfile
{
    public int UserID { get; set; }
    public string LoginName { get; set; }
    public string RoleID { get; set; }
    public string RoleName { get; set; }
    public string EmpCode { get; set; }
    public string EmpName { get; set; }
    public string EmailId { get; set; }
    public string DeptId { get; set; }
    public string ViewRequest { get; set; }
    public string FullName { get; set; }
    public int Status { get; set; }

	public MyProfile()
	{
        this.UserID = 0;
        this.LoginName = string.Empty;
        this.RoleID = string.Empty;
        this.RoleName = string.Empty;
        this.EmpCode = string.Empty;
        this.EmpName = string.Empty;
        this.EmailId = string.Empty;
        this.DeptId = string.Empty;
        this.ViewRequest = string.Empty;
        this.FullName = string.Empty;
        this.Status = 0;
	}
}
