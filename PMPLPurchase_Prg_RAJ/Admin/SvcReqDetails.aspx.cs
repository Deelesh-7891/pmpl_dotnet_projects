using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Net.Mail;
using System.Configuration;
using System.Collections;
using System.Net;
using SendMail;

public partial class Admin_SvcReqDetails : System.Web.UI.Page
{
    EMAIL_ATTACHMENT objSendMail = new EMAIL_ATTACHMENT();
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase && myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            clsDropDownList.FillDDLAll(ddl_Status, Constants.tblStatus, "StatusID", "StatusName");
            txt_Subject.Attributes.Add("readonly", "true");
            txt_Desc.Attributes.Add("readonly", "true");
            if (Request.QueryString["srid"] != null)
            {

                ViewState["srid"] = Request.QueryString["srid"].ToString();
                this.BindGrid(ViewState["srid"].ToString());
                // Request statuus should be changed to Responded
                string reqStatus = Constants.respondedStatus;
                
                if (reqStatus == lbl_Status.Text)
                {
                    int result = SvcRequestDB.UpdateRequestStatus(ViewState["srid"].ToString(), reqStatus, "Update Operation - Request responded", myProfile.UserID);
                }
                if (myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.rolePurchase)
                {
                    lbtn_Save.Visible = true;
                    //lbtn_AddToSoln.Visible = true;
                    lbtn_AddToSolun.Visible = true;
                    lbtn_CallTransfer.Visible = true;
                }
                else
                {
                    lbtn_Save.Visible = false;
                   // lbtn_AddToSoln.Visible = false;
                    lbtn_AddToSolun.Visible = false;
                    lbtn_CallTransfer.Visible = false;
                }
            }
        }
    }

    #region MethodDefinition
    private void BindGrid(string srId)
    {
        DataSet ds = new DataSet();
        ds = SvcRequestDB.GetReqHistoryData(srId);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            lbl_SrId.Text = ds.Tables[2].Rows[0]["SRID"].ToString();
            lbl_Priority.Text = ds.Tables[0].Rows[0]["PrName"].ToString();
            lbl_Status.Text = ds.Tables[0].Rows[0]["ReqStatusName"].ToString();
            lbl_DuebyTime.Text = ds.Tables[0].Rows[0]["DueByTime"].ToString();
            txt_Subject.Text = ds.Tables[0].Rows[0]["SRSubject"].ToString();
            txt_Desc.Text = ds.Tables[0].Rows[0]["SRDesc"].ToString();
            lbl_cat.Text = ds.Tables[0].Rows[0]["CatName"].ToString();
            lbl_SubCat.Text = ds.Tables[0].Rows[0]["SubCatName"].ToString();
            lbl_Item.Text = ds.Tables[0].Rows[0]["ReqItem"].ToString();
            lbl_Mode.Text = ds.Tables[0].Rows[0]["ModeName"].ToString();
            lbl_SLA.Text = ds.Tables[0].Rows[0]["SLAName"].ToString();
            lbl_Level.Text = ds.Tables[0].Rows[0]["LevelName"].ToString();
            lbl_Template.Text = ds.Tables[0].Rows[0]["TempName"].ToString();
            lbl_CreatedOn.Text = ds.Tables[0].Rows[0]["CreatedOn"].ToString();
            lbl_CreatedBy.Text = ds.Tables[0].Rows[0]["CreatedByName"].ToString();
            lbl_AssignTo.Text = ds.Tables[0].Rows[0]["AssignedToName"].ToString();
            

            // Requestor Details
            lbl_ReqName.Text = ds.Tables[0].Rows[0]["RequesterName"].ToString();
            lbl_Desgn.Text = ds.Tables[0].Rows[0]["DesigName"].ToString();
            lbl_Dept.Text = ds.Tables[0].Rows[0]["DeptName"].ToString();
            lbl_Mobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
            ViewState["SVC_Mobile"] = ds.Tables[0].Rows[0]["Mobile"].ToString();
            lbl_Phone.Text = ds.Tables[0].Rows[0]["ContactNo"].ToString();
            if (ds.Tables[0].Rows[0]["Extn"].ToString() != string.Empty)
                lbl_Extn.Text = "-" + ds.Tables[0].Rows[0]["Extn"].ToString();
            lbl_Email.Text = ds.Tables[0].Rows[0]["EmailID"].ToString();

            //--added by arti
            if (ds.Tables[0].Rows[0]["AssignedTo"].ToString() != string.Empty)
            {
                ViewState["AssignToID"] = ds.Tables[0].Rows[0]["AssignedTo"].ToString();
            }
            else
            {
                ViewState["AssignToID"] = null;
            }


            if (lbl_Email.Text != string.Empty)
            {
                ViewState["ReqEmail"] = lbl_Email.Text;
            }
            //------
            // Resolution
           // txt_Resolution.Text = ds.Tables[0].Rows[0]["Resolution"].ToString();
            if (ds.Tables[0].Rows[0]["ReqStatusID"].ToString() != string.Empty)
                Utility.SetDDLValue(ddl_Status, ds.Tables[0].Rows[0]["ReqStatusID"].ToString());
            else
                ddl_Status.SelectedIndex = 0;
            // Attachments
            gv_attach.DataSource = ds.Tables[1];
            gv_attach.DataBind();
            // Request History Details
            gv_ReqHistory.DataSource = ds.Tables[2];
            gv_ReqHistory.DataBind();
        }

    }
  
    #endregion
    protected void lbtn_Save_Click(object sender, EventArgs e)
    {
        if (txt_Resolution.Text != string.Empty && ddl_Status.SelectedIndex > 0)
        {
            //-- added by arti----
            int AssignTOID = 0;
            if (ViewState["AssignToID"] != null)
            {
                AssignTOID = Convert.ToInt32(ViewState["AssignToID"]);
            }
            string emailrequester = ViewState["ReqEmail"].ToString();
            //--------

            string srId = ViewState["srid"].ToString();
            string resolution = txt_Resolution.Text;
            int reqStatus = Convert.ToInt32(ddl_Status.SelectedValue);
            string reason = "Update Operation - Resolution/Status (" + ddl_Status.SelectedItem.Text + ") updated (" + txt_Resolution.Text + ")";
            int transBy = myProfile.UserID;
            int result = SvcRequestDB.UpdateSvcRequest(srId, resolution, reqStatus, reason, transBy);

            

            if (result >= 1)
            {


                // save mail
                string tempresolution = string.Empty;
                if (chk_Config.Checked)
                {
                    tempresolution ="System Configuration Update:" + txt_Resolution.Text;
                }
                else
                {
                    tempresolution = txt_Resolution.Text;
                }

                Hashtable ht11 = MailTrackDetails();
                MailTrack objmailtrack = new MailTrack();
                objmailtrack.SRID = ViewState["srid"].ToString();
                objmailtrack.TransBy = myProfile.UserID;

                objmailtrack.Body = "<table width=100% border=0 cellspacing=3 cellpadding=0><tr><td><table width=100%  style='border:0px solid #ccc; font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' border=0 cellspacing=0 cellpadding=0>" +
                                    "<tr><td><table width=100% border=0 cellspacing=0 cellpadding=0> <tr> <td><table width=100% border=0 cellspacing=0 cellpadding=3> <tr><td><table width=100% border=0 cellspacing=0 cellpadding=3 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;'><tr><td width=35% valign=top><strong>To</strong>" +
                                    "</td><td width=65% valign=top>" + lbl_ReqName.Text + "</td></tr>" +
                                    "<tr><td valign=top ><strong>Email</strong></td><td valign=top >" + lbl_Email.Text + "</td></tr>" +
                                    "<tr><td valign=top><strong>Date</strong></td><td valign=top >" + System.DateTime.Now + "</td></tr>" +
                                    //"<tr><td colspan=2 valign=top style='background: #6D7B8D; font-color:#FFFFFF;'><b>Reason for Outage</b></td></tr>" +
                                    "<tr><td valign=top><strong>Trouble Ticket Number:</strong></td><td valign=top>" + ViewState["srid"].ToString() + "</td></tr>" +
                                    //"<tr><td valign=top><strong>Service Type:</strong></td><td valign=top>" + lbl_Priority.Text + "</td></tr>" +
                    //"<tr><td valign=top><strong>Emplore-ID:</strong></td><td valign=top>" + hdn_Code.Value + "</td></tr>" +
                                    "<tr><td valign=top><strong>Reason for Outage:</strong></td><td valign=top>" + txt_Subject.Text + "</td></tr>" +
                    //"<tr><td valign=top><strong>Description:</strong></td><td valign=top>" + ddl_Level.SelectedItem.ToString() + "</td></tr>" +
                                    "<tr><td >Fault /Action Taken:</td><td>" + tempresolution + " and Status is " + ddl_Status.SelectedItem.Text + "</td></tr>" +
                                    //"<tr><td valign=top><strong>Reported by:</strong></td><td valign=top>Helpdesk</td></tr>" +
                                    //"<tr><td valign=top><strong>Contact Number:</strong></td><td valign=top>Direct+91-120-4093924</td></tr>" +
                                    "<tr><td valign=top><strong>Report written by:</strong></td><td valign=top>" + myProfile.FullName + "</td></tr>" +
                                    "<tr><td valign=top><strong>Contact No:</strong></td><td valign=top>" +Convert.ToString(ViewState["SVC_Mobile"]) + "</td></tr>" +
                                    //"<tr><td colspan=2 valign=top  style='background: #A0CFEC;'><strong>Help Desk</strong></td></tr>" +
                                    //"<tr><td colspan=2 valign=top style='background: #A0CFEC;'><strong>Email:helpdesk@ppapco.com</strong></td></tr>" +
                                    /*"<tr><td colspan=2 valign=top style='background: #A0CFEC;'><strong>Direct+91-120-4093924</strong></td></tr>*/"</table></td></tr>" +
                                    "<tr><td></td></tr></table></td></tr></table></td></tr></table></td></tr></table>";
                //objmailtrack.Body = "<table width=100% border=1><tr><td><table align=center  width=95% border=1  border-style=outline  cellspacing=0  rules=all><tr><td width=20%><b>To</b></td>"
                //                     + "<td>" + txt_ReqName.Text + "</td></tr><tr>"
                //                     + "<td><b>Email</b></td><td>" + txt_EmailId.Text + "</td></tr>"
                //                     + "<tr><td><b>Date</b></td><td>" + System.DateTime.Now + "</td></tr>"
                //                       + "<tr><td bgcolor=#6699FF  colspan=2><b>Reason for Outage</b></td></tr>"
                //                        + "<tr><td ><b>Trouble Ticket Number:</b></td><td>" + ViewState["SRID"].ToString() + "</td></tr>"
                //                      + "<tr><td ><b>Service Type:</b></td><td>" + ddl_Cat.SelectedItem.ToString() + "</td></tr>"
                //                      + "<tr> <td ><b>Emplore-ID:</b></td><td>" + hdn_Code.Value + "</td></tr>"
                //                       + "<tr><td><b>Reason for Outage:</b></td><td>" + txt_Subject.Text + "</td></tr>"
                //                       + "<tr><td><b>Description:</b></td><td>" + ddl_Level.SelectedItem.ToString() + "</td></tr>"
                //                       + "<tr><td><b>Reported by:</b></td><td>Helpdesk</td></tr>"
                //                       + "<tr><td><b>Contact Number:</b></td><td>Direct+91-120-4093924</td></tr>"
                //    //+ "<tr><td >Fault /Action Taken:</td><td> &nbsp;</td></tr>"
                //                        + "<tr><td><b>Report written by:</b></td><td>" + ddl_SvcEngineer.SelectedItem.ToString() + "</td></tr>"
                //    //+ "<tr><td>&nbsp;</td><td>&nbsp;</td></tr>"
                //    //+ "<tr><td>Report written by:</td><td>&nbsp;</td></tr>"
                //                        + "<tr><td><b>Contact No:</b></td><td>" + ViewState["SVC_Mobile"].ToString() + "</td></tr>"
                //                        + "<tr><td colspan=2></td></tr>"
                //                        + "<tr><td bgcolor=#6699FF colspan=2><b>Help Desk</b></td></tr>"
                //                        + "<tr><td bgcolor=#6699FF  colspan=2><b>Email:helpdesk@ppapco.com</b></td></tr>"
                //                        + "<tr><td bgcolor=#6699FF  colspan=2>Direct+91-120-4093924</td></tr>"
                //                        + "</table></td><tr><tr><td><table width=90% ><tr><td>" + txt_Desc.Text + "</td></tr></table></td></tr></table><br/>";
                objmailtrack.FromEmail = ht11["fromEmail"].ToString();
                objmailtrack.FromName = ht11["fromName"].ToString();
                objmailtrack.BccEmail = ht11["emailBcc"].ToString();
                objmailtrack.CcEmail = ht11["emailCC"].ToString();
                objmailtrack.ToEmail = ht11["EmailTO"].ToString();
                int resultmailTrack = MailTrackDB.AddUpdateMailTrack(objmailtrack);






                // end save mail




                //DataSet ds = new DataSet();
                //ds = SvcRequestDB.GetReqHistoryData(srId);               
                //string SystemID = ds.Tables[0].Rows[0]["SystemID"].ToString();
                //DataSet ds1 = new DataSet();
                //ds1 = SvcRequestDB.GetSysCreateHeader(SystemID);
                //lbl_Config.Text = ds1.Tables[0].Rows[0]["SystemConfig"].ToString();


                if (chk_Config.Checked)
                {
                    string sysconfig=string.Empty;
                    if (ViewState["ConfigDetail"] != null)
                    {
                        sysconfig = ViewState["ConfigDetail"].ToString() + ',' + txt_Resolution.Text;
                    }
                    else
                    {
                        sysconfig = txt_Resolution.Text;
                    }

                    result = SvcRequestDB.UpdateSysCreateHead(ViewState["SystemID"].ToString(), sysconfig, transBy);
                    MailProcess(AssignTOID, emailrequester);
                }
                else
                {
                    MailProcess(AssignTOID, emailrequester);
                    #region Commented Code: By Prince Mail Process function has been used

                    //DataSet dsA = new DataSet();
                    //dsA = SvcRequestDB.GetAssignToEmail(AssignTOID);
                    //string roleid = Constants.roleAdmin;
                    //DataSet ds = new DataSet();
                    //ds = SvcRequestDB.GetEmailIDAdmin(roleid);

                    //if (ds.Tables[0] != null)
                    //{
                    //    ArrayList arrayList = new ArrayList();
                    //    //foreach (DataRow dr in ds.Tables[0].Rows)
                    //    //{
                    //    //    arrayList.Add(dr["EmailID"]);
                    //    //}
                    //    arrayList.Add(emailrequester);
                    //    string[] EmailTo = (string[])arrayList.ToArray(typeof(string));
                    //    //SendMail(EmailTo, txt_Subject.Text + ';' + lbl_ReqName.Text + ';' + "Ticket No:" + ViewState["srid"].ToString(), txt_Desc.Text, false,lbl_Email.Text.ToString(), lbl_AssignTo.Text);dsA.Tables[0].Rows[0]["EmailID"].ToString()

                    //    #region Code Commented: Due to Mailing Process by using Mail DLL

                    //    //SendMail1(EmailTo, "Ticket No:" + ViewState["srid"].ToString(), txt_Resolution.Text, true, "", myProfile.FullName,"","");

                    //    #endregion


                    //    #region Mail Process by DLL 


                    //    #region Finding Attachment For Mail 
                    //    string baseLocation = Server.MapPath("~/Attachment/SRDocs/");
                    //    DataSet ds1 = Common.GETAttachment(ViewState["srid"].ToString());
                    //    ArrayList arrayList_AA = new ArrayList();
                    //    string[] SRattach;
                    //    SRattach = new string[ds1.Tables[0].Rows.Count];
                    //    for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                    //    {
                    //        SRattach[i] = baseLocation + ds1.Tables[0].Rows[0]["AttachName"].ToString();
                    //    }
                    //    #endregion

                    //    DataSet ds_server = new DataSet();
                    //    ds = Common.GETSMTPSERVER();
                    //    string fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
                    //    string fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
                    //    string pwd = ds.Tables[0].Rows[0]["SMTPPassword"].ToString();
                    //    string SName = ds.Tables[0].Rows[0]["SMTPMailServer"].ToString();
                    //    string subject = "Ticket No:" + ViewState["srid"].ToString();
                    //    string message = string.Empty;

                    //    #region Mail Concatenation

                    //    string body1 = string.Empty;
                    //    body1 = "<html><head><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /></head><body><table width=100% border=0 cellspacing=0 cellpadding=0><tr><td><table width=100% border=0 cellspacing=0 cellpadding=0>";
                    //    DataSet dsmailtrack = new DataSet();
                    //    int k = 0;
                    //    dsmailtrack = MailTrackDB.GetMailTrackDetails(ViewState["srid"].ToString());
                    //    if (dsmailtrack.Tables[0].Rows.Count > 0)
                    //    {
                    //        for (int i = 0; i < dsmailtrack.Tables[0].Rows.Count; i++)
                    //        {
                    //            if (k == 0)
                    //            {
                    //                body1 = body1 + "<tr><td><table width=100% border=0 cellspacing=3 cellpadding=0><tr><td>" +
                    //                    "<table width=100% style='border: 0px solid #ccc; font-family: Verdana, Geneva, sans-serif;font-size: 9pt; color: #000;' border=0 cellspacing=0 cellpadding=0><tr><td>" +
                    //                     dsmailtrack.Tables[0].Rows[i]["Body"] + "</td></tr></table></td></tr></table></td></tr>";
                    //            }
                    //            else
                    //            {

                    //                body1 = body1 + "<tr><td><table width=100% border=0 cellspacing=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt;' cellpadding=0>" +
                    //                       "<tr><td style='background: #fff;'></td></tr><tr>" +
                    //                       "<td align=center><span style=" + "\"" + "font-family: 'Times New Roman', Times, serif; font-size: medium; font-weight: bold; color: blue;" + "\"" + ">----------------------------------------------------- Previous Mail (" + dsmailtrack.Tables[0].Rows[i]["CreatedOn"] + ")----------------------------------------------------------</span></td></tr><tr>" +
                    //                       "<td style='background: #fff;'><table width=100% border=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' cellspacing=3 cellpadding=3>" +
                    //                       "<tr><td width=25%><strong>From:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromName"] + "</td><td width=25%><strong>FromEmailID:</strong></td>" +
                    //                       "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromEmail"] + "</td></tr><tr><td width=25%><strong>ToEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["ToEmail"] + "</td>" +
                    //                       "<td width=25%><strong>CcEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["CcEmail"] + "</td></tr><tr><td width=25%><strong>BccEmail:</strong></td>" +
                    //                       "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["BccEmail"] + "</td><td width=25%>&nbsp;</td><td width=25%>&nbsp;</td></tr></table></td>" +
                    //                       dsmailtrack.Tables[0].Rows[i]["Body"] +
                    //                       "</tr><tr><td></td></tr></table></td></tr>";
                    //            }
                    //            k++;
                    //        }
                    //    }
                    //    body1 = body1 + "</table></td></tr></table></body></html>";


                    //    #endregion

                    //    #region CC Information in Array

                    //    string roleid_admin = Constants.roleAdmin;//myProfile.RoleID;
                    //    DataSet ds_admin = new DataSet();
                    //    ds_admin = SvcRequestDB.GetEmailIDAdmin(roleid_admin);
                    //    ArrayList arrayList_CC = new ArrayList();
                    //    if (ds_admin.Tables[0] != null)
                    //    {
                    //        foreach (DataRow dr in ds_admin.Tables[0].Rows)
                    //        {
                    //            arrayList_CC.Add(dr["EmailID"]);
                    //        }

                    //        int AssignTOID_i = 0;
                    //        if (ViewState["AssignToID"] != null)
                    //        {
                    //            AssignTOID_i = Convert.ToInt32(ViewState["AssignToID"]);
                    //        }
                    //        dsA = SvcRequestDB.GetAssignToEmail(AssignTOID_i);
                    //        if (AssignTOID_i != 0)
                    //        {
                    //            if (dsA.Tables[0].Rows.Count > 0)
                    //            {
                    //                if (dsA.Tables[0].Rows[0]["EmailID"].ToString() != string.Empty)
                    //                {
                    //                    arrayList_CC.Add(dsA.Tables[0].Rows[0]["EmailID"].ToString());
                    //                }
                    //            }
                    //        }

                    //    }
                    //    string[] emilCC = (string[])arrayList_CC.ToArray(typeof(string));

                        
                    //    #endregion
                    //    string emailBcc = "prince@accent.in";
                    //    string[] EmailCC, BCC;
                    //    EmailCC = new string[1];
                    //    BCC = new string[0];
                    //    EmailCC[0] = string.Empty;

                    //    bool ishtml = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_HTML"].ToString());
                    //    bool isauth = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_Auth"].ToString());
                    //    bool issslenable = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_SSLEnable"].ToString());
                    //    objSendMail.Send_Mail(SName, fromEmail, pwd, fromName, EmailTo, emilCC, BCC, subject, SRattach, body1, ishtml, isauth, issslenable);

                    //    #endregion

                    //}
                    //else
                    //{
                    //    lbl_Msg.ForeColor = System.Drawing.Color.Red;
                    //    lbl_Msg.Text = "There is no mail id for sending mail";
                    //}
                   #endregion

                }
                //lbl_Msg.Text = "Request Resolution/Status Added successfully.";
                txt_Resolution.Text = string.Empty;
                if (result >= 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Request Resolution/Status Added successfully!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Request Not Resolution/Status Added successfully!');", true);
                }
                this.BindGrid(srId);
            }
            else
            {
                //DataSet ds = new DataSet();
                //ds = SvcRequestDB.GetReqHistoryData(srId);
                //string SystemID = ds.Tables[0].Rows[0]["SystemID"].ToString();
                //DataSet ds1 = new DataSet();
                //ds1 = SvcRequestDB.GetSysCreateHeader(SystemID);
                //lbl_Config.Text = ds1.Tables[0].Rows[0]["SystemConfig"].ToString();
                //result = SvcRequestDB.UpdateSysCreateHead(ViewState["SystemID"].ToString(), sysconfig, transBy);
                lbl_Msg.Text = "Request Resolution/Status updated successfully!";
                txt_Resolution.Text = string.Empty;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Request Not Resolution/Status updated successfully!');", true);
                this.BindGrid(srId);
            }
        }
    }

    public void MailProcess(int AssignTOID, string emailrequester)
    {

        DataSet dsA = new DataSet();
        dsA = SvcRequestDB.GetAssignToEmail(AssignTOID);
        string roleid = Constants.roleAdmin;
        DataSet ds = new DataSet();
        ds = SvcRequestDB.GetEmailIDAdmin(roleid);

        if (ds.Tables[0] != null)
        {
            ArrayList arrayList = new ArrayList();
            //foreach (DataRow dr in ds.Tables[0].Rows)
            //{
            //    arrayList.Add(dr["EmailID"]);
            //}
            arrayList.Add(emailrequester);
            string[] EmailTo = (string[])arrayList.ToArray(typeof(string));
            //SendMail(EmailTo, txt_Subject.Text + ';' + lbl_ReqName.Text + ';' + "Ticket No:" + ViewState["srid"].ToString(), txt_Desc.Text, false,lbl_Email.Text.ToString(), lbl_AssignTo.Text);dsA.Tables[0].Rows[0]["EmailID"].ToString()

            #region Code Commented: Due to Mailing Process by using Mail DLL

            //SendMail1(EmailTo, "Ticket No:" + ViewState["srid"].ToString(), txt_Resolution.Text, true, "", myProfile.FullName,"","");

            #endregion


            #region Mail Process by DLL


            #region Finding Attachment For Mail
            string baseLocation = Server.MapPath("~/Attachment/SRDocs/");
            DataSet ds1 = Common.GETAttachment(ViewState["srid"].ToString());
            ArrayList arrayList_AA = new ArrayList();
            string[] SRattach;
            SRattach = new string[ds1.Tables[0].Rows.Count];
            for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
            {
                SRattach[i] = baseLocation + ds1.Tables[0].Rows[0]["AttachName"].ToString();
            }
            #endregion

            DataSet ds_server = new DataSet();
            ds = Common.GETSMTPSERVER();
            string fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
            string fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
            string pwd = ds.Tables[0].Rows[0]["SMTPPassword"].ToString();
            string SName = ds.Tables[0].Rows[0]["SMTPMailServer"].ToString();
            string subject = "Ticket No:" + ViewState["srid"].ToString();
            string message = string.Empty;

            #region Mail Concatenation

            string body1 = string.Empty;
            body1 = "<html><head><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /></head><body><table width=100% border=0 cellspacing=0 cellpadding=0><tr><td><table width=100% border=0 cellspacing=0 cellpadding=0>";
            DataSet dsmailtrack = new DataSet();
            int k = 0;
            dsmailtrack = MailTrackDB.GetMailTrackDetails(ViewState["srid"].ToString());
            if (dsmailtrack.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsmailtrack.Tables[0].Rows.Count; i++)
                {
                    if (k == 0)
                    {
                        body1 = body1 + "<tr><td><table width=100% border=0 cellspacing=3 cellpadding=0><tr><td>" +
                            "<table width=100% style='border: 0px solid #ccc; font-family: Verdana, Geneva, sans-serif;font-size: 9pt; color: #000;' border=0 cellspacing=0 cellpadding=0><tr><td>" +
                             dsmailtrack.Tables[0].Rows[i]["Body"] + "</td></tr></table></td></tr></table></td></tr>";
                    }
                    else
                    {

                        body1 = body1 + "<tr><td><table width=100% border=0 cellspacing=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt;' cellpadding=0>" +
                               "<tr><td style='background: #fff;'></td></tr><tr>" +
                               "<td align=center><span style=" + "\"" + "font-family: 'Times New Roman', Times, serif; font-size: medium; font-weight: bold; color: blue;" + "\"" + ">----------------------------------------------------- Previous Mail (" + dsmailtrack.Tables[0].Rows[i]["CreatedOn"] + ")----------------------------------------------------------</span></td></tr><tr>" +
                               "<td style='background: #fff;'><table width=100% border=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' cellspacing=3 cellpadding=3>" +
                               "<tr><td width=25%><strong>From:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromName"] + "</td><td width=25%><strong>FromEmailID:</strong></td>" +
                               "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromEmail"] + "</td></tr><tr><td width=25%><strong>ToEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["ToEmail"] + "</td>" +
                               "<td width=25%><strong>CcEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["CcEmail"] + "</td></tr><tr><td width=25%><strong>BccEmail:</strong></td>" +
                               "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["BccEmail"] + "</td><td width=25%>&nbsp;</td><td width=25%>&nbsp;</td></tr></table></td>" +
                               dsmailtrack.Tables[0].Rows[i]["Body"] +
                               "</tr><tr><td></td></tr></table></td></tr>";
                    }
                    k++;
                }
            }
            body1 = body1 + "</table></td></tr></table></body></html>";


            #endregion

            #region CC Information in Array

            string roleid_admin = Constants.roleAdmin;//myProfile.RoleID;
            DataSet ds_admin = new DataSet();
            ds_admin = SvcRequestDB.GetEmailIDAdmin(roleid_admin);
            ArrayList arrayList_CC = new ArrayList();
            if (ds_admin.Tables[0] != null)
            {
                foreach (DataRow dr in ds_admin.Tables[0].Rows)
                {
                    arrayList_CC.Add(dr["EmailID"]);
                }

                int AssignTOID_i = 0;
                if (ViewState["AssignToID"] != null)
                {
                    AssignTOID_i = Convert.ToInt32(ViewState["AssignToID"]);
                }
                dsA = SvcRequestDB.GetAssignToEmail(AssignTOID_i);
                if (AssignTOID_i != 0)
                {
                    if (dsA.Tables[0].Rows.Count > 0)
                    {
                        if (dsA.Tables[0].Rows[0]["EmailID"].ToString() != string.Empty)
                        {
                            arrayList_CC.Add(dsA.Tables[0].Rows[0]["EmailID"].ToString());
                        }
                    }
                }

            }
            string[] emilCC = (string[])arrayList_CC.ToArray(typeof(string));


            #endregion
            string emailBcc = "prince@accent.in";
            string[] EmailCC, BCC;
            EmailCC = new string[1];
            BCC = new string[0];
            EmailCC[0] = string.Empty;

            bool ishtml = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_HTML"].ToString());
            bool isauth = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_Auth"].ToString());
            bool issslenable = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_SSLEnable"].ToString());
            objSendMail.Send_Mail(SName, fromEmail, pwd, fromName, EmailTo, emilCC, BCC, subject, SRattach, body1, ishtml, isauth, issslenable);

            #endregion

        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "There is no mail id for sending mail";
        }


    }

    protected void lbtn_CallTransfer_Click(object sender, EventArgs e)
    {
        //string roleid = myProfile.RoleID;
        string roleid = Constants.roleAdmin;
        DataSet ds = new DataSet();
        ds = SvcRequestDB.GetEmailIDAdmin(roleid);
        if (ds.Tables[0] != null)
        {
            ArrayList arrayList = new ArrayList();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                arrayList.Add(dr["EmailID"]);
            }
            string[] EmailTo = (string[])arrayList.ToArray(typeof(string));
            //SendMail(EmailTo, txt_Subject.Text + ';' + lbl_ReqName.Text + ';' + "Ticket No:" + ViewState["srid"].ToString(), txt_Desc.Text, false,lbl_Email.Text.ToString(), lbl_AssignTo.Text);
            SendMail(EmailTo, txt_Subject.Text + ';' + lbl_ReqName.Text + ';' + "Ticket No:" + ViewState["srid"].ToString(),"Call Transfer:" + txt_Resolution.Text, true, myProfile.EmailId, myProfile.FullName);

        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "There is no mail id for sending mail";
        }
        lbl_Msg.ForeColor = System.Drawing.Color.Green;
        lbl_Msg.Text = "Call transfered to Administrator sucessfully...";
    }
    protected void lbtn_AddToSolution_Click(object sender, EventArgs e)
    {
         string SRID=ViewState["srid"].ToString();
         Response.Redirect("Solution.aspx?srid=" + SRID);
    }
    protected void gv_ReqHistory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_attach_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_attach_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/SRDocs/");
        if (Directory.Exists(path))
        {
            try
            {
                string attachPath = path + gv_attach.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
                string filePath = path + gv_attach.SelectedRow.Cells[1].Text;
                if (File.Exists(attachPath))
                {
                    // File.Open(attachPath, FileMode.Open);
                    //Response.ContentType= "application/ms-word";
                    Response.AddHeader("content-disposition", "attachment; filename=" + attachPath);
                    FileStream sourceFile = new FileStream(attachPath, FileMode.Open);
                    long FileSize = sourceFile.Length;
                    byte[] getContent = new byte[(int)FileSize];
                    sourceFile.Read(getContent, 0, (int)sourceFile.Length);
                    sourceFile.Close();
                    Response.BinaryWrite(getContent);
                }
                else
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Red;
                    //lbl_Msg.Text = "There is no file for download";
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
    public bool SendMail(string[] toEmails, string subjectText, string messageText, bool IsBodyHtml, string fromEmail, string fromName)
    {
        bool bRetVal = false;
        try
        {
            DataSet ds = new DataSet();
            ds = Common.GETSMTPSERVER();
            MailMessage message = new MailMessage();
            MailAddress sender = new MailAddress(fromEmail, fromName);
            message.From = sender;
            for (int r = 0; r < toEmails.Length; r++)
            {
                message.To.Add(toEmails[r]);
            }
            message.Subject = subjectText;
            message.Body = messageText;
            message.IsBodyHtml = IsBodyHtml;
            //if (emailBcc != "" && ENABLE_BCC_EMAIL == "YES")
            //{
            //    MailAddress BCCAddress = new MailAddress(emailBcc);
            //    message.Bcc.Add(BCCAddress);
            //}
            //SmtpClient emailClient = new SmtpClient(ConfigurationManager.AppSettings["SMTPMailServer"].ToString());
            SmtpClient emailClient = new SmtpClient(ds.Tables[0].Rows[0]["SMTPMailServer"].ToString());
            emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            //emailClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
            emailClient.Send(message);
            bRetVal = true;
        }
        catch (Exception ex)
        {
            bRetVal = false;
            //lbl_Msg.Text = ex.Message;
        }
        return bRetVal;
    }
    public bool SendMail1(string[] toEmails, string subjectText, string messageText, bool IsBodyHtml, string fromEmail, string fromName, string cc, string bcc)
    {

        bool bRetVal = false;
        try
        {
            DataSet ds = new DataSet();
            ds = Common.GETSMTPSERVER();
            fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
            fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
            DataSet dsA = new DataSet();


            //if (myProfile.EmailId != string.Empty)
            //{
            //    fromName = myProfile.FullName;
            //    fromEmail = myProfile.EmailId;
            //}

            //int AssignTOID = 0;
            //if (ViewState["AssignToID"] != null)
            //{
            //    AssignTOID = Convert.ToInt32(ViewState["AssignToID"]);
            //}
            //dsA = SvcRequestDB.GetAssignToEmail(AssignTOID);
            //if (AssignTOID != 0)
            //{
            //    if (dsA.Tables[0].Rows.Count > 0)
            //    {
            //        if (dsA.Tables[0].Rows[0]["EmailID"].ToString() != string.Empty)
            //        {
            //            fromName = myProfile.FullName;
            //            fromEmail = myProfile.EmailId;//dsA.Tables[0].Rows[0]["EmailID"].ToString();
            //        }
            //    }
            //}
           



            //fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
            //fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
            MailMessage message = new MailMessage();
            MailAddress sender = new MailAddress(fromEmail, fromName);
            message.From = sender;
            for (int r = 0; r < toEmails.Length; r++)
            {
                message.To.Add(toEmails[r]);
            }
            message.Subject = subjectText;
            message.Body = messageText;
            message.IsBodyHtml = IsBodyHtml;
            string body1 = string.Empty;
            body1 = "<html><head><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /></head><body><table width=100% border=0 cellspacing=0 cellpadding=0><tr><td><table width=100% border=0 cellspacing=0 cellpadding=0>";
            DataSet dsmailtrack = new DataSet();
            int k = 0;
            dsmailtrack = MailTrackDB.GetMailTrackDetails(ViewState["srid"].ToString());
            if (dsmailtrack.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsmailtrack.Tables[0].Rows.Count; i++)
                {
                    if (k == 0)
                    {
                        body1 = body1 + "<tr><td><table width=100% border=0 cellspacing=3 cellpadding=0><tr><td>" +
                            "<table width=100% style='border: 0px solid #ccc; font-family: Verdana, Geneva, sans-serif;font-size: 9pt; color: #000;' border=0 cellspacing=0 cellpadding=0><tr><td>" +
                             dsmailtrack.Tables[0].Rows[i]["Body"] + "</td></tr></table></td></tr></table></td></tr>";
                    }
                    else
                    {

                        body1 = body1 + "<tr><td><table width=100% border=0 cellspacing=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt;' cellpadding=0>" +
                               "<tr><td style='background: #fff;'></td></tr><tr>" +
                               "<td align=center><span style=" + "\"" + "font-family: 'Times New Roman', Times, serif; font-size: medium; font-weight: bold; color: blue;" + "\"" + ">----------------------------------------------------- Previous Mail (" + dsmailtrack.Tables[0].Rows[i]["CreatedOn"] + ")----------------------------------------------------------</span></td></tr><tr>" +
                               "<td style='background: #fff;'><table width=100% border=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' cellspacing=3 cellpadding=3>" +
                               "<tr><td width=25%><strong>From:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromName"] + "</td><td width=25%><strong>FromEmailID:</strong></td>" +
                               "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromEmail"] + "</td></tr><tr><td width=25%><strong>ToEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["ToEmail"] + "</td>" +
                               "<td width=25%><strong>CcEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["CcEmail"] + "</td></tr><tr><td width=25%><strong>BccEmail:</strong></td>" +
                               "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["BccEmail"] + "</td><td width=25%>&nbsp;</td><td width=25%>&nbsp;</td></tr></table></td>" +
                               dsmailtrack.Tables[0].Rows[i]["Body"] +
                               "</tr><tr><td></td></tr></table></td></tr>";
                    }
                    k++;
                }
            }
            body1 = body1 + "</table></td></tr></table></body></html>";
            message.Body = body1;
            string emailBcc = "prince@accent.in";
            string roleid = Constants.roleAdmin;//myProfile.RoleID;
            DataSet ds1 = new DataSet();
            ds1 = SvcRequestDB.GetEmailIDAdmin(roleid);
            if (ds1.Tables[0] != null)
            {
                ArrayList arrayList1 = new ArrayList();
                foreach (DataRow dr in ds1.Tables[0].Rows)
                {
                    arrayList1.Add(dr["EmailID"]);
                }

                int AssignTOID = 0;
                if (ViewState["AssignToID"] != null)
                {
                    AssignTOID = Convert.ToInt32(ViewState["AssignToID"]);
                }
                dsA = SvcRequestDB.GetAssignToEmail(AssignTOID);
                if (AssignTOID != 0)
                {
                    if (dsA.Tables[0].Rows.Count > 0)
                    {
                        if (dsA.Tables[0].Rows[0]["EmailID"].ToString() != string.Empty)
                        {
                            arrayList1.Add(dsA.Tables[0].Rows[0]["EmailID"].ToString());
                        }
                    }
                }



                string[] emilCC = (string[])arrayList1.ToArray(typeof(string));
                emailBcc = "prince@accent.in";
                if (emailBcc != "")
                {
                    MailAddress BCCAddress = new MailAddress(emailBcc);
                    message.Bcc.Add(BCCAddress);
                }
                if (emilCC.Length > 0)
                {
                    for (int i = 0; i < emilCC.Length; i++)
                    {
                        message.CC.Add(new MailAddress(emilCC[i].ToString()));
                    }
                }
            }
            SmtpClient emailClient = new SmtpClient(ds.Tables[0].Rows[0]["SMTPMailServer"].ToString());
            emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            //emailClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
            emailClient.Send(message);
            bRetVal = true;
        }
        catch (Exception ex)
        {
            bRetVal = false;
            //lbl_Msg.Text = ex.Message;
        }
        return bRetVal;
    }
    public bool SendMail2(string[] toEmails, string subjectText, string messageText, bool IsBodyHtml, string fromEmail, string fromName)
    {
        bool bRetVal = false;
        try
        {
            DataSet ds = new DataSet();
            ds = Common.GETSMTPSERVER();
            MailMessage message = new MailMessage();
            MailAddress sender = new MailAddress(fromEmail, fromName);
            message.From = sender;
            for (int r = 0; r < toEmails.Length; r++)
            {
                message.To.Add(toEmails[r]);
            }
            message.Subject = subjectText;
            message.Body = messageText;
            message.IsBodyHtml = IsBodyHtml;
            message.Body = "<html><body><table width=100%><tr><td><table align=center  width=95% border=1  border-style=outline  cellspacing=0  rules=all><tr><td>To</td>"
                            + "<td>" + lbl_ReqName.Text + "</td></tr><tr>"
                            + "<td>Email</td><td>" + lbl_Email.Text + "</td></tr>"
                            + "<tr><td>Date</td><td>" + System.DateTime.Now + "</td></tr>"
                              + "<tr><td bgcolor=#6699FF  colspan=2>Reason for Outage</td></tr>"
                               + "<tr><td >Trouble Ticket Number:</td><td>" + ViewState["srid"].ToString() + "</td></tr>"
                             + "<tr><td >Service Type:</td><td>" + lbl_Priority.Text + "</td></tr>"
                //+ "<tr> <td >Emplore-ID:</td><td>" + hdn_Code.Value + "</td></tr>"
                              + "<tr><td>Reason for Outage:</td><td>" + txt_Subject.Text + "</td></tr>"
                //+ "<tr><td>Description:</td><td>" + ddl_Level.SelectedItem.ToString() + "</td></tr>"
                              + "<tr><td>Reported by:</td><td>Helpdesk</td></tr>"
                              + "<tr><td>Contact Number:</td><td>Direct+91-120-4093924</td></tr>"
                              + "<tr><td >Fault /Action Taken:</td><td>" + txt_Resolution.Text +  " and Status is "+ddl_Status.SelectedItem.Text +"</td></tr>"
                               + "<tr><td>Report written by:</td><td>"+ myProfile.FullName+"</td></tr>"
                //+ "<tr><td>&nbsp;</td><td>&nbsp;</td></tr>"
                //+ "<tr><td>Report written by:</td><td>&nbsp;</td></tr>"
                               + "<tr><td>Contact No:</td><td>" + ViewState["SVC_Mobile"].ToString() + "</td></tr>"
                               + "<tr><td colspan=2>&nbsp;</td></tr>"
                               + "<tr><td bgcolor=#6699FF colspan=2>Help Desk</td></tr>"
                               + "<tr><td bgcolor=#6699FF  colspan=2>Email:helpdesk@ppapco.com</td></tr>"
                               + "<tr><td bgcolor=#6699FF  colspan=2>Direct+91-120-4093924</td></tr>"
                               + "</table></td><tr><tr><td><table width=90% ><tr><td>" + txt_Desc.Text + "</td></tr></table></td></tr></table><br/></body></html>";
            SmtpClient emailClient = new SmtpClient(ds.Tables[0].Rows[0]["SMTPMailServer"].ToString());
            emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            //emailClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
            emailClient.Send(message);
            bRetVal = true;
        }
        catch (Exception ex)
        {
            bRetVal = false;
            //lbl_Msg.Text = ex.Message;
        }
        return bRetVal;
    }
    protected void chk_Config_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_Config.Checked)
        {
            DataSet ds = new DataSet();
            string srId = ViewState["srid"].ToString();
            ds = SvcRequestDB.GetReqHistoryData(srId);
            if (ds.Tables[0].Rows.Count>0)
            {
                string SystemID = ds.Tables[0].Rows[0]["SystemID"].ToString();
                if (SystemID != string.Empty)
                {
                    ViewState["SystemID"] = SystemID;
                }
                else
                {
                    ViewState["SystemID"] = "0";
                }
            }
            DataSet ds1 = new DataSet();
            ds1 = SvcRequestDB.GetSysCreateHeader(ViewState["SystemID"].ToString());
            if (ds1.Tables[0].Rows.Count > 0)
            {
                string ConfigDetail = ds1.Tables[0].Rows[0]["SystemConfig"].ToString();
                lbl_Config.Text = ConfigDetail;
                ViewState["ConfigDetail"] = ConfigDetail;
            }
            else
            {
                ViewState["ConfigDetail"] = null;
                lbl_Msg.Text = "System is not assigned to this request";
            }
        }
        else
        {
            lbl_Config.Text = string.Empty;
            ViewState["ConfigDetail"] = null;
        }
    }
    private Hashtable MailTrackDetails()
    {
        string roleid = Constants.roleAdmin;
        Hashtable ht = new Hashtable();
        string toEmails = string.Empty;
        string fromEmail = string.Empty;
        string fromName = string.Empty;
        DataSet ds = new DataSet();
        ds = Common.GETSMTPSERVER();
        fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
        fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
        ht["fromName"] = fromName;
        ht["fromEmail"] = fromEmail;
        for (int r = 0; r < toEmails.Length; r++)
        {
            toEmails = toEmails + toEmails[r] + ",";
        }
        DataSet ds2 = new DataSet();
        ds2 = SvcRequestDB.GetEmailIDAdmin(roleid);
        if (ds2.Tables[0] != null)
        {
            string EmailTo = string.Empty;

            //if (txt_EmailId.Text != string.Empty)
            if (lbl_Email.Text != string.Empty)
            {
                EmailTo = lbl_Email.Text.Trim() + ",";
            }
            //{
            for (int j = 0; j < ds2.Tables[0].Rows.Count; j++)
            {
                EmailTo = EmailTo + ds2.Tables[0].Rows[j]["EmailID"] + ",";
            }
            EmailTo = EmailTo.Remove(EmailTo.Length - 1, 1);
            //}
            ht["EmailTO"] = EmailTo;
        }

        DataSet ds1 = new DataSet();
        ds1 = SvcRequestDB.GetEmailIDAdmin(roleid);
        if (ds1.Tables[0] != null)
        {
            ArrayList arrayList1 = new ArrayList();
            foreach (DataRow dr in ds1.Tables[0].Rows)
            {
                arrayList1.Add(dr["EmailID"]);
            }
            string emilCC = string.Empty;
            string emailBcc = fromEmail;
            emailBcc = fromEmail;
            ht["emailBcc"] = fromEmail;
            if (emilCC.Length > 0)
            {
                for (int i = 0; i < emilCC.Length; i++)
                {
                    emilCC = emilCC + emilCC[i] + ",";
                }

            }
            ht["emailCC"] = emilCC;
        }
        return ht;

    }
}
