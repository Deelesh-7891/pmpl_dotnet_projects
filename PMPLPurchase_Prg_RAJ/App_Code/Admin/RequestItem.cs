using System;

/// <summary>
/// Summary description for RequestItem
/// </summary>
public class RequestItem
{
    #region RequestItem properties
    public int ReqItmID { get; set; }
    public string ReqItem { get; set; }
    public int CatID { get; set; }
    public string Category { get; set; }
    public int SubCatID { get; set; }
    public string SubCatName { get; set; }
    public int TransBy { get; set; }
    #endregion
	public RequestItem()
	{
        ReqItmID = 0;
        ReqItem = string.Empty;
        CatID = 0;
        Category = string.Empty;
        SubCatID = 0;
        SubCatName = string.Empty;
        TransBy = 0;
	}
    public RequestItem(int rqid, string rqitm, int catid, string catname, int subcatid, string subcatname)
    {
        ReqItmID = rqid;
        ReqItem = rqitm;
        CatID = catid;
        Category = catname;
        SubCatID = subcatid;
        SubCatName = subcatname;
    }
}
