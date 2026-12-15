using System;

/// <summary>
/// Summary description for SubCategory
/// </summary>
public class SubCategory
{
    #region SubCategory properties
    public int SubCatID { get; set; }
    public string SubCatName { get; set; }
    public string SubCatDesc { get; set; }
    public int CatID { get; set; }
    public string Category { get; set; }
    public int TransBy { get; set; }
    #endregion
	public SubCategory()
	{
        SubCatID = 0;
        SubCatName = string.Empty;
        SubCatDesc = string.Empty;
        CatID = 0;
        Category = string.Empty;
        TransBy = 0;
	}
    public SubCategory(int scatid,string scatname,string scatdesc,int catid,string catname)
    {
        SubCatID = scatid;
        SubCatName = scatname;
        SubCatDesc = scatdesc;
        CatID = catid;
        Category = catname;
    }
}
