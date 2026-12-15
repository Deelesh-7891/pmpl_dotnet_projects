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
using System.Collections.Generic;


public partial class Admin_ViewSystem : System.Web.UI.Page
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
            ViewState["SortField"] = "SystemName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }
    #region method definition
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<CreateSystem> syslist = new List<CreateSystem>();
        CreateSystemComponent objsys = new CreateSystemComponent();
        syslist = objsys.GetSystemList();
        syslist.Sort(new CreateSystemComparer(sortExpression));
        gv_ViewSystem.DataSource = syslist;
        gv_ViewSystem.DataBind();
        if (gv_ViewSystem.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_ViewSystem.Visible = false;
        }
        else
        {
            gv_ViewSystem.Visible = true;
        }
    }
    #endregion
    protected void gv_ViewSystem_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_ViewSystem_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
        }
    }    
    protected void img_edit_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton imgbtn = (ImageButton)sender;
        GridViewRow gvr = (GridViewRow)(imgbtn.NamingContainer);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            string sysid = gv_ViewSystem.Rows[rowNum].Cells[1].Text.Trim();
            int lcid =Convert.ToInt32(gv_ViewSystem.Rows[rowNum].Cells[5].Text.Trim());
            int stid =Convert.ToInt32(gv_ViewSystem.Rows[rowNum].Cells[9].Text.Trim());
            Response.Redirect("SystemDetail.aspx?sid=" + sysid + "&lc=" + lcid + "&st=" + stid + " ");
        }
    }
}
