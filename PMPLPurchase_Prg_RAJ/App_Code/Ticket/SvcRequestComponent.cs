using System;
using System.Data;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for SvcRequestComponent
/// </summary>
public class SvcRequestComponent
{
	public SvcRequestComponent()
	{
		//
	}
    public DataSet GetSvcReqData(string svcReqId)
    {
        return SvcRequestDB.GetSvcReqData(svcReqId);
    }
    public DataSet GetSvcReqList(StringBuilder sbCriteria)
    {
        return SvcRequestDB.GetSvcReqList(sbCriteria);
    }
    /// <summary>
    /// To add/update service request data
    /// </summary>
    /// <param name="objReq"></param>
    /// <returns></returns>
    public Hashtable AddUpdateRequest(SvcRequest objReq)
    {
        return SvcRequestDB.AddUpdateRequest(objReq);
    }
    /// <summary>
    /// To add/update request attachment data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public Hashtable AddUpdateAttach(SRAttachment a)
    {
        return SvcRequestDB.AddUpdateAttach(a);
    }
    /// <summary>
    /// To delete request attachment
    /// </summary>
    /// <param name="attachId"></param>
    /// <returns></returns>
    public int DeleteSRAttach(string attachId)
    {
        return SvcRequestDB.DeleteSRAttach(attachId);
    }
}
public class MailTrackComponent
{
    public MailTrackComponent()
    {
    }
    public int AddUpdateMailTrack( MailTrack objmailatrack)
    {
        return MailTrackDB.AddUpdateMailTrack(objmailatrack);
    }
}
