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

public partial class Admin_ItemSerialDetail : System.Web.UI.Page
{
    MyProfile myProfile;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        if (myProfile == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["itc"] != null && Request.QueryString["lc"] != null && Request.QueryString["st"] != null && Request.QueryString["sr"] != null)
            {
                int lcid =Convert.ToInt32(Request.QueryString["lc"].ToString());
                int stid = Convert.ToInt32(Request.QueryString["st"].ToString());
                string itc = Request.QueryString["itc"].ToString();
                string srno = Request.QueryString["sr"].ToString();
                this.GetItemDetail(itc,lcid,stid, srno);
                //chk_SerialNo.Enabled = false;
            }
        }
    }
    private void GetItemDetail(string itc,int lcid,int stid,string srno)
    {
        DataSet ds = NewSystemDB.GetItemwiseDetails(itc,lcid,stid, srno);
        Repeater1.DataSource = ds;
        Repeater1.DataBind();
    }    
}
