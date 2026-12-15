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
/// Summary description for InventoryTransfer
/// </summary>
public class InventoryTransfer
{
    #region Inventory Transfer Properties
    public int InvTransID { get; set; }
    public int InventoryNo { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public string ItemGroup { get; set; }
    public bool ManageBySerNo { get; set; }
    public int FromLocID { get; set; }
    public int FromStoreID { get; set; }
    public int ToLocID { get; set; }
    public int ToStoreID { get; set; }
    public int TransferQty { get; set; }
    public string ItemStatus { get; set; }
    public string StrMsg { get; set; }
    public string Success { get; set; }
    public int TransBy { get; set; }
    #endregion
    public InventoryTransfer()
	{
		//
		// TODO: Add constructor logic here
		//
        InvTransID = 0;
        InventoryNo = 0;
        ItemCode = string.Empty;
        ItemName = string.Empty;
        ItemGroup = string.Empty;
        ManageBySerNo = true;
        FromLocID = 0;
        FromStoreID = 0;
        ToLocID = 0;
        ToStoreID = 0;
        TransferQty = 0;
        ItemStatus = string.Empty;
        StrMsg = string.Empty;
        Success = string.Empty;
        TransBy = 0;
	}
}

public class InventoryTransferSerial
{
    #region Inventory Transfer Serial Properties
    public int ItmTransSerialID { get; set; }
    public int InvTransID { get; set; }
    //public int InvNo { get; set; }
    public int InvSerialID { get; set; }
    public string ItemCode { get; set; }
    public string SerialNum { get; set; }
    public string ItemStatus { get; set; }
    #endregion
    public InventoryTransferSerial()
    {
        ItmTransSerialID = 0;
        //InvNo = 0;
        InvTransID = 0;
        InvSerialID = 0;
        ItemCode = string.Empty;
        SerialNum = string.Empty;
        ItemStatus = string.Empty;
    }
}


public class GRPOTransfer
{
    #region GRPOTransfer properties
    public int InventoryNo{get;set;}
    public int GRPONo{get;set;}  
	public string ItemCode{get;set;}
	public string ItemName{get;set;}
	public string  ItemGroup{get;set;}  
	public bool ManageBySerNo{get;set;}  
	public int LocID{get;set;}
	public int StoreID{get;set;}
    public int TransferQty { get; set; }
	public int TransBy{get;set;}
	public string Success{get;set;}
    public string StrMsg { get; set; }

    #endregion
    public GRPOTransfer()
    {
        InventoryNo=0;
        GRPONo=0;  
	    ItemCode= string.Empty;
	    ItemName= string.Empty;
	    ItemGroup= string.Empty;  
	    ManageBySerNo= false;
        StrMsg = string.Empty;
	    LocID=0;
	    StoreID=0;
        TransferQty= 0;
	    TransBy=0;
        Success = string.Empty;
    }
}

public class GRPOInventorySerial
{
    #region GRPOInventorySerial Properties
    public int InventoryNo{get;set;}
    public string ItemCode{get;set;}
    public string SerialNum{get;set;}
    public Boolean serialcheck { get; set; }
    public string MfrSerialNum{get;set;}
    public string MfrDate{get;set;}
    public string ExpireDate{get;set;}
    public string MfrWarantyStartDt{get;set;}
    public string MfrWarantyEndDt{get;set;}
    public string Manufacturer{get;set;}
    public string MakeType{get;set;}
    public string PurchaseDate{get;set;}
    public int GRPONo{get;set;}
    public string InvoiceNo{get;set;}
    public string Invoicedate{get;set;}
    public string Remarks{get;set;}
    public string ItemStatus{get;set;}
    public string ModelNo { get; set; }
    public string ConfigDetail { get; set; }
    public int TransBy{get;set;}
    #endregion
    public GRPOInventorySerial()
    {
        InventoryNo=0;
        ItemCode=string.Empty;
        SerialNum=string.Empty;
        serialcheck = true;
        MfrSerialNum =string.Empty;
        MfrDate=string.Empty;
        ExpireDate=string.Empty;		
        MfrWarantyStartDt=string.Empty;
        MfrWarantyEndDt=string.Empty;
        Manufacturer=string.Empty;
        MakeType=string.Empty;
        PurchaseDate=string.Empty;
        GRPONo=0;
        InvoiceNo=string.Empty;
        Invoicedate=string.Empty;
        Remarks=string.Empty;
        ItemStatus=string.Empty;
        ModelNo = string.Empty;
        ConfigDetail = string.Empty;
        TransBy=0;
    }
}
