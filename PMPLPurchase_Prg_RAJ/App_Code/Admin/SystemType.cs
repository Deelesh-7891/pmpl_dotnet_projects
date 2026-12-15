using System;


/// <summary>
/// Summary description for SystemType
/// </summary>
public class SystemType
{
    #region System Type properties
    public int TypeID { get; set; }
    public string TypeDesc { get; set; }   
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
	public SystemType()
	{
        TypeID = 0;
        TypeDesc = string.Empty;        
        TransBy = 0;
        Status = 1;
	}

    public SystemType(int typeid, string typedesc,  int status)
    {
        TypeID = typeid;
        TypeDesc = typedesc;       
        Status = status;
    }
}
