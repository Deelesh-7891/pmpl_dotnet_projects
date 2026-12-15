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
using System.Net.Mail;
using System.Drawing;
using System.Text;
//using System.Web.Mail;
//using System.Collections.Generic;
//using System.IO;
using System.Runtime.InteropServices;
//using System.Threading;
using System.Reflection;
using System.Text.RegularExpressions;
using System.IO;
using System.Net;
using SendMail;

public partial class Admin_ServiceReq : System.Web.UI.Page, System.Web.UI.ICallbackEventHandler
{
    EMAIL_ATTACHMENT objSendMail = new EMAIL_ATTACHMENT();
    MyProfile myProfile;
    static public ArrayList arrHif = new ArrayList();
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
        ScriptManager.GetCurrent(this).RegisterPostBackControl(lbtn_Attach);

        string callbackEvtRef = Page.ClientScript.GetCallbackEventReference(this, "evtArgs", "GetCallFromServer", "");
        string clientScript = "function CallServer(evtArgs){" + callbackEvtRef + ";}";
        Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "CallServer", clientScript, true);
        ViewState["SVC_Mobile"] = null;

        if (!Page.IsPostBack)
        {
            if (arrHif.Count != 0)
            {
                //arrHif.Count = 0;
                arrHif.Clear();
                //for (int i = 0; i < arrHif.Count; i++)
                //{
                //    arrHif.RemoveAt(i);
                //}
            }
            //Ratan txt_Location.Attributes.Add("readOnly", "true");
            //clsDropDownList.FillDDLAll(ddl_Mode, Constants.tblMode, "ModeID", "ModeName");
            //Utility.SetDDLText(ddl_Mode, "E-MAIL");
            //Utility.SetDDLText(ddl_Status, Constants.openStatus);
            //clsDropDownList.FillDDLAll(ddl_Priority, Constants.tblPriority, "PrID", "PrName");
            //Utility.SetDDLValue(ddl_Priority, "3");
            //clsDropDownList.FillDDLAll(ddl_Level, Constants.tblLevel, "LevelID", "LevelName");
            //Utility.SetDDLText(ddl_Level, "TIER 1");
            //clsDropDownList.FillDDLAll(ddl_Status, Constants.tblStatus, "StatusID", "StatusName");
            //clsDropDownList.FillDDLAll(ddl_Cat, Constants.tblCategory, "CatID", "Category");
            //string sqlQry1 = "SELECT TempID AS 'ID',TempName AS 'NAME' FROM RequestTemplate WHERE Status=1";
            //clsDropDownList.FillDDL(ddl_Template, sqlQry1);
            //clsDropDownList.FillDDLAll(ddl_Template, Constants.tblReqTemplate, "TempID", "TempName");
          //Ratan  this.BindSystem();
            string sqlQry = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
            clsDropDownList.FillDDL(ddl_SvcEngineer, sqlQry);
            ddl_SubCat.Items.Insert(0, new ListItem("---- Select ----", "0"));
            ddl_Item.Items.Insert(0, new ListItem("---- Select ----", "0"));
            ddl_SubCat.Items.Insert(0, new ListItem("---- Select ----", "0"));
           //Ratan Utility.SetDDLText(ddl_Status, Constants.openStatus);
            hlnk_view.Visible = false;
            int userId = myProfile.UserID;
            ViewState["UserID"] = userId;
            //lbnt_SendSMS.Visible = false;
           //Ratan this.BindSystem();
           //Ratan this.GetRequestDetails(userId);
            // request edit case

            if (myProfile.RoleID != Constants.roleAdmin)
            {
                ddl_SvcEngineer.Enabled = false;
                //txt_ReqName.Attributes.Add("readOnly", "true");
               // txt_ReqName.Enabled = false;
              //  chk_mobile.Enabled = false;

            }
            else
            {
                ddl_SvcEngineer.Enabled = true;
               // txt_ReqName.Enabled = true;
                //chk_mobile.Enabled = true;
                //txt_ReqName.Attributes.Add("readOnly", "false");
            }
            if (Request.QueryString["srid"] != null)
            {
                ViewState["srid"] = Request.QueryString["srid"].ToString();
                hlnk_view.Visible = true;
                this.GetRequestDetails(ViewState["srid"].ToString());
               //Ratan SetUserAuthentication();
            }
           //Ratan ddl_Mode.Focus();
        }
    }
    string callBackData;
    #region ICallbackEventHandler Member
    public string GetCallbackResult()
    {
        return callBackData;
    }
    public void RaiseCallbackEvent(string eventArgument)
    {
    }
    #endregion
    #region Methods Definition
    private void NewPageDetails()
    {
        //clsDropDownList.FillDDLAll(ddl_Mode, Constants.tblMode, "ModeID", "ModeName");
       //Ratan Utility.SetDDLText(ddl_Mode, "E-MAIL");
        //clsDropDownList.FillDDLAll(ddl_Status, Constants.tblStatus, "StatusID", "StatusName");
      //Ratan  Utility.SetDDLText(ddl_Status, Constants.openStatus);
      //Ratan  Utility.SetDDLValue(ddl_Priority, "3");
        this.GetRequestDetails(myProfile.UserID);
        ddl_SysDetails.Items.Clear();
        if (ViewState["UserID"] != null)
        {
            string UserID = myProfile.UserID.ToString();
            string qry = "SELECT (SH.SystemName  +'('+ ( CONVERT (VARCHAR, SA.SystemID)+ ')') )AS 'Name', SA.SystemID AS 'ID'  FROM SystemAllocation SA INNER JOIN SysCreateHeader SH ON SA.SystemID=SH.SystemID WHERE UserID=" + UserID + "";
            // string qry = "Select SystemID as ID, SystemID + '( '+ SystemName + ' )' as Name from SysCreateHeader where SystemStatus=1";
            clsDropDownList.FillDDL(ddl_SysDetails, qry);
        }
        txt_Location.Text = string.Empty;
        lbl_TicketNo.Text = "New Request";
        lbl_empcode.Text = string.Empty;
        lbl_svcdept.Text = string.Empty;
        lbl_svcdesig.Text = string.Empty;
    }
    //Ratan private void SetUserAuthentication()
    //{
    //    DataSet ds = new DataSet();
    //    ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnTicketing, Constants.MiNewRequest);
    //    if (ds != null && ds.Tables[0].Rows.Count > 0)
    //    {
    //        if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
    //            ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
    //        if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
    //            ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
    //        if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
    //        {
    //            lbtn_Submit.Visible = false;
    //        }
    //        else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
    //        {
    //            if (myProfile.RoleID == Constants.roleAdmin)
    //            {
    //                lbtn_Submit.Visible = true;
    //            }
    //            else if (myProfile.RoleID == Constants.roleEmployee)
    //            {
    //                if (ddl_Status.SelectedValue.ToString() == "Open")
    //                {
    //                    lbtn_Submit.Visible = true;
    //                }
    //                else
    //                {
    //                    lbtn_Submit.Visible = false;
    //                }
    //           }
    //            else if (myProfile.RoleID == Constants.roleSvcEngineer)
    //            {
    //                if (ddl_Status.SelectedValue.ToString() == "Open")
    //                {
    //                    lbtn_Submit.Visible = true;
    //                }
    //                else
    //                {
    //                    lbtn_Submit.Visible = false;
    //                }
    //            }
    //            else if (myProfile.RoleID == Constants.rolePurchase)
    //            {
    //                if (ddl_Status.SelectedValue.ToString() == "Open")
    //                {
    //                    lbtn_Submit.Visible = true;
    //                }
    //                else
    //                {
    //                    lbtn_Submit.Visible = false;
    //                }
    //            }
    //            else
    //            {
    //                Response.Write("This page is not allowed to view.");
    //                Response.End();
    //            }

    //        }
    //        else
    //        {
    //            Response.Write("This page is not allowed to view.");
    //            Response.End();
    //        }
    //    }
    //    else
    //    {
    //        Response.Write("This page is not allowed to view.");
    //        Response.End();
    //    }
    //}
    /// <summary>
    /// To get requester details
    /// </summary>
    /// <param name="empCode"></param>
    private void GetRequesterDetails(string empCode)
    {
        UserComponent objUC = new UserComponent();
        User objUsr = new User();
        objUsr = objUC.GetUserData(empCode);
        if (objUsr != null)
        {
            int UserID = objUsr.UserId;
            ViewState["UserID"] = UserID;
            txt_Desig.Text = objUsr.DesigName;
            txt_Dept.Text = objUsr.DeptName;
           // txt_Mobile.Text = objUsr.Mobile;
            txt_Phone.Text = objUsr.ContactNo;
            txt_Extn.Text = objUsr.Extn;
            txt_EmailId.Text = objUsr.EmailId;
            ViewState["SMS_Name"] = objUsr.FullName;
        }
        else
        {
            this.clearData();
        }
    }
    /// <summary>
    /// To get service request details
    /// </summary>
    /// <param name="srId"></param>
    private void GetRequestDetails(string srId)
    {
        DataSet ds = new DataSet();
        ds = SvcRequestDB.GetSvcReqData1(srId);
        if (ds.Tables[0] != null)
        {
            lbl_TicketNo.Text = ds.Tables[0].Rows[0]["SRID"].ToString();
            ViewState["SRID"] = ds.Tables[0].Rows[0]["SRID"].ToString();
           // Utility.SetDDLValue(ddl_Mode, ds.Tables[0].Rows[0]["RequestMode"].ToString());
           // Utility.SetDDLValue(ddl_Level, ds.Tables[0].Rows[0]["LevelID"].ToString());
           // Utility.SetDDLValue(ddl_Priority, ds.Tables[0].Rows[0]["PrID"].ToString());//ds.Tables[0].Rows[0]["ReqStatusID"].ToString()
          //  Utility.SetDDLValue(ddl_Status, ds.Tables[0].Rows[0]["ReqStatusID"].ToString());
            ViewState["stid"] = ds.Tables[0].Rows[0]["ReqStatusName"].ToString();
            //Utility.SetDDLText(ddl_Status, ds.Tables[0].Rows[0]["ReqStatusName"].ToString());
            Utility.SetDDLValue(ddl_Cat, ds.Tables[0].Rows[0]["CatID"].ToString());
            Utility.SetDDLValue(ddl_Template, ds.Tables[0].Rows[0]["TemplateID"].ToString());
            this.ddl_Cat_SelectedIndexChanged(new object(), new EventArgs());
            Utility.SetDDLValue(ddl_SubCat, ds.Tables[0].Rows[0]["SubCatID"].ToString());
            this.ddl_SubCat_SelectedIndexChanged(new object(), new EventArgs());
            Utility.SetDDLValue(ddl_Item, ds.Tables[0].Rows[0]["ItemID"].ToString());
          //  txt_ReqName.Text = ds.Tables[0].Rows[0]["RequesterName"].ToString();
           // hdn_Code.Value = ds.Tables[0].Rows[0]["EmpCode"].ToString();
            ViewState["SMS_Name"] = ds.Tables[0].Rows[0]["RequesterName"].ToString();
            string EmpCode = ds.Tables[0].Rows[0]["EmpCode"].ToString();
            this.GetRequesterDetails(EmpCode);
            this.BindSystem();
            Utility.SetDDLValue(ddl_SysDetails, ds.Tables[0].Rows[0]["SystemID"].ToString());
            this.ddl_SysDetails_SelectedIndexChanged(new object(), new EventArgs());
            //txt_Location.Text = ds.Tables[0].Rows[0]["LocName"].ToString();
            txt_Dept.Text = ds.Tables[0].Rows[0]["DeptName"].ToString();
            txt_Subject.Text = ds.Tables[0].Rows[0]["SRSubject"].ToString();
            txt_Desc.Text = ds.Tables[0].Rows[0]["SRDesc"].ToString();
            txt_Desig.Text = ds.Tables[0].Rows[0]["DesigName"].ToString();
            txt_Phone.Text = ds.Tables[0].Rows[0]["ContactNo"].ToString();
          //  txt_Mobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
            txt_EmailId.Text = ds.Tables[0].Rows[0]["EmailID"].ToString();
            txt_Extn.Text = ds.Tables[0].Rows[0]["Extn"].ToString();
            Utility.SetDDLValue(ddl_SvcEngineer, ds.Tables[0].Rows[0]["AssignedTo"].ToString());
            ddl_SvcEngineer_SelectedIndexChanged(new object(), new EventArgs());
            //ViewState["SVC_EmpCode"] = ds.Tables[0].Rows[0]["AssignedTo"].ToString();
            if (ds.Tables[1] != null)
            {
                gv_Attach.DataSource = ds.Tables[1];
                gv_Attach.DataBind();
                ViewState["SRAttach"] = ds.Tables[1];
            }
        }
    }
    private void GetRequestDetails(int userid)
    {
        DataSet ds = new DataSet();
        userid = myProfile.UserID;
        ds = SvcRequestDB.GetSvcReqData(userid);
        if (ds.Tables[0] != null)
        {
          //  txt_ReqName.Text = ds.Tables[0].Rows[0]["FullName"].ToString();
            txt_Dept.Text = ds.Tables[0].Rows[0]["DeptName"].ToString();
            txt_Desig.Text = ds.Tables[0].Rows[0]["DesigName"].ToString();
            txt_Phone.Text = ds.Tables[0].Rows[0]["ContactNo"].ToString();
           // txt_Mobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
            txt_EmailId.Text = ds.Tables[0].Rows[0]["EmailID"].ToString();
            txt_Extn.Text = ds.Tables[0].Rows[0]["Extn"].ToString();
           // hdn_Code.Value = ds.Tables[0].Rows[0]["EmpCode"].ToString();
            ViewState["SMS_Name"] = ds.Tables[0].Rows[0]["FullName"].ToString();
        }
    }
    /// <summary>
    ///  To get Template Data
    /// </summary>
    /// <param name="tempid"></param>
    private void GetTemplateDetails(string tempId)
    {
        if (ddl_Template.SelectedIndex > 0)
        {
            DataSet ds = new DataSet();
            ds = SvcRequestDB.GetReqTemplateData(tempId);
            //if (Request.QueryString["srid"] != null)
            //{
            if (ds.Tables[0].Rows.Count > 0)
            {
                //clsDropDownList.FillDDLAll(ddl_Cat, Constants.tblCategory, "CatID", "Category");
                Utility.SetDDLValue(ddl_Cat, ds.Tables[0].Rows[0]["CatID"].ToString());
                ddl_Cat_SelectedIndexChanged(new object(), new EventArgs());
                Utility.SetDDLValue(ddl_SubCat, ds.Tables[0].Rows[0]["SubCatID"].ToString());
                ddl_SubCat_SelectedIndexChanged(new object(), new EventArgs());
                Utility.SetDDLValue(ddl_Item, ds.Tables[0].Rows[0]["ItemCode"].ToString());
                txt_Subject.Text = ds.Tables[0].Rows[0]["TempSubject"].ToString();
                string htmlText = ds.Tables[0].Rows[0]["TempDesc"].ToString();
                string plainttext = Regex.Replace(htmlText, "<[^>]+?>", "");
                txt_Desc.Text = plainttext;
            }
            //}
        }
    }
    private void clearData()
    {
      //  hdn_Code.Value = string.Empty;
        txt_Desig.Text = string.Empty;
        txt_Dept.Text = string.Empty;
     //   txt_Mobile.Text = string.Empty;
        txt_Phone.Text = string.Empty;
        txt_Extn.Text = string.Empty;
        txt_EmailId.Text = string.Empty;
      //  txt_ReqName.Text = string.Empty;
       // chk_mobile.Checked = false;
        chk_email.Checked = false;
       // Utility.SetDDLValue(ddl_Mode, "0");
       // Utility.SetDDLValue(ddl_Level, "0");
      //  Utility.SetDDLValue(ddl_Priority, "0");
      //  Utility.SetDDLValue(ddl_Status, "0");
        Utility.SetDDLValue(ddl_Template, "0");
        Utility.SetDDLValue(ddl_Cat, "0");
        Utility.SetDDLValue(ddl_SubCat, "0");
        Utility.SetDDLValue(ddl_Item, "0");
        Utility.SetDDLValue(ddl_SvcEngineer, "0");
        txt_Subject.Text = string.Empty;
        txt_Desc.Text = string.Empty;
        hlnk_view.Visible = false;
        if (arrHif.Count != 0)
        {
            //arrHif.Count = 0;
            arrHif.Clear();
            //for (int i = 0; i < arrHif.Count; i++)
            //{
            //    arrHif.RemoveAt(i);
            //}
        }
        //gv_Attach.Visible = false;
        //lbtn_Submit.Enabled= false;
    }
    private void BindSystem()
    {
        if (ViewState["UserID"] != null)
        {
            string UserID = ViewState["UserID"].ToString();
            string qry = "SELECT (SH.SystemName  +'('+ ( CONVERT (VARCHAR, SA.SystemID)+ ')') )AS 'Name', SA.SystemID AS 'ID'  FROM SystemAllocation SA INNER JOIN SysCreateHeader SH ON SA.SystemID=SH.SystemID WHERE UserID=" + UserID + "";
            // string qry = "Select SystemID as ID, SystemID + '( '+ SystemName + ' )' as Name from SysCreateHeader where SystemStatus=1";
            clsDropDownList.FillDDL(ddl_SysDetails, qry);
            txt_Location.Text = string.Empty;
        }
    }
    private void CreateTable()
    {
        DataTable dtAttach = new DataTable();
        if (ViewState["SRAttach"] == null)
        {
            DataColumn dc = new DataColumn("AttachID", typeof(System.String));
            dtAttach.Columns.Add(dc);
            dc = new DataColumn("AttachName", typeof(System.String));
            dtAttach.Columns.Add(dc);
            dc = new DataColumn("FileName", typeof(System.String));
            dtAttach.Columns.Add(dc);
            dc = new DataColumn("Size", typeof(System.String));
            dtAttach.Columns.Add(dc);
            dc = new DataColumn("Status", typeof(System.String));
            dtAttach.Columns.Add(dc);
        }
        else
        {
            dtAttach = (DataTable)ViewState["SRAttach"];
        }
        //
        if (fu_Attach.HasFile)
        {
            string fileName = fu_Attach.FileName;
            string fileSize = (fu_Attach.PostedFile.ContentLength).ToString();
            arrHif.Add(fu_Attach);
            DataRow dr = dtAttach.NewRow();
            dr[0] = 0;
            dr[2] = fileName;
            dr[3] = fileSize;
            dr[4] = "I";
            dtAttach.Rows.Add(dr);
        }
        gv_Attach.DataSource = dtAttach;
        gv_Attach.DataBind();
        ViewState["SRAttach"] = dtAttach;
    }
    private void addupdateRequest(string reqId)
    {
        SvcRequest objReq = new SvcRequest();
        objReq.SRId = reqId;
        objReq.CatId = Convert.ToInt32(ddl_Cat.SelectedValue);
        objReq.SubCatId = Convert.ToInt32(ddl_SubCat.SelectedValue);
        objReq.ItemId = Convert.ToInt32(ddl_Item.SelectedValue);
        objReq.SRSubject = txt_Subject.Text.Trim();
        objReq.SRDesc = txt_Desc.Text.Trim();
     //   objReq.RequestMode = Convert.ToInt32(ddl_Mode.SelectedValue);
      //  objReq.LevelID = Convert.ToInt32(ddl_Level.SelectedValue);
      //  objReq.Priority = Convert.ToInt32(ddl_Priority.SelectedValue);
        objReq.SystemID = ddl_SysDetails.SelectedValue;
       // ViewState["EmpCode"] = hdn_Code.Value;
       // objReq.EmpCode = hdn_Code.Value;
      //  objReq.RequestStatus = Convert.ToInt32(ddl_Status.SelectedValue);
        objReq.AssignedTo = Convert.ToInt32(ddl_SvcEngineer.SelectedValue);
        objReq.TemplateId = ddl_Template.SelectedValue;
        objReq.TransBy = myProfile.UserID;
        Hashtable htReq = new Hashtable();
        SvcRequestComponent objReqComp = new SvcRequestComponent();
        htReq = objReqComp.AddUpdateRequest(objReq);
        if (chk_email.Checked)
        {
            Hashtable ht11 = MailTrackDetails();
            MailTrack objmailtrack = new MailTrack();
            objmailtrack.SRID = htReq["SRID"].ToString();
            objmailtrack.TransBy = myProfile.UserID;

            objmailtrack.Body = "<table width=100% border=0 cellspacing=3 cellpadding=0><tr><td><table width=100%  style='border:0px solid #ccc; font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' border=0 cellspacing=0 cellpadding=0>" +
                                "<tr><td><table width=100% border=0 cellspacing=0 cellpadding=0> <tr> <td><table width=100% border=0 cellspacing=0 cellpadding=3> <tr><td><table width=100% border=0 cellspacing=0 cellpadding=3 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;'><tr><td width=35% valign=top><strong>To</strong>" +
                               // "</td><td width=65% valign=top>" + txt_ReqName.Text + "</td></tr>" +
                                "<tr><td valign=top ><strong>Email</strong></td><td valign=top >" + txt_EmailId.Text + "</td></tr>" +
                                "<tr><td valign=top><strong>Date</strong></td><td valign=top >" + System.DateTime.Now + "</td></tr>" +
                                "<tr><td colspan=2 valign=top style='background: #6D7B8D; font-color:#FFFFFF;'><b>Reason for Outage</b></td></tr>" +
                                "<tr><td valign=top><strong>Trouble Ticket Number:</strong></td><td valign=top>" + objmailtrack.SRID + "</td></tr>" +
                                "<tr><td valign=top><strong>Service Type:</strong></td><td valign=top>" + ddl_Cat.SelectedItem.ToString() + "</td></tr>" +
                               // "<tr><td valign=top><strong>Emplore-ID:</strong></td><td valign=top>" + hdn_Code.Value + "</td></tr>" +
                                "<tr><td valign=top><strong>Reason for Outage:</strong></td><td valign=top>" + txt_Subject.Text + "</td></tr>" +
                               // "<tr><td valign=top><strong>Description:</strong></td><td valign=top>" + ddl_Level.SelectedItem.ToString() + "</td></tr>" +
                                "<tr><td valign=top><strong>Reported by:</strong></td><td valign=top>Helpdesk</td></tr>" +
                                "<tr><td valign=top><strong>Contact Number:</strong></td><td valign=top>Direct+91-120-4093924</td></tr>" +
                                "<tr><td valign=top><strong>Report written by:</strong></td><td valign=top>" + ddl_SvcEngineer.SelectedItem.ToString() + "</td></tr>" +
                                "<tr><td valign=top><strong>Contact No:</strong></td><td valign=top>" +Convert.ToString(ViewState["SVC_Mobile"]) + "</td></tr>" +
                                "<tr><td colspan=2 valign=top  style='background: #A0CFEC;'><strong>Help Desk</strong></td></tr>" +
                                "<tr><td colspan=2 valign=top style='background: #A0CFEC;'><strong>Email:helpdesk@ppapco.com</strong></td></tr>" +
                                "<tr><td colspan=2 valign=top style='background: #A0CFEC;'><strong>Direct+91-120-4093924</strong></td></tr></table></td></tr>" +
                                "<tr><td>" + txt_Desc.Text + "</td></tr></table></td></tr></table></td></tr></table></td></tr></table>";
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
        }

        if (htReq != null)
        {
            int result = Convert.ToInt32(htReq["Result"].ToString());
            if (result == 2)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('SLA NOT DEFINED !');", true);
                return;
            }
            else
            //if (result == 1)
            {
                int filesUploaded = 0;
                string baseLocation = Server.MapPath("~/Attachment/SRDocs/");
                lbl_TicketNo.Text = htReq["SRID"].ToString();
                // add request attachment data and attachment files if any
                ViewState["SRID"] = htReq["SRID"].ToString();
                if (ViewState["SRAttach"] != null)
                {
                    // add request attachment details
                    DataTable dtAttach = (DataTable)ViewState["SRAttach"];
                    DataRow[] drAttach = dtAttach.Select("Status='I'");
                    int r = 0;
                    int count = 0;
                    foreach (System.Web.UI.WebControls.FileUpload HIF in arrHif)//System.Web.UI.HtmlControls.HtmlInputFile
                    {
                        if (r < drAttach.Count())
                        {
                            if (Convert.ToChar(drAttach[r][4].ToString()) == 'I')
                            {
                                string fileExtn = System.IO.Path.GetExtension(HIF.FileName);
                                SRAttachment objSRAttach = new SRAttachment();
                                objSRAttach.SRID = ViewState["SRID"].ToString();
                                objSRAttach.AttachID = drAttach[r][0].ToString();//dtAttach.Rows[r][0].ToString();
                                objSRAttach.FileExtn = fileExtn;
                                objSRAttach.FileName = drAttach[r][2].ToString();//dtAttach.Rows[r][2].ToString();
                                objSRAttach.Size = drAttach[r][3].ToString();//dtAttach.Rows[r][3].ToString();
                                objSRAttach.Status = drAttach[r][4].ToString();//dtAttach.Rows[r][4].ToString();
                                //
                                htReq = new Hashtable();
                                htReq = objReqComp.AddUpdateAttach(objSRAttach);
                                result = Convert.ToInt32(htReq["Result"].ToString());
                                if (result == 1)
                                {
                                    // upload request attachment files
                                    string attachID = htReq["AttachID"].ToString();
                                    //try
                                    //{
                                    //    HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                    //    filesUploaded++;
                                    //}
                                    //catch (Exception err)
                                    //{
                                    //    lbl_Msg.ForeColor = Color.Red;
                                    //    lbl_Msg.Text = "Error saving file " + baseLocation + "<br>" + err.Message;
                                    //}

                                    try
                                    {
                                        if (System.IO.File.Exists(baseLocation + attachID))
                                        {
                                            System.IO.File.Delete(baseLocation + attachID);
                                            HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                            filesUploaded++;
                                        }
                                        else
                                        {
                                            HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                            filesUploaded++;
                                        }
                                        //status += fn + "<br>";
                                    }
                                    catch (Exception err)
                                    {
                                        lbl_Msg.Text = "Error saving file " + baseLocation + "<br>" + err.Message;
                                    }
                                }
                            }
                        }
                        r++;
                        count++;
                    }//end of for loop
                    // Delete request attachments
                    if (ViewState["SRDeleted"] != null)
                    {
                        int filesDeleted = 0;
                        DataTable dtDeleted = (DataTable)ViewState["SRDeleted"];
                        for (r = 0; r < dtDeleted.Rows.Count; r++)
                        {
                            string attachId = dtDeleted.Rows[r][0].ToString();
                            string attachName = dtDeleted.Rows[r][1].ToString();
                            // delete request attachment data
                            result = objReqComp.DeleteSRAttach(attachId);
                            if (result == 1)
                            {
                                // delete request attachment file
                                try
                                {
                                    if (System.IO.File.Exists(baseLocation + attachName))
                                    {
                                        System.IO.File.Delete(baseLocation + attachName);
                                        filesDeleted++;
                                    }
                                }
                                catch (Exception err)
                                {
                                    lbl_Msg.ForeColor = Color.Red;
                                    lbl_Msg.Text = "Error deleting file " + baseLocation + "<br>" + err.Message;
                                }
                            }
                        }
                    }
                    //
                    if (filesUploaded == arrHif.Count)
                    {
                        //lbl_Msg.Text = "These " + filesUploaded + " file(s) were uploaded:<br>" + status;
                    }
                    arrHif.Clear();

                }
                string roleid = Constants.roleAdmin;//myProfile.RoleID;
                DataSet ds = new DataSet();
                ds = SvcRequestDB.GetEmailIDAdmin(roleid);
                ViewState["desc"] = txt_Desc.Text.Trim();
                if (ds.Tables[0] != null)
                {
                    ArrayList arrayList = new ArrayList();
                    //foreach (DataRow dr in ds.Tables[0].Rows)
                    //{
                    //    arrayList.Add(dr["EmailID"]);
                    //}
                    if (txt_EmailId.Text != string.Empty)
                    {
                        arrayList.Add(txt_EmailId.Text);
                    }

                    string[] EmailTo = (string[])arrayList.ToArray(typeof(string));
                    
                    //Commented By: Kanak Ranjan; On date: 16 Dec 2011; Reason: To add EMAIL DLL reference in the project
                    //if (chk_email.Checked)
                    //{
                    //    SendMail(EmailTo,"Ticket No:" + ViewState["SRID"].ToString(), txt_Desc.Text, true, "", "", "", "");
                    //}

                    //SendMail(EmailTo, txt_Subject.Text + ';' + txt_ReqName.Text + ';' + "Ticket No:" + ViewState["SRID"].ToString(), txt_Desc.Text, false,"","");

                    //string demouser = "UTILSYSTEMS"; //"demouser";
                    //string DM = "UTIL";// "DM";
                    //string Pwd ="sec4d2178" ;//"1206797512";
                    //string mobile = "";
                    //string Msg =ViewState["SRID"].ToString()+ ":" + txt_Desc.Text.Trim();

                    //for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    //{
                    //    mobile = ds.Tables[0].Rows[i]["Mobile"].ToString();
                    //    SendSMS(demouser, DM, Pwd, mobile, Msg);
                    //}

                //    if (chk_mobile.Checked)
                    {
                        //DataSet ds_mobile= new DataSet();
                        //string selecteduids = string.Empty;
                        //if (hdn_Code.Value != null)
                        //{
                        //    selecteduids += ViewState["EmpCode"].ToString() + ",";
                        //}
                        //if (ViewState["SVC_EmpCode"] != null)
                        //{
                        //    selecteduids += ViewState["SVC_EmpCode"].ToString() + ",";
                        //}
                        //if (selecteduids != string.Empty)
                        //{
                        //    selecteduids = selecteduids.Remove(selecteduids.Length - 1, 1);
                        //}
                        //if (selecteduids != string.Empty)
                        //{
                        //    ds_mobile = SvcRequestDB.GetMobileList(selecteduids);
                        //}
                        ArrayList arr_mob = new ArrayList();
                        if (ViewState["SVC_Mobile"] != null)
                        {
                            arr_mob.Add(ViewState["SVC_Mobile"].ToString());

                        }
                      //  if (txt_Mobile.Text != string.Empty)
                        {
                        //    arr_mob.Add(txt_Mobile.Text);
                        }
                        string demouser = "50504150"; //"rajeev";//"demouser";
                        string DM = "PPAP";// "DM";//
                        string Pwd = "4db94214b9d2c"; //"DWZVAS";//"1206797512";
                        string mobile = "9873014093"; //"9958546904";//73014093
                        string Msg = "Requester Name:" + ViewState["SMS_Name"].ToString() + " ;" + "" + ViewState["SRID"].ToString() + " ;" + "" + ViewState["desc"].ToString();//"hello ";
                        int k = Msg.Length;
                        //for (int i = 0; i < ds_mobile.Tables[0].Rows.Count; i++)
                        //{
                        //    mobile = ds.Tables[0].Rows[i]["Mobile"].ToString();
                        //    SendSMS(demouser, DM, Pwd, mobile, Msg);
                        //}

                        for (int i = 0; i < arr_mob.Count; i++)
                        {
                            mobile = arr_mob[i].ToString();
                            SendSMS(demouser, DM, Pwd, mobile, Msg);
                        }
                    }
                }
                else
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Red;//popupWindow
                    lbl_Msg.Text = "There is no any email-id for sending mail";
                }
                //Response.Redirect(Request.Url.ToString());

                # region mail
                if (chk_email.Checked)//kanak
                {
                    DataSet ds1 = new DataSet();
                    //if (Request.QueryString["srid"] != null)
                    //{
                    //    ViewState["srid"] = Request.QueryString["srid"].ToString();
                    //    ds1 = Common.GETAttachment(ViewState["srid"].ToString());
                    //    string SRattach = ds1.Tables[0].Rows[0]["AttachName"].ToString();

                    //}
                    //ViewState["srid"] = Request.QueryString["srid"].ToString(); 
                    //ds1 = Common.GETAttachment(ViewState["srid"].ToString());
                    ds1 = Common.GETAttachment(ViewState["SRID"].ToString());
                    ArrayList arrayList_AA = new ArrayList();
                    string[] SRattach;
                    //string strPath = Server.MapPath("./")
                    SRattach = new string[ds1.Tables[0].Rows.Count];
                    for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                    {
                        SRattach[i] = baseLocation + ds1.Tables[0].Rows[0]["AttachName"].ToString();
                    }

                    DataSet ds_server = new DataSet();
                    ds = Common.GETSMTPSERVER();
                    string fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
                    string fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
                    string pwd = ds.Tables[0].Rows[0]["SMTPPassword"].ToString();
                    string SName = ds.Tables[0].Rows[0]["SMTPMailServer"].ToString();
                    string subject = "Ticket No:" + ViewState["SRID"].ToString();
                    string message = string.Empty;

                    #region Mail Concatenation

                    string body1 = string.Empty;
                    body1 = "<html><head><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /></head><body><table width=100% border=0 cellspacing=0 cellpadding=0><tr><td><table width=100% border=0 cellspacing=0 cellpadding=0>";
                    DataSet dsmailtrack = new DataSet();
                    int k = 0;
                    dsmailtrack = MailTrackDB.GetMailTrackDetails(ViewState["SRID"].ToString());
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
                    }
                    string[] emilCC = (string[])arrayList_CC.ToArray(typeof(string));

                    #endregion

                    string emailBcc = fromEmail;
                    if (ds.Tables[0] != null)
                    {
                        ArrayList arrayList = new ArrayList();
                        //foreach (DataRow dr in ds.Tables[0].Rows)
                        //{
                        //    arrayList.Add(dr["EmailID"]);
                        //}
                        if (txt_EmailId.Text != string.Empty)
                        {
                            arrayList.Add(txt_EmailId.Text);
                        }

                        string[] EmailTo = (string[])arrayList.ToArray(typeof(string));
                        string[] EmailCC, BCC;
                        EmailCC = new string[1];
                        BCC = new string[0];
                        EmailCC[0] = string.Empty;
                        //BCC[0] = string.Empty;
                        //string[] arrEmaillTo = { EmailTo[]};

                        string body = "<table width=100% border=0 cellspacing=3 cellpadding=0><tr><td><table width=100%  style='border:0px solid #ccc; font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' border=0 cellspacing=0 cellpadding=0>" +
                                    "<tr><td><table width=100% border=0 cellspacing=0 cellpadding=0> <tr> <td><table width=100% border=0 cellspacing=0 cellpadding=3> <tr><td><table width=100% border=0 cellspacing=0 cellpadding=3 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;'><tr><td width=35% valign=top><strong>To</strong>" +
                                  //  "</td><td width=65% valign=top>" + txt_ReqName.Text + "</td></tr>" +
                                    "<tr><td valign=top ><strong>Email</strong></td><td valign=top >" + txt_EmailId.Text + "</td></tr>" +
                                    "<tr><td valign=top><strong>Date</strong></td><td valign=top >" + System.DateTime.Now + "</td></tr>" +
                                    "<tr><td colspan=2 valign=top style='background: #6D7B8D; font-color:#FFFFFF;'><b>Reason for Outage</b></td></tr>" +
                                    "<tr><td valign=top><strong>Trouble Ticket Number:</strong></td><td valign=top>SRID Reoved</td></tr>" +
                                    "<tr><td valign=top><strong>Service Type:</strong></td><td valign=top>" + ddl_Cat.SelectedItem.ToString() + "</td></tr>" +
                                  //  "<tr><td valign=top><strong>Emplore-ID:</strong></td><td valign=top>" + hdn_Code.Value + "</td></tr>" +
                                    "<tr><td valign=top><strong>Reason for Outage:</strong></td><td valign=top>" + txt_Subject.Text + "</td></tr>" +
                                 //   "<tr><td valign=top><strong>Description:</strong></td><td valign=top>" + ddl_Level.SelectedItem.ToString() + "</td></tr>" +
                                    "<tr><td valign=top><strong>Reported by:</strong></td><td valign=top>Helpdesk</td></tr>" +
                                    "<tr><td valign=top><strong>Contact Number:</strong></td><td valign=top>Direct+91-120-4093924</td></tr>" +
                                    "<tr><td valign=top><strong>Report written by:</strong></td><td valign=top>" + ddl_SvcEngineer.SelectedItem.ToString() + "</td></tr>" +
                                    "<tr><td valign=top><strong>Contact No:</strong></td><td valign=top>" + Convert.ToString(ViewState["SVC_Mobile"]) + "</td></tr>" +
                                    "<tr><td colspan=2 valign=top  style='background: #A0CFEC;'><strong>Help Desk</strong></td></tr>" +
                                    "<tr><td colspan=2 valign=top style='background: #A0CFEC;'><strong>Email:helpdesk@ppapco.com</strong></td></tr>" +
                                    "<tr><td colspan=2 valign=top style='background: #A0CFEC;'><strong>Direct+91-120-4093924</strong></td></tr></table></td></tr>" +
                                    "<tr><td>" + txt_Desc.Text + "</td></tr></table></td></tr></table></td></tr></table></td></tr></table>";

                        //string[] strAttachment;
                        //int gvCount = gv_Attach.Rows.Count;
                        //strAttachment = new string[gv_Attach.Rows.Count];
                        //for (int i = 0; i < gv_Attach.Rows.Count - 1; i++)
                        //{
                        //    strAttachment[i] = baseLocation + gv_Attach.Rows[i].Cells[2].Text;
                        //}
                        bool ishtml = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_HTML"].ToString());
                        bool isauth = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_Auth"].ToString());
                        bool issslenable = Convert.ToBoolean(ConfigurationSettings.AppSettings["Is_SSLEnable"].ToString());

                        //SendMail(EmailTo,"Ticket No:" + ViewState["SRID"].ToString(), txt_Desc.Text, true, "", "", "", "");
                        objSendMail.Send_Mail(SName, fromEmail, pwd, fromName, EmailTo, emilCC, BCC, subject, SRattach, body1, ishtml, isauth,issslenable);
                        //objSendMail.Send_Mail("support@accent.in", "Accent Consulting", "ss@123456", EmailTo, EmailCC, "Test Mail", "smtp.mailhostbox.com", body, strAttachment, false);
                    }
                }
                #endregion

                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Service Request submitted successfully.Ticket No is:" + ViewState["SRID"].ToString() + "');", true);
                //Response.Write("<script>window.open('~/Admin/ServiceReq.aspx',"_parent");</script>") 
                //Response.Write("<script language='javascript'>window.open('~/Admin/ServiceReq.aspx','_parent');</script>");

                //Response.Redirect(Request.Url.ToString());

                //Response.Write).write("<script>");
                //Response.Redirect("<script>window.open('page.html','_parent')</script>");
                //response.write("</script>"); 

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "showPopup", "if (!confirm('Do you want to continue?')) return false;", true);
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "showPopup", "confirm('Do you want to continue?')", true);
                //lbl_Msg.Text = "Hello";
                //lbnt_SendSMS.Visible = true;
                //this.clearData();
                //CreateTable();
                if (result != 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Service Request not submitted!');", true);
                }
                this.clearData();
                ViewState["SRAttach"] = null;
                ViewState["SRDeleted"] = null;

                DataTable dtAttach1 = new DataTable();
                DataColumn dc = new DataColumn("AttachID", typeof(System.String));
                dtAttach1.Columns.Add(dc);
                dc = new DataColumn("AttachName", typeof(System.String));
                dtAttach1.Columns.Add(dc);
                dc = new DataColumn("FileName", typeof(System.String));
                dtAttach1.Columns.Add(dc);
                dc = new DataColumn("Size", typeof(System.String));
                dtAttach1.Columns.Add(dc);
                dc = new DataColumn("Status", typeof(System.String));
                dtAttach1.Columns.Add(dc);

                gv_Attach.DataSource = dtAttach1;
                gv_Attach.DataBind();
                ViewState["SRAttach"] = dtAttach1;
                ViewState["SRID"] = null;

                //arrHif.Clear();
                //CreateTable();
                NewPageDetails();
                //gv_Attach.DataSource = null;
                //gv_Attach.DataBind();
                //Response.Redirect("~/Admin/ServiceReq.aspx");
                //Server.Transfer("~/Admin/ServiceReq.aspx");
            }
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Service Request not submitted!');", true);
            //}
        }
    }

    public void SendSMS(string demouser, string DM, string Pwd, string mobile, string Msg)
    {
        //string demouser = "demouser";
        //string DM = "DM";
        //string Pwd = "1206797512";
        //string mobile = "8800575409";
        //string Msg = "Hello Mukesh";

        //if (Msg.Length > 159)
        //{
        //    Msg = Msg.Substring(0, 159);
        //}

        //try
        //{
        if (mobile != string.Empty)
        {
            int len = Msg.Length;
            HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create("http://login.bulksmsnoida.com/api/sms.php?uid=" + demouser + "&pin=" + Pwd + "&sender=" + DM + "&route=1&mobile=" + mobile + "&message=" + Msg);
            //HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create("http://bulksms.mysmsmantra.com:8080/WebSMS/SMSAPI.jsp?username=" + demouser + "&password=" + Pwd + "&sendername=" + DM + "&mobileno=" + mobile + "&message=" + Msg);
            myReq.Timeout = 3600 * 1000;
            myReq.ReadWriteTimeout = 3600 * 1000;

            WebResponse myresponce = myReq.GetResponse();
            //Response.Write("");
        }
        //}
        //catch (Exception ex)
        //{
        //    //Response.Write("");
        //}
    }

    public bool SendMail(string[] toEmails, string subjectText, string messageText, bool IsBodyHtml, string fromEmail, string fromName, string cc, string bcc)
    {

        bool bRetVal = false;
        try
        {
            DataSet ds = new DataSet();
            ds = Common.GETSMTPSERVER();
            fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();
            fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();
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
            dsmailtrack = MailTrackDB.GetMailTrackDetails(ViewState["SRID"].ToString());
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
                               "<td align=center><span style="+ "\""+ "font-family: 'Times New Roman', Times, serif; font-size: medium; font-weight: bold; color: blue;"+ "\""+">----------------------------------------------------- Previous Mail (" + dsmailtrack.Tables[0].Rows[i]["CreatedOn"] + ")----------------------------------------------------------</span></td></tr><tr>" +
                               "<td style='background: #fff;'><table width=100% border=0 style='font-family:Verdana, Geneva, sans-serif; font-size:9pt; color:#000;' cellspacing=3 cellpadding=3>" +
                               "<tr><td width=25%><strong>From:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromName"] + "</td><td width=25%><strong>FromEmailID:</strong></td>" +
                               "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["FromEmail"] + "</td></tr><tr><td width=25%><strong>ToEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["ToEmail"] + "</td>" +
                               "<td width=25%><strong>CcEmail:</strong></td><td width=25%>" + dsmailtrack.Tables[0].Rows[i]["CcEmail"] + "</td></tr><tr><td width=25%><strong>BccEmail:</strong></td>" +
                               "<td width=25%>" + dsmailtrack.Tables[0].Rows[i]["BccEmail"] + "</td><td width=25%>&nbsp;</td><td width=25%>&nbsp;</td></tr></table></td>" +
                               dsmailtrack.Tables[0].Rows[i]["Body"]+
                               "</tr><tr><td></td></tr></table></td></tr>";
                    }
                    k++;
                }
            }
            body1 = body1 + "</table></td></tr></table></body></html>";    
            message.Body = body1;
            string emailBcc = fromEmail;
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
                string[] emilCC = (string[])arrayList1.ToArray(typeof(string));
                emailBcc = fromEmail;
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
    //public bool SendMail(string[] toEmails, string subjectText, string messageText, bool IsBodyHtml, string fromEmail, string fromName)
    //{
    //    bool bRetVal = false;
    //    try
    //    {
    //        MailMessage message = new MailMessage();
    //        MailAddress sender = new MailAddress(fromEmail, fromName);
    //        message.From = sender;
    //        for (int r = 0; r < toEmails.Length; r++)
    //        {
    //            message.To.Add(toEmails[r]);
    //        }
    //        message.Subject = subjectText;
    //        message.Body = messageText;
    //        message.IsBodyHtml = IsBodyHtml;
    //        //if (emailBcc != "" && ENABLE_BCC_EMAIL == "YES")
    //        //{
    //        //    MailAddress BCCAddress = new MailAddress(emailBcc);
    //        //    message.Bcc.Add(BCCAddress);
    //        //}
    //        SmtpClient emailClient = new SmtpClient(ConfigurationManager.AppSettings["SMTPMailServer"].ToString());
    //        emailClient.UseDefaultCredentials = true;
    //        emailClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
    //        emailClient.Send(message);
    //        bRetVal = true;
    //    }
    //    catch (Exception ex)
    //    {
    //        bRetVal = false;
    //        //lbl_Msg.Text = ex.Message;
    //    }
    //    return bRetVal;
    //}

    //public bool SendMail(string[] toEmails, string subjectText, string messageText, bool IsBodyHtml, string fromEmail, string fromName)
    //{
    //    bool bRetVal = false;
    //    try
    //    {
    //        NetworkCredential basicAuthenticationInfo = new System.Net.NetworkCredential("abhinav", "galav12345");
    //        MailMessage message = new MailMessage();
    //        MailAddress sender = new MailAddress(fromEmail, fromName);
    //        message.From = sender;
    //        for (int r = 0; r < toEmails.Length; r++)
    //        {
    //            message.To.Add(toEmails[r]);
    //        }
    //        message.Subject = subjectText;
    //        message.Body = messageText;
    //        message.IsBodyHtml = IsBodyHtml;
    //        //if (emailBcc != "" && ENABLE_BCC_EMAIL == "YES")
    //        //{
    //        //    MailAddress BCCAddress = new MailAddress(emailBcc);
    //        //    message.Bcc.Add(BCCAddress);
    //        //}
    //        DataSet ds = new DataSet();
    //        ds = Common.GETSMTPSERVER();
    //        SmtpClient emailClient = new SmtpClient("163.125.100.11");
    //        emailClient.EnableSsl = false;
    //        emailClient.UseDefaultCredentials = false;
    //        emailClient.Credentials = basicAuthenticationInfo;
    //        //emailClient.Credentials = CredentialCache.DefaultNetworkCredentials;
    //        //SmtpClient emailClient = new SmtpClient("MailServer");//new SmtpClient(ds.Tables[0].Rows[0]["SMTPMailServer"].ToString());
    //        //emailClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
    //        emailClient.Send(message);
    //        bRetVal = true;
    //    }
    //    catch (Exception ex)
    //    {
    //        bRetVal = false;
    //        //lbl_Msg.Text = ex.Message;
    //    }
    //    return bRetVal;
    //}
    #endregion
    protected void lbtn_Submit_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
     //   if (String.IsNullOrEmpty(txt_ReqName.Text))
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg1.Text = "Requester name is not selected.";
            return;
        }
        lbl_Msg.Text = string.Empty;
        string reqId = "0";
        if (ViewState["SRID"] != null)
        {
            reqId = ViewState["SRID"].ToString();
        }
        // Submit ticket
        this.addupdateRequest(reqId);
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["srid"] != null)
            Response.Redirect("~/Admin/ViewSvcReq.aspx");
        else
            Response.Redirect("~/Admin/Home.aspx");
    }
    protected void ddl_Cat_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_SubCat.Items.Clear();
        ddl_Item.Items.Clear();
        if (ddl_Cat.SelectedIndex > 0)
        {
            string sqlQry = "SELECT SubCatID AS 'ID',SubCatName AS 'Name' FROM SubCategoryMaster WHERE CatID=" + ddl_Cat.SelectedValue + ";";
            clsDropDownList.FillDDL(ddl_SubCat, sqlQry);
        }
        else
        {
            ddl_SubCat.Items.Insert(0, new ListItem("---- Select ----", "0"));

        }
        Utility.SetDDLValue(ddl_SubCat, "0");
        ddl_Item.Items.Insert(0, new ListItem("---- Select ----", "0"));
    }
    protected void ddl_SubCat_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Item.Items.Clear();
        if (ddl_SubCat.SelectedIndex > 0)
        {
            string sqlQry = "SELECT ReqItmID AS 'ID',ReqItem AS 'Name' FROM ReqItemMaster WHERE SubCatID=" + ddl_SubCat.SelectedValue + ";";
            clsDropDownList.FillDDL(ddl_Item, sqlQry);
        }
        else
        {
            ddl_Item.Items.Insert(0, new ListItem("---- Select ----", "0"));
        }
        Utility.SetDDLValue(ddl_Item, "0");
    }
    protected void ddl_SvcEngineer_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_SvcEngineer.SelectedIndex > 0)
        {
          //Ratan  clsDropDownList.FillDDLAll(ddl_Status, Constants.tblStatus, "StatusID", "StatusName");
            
            if (Request.QueryString["srid"] != null)
            {
             //Ratan    Utility.SetDDLText(ddl_Status,ViewState["stid"].ToString());
            }
            else
            {
             //Ratan   Utility.SetDDLText(ddl_Status, Constants.assignedStatus);
            }
            DataSet ds = SvcRequestDB.GetSvcEngInfo(Convert.ToInt32(ddl_SvcEngineer.SelectedValue));
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_empcode.Text = ds.Tables[0].Rows[0]["EmpCode"].ToString();
                ViewState["SVC_Mobile"] = ds.Tables[0].Rows[0]["Mobile"].ToString();
                lbl_svcdept.Text = ds.Tables[0].Rows[0]["DeptName"].ToString();
                lbl_svcdesig.Text = ds.Tables[0].Rows[0]["DesigName"].ToString();
                if (ds.Tables[1].Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('Today this engineer is on Leave');", true);
                }
            }
        }
        else
        {
           //Ratan Utility.SetDDLText(ddl_Status, Constants.openStatus);
            lbl_empcode.Text = string.Empty;
            lbl_svcdept.Text = string.Empty;
            lbl_svcdesig.Text = string.Empty;
            ViewState["SVC_Mobile"] = null;

        }
    }
    protected void txt_ReqName_TextChanged(object sender, EventArgs e)
    {
       // try
       // {
           // lbl_Msg1.Text = string.Empty;
          //  hlnk_view.Visible = false;
          //  if (txt_ReqName.Text.Trim() != string.Empty)
          //  {
                // EmpName|EmpCode|UserID
              //  string[] arrEmp = txt_ReqName.Text.Trim().Split('|');
              //  if (arrEmp.Length == 2)
               // {
                  //  this.GetRequesterDetails(arrEmp[1].Trim());
                   // hdn_Code.Value = arrEmp[1].Trim();
                   // txt_ReqName.Text = arrEmp[0].Trim();
                   // if (ViewState["UserID"] != null)
                  //  {
                     //   this.BindSystem();
                   // }
               // }
             //   else
             //   {
                    //this.clearData();
                  //  hdn_Code.Value = string.Empty;
                  //  txt_Desig.Text = string.Empty;
                  //  txt_Dept.Text = string.Empty;
                  //  txt_Mobile.Text = string.Empty;
                   // txt_Phone.Text = string.Empty;
                  //  txt_Extn.Text = string.Empty;
                  //  txt_EmailId.Text = string.Empty;
                   // txt_ReqName.Text = string.Empty;




                    //ddl_SysDetails.Items.Insert(0, new ListItem("---- Select ----", "0"));
                   // hlnk_view.Visible = false;
          //      }
      //      }
           // else
          //  {
                //this.clearData();
                // ddl_SysDetails.Items.Insert(0, new ListItem("---- Select ----", "0"));

               // hdn_Code.Value = string.Empty;
               // txt_Desig.Text = string.Empty;
                //txt_Dept.Text = string.Empty;
               // txt_Mobile.Text = string.Empty;
               // txt_Phone.Text = string.Empty;
             //   txt_Extn.Text = string.Empty;
             //   txt_EmailId.Text = string.Empty;
               // txt_ReqName.Text = string.Empty;
            //    hlnk_view.Visible = false;

        //    }
      //  }
       // catch (Exception ex)
       // {
          //  Response.Write(ex.Message);
        //    Response.End();
       // }
    }
    protected void lbtn_Attach_Click(object sender, EventArgs e)
    {
        if (fu_Attach.HasFile)
        {
            if (fu_Attach.PostedFile.ContentLength == 0)
            {
                lbl_Msg.ForeColor = Color.Red;
                lbl_Msg.Text = "Cannot upload zero length file";
                return;
            }
            string fileExtn = System.IO.Path.GetExtension(fu_Attach.FileName);
            //if (fileExtn.ToLower().Equals(".doc") || fileExtn.ToLower().Equals(".docx"))
            //{
            try
            {
                CreateTable();
                //fu_Attach.SaveAs("C:\\Uploads\\" + fu_Attach.FileName);
                //lbl_Msg.Text = "File name: " + fu_Attach.PostedFile.FileName + "<br>" +
                //    fu_Attach.PostedFile.ContentLength + " kb<br>" + "Content type: " + fu_Attach.PostedFile.ContentType;
            }
            catch (Exception ex)
            {
                lbl_Msg.ForeColor = Color.Red;
                lbl_Msg.Text = "ERROR: " + ex.Message;
            }
        }
        //else
        //{
        //    lbl_Msg.ForeColor = Color.Red;
        //    lbl_Msg.Text = "Only .doc files allowed!";
        //}
        //}
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "You have not specified a file.";
        }
    }
    protected void gv_Attach_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            //e.Row.Cells[0].Visible = false;
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[5].Visible = false;
            if (Request.QueryString["srid"] != null)
            {
                e.Row.Cells[7].Visible = true;
            }
            else
            {
                e.Row.Cells[7].Visible = false;
            }
        }
    }
    protected void gv_Attach_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_Attach_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["SRAttach"] != null)
        {
            DataTable dtAttach = new DataTable();
            dtAttach = (DataTable)ViewState["SRAttach"];
            if (dtAttach.Rows[e.RowIndex][4].ToString() == "U")
            {
                // Store deleted attachment in datatable
                DataTable dtDeleted = new DataTable();
                if (ViewState["SRDeleted"] == null)
                {
                    dtDeleted = dtAttach.Clone();
                }
                else
                {
                    dtDeleted = (DataTable)ViewState["SRDeleted"];
                }
                DataRow dr = dtAttach.Rows[e.RowIndex];
                DataRow dx = dtDeleted.NewRow();
                dx[0] = dr[0];
                dx[1] = dr[1];
                dx[2] = dr[2];
                dx[3] = dr[3];
                dx[4] = 'D';
                dtDeleted.Rows.Add(dx);
                ViewState["SRDeleted"] = dtDeleted;
            }
            // Remove row from attachments
            dtAttach.Rows.RemoveAt(e.RowIndex);
            // Bind attachment gridview
            gv_Attach.DataSource = dtAttach;
            gv_Attach.DataBind();
            ViewState["SRAttach"] = dtAttach;
            //CreateTable();
            int k = arrHif.Count;
        }

    }
    protected void ddl_Template_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Template.SelectedIndex > 0)
        {
            this.GetTemplateDetails(ddl_Template.SelectedValue.ToString());
        }
        else
        {
            Utility.SetDDLValue(ddl_Cat, "0");
            ddl_Cat_SelectedIndexChanged(new object(), new EventArgs());
            txt_Subject.Text = string.Empty;
            txt_Desc.Text = string.Empty;
        }
    }
    protected void ddl_SysDetails_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_SysDetails.SelectedIndex > 0)
        {
            DataSet ds = SvcRequestDB.GetSystemInfo(ddl_SysDetails.SelectedValue.ToString());
            if (ds.Tables[0].Rows.Count == 1)
            {
                string sysid = ds.Tables[0].Rows[0]["SystemID"].ToString();
                int locid = Convert.ToInt32(ds.Tables[0].Rows[0]["LocID"].ToString());
                int stid = Convert.ToInt32(ds.Tables[0].Rows[0]["StoreID"].ToString());
                txt_Location.Text = ds.Tables[0].Rows[0]["LocName"].ToString();
                hlnk_view.Visible = true;
                hlnk_view.NavigateUrl = "#";
                hlnk_view.Attributes.Add("OnClick", "javascript:window.open('SysDetail.aspx?sid=" + sysid + "&lc=" + locid + "&st=" + stid + "','mywindow','menubar=no,resizable=yes,width=800,height=450,scrollbars=yes,titlebar=no,toolbar=no');");
            }
            else
            {
                hlnk_view.Visible = false;
            }
        }
        else
        {
            txt_Location.Text = String.Empty;
            hlnk_view.Visible = false;
        }

    }
    protected void gv_Attach_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/SRDocs/");
        if (System.IO.Directory.Exists(path))
        {
            try
            {
                string attachPath = path + gv_Attach.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
                string filePath = path + gv_Attach.SelectedRow.Cells[1].Text;
                if (File.Exists(attachPath))
                {
                    //System.IO.Stream stream = null;
                    //try
                    //{
                    //    // Open the file into a stream. 
                    //    stream = new FileStream(attachPath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
                    //    // Total bytes to read: 
                    //    long bytesToRead = stream.Length;
                    //    Response.ContentType = "application/octet-stream";
                    //    Response.AddHeader("Content-Disposition", "attachment; filename=" + attachPath);
                    //    // Read the bytes from the stream in small portions. 
                    //    while (bytesToRead > 0)
                    //    {
                    //        // Make sure the client is still connected. 
                    //        if (Response.IsClientConnected)
                    //        {
                    //            // Read the data into the buffer and write into the 
                    //            // output stream. 
                    //            byte[] buffer = new Byte[10000];
                    //            int length = stream.Read(buffer, 0, 10000);
                    //            Response.OutputStream.Write(buffer, 0, length);
                    //            Response.Flush();
                    //            // We have already read some bytes.. need to read 
                    //            // only the remaining. 
                    //            bytesToRead = bytesToRead - length;
                    //        }
                    //        else
                    //        {
                    //            // Get out of the loop, if user is not connected anymore.. 
                    //            bytesToRead = -1;
                    //        }
                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    Response.Write(ex.Message);
                    //    // An error occurred.. 
                    //}
                    //finally
                    //{
                    //    if (stream != null)
                    //    {
                    //        stream.Close();
                    //    }
                    //}
                    // File.Open(attachPath, FileMode.Open);
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("content-disposition", "attachment; filename=" + attachPath);
                    FileStream sourceFile = null;
                    //Response.AppendHeader("content-disposition", "attachment; filename=" + attachPath);
                    sourceFile = new FileStream(attachPath, FileMode.Open);
                    //long FileSize = sourceFile.Length;
                    //byte[] getContent = new byte[(int)FileSize];
                    byte[] getContent = new byte[sourceFile.Length];
                    sourceFile.Read(getContent, 0, Convert.ToInt32(sourceFile.Length));
                    sourceFile.Close();
                    Response.BinaryWrite(getContent);
                    //try
                    //{
                    Response.End();
                    //}
                    //finally
                    //{
                    //}

                    //Response.Write(getContent);
                }
                else
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Red;
                    lbl_Msg.Text = "There is no file for download";
                }
            }
            catch (Exception ex)
            {
                //Response.Write(ex.Message);
                Response.Write(string.Empty);
                Response.End();
            }
        }
    }
    static string ConvertStringArrayToString(string[] array)
    {
        //
        // Concatenate all the elements into a StringBuilder.
        //
        StringBuilder builder = new StringBuilder();
        foreach (string value in array)
        {
            builder.Append(value);
            builder.Append('.');
        }
        return builder.ToString();
    }
    private Hashtable MailTrackDetails()
    {
        string roleid = Constants.roleAdmin;
        Hashtable ht = new Hashtable();
        string toEmails=string.Empty;
        string fromEmail = string.Empty;
        string fromName = string.Empty;
        DataSet ds = new DataSet();
        ds = Common.GETSMTPSERVER();
        fromName = ds.Tables[0].Rows[0]["SmtpUserName"].ToString();      
        fromEmail = ds.Tables[0].Rows[0]["ErrorEmailFrom"].ToString();       
         ht["fromName"]=fromName;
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
                    if (txt_EmailId.Text != string.Empty)
                    {
                        EmailTo = txt_EmailId.Text.Trim() + ",";
                    }
                    //{
                    for (int j = 0; j < ds2.Tables[0].Rows.Count; j++)
                    {
                        EmailTo = EmailTo + ds2.Tables[0].Rows[j]["EmailID"] + ",";
                    }
                    EmailTo= EmailTo.Remove(EmailTo.Length - 1, 1);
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
                    emilCC = emilCC + emilCC[i]+",";                    
                }                
               
            }
            ht["emailCC"] = emilCC;
        }
        return ht;

    }
}