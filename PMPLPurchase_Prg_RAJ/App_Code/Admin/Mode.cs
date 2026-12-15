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
/// Summary description for Mode
/// </summary>
public class Mode
{
   #region Mode Properties

    public int  ModeID { get; set; }
    public string ModeName { get; set; }
    public string ModeDesc { get; set; } 
    public int TransBy { get; set; }

    #endregion
	public Mode()
	{
		ModeID = 0;
        ModeName = string.Empty;
        ModeDesc = string.Empty;        
        TransBy = 0;
	}

    public Mode(int modelid, string modename, string modedesc)
    {
        ModeID = modelid;
        ModeName = modename;
        ModeDesc = modedesc;
    }
}
