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
/// Summary description for Priority
/// </summary>
public class Priority
{
    public int PrID { get; set; }
    public string  PrName { get; set; }
    public string PrDesc { get; set; }
    public string PrColor { get; set; } 
    public int TransBy { get; set; }

	public Priority()
	{
        this.PrID=0;
        this.PrName = string.Empty;
        this.PrDesc = string.Empty;
        this.PrColor = string.Empty;	
      
	}
    public Priority(int prId)
    {
        this.PrID = prId;
        this.PrName = string.Empty;
        this.PrDesc = string.Empty;
        this.PrColor = string.Empty;	
    }
    public Priority(int prid, string prname, string pedesc, string prcolor)
    {
        this.PrID = prid;
        this.PrName = prname;
        this.PrDesc = pedesc;
        this.PrColor = prcolor;
       
    }
}
