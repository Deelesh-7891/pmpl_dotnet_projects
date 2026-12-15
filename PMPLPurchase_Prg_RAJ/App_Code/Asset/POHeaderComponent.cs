using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Summary description for POHeaderComponent
/// </summary>
public class POHeaderComponent
{
    public POHeaderComponent()
    {
        //
    }
    /// <summary>
    /// To retrieve all PoHeader  data
    /// </summary>
    /// <returns></returns>
    public List<POHeader> GetPoHeaderData()
    {
        List<POHeader> pheaderList = new List<POHeader>();
        DataSet ds = POHeaderDB.GetPOHeader();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string pono = row["PONo"].ToString();
            string vendorcode = row["VendorCode"].ToString();
            string vendorname = row["VendorName"].ToString();
            string contperson = row["ContactPerson"].ToString();
            string vendrefno = row["VendRefNo"].ToString();
            string postdate = row["PostingDate"].ToString();
            string delivdate = row["DeliveryDate"].ToString();
            string docdate = row["DocDate"].ToString();
            string buyer = row["buyer"].ToString();
            string remarks = row["remarks"].ToString();
            int locid = Convert.ToInt32(row["LocID"]);
            string postatus = row["POStatus"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            string itemCode = row["ItemCode"].ToString();
            string itemname = row["ItemName"].ToString();
            string itemgroup = row["ItemGroup"].ToString();
            int quantity = Convert.ToInt32(row["Quantity"]);
            int storeid = Convert.ToInt32(row["StoreID"]);
            pheaderList.Add(new POHeader(pono, vendorcode, vendorname, contperson, vendrefno, postdate, delivdate, docdate, buyer, remarks, locid, postatus, status, itemCode, itemname, itemgroup, quantity, storeid));
        }
        return pheaderList;
    }   
    /// <summary>
    /// To add/update PoHeader data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdatePoHeader(POHeader a, POLine[] b)
    {
        return POHeaderDB.AddUpdatePOHeader(a, b);
    }
     public int DeleteGrpoAttach(string attachId)
    {
        return POHeaderDB.DeletepoAttach(attachId);
    }
    /// <summary>
    /// To Search PoHeader
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public static DataSet GetPOrderdata(StringBuilder sbCond)
    {
        return POHeaderDB.SetPOHStatus(sbCond);
    }
    public static DataSet GetPoDetails(string poNo)
    {
        return POHeaderDB.GetPoDetails(poNo);
    }    
}
/// <summary>
/// Class to sort the data
/// </summary>    
public class POLineComparer : IComparer<POLine>
{
    private string _sortColumn;
    private bool _reverse;

    public POLineComparer(string sortExpression)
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

    public int Compare(POLine a, POLine b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "ItemName":
                retVal = String.Compare(a.ItemName, b.ItemName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ItemGroup":
                retVal = String.Compare(a.ItemGroup, b.ItemGroup, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "StoreName":
                retVal = String.Compare(a.StoreName, b.StoreName, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
