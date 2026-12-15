using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for SystemAllocation
/// </summary>
public class SystemAllocation
{
    #region SystemAllocation
    public int SysAllID	{get;set;}
    public int UserID {get;set;}
    public string EmpCode { get; set; }
    public string SystemID {get;set;}
    public int LocID { get; set; }
    public string LocName { get; set; }
    public int DeptID { get; set; }
    public string AllocDate { get; set; }
    public string DeptName { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    public char TransMode { get; set; }
    #endregion
    public SystemAllocation()
	{
        SysAllID=0;	
        UserID=0;
        SystemID=string.Empty;
        LocID = 0;
        LocName = string.Empty;
        DeptID = 0;
        DeptName = string.Empty;
        UserID = 0;
        EmpCode = string.Empty;
        Status=0;
        AllocDate = string.Empty;
        TransMode = 'I';
        TransBy = 0;
	}
    public SystemAllocation(int sysallid,int userid,string systemid,int locid,string locname,int deptid,string deptname,string empcode, string allocDate, int status)
    {
        SysAllID = sysallid;
        UserID = userid;
        SystemID = systemid;
        LocID = locid;
        LocName = locname;
        DeptID = deptid;
        DeptName = deptname;
        EmpCode = empcode;
        AllocDate = allocDate;
        Status = status;
    }
}
