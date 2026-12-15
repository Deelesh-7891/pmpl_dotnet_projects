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

public partial class Admin_Reminder : System.Web.UI.Page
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
            this.Fill_Date();

            if (Request.QueryString["mode"] != null)
            {
                if (Request.QueryString["mode"] == "E" && Request.QueryString["rid"] != null)
                {
                    ViewState["Gen_remid"] = Request.QueryString["rid"].ToString();
                    this.ShowReminderByID(Convert.ToInt32(ViewState["Gen_remid"].ToString()));
                }
                else if (Request.QueryString["mode"] == "E" && Request.QueryString["rid"] == null)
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
    private void addupdateReminder(int remid)
    {
        Reminder objrem = new Reminder();
        objrem.RMID = remid;
        objrem.ReminderName = txt_RemName.Text.Trim();
        objrem.ReminderDesc = txt_RemDesc.Text.Trim();
        objrem.ReminderDate = txt_RemDate.Text.Trim();
        objrem.ReminderTimeHH = ddl_RemHr.SelectedValue.ToString();
        objrem.ReminderTimeMM = ddl_RemMin.SelectedValue.ToString();
        objrem.TransBy = myProfile.UserID;

        int result = ReminderDB.AddUpdateReminder(objrem);
        if (result == 1)
        {
            if (remid == 0)
                lbl_Msg.Text = "Reminder added successfully.";
            else
                lbl_Msg.Text = "Reminder updated successfully.";

            lbtn_add.Enabled = false;
        }
        else if (result == 2)
        {
            lbl_Msg.Text = "Reminder Name already exists for the Date" + objrem.ReminderDate;
        }
        else
        {
            lbl_Msg.Text = "Reminder not added/updated!";
        }
    }
    private void Fill_Date()
    {
        #region Reminder Dropdown
        //------ Fill Hours in Hrs Dropdown
        for (int i = 0; i <= 23; i++)
        {
            if (i < 10)
            {
                string k = "0" + i.ToString();
                ddl_RemHr.Items.Add(k);
            }
            else
            {
                ddl_RemHr.Items.Add(i.ToString());
            }
        }
        //-------------

        //-------- Fill Minutes in Min DropDown
        for (int i = 0; i <= 59; i++)
        {
            if (i < 10)
            {
                string k = "0" + i.ToString();
                ddl_RemMin.Items.Add(k);
            }
            else
            {
                ddl_RemMin.Items.Add(i.ToString());
            }
        }
        //--------       
        #endregion

        img_RemDate.Attributes.Add("onclick", "displayCalendar(" + txt_RemDate.ClientID + ",'dd/mm/yyyy'," + txt_RemDate.ClientID + ")");
    }
    private void ShowReminderByID(int remid)
    {
        DataSet ds = ReminderDB.GetReminderByID(remid);
        if (ds.Tables[0].Rows.Count == 1)
        {
            txt_RemName.Text = ds.Tables[0].Rows[0]["ReminderName"].ToString();
            txt_RemDate.Text = ds.Tables[0].Rows[0]["ReminderDate"].ToString();
            txt_RemDesc.Text = ds.Tables[0].Rows[0]["ReminderDesc"].ToString();
            Utility.SetDDLValue(ddl_RemHr, ds.Tables[0].Rows[0]["ReminderTimeHH"].ToString());
            Utility.SetDDLValue(ddl_RemMin, ds.Tables[0].Rows[0]["ReminderTimeMM"].ToString());                        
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
        if (txt_RemDesc.Text.Trim() == string.Empty)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Description is Empty !');", true);
            return;
        }
        if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "N")
        {
            this.addupdateReminder(0);
        }
        else if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "E")
        {
            this.addupdateReminder(Convert.ToInt32(ViewState["Gen_remid"].ToString()));
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/ViewReminder.aspx");
    }
}
