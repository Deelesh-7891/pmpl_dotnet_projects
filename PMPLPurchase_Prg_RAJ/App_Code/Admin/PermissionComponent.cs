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
/// Summary description for PermissionComponent
/// </summary>
public class PermissionComponent
{
	public PermissionComponent()
	{
		//
	}
    /// <summary>
    /// Get Permission data
    /// </summary>
    /// <returns></returns>
    public static DataSet GetPermissionData()
    {
        return PermissionDB.GetPermissionData();
    }
    /// <summary>
    /// To add Update permission
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdatePermission(Permission[] a)
    {
        return PermissionDB.AddUpdatePermission(a);
    }
}
