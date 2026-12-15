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
/// Summary description for GRPO
/// </summary>
public class GRPO
{
    #region GRPO Header Properties
    public int GRPONo { get; set; }    
    public string VendorCode { get; set; }
    public string VendorName { get; set; }
    public string ContactPerson { get; set; }
    public string VendRefNo { get; set; }
    public string PostingDate { get; set; }
    public string DeliveryDate { get; set; }
    public string DocDate { get; set; }
    public string Buyer { get; set; }
    public string Remarks { get; set; }
    public int LocID { get; set; }
    public string LocName{get;set;}
    public string CreatedOn { get; set; }
    public string GRPOStatus { get; set; }
    public string StrMsg { get; set; }
    public string Success { get; set; }
    public int TransBy { get; set; }
    #endregion

	public GRPO()
	{
        GRPONo = 0;
        VendorCode = string.Empty;
        VendorName = string.Empty;
        ContactPerson = string.Empty;
        VendRefNo = string.Empty;
        PostingDate = string.Empty;
        DeliveryDate = string.Empty;
        DocDate = string.Empty;
        Buyer = string.Empty;
        Remarks = string.Empty;
        LocID = 0;
        StrMsg = string.Empty;
        GRPOStatus = string.Empty;
        CreatedOn = string.Empty;
        Success = string.Empty;
        TransBy = 0;
	}
    public GRPO(int grpono,string vendcode,string vendname,int locid,string locname,string grpostatus,string createdon)
    {
        GRPONo = grpono;
        VendorCode = vendcode;
        VendorName = vendname;
        LocID = locid;
        LocName = locname;
        GRPOStatus = grpostatus;
        CreatedOn = createdon;
    }
}
public class GRPOLine
{
    #region GRPO Line Properties
    public int GRPOLineId { get; set; }
    public int GRPONo { get; set; }
    public string RefPONo { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public string ItemGroup { get; set; }
    public int Quantity { get; set; }
    public int StoreID { get; set; }
    public int TransBy { get; set; }
    #endregion
    public GRPOLine()
    {
        GRPOLineId = 0;
        GRPONo = 0;
        RefPONo = string.Empty;
        ItemCode = string.Empty;
        ItemName = string.Empty;
        ItemGroup = string.Empty;
        Quantity = 0;
        StoreID = 0;
        TransBy = 0;
    }

  
}
public class GRPOAttachment
{
    #region Item Properties
    public string AttachID { get; set; }
    public int GRPONO { get; set; }
    public string FileName { get; set; }
    public string FileExtn { get; set; }
    public string Size { get; set; }
    public string Status { get; set; }
    public int Cnt { get; set; }
    #endregion

    public GRPOAttachment()
    {
        this.AttachID = string.Empty;
        this.GRPONO = 0;
        this.FileExtn = string.Empty;
        this.FileName = string.Empty;
        this.Size = string.Empty;
        this.Status = string.Empty;
        this.Cnt = 0;
    }
}
