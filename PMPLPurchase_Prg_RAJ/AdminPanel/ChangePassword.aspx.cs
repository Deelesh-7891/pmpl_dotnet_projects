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

public partial class Admin_Masters_ItemMaster : System.Web.UI.Page
{
    MyProfile myProfile;
    DB db = new DB();
    DataSet ds = new DataSet();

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
       // lbtn_DeleteItm.Attributes.Add("onClick", "return ConfirmDelete();");
       // fldSetAddUpdate.Visible = false;
        ViewState["SortField"] = "loc_name";
        ViewState["SortDir"] = "ASC";
        //clsDropDownList.FillDDL(ddl_Location, Constants.tblALocation, "loc_id", "loc_name");
        //clsDropDownList.FillDDL(ddl_ProductCategory, Constants.tblItemGroup, "id", "cat_name");
        //clsDropDownList.FillDDL(ddl_Vendor, Constants.tblPVender, "id", "name");
            //ddl_Location.SelectedIndex = 62;
            //ddl_Location.Enabled = false;

            // this.bindGridView();
            if (ViewState["ProductCode"] == null)
            {
                // txt_qty.Enabled = true;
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
        List<Stock> itemlist = new List<Stock>();
        StockInComponent objitem = new StockInComponent();
        itemlist = objitem.GetItemData();
        itemlist.Sort(new StockComparer(sortExpression));
        
    }
    private void clearData()
    {
        txt_old.Text = string.Empty;
        txt_New.Text = string.Empty;
        txt_confirm.Text = string.Empty;
        lbl_Msg.Text = string.Empty;
    }
    private void addupdateItem(string Stockcode)
    {
        //Stock objitm = new Stock();
        //objitm.QTY = Convert.ToDecimal(txt_qty.Text.Trim());
        //objitm.LocationName = Convert.ToInt16(ddl_Location.Text.Trim());
        //objitm.ProductCode = Convert.ToInt16(ddl_ProductCode.Text.Trim());
        //objitm.Price = Convert.ToDecimal(txt_Price.Text.Trim()); 
        //objitm.Vat = Convert.ToDecimal(txt_vat.Text.Trim());
        //objitm.Vendor = ddl_Vendor.SelectedValue;
        //objitm.BillNo = txt_BillNo.Text.Trim();

        
        //objitm.BillDate = Convert.ToDateTime(txt_BillDate.Text);
       // objitm.BillDate = DateTime.ParseExact(txt_BillDate.Text, "MM/dd/yyyy", null);
        // CheckBox chk = (CheckBox)gv_Item.SelectedRow.Cells[5].FindControl("chk_ManageBy"); 
        //Ratan  if (chk_ManageBy.Checked)
        // {
        // objitm.ManageBy = true;
        // }
        //  else
        {
            //  objitm.ManageBy = false;
        }
      
        //if (result == 1)
        //{
            // this.bindGridView();
            //ds = db.GetData("select id from stock_qty where stock_code = " + ddl_ProductCode.SelectedValue + " and source_loc = " + ddl_Location.SelectedValue + "");
            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    string stockid = ds.Tables[0].Rows[0]["id"].ToString();
            //    //db.ExecuteData("insert into stock_trans_details (stock_id,quantity,trans_type,created_date,created_by,source_location,destination_location,bill_no,is_update) values(" + Convert.ToInt32(stockid) + "," + Convert.ToDecimal(txt_qty.Text) + ",'stockin','" + System.DateTime.Now + "',11," + ddl_Location.SelectedValue + ",0,'" + txt_BillNo.Text + "',0) ");
            //    db.ExecuteData("update stock_qty set qty = qty + " + Convert.ToDecimal(txt_qty.Text) + " where stock_code = " + ddl_ProductCode.SelectedValue + " and source_loc = " + ddl_Location.SelectedValue + " ");
            //    db.ExecuteData("update stock_master set price = " + Convert.ToDecimal(txt_Price.Text) + ",GST = " + Convert.ToDecimal(txt_vat.Text) + " where id = " + ddl_ProductCode.SelectedValue + "");
            //}
            //else
            //{
            //    DateTime dt = System.DateTime.Now;
            //    //string date = dt.ToString("dd/MM/yyyy");
            //    string date = dt.ToString("yyyy-MM-dd");
            //    db.ExecuteData("insert into stock_qty (stock_code,source_loc,qty,bill_no,vendor,price,added_by,svat,added_on,status) values(" + ddl_ProductCode.SelectedValue + "," + ddl_Location.SelectedValue + "," + Convert.ToInt32(txt_qty.Text) + ",'" + txt_BillNo.Text + "','" + ddl_Vendor.SelectedItem.Text + "'," + Convert.ToDecimal(txt_Price.Text) + ",1," + Convert.ToDecimal(txt_vat.Text )+ ",'" + date + "',1)");
            //}
            
          
        //}
        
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
    
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        //Page.Validate();
        //if (!Page.IsValid)
        //{
        //    return;
        //}
        //lbl_Msg.Text = string.Empty;
        // Add new Item
       // string Stockcode = txt_BillNo.Text.Trim();
      // this.addupdateItem(Stockcode);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (Session["AdminId"] != null)
        {
            if (txt_New.Text == txt_confirm.Text)
            {
                ds = db.GetData("select * from UserMaster where LoginName = '" + Session["AdminId"] + "' ");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (txt_old.Text == ds.Tables[0].Rows[0]["Password"].ToString())
                    {
                        db.ExecuteData("update UserMaster set Password = '" + txt_New.Text + "' where LoginName = '" + Session["AdminId"] + "'");
                        lbl_Msg.Text = "Password Updated Sucessfully!";
                    }
                    else
                        lbl_Msg.Text = "Old Password Mismatched!";
                }
            }
            else
            {
                lbl_Msg.Text = "New Password Mismatched!";
            }
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
   
}

