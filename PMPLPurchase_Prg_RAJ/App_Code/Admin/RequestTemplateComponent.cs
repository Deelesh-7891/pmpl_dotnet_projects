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
/// Summary description for RequestTemplateComponent
/// </summary>
public class RequestTemplateComponent
{
	public RequestTemplateComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<RequestTemplate> GetRequestTemplateList()
    {
        List<RequestTemplate> templist = new List<RequestTemplate>();
        DataSet ds = RequestTemplateDB.GetRequestTemplateList();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int tempid = Convert.ToInt32(row["TempID"]);
            string tempname = row["TempName"].ToString();
            string desc = row["TempComment"].ToString();
            string subject = row["TempSubject"].ToString();
            string tempstatus = row["TempStatus"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            templist.Add(new RequestTemplate(tempid, tempname, desc, subject, tempstatus, status));
        }
        return templist;
    }
}

public class RequestTemplateComparer : IComparer<RequestTemplate>
{
    private string _sortColumn;
    private bool _reverse;

    public RequestTemplateComparer(string sortExpression)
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

    public int Compare(RequestTemplate a, RequestTemplate b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
           case "TempName":
                retVal = String.Compare(a.TempName, b.TempName, StringComparison.InvariantCultureIgnoreCase);
                break;
           case "TempSubject":
                retVal = String.Compare(a.TempSubject, b.TempSubject, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
