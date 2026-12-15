using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for CustomerComponent
/// </summary>
public class CustomerComponent
{
	public CustomerComponent()
	{
		//
	}
    /// <summary>
    /// To retireve Customer data
    /// </summary>
    /// <returns></returns>
    public List<Customer> GetCustomerData()
    {
        List<Customer> supplierlist = new List<Customer>();
        DataSet ds = CustomerDB.GetCustomerData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int suppid = Convert.ToInt32(row["SuppID"]);
            string suppcode = row["SuppCode"].ToString();
            string suppname = row["SuppName"].ToString();
            string address = row["Address"].ToString();
            string otheradd = row["OthAdd"].ToString();
            string tinno = row["TINNo"].ToString();
            string pinno = row["PANNo"].ToString();
            string stno = row["STNo"].ToString();

            string contper1 = row["ContPerson1"].ToString();
            string per1mn = row["Person1MN"].ToString();
            string per1ln = row["Person1LN"].ToString();
            string fullper1 = row["FullPerson1"].ToString();
            string mob1 = row["Mobile1"].ToString();
            string ld1 = row["LandLineNo1"].ToString();
            string eml1 = row["EmailID1"].ToString();
            string contper2 = row["ContPerson2"].ToString();
            string per2mn = row["Person2MN"].ToString();
            string per2ln = row["Person2LN"].ToString();
            string fullper2 = row["FullPerson2"].ToString();
            string mob2 = row["Mobile2"].ToString();
            string ld2 = row["LandLineNo2"].ToString();
            string eml2 = row["EmailID2"].ToString();

            int status = Convert.ToInt32(row["Status"]);
            supplierlist.Add(new Customer(suppid, suppcode, suppname, address, tinno, pinno, stno, contper1, mob1, ld1, eml1, contper2, mob2, ld2, eml2, otheradd, per1mn, per1ln, per2mn, per2ln, status, fullper1, fullper2));
        }
        return supplierlist;
    }
    public List<Customer> GetCustomerData(string ccode,string cname)
    {
        List<Customer> supplierlist = new List<Customer>();
        DataSet ds = CustomerDB.GetCustomerData(ccode,cname);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int suppid = Convert.ToInt32(row["SuppID"]);
            string suppcode = row["SuppCode"].ToString();
            string suppname = row["SuppName"].ToString();
            string address = row["Address"].ToString();
            string otheradd = row["OthAdd"].ToString();
            string tinno = row["TINNo"].ToString();
            string pinno = row["PANNo"].ToString();
            string stno = row["STNo"].ToString();

            string contper1 = row["ContPerson1"].ToString();
            string per1mn = row["Person1MN"].ToString();
            string per1ln = row["Person1LN"].ToString();
            string fullper1 = row["FullPerson1"].ToString();
            string mob1 = row["Mobile1"].ToString();
            string ld1 = row["LandLineNo1"].ToString();
            string eml1 = row["EmailID1"].ToString();
            string contper2 = row["ContPerson2"].ToString();
            string per2mn = row["Person2MN"].ToString();
            string per2ln = row["Person2LN"].ToString();
            string fullper2 = row["FullPerson2"].ToString();
            string mob2 = row["Mobile2"].ToString();
            string ld2 = row["LandLineNo2"].ToString();
            string eml2 = row["EmailID2"].ToString();

            int status = Convert.ToInt32(row["Status"]);
            supplierlist.Add(new Customer(suppid, suppcode, suppname, address, tinno, pinno, stno, contper1, mob1, ld1, eml1, contper2, mob2, ld2, eml2, otheradd, per1mn, per1ln, per2mn, per2ln, status, fullper1, fullper2));
        }
        return supplierlist;
    }

    /// <summary>
    /// To retireve Customer data by custId
    /// </summary>
    /// <param name="custId"></param>
    /// <returns></returns>
    public List<Customer> GetCustomerData(int custId)
    {
        List<Customer> supplierlist = new List<Customer>();
        DataSet ds = CustomerDB.GetCustomerData(custId);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int suppid = Convert.ToInt32(row["SuppID"]);
            string suppcode = row["SuppCode"].ToString();
            string suppname = row["SuppName"].ToString();
            string address = row["Address"].ToString();
            string otheradd = row["OthAdd"].ToString();
            string tinno = row["TINNo"].ToString();
            string pinno = row["PANNo"].ToString();
            string stno = row["STNo"].ToString();
            string contper1 = row["ContPerson1"].ToString();
            string per1mn = row["Person1MN"].ToString();
            string per1ln = row["Person1LN"].ToString();
            string fullper1 = row["FullPerson1"].ToString();
            string mob1 = row["Mobile1"].ToString();
            string ld1 = row["LandLineNo1"].ToString();
            string eml1 = row["EmailID1"].ToString();
            string contper2 = row["ContPerson2"].ToString();
            string per2mn = row["Person2MN"].ToString();
            string per2ln = row["Person2LN"].ToString();
            string fullper2 = row["FullPerson2"].ToString();
            string mob2 = row["Mobile2"].ToString();
            string ld2 = row["LandLineNo2"].ToString();
            string eml2 = row["EmailID2"].ToString();
            int status = Convert.ToInt32(row["Status"]);
            supplierlist.Add(new Customer(suppid, suppcode, suppname, address, tinno, pinno, stno, contper1, mob1, ld1, eml1, contper2, mob2, ld2, eml2, otheradd, per1mn, per1ln, per2mn, per2ln, status, fullper1, fullper2));
        }
        return supplierlist;
    }
    /// <summary>
    /// To add/update Customer
    /// </summary>
    /// <param name="cust"></param>
    /// <returns></returns>
    public int AddUpdateCustomer(Customer cust)
    {
        return CustomerDB.AddUpdateCustomer(cust);
    }
    /// <summary>
    /// To update Customer status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetCustomerStatus(Hashtable ht)
    {
        return CustomerDB.SetCustomerStatus(ht);
    }
}

/// <summary>
/// Class to sort the Customer data
/// </summary>    
public class CustomerComparer : IComparer<Customer>
{
    private string _sortColumn;
    private bool _reverse;

    public CustomerComparer(string sortExpression)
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

    public int Compare(Customer a, Customer b)
    {
        int retVal = 0;
        switch (_sortColumn)
        {
            case "SuppCode":
                retVal = String.Compare(a.SuppCode, b.SuppCode, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "SuppName":
                retVal = String.Compare(a.SuppName, b.SuppName, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Address":
                retVal = String.Compare(a.Address, b.Address, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "TINNo":
                retVal = String.Compare(a.TINNo, b.TINNo, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "PANNo":
                retVal = String.Compare(a.PANNo, b.PANNo, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "STNo":
                retVal = String.Compare(a.STNo, b.STNo, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "FullPerson1":
                retVal = String.Compare(a.FullPerson1, b.FullPerson1, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "Mobile1":
                retVal = String.Compare(a.Mobile1, b.Mobile1, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "LandLineNo1":
                retVal = String.Compare(a.LandLineNo1, b.LandLineNo1, StringComparison.InvariantCultureIgnoreCase);
                break;
            case "EmailID1":
                retVal = String.Compare(a.EmailID1, b.EmailID1, StringComparison.InvariantCultureIgnoreCase);
                break;
        }
        return (retVal * (_reverse ? -1 : 1));
    }
}
