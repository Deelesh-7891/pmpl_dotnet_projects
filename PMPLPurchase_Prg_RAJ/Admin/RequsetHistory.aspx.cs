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

public partial class Admin_RequsetHistory : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.rolePurchase && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            bindGridView();
        }
    }
    private void bindGridView()
    {
        DataSet ds = SvcRequestDB.GetReqHistory(myProfile.UserID);
        gv_SysReq.DataSource = ds;
        gv_SysReq.DataBind();
        if (gv_SysReq.Rows.Count == 0)
        {
            lbl_Msg.Text = "Either you haven't assigned any system or no records was found!";
            gv_SysReq.Visible = false;
        }
        else
        {
            gv_SysReq.Visible = true;
        }
    }
    protected void gv_SysReq_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
}
