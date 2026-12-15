using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for Holidays
/// </summary>
public class Holidays
{
   #region Holidays properties

    public int HoliID { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public string HDate { get; set; }
    public string HDesc { get; set; }
    public bool  IsRecurring { get; set; }
    public int Status { get; set; }  

    #endregion
	public Holidays()
	{
        HoliID = 0;
        LocID = 0;
        LocName = string.Empty;
        HDate = string.Empty;
        HDesc = string.Empty;
        IsRecurring = false;     
        Status = 1;       
	}

    public Holidays(int holiid, int locid,string locname, string hdate, string hdesc, bool isrecurring, int status)
    {
        HoliID = holiid;
        LocID = locid;
        LocName = locname;
        HDate = hdate;
        HDesc = hdesc;
        IsRecurring = isrecurring;     
        Status = status;      
    }
}
