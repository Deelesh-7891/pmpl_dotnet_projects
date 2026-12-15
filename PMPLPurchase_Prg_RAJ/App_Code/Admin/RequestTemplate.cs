using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RequestTemplate
/// </summary>
public class RequestTemplate
{
    #region Request Template Properties
    public int TempID { get; set; }
    public string TempName { get; set; }
    public string TempComment { get; set; }
    public string TempStatus { get; set; }
    public int CatID { get; set; }
    public int SubCatID { get; set; }
    public string ItemCode { get; set; }
    public string TempSubject { get; set; }
    public string TempDesc { get; set; }
    public string TempResolution { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
    public RequestTemplate()
	{
		//
		// TODO: Add constructor logic here
		//
        TempID = 0;
        TempName = string.Empty;
        TempComment = string.Empty;
        TempStatus = string.Empty;
        CatID = 0;
        SubCatID = 0;
        ItemCode = string.Empty;
        TempSubject = string.Empty;
        TempDesc = string.Empty;
        TempResolution = string.Empty;
        Status = 1;
        TransBy = 0;
	}
    public RequestTemplate(int tempid,string tempname,string desc,string subject,string tempstatus,int status)
    {
        TempID = tempid;
        TempName = tempname;
        TempComment = desc;
        TempSubject = subject;
        TempStatus = tempstatus;
        Status = status;
    }
}
