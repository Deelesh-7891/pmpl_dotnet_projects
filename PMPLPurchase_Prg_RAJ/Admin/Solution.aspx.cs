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
using Microsoft.Office.Interop.Word;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;
using System.IO;
using System.Net;

public partial class Admin_Solution : System.Web.UI.Page
{
    MyProfile myProfile;
    int m_solId = 0;
    string srid = string.Empty;
    static public ArrayList arrHif = new ArrayList();

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager.GetCurrent(this).RegisterPostBackControl(lbtn_Attach);
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        ViewState["Role"] = myProfile.RoleID;
        if (myProfile == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase && myProfile.RoleID != Constants.roleEmployee && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (Request.QueryString["solid"] != null)
        {
            m_solId = Convert.ToInt32(Request.QueryString["solid"].ToString());
        }
        if (Request.QueryString["SRID"] != null)
        {
            srid = Request.QueryString["SRID"].ToString();
        }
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
            this.Fill_DDLs();
            if (m_solId > 0)
            {
                ViewState["SolID"] = m_solId;
                ltl_Head.Text = "Edit Solution";
                lbtn_Add.Text = "Update";
                this.GetSolutionDetails(m_solId);
            }
            if (myProfile.RoleID != Constants.roleAdmin)
            {
                pubrow.Visible = false;
                statrow.Visible = false;
            }
            else
            {
                pubrow.Visible = true;
                statrow.Visible = true;
            }
            if (srid != string.Empty)
            {
                DataSet ds = SvcRequestDB.GetSvcReqData(srid);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txt_Title.Text = ds.Tables[0].Rows[0]["SRSubject"].ToString();
                    Utility.SetDDLValue(ddl_Topic, ds.Tables[0].Rows[0]["CatID"].ToString());
                    txt_Keywords.Text = ds.Tables[0].Rows[0]["SRSubject"].ToString();
                    txt_Content.Text = ds.Tables[0].Rows[0]["Resolution"].ToString();
                }

            }
            SetUserAuthentication();
            this.txt_Title.Focus();
        }
    }

    #region Mathods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnKnowledegeBase, Constants.MiNewSolution);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Add.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                if (myProfile.RoleID == Constants.roleAdmin)
                {
                    lbtn_Add.Visible = true;
                }
                else if (myProfile.RoleID == Constants.roleEmployee)
                {
                    lbtn_Add.Visible = false;
                }
                else if (myProfile.RoleID == Constants.roleSvcEngineer)
                {
                    if (m_solId > 0)
                    {
                        lbtn_Add.Visible = false;
                    }
                }
                else if (myProfile.RoleID == Constants.rolePurchase)
                {
                    lbtn_Add.Visible = false;
                }
                else
                {
                    lbtn_Add.Visible = false;
                }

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
    private void Fill_DDLs()
    {
        string sqlQry = "SELECT CatID AS 'Id',Category AS 'Name' FROM CategoryMaster ORDER BY Category;";
        clsDropDownList.FillDDLList(ddl_Topic, sqlQry);
        ddl_Topic.Items.Insert(0, new ListItem("-- Select Topic --", "0"));
        //
        sqlQry = "SELECT StatusCode AS 'ID',StatusName AS 'Name' FROM SolutionStatus ORDER BY ViewOrder;";
        clsDropDownList.FillDDL(ddl_Status, sqlQry);
        //clsDropDownList.FillDDLAll(ddl_Status, "SolutionStatus", "StatusCode", "StatusName");
        Utility.SetDDLValue(ddl_Status, "Unapproved");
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
            //
            //dtAttach.Rows[0][0] = 0;
            //dtAttach.Rows[0][2] = fileName;
            //dtAttach.Rows[0][3] = fileSize;
            //dtAttach.Rows[0][4] = "I";
        }
        gv_Solution.DataSource = dtAttach;
        gv_Solution.DataBind();
        ViewState["KBAttach"] = dtAttach;

    }
    private void GetSolutionDetails(int solId)
    {
        DataSet ds = new DataSet();
        ds = SolnDB.GetSolnData(solId);
        if (ds.Tables[0].Rows.Count > 0)
        {
            txt_Title.Text = ds.Tables[0].Rows[0]["Title"].ToString();
            //Utility.SetDDLValue(ddl_Topic, ds.Tables[0].Rows[0]["Topic"].ToString());
            Utility.SetDDLText(ddl_Topic, ds.Tables[0].Rows[0]["Topic"].ToString().Trim());
            txt_Content.Text = ds.Tables[0].Rows[0]["Contents"].ToString();
            txt_Keywords.Text = ds.Tables[0].Rows[0]["Keywords"].ToString();
            txt_Comments.Text = ds.Tables[0].Rows[0]["comments"].ToString();
            if (ds.Tables[0].Rows[0]["PublishInSSP"].ToString() != "False")
            {
                chk_Publish.Checked = true;
            }
            else
            {
                chk_Publish.Checked = false;
            }
            // Bind Attachment
            //string xmlString = ds.Tables[0].Rows[0]["Attachment"].ToString();
            //if (xmlString != string.Empty)
            //{
            //    DataSet dsAttach = new DataSet();
            //    dsAttach = ConvertXMLTODataTable(xmlString);
            //    gv_Solution.DataSource = dsAttach.Tables[0];
            //    gv_Solution.DataBind();
            //    ViewState["KBAttach"] = dsAttach.Tables[0];
            //}
            Utility.SetDDLValue(ddl_Status, ds.Tables[0].Rows[0]["Status"].ToString());
            if (ds.Tables[1].Rows.Count > 0)
            {
                gv_Solution.DataSource = ds.Tables[1];
                gv_Solution.DataBind();
                ViewState["KBAttach"] = ds.Tables[1];
            }
        }
    }
    private void addupdateSoln(int solnId)
    {
        Solution objSoln = new Solution();
        objSoln.SolID = solnId;
        objSoln.Title = txt_Title.Text.Trim();
        objSoln.Topic = ddl_Topic.SelectedItem.Text.Trim();//ddl_Topic.SelectedValue;
        //if (ViewState["KBAttach"] != null)
        //{
        //    DataTable dtAttach = (DataTable)ViewState["KBAttach"];
        //    xmlString = ConvertDataTableToXML(dtAttach);
        //    objsoln.Attachment = xmlString;
        //}
        objSoln.Comments = txt_Comments.Text.Trim();
        objSoln.Contents = txt_Content.Text.Trim();
        objSoln.Keywords = txt_Keywords.Text.Trim();
        if (chk_Publish.Checked)
        {
            objSoln.PublishInSSP = true;
        }
        else
        {
            objSoln.PublishInSSP = false;
        }
        objSoln.Status = ddl_Status.SelectedValue;
        objSoln.TransBy = myProfile.UserID;
        Hashtable ht = new Hashtable();
        SolnComponent objSolnComp = new SolnComponent();
        ht = objSolnComp.AddUpdateSoln(objSoln);
        if (ht != null)
        {
            int result = Convert.ToInt32(ht["Result"]);
            //if (result == 1)
            {
                int filesUploaded = 0;
                string baseLocation = Server.MapPath("~/Attachment/SLDocs/");
                // add solution attachment data and attachment files if any KBDocs
                ViewState["SolID"] = ht["SolID"].ToString();
                if (ViewState["KBAttach"] != null)
                {
                    // add solution attachment details
                    DataTable dtAttach = (DataTable)ViewState["KBAttach"];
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
                                KBAttachment objKBAttach = new KBAttachment();
                                objKBAttach.SolID = Convert.ToInt32(ViewState["SolID"].ToString());
                                objKBAttach.AttachID = drAttach[r][0].ToString();
                                objKBAttach.FileExtn = fileExtn;
                                objKBAttach.FileName = drAttach[r][2].ToString();
                                objKBAttach.Size = drAttach[r][3].ToString();
                                objKBAttach.Status = drAttach[r][4].ToString();
                                //
                                ht = new Hashtable();
                                ht = objSolnComp.AddUpdateKbAttach(objKBAttach);
                                result = Convert.ToInt32(ht["Result"].ToString());
                                if (result == 1)
                                {
                                    // upload solution attachment file
                                    string attachID = ht["AttachID"].ToString();
                                    //try
                                    //{
                                    //    HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                    //    filesUploaded++;
                                    //    //status += fn + "<br>";
                                    //}
                                    //catch (Exception err)
                                    //{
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
                    }
                    // Delete solution attachments
                    if (ViewState["KBDeleted"] != null)
                    {
                        int filesDeleted = 0;
                        DataTable dtDeleted = (DataTable)ViewState["KBDeleted"];
                        for (r = 0; r < dtDeleted.Rows.Count; r++)
                        {
                            string attachId = dtDeleted.Rows[r][0].ToString();
                            string attachName = dtDeleted.Rows[r][1].ToString();
                            //string status = dtDeleted.Rows[r][4].ToString();
                            // delete solution attachment data
                            result = objSolnComp.DeleteKBAttach(attachId);
                            if (result == 1)
                            {
                                // delete solution attachment file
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
                if (solnId == 0)
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Green;
                    lbl_Msg.Text = "Solution added successfully.";
                    lbtn_Add.Text = "Update";
                    GetSolutionDetails(Convert.ToInt32(ViewState["SolID"].ToString()));
                }
                else
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Green;
                    lbl_Msg.Text = "Solution updated successfully.";
                }
                if (result != 1)
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Red;
                    lbl_Msg.Text = "Solution not added/updated!!";
                }
            }
            //else
            //{
            //    lbl_Msg.ForeColor = System.Drawing.Color.Red;

            //    lbl_Msg.Text = "Solution not added/updated!!";
            //}
        }
    }
    #endregion

    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add/update solution
        int solId = 0;
        if (ViewState["SolID"] != null)
            solId = Convert.ToInt32(ViewState["SolID"].ToString());
        this.addupdateSoln(solId);
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["solid"] != null)
            Response.Redirect("~/Admin/ViewSolution.aspx");
        else
            Response.Redirect("~/Admin/Home.aspx");
    }
    protected void gv_Solution_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/SLDocs/");
        if (System.IO.Directory.Exists(path))
        {
            try
            {
                string attachPath = path + gv_Solution.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
                string filePath = path + gv_Solution.SelectedRow.Cells[1].Text;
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
    protected void gv_Solution_RowDeleting(object sender, GridViewDeleteEventArgs e)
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
            gv_Solution.DataSource = dtAttach;
            gv_Solution.DataBind();
            ViewState["KBAttach"] = dtAttach;
            //CreateTable();
            int k = arrHif.Count;
        }

        //if (ViewState["KBAttach"] != null)
        //{
        //    DataTable dtAttach = new DataTable();
        //    dtAttach = (DataTable)ViewState["KBAttach"];
        //    if (dtAttach.Rows[e.RowIndex][4].ToString() == "U")
        //    {
        //        // Store deleted attachment in datatable
        //        DataTable dtDeleted = new DataTable();
        //        if (ViewState["KBDeleted"] == null)
        //        {
        //            dtDeleted = dtAttach.Clone();
        //        }
        //        else
        //        {
        //            dtDeleted = (DataTable)ViewState["KBDeleted"];
        //        }
        //        DataRow dr = dtAttach.Rows[e.RowIndex];
        //        DataRow dx = dtDeleted.NewRow();
        //        dx[0] = dr[0];
        //        dx[1] = dr[1];
        //        dx[2] = dr[2];
        //        dx[3] = dr[3];
        //        dr[4] = "D";
        //        dtDeleted.Rows.Add(dr);
        //        ViewState["KBDeleted"] = dtDeleted;
        //    }
        //    // Remove row from attachments
        //    dtAttach.Rows.RemoveAt(e.RowIndex);
        //    // Bind attachment gridview
        //    gv_Solution.DataSource = dtAttach;
        //    gv_Solution.DataBind();
        //    ViewState["KBAttach"] = dtAttach;
        //    int k = arrHif.Count;
        //}

    }
    protected void gv_Solution_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_Solution_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[5].Visible = false;
            if (ViewState["Role"].ToString() == Constants.roleAdmin || ViewState["Role"].ToString() == Constants.roleSvcEngineer)
            {
                e.Row.Cells[6].Visible = true;
            }
            else
            {
                e.Row.Cells[6].Visible = false;
            }
        }
    }
    protected void lbtn_Attach_Click(object sender, EventArgs e)
    {
        if (fu_Attach.HasFile)
        {
            if (fu_Attach.PostedFile.ContentLength == 0)
            {
                lbl_Msg.Text = "Cannot upload zero length file";
                return;
            }
            string fileExtn = System.IO.Path.GetExtension(fu_Attach.FileName);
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
}
