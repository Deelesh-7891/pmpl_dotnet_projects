using System;

/// <summary>
/// Summary description for Store
/// </summary>
public class Store
{
    #region Store properties
    public int StoreID { get; set; }
    public string StoreName { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion

	public Store()
	{
        StoreID = 0;
        StoreName = string.Empty;
        LocID = 0;
        LocName = string.Empty;
        Status = 1;
        TransBy = 0;
	}
    public Store(int stid, string stname, int lcid,string locname, int status)
    {
        StoreID = stid;
        StoreName = stname;
        LocID = lcid;
        LocName = locname;
        Status = status;
    }
}
