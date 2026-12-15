using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for Item
/// </summary>
public class Stock
{
    #region Item Properties
    public int LocationName { get; set; }
    public int ProductCode { get; set; }
    public decimal QTY { get; set; }
    public DateTime BillDate { get; set; }
    public string BillNo { get; set; }
    public decimal Price { get; set; }
    public decimal Vat { get; set; }
    public string Vendor { get; set; }
    public char TransMode { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion

	public Stock()
	{
        LocationName = int.MaxValue;
        ProductCode = int.MaxValue;
        QTY = decimal.MaxValue;
        BillDate = DateTime.Today.Date;
        BillNo = string.Empty;
        Price = decimal.MaxValue;
        Vat = decimal.MaxValue;
        Vendor = String.Empty;
        Status = 1;
        TransMode = 'I';
        TransBy = 0;
	}
    public Stock(int LcName, int PrCode, decimal prqty, DateTime BiDate, String BiNo, decimal PrPrice, decimal PrVat, String PrVendor,  int status)
    {
        LocationName = LcName;
        ProductCode = PrCode;
        QTY = prqty;
        BillDate = BiDate;
        BillNo = BiNo;
        Price = PrPrice;
        Vat = PrVat;
        Vendor = PrVendor;
        Status = status;
    }
}
