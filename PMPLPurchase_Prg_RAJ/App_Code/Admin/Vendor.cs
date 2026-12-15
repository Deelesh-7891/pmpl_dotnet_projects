using System;

/// <summary>
/// Summary description for Vendor
/// </summary>
public class Vendor
{
    #region Vendor properties
    public string VendorName { get; set; }
    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public string ContactPerson { get; set; }
    public string Address { get; set; }
    public string City  { get; set; }
    public char TransMode { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion
	public Vendor()
	{
       // VendID = 0;
        VendorName = string.Empty;
        Email = string.Empty;
        PhoneNo = string.Empty;
        Address = string.Empty;
        ContactPerson = String.Empty;
        City = string.Empty;
        Status = 1;
        TransBy = 0;
	}
    public Vendor( string vendName, string vendEmail, string PhNo, string add, string ConPen, string Cit, int status)
    {
        VendorName = vendName;
        Email = vendEmail;
        PhoneNo = PhNo;
        Address = add;
        ContactPerson = ConPen;
        City = Cit;
           
    }
}
