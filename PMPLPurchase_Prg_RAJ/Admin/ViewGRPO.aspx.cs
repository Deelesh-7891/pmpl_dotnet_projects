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
using System.Text;

public partial class Admin_ViewGRPO : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID!=Constants.rolePurchase)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            ViewState["SortField"] = "GRPONo";
            ViewState["SortDir"] = "DESC";
            this.bindGridView();
            this.lbtn_NewGRPO.Focus();
        }
    }

    #region method definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiViewGRPPO);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewGRPO.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewGRPO.Visible = true;
            }
            else
            {
                Response.Write("This page is not allowed to view.");
                Response.End();
            }
        }
        else
        {
            Response.Write("This page is not allowed to view.");
            Response.End();
        }
    }
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        StringBuilder sbCond = new StringBuilder();
        sbCond.Append(" ORDER BY " + sortExpression);
        //List<GRPO> grpolist = new List<GRPO>();
        //GRPOComponent objgrpo = new GRPOComponent();
        //grpolist = objgrpo.GetGRPOList();
        //grpolist.Sort(new GRPOComparer(sortExpression));
        DataSet ds = new DataSet();
        ds = GRPODB.GetGRPOList(sbCond);
        gdv_GRPOList.DataSource = ds;
        gdv_GRPOList.DataBind();
        if (gdv_GRPOList.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gdv_GRPOList.Visible = false;
        }
        else
        {
            gdv_GRPOList.Visible = true;
        }
    }
    
    #endregion
    protected void gdv_GRPOList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            HyperLink hlnk = (HyperLink)e.Row.Cells[1].FindControl("hlnk_GRPONo");
            if (hlnk != null)
            {
                hlnk.NavigateUrl = "#";
                hlnk.Attributes.Add("OnClick", "javascript:window.open('GRPODetails.aspx?grp=" + hlnk.Text + "','mywindow','menubar=0,resizable=1,width=800,height=450,location=Center,scrollbars=0,titlebar=0,toolbar=0');");
                //hlnk.Attributes.Add("OnClick", "javascript:window.open('GRPODetails.aspx?grp=" + e.Row.Cells[7].Text + "','mywindow','menubar=0,resizable=0,width=800,height=450,scrollbars=0,titlebar=0,toolbar=0');");
            }
        }
    }
    protected void lbtn_NewGRPO_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/GRPO.aspx");
    }
    protected void gdv_GRPOList_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (e.SortExpression == ViewState["SortField"].ToString())
        {
            switch (ViewState["SortDir"].ToString())
            {
                case "ASC":
                    ViewState["SortDir"] = "DESC";
                    break;
                case "DESC":
                    ViewState["SortDir"] = "ASC";
                    break;
            }
        }
        else
        {
            ViewState["SortField"] = e.SortExpression;
            ViewState["SortDir"] = "ASC";
        }
        this.bindGridView();
    }
    protected void gdv_GRPOList_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[4].Visible = false;
        }
    }
    protected void gdv_GRPOList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gdv_GRPOList.PageIndex = e.NewPageIndex;
        bindGridView();
    }
}
