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
using System.Drawing;

public partial class Admin_Masters_ProblemTypeMaster : System.Web.UI.Page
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
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "ProbDesc";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<ProblemType> probtypelist = new List<ProblemType>();
        ProblemTypeComponent objpbtype = new ProblemTypeComponent();
        probtypelist = objpbtype.GetProblemTypeData();
        probtypelist.Sort(new ProblemTypeComparer(sortExpression));
        gv_ProbType.DataSource = probtypelist;
        gv_ProbType.DataBind();
        if (gv_ProbType.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_ProbType.Visible = false;
        }
        else
        {
            gv_ProbType.Visible = true;
        }
    }
    private void clearData()
    {
        txt_ProbType.Text = string.Empty;
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["ProbID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["ProbID"] = null;
        }
    }
    private void addupdateProblemType(int pbtypeid)
    {
        ProblemType objprobtype = new ProblemType();
        objprobtype.ProbID = pbtypeid;
        objprobtype.ProbDesc = txt_ProbType.Text.Trim();
        objprobtype.TransBy = myProfile.UserID;
        ProblemTypeComponent objpbtypeComp = new ProblemTypeComponent();
        int result = objpbtypeComp.AddUpdateProblemType(objprobtype);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (pbtypeid == 0)
                lbl_Msg.Text = "ProblemType added successfully.";
            else
                lbl_Msg.Text = "ProblemType updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "ProblemType Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "ProblemType not added/updated!";
        }
    }
    private void changeStatus(int probid, int status, int transby)
    {
        Hashtable ht = new Hashtable();
        ht.Add("probID", probid);
        ht.Add("transby", transby);
        ht.Add("status", status);

        int result = ProblemTypeComponent.SetProblemTypeStatus(ht);

        this.bindGridView();
        if (result == 1)
        {
            lbl_Msg.ForeColor = Color.Green;
            if (status == 1)
                lbl_Msg.Text = "ProblemType Activated Successfully.";
            else if (status == 0)
                lbl_Msg.Text = "ProblemType Deactivated Successfully.";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "ProblemType not activated/deactivated";
        }
    }
    #endregion

    protected void gv_ProbType_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            e.Row.Cells[6].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
    }
    protected void gv_ProbType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[3].Text == "0")
            {
                e.Row.Cells[4].Enabled = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[4].Enabled = true;
                e.Row.Cells[5].Visible = true;
                e.Row.Cells[6].Visible = false;
            }
        }
    }
    protected void gv_ProbType_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_NewProbType_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerHtml = "Add ProblemType";
        this.clearData();
    }
    protected void gv_ProbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerHtml = "Edit ProblemType";
        ViewState["ProbID"] = gv_ProbType.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&"); ;
        txt_ProbType.Text = gv_ProbType.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&"); ;
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
    }
    protected void gv_ProbType_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int pbid = Convert.ToInt32(gv_ProbType.DataKeys[e.RowIndex].Value);
        int status = Convert.ToInt32(gv_ProbType.Rows[e.RowIndex].Cells[3].Text.Trim());
        int transby = myProfile.UserID;
        if (status == 0)
            status = 1;
        else if (status == 1)
            status = 0;
        //
        this.changeStatus(pbid, status, transby); 
    }
    protected void gv_ProbType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_ProbType.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new ProblemType
        this.addupdateProblemType(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["ProbID"] != null)
        {
            // Update ProblemType
            int pbid = Convert.ToInt32(ViewState["ProbID"].ToString());
            this.addupdateProblemType(pbid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
}
