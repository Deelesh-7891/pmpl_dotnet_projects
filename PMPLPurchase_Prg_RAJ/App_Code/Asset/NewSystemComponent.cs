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
/// Summary description for NewSystemComponent
/// </summary>
public class NewSystemComponent
{
	public NewSystemComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public List<NewSystem> GetSystemList()
    {
        List<NewSystem> syslist = new List<NewSystem>();
        DataSet ds = NewSystemDB.GetSystemList();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string sysid = row["SystemID"].ToString();
            string sysname = row["SystemName"].ToString();
            int typeid = Convert.ToInt32(row["SystemType"]);
            string systype = row["TypeDesc"].ToString();
            int locid = Convert.ToInt32(row["LocID"].ToString());
            string locname = row["LocName"].ToString();
            int storeid = Convert.ToInt32(row["StoreID"].ToString());
            string storename = row["StoreName"].ToString();
            int status = Convert.ToInt32(row["SystemStatus"]);
            syslist.Add(new NewSystem(sysid, sysname, typeid, systype, locid, locname, storeid, storename, status));
        }
        return syslist;
    }
    public List<NewSystem> GetSystemList(int lcid,int stid,string systemid)
    {
        List<NewSystem> syslist = new List<NewSystem>();
        DataSet ds = NewSystemDB.GetSystemList(lcid, stid, systemid);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string sysid = row["SystemID"].ToString();
            string sysname = row["SystemName"].ToString();
            int typeid = Convert.ToInt32(row["SystemType"]);
            string systype = row["TypeDesc"].ToString();
            int locid = Convert.ToInt32(row["LocID"].ToString());
            string locname = row["LocName"].ToString();
            int storeid = Convert.ToInt32(row["StoreID"].ToString());
            string storename = row["StoreName"].ToString();
            int status = Convert.ToInt32(row["SystemStatus"]);
            syslist.Add(new NewSystem(sysid, sysname, typeid, systype, locid, locname, storeid, storename, status));
        }
        return syslist;
    }
}
