using System;

/// <summary>
/// Summary description for ProblemType
/// </summary>
public class ProblemType
{
    #region Plant properties
    public int ProbID { get; set; }
    public string ProbDesc { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
	public ProblemType()
	{
        ProbID = 0;
        ProbDesc = string.Empty;
        Status = 1;
        TransBy = 0;
	}
    public ProblemType(int ptid, string ptdesc, int status)
    {
        ProbID = ptid;
        ProbDesc = ptdesc;
        Status = status;
    }
}
