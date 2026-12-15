using System;

/// <summary>
/// Summary description for Category
/// </summary>
public class Category
{
    #region Category properties
    public int CatID { get; set; }
    public string CatName { get; set; }
    public string CatDesc { get; set; }
    public int Technician { get; set; }
    public string EmpName { get; set; }
    public int TransBy { get; set; }
    #endregion
	public Category()
	{
        CatID = 0;
        CatName = string.Empty;
        CatDesc = string.Empty;
        Technician = 0;
        EmpName = string.Empty;
        TransBy=0;
	}
    public Category(int catid, string cat, string catdesc)
    {
        CatID = catid;
        CatName = cat;
        CatDesc = catdesc;
        //Technician = tec;
        //EmpName = tecname;
    }
}
