using System;


/// <summary>
/// Summary description for SwAsset
/// </summary>
public class SwAsset
{ 
   #region Vendor properties
    public int ProdID { get; set; }
    public string ProdName { get; set; }
    public string ProdDesc { get; set; }
    public string Version { get; set; }
    public string SwType { get; set; }
    public int No_License { get; set; }
    public int No_Installation { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion

	public SwAsset()
	{
        this.ProdID = 0;
        this.ProdName = string.Empty;
        this.ProdDesc = string.Empty;
        this.Version = string.Empty;
        this.SwType = string.Empty;
        this.No_License = 0;
        this.No_Installation = 0;
        this.TransBy = 0;
	}    
    public SwAsset(int prodid, string prodname, string proddesc, string version, string swtype, int nolicense, int noinstallation, int status)
    {
        this.ProdID = prodid;
        this.ProdName = prodname;
        this.ProdDesc = proddesc;
        this.Version = version;
        this.SwType = swtype;
        this.No_License = nolicense;
        this.No_Installation = noinstallation;
        this.Status = status;    
    }
}
public class SwLicense
{
    public int SwLicID { get; set; }
    public int ProdID { get; set; }
    public int VendID { get; set; }
    public string VendName { get; set; }
    public string PurchDate { get; set; }
    public int No_License { get; set; }
    public string ExpDate { get; set; }
    public string RenewDate { get; set; }
    public int POAttachID { get; set; }
    public int IsExpired { get; set; }

    public SwLicense()
    {
        this.SwLicID = 0;
        this.ProdID = 0;
        this.VendID = 0;
        this.VendName = string.Empty;
        this.PurchDate = string.Empty;
        this.No_License = 0;
        this.ExpDate = string.Empty;
        this.RenewDate = string.Empty;
        this.POAttachID = 0;
        this.IsExpired = 0;
    }
    public SwLicense(int swLicId, int vendId, string vendName, int noLicence, string purchDate, string expDate, string renewDate, int isExpired)
    {
        this.SwLicID = swLicId;
        this.VendID = vendId;
        this.VendName = vendName;
        this.No_License = noLicence;
        this.PurchDate = purchDate;
        this.ExpDate = expDate;
        this.RenewDate = renewDate;
        this.IsExpired = isExpired;
    }
}
