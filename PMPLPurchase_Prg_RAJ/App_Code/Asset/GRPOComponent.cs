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
/// Summary description for GRPOComponent
/// </summary>
public class GRPOComponent
{
	public GRPOComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public int DeleteGrpoAttach(string attachId)
    {
        return GRPODB.DeletegrpoAttach(attachId);
    }
    //public List<GRPO> GetGRPOList()
    //{
    //    List<GRPO> grpolist = new List<GRPO>();
    //    DataSet ds = GRPODB.GetGRPOList();
    //    foreach (DataRow row in ds.Tables[0].Rows)
    //    {
    //        int grpono = Convert.ToInt32(row["GRPONo"]);
    //        string vendcode = row["VendorCode"].ToString();
    //        string vendname = row["VendorName"].ToString();            
    //        int locid = Convert.ToInt32(row["LocID"]);
    //        string locname = row["LocName"].ToString();
    //        string grpostatus = row["GRPOStatus"].ToString();
    //        string CreatedON = row["CreatedON"].ToString();
    //        grpolist.Add(new GRPO(grpono, vendcode, vendname, locid, locname, grpostatus, CreatedON));
    //    }
    //    return grpolist;
    //}
}

public class GRPOComparer : IComparer<GRPO>
{
    private string _sortColumn;
    private bool _reverse;

    public GRPOComparer(string sortExpression)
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
    
    public int Compare(GRPO a, GRPO b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "GRPONo":
                retVal = String.Compare(a.GRPONo.ToString(), b.GRPONo.ToString(), StringComparison.InvariantCultureIgnoreCase);
                break;
            case "VendorCode":
                retVal = String.Compare(a.VendorCode, b.VendorCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "VendorName":
                retVal = String.Compare(a.VendorName, b.VendorName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "LocName":
                retVal = String.Compare(a.LocName, b.LocName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "GRPOStatus":
                retVal = String.Compare(a.GRPOStatus, b.GRPOStatus, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "CreatedOn":
                retVal = String.Compare(a.CreatedOn, b.CreatedOn, StringComparison.InvariantCultureIgnoreCase);
                break;
            
        }
        return (retVal * (_reverse ? -1 : 1));
    }

}
