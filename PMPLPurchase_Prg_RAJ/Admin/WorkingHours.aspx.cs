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


public partial class Admin_WorkingHours : System.Web.UI.Page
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
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiWorkingHours);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Save.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Save.Visible = true;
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
    private void addupdateWorkHour(int locId)
    {
        WorkingHours objWh = new WorkingHours();
        locId = Convert.ToInt32(ddl_Location.SelectedValue);
        objWh.LocID = locId;
        if (rbtn_24hrs.Checked)
        {
            objWh.Wt24hrs = true;
            objWh.WtStartTimeHH = 0;
            objWh.WtStartTimeMM = 0;
            objWh.WtEndTimeHH = 0;
            objWh.WtEndTimeMM = 0;
        }
        else
        {
            objWh.Wt24hrs = false;
            objWh.WtStartTimeHH = Convert.ToInt32(ddl_StartTimeHr.SelectedValue);
            objWh.WtStartTimeMM = Convert.ToInt32(ddl_StartTimeMin.SelectedValue);
            objWh.WtEndTimeHH = Convert.ToInt32(ddl_EndTimeHr.SelectedValue);
            objWh.WtEndTimeMM = Convert.ToInt32(ddl_EndTimeMin.SelectedValue);
        }
        if (chk_Monday.Checked)
        {
            objWh.WdMon = true;
        }
        else
        {
            objWh.WdMon = false;
        }
        if (chk_Tuesday.Checked)
        {
            objWh.WdTue = true;
        }
        else
        {
            objWh.WdTue = false;
        }
        if (chk_wednesday.Checked)
        {
            objWh.WdWed = true;
        }
        else
        {
            objWh.WdWed = false;
        }
        if (chk_Thursday.Checked)
        {
            objWh.WdThu = true;
        }
        else
        {
            objWh.WdThu = false;
        }
        if (chk_Friday.Checked)
        {
            objWh.WdFri = true;
        }
        else
        {
            objWh.WdFri = false;
        }
        if (chk_Saturday.Checked)
        {
            objWh.WdSat = true;
        }
        else
        {
            objWh.WdSat = false;
        }
        if (chk_Sunday.Checked)
        {
            objWh.WdSun = true;
        }
        else
        {
            objWh.WdSun = false;
        }
        //-----       
        WorkingHoursComponent objWhComp = new WorkingHoursComponent();
        int result = objWhComp.AddUpdateworkHour(objWh);
        if (result == 1)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Working Hour updated successfully.";
        }
        else
        {
            lbl_Msg.Text = "Working Hour not updated!";
        }

    }
    private void clearData()
    {
        lbl_Msg.Text = string.Empty;
        rbtn_24hrs.Checked = false;
        rbtn_SelectWh.Checked = false;
        ddl_StartTimeHr.SelectedValue = "0";
        ddl_StartTimeMin.SelectedValue = "00";
        ddl_EndTimeHr.SelectedValue = "0";
        ddl_EndTimeMin.SelectedValue = "00";
        chk_Monday.Checked = false;
        chk_Tuesday.Checked = false;
        chk_wednesday.Checked = false;
        chk_Thursday.Checked = false;
        chk_Friday.Checked = false;
        chk_Saturday.Checked = false;
        chk_Sunday.Checked = false;
    }
    #endregion

    protected void lbtn_Save_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        int locId = 0;
        if (ViewState["LocID"] != null)
        {
            locId = Convert.ToInt32(ViewState["LocID"].ToString());
        }
        // Add/update working hour
        this.addupdateWorkHour(locId);
    }
    protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        if (ddl_Location.SelectedIndex > 0)
        {
            int locId =Convert.ToInt32(ddl_Location.SelectedValue);
            DataTable dt = new DataTable();
            dt = WorkingHoursDB.GetWorkingHours(locId);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Wt24hrs"].ToString() != "False")
                {
                    rbtn_24hrs.Checked = true;
                    rbtn_SelectWh.Checked = false;
                    ddl_StartTimeHr.SelectedIndex = 0;
                    ddl_StartTimeMin.SelectedIndex = 0;
                    ddl_EndTimeHr.SelectedIndex = 0;
                    ddl_EndTimeMin.SelectedIndex = 0;
                }
                else
                {
                    rbtn_24hrs.Checked = false;
                    rbtn_SelectWh.Checked = true;
                    Utility.SetDDLValue(ddl_StartTimeHr, dt.Rows[0]["WtStartTimeHH"].ToString());
                    Utility.SetDDLValue(ddl_StartTimeMin, dt.Rows[0]["WtStartTimeMM"].ToString());
                    Utility.SetDDLValue(ddl_EndTimeHr, dt.Rows[0]["WtEndTimeHH"].ToString());
                    Utility.SetDDLValue(ddl_EndTimeMin, dt.Rows[0]["WtEndTimeMM"].ToString());
                }
                if (dt.Rows[0]["WdMon"] != System.DBNull.Value)
                {
                    chk_Monday.Checked = Convert.ToBoolean(dt.Rows[0]["WdMon"].ToString());
                }
                else
                {
                    chk_Monday.Checked = false;
                }
                if (dt.Rows[0]["WdTue"] != System.DBNull.Value)
                {
                    chk_Tuesday.Checked = Convert.ToBoolean(dt.Rows[0]["WdTue"].ToString());
                }
                else
                {
                    chk_Tuesday.Checked = false;
                }
                if (dt.Rows[0]["WdWed"] != System.DBNull.Value)
                {
                    chk_wednesday.Checked = Convert.ToBoolean(dt.Rows[0]["WdWed"].ToString());
                }
                else
                {
                    chk_wednesday.Checked = false;
                }
                if (dt.Rows[0]["WdThu"] != System.DBNull.Value)
                {
                    chk_Thursday.Checked = Convert.ToBoolean(dt.Rows[0]["WdThu"].ToString());
                }
                else
                {
                    chk_Thursday.Checked = false;
                }
                if (dt.Rows[0]["WdFri"] != System.DBNull.Value)
                {
                    chk_Friday.Checked = Convert.ToBoolean(dt.Rows[0]["WdFri"].ToString());
                }
                else
                {
                    chk_Friday.Checked = false;
                }
                if (dt.Rows[0]["WdSat"] != System.DBNull.Value)
                {
                    chk_Saturday.Checked = Convert.ToBoolean(dt.Rows[0]["WdSat"].ToString());
                }
                else
                {
                    chk_Saturday.Checked = false;
                }
                if (dt.Rows[0]["WdSun"] != System.DBNull.Value)
                {
                    chk_Sunday.Checked = Convert.ToBoolean(dt.Rows[0]["WdSun"].ToString());
                }
                else
                {
                    chk_Sunday.Checked = false;
                }
            }
            else
            {
                this.clearData();
            }
        }
        else
        {
            this.clearData();
        }
   }
    
}
