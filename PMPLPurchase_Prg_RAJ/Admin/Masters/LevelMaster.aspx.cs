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

public partial class Admin_Masters_LevelMaster : System.Web.UI.Page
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
            this.SetUserAuthentication();
            lbtn_DeleteLevel.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "LevelName";
            ViewState["SortDir"] = "ASC";           
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiLevel);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewLevel.Visible = false;
                lbtn_DeleteLevel.Visible = false;
                
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewLevel.Visible = true;
                lbtn_DeleteLevel.Visible = true;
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
        List<Level> levellist = new List<Level>();
        LevelComponent objlevel = new LevelComponent();
        levellist = objlevel.GetLevelData();
        levellist.Sort(new LevelComparer(sortExpression));
        gv_Level.DataSource = levellist;
        gv_Level.DataBind();
        if (gv_Level.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Level.Visible = false;
        }
        else
        {
            gv_Level.Visible = true;
        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add Level";
        txt_LevelName.Text = string.Empty;
        txt_LevelDesc.Text = string.Empty;
        lbl_Msg.Text = string.Empty;
        if (ViewState["LeveID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["LeveID"] = null;
        }
    }
    private void addupdateLevel(int levelid)
    {
        Level objLevel = new Level();
        objLevel.LevelID = levelid;
        objLevel.LevelName =txt_LevelName.Text.Trim().ToUpper();
        objLevel.LevelDesc =txt_LevelDesc.Text.Trim().ToUpper();
        objLevel.TransBy =0;
        LevelComponent objlevelcomp = new LevelComponent();
        int result = objlevelcomp.AddUpdateLevel(objLevel);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (levelid == 0)
                lbl_Msg.Text = "Level added successfully.";
            else
                lbl_Msg.Text = "Level updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Level Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Level not added/updated!";
        }
    }
    private void DeleteLevel(int levelid)
    {
        LevelComponent objLevelComp = new LevelComponent();
        int result = objLevelComp.Delete_Level(levelid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Level deleted successfully.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level deleted successfully!');", true);
            //return;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Level already in use. Level can not be deleted.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level already in use. Level can not be deleted');", true);
            //return;
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Level not deleted!";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Level not deleted!');", true);
            //return;
        }
    }
    private void DisableControls(bool bVal)
    {
        lbtn_Add.Enabled = bVal;
        lbtn_Update.Enabled = !bVal;
    }
    #endregion

    protected void lbtn_NewLevel_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        this.clearData();
        this.DisableControls(true);
    }
    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Level
        this.addupdateLevel(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["LevelID"] != null)
        {
            // Update Level
            int levelid = Convert.ToInt32(ViewState["LevelID"].ToString());
            this.addupdateLevel(levelid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void gv_Level_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[5].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;            
        }
    }
    protected void gv_Level_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
            }
        }
    }
    protected void gv_Level_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int levelId = Convert.ToInt32(gv_Level.DataKeys[e.RowIndex].Value);
        // Delete level
        this.DeleteLevel(levelId);    
    }
    protected void gv_Level_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ltl_Head.Text = "Edit Level";
        this.DisableControls(false);
        ViewState["LevelID"] = gv_Level.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_LevelName.Text = gv_Level.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_LevelDesc.Text = gv_Level.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_LevelName.Focus();
    }
    protected void gv_Level_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_DeleteLevel_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Level.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Level
            int j = 0;
            Level[] objLevel = new Level[arrSelectedValues.Count];

            for (int r = 0; r < gv_Level.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Level.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objLevel[j] = new Level();
                    objLevel[j].LevelID = Convert.ToInt32(gv_Level.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = LevelDB.RemoveLevel(objLevel);
                if (ht != null)
                {
                    int count_delete = Convert.ToInt32(ht["count_delete"].ToString());
                    int count_Inuse = Convert.ToInt32(ht["count_Inuse"].ToString());
                    if (count_delete == 0 && count_Inuse == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Records Not Deleted !');", true);
                        return;
                    }
                    else
                    {
                        string msg = string.Empty;
                        if (count_delete >= 0)
                        {
                            msg = count_delete + " Records Deleted";
                        }
                        if (count_Inuse >= 0)
                        {
                            msg += " and " + count_Inuse + " Records are in Use";
                        }
                        string alertmsg="alert('"+msg+"');";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);

                        bindGridView();
                        return;
                        
                        //lbl_Msg.Text = msg;
                        
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void gv_Level_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Level.PageIndex = e.NewPageIndex;
        bindGridView();
    }
}
