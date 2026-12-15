using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for SubCategoryComponent
/// </summary>
public class SubCategoryComponent
{
	public SubCategoryComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// to get subcategory list
    /// </summary>
    /// <returns></returns>
    public List<SubCategory> GetSubCategoryData()
    {
        List<SubCategory> subcategorylist = new List<SubCategory>();
        DataSet ds = SubCategoryDB.GetSubCategoryData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int subcatid = Convert.ToInt32(row["SubCatID"]);
            string subcatname = row["SubCatName"].ToString();
            string subcatdesc = row["SubCatDesc"].ToString();
            int catid = Convert.ToInt32(row["CatID"].ToString());
            string catname = row["Category"].ToString();
            subcategorylist.Add(new SubCategory(subcatid, subcatname, subcatdesc, catid, catname));
        }
        return subcategorylist;
    }
    /// <summary>
    /// to get the list of subcategory for subcategory id
    /// </summary>
    /// <param name="scatid"></param>
    /// <returns></returns>
    public List<SubCategory> GetSubCategoryData(int scatid)
    {
        List<SubCategory> subcategorylist = new List<SubCategory>();
        DataSet ds = SubCategoryDB.GetSubCategoryData(scatid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int subcatid = Convert.ToInt32(row["SubCatID"]);
            string subcatname = row["SubCatName"].ToString();
            string subcatdesc = row["SubCatDesc"].ToString();
            int catid = Convert.ToInt32(row["CatID"].ToString());
            string catname = row["Category"].ToString();
            subcategorylist.Add(new SubCategory(subcatid, subcatname, subcatdesc, catid, catname));
        }
        return subcategorylist;
    }
    /// <summary>
    /// add/update subcategory
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateSubCategory(SubCategory a)
    {
        return SubCategoryDB.AddUpdateSubCategory(a);
    }
    /// <summary>
    /// Delete Sub Category
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public int DeleteSubCategory(Hashtable ht)
    {
        return SubCategoryDB.DeleteSubCategory(ht);
    }
}
public class SubCategoryComparer : IComparer<SubCategory>
{
    private string _sortColumn;
    private bool _reverse;

    public SubCategoryComparer(string sortExpression)
    {
        _reverse = sortExpression.ToLowerInvariant().EndsWith(" desc");
        if (_reverse)
        {
            _sortColumn = sortExpression.Substring(0, sortExpression.Length - 5);
        }
        else
        {
            _sortColumn = sortExpression;
        }
    }

    public int Compare(SubCategory a, SubCategory b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "SubCatName":
                retVal = String.Compare(a.SubCatName, b.SubCatName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "SubCatDesc":
                retVal = String.Compare(a.SubCatDesc, b.SubCatDesc, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Category":
                retVal = String.Compare(a.Category, b.Category, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
