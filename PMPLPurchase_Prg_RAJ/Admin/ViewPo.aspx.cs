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
using System.Text;

public partial class Admin_ViewPo : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase)
        {
            //Response.Redirect("~/Login.aspx");
            Response.Write("This page is not allowed to view.");
            Response.End();
        }
        img_DateFrom.Attributes.Add("onclick", "displayCalendar(" + txt_FromDate.ClientID + ",'dd/mm/yyyy'," + txt_FromDate.ClientID + ")");
        img_DateTo.Attributes.Add("onclick", "displayCalendar(" + txt_ToDate.ClientID + ",'dd/mm/yyyy'," + txt_ToDate.ClientID + ")");  
        if (!Page.IsPostBack)
        {
            //UserControl userControl = (UserControl)Page.Master.LoadControl("~/Admin/UserControls/ucAssetMenu.ascx");
            //PlaceHolder phUc = (PlaceHolder)Page.Master.FindControl("phTopLeft");
            //phUc.Controls.Clear();
            //phUc.Controls.Add(userControl);
            //
            this.SetUserAuthentication();
            txt_FromDate.Attributes.Add("readonly", "true");
            txt_ToDate.Attributes.Add("readonly", "true");
            ViewState["SortField"] = "CreatedON ";
            ViewState["SortDir"] = "DESC";
            ddl_Status.Items.Clear();
            ddl_Status.Items.Add(new ListItem("New", "New"));
            ddl_Status.Items.Add(new ListItem("Open", "Open"));
            ddl_Status.Items.Add(new ListItem("Close", "Close"));
            ddl_Status.Items.Insert(0, new ListItem("---- Select ----", "0"));
            Utility.SetDDLValue(ddl_Status, "New");
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            this.bindGridView();
            this.txt_PONo.Focus();
        }
    }

    #region Metohds Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiViewPO);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_NewPo.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {

                lbtn_NewPo.Visible = true;

                #region Commented By: Prince Sharma; on Date : 22/11/11; Reason: page authorization according to permision defined

                //if (myProfile.RoleID == Constants.rolePurchase)
                //{
                //    lbtn_NewPo.Visible = false;
                //}
                //else if (myProfile.RoleID == Constants.roleAdmin)
                //{
                //    lbtn_NewPo.Visible = true;
                //}
                //else
                //{
                //    lbtn_NewPo.Visible = false;
                //}
                #endregion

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
    public void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        bool bCond = false;
        StringBuilder sbCond = new StringBuilder();
        if (txt_PONo.Text.Trim() != string.Empty)
        {
            sbCond.Append(" WHERE PO.PONo='" + txt_PONo.Text.Trim()+"'");
            bCond = true;
        }
        if (ddl_Status.SelectedValue.ToString() != "0")
        {
            if (bCond)
            {
                sbCond.Append(" AND PO.PoStatus='" + ddl_Status.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE PO.PoStatus='" + ddl_Status.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_Location.SelectedIndex != 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND PO.LocID='" + ddl_Location.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE PO.LocID='" + ddl_Location.SelectedValue + "'");
                bCond = true;
            }
        }
        if (txt_FromDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND PO.DeliveryDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE PO.DeliveryDate>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        if (txt_ToDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND PO.DeliveryDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE PO.DeliveryDate<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        if (txt_VendName.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND PO.Vendorname='" + txt_VendName.Text.Trim() + "'");
            }
            else
            {
                sbCond.Append(" WHERE PO.Vendorname='" + txt_VendName.Text.Trim() + "'");
                bCond = true;
            }
        }
        sbCond.Append(" ORDER BY " + sortExpression);
        DataSet ds = new DataSet();
        ds = POHeaderComponent.GetPOrderdata(sbCond);
        gdv_PoList.DataSource = ds;
        gdv_PoList.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gdv_PoList.Visible = false;
        }
        else
        {
            gdv_PoList.Visible = true;
            lbl_Msg.Text = string.Empty;
        }
    }
    #endregion

    protected void lbtn_Go_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }
    protected void gdv_PoList_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            HyperLink hlnk = (HyperLink)e.Row.Cells[1].FindControl("hlnk_PONo");
            if (hlnk != null)
            {
                hlnk.NavigateUrl = "#";
                hlnk.Attributes.Add("OnClick", "javascript:window.open('PODetails.aspx?pono=" + hlnk.Text + "','mywindow','menubar=0,resizable=1,width=800,height=450,location=Center,scrollbars=0,titlebar=0,toolbar=0');");
                //hlnk.Attributes.Add("OnClick", "javascript:window.open('GRPODetails.aspx?grp=" + e.Row.Cells[7].Text + "','mywindow','menubar=0,resizable=0,width=800,height=450,scrollbars=0,titlebar=0,toolbar=0');");
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (myProfile.RoleID == Constants.roleEmployee)
            {
                e.Row.Cells[11].Visible = false;
            }
            else if (myProfile.RoleID == Constants.rolePurchase)
            {
                if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
                {
                    e.Row.Cells[11].Visible = false;
                }
            }

        }
    }
    protected void gdv_PoList_SelectedIndexChanged(object sender, EventArgs e)
    {
        string poNo = gdv_PoList.SelectedRow.Cells[12].Text;
        Response.Redirect("~/Admin/PurchOrder.aspx?pono=" + poNo);
    }
    protected void gdv_PoList_Sorting(object sender, GridViewSortEventArgs e)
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
        this.bindGridView();
    }
    protected void lbtn_NewPo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/PurchOrder.aspx");
    }
    protected void gdv_PoList_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[12].Visible = false;
        }
    }
    protected void txt_VendName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lbl_Msg.Text = string.Empty;
            if (txt_VendName.Text.Trim() != string.Empty)
            {
                // VendName|VendCode
                string[] arrVend = txt_VendName.Text.Trim().Split('|');
                if (arrVend.Length == 2)
                {
                    this.GetVendDetails(arrVend[1].Trim());
                    //txt_VendCode.Text = arrVend[1].Trim();
                    txt_VendName.Text = arrVend[0].Trim();
                }
                else
                {
                    //this.clearData();
                }
            }
            else
            {
                //this.clearData();
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    private void GetVendDetails(string vendCode)
    {
        VendorComponent objVendComp = new VendorComponent();
        Vendor objVend = new Vendor();
        objVend = objVendComp.GetVendorData((vendCode));
        if (objVend != null)
        {
            //txt_ContPerson.Text = objVend.ContPerson1;
            //txt_Mobile.Text = objVend.Mobile1;
            //txt_Phone.Text = objVend.LandLineNo1;
            //txt_Email.Text = objVend.EmailID1;
        }
        else
        {
           // this.clearData();
        }
    }
    protected void gdv_PoList_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        gdv_PoList.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
}
