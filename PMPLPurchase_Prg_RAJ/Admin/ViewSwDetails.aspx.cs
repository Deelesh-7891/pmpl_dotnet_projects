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

public partial class Admin_ViewSwDetails : System.Web.UI.Page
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
        //img_RenDateFrom.Attributes.Add("onclick", "displayCalendar(" + txt_RenewDateFrom.ClientID + ",'dd/mm/yyyy'," + txt_RenewDateFrom.ClientID + ")");
        //img_RenDateTo.Attributes.Add("onclick", "displayCalendar(" + txt_RenewDateTo.ClientID + ",'dd/mm/yyyy'," + txt_RenewDateTo.ClientID + ")");
        txt_RenewDateFrom.Attributes.Add("readonly", "true");
        txt_RenewDateTo.Attributes.Add("readonly", "true");

        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            //lbtn_Delete.Attributes.Add("onclick", "javascript:return confirm('Do you want to delete the selected software details?');");
            clsDropDownList.FillDDL(ddl_prodName, "SwAssetMaster", "ProdID", "ProdName");
            clsDropDownList.FillDDL(ddl_Vendor, "VendorMaster", "VendID", "VendName");
            this.GetSwAssetData();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiViewSwDetails);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_New.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_New.Visible = true;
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
    private void GetSwAssetData()
    {
        //string queryString = "SELECT Distinct ProdID,ProdName,ProdDesc,Version,SwType,No_License,No_Installation,Status FROM Vw_SwDetails";
        string queryString = "select SWA.ProdID,SWA.ProdName,SWA.ProdDesc,SWA.Version,SWA.SwType,SWA.No_License as TotalNo_License,SWA.No_Installation,SWA.Status,SWL.VendID,"
                            + " SWL.PurchDate,SWL.No_License,SWL.ExpDate,SWL.RenewDate"
                            + " from SwAssetMaster SWA INNER JOIN  SwLicenseDetails SWL ON SWA.ProdID=SWL.ProdID where 1=1";
        //bool cond = false;
        if (ddl_prodName.SelectedIndex > 0)
        {
            queryString += " AND SWA.ProdID=" + ddl_prodName.SelectedValue;
            //cond = true;
        }
        if (ddl_Vendor.SelectedIndex > 0)
        {
           queryString += " AND SWL.VendID=(select VendID From VendorMaster where VendID= " + ddl_Vendor.SelectedValue + ")";
        }
        if (txt_RenewDateFrom.Text != string.Empty)
        {
            //if (cond)
            //{
            queryString += " AND SWL.RenewDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_RenewDateFrom.Text) + "'";
            //}
            //else
            //{
            //    queryString += " WHERE RenewDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_RenewDateFrom.Text) + "'";
            //    cond = true;
            //}
        }
        if (txt_RenewDateTo.Text != string.Empty)
        {
            //if (cond)
            //{
            queryString += " AND SWL.RenewDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_RenewDateTo.Text) + "'";
            //}
            //else
            //{
            //    queryString += " WHERE RenewDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_RenewDateTo.Text) + "'";
            //    cond = true;
            //}
        }
        if (ddl_SwCate.SelectedIndex > 0)
        {
            //if (cond)
            //{
            queryString += " AND SWA.SwType='" + ddl_SwCate.SelectedValue + "'";
            //}
            //else
            //{
            //    queryString += " WHERE SwType='" + ddl_SwCate.SelectedValue + "'";
            //    cond = true;
            //}
        }
        if (chk_ExpItem.Checked)
        {
            //if (cond)
            //{
            queryString += " AND SWL.ExpDate<=Getdate()";
            //}
            //else
            //{
            //    queryString += " WHERE ExpDate<=Getdate()";
            //    cond = true;
            //}
        }
        //
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        // Bind gridview
        if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
        {
            // Bind gridview
            gv_ViewSwDetails.DataSource = dataSet;
            ViewState["BindGrid"] = dataSet;
            gv_ViewSwDetails.DataBind();
            lbl_Msg.Text = string.Empty;
            
        }
        else
        {
            gv_ViewSwDetails.DataSource = dataSet;
            gv_ViewSwDetails.DataBind();
            lbl_Msg.Text = "No Record Found!";
        }
    }
    private void changeStatus(int prodId, int status)
    {
        SwAsset objSW = new SwAsset();
        objSW.ProdID = prodId;
        objSW.Status = status;
        objSW.TransBy = myProfile.UserID;

        SwAssetComponent objSwAsset = new SwAssetComponent();
        int result =objSwAsset.Status_SWAsset(objSW);
        if (result == 1)
        {
            this.GetSwAssetData();
            if (status == 1)
                lbl_Msg.Text = "SwAsset Activated";
            else if (status == 0)
                lbl_Msg.Text = "SwAsset Deactivated";
        }        
        else
        {
            lbl_Msg.Text = "SwAsset not activated/deactivated";
        }
    }
    #endregion

    protected void lbtn_Delete_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_ViewSwDetails.GetSelectedItems("chk_Select");
         if (arrSelectedValues == null || arrSelectedValues.Count == 0)
         {
             lbl_Msg.Text = "No row selected to delete request";
             return;
         }
         //
         int result = 0;
         foreach (GridViewRow row in gv_ViewSwDetails.Rows)
         {
             CheckBox checkbox = (CheckBox)row.FindControl("chk_Select");
             //Check if the checkbox is checked.
             if (checkbox.Checked)
             {
                 //
                 string prodId = gv_ViewSwDetails.DataKeys[row.RowIndex].Value.ToString();
                 //result += SwAssetDB.DeleteSoftware(prodId);
             }
         }
         if (result == arrSelectedValues.Count)
         {
             this.GetSwAssetData();
             lbl_Msg.Text = "Selected Request(s) Deleted Successfully.";
         }
    }
    protected void lbtn_Search_Click(object sender, EventArgs e)
    {
        this.GetSwAssetData();
        if (CV_RenewDateTo.ErrorMessage != string.Empty)
        {
            lbl_Msg.Text = string.Empty;
        }
    }
    protected void lbtn_New_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/SwDetails.aspx?type=n");
    }
    protected void gv_ViewSwDetails_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[11].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            e.Row.Cells[12].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[12].Visible =false;
        }
    }
    protected void gv_ViewSwDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {        
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[5].Text == "Licensed")
                e.Row.Cells[8].Enabled = true;
            else
                e.Row.Cells[8].Enabled = false;           
            if (e.Row.Cells[8].Text == "0")
            {
                e.Row.Cells[9].Enabled = false;
                e.Row.Cells[11].Visible = false;
                e.Row.Cells[12].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[9].Enabled = true;
                e.Row.Cells[11].Visible = true;
                e.Row.Cells[12].Visible = false;
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;
                e.Row.Cells[11].Visible = false;
                e.Row.Cells[12].Visible = false;
            }
        }
    }
    protected void gv_ViewSwDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {   
        int prodId = Convert.ToInt32(gv_ViewSwDetails.DataKeys[e.RowIndex].Value);
        int status = Convert.ToInt32(gv_ViewSwDetails.Rows[e.RowIndex].Cells[8].Text.Trim());       
        if (status == 0)
            status = 1;
        else if (status == 1)
            status = 0;
        //
        this.changeStatus(prodId, status); 
    }

    protected void CV_RenewDateTo_ServerValidate(object source, ServerValidateEventArgs args)
    {
        DateTime startdate = Cls_ValidateDate.Retrive_Date(txt_RenewDateFrom.Text, "dd/MM/yyyy");
        DateTime enddate = Cls_ValidateDate.Retrive_Date(txt_RenewDateTo.Text, "dd/MM/yyyy");
        if (enddate.CompareTo(startdate) < 0)
        {
            args.IsValid = false;           
           CV_RenewDateTo.ErrorMessage = "Renew To date should be greater than Renew From  date";
           lbl_Msg.Text = string.Empty;
        }       
        else
        {
            args.IsValid = true;
        }
    }
}
   

