using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Admin_UserConfig : System.Web.UI.Page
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
        DataSet ds = NewSystemDB.GetConfigDetail(myProfile.UserID,myProfile.RoleID);
        gv_SysConfig.DataSource = ds;
        gv_SysConfig.DataBind();
        if (gv_SysConfig.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_SysConfig.Visible = false;
        }
        else
        {
            gv_SysConfig.Visible = true;
        }
    }
    protected void gv_SysConfig_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
}
