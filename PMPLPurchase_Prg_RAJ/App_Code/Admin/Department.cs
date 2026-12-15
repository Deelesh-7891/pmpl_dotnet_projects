using System;

/// <summary>
/// Summary description for Department
/// </summary>
public class Department
{
    #region Department properties
    public int DeptID { get; set; }
    public string DeptName { get; set; }
    public string DeptDesc { get; set; }
    //public int LocID { get; set; }
    //public int PlantID { get; set; }
    //public string LocName { get; set; }
    //public string PlantName { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
	public Department()
	{
        DeptID = 0;
        DeptName = string.Empty;
        DeptDesc = string.Empty;
        //LocName = string.Empty;
        //PlantName = string.Empty;
        //LocID = 0;
        //PlantID = 0;
        Status = 1;
        
	}
    public Department(int dpid, string dpname, string dpdesc, int status)
    {
        DeptID = dpid;
        DeptName = dpname;
        DeptDesc = dpdesc;
        Status = status;
    }
    //public Department(int dpid, string dpname, string dpdesc, int lcid, string lcname, int plid, string plname, int status)
    //{
    //    DeptID = dpid;
    //    DeptName = dpname;
    //    DeptDesc = dpdesc;
    //    LocID = lcid;
    //    LocName = lcname;
    //    PlantID = plid;
    //    PlantName = plname;
    //    Status = status;
    //}
   
}
