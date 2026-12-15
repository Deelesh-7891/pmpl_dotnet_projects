using System;

/// <summary>
/// Summary description for Designation
/// </summary>
public class Designation
{
    #region Designation properties
    public int DesigID { get; set; }
    public string DesigName { get; set; }    
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
	public Designation()
	{
        DesigID = 0;
        DesigName = string.Empty;
        Status = 1;
        TransBy = 0;
	}
    public Designation(int dsid, string dsname, int status)
    {
        DesigID = dsid;
        DesigName = dsname;
        Status = status;
    }
}
