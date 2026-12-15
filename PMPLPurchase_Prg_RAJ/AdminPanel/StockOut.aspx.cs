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
using System.Data.SqlClient;
using RMG;


public partial class Admin_Masters_ItemMaster : System.Web.UI.Page
{
    MyProfile myProfile;
    SqlConnection con = new SqlConnection();
    DB db = new DB();
    DataSet ds = new DataSet();
    DataTable tbl = new DataTable();
    SqlCommand cmd = new SqlCommand();
    SqlDataReader dr;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/AdminLogin.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        if (myProfile == null)
        {
            Response.Redirect("~/AdminLogin.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin)
        {
            Response.Redirect("~/AdminLogin.aspx");
        }
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            //   lbtn_DeleteItm.Attributes.Add("onClick", "return ConfirmDelete();");
            // fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "loc_name";
            ViewState["SortDir"] = "ASC";
            clsDropDownList.FillDDL(ddl_SourceLocation, Constants.tblALocation, "loc_id", "loc_name");
            clsDropDownList.FillDDL(ddl_DestinationLocation, Constants.tblALocation, "loc_id", "loc_name");
            clsDropDownList.FillDDL(ddl_ProductCategory, Constants.tblItemGroup, "id", "cat_name");

            ddl_SourceLocation.SelectedValue = "171";
            ddl_SourceLocation.Enabled = false;


            //clsDropDownList.FillDDL(ddl_ProductCode, Constants.tblItem, "id", "name");
            //  clsDropDownList.FillDDL(ddl_Vendor, Constants.tblPVender, "id", "name");
            // this.bindGridView();
            if (ViewState["ProductCode"] == null)
            {
                txt_remark.Enabled = true;
            }
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiItem);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                // lbtn_Item.Visible = false;
                //  lbtn_DeleteItm.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                // lbtn_Item.Visible = true;
                //  lbtn_DeleteItm.Visible = true;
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
        List<StockOut> itemlist = new List<StockOut>();
        StockOutComponent objitem = new StockOutComponent();
        itemlist = objitem.GetItemData();
        itemlist.Sort(new StockOutComparer(sortExpression));
        gv_Item.DataSource = itemlist;
        gv_Item.DataBind();
        if (gv_Item.Rows.Count == 0)
        {
            lbl_Msg.Text = "No Record Found!";
            gv_Item.Visible = false;
        }
        else
        {
            gv_Item.Visible = true;
        }
    }
    private void clearData()
    {
        txt_remark.Text = string.Empty;
        // txt_ProductName.Text = string.Empty;
        txt_issuedby.Text = string.Empty;
        //  ddl_Denomination.SelectedItem.Text = string.Empty;
        txt_receivedby.Text = string.Empty;
        Utility.SetDDLValue(ddl_SourceLocation, "0");
        Utility.SetDDLValue(ddl_DestinationLocation, "0");
        //chk_ManageBy.Checked = false;
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        txt_remark.Enabled = true;
        GrdDetail.DataSource = null;
        GrdDetail.DataBind();
        ddl_ProductCategory.SelectedIndex = 0;
        //ddl_ProductCode.SelectedIndex = 0;
        // txt_ItemNo.Text = string.Empty;
        // chk_ManageBy.Enabled = true;
        if (ViewState["stock_code"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            txt_remark.Enabled = true;
            ViewState["stock_code"] = null;
            // chk_ManageBy.Enabled = false;
        }
    }
    private void addupdateItem(string Itmcode)
    {
        StockOut objitm = new StockOut();
        objitm.Remark = txt_remark.Text.Trim();
        objitm.SourceLocation = Convert.ToInt16(ddl_SourceLocation.Text.Trim());
        objitm.DestinationLocation = Convert.ToInt16(ddl_DestinationLocation.Text.Trim());
        objitm.IssuedBy = txt_issuedby.Text.Trim();
        objitm.ReceivedBy = txt_receivedby.Text.Trim();
        // CheckBox chk = (CheckBox)gv_Item.SelectedRow.Cells[5].FindControl("chk_ManageBy"); 
        //Ratan  if (chk_ManageBy.Checked)
        // {
        // objitm.ManageBy = true;
        // }
        //  else
        {
            //  objitm.ManageBy = false;
        }
        if (ViewState["ProductCode"] == null)
        {
            objitm.TransMode = 'I';
        }
        else
        {
            objitm.TransMode = 'U';
        }
        objitm.TransBy = myProfile.UserID;
        StockOutComponent objItmComp = new StockOutComponent();
        int result = objItmComp.AddUpdateItem(objitm);
        if (result == 1)
        {
            // this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (objitm.TransMode == 'I')
                lbl_Msg.Text = "Item added successfully.";
            else
                lbl_Msg.Text = "Item updated successfully.";

            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Item Code already exists!";
        }
        else if (result == 3)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Item Name already exists!";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Item not added/updated!";
        }
    }

