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
/// Summary description for Permission
/// </summary>
public class Permission
{
    public int PermID { get; set;}
    public string RoleID{get;set;}
    public int ModID { get; set; }
    public int ModItemID { get; set; }
    public bool ViewOnly { get; set; }
    public bool FullControl { get; set; }

	public Permission()
	{
        this.PermID = 0;
        this.RoleID = string.Empty;
        this.ModID = 0;
        this.ModItemID = 0;
        this.ViewOnly = false;
        this.FullControl = false;
    }
    public Permission(int perID, string roleid, int modid, int moditemid, bool viewonly, bool fullpermission)
    {
        PermID =perID;
        RoleID = roleid;
        ModID = modid;
        ModItemID = moditemid;
        ViewOnly = viewonly;
        FullControl =fullpermission;
    }
}
