using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for ItemComponent
/// </summary>
public class ItemComponent
{
	public ItemComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// To get the list of Item
    /// </summary>
    /// <returns></returns>
    public List<Item> GetItemData()
    {
        List<Item> itemlist = new List<Item>();
        DataSet ds = ItemDB.GetItemData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int prcateg = Convert.ToInt32("cat_id");
            string prcode = row["stock_code"].ToString();
            string prname = row["name"].ToString();
            decimal prgrp = Convert.ToDecimal("price");
            decimal prVat = Convert.ToDecimal("vat");
            string prden = row["denom"].ToString();
            string prqty = row["piamges"].ToString();
            string prdes = row["des"].ToString();
            //bool manageBy = false;
            //if (row["ManageBySerialNo"] != System.DBNull.Value)
            //{
            //    manageBy = Convert.ToBoolean(row["ManageBySerialNo"]);
            //}
            string status = row["Status"].ToString();
            itemlist.Add(new Item(prcateg, prcode, prname, prgrp, prVat, prden, prqty, prdes, status));
        }
        return itemlist;
    }
    /// <summary>
    /// To get item data
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public Item GetItemData(string itemcode)
    {
        Item item = new Item();
        DataSet ds = ItemDB.GetItemData(itemcode);
        if (ds.Tables[0].Rows.Count == 1)
        {
            item.ProductCategory = Convert.ToInt32(ds.Tables[0].Rows[0]["cat_id"].ToString());
            item.ProductCode = ds.Tables[0].Rows[0]["stock_code"].ToString();
            item.ProductName = ds.Tables[0].Rows[0]["name"].ToString();
            item.Price = Convert.ToDecimal(ds.Tables[0].Rows[0]["price"].ToString());
            item.Vat = Convert.ToDecimal(ds.Tables[0].Rows[0]["vat"].ToString());
            // item.ManageBy = Convert.ToBoolean(ds.Tables[0].Rows[0]["ManageBySerialNo"].ToString());
            item.Denomination = ds.Tables[0].Rows[0]["denom"].ToString();
            item.MinQty = ds.Tables[0].Rows[0]["piamges"].ToString();
            item.Description = ds.Tables[0].Rows[0]["des"].ToString();
        }
        return item;
    }
    /// <summary>
    /// To get details of Item for given itemcode
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public List<Item> GetItemData1(string itemcode)
    {
        List<Item> itemlist = new List<Item>();
        DataSet ds = ItemDB.GetItemData(itemcode);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int prcateg = Convert.ToInt32(row["cat_id"]);
            string prcode = row["stock_code"].ToString();
            string prname = row["name"].ToString();
            decimal prgrp = Convert.ToDecimal("price");
            decimal prVat = Convert.ToDecimal("vat");
            string prden = row["denom"].ToString();
            string prqty = row["piamges"].ToString();
            string prdes = row["des"].ToString();
            //bool manageBy = false;
            //if (row["ManageBySerialNo"] != System.DBNull.Value)
            //{
            //    manageBy = Convert.ToBoolean(row["ManageBySerialNo"]);
            //}
            int status = Convert.ToInt32(row["Status"]);
            //itemlist.Add(new Item(prcateg, prcode, prname, prgrp, prVat, prden, prqty, prdes, status));
        }
        return itemlist;
    }
    /// <summary>
    /// To add/update Item
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateItem(Item a)
    {
        return ItemDB.AddUpdateItem(a);
    }
    /// <summary>
    /// To update Item status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_Item(Item a)
    {
        return ItemDB.Status_Item(a);
    }
}

/// <summary>
/// Class to sort the data
/// </summary>    
public class ItemComparer : IComparer<Item>
{
    private string _sortColumn;
    private bool _reverse;

    public ItemComparer(string sortExpression)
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
    public int Compare(Item a, Item b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ProductCode":
                retVal = String.Compare(a.ProductCode, b.ProductCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ProductName":
                retVal = String.Compare(a.ProductName, b.ProductName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ProductCategory":
                retVal = String.Compare(a.ProductCategory.ToString(), b.ProductCategory.ToString(), StringComparison.InvariantCultureIgnoreCase);
            break;
            case "Price":
                retVal = String.Compare(a.Price.ToString(), b.Price.ToString(), StringComparison.InvariantCultureIgnoreCase);
            break;
            case "Vat":
                retVal = String.Compare(a.Vat.ToString(), b.Vat.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Denomination":
                retVal = String.Compare(a.Denomination, b.Denomination, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "MinQty":
                retVal = String.Compare(a.MinQty, b.MinQty,  StringComparison.InvariantCultureIgnoreCase);
                break;

        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
