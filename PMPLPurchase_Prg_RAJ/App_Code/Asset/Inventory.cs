using System;

/// <summary>
/// Summary description for Inventory
/// </summary>
public class Inventory
{
    public int InventoryNo { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public string ItemGroup { get; set; }
    public bool ManageBySerNo { get; set; }
    public int Quantity { get; set; }
    public int StoreID { get; set; }
    public int LocID { get; set; }
    public string ItemStatus { get; set; }   
    public int Status { get; set; }
    public int TransBy { get; set; }
    public string Success { get; set; }
    public string StrMsg { get; set; }
	public Inventory()
	{
        this.InventoryNo = 0;
        this.ItemCode = string.Empty;
        this.ItemName = string.Empty;
        this.ItemGroup = string.Empty;
        this.ManageBySerNo =false;
        this.Quantity = 0;
        this.StoreID = 0;
        this.LocID = 0;
        this.ItemStatus = string.Empty;      
        this.Status = 0;
        this.Success = string.Empty;
        this.StrMsg = string.Empty;
	}
    public Inventory(int InventoryNo)
    {
        this.InventoryNo = InventoryNo;
        this.ItemCode = string.Empty;
        this.ItemName = string.Empty;
        this.ItemGroup = string.Empty;
        this.ManageBySerNo= false;
        this.Quantity = 0;
        this.StoreID = 0;
        this.LocID = 0;
        this.ItemStatus = string.Empty;
        this.Status = 0;      
    }
    public Inventory(int inventryno, string itemcode, string itemname, string itemgroup, bool mangebyserno, int quantity, int storeid, int locid, string itemstatus,int status)
    {
        this.InventoryNo = inventryno;
        this.ItemCode = itemcode;
        this.ItemName = itemname;
        this.ItemGroup = itemgroup;
        this.ManageBySerNo = mangebyserno;
        this.Quantity =quantity;
        this.StoreID =storeid;
        this.LocID =locid;
        this.ItemStatus =ItemStatus;
        this.Status =status;      
    }
}
public class InventorySerial
{
    public int InvSerialID { get; set; }
    public int InventoryNo { get; set; }
    public string ItemCode { get; set; }
    public string SerialNum { get; set; }
    public string MfrSerialNum { get; set; }
    public string MfrDate { get; set; }
    public string ExpireDate { get; set; }
    public string MfrWarantyStartDt { get; set; }
    public string MfrWarantyEndDt { get; set; }
    public string Manufacturer { get; set; }
    public string MakeType { get; set; }
    public string PurchaseDate { get; set; }
    public string ScanDoc { get; set; }
    public int RefGRPONo { get; set; }
    public string InvoiceNo { get; set; }
    public string Invoicedate { get; set; }
    public string Remarks { get; set; }
    public string ItemStatus { get; set; }
    public string ModelNo { get; set; }
    public string ConfigDetail { get; set; }
    public string RAM { get; set; }
    public string HDD { get; set; }
    public string Processor { get; set; }
    public string TabIMEINo { get; set; }
    public string TabSIMNo { get; set; }
    public bool SerialCheck { get; set; }
    public int TransBy { get; set; }
    public string Success { get; set; }
    public InventorySerial()
    {
        this.InvSerialID = 0;
        this.InventoryNo = 0;
        this.ItemCode = string.Empty;
        this.SerialNum = string.Empty;
        this.MfrSerialNum = string.Empty;
        this.MfrDate = string.Empty;
        this.ExpireDate = string.Empty;
        this.MfrWarantyStartDt = string.Empty;
        this.MfrWarantyEndDt = string.Empty;
        this.Manufacturer = string.Empty;
        this.MakeType = string.Empty;
        this.PurchaseDate = string.Empty;
        this.ScanDoc = string.Empty;
        this.RefGRPONo = 0;
        this.InvoiceNo = string.Empty;
        this.Invoicedate = string.Empty;
        this.Remarks = string.Empty;
        this.ItemStatus = string.Empty;
        this.ModelNo = string.Empty;
        this.ConfigDetail = string.Empty;
        this.RAM = string.Empty;
        this.HDD = string.Empty;
        this.Processor = string.Empty;
        this.TabIMEINo = string.Empty;
        this.TabSIMNo = string.Empty;
        this.SerialCheck = false;
        this.Success = string.Empty;
    }
    public InventorySerial(int inventoryno)
    {
        this.InventoryNo = inventoryno;
        this.ItemCode = string.Empty;
        this.SerialNum = string.Empty;
        this.MfrSerialNum = string.Empty;
        this.MfrDate = string.Empty;
        this.ExpireDate = string.Empty;
        this.MfrWarantyStartDt = string.Empty;
        this.MfrWarantyEndDt = string.Empty;
        this.Manufacturer = string.Empty;
        this.MakeType = string.Empty;
        this.PurchaseDate = string.Empty;
        this.ScanDoc = string.Empty;
        this.InvoiceNo = string.Empty;
        this.Invoicedate = string.Empty;
        this.Remarks = string.Empty;
        this.ItemStatus = string.Empty;
        this.ModelNo = string.Empty;
        this.ConfigDetail = string.Empty;
        this.RAM = string.Empty;
        this.HDD = string.Empty;
        this.Processor = string.Empty;
        this.TabIMEINo = string.Empty;
        this.TabSIMNo = string.Empty;
        this.Success = string.Empty;
        this.SerialCheck = false;
    }
    public InventorySerial(int inventoryno, string itemcode, string serialno, string mfrserialnum, string mfrdate, string expirydate, string mfrwarantystartDt, string mfrwarantyendDt, string manufacturer, string maketype, string purchasedate, string scandoc, string InvoiceNo, string Invoicedate, string Remarks, string itemstatus,string Modelno,string Configdetail,string RAM, string HDD, string Processor, string TabIMEINo, string TabSIMNo)
    {
        this.InventoryNo = inventoryno;
        this.ItemCode = itemcode;
        this.SerialNum = serialno;
        this.MfrSerialNum = mfrserialnum;
        this.MfrDate =mfrdate;
        this.ExpireDate =expirydate;
        this.MfrWarantyStartDt =mfrwarantystartDt;
        this.MfrWarantyEndDt =MfrWarantyEndDt;
        this.Manufacturer =manufacturer;
        this.MakeType =maketype;
        this.PurchaseDate =purchasedate;
        this.ScanDoc =scandoc;
        this.InvoiceNo =InvoiceNo;
        this.Invoicedate =Invoicedate;
        this.Remarks =Remarks;
        this.ItemStatus =itemstatus;
        this.ModelNo =Modelno;
        this.ConfigDetail = Configdetail;
        this.RAM = RAM;
        this.HDD = HDD;
        this.Processor = Processor;
        this.TabIMEINo = TabIMEINo;
        this.TabSIMNo = TabSIMNo;
    }
}
