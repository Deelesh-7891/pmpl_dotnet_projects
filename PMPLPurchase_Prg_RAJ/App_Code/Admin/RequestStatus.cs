using System;

/// <summary>
/// Summary description for RequestStatus
/// </summary>
public class RequestStatus
{
    #region RequestStatus properties
    public int StatusID { get; set; }
    public string StatusName { get; set; }
    public string StatusDesc { get; set; }
    public int TransBy { get; set; }
    #endregion
	public RequestStatus()
	{
        StatusID = 0;
        StatusName = string.Empty;
        StatusDesc = string.Empty;
        TransBy = 0;
	}
    public RequestStatus(int statid, string statusname, string statusdesc)
    {
        StatusID = statid;
        StatusName = statusname;
        StatusDesc = statusdesc;
    }
}
