using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;

public partial class Admin_HolidaysDetails : System.Web.UI.Page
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
        //img_Date.Attributes.Add("onclick", "displayCalendar(" + txt_Date.ClientID + ",'dd/mm/yyyy'," + txt_Date.ClientID + ")");
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            lbtn_DeleteHoliday.Attributes.Add("onClick", "return ConfirmDelete();");
            txt_Date.Attributes.Add("readOnly", "readOnly");
            fldSetAddUpdate.Visible = false;
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiHolidays);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewHoliday.Visible = false;
                lbtn_DeleteHoliday.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_NewHoliday.Visible = true;
                lbtn_DeleteHoliday.Visible = true;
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
        List<Holidays> Holidayslist = new List<Holidays>();
        HolidaysComponent objHolidays = new HolidaysComponent();
        Holidayslist = objHolidays.GetHolidaysData();        
        gv_Holiday.DataSource = Holidayslist;
        gv_Holiday.DataBind();
        lbl_Msg.ForeColor = System.Drawing.Color.Red;
        if (gv_Holiday.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_Holiday.Visible = false;
        }
        else
        {
            gv_Holiday.Visible = true;
        }
    }
    private void clearData()
    {
        ltl_Head.Text = "Add Holidays";
       txt_Date.Text = string.Empty;
       txt_HolidayDesc.Text = string.Empty;
        chk_ISRec.Checked = false;
        Utility.SetDDLValue(ddl_Location, "0");
        lbl_Msg.Text = string.Empty;
        if (ViewState["LeveID"] != null)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["LeveID"] = null;
        }
    }
     private void DeleteHoliday(int holiID)
    {
        HolidaysComponent objHolidayComp = new HolidaysComponent();
        int result = objHolidayComp.Delete_Holidays(holiID);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Holidays deleted successfully.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Store deleted successfully!');", true);
            return;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Holidays already in use. Holiday can not be deleted.";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Store already in use. Level can not be deleted');", true);
            return;
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Holiday not deleted!";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Store not deleted!');", true);
            return;
        }
    }
    private void addupdateHolidays(int Holidaysid)
    {
        Holidays objHolidays = new Holidays();
        objHolidays.HoliID = Holidaysid;
        objHolidays.HDate = txt_Date.Text.Trim();
        objHolidays.HDesc = txt_HolidayDesc.Text.Trim().ToUpper();
        if (chk_ISRec.Checked)
        {
            objHolidays.IsRecurring = true;
        }
        else
        {
            objHolidays.IsRecurring = false;
        }
        objHolidays.LocID = Convert.ToInt32(ddl_Location.SelectedValue.ToString());
        HolidaysComponent objHolidayscomp = new HolidaysComponent();
        int result = objHolidayscomp.AddUpdateHoli(objHolidays);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (Holidaysid == 0)
                lbl_Msg.Text = "Holiday added successfully.";
            else
                lbl_Msg.Text = "Holiday updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.Text = "Holiday not added/updated!!";
        }
    }
    private void DisableControls(bool bVal)
    {
        lbtn_add.Enabled = bVal;
       lbtn_update.Enabled = !bVal;
    }
    #endregion

    protected void lbtn_NewHoliday_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        this.clearData();
        this.DisableControls(true);
    }
    protected void gv_Holiday_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Holiday.PageIndex = e.NewPageIndex;
       this.bindGridView();
    }
    protected void gv_Holiday_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            e.Row.Cells[9].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[8].Visible = true;
            e.Row.Cells[9].Visible = false;
        }
    }
    protected void gv_Holiday_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[6].Text == "0")
            {
                e.Row.Cells[7].Enabled = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[7].Enabled = true;
                e.Row.Cells[8].Visible = true;
                e.Row.Cells[9].Visible = false;
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
            }
        }
    }
    protected void gv_Holiday_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int HoliID = Convert.ToInt32(gv_Holiday.DataKeys[e.RowIndex].Value);
        // Delete holiday
        this.DeleteHoliday(HoliID);
    }
    protected void gv_Holiday_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ltl_Head.Text = "Edit Holidays";
        this.DisableControls(false);
        ViewState["HolidaysID"] = gv_Holiday.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Date.Text = gv_Holiday.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_HolidayDesc.Text = gv_Holiday.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        if (gv_Holiday.SelectedRow.Cells[5].Text.Trim() != string.Empty)
        {
            Utility.SetDDLText(ddl_Location, gv_Holiday.SelectedRow.Cells[5].Text.Trim());
        }
        else
        {
            Utility.SetDDLValue(ddl_Location, "0");
        }
        
        chk_ISRec.Checked=Convert.ToBoolean( gv_Holiday.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&"));

    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Holidays
        this.addupdateHolidays(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["HolidaysID"] != null)
        {
            // Update Holidays
            int holidayId = Convert.ToInt32(ViewState["HolidaysID"].ToString());
            this.addupdateHolidays(holidayId);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }

    protected void lbtn_DeleteHoliday_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Holiday.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }
        try
        {
            #region Remove Holidays
            int j = 0;
            Holidays[] objHolidays = new Holidays[arrSelectedValues.Count];
            for (int r = 0; r < gv_Holiday.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Holiday.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objHolidays[j] = new Holidays();
                    objHolidays[j].HoliID = Convert.ToInt32(gv_Holiday.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = HolidaysDB.RemoveHolidays(objHolidays);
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
}
