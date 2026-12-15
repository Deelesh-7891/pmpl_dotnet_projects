using System;

/// <summary>
/// Summary description for User
/// </summary>
public class User
{
    public int UserId { get; set; }
    public string LoginName { get; set; }
    public string CurrentPswd { get; set; }
    public string RoleId { get; set; }
    public string RoleName { get; set; }
    public string EmpCode { get; set; }
    public string Person1MN { get; set; }
    public string Person1LN { get; set; }
    public string EmpName { get; set; }
    public string EmpName1 { get; set; }
    public int DesigId { get; set; }
    public string DesigName { get; set; }
    public int DeptId { get; set; }
    public int LocID { get; set; }
    public string DeptName { get; set; }
    public string ContactNo { get; set; }
    public string Extn { get; set; }
    public string Mobile { get; set; }
    public string OtherNo { get; set; }
    public string EmailId { get; set; }
    public string ViewRequest { get; set; }
    public string FullName { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    public bool Flag_pwd { get; set; }
    public string NewPswd { get; set; }

	public User()
	{
        this.UserId = 0;
        this.LoginName = string.Empty;
        this.CurrentPswd = string.Empty;
        this.RoleId = string.Empty;
        this.RoleName = string.Empty;
        this.EmpCode = string.Empty;
        this.EmpName = string.Empty;
        this.Person1MN = string.Empty;
        this.Person1LN = string.Empty;
        this.EmpName1 = string.Empty;
        this.DesigId = 0;
        this.LocID = 0;
        this.DesigName = string.Empty;
        this.DeptId = 0;
        this.DeptName = string.Empty;
        this.ContactNo = string.Empty;
        this.Extn = string.Empty;
        this.Mobile = string.Empty;
        this.OtherNo = string.Empty;
        this.EmailId = string.Empty;
        this.ViewRequest = string.Empty;
        this.FullName = string.Empty;
        this.Status = 0;
        this.Flag_pwd = false;
        this.NewPswd = string.Empty;
	}
    public User(int userId, string loginId)
    {
        this.UserId = userId;
        this.LoginName = loginId;
        this.CurrentPswd = string.Empty;
        this.RoleId = string.Empty;
        this.RoleName = string.Empty;
        this.EmpCode = string.Empty;
        this.EmpName = string.Empty;
        this.DesigId = 0;
        this.DesigName = string.Empty;
        this.DeptId = 0;
        this.DeptName = string.Empty;
        this.ContactNo = string.Empty;
        this.Extn = string.Empty;
        this.Mobile = string.Empty;
        this.OtherNo = string.Empty;
        this.EmailId = string.Empty;
        this.ViewRequest = string.Empty;
        this.Status = 0;
        this.Flag_pwd = false;
        this.NewPswd = string.Empty;
    }
    public User(int userId, string loginName, string currentPswd, string roleId, string roleName, string empCode, string empName, int designId, string desigName, int deptId, string deptName, string contactNo, string extn, string mobile, string otherNo, string emailId, string viewReq, int status, int lcid, string per1mn, string per1ln, string fnm)
    {
        this.UserId = userId;
        this.LoginName = loginName;
        this.CurrentPswd = currentPswd;
        this.RoleId = roleId;
        this.RoleName = roleName;
        this.EmpCode = empCode;
        this.EmpName = empName;
        this.Person1MN = per1mn;
        this.Person1LN = per1ln;
        this.EmpName1 = fnm;
        this.DesigId = designId;
        this.DesigName = desigName;
        this.DeptId = deptId;
        this.DeptName = deptName;
        this.ContactNo = contactNo;
        this.Extn = extn;
        this.Mobile = mobile;
        this.OtherNo = otherNo;
        this.EmailId = emailId;
        this.ViewRequest = viewReq;
        this.Status = status;
        this.NewPswd = string.Empty;
        this.LocID = lcid;
    }
}
