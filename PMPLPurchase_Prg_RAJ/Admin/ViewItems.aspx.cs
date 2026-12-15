using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Text;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class Admin_ViewInv : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            ViewState["SortField"] = "InventoryNo";
            ViewState["SortDir"] = "ASC";
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
            hideinvno.Visible = false;
            this.bindGridView();
            this.ddl_Location.Focus();
        }
    }

    #region Metohds Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiViewInv);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewItem.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewItem.Visible = true;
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
    public void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        bool bCond = false;
        StringBuilder sbCond = new StringBuilder();             
        if (ddl_Location.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND Iv.LocID='" + ddl_Location.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE Iv.LocID='" + ddl_Location.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_Store.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND Iv.StoreID='" + ddl_Store.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE Iv.StoreID='" + ddl_Store.SelectedValue + "'");
                bCond = true;
            }
        }
        if (txt_InvNo.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND Iv.InventoryNo='" + txt_InvNo.Text + "'");
            }
            else
            {
                sbCond.Append(" WHERE Iv.InventoryNo='" + txt_InvNo.Text + "'");
                bCond = true;
            }
        }
        sbCond.Append(" ORDER BY " + sortExpression);
        DataSet ds = new DataSet();
        ds =InventComponent.GetInvdata(sbCond);
        gdv_InvList.DataSource = ds;
        gdv_InvList.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gdv_InvList.Visible = false;
        }
        else
        {
            gdv_InvList.Visible = true;
            lbl_Msg.Text = string.Empty;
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
    #endregion

    protected void lbtn_Go_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }
    protected void lbtn_NewItem_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/InventeryEntry.aspx");

    }
    protected void gdv_InvList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[5].Text == "0")
            {
                e.Row.Cells[11].Enabled = false;
            }
            else
            {
                e.Row.Cells[11].Enabled = true;
            }
            HyperLink hlnk = (HyperLink)e.Row.Cells[2].FindControl("hlnk_ItemCode");
            hlnk.NavigateUrl = "#";
            hlnk.Attributes.Add("OnClick", "javascript:window.open('ItemDetails.aspx?invno=" + e.Row.Cells[1].Text + "','mywindow','menubar=0,resizable=1,width=800,height=450,scrollbars=1,titlebar=0,toolbar=0');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[11].Visible = false;
            }
        }
    }
    protected void gdv_InvList_SelectedIndexChanged(object sender, EventArgs e)
    {
        string invno = gdv_InvList.SelectedRow.Cells[1].Text;
        Response.Redirect("~/Admin/InventeryEntry.aspx?invno=" + invno);
    }
    protected void gdv_InvList_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Store.Items.Clear();
        if (ddl_Location.SelectedIndex > 0)
        {
            this.bindStoreDDL();
        }
        ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
    }
    protected void gdv_InvList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gdv_InvList.PageIndex = e.NewPageIndex;
        bindGridView();
    }
    protected void gdv_InvList_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
    }
}
