using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Xml;
using System.Xml.Xsl;
using System.Text;
using System.IO;

public partial class Admin_SysDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["sid"] != null && Request.QueryString["lc"] != null && Request.QueryString["st"] != null)
        {
            int lcid = Convert.ToInt32(Request.QueryString["lc"].ToString());
            int stid = Convert.ToInt32(Request.QueryString["st"].ToString());
            string sid = Request.QueryString["sid"].ToString();
            this.GetSystemDetails(sid, lcid, stid);
            //chk_SerialNo.Enabled = false;
        }
    }
    private void GetSystemDetails(string sid, int lcid, int stid)
    {
        DataSet ds = NewSystemDB.GetSystemDetailFor_View(sid, lcid, stid);
        if (ds.Tables[0].Rows.Count == 1)
        {
            lbl_Config.Text = "SystemConfiguration is: " + ds.Tables[0].Rows[0]["SystemConfig"].ToString();
            Detail_System.DataSource = ds.Tables[0];
            Detail_System.DataBind();
        }
        if (ds.Tables[1].Rows.Count > 0 )
        {
            Rpt_Line1.DataSource = ds.Tables[1];
            Rpt_Line1.DataBind();
        }
        if (ds.Tables[2].Rows.Count > 0)
        {
            Rpt_Line2.DataSource = ds.Tables[2];
            Rpt_Line2.DataBind();
        }
    }  
}
