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
using System.Collections.Generic;

/// <summary>
/// Summary description for CreateSystemComponent
/// </summary>
public class CreateSystemComponent
{
	public CreateSystemComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<CreateSystem> GetSystemList()
    {
        List<CreateSystem> syslist = new List<CreateSystem>();
        DataSet ds = CreateSystemDB.GetSystemList();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string sysid = row["SystemID"].ToString();
            string sysname = row["SystemName"].ToString();
            int typeid = Convert.ToInt32(row["SystemType"]);
            string systype = row["TypeDesc"].ToString();
            int locid = Convert.ToInt32(row["LocID"].ToString());
            string locname = row["LocName"].ToString();
            int storeid = Convert.ToInt32(row["StoreTo"].ToString());
            string storename = row["StoreName"].ToString();
            int status = Convert.ToInt32(row["SystemStatus"]);
            syslist.Add(new CreateSystem(sysid, sysname, typeid, systype, locid, locname, storeid, storename, status));
        }
        return syslist;
    }
    //public List<SysCreateLine1> GetItemData()
    //{
    //    List<SysCreateLine1> itemlist = new List<SysCreateLine1>();
    //    DataSet ds = CreateSystemDB.GetItemDetails();

    //    foreach (DataRow row in ds.Tables[0].Rows)
    //    {
    //        string Itmcode = row["ItemCode"].ToString();
    //        string Itmname = row["ItemName"].ToString();
    //        string ItmgpName = row["ItemGrpName"].ToString();
    //        int status = Convert.ToInt32(row["Status"]);
    //        itemlist.Add(new SysCreateLine1(Itmcode, Itmname, ItmgpName));
    //    }
    //    return itemlist;
    //}
}

public class CreateSystemComparer : IComparer<CreateSystem>
{
    private string _sortColumn;
    private bool _reverse;

    public CreateSystemComparer(string sortExpression)
    {
        _reverse = sortExpression.ToLowerInvariant().EndsWith(" desc");
        if (_reverse)
        {
            _sortColumn = sortExpression.Substring(0, sortExpression.Length - 5);
        }
        else
        {
            _sortColumn = sortExpression;
        }
    }

    public int Compare(CreateSystem a, CreateSystem b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "SystemID":
                retVal = String.Compare(a.SystemID, b.SystemID, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "SystemName":
                retVal = String.Compare(a.SystemName, b.SystemName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "TypeDesc":
                retVal = String.Compare(a.TypeDesc, b.TypeDesc, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
