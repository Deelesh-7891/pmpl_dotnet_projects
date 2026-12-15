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
/// Summary description for Level
/// </summary>
public class Level
{
    #region Level Properties

    public int  LevelID { get; set; }
    public string LevelName { get; set; }
    public string LevelDesc { get; set; } 
    public int TransBy { get; set; }

    #endregion
	public Level()
	{
        LevelID = 0;
        LevelName = string.Empty;
        LevelDesc = string.Empty;        
        TransBy = 0;
	}
    public Level(int levelid, string levelname, string leveldesc)
    {
        LevelID = levelid;
        LevelName = levelname;
        LevelDesc = leveldesc;
    }
}
