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
using System.Drawing;

public partial class Admin_ViewAMC : System.Web.UI.Page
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
            //Response.Redirect("~/Login.aspx");
            Response.Write("This page is not allowed to view.");
            Response.End();
        }        
        if (!Page.IsPostBack)
        { 
            this.bindGridView();            
        }
    }
    protected void lbtn_NewAMC_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/NewAMC.aspx");
    }
    protected void gdv_AMC_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gdv_AMC.PageIndex = e.NewPageIndex;
        bindGridView();
    }
    public void bindGridView()
    {
        //string sortExpression = ViewState["SortField"].ToString();
        //if (ViewState["SortDir"].ToString() == "DESC")
        //    sortExpression += " DESC";       
        DataSet ds = new DataSet();
        ds =AMCDB.GetAMCGroupData();
        gdv_AMC.DataSource = ds;
        gdv_AMC.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gdv_AMC.Visible = false;
        }
        else
        {
            gdv_AMC.Visible = true;
            lbl_Msg.Text = string.Empty;
        }
    }
    protected void gdv_AMC_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (e.Row.Cells[5].Text != "0")
            {                
                e.Row.Cells[7].Enabled = true;
                e.Row.Cells[9].Enabled = true;
            }
            else
            {
                e.Row.Cells[7].Enabled = false;
                e.Row.Cells[9].Enabled = false;
            }

        }
    }
    protected void gdv_AMC_SelectedIndexChanged(object sender, EventArgs e)
    {
        int AMCID=Convert.ToInt32( gdv_AMC.SelectedRow.Cells[1].Text);
        Response.Redirect("~/Admin/NewAMC.aspx?AMCID=" + AMCID);
    }
    protected void gdv_AMC_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gdv_AMC_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[8].Visible = false;
        }
    }
    protected void gdv_AMC_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {         
        //
        int amcid = Convert.ToInt32(gdv_AMC.DataKeys[e.RowIndex].Value);
        ViewState["amcid"] = amcid;
        // Delete level
        this.DeleteAMCMAster(amcid);
    }
    private void DeleteAMCMAster(int amcid)
    {
        AMCMasterComponent objAmcComp = new AMCMasterComponent();
        int result = objAmcComp.Delete_AMC(amcid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "AMC  deleted successfully.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level deleted successfully!');", true);
            //return;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "AMC already in use. AMC can not be deleted.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level already in use. Level can not be deleted');", true);
            //return;
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "AMC not deleted!";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level not deleted!');", true);
            //return;
        }
    }
    private void DeleteAMCGroup(int amcid)
    {
        AMCComponent objAmcCompo = new AMCComponent();
        int result = objAmcCompo.DeleteAMC(amcid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "AMC  deleted successfully.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level deleted successfully!');", true);
            //return;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "AMC already in use. AMC can not be deleted.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level already in use. Level can not be deleted');", true);
            //return;
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "AMC not deleted!";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level not deleted!');", true);
            //return;
        }
    }
    protected void lbtn_DeleteGr_Click(object sender, EventArgs e)
    {
        LinkButton lbtn_DeleteGr = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lbtn_DeleteGr.NamingContainer);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            if (lbtn_DeleteGr != null)
            {
                ViewState["ItemGrpCode"] = lbtn_DeleteGr.Text.Trim();
            }
            //txt_IgCode.Text = gv_ItemGroup.Rows[rowNum].Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            int amcid =Convert.ToInt32(gdv_AMC.Rows[rowNum].Cells[1].Text);
            this.DeleteAMCGroup(amcid);
        }

        //int amcid = Convert.ToInt32(ViewState["amcid"]);
        //this.DeleteAMCGroup(amcid);
    }
}
