using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for ItemGroupComponent
/// </summary>
public class ItemGroupComponent
{
	public ItemGroupComponent()
	{
	}
    /// <summary>
    /// To get the list of ItemGroup
    /// </summary>
    /// <returns></returns>
    public List<ItemGroup> GetItemGroupData()
    {
        List<ItemGroup> itemgrouplist = new List<ItemGroup>();
        DataSet ds = ItemGroupDB.GetItemGroupData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string igcode = row["cat_code"].ToString();
            string igname = row["cat_name"].ToString();
           // string igdesc = row["cat_desc"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            itemgrouplist.Add(new ItemGroup(igcode, igname, status));
        }
        return itemgrouplist;
    }
    /// <summary>
    /// To get details of ItemGroup for given itemgroup
    /// </summary>
    /// <param name="itemgrcode"></param>
    /// <returns></returns>
    public List<ItemGroup> GetItemGroupData(string itemgrcode)
    {
        List<ItemGroup> itemgrouplist = new List<ItemGroup>();
        DataSet ds = ItemGroupDB.GetItemGroupData(itemgrcode);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string igcode = row["CategoryCode"].ToString();
            string igname = row["CategoryName"].ToString();
            string igdesc = row["Description"].ToString();
            int status = Convert.ToInt32(row["Status"]);
        }
        return itemgrouplist;
    }
    /// <summary>
    /// To add/update ItemGroup
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateItemGroup(ItemGroup a)
    {
        return ItemGroupDB.AddUpdateItemGroup(a);
    }
    /// <summary>
    /// To update ItemGroup status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_ItemGroup(ItemGroup a)
    {
        return ItemGroupDB.Status_ItemGroup(a);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class ItemGroupComparer : IComparer<ItemGroup>
{
    private string _sortColumn;
    private bool _reverse;

    public ItemGroupComparer(string sortExpression)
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
    public int Compare(ItemGroup a, ItemGroup b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "CategoryCode":
                retVal = String.Compare(a.CategoryCode, b.CategoryCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "CategoryName":
                retVal = String.Compare(a.CategoryName, b.CategoryName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Description":
                retVal = string.Compare(a.Description, b.Description, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}