using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for CategoryComponent
/// </summary>
public class CategoryComponent
{
	public CategoryComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Category data
    /// </summary>
    /// <returns></returns>
    public List<Category> GetCategoryData()
    {
        List<Category> categorylist = new List<Category>();
        DataSet ds = CategoryDB.GetCategoryData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int tecid = 0;
            int categoryid = Convert.ToInt32(row["CatID"]);
            string category = row["Category"].ToString();
            string catdesc = row["CatDesc"].ToString();
            //if (row["Technician"] == System.DBNull.Value)
            //{
            //    tecid = 0;
            //}
            //else
            //{
            //    tecid = Convert.ToInt32(row["Technician"]);
            //}
            //string tecname = row["EmpName"].ToString();
            categorylist.Add(new Category(categoryid, category, catdesc));
        }
        return categorylist;
    }
    /// <summary>
    /// To retireve Category data by Category id
    /// </summary>
    /// <param name="catid"></param>
    /// <returns></returns>
    public List<Category> GetCategoryData(int catid)
    {
        List<Category> categorylist = new List<Category>();
        DataSet ds = CategoryDB.GetCategoryData(catid);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int categoryid = Convert.ToInt32(row["CatID"]);
            string category = row["Category"].ToString();
            string catdesc = row["CatDesc"].ToString();
            //int tecid = Convert.ToInt32(row["Technician"]);
            //string tecname = row["EmpName"].ToString();
            categorylist.Add(new Category(categoryid, category, catdesc));
        }
        return categorylist;
    }
    /// <summary>
    /// To add/update Category
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateCategory(Category a)
    {
        return CategoryDB.AddUpdateCategory(a);
    }
    /// <summary>
    /// To Delete Category
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public int DeleteCategory(Hashtable ht)
    {
        return CategoryDB.DeleteCategory(ht);
    }
    
}
public class CategoryComparer : IComparer<Category>
{
    private string _sortColumn;
    private bool _reverse;

    public CategoryComparer(string sortExpression)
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

    public int Compare(Category a, Category b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "CatName":
                retVal = String.Compare(a.CatName, b.CatName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "CatDesc":
                retVal = String.Compare(a.CatDesc, b.CatDesc, StringComparison.InvariantCultureIgnoreCase);
                break;            
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}