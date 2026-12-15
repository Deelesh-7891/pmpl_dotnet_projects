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

public partial class Admin_Masters_PlantMaster : System.Web.UI.Page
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
            lbtn_DeletePlant.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "PlantName";
            ViewState["SortDir"] = "ASC";
            clsDropDownList.FillDDL(ddl_Location, Constants.tblLocation, "LocID", "LocName");
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiPlant);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Plant.Visible = false;
                lbtn_DeletePlant.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Plant.Visible = true;
                lbtn_DeletePlant.Visible = true;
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
        List<Plant> plantlist = new List<Plant>();
        PlantComponent objplant = new PlantComponent();
        plantlist = objplant.GetPlantData();
        plantlist.Sort(new PlantComparer(sortExpression));
        gv_Plant.DataSource = plantlist;
        gv_Plant.DataBind();
        if (gv_Plant.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Plant.Visible = false;
        }
        else
        {
            gv_Plant.Visible = true;
        }
    }
    private void clearData()
    {
        txt_plant.Text = string.Empty;
        Utility.SetDDLValue(ddl_Location,"0");
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["PlantID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["PlantID"] = null;
        }
    }
    private void addupdatePlant(int plid)
    {
        Plant objplant = new Plant();
        objplant.PlantID = plid;
        objplant.PlantName = txt_plant.Text.Trim().ToUpper();
        objplant.LocID = Convert.ToInt32(ddl_Location.SelectedValue);
        objplant.TransBy = myProfile.UserID;
        PlantComponent objplantcomp = new PlantComponent();
        int result = objplantcomp.AddUpdatePlant(objplant);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (plid == 0)
                lbl_Msg.Text = "Plant added successfully.";
            else
                lbl_Msg.Text = "Plant updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Plant Name already exists for given location!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Plant not added/updated!";
        }
    }
    private void DeletePlant(int plantid)
    {
        int result = PlantDB.DeletePlant(plantid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Plant Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Plant already in use. Plant can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Plant not Deleted";
        }
    }
    //private void changeStatus(int plid,int lcid, int status)
    //{
    //    Plant objplant = new Plant();
    //    objplant.PlantID = plid;
    //    objplant.LocID = lcid;
    //    objplant.Status = status;
    //    objplant.TransBy = myProfile.UserID;

    //    PlantComponent objPlantComp = new PlantComponent();
    //    int result = objPlantComp.Status_Plant(objplant);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "Plant Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Plant Deactivated Successfully";
    //    }
    //    else if (result == 2)
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Plant can not be activated, first activate location.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Plant not activated/deactivated";
    //    }
    //}
    #endregion

    protected void gv_Plant_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[8].Visible = false;
        }
    }
    protected void gv_Plant_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[5].Text == "0")
            {
                e.Row.Cells[6].Enabled = false;
                //e.Row.Cells[7].Visible = false;
                //e.Row.Cells[8].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[6].Enabled = true;
                //e.Row.Cells[7].Visible = true;
                //e.Row.Cells[8].Visible = false;
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            ////------ User permission setting
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                //e.Row.Cells[8].Visible = false;
            }
            ////-------
        }
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
    }
    protected void gv_Plant_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Plant_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Plant";
        ViewState["PlantID"] = gv_Plant.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_plant.Text = gv_Plant.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_Location, gv_Plant.SelectedRow.Cells[3].Text.Trim());
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_plant.Focus();
    }
    protected void gv_Plant_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int plid = Convert.ToInt32(gv_Plant.DataKeys[e.RowIndex].Value);
        //int lcid = Convert.ToInt32(gv_Plant.Rows[e.RowIndex].Cells[3].Text.Trim());
        //int status = Convert.ToInt32(gv_Plant.Rows[e.RowIndex].Cells[5].Text.Trim());
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        //

        //this.changeStatus(plid, lcid, status); 
        DeletePlant(plid);
    }
    protected void lbtn_Plant_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Plant";
        this.clearData();
    }
    protected void gv_Plant_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Plant.PageIndex = e.NewPageIndex;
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
        // Add new Plant
        this.addupdatePlant(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["PlantID"] != null)
        {
            // Update Plant
            int plid = Convert.ToInt32(ViewState["PlantID"].ToString());
            this.addupdatePlant(plid);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeletePlant_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Plant.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Plant
            int j = 0;
            Plant[] objPlant = new Plant[arrSelectedValues.Count];

            for (int r = 0; r < gv_Plant.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Plant.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objPlant[j] = new Plant();
                    objPlant[j].PlantID = Convert.ToInt32(gv_Plant.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = PlantDB.RemovePlant(objPlant);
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
                        string alertmsg = "alert('" + msg + "');";
                        lbl_Msg.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);
                        bindGridView();
                        return;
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
}
