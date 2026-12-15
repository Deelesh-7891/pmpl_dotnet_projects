using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for ItemComponent
/// </summary>
public class StockInComponent
{
	public StockInComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// To get the list of Item
    /// </summary>
    /// <returns></returns>
    public List<Stock> GetItemData()
    {
        List<Stock> itemlist = new List<Stock>();
        DataSet ds = StockInDB.GetItemData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int LcName = Convert.ToInt16("source_loc");
            int PrCode = Convert.ToInt16("stock_code");
            int prqty = Convert.ToInt16("qty");
            DateTime BiDate = Convert.ToDateTime("bill_date");
            string BiNo = row["bill_no"].ToString();
            decimal PrPrice = Convert.ToDecimal("price");
            decimal PrVat = Convert.ToDecimal("svat");
            string PrVendor = row["vender"].ToString();
            //bool manageBy = false;
            //if (row["ManageBySerialNo"] != System.DBNull.Value)
            //{
            //    manageBy = Convert.ToBoolean(row["ManageBySerialNo"]);
            //}
            int status = Convert.ToInt32(row["Status"]);
            itemlist.Add(new Stock(LcName, PrCode, prqty, BiDate, BiNo, PrPrice, PrVat, PrVendor, status));
        }
        return itemlist;
    }
    /// <summary>
    /// To get item data
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public Stock GetItemData(string itemcode)
    {
        Stock item = new Stock();
        DataSet ds = ItemDB.GetItemData(itemcode);
        if (ds.Tables[0].Rows.Count == 1)
        {
            item.LocationName = Convert.ToInt16(ds.Tables[0].Rows[0]["source_loc"].ToString());
            item.ProductCode = Convert.ToInt16(ds.Tables[0].Rows[0]["stock_code"].ToString());
            item.QTY = Convert.ToInt16(ds.Tables[0].Rows[0]["qty"].ToString());
            item.BillDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["bill_date"].ToString());
            item.BillNo = ds.Tables[0].Rows[0]["bill_no"].ToString();
            item.Price = Convert.ToDecimal(ds.Tables[0].Rows[0]["price"].ToString());
            item.Vat = Convert.ToDecimal(ds.Tables[0].Rows[0]["svat"].ToString());
            item.Vendor = ds.Tables[0].Rows[0]["vender"].ToString();
        }
        return item;
    }
    /// <summary>
    /// To get details of Item for given itemcode
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public List<Stock> GetItemData1(string itemcode)
    {
        List<Stock> itemlist = new List<Stock>();
        DataSet ds = StockInDB.GetItemData(itemcode);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int LcName = Convert.ToUInt16("source_loc");
            int PrCode = Convert.ToInt16("stock_code");
            int prqty = Convert.ToUInt16("qty");
            DateTime BiDate = Convert.ToDateTime("bill_date");
            string BiNo = row["bill_no"].ToString();
            decimal PrPrice = Convert.ToDecimal("price");
            decimal PrVat = Convert.ToDecimal("svat");
            string PrVendor = row["vender"].ToString();

            //bool manageBy = false;
            //if (row["ManageBySerialNo"] != System.DBNull.Value)
            //{
            //    manageBy = Convert.ToBoolean(row["ManageBySerialNo"]);
            //}
            int status = Convert.ToInt32(row["Status"]);
            itemlist.Add(new Stock(LcName, PrCode, prqty, BiDate, BiNo, PrPrice, PrVat, PrVendor, status));
        }
        return itemlist;
    }
    /// <summary>
    /// To add/update Item
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateItem(Stock a)
    {
        return StockInDB.AddUpdateItem(a);
    }
    /// <summary>
    /// To update Item status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_Item(Stock a)
    {
        return StockInDB.Status_Item(a);
    }
}

/// <summary>
/// Class to sort the data
/// </summary>    
public class StockComparer : IComparer<Stock>
{
    private string _sortColumn;
    private bool _reverse;

    public StockComparer(string sortExpression)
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
    public int Compare(Stock a, Stock b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "LocationName":
                retVal = String.Compare(a.LocationName.ToString(), b.LocationName.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ProductCode":
                retVal = String.Compare(a.ProductCode.ToString(), b.ProductCode.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "QTY":
                retVal = String.Compare(a.QTY.ToString(), b.QTY.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "BillDate":
                retVal = String.Compare(a.BillDate.ToString(), b.BillDate.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "BillNo":
                retVal = String.Compare(a.BillNo, b.BillNo, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Price":
                retVal = String.Compare(a.Price.ToString(), b.Price.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Vat":
                retVal = String.Compare(a.Vat.ToString(), b.Vat.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Vendor":
                retVal = String.Compare(a.Vendor, b.Vendor, StringComparison.InvariantCultureIgnoreCase);
                break;

        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
