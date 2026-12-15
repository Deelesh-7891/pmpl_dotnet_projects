using System;

/// <summary>
/// Summary description for AMCMaster
/// </summary>
public class AMCMaster
{ 
    #region Item Properties    
    public int AID {get;set;}
    public int AMCID { get; set; }
    public string SystemID { get; set; }
    public char Mode { get; set; }
    public bool ISAMC { get; set; }
    public decimal Amc_Amount { get; set; }
    public string SerialNum { get; set; }
    public string ProductNo { get; set; }
    #endregion
	public AMCMaster()
	{
        this.AID = 0;
        this.AMCID = 0;
        this.SystemID = string.Empty;
        this.Mode = 'I';
        this.ISAMC = false;
        this.Amc_Amount = 0;
        this.SerialNum = string.Empty;
        this.ProductNo = string.Empty;
	}
    public AMCMaster(int aid,int amcid,string systemid,bool isamc,decimal amcamount)
    {
        AID = 0;
        AMCID = amcid;
        SystemID = systemid;
        ISAMC = isamc;
        Amc_Amount = amcamount;
    }
}
public class AMCAttachment
{
    #region Item Properties
    public string AttachID { get; set; }
    public int AMCID { get; set; }
    public string FileName { get; set; }
    public string FileExtn { get; set; }
    public string Size { get; set; }
    public string Status { get; set; }
    public int Cnt { get; set; }
    #endregion

    public AMCAttachment()
    {
        this.AttachID = string.Empty;
        this.AMCID = 0;
        this.FileExtn = string.Empty;
        this.FileName = string.Empty;
        this.Size = string.Empty;
        this.Status = string.Empty;
        this.Cnt = 0;
    }
}
