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
using System.IO;
using System.Drawing;


public partial class Admin_NewAMC : System.Web.UI.Page
{
    MyProfile myProfile;
    int Amcid = 0;   
    int m_solId = 0;
    int tmp = 0;
    static public ArrayList arrHif = new ArrayList();
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager.GetCurrent(this).RegisterPostBackControl(lbtn_attch);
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
        if (Request.QueryString["AMCID"] != null)
        {
            Amcid =Convert.ToInt32(Request.QueryString["AMCID"].ToString());
            ViewState["AMCID"] = Amcid;
        }
        if (!Page.IsPostBack)
        {
            //this.Fill_DDLs();
            //tmp = arrHif.Count;
            if (arrHif.Count != 0)
            {
                //arrHif.Count = 0;
                arrHif.Clear();
                //for (int i = 0; i < arrHif.Count; i++)
                //{
                //    arrHif.RemoveAt(i);
                //}
            }
            string sqlQry = "SELECT AMCID AS 'Id',AMC_Code AS 'Name' FROM AMC_Group ORDER BY AMC_Code;";
            clsDropDownList.FillDDLList(ddl_AMCGroup, sqlQry);
            ddl_AMCGroup.Items.Insert(0, new ListItem("-- Select AMC --", "0"));
            lblFromdate.Visible = false;
            lblTodate.Visible = false;
            lbl_FDate.Visible = false;
            lbl_Todate.Visible = false;
            //this.bindGrid("0");
            //New AMC
            if (Amcid ==0)
            {
                this.bindGrid("0","0");
                //lbl_PoID.Text = ViewState["POID"].ToString();
            }
            else
            {
                // Edit AMC
                this.GetAMCDetails(Amcid,"0","0");
                //ViewState["PONO"] = m_PoNo;
                //if (ddl_status.SelectedValue == "Close")
                //{
                //    pnlmain.Enabled = false;
                //}
            }
           // SetUserAuthentication();
            //this.txt_Title.Focus();
        }
    }
    protected void lbtn_attch_Click(object sender, EventArgs e)
    {
        if (fu_AMC.HasFile)
        {
            if (fu_AMC.PostedFile.ContentLength == 0)
            {
                lbl_Msg.Text = "Cannot upload zero length file";
                return;
            }
            string fileExtn = System.IO.Path.GetExtension(fu_AMC.FileName);
            //if (fileExtn.ToLower().Equals(".doc") || fileExtn.ToLower().Equals(".docx"))
            //{
                try
                {
                    CreateTable();
                }
                catch (Exception ex)
                {
                    lbl_Msg.Text = "ERROR: " + ex.Message;
                }
            //}
            //else
            //{
            //    lbl_Msg.Text = "Only .doc/.docx files allowed!";
            //}
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "You have not specified a file.";
        }
    }
    private void CreateTable()
    {
        DataTable dtAttach = new DataTable();
        if (ViewState["KBAttach"] == null)
        {
            DataColumn dc = new DataColumn("AttachID", typeof(System.Int32));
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
            dtAttach = (DataTable)ViewState["KBAttach"];
        }
        //
        if (fu_AMC.HasFile)
        {

            string fileName =fu_AMC.FileName;
            string fileSize = (fu_AMC.PostedFile.ContentLength).ToString();
            arrHif.Add(fu_AMC);
            DataRow dr = dtAttach.NewRow();
            dr[0] = 0;
            //if (ViewState["KBAttach"] == null)
            //{
                dr[2] = fileName;
                dr[3] = fileSize;
                dr[4] = "I";
            //}
            //else
            //{
            //    dr[3] = fileName;
            //    dr[4] = fileSize;
            //    dr[5] = "I";
            //}
            dtAttach.Rows.Add(dr);           
         }
        gv_Attach.DataSource = dtAttach;
        gv_Attach.DataBind();
        ViewState["KBAttach"] = dtAttach;
    }
    protected void gv_Attach_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            if (Amcid == 0)
            {
                e.Row.Cells[6].Visible = false;
            }
            else
            {
                e.Row.Cells[6].Visible = true;
            }
            //e.Row.Cells[5].Visible = false;
            //e.Row.Cells[6].Visible = false;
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
        if (ViewState["KBAttach"] != null)
        {
            DataTable dtAttach = new DataTable();
            dtAttach = (DataTable)ViewState["KBAttach"];
            if (dtAttach.Rows[e.RowIndex][4].ToString() == "U")
            {
                // Store deleted attachment in datatable
                DataTable dtDeleted = new DataTable();
                if (ViewState["KBDeleted"] == null)
                {
                    dtDeleted = dtAttach.Clone();
                    //dtDeleted.Rows.RemoveAt(0);
                }
                else
                {
                    dtDeleted = (DataTable)ViewState["KBDeleted"];
                }
                DataRow dr = dtAttach.Rows[e.RowIndex];
                //dtDeleted.Rows[0] = dtAttach.Rows[e.RowIndex];
                //dr[4] = "D";
                DataRow dx = dtDeleted.NewRow();
                dx[0] = dr[0];
                dx[1] = dr[1];
                dx[2] = dr[2];
                dx[3] = dr[3];
                dx[4] = 'D';
                dtDeleted.Rows.Add(dx);
                ViewState["KBDeleted"] = dtDeleted;
            }
            // Remove row from attachments
            dtAttach.Rows.RemoveAt(e.RowIndex);
           
            // Bind attachment gridview
            gv_Attach.DataSource = dtAttach;
            gv_Attach.DataBind();
            ViewState["KBAttach"] = dtAttach;
            //CreateTable();
            int k = arrHif.Count;
        }
    }
    protected void ddl_AMCGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddl_AMCGroup.SelectedIndex>0)
        {
            lblFromdate.Visible = true;
            lblTodate.Visible = true;
            lbl_FDate.Visible = true;
            lbl_Todate.Visible = true;
        int amcid=Convert.ToInt32(ddl_AMCGroup.SelectedValue);
        DataSet ds = new DataSet();
        ds = AMCDB.GetAMCDDLData(amcid);
        lblFromdate.Text = ds.Tables[0].Rows[0]["AMC_From"].ToString();
        lblTodate.Text = ds.Tables[0].Rows[0]["AMC_To"].ToString();
        }
        else
        {
            lblFromdate.Visible = false;
            lblTodate.Visible = false;
            lbl_FDate.Visible = false;
            lbl_Todate.Visible = false;
        }
        //bindGrid("0","0");
    
    }
    private void bindGrid(string sysid, string srno)
    {
        DataSet ds = new DataSet();
        ds = AMCDB.GetAMCGridData(sysid,srno);
        if (ddl_AMCGroup.SelectedIndex > 0)
        {
            int amid = Convert.ToInt32(ddl_AMCGroup.SelectedValue);
            //DataSet ds = new DataSet();
            //ds = AMCDB.GetAMCGridData(amcid);
            gv_AMC.DataSource = ds.Tables[0];
            gv_AMC.DataBind();
        }
        else
        {
            DataSet ds1 = new DataSet();
            ds1 = AMCDB.GetAMCGridData(sysid, srno);
            gv_AMC.DataSource = ds1.Tables[0];
            gv_AMC.DataBind();

        }

       
    }
    protected void gv_AMC_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {            
            if (ViewState["AMCID"] == null)
            {
                if (e.Row.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&").ToString().Trim() == string.Empty)
                {
                    e.Row.Visible = true;
                }
                else
                {
                    e.Row.Visible = false;
                }
                //if (e.Row.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&").ToString().Trim() != string.Empty)
                //{
                //    e.Row.Visible = false;
                //}
                //else
                //{
                //    e.Row.Visible = true;
                //}
            }
            else
            {
                CheckBox chk1 = (CheckBox)e.Row.Cells[5].FindControl("chk_Amc");
                if (e.Row.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&").ToString().Trim() == (ViewState["AMCID"].ToString()))
                {
                    e.Row.Visible = true;
                    chk1.Checked = true;
                    chk1.Enabled = false;
                }
                else
                {
                    if (e.Row.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&").ToString().Trim() == string.Empty)
                    {
                        e.Row.Visible = true;
                        chk1.Checked = false;
                        chk1.Enabled = true;
                    }
                    else
                    {
                        e.Row.Visible = false;
                    }                   
                }
            }


            //CheckBox chk1 = (CheckBox)e.Row.Cells[5].FindControl("chk_Amc");
            //if (ViewState["AMCID"]== null)
            //{
            //    if (e.Row.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&").ToString().Trim()!= string.Empty)
            //    {
            //        chk1.Enabled = false;
            //    }
            //    else
            //    {
            //        chk1.Enabled = true;
            //    }
            //}
            //else  
            //{
            //    if( e.Row.Cells[6].Text.Trim()!=string.Empty)
            //    {
            //        if (e.Row.Cells[6].Text.ToString() == (ViewState["AMCID"].ToString()))
            //        {
            //            chk1.Enabled = true;
            //            chk1.Checked = true;
            //        }
            //        else
            //        {
            //            chk1.Enabled = false;
            //            chk1.Checked = false;
            //        }
            //    }
            //    else
            //    {
            //        chk1.Enabled=true;
            //    }              
                
            //}
                
            
            
        }
        if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            ////TextBox qty = e.Row.FindControl("txt_Quantity") as TextBox;
            //TextBox total = e.Row.FindControl("txt_amount") as TextBox;
            //TextBox amount = e.Row.FindControl("txt_Amount") as TextBox;
            //qty.Attributes.Add("Onkeyup", "calculateAmt('" + total.ClientID + "'  , '" + amount.ClientID + "')");
            //price.Attributes.Add("Onkeyup", "calculateAmt('" + qty.ClientID + "' ,'" + price.ClientID + "'  , '" + amount.ClientID + "')");

        }

        
    }
    protected void gv_AMC_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[6].Visible = false;
                   
            
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[6].Visible = false;
        }
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    if (ViewState["AMCID"] == null)
        //    {
        //        if (e.Row.Cells[6].Text.Trim() == string.Empty)
        //        {
        //            e.Row.Visible = true;
        //        }
        //        else
        //        {
        //            e.Row.Visible = false;
        //        }
        //        //if (e.Row.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&").ToString().Trim() != string.Empty)
        //        //{
        //        //    e.Row.Visible = false;
        //        //}
        //        //else
        //        //{
        //        //    e.Row.Visible = true;
        //        //}
        //    }   
        //}
    }  
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/ViewAMC.aspx");
    }
    protected void lbtn_Submit_Click(object sender, EventArgs e)
    {        
            Page.Validate();
            if (!Page.IsValid)
            {
                return;
            }
            int isValid = 0;
            int isCount = 0;
            bool isCheck = true;
            Hashtable ht = new Hashtable();
            for (int r = 0; r <gv_AMC.Rows.Count; r++)
            {
                try
                {
                  
                    int aid = 0;
                    int amcid = 0;
                    string systemid = string.Empty;
                    bool isamc = false;
                    decimal amcamount =0;

                    amcid = Convert.ToInt32(ddl_AMCGroup.SelectedValue);
                    systemid = gv_AMC.Rows[r].Cells[0].Text.ToString();
                    
                    
                    CheckBox chkamc = (CheckBox)gv_AMC.Rows[r].Cells[5].FindControl("chk_Amc");
                    if (chkamc.Checked)
                    {
                        isamc = true;
                        isValid++;
                    }
                    else
                    {
                        isamc = false;
                    }
                    TextBox txtamount = (TextBox)gv_AMC.Rows[r].Cells[4].FindControl("txt_amount");
                    if (txtamount.Text.Trim() != string.Empty)
                    {
                        amcamount = Convert.ToDecimal(txtamount.Text);
                    }
                    //if (amcid != 0 && systemid != null )
                    //{
                    //    //if ((chk_ViewOnly.Checked) || (chk_FullCtrl.Checked))
                    //    //{
                    //    isValid++;
                    //    //}
                    //}
                    //else if (isCheck)
                    //{
                    //    lbl_Msg.ForeColor = System.Drawing.Color.Red;
                    //    if (amcid == 0 && systemid == string.Empty)
                    //    {
                    //        lbl_Msg.Text = "AMC can not be Empty";
                    //        return;
                    //    }
                    //}

                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                    Response.End();
                }
            }
            if (isValid == 0)
            {
                lbl_Msg.Text = "There is no record to update";
                return;
            }
            try
            {
                int j = 0;
                AMCMasterComponent objamcmcomp = new  AMCMasterComponent();
                AMCMaster[] objamc = new AMCMaster[isValid];
                for (int r = 0; r < gv_AMC.Rows.Count; r++)
                {
                    int aid = 0;
                    int amcid = 0;
                    string systemid = string.Empty;
                    bool isamc = false;
                    decimal amcamount = 0;
                    string serno = string.Empty;
                    string prodno = string.Empty;
                    

                    amcid = Convert.ToInt32(ddl_AMCGroup.SelectedValue);
                    systemid = gv_AMC.Rows[r].Cells[0].Text.ToString();
                    aid = Convert.ToInt32(gv_AMC.Rows[r].Cells[9].Text.ToString());
                    serno = gv_AMC.Rows[r].Cells[7].Text.Replace("&nbsp;", "").Replace("&amp;", "&");// gv_AMC.Rows[r].Cells[7].Text.ToString();
                    prodno = gv_AMC.Rows[r].Cells[8].Text.Replace("&nbsp;", "").Replace("&amp;", "&");//gv_AMC.Rows[r].Cells[8].Text.ToString();
                    CheckBox chkamc = (CheckBox)gv_AMC.Rows[r].Cells[5].FindControl("chk_Amc");
                    if (chkamc.Checked)
                    {
                        isamc = true;
                    }
                    else
                    {
                        isamc = false;
                    }
                    TextBox txtamount = (TextBox)gv_AMC.Rows[r].Cells[4].FindControl("txt_amount");
                    if (txtamount.Text.Trim() != string.Empty)
                    {
                        amcamount = Convert.ToDecimal(txtamount.Text);
                    }
                    if (chkamc.Checked)
                    {
                        objamc[j] = new AMCMaster();
                        objamc[j].AID=aid;
                        objamc[j].AMCID =amcid;
                        objamc[j].SystemID=systemid.ToString();
                        objamc[j].ISAMC =isamc;
                        objamc[j].Amc_Amount=amcamount;
                        objamc[j].SerialNum = serno;
                        objamc[j].ProductNo = prodno;
                       
                        if (ViewState["AMCID"] == null)
                        {
                            objamc[j].Mode = 'I';
                        }
                        else
                        {
                            objamc[j].Mode = 'U';
                        }
                        j++;
                        //}
                    }
                }
                if (j > 0)
                {
                    ht=AMCMasterDB.AddUpdateAMCMaster(objamc);
                    //DataTable dtAttach = (DataTable)ViewState["KBAttach"];
                    //AMCAttachment[] objattach = new AMCAttachment[dtAttach.Rows.Count];
                    if (ht != null)
                    {
                        int result = Convert.ToInt32(ht["Result"]);
                        {
                            int filesUploaded = 0;
                            string baseLocation = Server.MapPath("~/Attachment/KBDocs/");
                            // add AMC attachment data and attachment files if any
                            ViewState["AMCID"] =Convert.ToInt32(ddl_AMCGroup.SelectedValue);
                            if (ViewState["KBAttach"] != null)
                            {
                                // add AMC attachment details
                                DataTable dtAttach = (DataTable)ViewState["KBAttach"];
                                DataRow[] drAttach = dtAttach.Select("Status='I'");
                                
                                int r = 0;
                                int count = 0;
                                //for (r = 0; r < dtAttach.Rows.Count; )
                                foreach (System.Web.UI.WebControls.FileUpload HIF in arrHif)//foreach (FileUpload  HIF in arrHif)//System.Web.UI.HtmlControls.HtmlInputFile                                
                                {
                                    if (r < drAttach.Count())
                                    {
                                        if (Convert.ToChar(drAttach[r][4].ToString()) == 'I')
                                        {
                                            AMCAttachment objamcattach = new AMCAttachment();
                                            string fileExtn = System.IO.Path.GetExtension(HIF.FileName);
                                            
                                            objamcattach.AMCID = Convert.ToInt32(ViewState["AMCID"].ToString());
                                            objamcattach.AttachID = drAttach[r][0].ToString();//drAttach.Rows[r][0].ToString();
                                            objamcattach.FileExtn = fileExtn;
                                           
                                            objamcattach.FileName = drAttach[r][2].ToString();  //drAttach.Rows[r][2].ToString();
                                            objamcattach.Size = drAttach[r][3].ToString(); ;//drAttach.Rows[r][3].ToString();
                                            objamcattach.Status = drAttach[r][4].ToString(); ;//drAttach.Rows[r][4].ToString();
                                            
                                            if (r == 0)
                                            {
                                                objamcattach.Cnt = 0;
                                            }
                                            else
                                            {
                                                objamcattach.Cnt = count;
                                            }


                                            //
                                            ht = new Hashtable();
                                            ht = AMCMasterDB.AddUpdateAMCAttach(objamcattach); //objamcmcomp.AddUpdateAMCAttach(objattach);
                                            result = Convert.ToInt32(ht["Result"].ToString());
                                            if (result == 1)
                                            {
                                                // upload AMC attachment file
                                                string attachID = ht["AttachID"].ToString();
                                                try
                                                {
                                                    if (System.IO.File.Exists(baseLocation + attachID))
                                                    {
                                                        System.IO.File.Delete(baseLocation + attachID);
                                                        HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                                        //Label1.Text = baseLocation + attachID + fileExtn;
                                                        filesUploaded++;
                                                    }
                                                    else
                                                    {
                                                        HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                                        //Label1.Text = baseLocation + attachID + fileExtn;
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
                                }
                                // Delete AMC attachments, KBAttach,AMCDeleted
                                if (ViewState["KBDeleted"] != null)
                                {
                                    int filesDeleted = 0;
                                    DataTable dtDeleted = (DataTable)ViewState["KBDeleted"];
                                    for (r = 0; r < dtDeleted.Rows.Count; r++)
                                    {
                                        string attachId = dtDeleted.Rows[r][0].ToString();
                                        string attachName = dtDeleted.Rows[r][1].ToString();
                                        
                                        // delete AMC attachment data
                                        result = objamcmcomp.DeleteAmcAttach(attachId);
                                        if (result == 1)
                                        {
                                            // delete AMC attachment file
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
                            if (result == 1)
                            {
                                lbl_Msg.ForeColor = System.Drawing.Color.Green;
                                lbl_Msg.Text = "AMC added/updated successfully.";
                                if (Amcid == 0)
                                {
                                    ViewState["AMCID"] = null;
                                    DataSet ds1= new DataSet();
                                    ds1 = (DataSet)ViewState["dsAttach"];
                                    gv_Attach.DataSource = ds1;
                                    gv_Attach.DataBind();
                                    bindGrid("0", "0");
                                }
                                else
                                {
                                    this.GetAMCDetails(Amcid, "0", "0");
                                }
                                //lbtn_Submit.Enabled = false;
                                return;
                            }
                            else
                            {
                                lbl_Msg.ForeColor = System.Drawing.Color.Green;
                                lbl_Msg.Text = "AMC Not added/updated !";
                                //lbtn_Submit.Enabled = false;
                                if (Amcid == 0)
                                {
                                    ViewState["AMCID"] = null;
                                    
                                    bindGrid("0", "0");
                                }
                                else
                                {
                                    this.GetAMCDetails(Amcid, "0", "0");
                                }
                                return;
                            }
                        }
                        
                        
                        //lbl_Msg.ForeColor = System.Drawing.Color.Green;
                        //lbl_Msg.Text = "AMC Added successfully";
                    }
                    else
                    {
                        lbl_Msg.ForeColor = System.Drawing.Color.Red;
                        lbl_Msg.Text = "AMC Not Added/Updated";
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
    public void GetAMCDetails(int amcid,string sysid,string serno)
    {
        DataSet ds = new DataSet();
        ds = AMCComponent.GetAMCDetails(amcid,sysid,serno);
        if (ds.Tables[0]!=null)
        {
            //HyperLink amccode = (HyperLink)gv_AMC.Rows[0].Cells[2].FindControl("");
            
            Utility.SetDDLValue(ddl_AMCGroup, ds.Tables[0].Rows[0]["AMCID"].ToString());
            ddl_AMCGroup.Attributes.Add("disabled", "true");
            lbl_FDate.Visible = true;
            lbl_Todate.Visible = true;
            lblFromdate.Visible = true;
            lblTodate.Visible = true;
            lblFromdate.Text = ds.Tables[0].Rows[0]["AMC_From"].ToString();
            lblTodate.Text = ds.Tables[0].Rows[0]["AMC_To"].ToString();

            if(ds.Tables[1]!=null)
            {
            gv_AMC.DataSource = ds.Tables[1];
            gv_AMC.DataBind();           
            }
            if (ds.Tables[2] != null)
            {
                ViewState["dsAttach"] = ds.Tables[2].Clone();
                gv_Attach.DataSource = ds.Tables[2];
                gv_Attach.DataBind();
                ViewState["KBAttach"] = ds.Tables[2];
            }
         }
        //if (ds.Tables[0].Rows.Count == 1)
        //{
        //    lbl_PoID.Text = ds.Tables[0].Rows[0]["PoID"].ToString();
        //    ggv_AMC.DataSource = dtPo;
        //    gv_POrder.DataBind();
        //    ViewState["dtItem"] = dtPo;
        //}
    }
    protected void gv_Attach_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/KBDocs/");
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
    protected void txt_SysID_TextChanged(object sender, EventArgs e)
    {

    }
    protected void lbtn_Go_Click(object sender, EventArgs e)
    {
        string sysid = "0";
        string srno = "0";
        int amcid = 0;
        if (txt_SysID.Text.Trim() != string.Empty)
        {
            sysid = txt_SysID.Text.Trim();
        }
        if (txt_SerNum.Text.Trim() != string.Empty)
        {
            srno = txt_SerNum.Text.Trim();
        }
        if (ViewState["AMCID"] != null)
        {
            amcid = Convert.ToInt32(ViewState["AMCID"].ToString());
            GetAMCDetails(amcid, sysid, srno);
        }
        else
        {
            this.bindGrid(sysid, srno);
        }
    }
    protected void txt_SerNum_TextChanged(object sender, EventArgs e)
    {

    }   
    protected void img_Delete_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton img_del = (ImageButton)sender;
        GridViewRow gvr = (GridViewRow)(img_del.NamingContainer);
        //string sysid = string.Empty;
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            //HyperLink hlnk_sysid = (HyperLink)gv_SystemList.Rows[rowNum].FindControl("hlnk_SystemID");
            //if (hlnk_sysid != null)
            //{
            //    sysid = hlnk_sysid.Text.Trim();
            //}
            int aid = Convert.ToInt32(gv_AMC.Rows[rowNum].Cells[9].Text.Trim());
            int result = AMCMasterDB.DeleteSingleAMC(aid);
            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('AMC Deleted Sucessfully.');", true);
                int AMCID = Convert.ToInt32(ViewState["AMCID"].ToString());
                //Response.Redirect("~/Admin/NewAMC.aspx?AMCID=" + AMCID);
                this.GetAMCDetails(AMCID, "0", "0");
              
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('AMC Not Deleted Sucessfully.');", true);
            }
            //int AMCID = Convert.ToInt32(ViewState["AMCID"].ToString());
            //Response.Redirect("~/Admin/NewAMC.aspx?AMCID=" + AMCID);
            //if (result > 0)
            //{
            //    int AMCID = Convert.ToInt32(ViewState["AMCID"].ToString());
            //    Response.Redirect("~/Admin/NewAMC.aspx?AMCID=" + AMCID);
            //}
        }
    }
}


