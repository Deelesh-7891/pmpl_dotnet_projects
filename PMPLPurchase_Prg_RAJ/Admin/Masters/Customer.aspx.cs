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
using System.Drawing;

public partial class Admin_Masters_Customer : System.Web.UI.Page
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
            WaterMark();
            this.SetUserAuthentication();
            lbtn_DeleteCustomer.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            fldSetSearch.Visible = false;
            ViewState["SortField"] = "SuppCode";
            ViewState["SortDir"] = "ASC";
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void WaterMark()
    {
        txt_ContPer1.Text = "FIRST NAME";
        txt_ContPer1_MName.Text = "MIDDLE NAME";
        txt_ContPer1_LName.Text = "LAST NAME";

        txt_ContPer2.Text = "FIRST NAME";
        txt_ContPer2_MName.Text = "MIDDLE NAME";
        txt_ContPer2_LName.Text = "LAST NAME";

        txt_ContPer1.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_ContPer1.Attributes.Add("onblur", "WatermarkBlur(this, 'F');");
        txt_ContPer1_MName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_ContPer1_MName.Attributes.Add("onblur", "WatermarkBlur(this,'M');");
        txt_ContPer1_LName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_ContPer1_LName.Attributes.Add("onblur", "WatermarkBlur(this,'L');");

        txt_ContPer2.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_ContPer2.Attributes.Add("onblur", "WatermarkBlur(this, 'F');");
        txt_ContPer2_MName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_ContPer2_MName.Attributes.Add("onblur", "WatermarkBlur(this,'M');");
        txt_ContPer2_LName.Attributes.Add("onfocus", "WatermarkFocus(this);");
        txt_ContPer2_LName.Attributes.Add("onblur", "WatermarkBlur(this,'L');");
    }
    private void DeleteCustomer(int sid)
    {
        //Hashtable ht = new Hashtable();
        //ht.Add("sid", reqstId);
        int result = CustomerDB.DeleteCustomer(sid);
        if (result >0)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = Color.Green;
            lbl_Msg.Text = "Customer Deleted";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Customer not Deleted";
        }
    }
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiCustomer);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                //lbtn_NewSupplier.Visible = false;
                //lbtn_DeleteCustomer.Visible = false;
                btnfalse.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                //lbtn_NewSupplier.Visible = true;
                //lbtn_DeleteCustomer.Visible = true;
                btnfalse.Visible = true;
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
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<Customer> supplierlist = new List<Customer>();
        CustomerComponent objsupp = new CustomerComponent();
        supplierlist = objsupp.GetCustomerData();        
        supplierlist.Sort(new CustomerComparer(sortExpression));
        gv_Supplier.DataSource = supplierlist;
        gv_Supplier.DataBind();
        if (gv_Supplier.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Supplier.Visible = false;
        }
        else
        {
            gv_Supplier.Visible = true;
        }
    }
    private void bindGridView(string ccode,string cname)
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<Customer> supplierlist = new List<Customer>();
        CustomerComponent objsupp = new CustomerComponent();
        supplierlist = objsupp.GetCustomerData(ccode,cname);
        supplierlist.Sort(new CustomerComparer(sortExpression));
        gv_Supplier.DataSource = supplierlist;
        gv_Supplier.DataBind();
        if (gv_Supplier.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Supplier.Visible = false;
        }
        else
        {
            gv_Supplier.Visible = true;
        }
    }
    private void clearData()
    {
        txt_SuppCode.Text = string.Empty;
        txt_SuppName.Text = string.Empty;
        txt_Address.Text = string.Empty;
        txt_OthAdd.Text = string.Empty;
        txt_Panno.Text = string.Empty;
        txt_STNo.Text = string.Empty;
        txt_Tinno.Text = string.Empty;

        txt_ContPer1.Text = string.Empty;
        txt_ContPer1_MName.Text = string.Empty;
        txt_ContPer1_LName.Text = string.Empty;
        txt_ContPer2.Text = string.Empty;
        txt_ContPer2_MName.Text = string.Empty;
        txt_ContPer2_LName.Text = string.Empty;
        txt_Mobile1.Text = string.Empty;
        txt_Mobile2.Text = string.Empty;
        txt_Landline1.Text = string.Empty;
        txt_Landline2.Text = string.Empty;
        txt_EmailID1.Text = string.Empty;
        txt_EmailID2.Text = string.Empty;

        lbtn_Add.Enabled = true;
        lbtn_Update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["SuppID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["SuppID"] = null;
        }
    }    
    private void addupdateSupplier(int suppid)
    {
        Customer objsupp = new Customer();
        objsupp.SuppID = suppid;
        objsupp.SuppCode = txt_SuppCode.Text.Trim().ToUpper();
        objsupp.SuppName = txt_SuppName.Text.Trim().ToUpper();
        objsupp.Address = txt_Address.Text.Trim().ToUpper();
        objsupp.OthAdd = txt_OthAdd.Text.Trim().ToUpper();
        objsupp.PANNo = txt_Panno.Text.Trim().ToUpper();
        objsupp.STNo = txt_STNo.Text.Trim().ToUpper();
        objsupp.TINNo = txt_Tinno.Text.Trim().ToUpper();
        //--contact 1---
        if(txt_ContPer1.Text!="FIRST NAME")
            objsupp.ContPerson1 = txt_ContPer1.Text.Trim().ToUpper();
        else
            objsupp.ContPerson1 = string.Empty;

        if (txt_ContPer1_MName.Text != "MIDDLE NAME")
            objsupp.Person1MN = txt_ContPer1_MName.Text.Trim().ToUpper();
        else
            objsupp.Person1MN = string.Empty;

        if (txt_ContPer1_LName.Text != "LAST NAME")
            objsupp.Person1LN = txt_ContPer1_LName.Text.Trim().ToUpper();
        else
            objsupp.Person1LN = string.Empty;
        objsupp.Mobile1 = txt_Mobile1.Text.Trim();
        objsupp.LandLineNo1 = txt_Landline1.Text.Trim();
        objsupp.EmailID1 = txt_EmailID1.Text.Trim();
       

        //--contact 2--
        if (txt_ContPer2.Text != "FIRST NAME")
            objsupp.ContPerson2 = txt_ContPer2.Text.Trim().ToUpper();
        else
            objsupp.ContPerson2 = string.Empty;

        if (txt_ContPer2_MName.Text != "MIDDLE NAME")
            objsupp.Person2MN = txt_ContPer2_MName.Text.Trim().ToUpper();
        else
            objsupp.Person2MN = string.Empty;

        if (txt_ContPer2_LName.Text != "LAST NAME")
            objsupp.Person2LN = txt_ContPer2_LName.Text.Trim().ToUpper();
        else
            objsupp.Person2LN = string.Empty;
       
        objsupp.Mobile2 = txt_Mobile2.Text.Trim();
        objsupp.LandLineNo2 = txt_Landline2.Text.Trim();
        objsupp.EmailID2 = txt_EmailID2.Text.Trim(); 
        
        //-----
        objsupp.TransBy = myProfile.UserID;
        CustomerComponent objsuppComp = new CustomerComponent();
        int result = objsuppComp.AddUpdateCustomer(objsupp);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (suppid == 0)               
                lbl_Msg.Text = "Customer added successfully.";
            else
                lbl_Msg.Text = "Customer updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Customer Code already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Customer not added/updated!";
        }
    }
    //private void changeStatus(int suppid, int status, int transby)
    //{
    //    Hashtable ht = new Hashtable();
    //    ht.Add("suppID", suppid);
    //    ht.Add("transby", transby);
    //    ht.Add("status", status);

    //    int result = CustomerComponent.SetCustomerStatus(ht);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "Customer Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Customer Deactivated Successfully.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Customer not activated/deactivated";
    //    }
    //}
    #endregion

    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Supplier
        this.addupdateSupplier(0);
    }
    protected void lbtn_Update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["SuppID"] != null)
        {
            // Update Supplier
            int suppid = Convert.ToInt32(ViewState["SuppID"].ToString());
            this.addupdateSupplier(suppid);
        }
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_NewSupplier_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        fldSetSearch.Visible = false;
        ld.InnerHtml = "Add Customer";
        this.clearData();
        WaterMark();
    }

    //protected void gv_Supplier_RowCreated(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        e.Row.Cells[18].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
    //        //e.Row.Cells[19].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
    //    }
    //    if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
    //    {
    //        e.Row.Cells[1].Visible = false;
    //        e.Row.Cells[12].Visible = false;
    //        e.Row.Cells[13].Visible = false;
    //        e.Row.Cells[14].Visible = false;
    //        e.Row.Cells[15].Visible = false;
    //        e.Row.Cells[16].Visible = false;
    //        e.Row.Cells[19].Visible = false;
    //        e.Row.Cells[20].Visible = false;
    //        e.Row.Cells[21].Visible = false;
    //        e.Row.Cells[22].Visible = false;
    //        e.Row.Cells[23].Visible = false;
    //        e.Row.Cells[24].Visible = false;
    //    }
    //}
    //protected void gv_Supplier_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if ((e.Row.RowType == DataControlRowType.Header))
    //    {
    //        //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
    //        CheckBox chk = (CheckBox)e.Row.FindControl("chk");
    //        if (chk != null)
    //            chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
    //    }
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
    //        if (e.Row.Cells[16].Text == "0")
    //        {
    //            e.Row.Cells[17].Enabled = false;
    //            e.Row.Cells[18].Visible = false;
    //            //e.Row.Cells[19].Visible = true;
    //            e.Row.ForeColor = System.Drawing.Color.Gray;
    //        }
    //        else
    //        {
    //            e.Row.Cells[17].Enabled = true;
    //            e.Row.Cells[18].Visible = true;
    //            //e.Row.Cells[19].Visible = false;
    //        }
    //    }
    //    if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
    //    {
    //        if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
    //        {
    //            e.Row.Cells[17].Visible = false;
    //            e.Row.Cells[18].Visible = false;
    //            //e.Row.Cells[19].Visible = false;
    //        }
    //    }
    //}
    //protected void gv_Supplier_Sorting(object sender, GridViewSortEventArgs e)
    //{
    //    if (e.SortExpression == ViewState["SortField"].ToString())
    //    {
    //        switch (ViewState["SortDir"].ToString())
    //        {
    //            case "ASC":
    //                ViewState["SortDir"] = "DESC";
    //                break;
    //            case "DESC":
    //                ViewState["SortDir"] = "ASC";
    //                break;
    //        }
    //    }
    //    else
    //    {
    //        ViewState["SortField"] = e.SortExpression;
    //        ViewState["SortDir"] = "ASC";
    //    }
    //    this.bindGridView();
    //}
    //protected void gv_Supplier_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    lbl_Msg.Text = string.Empty;
    //    fldSetAddUpdate.Visible = true;
    //    ld.InnerHtml = "Edit Customer";
    //    ViewState["SuppID"] = gv_Supplier.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_SuppCode.Text = gv_Supplier.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_SuppName.Text = gv_Supplier.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_Address.Text = gv_Supplier.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_Tinno.Text = gv_Supplier.SelectedRow.Cells[5].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_Panno.Text = gv_Supplier.SelectedRow.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_STNo.Text = gv_Supplier.SelectedRow.Cells[7].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

    //    txt_ContPer1.Text = gv_Supplier.SelectedRow.Cells[8].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        
    //    txt_Mobile1.Text = gv_Supplier.SelectedRow.Cells[9].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_Landline1.Text = gv_Supplier.SelectedRow.Cells[10].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_EmailID1.Text = gv_Supplier.SelectedRow.Cells[11].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

    //    txt_ContPer2.Text = gv_Supplier.SelectedRow.Cells[12].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

    //    txt_Mobile2.Text = gv_Supplier.SelectedRow.Cells[13].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_Landline2.Text = gv_Supplier.SelectedRow.Cells[14].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_EmailID2.Text = gv_Supplier.SelectedRow.Cells[15].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_OthAdd.Text = gv_Supplier.SelectedRow.Cells[20].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_ContPer1_MName.Text = gv_Supplier.SelectedRow.Cells[21].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_ContPer1_LName.Text = gv_Supplier.SelectedRow.Cells[22].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_ContPer2_MName.Text = gv_Supplier.SelectedRow.Cells[23].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
    //    txt_ContPer2_LName.Text = gv_Supplier.SelectedRow.Cells[24].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

    //    lbtn_Add.Enabled = false;
    //    lbtn_Update.Enabled = true;
    //}
    //protected void gv_Supplier_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    gv_Supplier.PageIndex = e.NewPageIndex;
    //    this.bindGridView();
    //}
    //protected void gv_Supplier_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //    this.clearData();
    //    fldSetAddUpdate.Visible = false;
    //    //
    //    int suppid = Convert.ToInt32(gv_Supplier.DataKeys[e.RowIndex].Value);
    //    DeleteCustomer(suppid);
    //    //int status = Convert.ToInt32(gv_Supplier.Rows[e.RowIndex].Cells[16].Text.Trim());
    //    //int transby = myProfile.UserID;
    //    //if (status == 0)
    //    //    status = 1;
    //    //else if (status == 1)
    //    //    status = 0;
    //    //
    //    //this.changeStatus(suppid, status, transby); 
    //}
    protected void lbtn_DeleteCustomer_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Supplier.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }
        try
        {
            #region Remove Customer
            int j = 0;
            Customer[] objCustomer = new Customer[arrSelectedValues.Count];
            for (int r = 0; r < gv_Supplier.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Supplier.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objCustomer[j] = new Customer();
                    objCustomer[j].SuppID = Convert.ToInt32(gv_Supplier.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = CustomerDB.RemoveCustomer(objCustomer);
                if (ht != null)
                {
                    int count_delete = Convert.ToInt32(ht["count_delete"].ToString());
                    int count_Inuse = Convert.ToInt32(ht["count_Inuse"].ToString());
                    if (count_delete == 0 && count_Inuse == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Records Not Deleted !');", true);
                        return;
                    }
                    else
                    {
                        string msg = string.Empty;
                        if (count_delete >= 0)
                        {
                            msg = count_delete + " Records Deleted";
                        }
                        if (count_Inuse >= 0)
                        {
                            msg += " and " + count_Inuse + " Records are in Use";
                        }
                        string alertmsg = "alert('" + msg + "');";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);

                        bindGridView();
                        return;

                        //lbl_Msg.Text = msg;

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
    protected void gv_Supplier_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        gv_Supplier.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void gv_Supplier_RowCreated1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[18].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[19].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[12].Visible = false;
            e.Row.Cells[13].Visible = false;
            e.Row.Cells[14].Visible = false;
            e.Row.Cells[15].Visible = false;
            e.Row.Cells[16].Visible = false;
            e.Row.Cells[17].Visible = false;
            e.Row.Cells[18].Visible = false;
            e.Row.Cells[19].Visible = false;
            e.Row.Cells[20].Visible = false;
            e.Row.Cells[21].Visible = false;
            e.Row.Cells[22].Visible = false;
            e.Row.Cells[23].Visible = false;
            e.Row.Cells[24].Visible = false;
            e.Row.Cells[25].Visible = false;
            e.Row.Cells[26].Visible = false;
        }
    }
    protected void gv_Supplier_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    //if (e.Row.Cells[16].Text == "0")
        //    //{
        //    //    e.Row.Cells[17].Enabled = false;
        //    //    e.Row.Cells[18].Visible = false;
        //    //    //e.Row.Cells[19].Visible = true;
        //    //    e.Row.ForeColor = System.Drawing.Color.Gray;
        //    //}
        //    //else
        //    //{
        //    //    e.Row.Cells[17].Enabled = true;
        //    //    e.Row.Cells[18].Visible = true;
        //    //    //e.Row.Cells[19].Visible = false;
        //    //}
        //}
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            //if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            //{
            //    e.Row.Cells[17].Visible = false;
            //    e.Row.Cells[18].Visible = false;
            //    //e.Row.Cells[19].Visible = false;
            //}
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            LinkButton hlnk_ccode = (LinkButton)e.Row.Cells[2].FindControl("lnk_SuppCode");
            if (hlnk_ccode != null)
            {
                if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
                {
                    //lbtn_NewUser.Visible = false;
                    //lbtn_DeleteUser.Visible = false;
                    hlnk_ccode.Enabled = false;
                }
                else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
                {
                    //lbtn_NewUser.Visible = true;
                    //lbtn_DeleteUser.Visible = true;
                    hlnk_ccode.Enabled = true;
                }
            }

            ViewState["Data1"] = e.Row.Cells[1].Text;
            ViewState["Data2"] = e.Row.Cells[2].Text;
            ViewState["Data3"] = e.Row.Cells[3].Text;
            ViewState["Data4"] = e.Row.Cells[4].Text;
            ViewState["Data5"] = e.Row.Cells[5].Text;
            ViewState["Data6"] = e.Row.Cells[6].Text;
            ViewState["Data7"] = e.Row.Cells[7].Text;
            ViewState["Data8"] = e.Row.Cells[8].Text;
            ViewState["Data9"] = e.Row.Cells[9].Text;
            ViewState["Data10"] = e.Row.Cells[10].Text;
            ViewState["Data11"] = e.Row.Cells[11].Text;
            ViewState["Data12"] = e.Row.Cells[12].Text;
            ViewState["Data13"] = e.Row.Cells[13].Text;
            ViewState["Data14"] = e.Row.Cells[14].Text;
            ViewState["Data15"] = e.Row.Cells[15].Text;
            ViewState["Data16"] = e.Row.Cells[16].Text;
            if (e.Row.Cells[1].Text.Length >= 10)
            {
                e.Row.Cells[1].Text = e.Row.Cells[1].Text.Substring(0);
                e.Row.Cells[1].ToolTip = ViewState["Data1"].ToString();
            }
            if (e.Row.Cells[2].Text.Length >= 10)
            {
                e.Row.Cells[2].Text = e.Row.Cells[2].Text.Substring(0);
                e.Row.Cells[2].ToolTip = ViewState["Data2"].ToString();
            }
            if (e.Row.Cells[3].Text.Length >= 10)
            {
                e.Row.Cells[3].Text = e.Row.Cells[3].Text.Substring(0);
                e.Row.Cells[3].ToolTip = ViewState["Data3"].ToString();
            }
            if (e.Row.Cells[4].Text.Length >= 10)
            {
                e.Row.Cells[4].Text = e.Row.Cells[4].Text.Substring(0);
                e.Row.Cells[4].ToolTip = ViewState["Data4"].ToString();
            }
            if (e.Row.Cells[5].Text.Length >= 10)
            {
                e.Row.Cells[5].Text = e.Row.Cells[5].Text.Substring(0);
                e.Row.Cells[5].ToolTip = ViewState["Data5"].ToString();
            }
            if (e.Row.Cells[6].Text.Length >= 10)
            {
                e.Row.Cells[6].Text = e.Row.Cells[6].Text.Substring(0);
                e.Row.Cells[6].ToolTip = ViewState["Data6"].ToString();
            }
            if (e.Row.Cells[7].Text.Length >= 10)
            {
                e.Row.Cells[7].Text = e.Row.Cells[7].Text.Substring(0);
                e.Row.Cells[7].ToolTip = ViewState["Data7"].ToString();
            }
            if (e.Row.Cells[8].Text.Length >= 10)
            {
                e.Row.Cells[8].Text = e.Row.Cells[8].Text.Substring(0);
                e.Row.Cells[8].ToolTip = ViewState["Data8"].ToString();
            }
            if (e.Row.Cells[9].Text.Length >= 10)
            {
                e.Row.Cells[9].Text = e.Row.Cells[9].Text.Substring(0);
                e.Row.Cells[9].ToolTip = ViewState["Data9"].ToString();
            }
            if (e.Row.Cells[10].Text.Length >= 10)
            {
                e.Row.Cells[10].Text = e.Row.Cells[10].Text.Substring(0);
                e.Row.Cells[10].ToolTip = ViewState["Data10"].ToString();
            }
            if (e.Row.Cells[11].Text.Length >= 10)
            {
                e.Row.Cells[11].Text = e.Row.Cells[11].Text.Substring(0);
                e.Row.Cells[11].ToolTip = ViewState["Data11"].ToString();
            }
            if (e.Row.Cells[12].Text.Length >= 10)
            {
                e.Row.Cells[12].Text = e.Row.Cells[12].Text.Substring(0);
                e.Row.Cells[12].ToolTip = ViewState["Data12"].ToString();
            }
            if (e.Row.Cells[13].Text.Length >= 10)
            {
                e.Row.Cells[13].Text = e.Row.Cells[13].Text.Substring(0);
                e.Row.Cells[13].ToolTip = ViewState["Data13"].ToString();
            }
            if (e.Row.Cells[14].Text.Length >= 10)
            {
                e.Row.Cells[14].Text = e.Row.Cells[14].Text.Substring(0);
                e.Row.Cells[14].ToolTip = ViewState["Data14"].ToString();
            }
            if (e.Row.Cells[15].Text.Length >= 10)
            {
                e.Row.Cells[15].Text = e.Row.Cells[15].Text.Substring(0);
                e.Row.Cells[15].ToolTip = ViewState["Data15"].ToString();
            }
            if (e.Row.Cells[16].Text.Length >= 10)
            {
                e.Row.Cells[16].Text = e.Row.Cells[16].Text.Substring(0);
                e.Row.Cells[16].ToolTip = ViewState["Data16"].ToString();
            }
        }
    }
    protected void gv_Supplier_RowDeleting1(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int suppid = Convert.ToInt32(gv_Supplier.DataKeys[e.RowIndex].Value);
        DeleteCustomer(suppid);
        //int status = Convert.ToInt32(gv_Supplier.Rows[e.RowIndex].Cells[16].Text.Trim());
        //int transby = myProfile.UserID;
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        //
        //this.changeStatus(suppid, status, transby); 
    }
    protected void gv_Supplier_SelectedIndexChanged1(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        fldSetSearch.Visible = false;
        ld.InnerHtml = "Edit Customer";
        ViewState["SuppID"] = gv_Supplier.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_SuppCode.Text = gv_Supplier.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_SuppName.Text = gv_Supplier.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Address.Text = gv_Supplier.SelectedRow.Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Tinno.Text = gv_Supplier.SelectedRow.Cells[5].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Panno.Text = gv_Supplier.SelectedRow.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_STNo.Text = gv_Supplier.SelectedRow.Cells[7].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

        txt_ContPer1.Text = gv_Supplier.SelectedRow.Cells[25].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

        txt_Mobile1.Text = gv_Supplier.SelectedRow.Cells[9].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Landline1.Text = gv_Supplier.SelectedRow.Cells[10].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_EmailID1.Text = gv_Supplier.SelectedRow.Cells[11].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

        txt_ContPer2.Text = gv_Supplier.SelectedRow.Cells[26].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

        txt_Mobile2.Text = gv_Supplier.SelectedRow.Cells[13].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_Landline2.Text = gv_Supplier.SelectedRow.Cells[14].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_EmailID2.Text = gv_Supplier.SelectedRow.Cells[15].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_OthAdd.Text = gv_Supplier.SelectedRow.Cells[20].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_ContPer1_MName.Text = gv_Supplier.SelectedRow.Cells[21].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_ContPer1_LName.Text = gv_Supplier.SelectedRow.Cells[22].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_ContPer2_MName.Text = gv_Supplier.SelectedRow.Cells[23].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_ContPer2_LName.Text = gv_Supplier.SelectedRow.Cells[24].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

        lbtn_Add.Enabled = false;
        lbtn_Update.Enabled = true;
        txt_SuppCode.Focus();
    }
    protected void gv_Supplier_Sorting1(object sender, GridViewSortEventArgs e)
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
    protected void lbtn_SearchCustomer_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = false;
        fldSetSearch.Visible = true;
        txt_SearchCode.Text = string.Empty;
        txt_SearchName.Text = string.Empty;
    }
    protected void lbtn_Search_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        string code=txt_SearchCode.Text.Trim().ToUpper();
        string name = txt_SearchName.Text.Trim().ToUpper();
        bindGridView(code, name);
    }
    protected void lbtn_SearchCancel_Click(object sender, EventArgs e)
    {
        txt_SearchCode.Text = string.Empty;
        txt_SearchName.Text = string.Empty;
        fldSetSearch.Visible = false;
        
    }
    protected void txt_SearchName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //lbl_Msg1.Text = string.Empty;
            if (txt_SearchName.Text.Trim() != string.Empty)
            {
                string[] arrVend = txt_SearchName.Text.Trim().Split('|');
                if (arrVend.Length == 2)
                {
                    txt_SearchName.Text = arrVend[0].Trim();
                    txt_SearchCode.Text = arrVend[1].Trim();
                }
                else
                {
                    txt_SearchCode.Text = string.Empty;
                }
            }
            else
            {
                txt_SearchCode.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void lnk_SuppCode_Click(object sender, EventArgs e)
    {
        LinkButton lnk_scode = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_scode.NamingContainer);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {

            lbl_Msg.Text = string.Empty;
            fldSetAddUpdate.Visible = true;
            fldSetSearch.Visible = false;
            ld.InnerHtml = "Edit Customer";
            //ViewState["SuppID"] = gv_Supplier.Rows[rowNum].Cells[1].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");//gv_Supplier.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");

            if(lnk_scode!=null)
            {
                ViewState["SuppID"] = gv_Supplier.Rows[rowNum].Cells[1].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&"); //lnk_scode.Text.Trim();
                txt_SuppCode.Text =lnk_scode.Text.Trim();
            }
            txt_SuppName.Text = gv_Supplier.Rows[rowNum].Cells[3].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Address.Text = gv_Supplier.Rows[rowNum].Cells[4].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Tinno.Text = gv_Supplier.Rows[rowNum].Cells[5].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Panno.Text = gv_Supplier.Rows[rowNum].Cells[6].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_STNo.Text = gv_Supplier.Rows[rowNum].Cells[7].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_ContPer1.Text = gv_Supplier.Rows[rowNum].Cells[25].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Mobile1.Text = gv_Supplier.Rows[rowNum].Cells[9].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Landline1.Text = gv_Supplier.Rows[rowNum].Cells[10].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_EmailID1.Text = gv_Supplier.Rows[rowNum].Cells[11].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_ContPer2.Text = gv_Supplier.Rows[rowNum].Cells[26].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Mobile2.Text = gv_Supplier.Rows[rowNum].Cells[13].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_Landline2.Text = gv_Supplier.Rows[rowNum].Cells[14].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_EmailID2.Text = gv_Supplier.Rows[rowNum].Cells[15].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_OthAdd.Text = gv_Supplier.Rows[rowNum].Cells[20].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_ContPer1_MName.Text = gv_Supplier.Rows[rowNum].Cells[21].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_ContPer1_LName.Text = gv_Supplier.Rows[rowNum].Cells[22].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_ContPer2_MName.Text = gv_Supplier.Rows[rowNum].Cells[23].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_ContPer2_LName.Text = gv_Supplier.Rows[rowNum].Cells[24].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            

            lbtn_Add.Enabled = false;
            lbtn_Update.Enabled = true;
        }
    }
}
