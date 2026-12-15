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

public partial class Admin_ScheduleTask : System.Web.UI.Page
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
            this.Fill_Date();
            //txt_ActStartDate.Attributes.Add("readonly", "true");
            txt_SchEndDate.Attributes.Add("readonly", "true");
            txt_SchStartDate.Attributes.Add("readonly", "true");
            ddl_taskPeriod_SelectedIndexChanged(new object(), new EventArgs());
            //txt_ActEndDate.Attributes.Add("readonly", "true");
            if (Request.QueryString["mode"] != null)
            {
                if (Request.QueryString["mode"] == "E" && Request.QueryString["scd"] != null)
                {
                    ViewState["Gen_tkid"] = Request.QueryString["scd"].ToString();
                    this.ShowScheduleTaskByID(Convert.ToInt32(ViewState["Gen_tkid"].ToString()));
                    if (myProfile.RoleID != Constants.roleAdmin)
                    {
                        lbtn_add.Enabled = false;
                    }
                    else
                    {
                        lbtn_add.Enabled = true;
                    }
                }
                else if (Request.QueryString["mode"] == "E" && Request.QueryString["scd"] == null)
                {
                    lbtn_add.Enabled = false;
                }
                else if (Request.QueryString["mode"] != "E" && Request.QueryString["mode"] != "N")
                {
                    lbtn_add.Enabled = false;
                }
                else if (Request.QueryString["mode"] == "N")
                {
                    lbtn_add.Enabled = true;
                }
                else
                {
                    lbtn_add.Enabled = false;
                }
            }
            else
            {
                lbtn_add.Enabled = false;
            }
            this.txt_Title.Focus();
        }
    }
    #region Method Definition
    private void Fill_Date()
    {
        #region Schdule Start Time Dropdown
        //------ Fill Hours in Hrs Dropdown
        for (int i = 0; i <= 23; i++)
        {
            if (i < 10)
            {
                string k = "0" + i.ToString();
                ddl_StHr.Items.Add(k);
            }
            else
            {
                ddl_StHr.Items.Add(i.ToString());
            }
        }
        //-------------

        //-------- Fill Minutes in Min DropDown
        for (int i = 0; i <= 59; i++)
        {
            if (i < 10)
            {
                string k = "0" + i.ToString();
                ddl_StMin.Items.Add(k);
            }
            else
            {
                ddl_StMin.Items.Add(i.ToString());
            }
        }
        //--------
        #endregion
        #region Schdule End Time Dropdown
        //------ Fill Hours in Hrs Dropdown
        for (int i = 0; i <= 23; i++)
        {
            if (i < 10)
            {
                string k = "0" + i.ToString();
                ddl_EndHr.Items.Add(k);
            }
            else
            {
                ddl_EndHr.Items.Add(i.ToString());
            }
        }
        //-------------

        //-------- Fill Minutes in Min DropDown
        for (int i = 0; i <= 59; i++)
        {
            if (i < 10)
            {
                string k = "0" + i.ToString();
                ddl_EndMin.Items.Add(k);
            }
            else
            {
                ddl_EndMin.Items.Add(i.ToString());
            }
        }
        //--------
        #endregion
        //#region Actual Start Time Dropdown
        ////------ Fill Hours in Hrs Dropdown
        //for (int i = 0; i <= 23; i++)
        //{
        //    if (i < 10)
        //    {
        //        string k = "0" + i.ToString();
        //        ddl_ActStHr.Items.Add(k);
        //    }
        //    else
        //    {
        //        ddl_ActStHr.Items.Add(i.ToString());
        //    }
        //}
        ////-------------

        ////-------- Fill Minutes in Min DropDown
        //for (int i = 0; i <= 59; i++)
        //{
        //    if (i < 10)
        //    {
        //        string k = "0" + i.ToString();
        //        ddl_ActStMin.Items.Add(k);
        //    }
        //    else
        //    {
        //        ddl_ActStMin.Items.Add(i.ToString());
        //    }
        //}
        ////--------
        //#endregion
        //#region Actual End Time Dropdown
        ////------ Fill Hours in Hrs Dropdown
        //for (int i = 0; i <= 23; i++)
        //{
        //    if (i < 10)
        //    {
        //        string k = "0" + i.ToString();
        //        ddl_ActEndHr.Items.Add(k);
        //    }
        //    else
        //    {
        //        ddl_ActEndHr.Items.Add(i.ToString());
        //    }
        //}
        ////-------------

        ////-------- Fill Minutes in Min DropDown
        //for (int i = 0; i <= 59; i++)
        //{
        //    if (i < 10)
        //    {
        //        string k = "0" + i.ToString();
        //        ddl_ActEndMin.Items.Add(k);
        //    }
        //    else
        //    {
        //        ddl_ActEndMin.Items.Add(i.ToString());
        //    }
        //}
        ////--------
        //#endregion
        //img_StartDate.Attributes.Add("onclick", "displayCalendar(" + txt_SchStartDate.ClientID + ",'dd/mm/yyyy'," + txt_SchStartDate.ClientID + ")");
        //img_EndDate.Attributes.Add("onclick", "displayCalendar(" + txt_SchEndDate.ClientID + ",'dd/mm/yyyy'," + txt_SchEndDate.ClientID + ")");

        //img_ActStartDate.Attributes.Add("onclick", "displayCalendar(" + txt_ActStartDate.ClientID + ",'dd/mm/yyyy'," + txt_ActStartDate.ClientID + ")");
        //img_ActEndDate.Attributes.Add("onclick", "displayCalendar(" + txt_ActEndDate.ClientID + ",'dd/mm/yyyy'," + txt_ActEndDate.ClientID + ")");
        string SqlTec = " Select UserID as ID, (empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' ( '+ EmpCode+' )' as NAME from UserMaster where RoleID='SER'";
        clsDropDownList.FillDDL(ddl_Technitian, SqlTec);
    }
    private void addupdateScheduleTask(int tskid)
    {
        ScheduleTask objsch = new ScheduleTask();
        objsch.TaskID=tskid;
        objsch.TaskTitle=txt_Title.Text.Trim();
        objsch.TaskDesc=txt_Desc.Text.Trim();

        objsch.SchStrtDate=txt_SchStartDate.Text.Trim();
        objsch.SchStrtTimeHH = ddl_StHr.SelectedValue.ToString();
        objsch.SchStrtTimeMM = ddl_StMin.SelectedValue.ToString();

        objsch.SchEndDate=txt_SchEndDate.Text.Trim();
        objsch.SchEndTimeHH = ddl_EndHr.SelectedValue.ToString();
        objsch.SchEndTimeMM = ddl_EndMin.SelectedValue.ToString();

        //objsch.ActStartDate=txt_ActStartDate.Text.Trim();
        //objsch.ActStartTimeHH = ddl_ActStHr.SelectedValue.ToString();
        //objsch.ActStartTimeMM = ddl_ActStMin.SelectedValue.ToString();

        //objsch.ActEndDate=txt_ActEndDate.Text.Trim();
        //objsch.ActEndTimeHH = ddl_ActEndHr.SelectedValue.ToString();
        //objsch.ActEndTimeMM = ddl_ActEndMin.SelectedValue.ToString();

        objsch.TaskPeriod = ddl_taskPeriod.SelectedItem.Text;
        if (chk_Monday.Checked)
        {
            objsch.TPMon = 1;
        }
        else
        {
            objsch.TPMon = 0;
        }

        if (chk_Tuesday.Checked)
        {
            objsch.TPTue = 1;
        }
        else
        {
            objsch.TPTue = 0;
        }

        if (chk_wednesday.Checked)
        {
            objsch.TPWed = 1;
        }
        else
        {
            objsch.TPWed = 0;
        }

        if (chk_Thursday.Checked)
        {
            objsch.TPThurs = 1;
        }
        else
        {
            objsch.TPThurs = 0;
        }

        if (chk_Friday.Checked)
        {
            objsch.TPFri = 1;
        }
        else
        {
            objsch.TPFri = 0;
        }

        if (chk_Saturday.Checked)
        {
            objsch.TPSat = 1;
        }
        else
        {
            objsch.TPSat = 0;
        }
        //if (chk_Sunday.Checked)
        //{
        //    objsch.TPSun = 1;
        //}
        //else
        //{
        //    objsch.TPSun = 0;
        //}

        objsch.TechnicianID =Convert.ToInt32(ddl_Technitian.SelectedValue.ToString());
        objsch.SchStatus = ddl_SchStatus.SelectedValue.ToString();
        objsch.Comments=txt_Comment.Text.Trim();
        objsch.TransBy = myProfile.UserID;

        int result = ScheduleTaskDB.AddUpdateReminder(objsch);
        if (result == 1)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (tskid == 0)
                lbl_Msg.Text = "Schedule added successfully.";
            else
                lbl_Msg.Text = "Schedule updated successfully.";

            lbtn_add.Enabled = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Blue;
            lbl_Msg.Text = "Technitian has already Scheduled for the given Period of time";
        }
        else if (result == 3)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Blue;
            lbl_Msg.Text = "Technitian is on leave during this scheduled period";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Schedule not added/updated!";
        }
    }
    private void ShowScheduleTaskByID(int tskid)
    {
        DataSet ds = ScheduleTaskDB.GetScheduleTaskByID(tskid);
        if (ds.Tables[0].Rows.Count == 1)
        {
            txt_Title.Text=ds.Tables[0].Rows[0]["TaskTitle"].ToString();
            txt_Desc.Text=ds.Tables[0].Rows[0]["TaskDesc"].ToString();

            txt_SchStartDate.Text=ds.Tables[0].Rows[0]["SchStrtDate"].ToString();
            Utility.SetDDLValue(ddl_StHr, ds.Tables[0].Rows[0]["SchStrtTimeHH"].ToString());
            Utility.SetDDLValue(ddl_StMin, ds.Tables[0].Rows[0]["SchStrtTimeMM"].ToString());

            txt_SchEndDate.Text=ds.Tables[0].Rows[0]["SchEndDate"].ToString();
            Utility.SetDDLValue(ddl_EndHr, ds.Tables[0].Rows[0]["SchEndTimeHH"].ToString());
            Utility.SetDDLValue(ddl_EndMin, ds.Tables[0].Rows[0]["SchEndTimeMM"].ToString());

            //txt_ActStartDate.Text=ds.Tables[0].Rows[0]["ActStartDate"].ToString();
            //Utility.SetDDLValue(ddl_ActStHr, ds.Tables[0].Rows[0]["ActStartTimeHH"].ToString());
            //Utility.SetDDLValue(ddl_ActStMin, ds.Tables[0].Rows[0]["ActStartTimeMM"].ToString());

            //txt_ActEndDate.Text=ds.Tables[0].Rows[0]["ActEndDate"].ToString();
            //Utility.SetDDLValue(ddl_ActEndHr, ds.Tables[0].Rows[0]["ActEndTimeHH"].ToString());
            //Utility.SetDDLValue(ddl_ActEndMin, ds.Tables[0].Rows[0]["ActEndTimeMM"].ToString());

            Utility.SetDDLText(ddl_taskPeriod, ds.Tables[0].Rows[0]["TaskPeriod"].ToString());

            if (ds.Tables[0].Rows[0]["TPMon"].ToString() == "0")
            {
                chk_Monday.Checked = false;
            }
            else
            {
                chk_Monday.Checked = true;
            }

            if (ds.Tables[0].Rows[0]["TPTue"].ToString() == "0")
            {
                chk_Tuesday.Checked = false;
            }
            else
            {
                chk_Tuesday.Checked = true;
            }

            if (ds.Tables[0].Rows[0]["TPWed"].ToString() == "0")
            {
                chk_wednesday.Checked = false;
            }
            else
            {
                chk_wednesday.Checked = true;
            }

            if (ds.Tables[0].Rows[0]["TPThurs"].ToString() == "0")
            {
                chk_Thursday.Checked = false;
            }
            else
            {
                chk_Thursday.Checked = true;
            }

            if (ds.Tables[0].Rows[0]["TPFri"].ToString() == "0")
            {
                chk_Friday.Checked = false;
            }
            else
            {
                chk_Friday.Checked = true;
            }

            if (ds.Tables[0].Rows[0]["TPSat"].ToString() == "0")
            {
                chk_Saturday.Checked = false;
            }
            else
            {
                chk_Saturday.Checked = true;
            }


            if (ds.Tables[0].Rows[0]["TaskPeriod"].ToString() == "Daily")
            {
                chk_Monday.Enabled = false;
                chk_Tuesday.Enabled = false;
                chk_wednesday.Enabled = false;
                chk_Thursday.Enabled = false;
                chk_Friday.Enabled = false;
                chk_Saturday.Enabled = false;
                
            }
            else if (ds.Tables[0].Rows[0]["TaskPeriod"].ToString() == "Weekly")
            {
                chk_Monday.Enabled = true;
                chk_Tuesday.Enabled = true;
                chk_wednesday.Enabled = true;
                chk_Thursday.Enabled = true;
                chk_Friday.Enabled = true;
                chk_Saturday.Enabled = true;                
            }



            Utility.SetDDLValue(ddl_Technitian, ds.Tables[0].Rows[0]["TechnicianID"].ToString());
            Utility.SetDDLValue(ddl_SchStatus, ds.Tables[0].Rows[0]["SchStatus"].ToString());
            txt_Comment.Text=ds.Tables[0].Rows[0]["Comments"].ToString();
                        
        }
        else
        {
            lbtn_add.Enabled = false;
        }
    }
    #endregion
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (txt_Desc.Text.Trim() == string.Empty)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Description is Empty !');", true);
            return;
        }        
        if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "N")
        {
            this.addupdateScheduleTask(0);
        }
        else if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "E")
        {
            this.addupdateScheduleTask(Convert.ToInt32(ViewState["Gen_tkid"].ToString()));
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/ViewSchedule.aspx");
    }
     
    protected void CV_Enddate_ServerValidate1(object source, ServerValidateEventArgs args)
    {
        DateTime startdate = Cls_ValidateDate.Retrive_Date(txt_SchStartDate.Text, "dd/MM/yyyy");
        DateTime enddate = Cls_ValidateDate.Retrive_Date(txt_SchEndDate.Text, "dd/MM/yyyy");
        if (enddate.CompareTo(startdate) < 0)
        {
            args.IsValid = false;
            CV_Enddate.ErrorMessage = "End date should be greater than start date";
        }
        else if (enddate.CompareTo(startdate) == 0)
        {
            //args.IsValid = true; 
            if (Convert.ToInt32(ddl_StHr.SelectedValue) < Convert.ToInt32(ddl_EndHr.SelectedValue))
            {
                args.IsValid = true;
            }
            else if (Convert.ToInt32(ddl_StHr.SelectedValue) == Convert.ToInt32(ddl_EndHr.SelectedValue))
            {
                if (Convert.ToInt32(ddl_StMin.SelectedValue) <= Convert.ToInt32(ddl_EndMin.SelectedValue))
                {
                    args.IsValid = true;
                    //CV_Enddate.ErrorMessage = "End date should be greater than start date";
                }
                else
                {
                    args.IsValid = false;
                    CV_Enddate.ErrorMessage = "End Minutes should be greater than start date";
                }
            }
            else
            {
                args.IsValid = false;
                CV_Enddate.ErrorMessage = "End Hours should be greater than start Hours";
            }
        }
        else
        {
            args.IsValid = true;
        }
        

    }
    protected void CV_ActEnddate_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //DateTime ACstartdate =Cls_ValidateDate.Retrive_Date(txt_ActStartDate.Text,"dd/MM/yyyy");
        //DateTime ACenddate = Cls_ValidateDate.Retrive_Date(txt_ActEndDate.Text, "dd/MM/yyyy");
        //if (ACenddate.CompareTo(ACstartdate) < 0)
        //{
        //    args.IsValid = false;
        //    CV_ActEnddate.ErrorMessage = "End date should be greater than start date";
        //}
        //else if (ACenddate.CompareTo(ACstartdate) == 0)
        //{
        //    //args.IsValid = true; 
        //    if (Convert.ToInt32(ddl_ActStHr.SelectedValue) < Convert.ToInt32(ddl_ActEndHr.SelectedValue))
        //    {
        //        args.IsValid = true;
        //    }
        //    else if (Convert.ToInt32(ddl_ActStHr.SelectedValue) == Convert.ToInt32(ddl_ActEndHr.SelectedValue))
        //    {
        //        if (Convert.ToInt32(ddl_ActStMin.SelectedValue) <= Convert.ToInt32(ddl_ActEndMin.SelectedValue))
        //        {
        //            args.IsValid = true;
        //            //CV_Enddate.ErrorMessage = "End date should be greater than start date";
        //        }
        //        else
        //        {
        //            args.IsValid = false;
        //            CV_ActEnddate.ErrorMessage = "End Minutes should be greater than start date";
        //        }
        //    }
        //    else
        //    {
        //        args.IsValid = false;
        //        CV_ActEnddate.ErrorMessage = "End Hours should be greater than start Hours";
        //    }
        //}
        //else
        //{
        //    args.IsValid = true;
        //}
        

    }
    protected void ddl_taskPeriod_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_taskPeriod.SelectedItem.Text == "Daily")
        {
            chk_Monday.Enabled = false;
            chk_Tuesday.Enabled = false;
            chk_wednesday.Enabled = false;
            chk_Thursday.Enabled = false;
            chk_Friday.Enabled = false;
            chk_Saturday.Enabled = false;
            //chk_Sunday.Enabled = false;
            chk_Monday.Checked = true;
            chk_Tuesday.Checked = true;
            chk_wednesday.Checked = true;
            chk_Thursday.Checked = true;
            chk_Friday.Checked = true;
            chk_Saturday.Checked = true;
        }
        else if (ddl_taskPeriod.SelectedItem.Text == "Weekly")
        {
            chk_Monday.Enabled = true;
            chk_Tuesday.Enabled = true;
            chk_wednesday.Enabled = true;
            chk_Thursday.Enabled = true;
            chk_Friday.Enabled = true;
            chk_Saturday.Enabled = true;
            //chk_Sunday.Enabled = true;
            chk_Monday.Checked = false;
            chk_Tuesday.Checked = false;
            chk_wednesday.Checked = false;
            chk_Thursday.Checked = false;
            chk_Friday.Checked = false;
            chk_Saturday.Checked = false;
        }
    }
}