    //private void changeStatus(string ItmCode, string ItmGpCode, int status)
    //{
    //    Item objItem = new Item();
    //    objItem.ItemCode = ItmCode;
    //    objItem.ItemGroup = ItmGpCode;
    //    objItem.Status = status;
    //    objItem.TransBy = myProfile.UserID;

    //    ItemComponent objItemComp = new ItemComponent();
    //    int result = objItemComp.Status_Item(objItem);

    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "Item Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Item Deactivated Successfully.";
    //    }
    //    else if (result == 2)
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Item can not be activated, first activate ItemGroup.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Item not activated/deactivated";
    //    }
    //}

    private void DeleteItem(string itm)
    {
        int result = ItemDB.DeleteItem(itm);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Item Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Item already in use. Item can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Item not Deleted";
        }
    }
    #endregion

    protected void lbtn_Item_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Item";
        this.clearData();
    }
    protected void gv_Item_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[9].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            //e.Row.Cells[9].Visible = false;            
        }
    }
    protected void gv_Item_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        //    if (e.Row.Cells[6].Text == "0")
        //    {
        //        e.Row.Cells[7].Enabled = false;
        //        e.Row.Cells[8].Visible = false;
        //        e.Row.Cells[9].Visible = true;
        //        e.Row.ForeColor = System.Drawing.Color.Gray;
        //    }
        //    else
        //    {
        //        e.Row.Cells[7].Enabled = true;
        //        e.Row.Cells[8].Visible = true;
        //        e.Row.Cells[9].Visible = false;
        //    }
        //}
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                //e.Row.Cells[7].Visible = false;
                //e.Row.Cells[8].Visible = false;
                //e.Row.Cells[9].Visible = false;
            }
        }
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
    }
    protected void gv_Item_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Item_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Item";
        ViewState["ProductCode"] = gv_Item.SelectedRow.Cells[1].Text.Trim();
        txt_remark.Text = gv_Item.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        // txt_ProductName.Text = gv_Item.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        // ddl_Denomination.Text = gv_Item.SelectedRow.Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_issuedby.Text = gv_Item.SelectedRow.Cells[7].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_receivedby.Text = gv_Item.SelectedRow.Cells[8].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        Utility.SetDDLValue(ddl_SourceLocation, gv_Item.SelectedRow.Cells[9].Text.Trim());
        Utility.SetDDLValue(ddl_DestinationLocation, gv_Item.SelectedRow.Cells[2].Text.Trim());
        // CheckBox chk = (CheckBox)gv_Item.SelectedRow.Cells[10].FindControl("chk_ManageBy");
        //Ratan chk_ManageBy.Enabled = false;
        //if (chk.Checked)
        //{
        //    chk_ManageBy.Checked = true;
        //}
        //else
        //{
        //    chk_ManageBy.Checked=false;
        //}
        //chk_ManageBy.Enabled = false;
        //chk_ManageBy.Checked = Convert.ToBoolean(gv_Item.SelectedRow.Cells[5].Text);
        txt_remark.Enabled = false;
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        // txt_ProductName.Focus();

    }
    protected void gv_Item_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        string ItmCode = Convert.ToString(gv_Item.DataKeys[e.RowIndex].Value);
        //string ItmGpCode = Convert.ToString(gv_Item.Rows[e.RowIndex].Cells[3].Text.Trim());
        //int status = Convert.ToInt32(gv_Item.Rows[e.RowIndex].Cells[6].Text.Trim());
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        ////
        //this.changeStatus(ItmCode, ItmGpCode, status); 
        DeleteItem(ItmCode);
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        //Page.Validate();
        //if (!Page.IsValid)
        //{
        //    return;
        //}
        //lbl_Msg.Text = string.Empty;
        //// Add new Item
        //string itmcode = txt_remark.Text.Trim();
        //this.addupdateItem(itmcode);

        string pid = "";



        if (GrdDetail.Rows.Count > 0)
        {
            string str = "insert into stock_transaction(source_loc,dest_loc,qty,added_on,added_by,gate_pass,gatepass_date,ack_status,rec_date,rec_by,issu_by,remark,status) values ";
            str += "(@source_loc,@dest_loc,@qty,@added_on,@added_by,@gate_pass,@gatepass_date,@ack_status,@rec_date,@rec_by,@issu_by,@remark,@status)";

            con.ConnectionString = db.GetConnectionString();
            con.Open();
            cmd.CommandText = str;
            cmd.Connection = con;

            cmd.Parameters.AddWithValue("@source_loc", ddl_SourceLocation.SelectedValue);
            cmd.Parameters.AddWithValue("@dest_loc", ddl_DestinationLocation.SelectedValue);
            cmd.Parameters.AddWithValue("@qty", 0);
            cmd.Parameters.AddWithValue("@added_on", System.DateTime.Now);
            cmd.Parameters.AddWithValue("@added_by", 11);
            cmd.Parameters.AddWithValue("@gate_pass", "1");
            cmd.Parameters.AddWithValue("@gatepass_date", System.DateTime.Now);
            cmd.Parameters.AddWithValue("@ack_status", "Active");
            cmd.Parameters.AddWithValue("@rec_date", System.DateTime.Now);
            cmd.Parameters.AddWithValue("@rec_by", txt_receivedby.Text.Trim());
            cmd.Parameters.AddWithValue("@issu_by", txt_issuedby.Text.Trim());
            cmd.Parameters.AddWithValue("@remark", txt_remark.Text.Trim());
            cmd.Parameters.AddWithValue("@status", "Transit");

            SqlParameter pr = new SqlParameter("@return", SqlDbType.Int);
            pr.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(pr);
            int res = cmd.ExecuteNonQuery();

            if (res == 1)
            {
                string query = "select max(Id) as MaxChkId from stock_transaction";
                dr = db.datareader(query);
                if (dr.Read())
                {
                    pid = dr["MaxChkId"].ToString();
                    ViewState["print_id"] = pid;
                }
                for (int i = 0; i < GrdDetail.Rows.Count; i++)
                {
                    Label ProductId = (Label)GrdDetail.Rows[i].FindControl("ProductId");
                    Label Quantity = (Label)GrdDetail.Rows[i].FindControl("Quantity");
                    Label TrnasferQuantity = (Label)GrdDetail.Rows[i].FindControl("TrnasferQuantity");

                    string strdlt = "insert into stock_transaction_qty(trans_id,prod_qty,prev_qty,qty,rec_qty,miss_qty,rec_date,status) values ";
                    //  strdlt += "('" + pid + "'," + Convert.ToInt32(ProductId.Text) + ",0," + Convert.ToInt32(Quantity.Text) + ", " + Convert.ToInt32(TrnasferQuantity.Text) + ",0,'2022/10/15','Transit')";
                    strdlt += "('" + pid + "', " + Convert.ToInt32(ProductId.Text) + ", " + Convert.ToDecimal(Quantity.Text) + ", " + Convert.ToDecimal(TrnasferQuantity.Text) + ", " + Convert.ToDecimal(TrnasferQuantity.Text) + " ,0,'2022/10/15','Transit')";
                    db.ExecuteData(strdlt);

                    ds = db.GetData("select id from stock_qty where stock_code = '" + ProductId.Text + "'");
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string stockid = ds.Tables[0].Rows[0]["id"].ToString();
                        db.ExecuteData("update stock_qty set qty = qty - " + Convert.ToDecimal(TrnasferQuantity.Text) + " where stock_code = " + ProductId.Text + " and source_loc = " + ddl_SourceLocation.SelectedValue + " ");
                    }
                    // string strdlt = "insert into stock_transaction_qty(trans_id,prod_qty,prev_qty,qty,rec_qty,miss_qty,rec_date,status) values ";
                    // strdlt += "(" + pid + ",'" + ProductId.Text + "',0,'" + Quantity.Text + "',0,0,'2022-10-19','Transit')";
                    // db.ExecuteData(strdlt);
                }
                clearData();
                //GetChkId();
                lbl_Msg.ForeColor = Color.Green;
                lbl_Msg.Text = "Transaction Saved successfully.";
                // Response.Redirect("StockOut_Reports.aspx");

            }
            // Response.Redirect("StockOut_Reports.aspx");
        }
        else
        {
            Functions.MsgBox("There is no Record Entered!");
        }
        // Response.Redirect("GenerateGatePass.aspx");


    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["ItemCode"] != null)
        {
            // Update Item
            string itmcode = ViewState["ItemCode"].ToString();
            this.addupdateItem(itmcode);
        }
        // Response.Redirect("GenerateGatePass.aspx");
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void lbtn_DeleteItm_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Item.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Item
            int j = 0;
            Item[] objItm = new Item[arrSelectedValues.Count];

            for (int r = 0; r < gv_Item.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Item.Rows[r].FindControl("chk");
                LinkButton lbtn = (LinkButton)gv_Item.Rows[r].Cells[0].FindControl("lnk_ItemCode");
                if (chk != null && chk.Checked)
                {
                    objItm[j] = new Item();
                    //objItm[j].ItemCode = gv_Item.Rows[r].Cells[1].Text.Trim();
                    if (lbtn != null)
                    {
                        objItm[j].ProductCode = lbtn.Text.Trim();
                    }
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = ItemDB.RemoveItem(objItm);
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
                        lbl_Msg.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);

                        bindGridView();
                        return;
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
    protected void gv_Item_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Item.PageIndex = e.NewPageIndex;
        this.bindGridView();
    }
    protected void lnk_ItemCode_Click(object sender, EventArgs e)
    {
        LinkButton lnk_itcode = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)(lnk_itcode.NamingContainer);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            lbl_Msg.Text = string.Empty;
            fldSetAddUpdate.Visible = true;
            ld.InnerText = "Edit Item";
            //ViewState["ItemCode"] = gv_Item.Rows[rowNum].Cells[1].Text.Trim().Replace("&nbsp;", " ").Replace("&amp;", "&");
            if (lnk_itcode != null)
            {
                ViewState["ProductCode"] = lnk_itcode.Text.Trim();
                txt_remark.Text = lnk_itcode.Text.Trim();
            }
            //txt_ProductName.Text = gv_Item.Rows[rowNum].Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            //ddl_Denomination.Text = gv_Item.Rows[rowNum].Cells[4].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_issuedby.Text = gv_Item.Rows[rowNum].Cells[5].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            txt_receivedby.Text = gv_Item.Rows[rowNum].Cells[6].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
            Utility.SetDDLValue(ddl_SourceLocation, gv_Item.Rows[rowNum].Cells[7].Text.Trim());
            Utility.SetDDLValue(ddl_DestinationLocation, gv_Item.Rows[rowNum].Cells[8].Text.Trim());
            CheckBox chk = (CheckBox)gv_Item.Rows[rowNum].Cells[8].FindControl("chk_ManageBy");
            //if (chk.Checked)
            //{
            //    chk_ManageBy.Checked = true;
            //}
            //else
            //{
            //    chk_ManageBy.Checked = false;
            //}
            //chk_ManageBy.Enabled = false;
            txt_remark.Enabled = false;
            //txt_ItemCode.Attributes.Add("readonly", "true");
            lbtn_add.Enabled = false;
            lbtn_update.Enabled = true;
            txt_remark.Focus();

        }
    }

    protected void btn_Add_Click(object sender, EventArgs e)
    {
        int SNO = 0;
        lbl_MsgN.Text = "";
        string savetag = "";
        ds = db.GetData("Select * from stock_master where id = " + ddl_ProductCode.SelectedValue + "");

        if (Convert.ToDecimal(txt_QtyInStock.Text) - Convert.ToDecimal(txt_QtyinTransfer.Text) < 0)
        {
            lbl_MsgN.Text = "You don't have suffcient stock to Issue!";
            //Functions.MsgBox("You don't have suffcient stock to Issue!");
        }
        else
        {
            if (GrdDetail.Rows.Count > 0)
            {
                for (int i = 0; i < GrdDetail.Rows.Count; i++)
                {
                    Label ProductId = (Label)GrdDetail.Rows[i].FindControl("ProductId");
                    if (ddl_ProductCode.SelectedValue == ProductId.Text)
                    {
                        lbl_MsgN.Text = "Item already added!";
                        savetag = "1";
                        break;
                    }

                }
                if (savetag != "1")
                {
                    tbl = (DataTable)ViewState["tbl"];
                    SNO = tbl.Rows.Count;
                    DataRow dtrow = tbl.NewRow();
                    dtrow["SNO"] = SNO + 1;
                    dtrow["ProductCode"] = ddl_ProductCode.SelectedItem.Text;
                    dtrow["Quantity"] = txt_QtyInStock.Text;
                    dtrow["TrnasferQuantity"] = txt_QtyinTransfer.Text;
                    dtrow["ProductId"] = ddl_ProductCode.SelectedValue;
                    tbl.Rows.Add(dtrow);
                    GrdDetail.DataSource = tbl;
                    GrdDetail.DataBind();
                }
            }
            else
            {

                if (ViewState["tbl"] != null)
                {
                    tbl = (DataTable)ViewState["tbl"];
                    SNO = tbl.Rows.Count;
                    DataRow dtrow = tbl.NewRow();
                    dtrow["SNO"] = SNO + 1;
                    dtrow["ProductCode"] = ddl_ProductCode.SelectedItem.Text;
                    dtrow["Quantity"] = txt_QtyInStock.Text;
                    dtrow["TrnasferQuantity"] = txt_QtyinTransfer.Text;
                    dtrow["ProductId"] = ddl_ProductCode.SelectedValue;
                    tbl.Rows.Add(dtrow);
                    GrdDetail.DataSource = tbl;
                    GrdDetail.DataBind();
                }
                else
                {
                    SNO = 1;
                    DataColumn cl1 = new DataColumn();
                    cl1.ColumnName = "SNO";
                    DataColumn cl2 = new DataColumn();
                    cl2.ColumnName = "ProductCode";
                    DataColumn cl3 = new DataColumn();
                    cl3.ColumnName = "Quantity";
                    DataColumn cl4 = new DataColumn();
                    cl4.ColumnName = "TrnasferQuantity";
                    DataColumn cl5 = new DataColumn();
                    cl5.ColumnName = "ProductId";

                    tbl.Columns.Add(cl1);
                    tbl.Columns.Add(cl2);
                    tbl.Columns.Add(cl3);
                    tbl.Columns.Add(cl4);
                    tbl.Columns.Add(cl5);

                    DataRow dtrow = tbl.NewRow();
                    dtrow["SNO"] = SNO;
                    dtrow["ProductCode"] = ddl_ProductCode.SelectedItem.Text;
                    dtrow["Quantity"] = txt_QtyInStock.Text;
                    dtrow["TrnasferQuantity"] = txt_QtyinTransfer.Text;
                    dtrow["ProductId"] = ddl_ProductCode.SelectedValue;

                    tbl.Rows.Add(dtrow);
                    GrdDetail.DataSource = tbl;
                    GrdDetail.DataBind();
                    ViewState["tbl"] = tbl;
                }


            

            }


            //else
            //{
            //    if (ViewState["tbl"] != null)
            //    {
            //        tbl = (DataTable)ViewState["tbl"];
            //        SNO = tbl.Rows.Count;
            //        DataRow dtrow = tbl.NewRow();
            //        dtrow["SNO"] = SNO + 1;
            //        dtrow["ProductCode"] = ddl_ProductCode.SelectedItem.Text;
            //        dtrow["Quantity"] = txt_QtyInStock.Text;
            //        dtrow["TrnasferQuantity"] = txt_QtyinTransfer.Text;
            //        dtrow["ProductId"] = ddl_ProductCode.SelectedValue;
            //        tbl.Rows.Add(dtrow);
            //        GrdDetail.DataSource = tbl;
            //        GrdDetail.DataBind();
            //    }
            //    else
            //    {
            //        SNO = 1;
            //        DataColumn cl1 = new DataColumn();
            //        cl1.ColumnName = "SNO";
            //        DataColumn cl2 = new DataColumn();
            //        cl2.ColumnName = "ProductCode";
            //        DataColumn cl3 = new DataColumn();
            //        cl3.ColumnName = "Quantity";
            //        DataColumn cl4 = new DataColumn();
            //        cl4.ColumnName = "TrnasferQuantity";
            //        DataColumn cl5 = new DataColumn();
            //        cl5.ColumnName = "ProductId";

            //        tbl.Columns.Add(cl1);
            //        tbl.Columns.Add(cl2);
            //        tbl.Columns.Add(cl3);
            //        tbl.Columns.Add(cl4);
            //        tbl.Columns.Add(cl5);

            //        DataRow dtrow = tbl.NewRow();
            //        dtrow["SNO"] = SNO;
            //        dtrow["ProductCode"] = ddl_ProductCode.SelectedItem.Text;
            //        dtrow["Quantity"] = txt_QtyInStock.Text;
            //        dtrow["TrnasferQuantity"] = txt_QtyinTransfer.Text;
            //        dtrow["ProductId"] = ddl_ProductCode.SelectedValue;

            //        tbl.Rows.Add(dtrow);
            //        GrdDetail.DataSource = tbl;
            //        GrdDetail.DataBind();
            //        ViewState["tbl"] = tbl;
            //    }
            //}
        }
        ddl_ProductCode.SelectedIndex = 0;
        txt_QtyInStock.Text = "";
        txt_QtyinTransfer.Text = "";

    }

    protected void ddl_ProductCode_SelectedIndexChanged(object sender, EventArgs e)
    {
        //txt_QtyInStock.Text = (db.GetData("Select qty From stock_qtyN where stock_code = " + ddl_ProductCode.SelectedValue + " and source_loc = "+ ddl_SourceLocation.SelectedValue +"")).Tables[0].Rows[0][0].ToString();
        txt_QtyInStock.Text = (db.GetData("Select qty From stock_qty where stock_code = " + ddl_ProductCode.SelectedValue + " and source_loc = " + ddl_SourceLocation.SelectedValue + "")).Tables[0].Rows[0][0].ToString();
    }

    protected void ddl_ProductCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        string cat_id = ddl_ProductCategory.SelectedValue.ToString();
        clsDropDownList.FillDDLwithcat(ddl_ProductCode, Constants.tblstock_master, "id", "stock_code", cat_id);
    }

    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "De")
        {
            string cartitemid = e.CommandArgument.ToString();
            string preid = "";
            DataTable tbl = (DataTable)ViewState["tbl"];
            for (int k = 0; k < tbl.Rows.Count; k++)
            {
                preid = k.ToString();
                if (cartitemid == preid)
                {
                    tbl.Rows[k].Delete();
                }
            }
            GrdDetail.DataSource = tbl;
            GrdDetail.DataBind();
            //  CalcTotReceipts();
        }
    }


    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        if (ViewState["print_id"] != null)
        {
            Response.Redirect("GatePass_Print.aspx?printid=" + ViewState["print_id"] + "");
            //string redirect = "<script>window.open('GatePass_Print.aspx?printid= " + ViewState["print_id"] + "');</script>";
            //Response.Write(redirect);
        }
    }
}


