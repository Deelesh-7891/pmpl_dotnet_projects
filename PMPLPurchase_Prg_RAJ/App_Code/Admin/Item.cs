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
public class Item
{
    #region Item Properties

    public int id { get; set; }
    public int ProductCategory { get; set; }
   public string ProductCode { get; set; }
   public string ProductName { get; set; }
   public decimal Price { get; set; }
   public Decimal Vat { get; set; }
   public string Denomination { get; set; }
   public string MinQty { get; set; }
   public string Description { get; set; }
    public char TransMode { get; set; }
    public string Status { get; set; }
    public int TransBy { get; set; }
    #endregion

	public Item()
	{
        ProductCategory = int.MaxValue;
        ProductCode = string.Empty;
        ProductName = string.Empty;
        Price = decimal.MaxValue;
        Vat = Decimal.MaxValue;
        Denomination = string.Empty;
        MinQty = string.Empty;
        Description = string.Empty;
        Status = "1";
        TransMode = 'I';
        TransBy = 0;
	}
    public Item( int prcateg, string prcode, string prname, decimal prgrp, Decimal prVat, string prden, string prqty, string prdes, string status)
    {
        ProductCategory = prcateg;
        ProductCode = prcode;
        ProductName = prname;
        Price = prgrp;
        Vat = prVat;
        Denomination = prden;
        MinQty = prqty;
        Description = prdes;
        Status = status;
    }
}
