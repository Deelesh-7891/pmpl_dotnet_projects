using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for VendorComponent
/// </summary>
public class VendorComponent
{
	public VendorComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Vendor data
    /// </summary>
    /// <returns></returns>
    public List<Vendor> GetVendorData()
    {
        List<Vendor> vendorlist = new List<Vendor>();
        DataSet ds = VendorDB.GetVendorData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
           // int vendid = Convert.ToInt32(row["VendID"]);
            string vendName = row["name"].ToString();
            string vendEmail = row["email"].ToString();
            string PhNo = row["phone"].ToString();
            string add = row["address"].ToString();
            string ConPen = row["contact_name"].ToString();
            string Cit = row["city"].ToString();
           int status = Convert.ToInt32(row["status"]);
            vendorlist.Add(new Vendor( vendName, vendEmail, PhNo, add, ConPen, Cit, status));
        }
        return vendorlist;
    }

    public List<Vendor> GetVendorData(string ccode, string cname)
    {
        List<Vendor> vendorlist = new List<Vendor>();
        DataSet ds = VendorDB.GetVendorData(ccode, cname);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            // int vendid = Convert.ToInt32(row["VendID"]);
            string vendName = row["name"].ToString();
            string vendEmail = row["email"].ToString();
            string PhNo = row["phone"].ToString();
            string add = row["address"].ToString();
            string ConPen = row["contact_name"].ToString();
            string Cit = row["city"].ToString();

            int status = Convert.ToInt32(row["Status"]);
            vendorlist.Add(new Vendor(vendName, vendEmail, PhNo, add, ConPen, Cit, status));
        }
        return vendorlist;
    }
    /// <summary>
    /// To retireve Vendor data by vid
    /// </summary>
    /// <param name="vid"></param>
    /// <returns></returns>
    public List<Vendor> GetVendorData(int vid)
    {
        List<Vendor> vendorlist = new List<Vendor>();
        DataSet ds = VendorDB.GetVendorData(vid);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            // int vendid = Convert.ToInt32(row["VendID"]);
            string vendName = row["name"].ToString();
            string vendEmail = row["email"].ToString();
            string PhNo = row["phone"].ToString();
            string add = row["address"].ToString();
            string ConPen = row["contact_name"].ToString();
            string Cit = row["city"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            vendorlist.Add(new Vendor( vendName, vendEmail,  PhNo,  add,  ConPen, Cit,  status));
        }
        return vendorlist;
    }
    /// <summary>
    /// To add/update Vendor
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateVendor(Vendor a)
    {
        return VendorDB.AddUpdateVendor(a);
    }
    /// <summary>
    /// To update Vendor status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetVendorStatus(Hashtable htUser)
    {
        return VendorDB.SetVendorStatus(htUser);
    }
    public Vendor  GetVendorData(string vendcode)
    {
        Vendor vendor = new Vendor();
        DataSet ds = VendorDB.GetVendorData(vendcode);
        if (ds.Tables[0].Rows.Count == 1)
        {
            vendor.VendorName = ds.Tables[0].Rows[0]["name"].ToString();
            vendor.Email = ds.Tables[0].Rows[0]["email"].ToString();
            vendor.PhoneNo = ds.Tables[0].Rows[0]["phone"].ToString();
            vendor.Address = ds.Tables[0].Rows[0]["address"].ToString();
            vendor.ContactPerson = ds.Tables[0].Rows[0]["contact_name"].ToString();
            vendor.City = ds.Tables[0].Rows[0]["city"].ToString();
        }
        return vendor;
    }
}
/// <summary>
/// Class to sort the ProblemType data
/// </summary>    
public class VendorComparer : IComparer<Vendor>
{
    private string _sortColumn;
    private bool _reverse;

    public VendorComparer(string sortExpression)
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

    public int Compare(Vendor a, Vendor b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "VendorName":
                retVal = String.Compare(a.VendorName, b.VendorName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Email":
                retVal = String.Compare(a.Email, b.Email, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "PhoneNo":
                retVal = String.Compare(a.PhoneNo, b.PhoneNo, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "ContactPerson":
                retVal = String.Compare(a.ContactPerson, b.ContactPerson, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Address":
                retVal = String.Compare(a.Address, b.Address, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "City":
                retVal = String.Compare(a.City, b.City, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
