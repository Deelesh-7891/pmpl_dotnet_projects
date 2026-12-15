using System;

/// <summary>
/// Summary description for ItemGroup
/// </summary>
public class ItemGroup
{
    #region ItemGroup Properties
    public string CategoryCode { get; set; }
    public string CategoryName { get; set; }
    public char TransMode { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
    public string Description { get; set; }
    public ItemGroup()
	{
        CategoryCode = string.Empty;
        CategoryName = string.Empty;
        Description = string.Empty;
        Status = 1;
        TransMode = 'I';
        TransBy = 0;
	}
    public ItemGroup(string igcode,string igname, int status)
    {
        CategoryCode = igcode;
        CategoryName = igname;
       // Description = igdesc;
        Status = status;
    }
}
