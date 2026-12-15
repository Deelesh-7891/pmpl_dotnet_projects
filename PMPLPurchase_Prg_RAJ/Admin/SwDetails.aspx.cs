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

public partial class Admin_SwDetails : System.Web.UI.Page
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

        //img_PurchDate.Attributes.Add("onclick", "displayCalendar(" + txt_PurchDate.ClientID + ",'dd/mm/yyyy'," + txt_PurchDate.ClientID + ")");
        //img_RenewDate.Attributes.Add("onclick", "displayCalendar(" + txt_RenewDate.ClientID + ",'dd/mm/yyyy'," + txt_RenewDate.ClientID + ")");
        //img_ExpDate.Attributes.Add("onclick", "displayCalendar(" + txt_ExpDate.ClientID + ",'dd/mm/yyyy'," + txt_ExpDate.ClientID + ")");

        if (Request.Browser.Browser == "IE")
        {
            txt_NoOfLicense.Attributes.Add("onpropertychange", "javascript:noOfPurchase_Changes();");
            // for Accent Only
            txt_NoOfLicense_temp.Attributes.Add("onpropertychange", "javascript:noOfPurchase_Changes_temp();");
            //
            txt_NoOfInstall.Attributes.Add("onpropertychange", "javascript:noofInstall_Changes();");
        }
        else
        {
            txt_NoOfLicense.Attributes.Add("OnChange", "javascript:noOfPurchase_Changes();");
            txt_NoOfLicense_temp.Attributes.Add("OnChange", "javascript:noOfPurchase_Changes_temp();");
            txt_NoOfInstall.Attributes.Add("OnChange", "javascript:noofInstall_Changes();");
        }

        
        if (!Page.IsPostBack)
        {
            //this.SetUserAuthentication();
            ViewState["TotalCurrLic"] = null;
            ViewState["CurrLic"] = null;
            clsDropDownList.FillDDL(ddl_Vendor, "VendorMaster", "VendID", "VendName");
            if (Request.QueryString["type"] != null)
            {
                string type = Request.QueryString["type"].ToString();
                ViewState["type"] = type;
                if (type == "rn")
                {
                    
                    ViewState["SortField"] = "ExpDate";
                    ViewState["SortDir"] = "ASC";
                    //
                    ltl_Head.Text = "Software License Renewal";
                    if (Request.QueryString["prodid"] != null)
                    {
                        ViewState["ProdId"] = Request.QueryString["prodid"].ToString();
                        this.SetUserAuthentication();
                        this.bindGridView(ViewState["ProdId"].ToString());
                        
                    }
                    //
                    txt_NoOfLicense_temp.Visible = false;
                    txt_SwName.Attributes.Add("readOnly", "readOnly");
                    txt_Version.Attributes.Add("readOnly", "readOnly");
                    txt_SwDesc.Attributes.Add("readOnly", "readOnly");
                    ddl_SwType.Attributes.Add("Disabled", "True");
                    txt_TotalLicense.Attributes.Add("readOnly", "readOnly");
                    //txt_NoOfInstall.Attributes.Add("readOnly", "readOnly");
                    txt_RemLicense.Attributes.Add("readOnly", "readOnly");
                    divSwL.Visible = false;
                    //lbtn_Add.Visible = false;
                    //lbtn_Update.Visible = false;
                    //lbtn_Renew.Visible = true;
                    
                }
                else if (type == "E")
                {
                    //txt_NoOfLicense.Enabled = false;
                    txt_TotalLicense.Attributes.Add("readOnly", "readOnly");
                    txt_NoOfLicense_temp.Visible = true;
                    ViewState["SortField"] = "ExpDate";
                    ViewState["SortDir"] = "ASC";
                    //
                    ltl_Head.Text = "Edit Software";
                    if (Request.QueryString["prodid"] != null)
                    {
                        ViewState["ProdId"] = Request.QueryString["prodid"].ToString();
                        this.SetUserAuthentication();
                        this.bindGridView(ViewState["ProdId"].ToString());
                        
                    }
                    //
                    //ddl_Vendor.Attributes.Add("Disabled", "True");
                    //txt_RemLicense.Attributes.Add("readOnly", "readOnly");
                    //txt_NoOfLicense.Attributes.Add("readOnly", "readOnly");
                    //txt_ExpDate.Attributes.Add("readOnly", "readOnly");
                    //txt_PurchDate.Attributes.Add("Disabled", "True");
                    //txt_RenewDate.Attributes.Add("readOnly", "readOnly");
                    //img_ExpDate.Attributes.Add("readOnly", "readOnly");
                    //img_RenewDate.Attributes.Add("readOnly", "readOnly");
                    //img_RenewDate.Attributes.Add("readOnly", "readOnly");
                    divSwL.Visible = false;
                    //lbtn_Add.Visible = false;
                    //lbtn_Update.Visible = true;
                    //lbtn_Renew.Visible = false;
                    
                }
                else if (type == "n")
                {
                    txt_NoOfLicense.Enabled = true;//.Attributes.Add("ReadOnly", "false");
                    txt_NoOfLicense_temp.Visible = false;
                    txt_NoOfLicense_temp.Enabled = true;
                    if (Request.Browser.Browser == "IE")
                    {
                        txt_NoOfLicense.Attributes.Add("onpropertychange", "javascript:noOfPurchase_Changes();");
                        txt_NoOfLicense_temp.Attributes.Add("onpropertychange", "javascript:noOfPurchase_Changes_temp();");
                        txt_NoOfInstall.Attributes.Add("onpropertychange", "javascript:noofInstall_Changes();");
                    }
                    else
                    {
                        txt_NoOfLicense.Attributes.Add("OnChange", "javascript:noOfPurchase_Changes();");
                        txt_NoOfLicense_temp.Attributes.Add("OnChange", "javascript:noOfPurchase_Changes_temp();");
                        txt_NoOfInstall.Attributes.Add("OnChange", "javascript:noofInstall_Changes();");
                    }

                    
                    divGV.Visible = false;
                    
                    //lbtn_Add.Visible = true;
                    //lbtn_Update.Visible = false;
                    //lbtn_Renew.Visible = false;
                    this.SetUserAuthentication();

                }
                else if (type == "v")
                {                    
                    divSwL.Visible = false;
                    this.SetUserAuthentication();
                    txt_NoOfLicense_temp.Visible = false;
                }
            }
            this.SetUserAuthentication();
            txt_PurchDate.Attributes.Add("readOnly", "readOnly");
            txt_RenewDate.Attributes.Add("readOnly", "readOnly");
            txt_ExpDate.Attributes.Add("readOnly", "readOnly");
            this.txt_SwName.Focus();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiAddSwDetails);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Add.Visible = false;
                lbtn_NewSw.Visible = false;
                lbtn_Renew.Visible = false;
                lbtn_Update.Visible = false;

            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Add.Visible = true;
                lbtn_NewSw.Visible = true;
                lbtn_Renew.Visible = true;
                lbtn_Update.Visible = true;
                if (ViewState["type"].ToString() == "rn")
                {
                    lbtn_Add.Visible = false;
                    lbtn_Update.Visible = false;
                    lbtn_Renew.Visible = false;
                }
                else if (ViewState["type"].ToString() == "E")
                {
                    lbtn_Add.Visible = false;
                    lbtn_Update.Visible = true;
                    lbtn_Renew.Visible = false;
                }
                else if (ViewState["type"].ToString() == "n")
                {
                    lbtn_Add.Visible = true;
                    lbtn_Update.Visible = false;
                    lbtn_Renew.Visible = false;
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
    private void bindGridView(string prodId)
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        //List<SwLicense> objLicList = new List<SwLicense>();
        DataSet ds = new DataSet();
        SwAssetComponent objSw = new SwAssetComponent();
        ds = objSw.GetSwLicenseDetails(Convert.ToInt32(prodId), sortExpression);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            int rem_lic=Convert.ToInt32(ds.Tables[0].Rows[0]["No_License"].ToString())- Convert.ToInt32(ds.Tables[0].Rows[0]["No_Installation"].ToString());
            txt_SwName.Text = ds.Tables[0].Rows[0]["ProdName"].ToString();
            txt_SwDesc.Text = ds.Tables[0].Rows[0]["ProdDesc"].ToString();
            txt_Version.Text = ds.Tables[0].Rows[0]["Version"].ToString();
            Utility.SetDDLValue(ddl_SwType, ds.Tables[0].Rows[0]["SwType"].ToString());
            if (ds.Tables[0].Rows[0]["SwType"].ToString() == "Licensed")
            {
                txt_TotalLicense.Text = ds.Tables[0].Rows[0]["No_License"].ToString();
                txt_NoOfInstall.Text = ds.Tables[0].Rows[0]["No_Installation"].ToString();
                txt_RemLicense.Text = rem_lic.ToString(); //ds.Tables[0].Rows[0]["No_License"].ToString()//ds.Tables[0].Rows[0]["RemainLicense"].ToString();
            }
            else
            {
                txt_TotalLicense.Text = string.Empty;
                txt_NoOfInstall.Text = string.Empty;
                txt_RemLicense.Text = string.Empty;
            }           
            
            
            //
            gv_SwDetails.DataSource = ds.Tables[1];
            gv_SwDetails.DataBind();
            if (gv_SwDetails.Rows.Count == 0)
            {
                lbl_Msg.Text = "No Record Found!";
                gv_SwDetails.Visible = false;
            }
            else
            {
                lbl_Msg.Text = string.Empty;
                gv_SwDetails.Visible = true;
            }
        }
        else
        {
            lbl_Msg.Text = "No Record Found!";
            gv_SwDetails.Visible = false;
        }
    }
    private void clearData()
    {
        lbl_Msg.Text = string.Empty;
        txt_SwName.Text = string.Empty;
        txt_SwDesc.Text = string.Empty;
        Utility.SetDDLValue(ddl_SwType, "0");
        txt_Version.Text = string.Empty;
        txt_TotalLicense.Text = string.Empty;
        txt_NoOfInstall.Text = string.Empty;
        txt_RemLicense.Text = string.Empty;
        //
        Utility.SetDDLValue(ddl_Vendor, "0");
        txt_NoOfLicense.Text = string.Empty;
        txt_PurchDate.Text = string.Empty;
        txt_RenewDate.Text = string.Empty;
        txt_ExpDate.Text = string.Empty;
        lbtn_Add.Enabled = true;
        if (ViewState["ProdId"] != null)
        {
            ViewState["ProdId"] = null;
        }
    }
    /// <summary>
    /// To Add SwAsset
    /// </summary>
    /// <param name="prodid"></param>
    private void addSwAsset(int prodid)
    {
        SwAsset objSwAsset = new SwAsset();
        SwLicense objswlicense = new SwLicense();

        if (ddl_SwType.SelectedValue.ToString() == "Licensed")
        {
            objSwAsset.ProdID = prodid;
            objSwAsset.ProdName = txt_SwName.Text.Trim();
            objSwAsset.ProdDesc = txt_SwDesc.Text.Trim();
            objSwAsset.Version = txt_Version.Text.Trim();
            objSwAsset.SwType = ddl_SwType.SelectedValue;
            if (txt_NoOfLicense.Text.Trim() == "")
            {
                objSwAsset.No_License = 0;
            }
            else
            {
                objSwAsset.No_License = Convert.ToInt32(txt_NoOfLicense.Text.Trim());
            }
            if (txt_NoOfInstall.Text.Trim() == "")
            {
                objSwAsset.No_Installation = 0;
            }
            else
            {
                objSwAsset.No_Installation = Convert.ToInt32(txt_NoOfInstall.Text.Trim());
            }
            
            objswlicense.VendID = Convert.ToInt32(ddl_Vendor.SelectedValue);
            objswlicense.PurchDate = txt_PurchDate.Text.Trim();
            objswlicense.ExpDate = txt_ExpDate.Text.Trim();
            objswlicense.RenewDate = txt_RenewDate.Text.Trim();
            objSwAsset.TransBy = myProfile.UserID;
        }
        else
        {
            objSwAsset.ProdID = prodid;
            objSwAsset.ProdName = txt_SwName.Text.Trim();
            objSwAsset.ProdDesc = txt_SwDesc.Text.Trim();
            objSwAsset.Version = txt_Version.Text.Trim();
            objSwAsset.SwType = ddl_SwType.SelectedValue;
            //objSwAsset.No_License = Convert.ToInt32(txt_NoOfLicense.Text.Trim());
            //objSwAsset.No_Installation = Convert.ToInt32(txt_NoOfInstall.Text.Trim());
            //objswlicense.VendID = Convert.ToInt32(ddl_Vendor.SelectedValue);
            //objswlicense.PurchDate = txt_PurchDate.Text.Trim();
            //objswlicense.ExpDate = txt_ExpDate.Text.Trim();
            //objswlicense.RenewDate = txt_RenewDate.Text.Trim();
            objSwAsset.TransBy = myProfile.UserID;
        }
        SwAssetComponent objSwAssetComp = new SwAssetComponent();
        int result = objSwAssetComp.AddSwAsset(objSwAsset, objswlicense);
        if (result == 1)
        {
            //this.bindGridView();
            //this.clearData();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (prodid == 0)
                lbl_Msg.Text = "Software added successfully.";
            else
                lbl_Msg.Text = "Software updated successfully.";
           // fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Software Code already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Software not added/updated!";
        }
    }
    /// <summary>
    /// To Update SwAsset
    /// </summary>
    /// <param name="prodid"></param>
    private void updateSwAsset(int prodid)
    {
        SwAsset objSwAsset = new SwAsset();
        objSwAsset.ProdID =Convert.ToInt32(ViewState["ProdId"]);
        objSwAsset.ProdName = txt_SwName.Text.Trim();
        objSwAsset.ProdDesc = txt_SwDesc.Text.Trim();
        objSwAsset.Version = txt_Version.Text.Trim();
        objSwAsset.SwType = ddl_SwType.SelectedValue;
        if (ddl_SwType.SelectedValue.ToString() == "Licensed")
        {
            objSwAsset.No_License = Convert.ToInt32(txt_TotalLicense.Text.Trim());//Convert.ToInt32(txt_TotalLicense.Text.Trim());
            objSwAsset.No_Installation = Convert.ToInt32(txt_NoOfInstall.Text.Trim());
        }
        else
        {
            objSwAsset.No_License = 0;
            objSwAsset.No_Installation = 0;
        }
        objSwAsset.TransBy = myProfile.UserID;
        SwAssetComponent objSwAssetComp = new SwAssetComponent();
        int result = objSwAssetComp.UpdateSwAsset(objSwAsset);
        if (result == 1)
        {
            this.bindGridView(ViewState["ProdId"].ToString());
           // this.bindGridView();
            //this.clearData();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (ViewState["ProdId"] == null)
                lbl_Msg.Text = "Software added successfully.";
            else
                lbl_Msg.Text = "Software updated successfully.";
            // fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
             lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Software Code already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Software not added/updated!";
        }
    }
    /// <summary>
    /// To Renew SwAsset
    /// </summary>
    /// <param name="prodid"></param>
    private void RenewSwAsset(int prodid)
    {
        SwLicense objswlicense = new SwLicense();
        objswlicense.SwLicID = Convert.ToInt32(gv_SwDetails.SelectedRow.Cells[1].Text);
        objswlicense.ProdID =Convert.ToInt32(ViewState["ProdId"]);
        objswlicense.VendID = Convert.ToInt32(ddl_Vendor.SelectedValue);
        objswlicense.PurchDate = txt_PurchDate.Text.Trim();
        objswlicense.No_License =Convert.ToInt32( gv_SwDetails.SelectedRow.Cells[4].Text);
        objswlicense.ExpDate = txt_ExpDate.Text.Trim();
        objswlicense.RenewDate = txt_RenewDate.Text.Trim();
        SwAssetComponent objSwAssetComp = new SwAssetComponent();
        int result = objSwAssetComp.RenewAsset(objswlicense);
        if (result == 1)
        {
           // this.bindGridView();
           // this.clearData();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (prodid == 0)
                lbl_Msg.Text = "Software Renew successfully.";
            else
                lbl_Msg.Text = "Software updated successfully.";
            // fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Software Code already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Software not added/updated!";
        }
    }
    #endregion
   
    protected void gv_SwDetails_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Footer && e.Row.RowType != DataControlRowType.Pager)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[8].Visible = false;
        }
    }
    protected void gv_SwDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[9].Visible = false;
            }
        }
    }
    protected void gv_SwDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void gv_SwDetails_SelectedIndexChanged(object sender, EventArgs e)
    {
        divSw.Visible = true;
        divSwL.Visible = true;
        int swLicId = Convert.ToInt32(gv_SwDetails.SelectedRow.Cells[1].Text);
        Utility.SetDDLValue(ddl_Vendor, gv_SwDetails.SelectedRow.Cells[2].Text);
        txt_NoOfLicense.Text = gv_SwDetails.SelectedRow.Cells[4].Text;
        txt_PurchDate.Text = gv_SwDetails.SelectedRow.Cells[5].Text;
        txt_RenewDate.Text = gv_SwDetails.SelectedRow.Cells[6].Text;
        txt_ExpDate.Text = gv_SwDetails.SelectedRow.Cells[7].Text;
        ltl_Head.Text = "Software License Renewal";
        hdnTotalCurrLic.Value = txt_TotalLicense.Text;
        hdnCurrLic.Value = txt_NoOfLicense.Text;
        //ddl_Vendor.Attributes.Add("Disabled", "False");
        img_PurchDate.Src = "~/images/Calendar2.jpg";
        img_PurchDate.Attributes.Add("Disabled", "True");

        if (Request.Browser.Browser == "IE")
        {
            txt_NoOfLicense.Attributes.Add("onpropertychange", "computeNo_License('rn');");
        }
        else
        {
            txt_NoOfLicense.Attributes.Add("OnChange", "computeNo_License('rn');");
        }

        
        lbtn_Add.Visible = false;
        lbtn_Update.Visible = false;
        lbtn_Renew.Visible = true;
    }
    protected void gv_SwDetails_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (e.SortExpression == ViewState["SortField"].ToString())
        {
            switch (ViewState["SortDir"].ToString())
            {
                case "ASC":
                    ViewState["SortDir"] = "DESC";
                    break;
                case "DESC":
                    ViewState["SortDir"] = "ASC";
                    break;
            }
        }
        else
        {
            ViewState["SortField"] = e.SortExpression;
            ViewState["SortDir"] = "ASC";
        }
        this.bindGridView(ViewState["ProdId"].ToString());
    }

    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Software Asset
        lbtn_Renew.Visible = false;
        this.addSwAsset(0);
    }
    protected void lbtn_Renew_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Software Renewal
        this.RenewSwAsset(0);
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        if (ViewState["type"].ToString() == "n")
        {
            Response.Redirect("~/Admin/ViewSwDetails.aspx");
        }
        if (ViewState["type"].ToString() == "rn")
        {
            Utility.SetDDLValue(ddl_Vendor, "0");
            txt_NoOfLicense.Text = string.Empty;
            txt_PurchDate.Text = string.Empty;
            txt_RenewDate.Text = string.Empty;
            txt_ExpDate.Text = string.Empty;
            lbtn_Add.Visible = false;
            divSwL.Visible = false;
            Response.Redirect("~/Admin/ViewSwDetails.aspx");
        }
        if (ViewState["type"].ToString() == "E")
        {
            Response.Redirect("~/Admin/ViewSwDetails.aspx");
        }
    }
    protected void lbtn_NewSw_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/Admin/SwDetails.aspx?type=n");
     
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // // Update Software Renewal
        this.updateSwAsset(0);
    }
    protected void ddl_SwType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_SwType.SelectedValue.ToString() == "Freeware")
        {
            ddl_Vendor.Enabled=false;
            txt_PurchDate.Enabled=false;
            txt_RenewDate.Enabled=false;
            txt_TotalLicense.Enabled=false;
            txt_NoOfInstall.Enabled=false;
            txt_RemLicense.Enabled=false;
            txt_NoOfLicense.Enabled=false;
            txt_ExpDate.Enabled = false;
            img_PurchDate.Src = "~/images/Calendar2.jpg";
            img_PurchDate.Attributes.Add("Disabled", "True");
            img_RenewDate.Src = "~/images/Calendar2.jpg";
            img_RenewDate.Attributes.Add("Disabled", "True");
            img_ExpDate.Src = "~/images/Calendar2.jpg";
            img_ExpDate.Attributes.Add("Disabled", "True");

            //txt_RemLicense.Attributes.Add("readonly", "true");
            //txt_NoOfLicense.Attributes.Add("readonly", "true");
            //txt_ExpDate.Attributes.Add("readonly", "true");
            

        }
        else
        {
            ddl_Vendor.Enabled = true;

            txt_PurchDate.Enabled = true;
            txt_RenewDate.Enabled = true;
            //txt_TotalLicense.Enabled = true;
            txt_NoOfInstall.Enabled = true;
            //txt_RemLicense.Enabled = true;
            txt_NoOfLicense.Enabled = true;
            txt_ExpDate.Enabled = true;

            //txt_RemLicense.Attributes.Add("readonly", "false");
            //txt_NoOfLicense.Attributes.Add("readonly", "false");
            //txt_ExpDate.Attributes.Add("readonly", "false");

            img_PurchDate.Src = "~/images/Calendar1.jpg";
            //img_PurchDate.Attributes.Add("Disabled", "false");
            img_PurchDate.Disabled = false;
            img_RenewDate.Src = "~/images/Calendar1.jpg";
            //img_RenewDate.Attributes.Add("Disabled", "false");
            img_RenewDate.Disabled = false;
            img_ExpDate.Src = "~/images/Calendar1.jpg";
            //img_ExpDate.Attributes.Add("Disabled", "false");
            img_ExpDate.Disabled = false;
            //txt_RemLicense.Attributes.Add("readonly", "false");
            //txt_ExpDate.Attributes.Add("readonly", "false");
        }
    }
    //protected void CV_RenewDate_ServerValidate(object source, ServerValidateEventArgs args)
    //{
    //    DateTime PurchDate = Cls_ValidateDate.Retrive_Date(txt_PurchDate.Text, "dd/MM/yyyy");
    //    DateTime RenewDate = Cls_ValidateDate.Retrive_Date(txt_RenewDate.Text, "dd/MM/yyyy");
    //    DateTime ExpiryDate = Cls_ValidateDate.Retrive_Date(txt_ExpDate.Text, "dd/MM/yyyy");
    //    if (RenewDate.CompareTo(PurchDate) < 0)
    //    {
    //        args.IsValid = false;
    //        CV_RenewDate.ErrorMessage = "Renew  date should be greater than Purchase date";
    //    }
    //    else if (RenewDate.CompareTo(ExpiryDate) > 0)
    //    {
    //        args.IsValid = false;
    //        CV_RenewDate.ErrorMessage = "Renew date should be less than Expiry date";
    //    }
    //    else
    //    {
    //        args.IsValid = true;
    //    }
    //}
}
