using System;
/// <summary>
/// Summary description for Location
/// </summary>
public class Location
{
    #region Location properties
    public string LocationCode{ get; set; }
    public string Name { get; set; }
    public String Address { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string LocationStatus { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    public char TransMode { get; set; }

    #endregion
    public Location()
	{
        LocationCode = string.Empty;
        Name = string.Empty;
        Address = string.Empty;
        City = string.Empty;
        State = string.Empty;
        LocationStatus = string.Empty;
        Status = 1;
        TransBy = 0;

	}
    public Location(string LcCode, string lcname, string LcAddress, String LcCity, string LcState, string LocStatus,  int status)
    {
        LocationCode = LcCode;
        Name = lcname;
        Address = LcAddress;
        City = LcCity;
        State = LcState;
        LocationStatus = LocStatus;
        Status = status;
    }
}
