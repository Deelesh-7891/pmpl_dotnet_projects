using System;

/// <summary>
/// Summary description for SvcRequest
/// </summary>
public class SvcRequest
{
    public string SRId { get; set; }
    public int CatId { get; set; }
    public int SubCatId { get; set; }
    public int ItemId { get; set; }
    public string SRSubject { get; set; }
    public string SRDesc { get; set; }
    public int RequestMode { get; set; }
    public int LevelID { get; set; }
    public int Priority { get; set; }
    public int UserId { get; set; }
    public string EmpCode { get; set; }
    public int RequestStatus { get; set; }
    public string SystemID { get; set; }
    public int AssignedTo { get; set; }
    public string DueByTime { get; set; }
    public string Resolution { get; set; }
    public string SLAName { get; set; }
    public string TemplateId { get; set; }
    public int TransBy { get; set; }

	public SvcRequest()
	{
        SRId = string.Empty;
        CatId = 0;
        SubCatId = 0;
        ItemId = 0;
        SRSubject = string.Empty;
        SRDesc= string.Empty;
        RequestMode = 0;
        LevelID = 0;
        Priority = 0;
        UserId = 0;
        EmpCode = string.Empty;
        RequestStatus = 0;
        SystemID = string.Empty;
        AssignedTo = 0;
        DueByTime = string.Empty;
        Resolution = string.Empty;
        SLAName = string.Empty;
        TemplateId = string.Empty;
	}
}
/// <summary>
/// Summary description for SRttachment
/// </summary>
public class SRAttachment
{
    #region Item Properties
    public string AttachID { get; set; }
    public string SRID { get; set; }
    public string FileName { get; set; }
    public string FileExtn { get; set; }
    public string Size { get; set; }
    public string Status { get; set; }
    #endregion

    public SRAttachment()
    {
        this.AttachID = string.Empty;
        this.SRID = string.Empty;
        this.FileName = string.Empty;
        this.FileExtn = string.Empty;
        this.Size = string.Empty;
        this.Status = string.Empty;
    }
}
public class MailTrack
{
    public int  SID{get;set;}
    public string  SRID{get;set;}
    public string Body{get;set;}
    public string FromName { get; set; }
    public string FromEmail { get; set; }
    public string ToEmail { get; set; }
    public string CcEmail { get; set; }
    public string BccEmail { get; set; }
    public int TransBy{ get; set; }
    public MailTrack()
    {
        this.SID = 0;
        this.SRID = string.Empty;
        this.Body = string.Empty;
        this.FromName = string.Empty;
        this.FromEmail = string.Empty;
        this.ToEmail = string.Empty;
        this.CcEmail = string.Empty;
        this.BccEmail = string.Empty;
        this.TransBy = 0;
    }
}