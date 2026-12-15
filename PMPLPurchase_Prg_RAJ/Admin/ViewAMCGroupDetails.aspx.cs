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

public partial class Admin_ViewAMCGroupDetails : System.Web.UI.Page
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
            if (Request.QueryString["AMCID"] != null)
            {
                int AMCID = Convert.ToInt32(Request.QueryString["AMCID"].ToString());
                string Amccode = Request.QueryString["AMC_Code"].ToString();
                this.getAMCGrDetails(AMCID);
                lbl_AMCGr.Text = Amccode;
                
            }
        }
    }
    protected void GV_AMCGrDetails_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    private void getAMCGrDetails(int amcid)
    {
        DataSet ds = new DataSet();
        ds = AMCDB.GetAMCGroupDetails(amcid);
        GV_AMCGrDetails.DataSource = ds.Tables[0];
        GV_AMCGrDetails.DataBind();
    }
}
