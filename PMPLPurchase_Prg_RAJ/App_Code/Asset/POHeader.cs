using System;


/// <summary>
/// Summary description for POHeader
/// </summary>
public class POHeader
{
    public int PoID { get; set; }
    public string PONo { get; set; }
    public string VendorCode	 { get; set; }
    public string VendorName { get; set; }
    public string ContactPerson { get; set; }
    public string VendRefNo { get; set; }
    public string PostingDate { get; set; }
    public string DeliveryDate { get; set; }
    public string DocDate { get; set; }
    public string buyer	 { get; set; }
    public string remarks { get; set; }
    public int LocID { get; set; }
    public string POStatus { get; set; }
    public string Mobile1 { get; set; }
    public string LandLineNo1 { get; set; }
    public string EmailID1 { get; set; }
    public string StrMsg { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    public string Success { get; set; }

	public POHeader()
	{   
        this.PoID=0;
        this.PONo = string.Empty;
        this.VendorCode = string.Empty;
        this.VendorName = string.Empty;      
        this.ContactPerson = string.Empty;
        this.VendRefNo = string.Empty;
        this.PostingDate = string.Empty;
        this.DeliveryDate = string.Empty;
        this.DocDate = string.Empty;
        this.buyer = string.Empty;
        this.remarks = string.Empty;
        this.LocID = 0;
        this.POStatus = string.Empty;
        this.Mobile1 = string.Empty;
        this.LandLineNo1 = string.Empty;
        this.EmailID1 = string.Empty;
        this.Status = 0;
        this.Success = string.Empty;
	}
    public POHeader(string Pono)
    {
        this.PONo = Pono;
        this.VendorCode = string.Empty;
        this.VendorName = string.Empty;
        this.ContactPerson = string.Empty;
        this.VendRefNo = string.Empty;
        this.PostingDate = string.Empty;
        this.DeliveryDate = string.Empty;
        this.DocDate = string.Empty;
        this.buyer = string.Empty;
        this.remarks = string.Empty;
        this.LocID = 0;
        this.POStatus = string.Empty;
        this.Mobile1 = string.Empty;
        this.LandLineNo1 = string.Empty;
        this.EmailID1 = string.Empty;
        StrMsg = string.Empty;
        this.Status = 0;
    }
    public POHeader(string Pono,string vendCode,string vendName,string contPerson,string vendRefno,string postDate,string delivDate,string docDate,string byer,string remarks,int locid,string postatus,int status,string itemcode,string itemname,string itemgroup,int quantity,int storeid)
    {
        this.PONo = Pono;
        this.VendorCode =vendCode;
        this.VendorName = vendName;
        this.ContactPerson = contPerson;
        this.VendRefNo =vendRefno;
        this.PostingDate =postDate;
        this.DeliveryDate =delivDate;
        this.DocDate = docDate;
        this.buyer = byer;
        this.remarks =remarks;
        this.LocID = locid;
        this.POStatus =postDate;
        this.Status = status;
    }
}
public class POLine
{
    public int PLNo { get; set; }
    public int PONo { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public string ItemGroup { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int StoreID { get; set; }
    public string StoreName { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    public string Success { get; set; }

    public POLine()
    {
        this.PLNo = 0;
        this.PONo = 0;
        this.ItemCode = string.Empty;
        this.ItemName = string.Empty;
        this.ItemGroup = string.Empty;
        this.Quantity = 0;
        this.UnitPrice = 0;
        this.TotalPrice = 0;
        this.StoreID = 0;
        this.StoreName = string.Empty;
        this.Status = 0;
        this.Success = string.Empty;
    }
    public POLine(int Pono)
    {
        this.PONo = Pono;
        this.ItemCode = string.Empty;
        this.ItemName = string.Empty;
        this.ItemGroup = string.Empty;
        this.Quantity = 0;
        this.UnitPrice = 0;
        this.TotalPrice = 0;
        this.StoreName = string.Empty;
        this.Status = 0;
    }
    public POLine(int Pono,string itemcode, string itemname, string itemgroup, int quantity,decimal unitprice,decimal totalprice, string storename,int status)
    {
        this.PONo = Pono;
        this.ItemCode = itemcode;
        this.ItemName = itemname;
        this.ItemGroup = itemgroup;
        this.Quantity = quantity;
        this.UnitPrice = unitprice;
        this.TotalPrice = totalprice;
        this.StoreName = storename;
        this.Status = status;
    }
}

public class POAttachment
{
    #region Item Properties
    public string AttachID { get; set; }
    public string PONo { get; set; }
    public string FileName { get; set; }
    public string FileExtn { get; set; }
    public string Size { get; set; }
    public string Status { get; set; }
    public int Cnt { get; set; }
    #endregion

    public POAttachment()
    {
        this.AttachID = string.Empty;
        this.PONo = string.Empty;
        this.FileExtn = string.Empty;
        this.FileName = string.Empty;
        this.Size = string.Empty;
        this.Status = string.Empty;
        this.Cnt = 0;
    }
}