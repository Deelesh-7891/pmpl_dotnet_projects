using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for ItemComponent
/// </summary>
public class StockOutComponent
{
	public StockOutComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// To get the list of Item
    /// </summary>
    /// <returns></returns>
    public List<StockOut> GetItemData()
    {
        List<StockOut> itemlist = new List<StockOut>();
        DataSet ds = StockOutDB.GetItemData();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int SlLoc = Convert.ToInt16("source_loc");
            int DlLoc = Convert.ToInt16("stock_code");
            string ScRem = row["Remark"].ToString();
            string ScQut = row["qty"].ToString();
            string Recby = row["ReceivedBy"].ToString();
            string Isby = row["IssuedBy"].ToString();
            //bool manageBy = false;
            //if (row["ManageBySerialNo"] != System.DBNull.Value)
            //{
            //    manageBy = Convert.ToBoolean(row["ManageBySerialNo"]);
            //}
            int status = Convert.ToInt32(row["Status"]);
            itemlist.Add(new StockOut(SlLoc, DlLoc, ScRem, ScQut, Recby, Isby,  status));
        }
        return itemlist;
    }
    /// <summary>
    /// To get item data
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public StockOut GetItemData(string itemcode)
    {
        StockOut item = new StockOut();
        DataSet ds = StockOutDB.GetItemData(itemcode);
        if (ds.Tables[0].Rows.Count == 1)
        {
            item.SourceLocation = Convert.ToInt16(ds.Tables[0].Rows[0]["source_loc"].ToString());
            item.DestinationLocation = Convert.ToInt16(ds.Tables[0].Rows[0]["stock_code"].ToString());
            item.Remark = ds.Tables[0].Rows[0]["Remark"].ToString();
            item.ReceivedBy = ds.Tables[0].Rows[0]["Receivedby"].ToString();
            item.IssuedBy = ds.Tables[0].Rows[0]["IssuedBy"].ToString();
        }
        return item;
    }
    /// <summary>
    /// To get details of Item for given itemcode
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public List<StockOut> GetItemData1(string itemcode)
    {
        List<StockOut> itemlist = new List<StockOut>();
        DataSet ds = StockOutDB.GetItemData(itemcode);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int SlLoc = Convert.ToInt16("source_loc");
            int DlLoc = Convert.ToInt16("stock_code");
            string ScRem = row["Remark"].ToString();
            string ScQut = row["qty"].ToString();
            string Recby = row["ReceivedBy"].ToString();
            string Isby = row["IssuedBy"].ToString();

            //bool manageBy = false;
            //if (row["ManageBySerialNo"] != System.DBNull.Value)
            //{
            //    manageBy = Convert.ToBoolean(row["ManageBySerialNo"]);
            //}
            int status = Convert.ToInt32(row["Status"]);
            itemlist.Add(new StockOut(SlLoc, DlLoc, ScRem, ScQut, Recby, Isby, status));
        }
        return itemlist;
    }
    /// <summary>
    /// To add/update Item
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateItem(StockOut a)
    {
        return StockOutDB.AddUpdateItem(a);
    }
    /// <summary>
    /// To update Item status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_Item(StockOut a)
    {
        return StockOutDB.Status_Item(a);
    }
}

/// <summary>
/// Class to sort the data
/// </summary>    
public class StockOutComparer : IComparer<StockOut>
{
    private string _sortColumn;
    private bool _reverse;

    public StockOutComparer(string sortExpression)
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
    public int Compare(StockOut a, StockOut b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "SourceLocation":
                retVal = String.Compare(a.SourceLocation.ToString(), b.SourceLocation.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "DestinationLocation":
                retVal = String.Compare(a.DestinationLocation.ToString(), b.DestinationLocation.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Remark":
                retVal = String.Compare(a.Remark, b.Remark, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Receivedby":
                retVal = String.Compare(a.ReceivedBy, b.ReceivedBy, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "IssuedBy":
                retVal = String.Compare(a.IssuedBy, b.IssuedBy, StringComparison.InvariantCultureIgnoreCase);
                break;
         

        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
