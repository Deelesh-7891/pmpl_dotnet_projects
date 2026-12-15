using System;


/// <summary>
/// Summary description for AMC
/// </summary>
public class AMC
{ 
    #region Category properties
    public int AMCID { get; set; }
    public string AMC_Code { get; set; }
    public string AMC_From { get; set; }
    public string AMC_To { get; set; }
    public int VendID { get; set; }
    public string SAID { get; set; }
    public string VendName { get; set; }
    public int TransBy { get; set; }
    #endregion
	public AMC()
	{
        AMCID = 0;
        AMC_Code = string.Empty;
        AMC_From = string.Empty;
        AMC_To = string.Empty;
        VendID = 0;
        SAID = string.Empty;
        VendName = string.Empty;
        TransBy = 0;
	}
    public AMC(int amcid, string amc_code, string amc_from,string amc_to,int vendid,string said,string vendnm)
    {
        AMCID = amcid;
        AMC_Code = amc_code;
        AMC_From = amc_from;
        AMC_To = amc_to;
        VendID = vendid;
        SAID = said;
        VendName = vendnm;
       
    }
}
