using System;


/// <summary>
/// Summary description for Customer
/// </summary>
public class Customer
{
    #region Customer properties
    public int SuppID { get; set; }
    public string SuppCode { get; set; }
    public string SuppName { get; set; }
    public string Address { get; set; }
    public string TINNo { get; set; }
    public string PANNo { get; set; }
    public string STNo { get; set; }
    public string OthAdd { get; set; }

    public string ContPerson1 { get; set; }
    public string Person1MN { get; set; }
    public string Person1LN { get; set; }
    public string FullPerson1 { get; set; }
    public string Mobile1 { get; set; }
    public string LandLineNo1 { get; set; }
    public string EmailID1 { get; set; }
    public string ContPerson2 { get; set; }
    public string Person2MN { get; set; }
    public string Person2LN { get; set; }
    public string FullPerson2 { get; set; }
    public string Mobile2 { get; set; }
    public string LandLineNo2 { get; set; }
    public string EmailID2 { get; set; }

    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion

	public Customer()
	{
        SuppID = 0;
        SuppCode = string.Empty;
        SuppName = string.Empty;
        Address = string.Empty;
        TINNo = string.Empty;
        PANNo = string.Empty;
        STNo = string.Empty;
        OthAdd = string.Empty;
        ContPerson1 = string.Empty;
        Person1MN = string.Empty;
        Person1LN = string.Empty;
        FullPerson1 = string.Empty;
        ContPerson2 = string.Empty;
        Person2MN = string.Empty;
        Person2LN = string.Empty;
        FullPerson2 = string.Empty;
        Mobile1 = string.Empty;
        Mobile2 = string.Empty;
        LandLineNo1 = string.Empty;
        LandLineNo2 = string.Empty;
        EmailID1 = string.Empty;
        EmailID2 = string.Empty;

        Status = 1;
        TransBy = 0;
	}
    public Customer(int suppid, string suppcode, string suppname, string add, string tinno, string panno, string stno, string cp1, string mob1, string ld1, string email1, string cp2, string mob2, string ld2, string email2, string othadd, string per1mn, string per1ln, string per2mn, string per2ln, int status, string FullPer1, string FullPer2)
    {
        SuppID = suppid;
        SuppCode = suppcode;
        SuppName = suppname;
        Address = add;
        OthAdd = othadd;
        TINNo = tinno;
        PANNo = panno;
        STNo = stno;
        ContPerson1 = cp1;
        Person1MN = per1mn;
        Person1LN = per1ln;
        FullPerson1 = FullPer1;
        ContPerson2 = cp2;
        Person2MN = per2mn;
        Person2LN = per2ln;
        FullPerson2 = FullPer2;
        Mobile1 = mob1;
        Mobile2 = mob2;
        LandLineNo1 = ld1;
        LandLineNo2 = ld2;
        EmailID1 = email1;
        EmailID2 = email2;
        Status = status;
    }
}
