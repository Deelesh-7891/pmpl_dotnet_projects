using System;

/// <summary>
/// Summary description for Role
/// </summary>
public class Role
{
    #region Role properties
    public string RoleID { get; set; }
    public string RoleName { get; set; }
    public char TransMode { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
    public Role()
	{
        RoleID = string.Empty;
        RoleName = string.Empty;
        TransMode = 'I';
        Status = 1;
        TransBy = 0;
	}
    public Role(string rid, string rname, int status)
    {
        RoleID = rid;
        RoleName = rname;
        Status = status;
    }
}
