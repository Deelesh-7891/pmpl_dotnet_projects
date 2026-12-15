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
/// Summary description for GRPO_PopUp
/// </summary>
public class GRPO_PopUp
{
    #region Vendor properties
    public int VendID { get; set; }
    public string VendCode { get; set; }
    public string VendName { get; set; }
    public string Address { get; set; }
    public string ContPerson1 { get; set; }
    public string Mobile1 { get; set; }
    public string LandLineNo1 { get; set; }
    public string EmailID1 { get; set; }
    #endregion
    public GRPO_PopUp()
	{
        VendID = 0;
        VendCode = string.Empty;
        VendName = string.Empty;
        Address = string.Empty;
        ContPerson1 = string.Empty;        
        Mobile1 = string.Empty;
        EmailID1 = string.Empty;        
	}
    public GRPO_PopUp(int vendid, string vendcode, string vendname, string add, string cp1, string mob1, string email1)
    {
        VendID = vendid;
        VendCode = vendcode;
        VendName = vendname;
        Address = add;
        ContPerson1 = cp1;
        Mobile1 = mob1;
        EmailID1 = email1;        
    }
}
