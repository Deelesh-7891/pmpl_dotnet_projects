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

public partial class Admin_SystemList : System.Web.UI.Page
{
    MyProfile myProfile;
    bool chk = false;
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
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            ddl_Store.Items.Insert(0, new ListItem("----Select----", "0"));
            this.SetUserAuthentication();
            fldSetSearch.Visible = false;
            ViewState["SortField"] = "SystemID";
            ViewState["SortDir"] = "ASC";
            ViewState["lid"] = "0";
            ViewState["sid"] = "0";
            ViewState["sysid"] = "";
            //if (chk)
            //{
                //this.bindGridView(Convert.ToInt32(ViewState["lid"]), Convert.ToInt32(ViewState["sid"]));
               
            //}
            //else
            //{
                this.bindGridView();
            //}
        }
    }
    #region method definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiSystemList);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                hln_NewSystem.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                hln_NewSystem.Visible = true;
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
    private void bindStoreDDL()
    {
        DataSet dsStore = new DataSet();
        int locId = Convert.ToInt32(ddl_Location.SelectedValue);
        dsStore = InventoryDB.GetStoreList(locId);
        if (dsStore != null && dsStore.Tables[0].Rows.Count > 0)
        {
            ddl_Store.DataSource = dsStore;
            ddl_Store.DataTextField = "StoreName";
            ddl_Store.DataValueField = "StoreID";
            ddl_Store.DataBind();
        }
    }
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<NewSystem> syslist = new List<NewSystem>();
        NewSystemComponent objsys = new NewSystemComponent();
        syslist = objsys.GetSystemList(Convert.ToInt32(ViewState["lid"]), Convert.ToInt32(ViewState["sid"]), ViewState["sysid"].ToString());
        //syslist.Sort(new CreateSystemComparer(sortExpression));
        gv_SystemList.DataSource = syslist;
        gv_SystemList.DataBind();
        if (gv_SystemList.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_SystemList.Visible = false;
        }
        else
        {
            gv_SystemList.Visible = true;
        }
    }
    //private void bindGridView(int lcid,int stid)
    //{
    //    string sortExpression = ViewState["SortField"].ToString();
    //    if (ViewState["SortDir"].ToString() == "DESC")
    //        sortExpression += " DESC";
    //    List<NewSystem> syslist = new List<NewSystem>();
    //    NewSystemComponent objsys = new NewSystemComponent();
    //    syslist = objsys.GetSystemList(lcid,stid);
    //    //syslist.Sort(new CreateSystemComparer(sortExpression));
    //    gv_SystemList.DataSource = syslist;
    //    gv_SystemList.DataBind();
    //    if (gv_SystemList.Rows.Count == 0)
    //    {
    //        lbl_Msg.Text = "No Record Found!";
    //        gv_SystemList.Visible = false;
    //    }
    //    else
    //    {
    //        gv_SystemList.Visible = true;
    //    }
    //}
    #endregion
    protected void gv_SystemList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            HyperLink hlnk_sysid = (HyperLink)e.Row.FindControl("hlnk_SystemID");
            if (hlnk_sysid != null)
            {
                int lcid = Convert.ToInt32(e.Row.Cells[5].Text.Trim());
                int stid = Convert.ToInt32(e.Row.Cells[7].Text.Trim());
                hlnk_sysid.NavigateUrl = "#";
                hlnk_sysid.Attributes.Add("OnClick", "javascript:window.open('SysDetail.aspx?sid=" + hlnk_sysid.Text + "&lc=" + lcid + "&st=" + stid + "','mywindow','menubar=0,resizable=1,width=800,height=450,scrollbars=1,titlebar=0,toolbar=0,location=center');");
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[10].Visible = false;
                e.Row.Cells[11].Visible = false;
                e.Row.Cells[12].Visible = false;
            }
        }
    }
    protected void lnk_Remove_Click(object sender, EventArgs e)
    {
        LinkButton lnk_rem = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_rem.NamingContainer);
        string sysid = string.Empty;
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            HyperLink hlnk_sysid = (HyperLink)gv_SystemList.Rows[rowNum].FindControl("hlnk_SystemID");
            if (hlnk_sysid != null)
            {
               sysid = hlnk_sysid.Text.Trim();
            }
            int lcid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[5].Text.Trim());
            int stid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[7].Text.Trim());
            Response.Redirect("ChangeHardware.aspx?sid=" + sysid + "&lc=" + lcid + "&st=" + stid + "&md=R");
        }
    }
    protected void lnk_Scrap_Click(object sender, EventArgs e)
    {
        LinkButton lnk_scrap = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_scrap.NamingContainer);
        string sysid = string.Empty;
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            HyperLink hlnk_sysid = (HyperLink)gv_SystemList.Rows[rowNum].FindControl("hlnk_SystemID");
            if (hlnk_sysid != null)
            {
                sysid = hlnk_sysid.Text.Trim();
            }
            int lcid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[5].Text.Trim());
            int stid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[7].Text.Trim());
            Response.Redirect("ChangeHardware.aspx?sid=" + sysid + "&lc=" + lcid + "&st=" + stid + "&md=S");
        }
    }
    protected void lnk_edit_Click(object sender, EventArgs e)
    {
        LinkButton lnk_edt = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_edt.NamingContainer);
        string sysid = string.Empty;
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            HyperLink hlnk_sysid = (HyperLink)gv_SystemList.Rows[rowNum].FindControl("hlnk_SystemID");
            if (hlnk_sysid != null)
            {
                sysid = hlnk_sysid.Text.Trim();
            }
            int lcid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[5].Text.Trim());
            int stid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[7].Text.Trim());
            Response.Redirect("NewSystem.aspx?sid=" + sysid + "&lc=" + lcid + "&st=" + stid + " ");
        }
    }
    protected void gv_SystemList_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[9].Visible = false;
        }
    }
    //protected void lnk_systemedit_Click(object sender, EventArgs e)
    //{
    //    LinkButton lnk_systemedit = (LinkButton)sender;
    //    GridViewRow gvr = (GridViewRow)(lnk_systemedit.NamingContainer);
    //    string sysid = string.Empty;
    //    int rowNum = gvr.RowIndex;
    //    if (rowNum >= 0)
    //    {
    //        HyperLink hlnk_sysid = (HyperLink)gv_SystemList.Rows[rowNum].FindControl("hlnk_SystemID");
    //        if (hlnk_sysid != null)
    //        {
    //            sysid = hlnk_sysid.Text.Trim();
    //        }
    //        int lcid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[5].Text.Trim());
    //        int stid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[7].Text.Trim());
    //        Response.Redirect("EditSystem.aspx?sid=" + sysid + "&lc=" + lcid + "&st=" + stid + " ");
    //    }
    //}
    protected void lnk_ret_scrap_Click(object sender, EventArgs e)
    {
        LinkButton lnk_ret = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_ret.NamingContainer);
        string sysid = string.Empty;
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            HyperLink hlnk_sysid = (HyperLink)gv_SystemList.Rows[rowNum].FindControl("hlnk_SystemID");
            if (hlnk_sysid != null)
            {
                sysid = hlnk_sysid.Text.Trim();
            }
            int lcid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[5].Text.Trim());
            int stid = Convert.ToInt32(gv_SystemList.Rows[rowNum].Cells[7].Text.Trim());
            Response.Redirect("ChangeHardware.aspx?sid=" + sysid + "&lc=" + lcid + "&st=" + stid + "&md=B");
        }
    }
    protected void gv_SystemList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_SystemList.PageIndex = e.NewPageIndex;        
            bindGridView();
        
    }
    protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Store.Items.Clear();
        if (ddl_Location.SelectedIndex > 0)
        {
            this.bindStoreDDL();
        }
        ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
        if (ddl_Location.SelectedIndex > 0)
        {
            txt_SysID_AutoCompleteExtender.ContextKey = " AND Locid=" + ddl_Location.SelectedValue;
        }
        txt_SysID.Text = "";
    }
    protected void lbtn_Search_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        ViewState["lid"] = ddl_Location.SelectedValue;
        ViewState["sid"] = ddl_Store.SelectedValue;
        ViewState["sysid"] = txt_SysID.Text;
        int lcid = Convert.ToInt32(ViewState["lid"].ToString());
        int stid = Convert.ToInt32(ViewState["sid"].ToString());
        bindGridView();
        chk = true;
    }



    protected void lbtn_SearchSys_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetSearch.Visible = true;
      
    }
    protected void lbtn_SearchCancel_Click(object sender, EventArgs e)
    {
        Utility.SetDDLValue(ddl_Location, "0");
        ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
        fldSetSearch.Visible = false;
    }

    protected void ddl_Store_SelectedIndexChanged(object sender, EventArgs e)
    {
        txt_SysID_AutoCompleteExtender.ContextKey = "";
        txt_SysID.Text = "";
        if (ddl_Store.SelectedIndex > 0)
        {
            txt_SysID_AutoCompleteExtender.ContextKey =" AND Storeid=" +  ddl_Store.SelectedValue;
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            txt_SysID_AutoCompleteExtender.ContextKey =txt_SysID_AutoCompleteExtender.ContextKey + " AND Locid=" + ddl_Location.SelectedValue;
        }
    }
}
