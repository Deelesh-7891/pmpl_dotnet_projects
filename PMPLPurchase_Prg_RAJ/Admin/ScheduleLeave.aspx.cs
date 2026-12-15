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
public partial class Admin_ScheduleLeave : System.Web.UI.Page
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
            txt_LeaveFrom.Attributes.Add("readonly", "true");
            txt_LeaveTo.Attributes.Add("readonly", "true");
            //img_LeaveFr.Attributes.Add("onclick", "displayCalendar(" + txt_LeaveFrom.ClientID + ",'dd/mm/yyyy'," + txt_LeaveFrom.ClientID + ")");
            //img_LeaveTo.Attributes.Add("onclick", "displayCalendar(" + txt_LeaveTo.ClientID + ",'dd/mm/yyyy'," + txt_LeaveTo.ClientID + ")");
            //string SqlTec = " Select UserID as ID, EmpName+'( '+ EmpCode+' )' as NAME from UserMaster where RoleID='SER'";
            string SqlTec = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
            clsDropDownList.FillDDL(ddl_Technitian, SqlTec);


            if (Request.QueryString["mode"] != null)
            {
                if (Request.QueryString["mode"] == "E" && Request.QueryString["lid"] != null)
                {
                    ViewState["Gen_lvid"] = Request.QueryString["lid"].ToString();
                    this.ShowScheduleLeaveByID(Convert.ToInt32(ViewState["Gen_lvid"].ToString()));
                }
                else if (Request.QueryString["mode"] == "E" && Request.QueryString["lid"] == null)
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
        }
    }
    #region Method Definition
    private void addupdateScheduleLeave(int slid)
    {
        ScheduleLeave objsl = new ScheduleLeave();
        objsl.LSID=slid;
        objsl.TechnicianID=Convert.ToInt32(ddl_Technitian.SelectedValue.ToString());
        objsl.LeaveType=txt_LeaveType.Text.Trim();
        objsl.FromDate=txt_LeaveFrom.Text.Trim();
        objsl.ToDate=txt_LeaveTo.Text.Trim();
        objsl.Comments=txt_Comment.Text.Trim();
        objsl.TransBy = myProfile.UserID;

        int result = ScheduleLeaveDB.AddUpdateScheduleLeave(objsl);
        if (result == 1)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (slid == 0)
                lbl_Msg.Text = "Leave added successfully.";
            else
                lbl_Msg.Text = "Leave updated successfully.";

            lbtn_add.Enabled = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Leave already Schedule for this Technition";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Leave not added/updated!";
        }
    }
    private void ShowScheduleLeaveByID(int lvid)
    {
        DataSet ds = ScheduleLeaveDB.GetLeaveByID(lvid);
        if (ds.Tables[0].Rows.Count == 1)
        {
            Utility.SetDDLValue(ddl_Technitian, ds.Tables[0].Rows[0]["TechnicianID"].ToString());
            txt_LeaveType.Text = ds.Tables[0].Rows[0]["LeaveType"].ToString();
            txt_LeaveFrom.Text = ds.Tables[0].Rows[0]["FromDate"].ToString();
            txt_LeaveTo.Text = ds.Tables[0].Rows[0]["ToDate"].ToString();
            txt_Comment.Text = ds.Tables[0].Rows[0]["Comments"].ToString();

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
        
        if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "N")
        {
            this.addupdateScheduleLeave(0);
        }
        else if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "E")
        {
            this.addupdateScheduleLeave(Convert.ToInt32(ViewState["Gen_lvid"].ToString()));
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/ViewScheduleLeave.aspx");
    }
    protected void CV_Enddate_ServerValidate1(object source, ServerValidateEventArgs args)
    {
        DateTime startdate = Cls_ValidateDate.Retrive_Date(txt_LeaveFrom.Text, "dd/MM/yyyy");
        DateTime enddate = Cls_ValidateDate.Retrive_Date(txt_LeaveTo.Text, "dd/MM/yyyy");
        if (enddate.CompareTo(startdate) < 0)
        {
            args.IsValid = false;
            CV_Enddate.ErrorMessage = "To date should be greater than From  date";
        }
        //else if (enddate.CompareTo(startdate) == 0)
        //{
        //    //args.IsValid = true; 
        //    if (Convert.ToInt32(ddl_StHr.SelectedValue) < Convert.ToInt32(ddl_EndHr.SelectedValue))
        //    {
        //        args.IsValid = true;
        //    }
        //    else if (Convert.ToInt32(ddl_StHr.SelectedValue) == Convert.ToInt32(ddl_EndHr.SelectedValue))
        //    {
        //        if (Convert.ToInt32(ddl_StMin.SelectedValue) <= Convert.ToInt32(ddl_EndMin.SelectedValue))
        //        {
        //            args.IsValid = true;
        //            //CV_Enddate.ErrorMessage = "End date should be greater than start date";
        //        }
        //        else
        //        {
        //            args.IsValid = false;
        //            CV_Enddate.ErrorMessage = "End Minutes should be greater than start date";
        //        }
        //    }
        //    else
        //    {
        //        args.IsValid = false;
        //        CV_Enddate.ErrorMessage = "End Hours should be greater than start Hours";
        //    }
        //}
        else
        {
            args.IsValid = true;
        }
        
    }
}
