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

public partial class Admin_Masters_MailServerDetail : System.Web.UI.Page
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
            //mailFrom.Visible = false;
            MailTO.Visible = false;
            if (myProfile.RoleID != Constants.roleAdmin)
            {
                btnfalse.Visible = false;
            }
            else
            {
                btnfalse.Visible = true;
            }
            this.GetSmtpData();
        }
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Level
        this.addupdateSMtpmail(0);
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Home.aspx");
    }
    private void addupdateSMtpmail(int smtpid)
    {
        Mailserver objMailServer = new Mailserver();
        objMailServer.SMTPID =smtpid;
        objMailServer.SMTPMailServer =txt_Mailserver.Text.Trim();
        objMailServer.SMTPUserName =txt_UserName.Text.Trim();
        objMailServer.SMTPPassword = txt_Pwd.Text.Trim();
        objMailServer.EmailTo = txt_EmailTo.Text.Trim();
        objMailServer.ErrorEmailFrom = txt_EmailFrm.Text.Trim();
        DataSet ds = MAilserverDB.AddUpdateMailserver(objMailServer);
        if (ds.Tables[0].Rows.Count>0)
        {

            lbl_Msg.ForeColor =System.Drawing.Color.Green;
            lbl_Msg.Text = "Server Details Added Successfully!";
            txt_Mailserver.Text = ds.Tables[0].Rows[0]["SMTPMailServer"].ToString();
            txt_UserName.Text = ds.Tables[0].Rows[0]["SMTPUserName"].ToString();
            txt_Pwd.Attributes.Add("value", ds.Tables[0].Rows[0]["SMTPPassword"].ToString());
            txt_EmailTo.Text = ds.Tables[0].Rows[0]["EmailTo"].ToString();
            txt_EmailFrm.Text = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();

        }
        else 
        {
            lbl_Msg.ForeColor =System.Drawing.Color.Red;
            lbl_Msg.Text = "Server Details Not Added!";
        }
    }
    private void GetSmtpData()
    {
        DataSet ds = new DataSet();
        ds = MAilserverDB.GetSMTPMAILData();
        if (ds.Tables[0].Rows.Count > 0)
        {
            txt_Mailserver.Text = ds.Tables[0].Rows[0]["SMTPMailServer"].ToString();
            txt_UserName.Text = ds.Tables[0].Rows[0]["SMTPUserName"].ToString();
            txt_Pwd.Attributes.Add("value", ds.Tables[0].Rows[0]["SMTPPassword"].ToString());
            txt_EmailTo.Text = ds.Tables[0].Rows[0]["EmailTo"].ToString();
            txt_EmailFrm.Text = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
        }
        else
        {
            txt_Mailserver.Text = string.Empty;
            txt_UserName.Text = string.Empty;
            txt_Pwd.Text = string.Empty;
            txt_EmailTo.Text = string.Empty;
            txt_EmailFrm.Text = string.Empty;
        }
    }
}
