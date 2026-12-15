using System;

/// <summary>
/// Summary description for Plant
/// </summary>
public class Plant
{
    #region Plant properties
    public int PlantID { get; set; }
    public string PlantName { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion

    public Plant()
	{
        PlantID = 0;
        PlantName = string.Empty;
        LocID = 0;
        LocName = string.Empty;
        TransBy = 0;
        Status = 1;
	}
    public Plant(int plid, string plname, int lcid, string lcname, int status)
    {
        PlantID = plid;
        PlantName = plname;
        LocID = lcid;
        LocName = lcname;
        Status = status;
    }
}
