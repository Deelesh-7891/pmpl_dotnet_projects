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

public partial class Admin_ViewReqTemplate : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            ViewState["SortField"] = "TempName";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
            this.lbtn_NewRequest.Focus();
        }
    }
    #region method definition
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<RequestTemplate> tmplist = new List<RequestTemplate>();
        RequestTemplateComponent objtmp = new RequestTemplateComponent();
        tmplist = objtmp.GetRequestTemplateList();
        tmplist.Sort(new RequestTemplateComparer(sortExpression));
        gv_ReqTemp.DataSource = tmplist;
        gv_ReqTemp.DataBind();
        if (gv_ReqTemp.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_ReqTemp.Visible = false;
        }
        else
        {
            gv_ReqTemp.Visible = true;
        }
    }
    private void changeStatus(int tempid, int status, int transby)
    {
        Hashtable ht = new Hashtable();
        ht.Add("tempid", tempid);
        ht.Add("transby", transby);
        ht.Add("status", status);

        int result = RequestTemplateDB.SetRequestTemplateStatus(ht);

        this.bindGridView();
        if (result == 1)
        {
            if (status == 1)
                lbl_Msg.Text = "Template Activated";
            else if (status == 0)
                lbl_Msg.Text = "Template Deactivated";
        }
        else
        {
            lbl_Msg.Text = "Template not activated/deactivated";
        }
    }
    #endregion
    protected void gv_ReqTemp_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_ReqTemp_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[6].Text == "0")
            {
                e.Row.Cells[2].Enabled = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[2].Enabled = true;
                e.Row.Cells[7].Visible = true;
                e.Row.Cells[8].Visible = false;
            }
        }
    }
    protected void gv_ReqTemp_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_ReqTemp_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        //
        int tmpid = Convert.ToInt32(gv_ReqTemp.DataKeys[e.RowIndex].Value);
        int status = Convert.ToInt32(gv_ReqTemp.Rows[e.RowIndex].Cells[6].Text.Trim());
        int transby = myProfile.UserID;
        if (status == 0)
            status = 1;
        else if (status == 1)
            status = 0;
        //
        this.changeStatus(tmpid, status, transby);
    }
    protected void gv_ReqTemp_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_ReqTemp.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
}
