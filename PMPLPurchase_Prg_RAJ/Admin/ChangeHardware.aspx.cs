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
using System.Text;
using System.Xml;
public partial class Admin_ChangeHardware : System.Web.UI.Page
{
    MyProfile myProfile;
    int m_lc = 0;
    int m_st = 0;
    string m_sid = "0";
    string ty = string.Empty;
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
            if (Request.QueryString["md"] != null)
            {
                ViewState["md"] = Request.QueryString["md"].ToString();
                if (ViewState["md"].ToString() == "R")
                {
                    this.SetUserAuthentication();
                    lbtn_remove.Enabled = true;
                    lbtn_scrap.Enabled = false;
                    lbtn_scrap_back.Enabled = false;
                    lbl_type.Text = "Remove Items";
                }
                else if (ViewState["md"].ToString() == "S")
                {
                    this.SetUserAuthentication();
                    lbtn_remove.Enabled = false;
                    lbtn_scrap_back.Enabled = false;
                    lbtn_scrap.Enabled = true;
                    lbl_type.Text = "Scrap Items";
                }
                else if (ViewState["md"].ToString() == "B")
                {
                    this.SetUserAuthentication();
                    lbtn_remove.Enabled = false;
                    lbtn_scrap.Enabled = false;
                    lbtn_scrap_back.Enabled = true;
                    lbl_type.Text = "Back to Inventory Items";
                }
                else
                {
                    this.SetUserAuthentication();
                    lbtn_remove.Enabled = false;
                    lbtn_scrap.Enabled = false;
                    lbtn_scrap_back.Enabled = false;
                    lbl_type.Text = "";
                }
            }
            else
            {
                this.SetUserAuthentication();
                lbtn_remove.Enabled = false;
                lbtn_scrap.Enabled = false;
                lbtn_scrap_back.Enabled = false;
                lbl_type.Text = "";
            }
            if (Request.QueryString["lc"] != null && Request.QueryString["st"] != null && Request.QueryString["sid"] != null && Request.QueryString["md"] != null)
            {
                this.SetUserAuthentication();
                m_lc = Convert.ToInt32(Request.QueryString["lc"].ToString());
                m_st = Convert.ToInt32(Request.QueryString["st"].ToString());
                m_sid = Request.QueryString["sid"].ToString();
                ty = Request.QueryString["md"].ToString();
                ViewState["sid"] = Request.QueryString["sid"].ToString();
                ViewState["lc"] = Request.QueryString["lc"].ToString();
                ViewState["st"] = Request.QueryString["st"].ToString();
                this.SystemDetail(m_sid, m_lc, m_st,ty);
            }
            else
            {
                this.SetUserAuthentication();
                lbtn_remove.Enabled = false;
                lbtn_scrap.Enabled = false;
                lbl_type.Text = "";
            }

        }
    }
    #region Method Definition
    private void SystemDetail(string sysid, int mlc, int mst,string ty)
    {
        
        DataSet ds = NewSystemDB.GetSystemDetailFor_HwRemoval(sysid, mlc, mst,ty);

        if (ds.Tables[0].Rows.Count == 1)
        {
            Detail_System.DataSource = ds.Tables[0];
            Detail_System.DataBind();
        }
        else
        {
            //lbtn_add.Enabled = false;
            return;
        }

        if (ds.Tables[1].Rows.Count > 0)
        {

            gv_Hw.DataSource = ds.Tables[1];
            gv_Hw.DataBind();
        }
        else
        {
            //this.GetHardwareDetail();
        }

    }
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiChangeHardware);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_scrap.Visible = false;
                lbtn_remove.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_scrap.Visible = true;
                lbtn_remove.Visible = true;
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
    #endregion

    protected void gv_Hw_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk_hw");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
    }
    protected void lbtn_scrap_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        
        string selectedIDs=string.Empty;

        for (int r = 0; r < gv_Hw.Rows.Count; r++)
        {
            try
            {
                CheckBox chk = (CheckBox)gv_Hw.Rows[r].FindControl("chk_hw");
                if (chk != null && chk.Checked)
                {
                    selectedIDs += gv_Hw.Rows[r].Cells[1].Text + ",";
                }
            }
            catch(Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }

        if (selectedIDs != string.Empty)
        {
            selectedIDs = selectedIDs.Remove(selectedIDs.Length - 1, 1);
        }
        else
        {
            lbl_Msg.Text = "There is No Items To Scrap";
            return;
        }

        try
        {
            if (ViewState["md"].ToString() == "S")
            {

                if (selectedIDs != string.Empty)
                {
                    int result = NewSystemDB.ScrapHardware(selectedIDs, myProfile.UserID);
                    if (result > 0)
                    {
                        lbl_Msg.Text = "Items scrap Succssfully";
                        lbtn_scrap.Enabled = false;
                    }
                    else
                    {
                        lbl_Msg.Text = "Items Not Scrap!";
                        lbtn_scrap.Enabled = true;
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
    protected void lbtn_remove_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        int isCount = 0;

        for (int r = 0; r < gv_Hw.Rows.Count; r++)
        {
            try
            {
                CheckBox chk = (CheckBox)gv_Hw.Rows[r].FindControl("chk_hw");
                if (chk != null && chk.Checked)
                {
                    //selectedIDs += gv_Hw.Rows[r].Cells[1].Text + ",";
                    isCount++;
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }

        if (isCount == 0)
        {
            lbl_Msg.Text = "There is no Items to Removed";
            return;
        }

        try
        {
            if (ViewState["md"].ToString() == "R")
            {
                try
                {
                    #region Remove Hardware Collection
                    int j = 0;
                    SysHardare[] objHwDetail = new SysHardare[isCount];

                    for (int r = 0; r < gv_Hw.Rows.Count; r++)
                    {
                        CheckBox chk = (CheckBox)gv_Hw.Rows[r].FindControl("chk_hw");
                        if (chk != null && chk.Checked)
                        {
                            objHwDetail[j] = new SysHardare();
                            objHwDetail[j].SysHwID = Convert.ToInt32(gv_Hw.Rows[r].Cells[1].Text.Trim());
                            objHwDetail[j].SystemID = gv_Hw.Rows[r].Cells[2].Text.Trim();
                            objHwDetail[j].ItemCode = gv_Hw.Rows[r].Cells[3].Text.Trim();
                            objHwDetail[j].Quantity = Convert.ToInt32(gv_Hw.Rows[r].Cells[7].Text.Trim());
                            objHwDetail[j].LocID = Convert.ToInt32(ViewState["lc"].ToString());
                            objHwDetail[j].StoreID = Convert.ToInt32(ViewState["st"].ToString());

                            if (gv_Hw.Rows[r].Cells[6].Text.Trim() == "yes")
                            {
                                objHwDetail[j].ManageSerialStatus = true;
                                objHwDetail[j].SerialNum = gv_Hw.Rows[r].Cells[8].Text.Trim();
                            }
                            else if (gv_Hw.Rows[r].Cells[6].Text.Trim() == "no")
                            {
                                objHwDetail[j].ManageSerialStatus = false;
                                objHwDetail[j].SerialNum = string.Empty;
                            }
                            objHwDetail[j].TransBy = myProfile.UserID;
                            j++;
                        }
                    }

                    #endregion

                    if (j > 0)
                    {
                        int result = NewSystemDB.RemoveHardware(objHwDetail);
                        if (result == 1)
                        {
                            lbl_Msg.Text = "Items Removed Succssfully";
                            lbtn_remove.Enabled = false;
                        }
                        else
                        {
                            lbl_Msg.Text = "Items Not Removed!";
                            lbtn_remove.Enabled = true;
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
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void lbtn_close_Click(object sender, EventArgs e)
    {
        Response.Redirect("SystemList.aspx");
    }
    protected void lbtn_scrap_back_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        int isCount = 0;

        for (int r = 0; r < gv_Hw.Rows.Count; r++)
        {
            try
            {
                CheckBox chk = (CheckBox)gv_Hw.Rows[r].FindControl("chk_hw");
                if (chk != null && chk.Checked)
                {
                    //selectedIDs += gv_Hw.Rows[r].Cells[1].Text + ",";
                    isCount++;
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }

        if (isCount == 0)
        {
            lbl_Msg.Text = "There is no Items to Retreive";
            return;
        }

        try
        {
            if (ViewState["md"].ToString() == "B")
            {
                try
                {
                    #region Remove Hardware Collection
                    int j = 0;
                    SysHardare[] objHwDetail = new SysHardare[isCount];

                    for (int r = 0; r < gv_Hw.Rows.Count; r++)
                    {
                        CheckBox chk = (CheckBox)gv_Hw.Rows[r].FindControl("chk_hw");
                        if (chk != null && chk.Checked)
                        {
                            objHwDetail[j] = new SysHardare();
                            objHwDetail[j].SysHwID = Convert.ToInt32(gv_Hw.Rows[r].Cells[1].Text.Trim());
                            objHwDetail[j].SystemID = gv_Hw.Rows[r].Cells[2].Text.Trim();
                            objHwDetail[j].ItemCode = gv_Hw.Rows[r].Cells[3].Text.Trim();
                            objHwDetail[j].Quantity = Convert.ToInt32(gv_Hw.Rows[r].Cells[7].Text.Trim());
                            objHwDetail[j].LocID = Convert.ToInt32(ViewState["lc"].ToString());
                            objHwDetail[j].StoreID = Convert.ToInt32(ViewState["st"].ToString());

                            if (gv_Hw.Rows[r].Cells[6].Text.Trim() == "yes")
                            {
                                objHwDetail[j].ManageSerialStatus = true;
                                objHwDetail[j].SerialNum = gv_Hw.Rows[r].Cells[8].Text.Trim();
                            }
                            else if (gv_Hw.Rows[r].Cells[6].Text.Trim() == "no")
                            {
                                objHwDetail[j].ManageSerialStatus = false;
                                objHwDetail[j].SerialNum = string.Empty;
                            }
                            objHwDetail[j].TransBy = myProfile.UserID;
                            j++;
                        }
                    }

                    #endregion

                    if (j > 0)
                    {
                        int result = NewSystemDB.RetreiveHardware(objHwDetail);
                        if (result == 1)
                        {
                            lbl_Msg.Text = "Items Back to Inventory Succssfully";
                            lbtn_remove.Enabled = false;
                        }
                        else
                        {
                            lbl_Msg.Text = "Items Not Inserted into Inventory!";
                            lbtn_remove.Enabled = true;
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
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
}
