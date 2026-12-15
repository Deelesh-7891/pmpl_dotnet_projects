using System;

/// <summary>
/// Summary description for Solution
/// </summary>
public class Solution
{
    #region Item Properties
    public int SolID { get; set; }
    public string Title { get; set; }
    public string Contents { get; set; }
    public string Topic { get; set; }
    public string Keywords { get; set; }
    public string Comments { get; set; }
    public string  Attachment{get;set;}
    public bool PublishInSSP { get; set; }
    public int No_Views { get; set; }
    public string Status { get; set; }
    public string ApprovedOn { get; set; }
    public int ApprovedBy { get; set; }
    public string CreatedOn { get; set; }
    public int CreatedBy { get; set; }  
    public int TransBy { get; set; }
    #endregion

    public Solution()
    {
        this.SolID = 0;
        this.Title = string.Empty;
        this.Contents = string.Empty;
        this.Topic = string.Empty;
        this.Keywords = string.Empty;
        this.Comments = string.Empty;
        this.Attachment = string.Empty;
        this.PublishInSSP = false;
        this.No_Views = 0;
        this.Status = string.Empty;
        this.ApprovedOn = string.Empty;
        this.ApprovedBy = 0;
        this.CreatedOn = string.Empty;
        this.CreatedBy = 0;
        this.TransBy = 0;
    }
    public Solution(int solid, string title, string contents, string topic, string keyword,string comments,string attachment, bool pubInssp,int no_views, string status,string apprOn,int apprby,string createdon,int createdby)
    {
        this.SolID = solid;
        this.Title = title;
        this.Contents = contents;
        this.Topic = topic;
        this.Keywords = keyword;
        this.Comments = comments;
        this.Attachment = attachment;
        this.PublishInSSP = pubInssp;
        this.No_Views = no_views;
        this.Status = status;
        this.ApprovedOn = apprOn;
        this.ApprovedBy = apprby;
        this.CreatedOn = createdon;
        this.CreatedBy = createdby;
    }
}
public class KBAttachment
{ 
    #region Item Properties
    public string AttachID { get; set; }
    public int SolID { get; set; }
    public string FileName { get; set; }
    public string FileExtn { get; set; }
    public string Size { get; set; }
    public string Status { get; set; }
    #endregion

    public KBAttachment()
    {
        this.AttachID = string.Empty;
        this.SolID = 0;
        this.FileExtn = string.Empty;
        this.FileName = string.Empty;
        this.Size = string.Empty;
        this.Status = string.Empty;
    }
}
