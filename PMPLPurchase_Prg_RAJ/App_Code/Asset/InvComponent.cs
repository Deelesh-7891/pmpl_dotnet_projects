using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Summary description for InventComponent
/// </summary>
public class InventComponent
{
	public InventComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Inventory  data
    /// </summary>
    /// <returns></returns>
    public List<Inventory> GetPoHeaderData()
    {
        List<Inventory> inventoryList = new List<Inventory>();
        DataSet ds =InventoryDB.GetInventory();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int inventoryno =Convert.ToInt32(row["InventoryNo"]);
            string itemcode = row["ItemCode"].ToString();
            string itemname = row["ItemName"].ToString();
            string itemgroup = row["ItemGroup"].ToString();
            bool managebyserno =Convert.ToBoolean(row["ManageBySerNo"]);
            int quantity =Convert.ToInt32(row["Quantity"]);
            int storeid = Convert.ToInt32(row["StoreID"]);
            int locid =Convert.ToInt32( row["LocID"]);
            string itemstatus = row["ItemStatus"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            inventoryList.Add(new Inventory(inventoryno, itemcode, itemname, itemgroup, managebyserno,quantity, storeid, locid, itemstatus,status));
        }
        return inventoryList;
    }
    /// <summary>
    /// To add/update inventory data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateInventory(Inventory a, InventorySerial[] b)
    {
        return InventoryDB.AddUpdateInventory(a, b);
    }
    /// <summary>
    /// To Search InventoryData
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public static DataSet GetInvdata(StringBuilder sbCond)
    {
        return InventoryDB.SetInvStatus(sbCond);
    }
    /// <summary>
    /// To Search inventory
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public static DataSet GetInventorydata(StringBuilder sbCond)
    {
        return InventoryDB.SetInventoryStatus(sbCond);
    }
    public static DataSet GetInventory(int inventoryno)
    {
        return InventoryDB.GetInventory(inventoryno);
    }
    /// <summary>
    /// To get inventory item details by inventory no
    /// </summary>
    /// <param name="inventNo"></param>
    /// <returns></returns>
    public static DataSet GetItemDetails(int inventNo)
    {
        return InventoryDB.GetItemDetails(inventNo);
    }
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class InventorySerialComparer : IComparer<InventorySerial>
{
    private string _sortColumn;
    private bool _reverse;

    public InventorySerialComparer(string sortExpression)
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

    public int Compare(InventorySerial a, InventorySerial b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ItemCode":
                retVal = String.Compare(a.ItemCode, b.ItemCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            //case "ItemGroup":
            //    retVal = String.Compare(a.ItemGroup, b.ItemGroup, StringComparison.InvariantCultureIgnoreCase);
            //    break;
            //case "StoreName":
            //    retVal = String.Compare(a.StoreName, b.StoreName, StringComparison.InvariantCultureIgnoreCase);
            //    break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
