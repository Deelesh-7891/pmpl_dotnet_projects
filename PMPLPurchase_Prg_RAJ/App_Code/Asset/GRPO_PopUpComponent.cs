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
using System.Collections;

/// <summary>
/// Summary description for GRPO_PopUpComponent
/// </summary>
public class GRPO_PopUpComponent
{
	public GRPO_PopUpComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public List<GRPO_PopUp> GetPopUpVendor()
    {
        List<GRPO_PopUp> vendorlist = new List<GRPO_PopUp>();
        DataSet ds = GRPO_PopUpDB.GetPopUpVendor();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int vendid = Convert.ToInt32(row["VendID"]);
            string vendcode = row["VendCode"].ToString();
            string vendname = row["VendName"].ToString();
            string address = row["Address"].ToString();

            string contper1 = row["ContPerson1"].ToString();
            string mob1 = row["Mobile1"].ToString();
            string eml1 = row["EmailID1"].ToString();
            vendorlist.Add(new GRPO_PopUp(vendid, vendcode, vendname, address, contper1, mob1, eml1));
        }
        return vendorlist;
    }
}
