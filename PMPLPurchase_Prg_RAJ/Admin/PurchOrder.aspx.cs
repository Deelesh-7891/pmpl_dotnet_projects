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
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

public partial class Admin_PurchOrder : System.Web.UI.Page
{
    MyProfile myProfile;
    string m_PoNo = string.Empty;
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (Request.QueryString["pono"] != null)
        {
            m_PoNo = Request.QueryString["pono"].ToString();
        }
        //img_PostDate.Attributes.Add("onclick", "displayCalendar(" + txt_PostDate.ClientID + ",'dd/mm/yyyy'," + txt_PostDate.ClientID + ")");
        //img_DelivDate.Attributes.Add("onclick", "displayCalendar(" + txt_DelivDate.ClientID + ",'dd/mm/yyyy'," + txt_DelivDate.ClientID + ")");
        //img_DocDate.Attributes.Add("onclick", "displayCalendar(" + txt_DocDate.ClientID + ",'dd/mm/yyyy'," + txt_DocDate.ClientID + ")");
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
            ViewState["SortField"] = "ItemName";
            ViewState["SortDir"] = "ASC";
            string query = "Select UserID as ID,  (empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) as NAME from UserMaster";
            clsDropDownList.FillDDL(ddl_Buyer, query);
            //clsDropDownList.FillDDL(ddl_Buyer, "UserMaster", "UserID", "LoginName");
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
            DateTime dt=DateTime.Today;
            txt_DocDate.Text=dt.ToString("dd/MM/yyyy");
            txt_DelivDate.Text = dt.ToString("dd/MM/yyyy");
            txt_PostDate.Text = dt.ToString("dd/MM/yyyy");
            this.GetStoreName();
            this.SetUserAuthentication();
            //New poNO
            if (m_PoNo == string.Empty)
            {
                this.GetOrderDetails();
                GetPOIDName();
                lbl_PoID.Text =ViewState["POID"].ToString();
            }
            else
            {
                // Edit PONO
                this.GetPoDetails(m_PoNo);
                ViewState["PONO"] = m_PoNo;
                int postatus = POHeaderDB.CheckPOExistence(m_PoNo);
                if (postatus>0)
                {
                    pnlmain.Enabled = false;
                }
                else
                {
                    pnlmain.Enabled = true;
                }



                //if (ddl_status.SelectedValue == "Close")
                //{
                //    //pnlmain.Enabled = false;
                //}
            }
            txt_PostDate.Attributes.Add("readOnly", "True");
            txt_DelivDate.Attributes.Add("readOnly", "True");
            txt_DocDate.Attributes.Add("readOnly", "True");
            lbl_PoID.Visible = false;
            this.txt_PoNo.Focus();
        }
    }
    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiPO);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Submit.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Submit.Visible = true;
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
    private void GetStoreName()
    {
        DataSet dsStore = new DataSet();
        dsStore = POHeaderDB.GetStoreList();
        if (dsStore.Tables[0].Rows.Count > 0)
        {
            ViewState["dtStore"] = dsStore.Tables[0];
        }
        else
        {
            ViewState["dtStore"] = null;
        }
    }
    private void GetPOIDName()
    {
        DataSet dspoid = new DataSet();
        dspoid = POHeaderDB.GetPOID();
        if (dspoid.Tables[0].Rows.Count > 0)
        {
            ViewState["POID"] = dspoid.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            ViewState["POID"] = null;
        }
    }
    public void GetPoDetails(string poNo)
    {
        DataSet ds = new DataSet();
        ds = POHeaderComponent.GetPoDetails(poNo);
        if (ds.Tables[0].Rows.Count == 1)
        {
            lbl_PoID.Text = ds.Tables[0].Rows[0]["PoID"].ToString();
            txt_PoNo.Text = ds.Tables[0].Rows[0]["PoNO"].ToString();
            Utility.SetDDLValue(ddl_status, ds.Tables[0].Rows[0]["POStatus"].ToString());
            txt_VendCode.Text = ds.Tables[0].Rows[0]["VendorCode"].ToString();
            txt_PostDate.Text = ds.Tables[0].Rows[0]["PostingDate"].ToString();
            txt_VendName.Text = ds.Tables[0].Rows[0]["VendorName"].ToString();
            txt_DelivDate.Text = ds.Tables[0].Rows[0]["DeliveryDate"].ToString();
            txt_ContPerson.Text = ds.Tables[0].Rows[0]["ContactPerson"].ToString();
            txt_DocDate.Text = ds.Tables[0].Rows[0]["DocDate"].ToString();
            txt_VendrefNo.Text = ds.Tables[0].Rows[0]["VendRefNo"].ToString();
            txt_Phone.Text = ds.Tables[0].Rows[0]["LandLineNo1"].ToString();
            txt_Mobile.Text = ds.Tables[0].Rows[0]["Mobile1"].ToString();
            txt_Email.Text = ds.Tables[0].Rows[0]["EmailID1"].ToString();
            Utility.SetDDLValue(ddl_Buyer, ds.Tables[0].Rows[0]["Buyer"].ToString());
            txt_Remarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
            Utility.SetDDLValue(ddl_Location, ds.Tables[0].Rows[0]["LocID"].ToString());
            ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
            Utility.SetDDLValue(ddl_Store, ds.Tables[2].Rows[0]["storeid"].ToString());
            ViewState["POID"] = ds.Tables[0].Rows[0]["PoID"].ToString();
            GetOrderDetails();
            DataTable dtPo = new DataTable();
            dtPo = ds.Tables[1];
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int r = dtPo.Rows.Count; r < 5; r++)
                {
                    DataRow dr = dtPo.NewRow();
                    dr[0] = r + 1;
                    dr[1] = 0;
                    dr[8] = 0;
                    dtPo.Rows.Add(dr);
                }
            }
            if (ds.Tables[1] != null)
            {
                ViewState["dsAttach"] = ds.Tables[3].Clone();
                gv_Attach.DataSource = ds.Tables[3];
                gv_Attach.DataBind();
                ViewState["KBAttach"] = ds.Tables[3];
            }
            gv_POrder.DataSource = dtPo;
            gv_POrder.DataBind();
            ViewState["dtItem"] = dtPo;
        }
    }
    private void GetOrderDetails()
    {
        //Purchase order details
        DataTable dtPo = new DataTable();
        DataColumn dc = new DataColumn("sno", typeof(System.Int32));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("PLNo", typeof(System.Int32));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("ItemName", typeof(System.String));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("ItemCode", typeof(System.String));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("ItemGroup", typeof(System.String));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("Quantity", typeof(System.String));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("UnitPrice", typeof(System.Decimal));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("TotalPrice", typeof(System.Decimal));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("StoreID", typeof(System.Int32));
        dtPo.Columns.Add(dc);
        dc = new DataColumn("ReceivedQty", typeof(System.Int32));
        dtPo.Columns.Add(dc);
        for (int r = 0; r < 5; r++)
        {
            DataRow dr = dtPo.NewRow();
            dr[0] = r + 1;
            dr[1] = 0;
            dr[8] = 0;
            dtPo.Rows.Add(dr);
        }
        gv_POrder.DataSource = dtPo;
        gv_POrder.DataBind();
        ViewState["dtItem"] = dtPo;
    }
    private void clearData()
    {
        txt_VendCode.Text = string.Empty;
        txt_ContPerson.Text = string.Empty;
        txt_Mobile.Text = string.Empty;
        txt_Phone.Text = string.Empty;
        txt_Email.Text = string.Empty;
        //lbl_PoID.Visible = false;
        txt_PoNo.Text = string.Empty;
        Utility.SetDDLValue(ddl_status, "0");
        txt_PostDate.Text = string.Empty;
        txt_VendName.Text = string.Empty;
        txt_DelivDate.Text = string.Empty;
        txt_DocDate.Text = string.Empty;
        txt_VendrefNo.Text = string.Empty;
        txt_Phone.Text = string.Empty;
        Utility.SetDDLValue(ddl_Buyer, "0");
        txt_Remarks.Text = string.Empty;
        Utility.SetDDLValue(ddl_Location, "0");
        ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
        for (int r = 0; r < gv_POrder.Rows.Count; r++)
        {
            TextBox txtICode = (TextBox)gv_POrder.Rows[r].Cells[2].FindControl("txt_ICode");
            txtICode.Text = string.Empty;
            TextBox txtIName = (TextBox)gv_POrder.Rows[r].Cells[3].FindControl("txt_IName");
            txtIName.Text = string.Empty;
            TextBox txtIGroup = (TextBox)gv_POrder.Rows[r].Cells[4].FindControl("txt_IGroup");
            txtIGroup.Text = string.Empty;
            TextBox txtQuantity = (TextBox)gv_POrder.Rows[r].Cells[5].FindControl("txt_Quantity");
            txtQuantity.Text = string.Empty;
            TextBox txtunitprice = (TextBox)gv_POrder.Rows[r].Cells[6].FindControl("txt_UnitPrice");
            txtunitprice.Text = string.Empty;
            TextBox txttotalprice = (TextBox)gv_POrder.Rows[r].Cells[7].FindControl("txt_TotalPrice");
            txttotalprice.Text = string.Empty;
            DropDownList ddlStoreName = (DropDownList)gv_POrder.Rows[r].Cells[8].FindControl("ddl_StoreName");
            Utility.SetDDLValue(ddlStoreName, "0");
        }
    }
    private void GetVendDetails(string vendCode)
    {
        VendorComponent objVendComp = new VendorComponent();
        Vendor objVend = new Vendor();
        objVend = objVendComp.GetVendorData((vendCode));
        if (objVend != null)
        {
            txt_ContPerson.Text = objVend.ContPerson1;
            txt_Mobile.Text = objVend.Mobile1;
            txt_Phone.Text = objVend.LandLineNo1;
            txt_Email.Text = objVend.EmailID1;
        }
        else
        {
            this.clearData();
        }
    }
    private void GetItemDetails(string itemcode)
    {        
        ItemComponent objIComp = new ItemComponent();
        Item objItem = new Item();
        objItem = objIComp.GetItemData(itemcode);
        if (objItem != null)
        {
        //   TextBox txtItemCode=(TextBox)gv_POrder.Rows[0].Cells[2].FindControl("txt_ICode");
        //    TextBox txtItemName=(TextBox)gv_POrder.Rows[0].Cells[3].FindControl("txt_IName");
        //    TextBox txtItemGr=(TextBox)gv_POrder.Rows[0].Cells[4].FindControl("txt_IGroup");
        //    txtItemCode.Text = objItem.ItemCode;
        //    txtItemName.Text = objItem.ItemName;
        //    txtItemGr.Text = objItem.ItemGroup;
        //    //chk_SerialNo.Checked = objItem.ManageBy;
        }
        else
        {
            this.clearData();
        }
    }
    #endregion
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

        for (int r = 0; r < gv_POrder.Rows.Count; r++)
        {
            try
            {
                string itemcode = string.Empty;
                string itemname = string.Empty;
                string itemgroup = string.Empty;
                int quantity = 0;
                decimal untiprice = 0;
                decimal totalprice = 0;
                int store = 0;
                TextBox txt = (TextBox)gv_POrder.Rows[r].Cells[2].FindControl("txt_ICode");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemcode = txt.Text.Trim();
                txt = (TextBox)gv_POrder.Rows[r].Cells[3].FindControl("txt_IName");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemname = txt.Text.Trim();
                txt = (TextBox)gv_POrder.Rows[r].Cells[4].FindControl("txt_IGroup");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemgroup = txt.Text.Trim();
                txt = (TextBox)gv_POrder.Rows[r].Cells[5].FindControl("txt_Quantity");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    quantity = Convert.ToInt32(txt.Text.Trim());
                txt = (TextBox)gv_POrder.Rows[r].Cells[6].FindControl("txt_UnitPrice");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    untiprice = Convert.ToDecimal(txt.Text.Trim());
                txt = (TextBox)gv_POrder.Rows[r].Cells[7].FindControl("txt_TotalPrice");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    totalprice = Convert.ToDecimal(txt.Text.Trim());
                //DropDownList ddl = (DropDownList)gv_POrder.Rows[r].Cells[8].FindControl("ddl_StoreName");
                //if (ddl != null && ddl.SelectedIndex > 0)
                //    store = Convert.ToInt32(ddl.SelectedValue);
                //if (itemcode == string.Empty && itemname == string.Empty && itemgroup == string.Empty && quantity == 0 && store == 0)
                if (itemcode == string.Empty && itemname == string.Empty && itemgroup == string.Empty && quantity == 0)
                {
                    isCount++;
                    isCheck = false;
                }
                else
                {
                    isCheck = true;
                }
                //if (itemcode != string.Empty && itemname != string.Empty && itemgroup != string.Empty && quantity > 0 && store > 0)
                if (itemcode != string.Empty && itemname != string.Empty && itemgroup != string.Empty && quantity > 0)
                {
                    isValid++;
                }
                else if (isCheck)
                {
                    lbl_Msg.ForeColor = Color.Red;
                    if ((itemcode == string.Empty || itemname == string.Empty || itemgroup == string.Empty))
                    {
                        lbl_Msg.Text = "ItemDetails can not be Empty";
                        return;
                    }
                    else if ((itemcode != string.Empty && itemname != string.Empty && itemgroup != string.Empty) && (quantity == 0))
                    {
                        lbl_Msg.Text = "Quantity can not be Empty";
                        return;
                    }
                    //else if ((itemcode != string.Empty && itemname != string.Empty && itemgroup != string.Empty && quantity > 0) && (store == 0))
                    //{
                    //    lbl_Msg.Text = "Store can not be Empty";
                    //    return;
                    //}
                }

            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
        if (isValid == 0 && isCount == gv_POrder.Rows.Count)
        {
            lbl_Msg.Text = "Item can not be Empty";
            return;
        }
        try
        {
            POHeader objpoh = new POHeader();
            if (ViewState["PONO"] != null)
            {
                objpoh.PONo = (txt_PoNo.Text.Trim());
                objpoh.PoID=Convert.ToInt32(lbl_PoID.Text);
            }
            else
            {
                objpoh.PONo = "0";
            }
            objpoh.PONo = txt_PoNo.Text.Trim();
            objpoh.POStatus = ddl_status.SelectedValue;
            objpoh.VendorCode = txt_VendCode.Text.Trim();
            objpoh.PostingDate = txt_PostDate.Text.Trim();
            objpoh.VendorName = txt_VendName.Text.Trim();
            objpoh.DeliveryDate = txt_DelivDate.Text.Trim();
            objpoh.ContactPerson = txt_ContPerson.Text.Trim();
            objpoh.DocDate = txt_DocDate.Text.Trim();
            objpoh.VendRefNo = txt_VendrefNo.Text.Trim();
            objpoh.Mobile1 = txt_Mobile.Text.Trim();
            objpoh.LandLineNo1 = txt_Phone.Text.Trim();
            objpoh.EmailID1 = txt_Email.Text.Trim();
            if (ddl_Buyer.SelectedIndex > 0)
            {
                objpoh.buyer = ddl_Buyer.SelectedValue;
            }
            else
            {
                objpoh.buyer = "0";
            }
            if (ddl_Location.SelectedIndex > 0)
            {
                objpoh.LocID = Convert.ToInt32(ddl_Location.SelectedValue);
            }
            else
            {
                objpoh.LocID = 0;
            }
            objpoh.remarks = txt_Remarks.Text.Trim();
            objpoh.TransBy = 0;
            int j = 0;
            POLine[] objpline = new POLine[isValid];
            for (int r = 0; r < gv_POrder.Rows.Count; r++)
            {
                string itemcode = string.Empty;
                string itemname = string.Empty;
                string itemgroup = string.Empty;
                int quantity = 0;
                decimal untiprice = 0;
                decimal totalprice = 0;
                int store = 0;
                TextBox txt = (TextBox)gv_POrder.Rows[r].Cells[2].FindControl("txt_ICode");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemcode = txt.Text.Trim();
                txt = (TextBox)gv_POrder.Rows[r].Cells[3].FindControl("txt_IName");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemname = txt.Text.Trim();
                txt = (TextBox)gv_POrder.Rows[r].Cells[4].FindControl("txt_IGroup");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemgroup = txt.Text.Trim();
                txt = (TextBox)gv_POrder.Rows[r].Cells[5].FindControl("txt_Quantity");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    quantity = Convert.ToInt32(txt.Text.Trim());
                txt = (TextBox)gv_POrder.Rows[r].Cells[6].FindControl("txt_UnitPrice");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    untiprice = Convert.ToDecimal(txt.Text.Trim());
                txt = (TextBox)gv_POrder.Rows[r].Cells[7].FindControl("txt_TotalPrice");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    totalprice = Convert.ToDecimal(txt.Text.Trim());
                DropDownList ddl = (DropDownList)gv_POrder.Rows[r].Cells[8].FindControl("ddl_StoreName");
                //if (ddl != null && ddl.SelectedIndex > 0)
                //    store = Convert.ToInt32(ddl.SelectedValue);
                //if (itemcode != string.Empty && itemname != string.Empty && itemgroup != string.Empty && quantity > 0 && store > 0)
                if (itemcode != string.Empty && itemname != string.Empty && itemgroup != string.Empty && quantity > 0)
                {
                    objpline[j] = new POLine();
                    objpline[j].PLNo = 0;
                    objpline[j].ItemName = itemname;
                    objpline[j].ItemCode = itemcode;
                    objpline[j].ItemGroup = itemgroup;
                    objpline[j].Quantity = quantity;
                    objpline[j].UnitPrice = untiprice;
                    objpline[j].TotalPrice = totalprice;
                    objpline[j].StoreID =Convert.ToInt32(ddl_Store.SelectedValue);
                    objpline[j].TransBy = 0;
                    j++;
                }
            }
            if (j > 0)
            {
                Hashtable ht = POHeaderDB.AddUpdatePOHeader(objpoh, objpline);
                int result =Convert.ToInt32(ht["Result"]);
                  if (ht != null)
                    {
               
                if (result == 1)
                {
                    {
                        int filesUploaded = 0;
                        string baseLocation = Server.MapPath("~/Attachment/POAttach/");
                        // add AMC attachment data and attachment files if any
                        ViewState["PONO"] =ht["PONO"].ToString();
                        if (ViewState["KBAttach"] != null)
                        {
                            // add AMC attachment details
                            DataTable dtAttach = (DataTable)ViewState["KBAttach"];
                            //ViewState["dsAttach"] = (DataTable)ViewState["KBAttach"]; 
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
                                        POAttachment objpoattach = new POAttachment();
                                        string fileExtn = System.IO.Path.GetExtension(HIF.FileName);

                                        objpoattach.PONo = ViewState["PONO"].ToString();
                                        objpoattach.AttachID = drAttach[r][0].ToString();//drAttach.Rows[r][0].ToString();
                                        objpoattach.FileExtn = fileExtn;

                                        objpoattach.FileName = drAttach[r][2].ToString();  //drAttach.Rows[r][2].ToString();
                                        objpoattach.Size = drAttach[r][3].ToString(); ;//drAttach.Rows[r][3].ToString();
                                        objpoattach.Status = drAttach[r][4].ToString(); ;//drAttach.Rows[r][4].ToString();

                                        if (r == 0)
                                        {
                                            objpoattach.Cnt = 0;
                                        }
                                        else
                                        {
                                            objpoattach.Cnt = count;
                                        }


                                        //
                                       ht = new Hashtable();
                                        ht =POHeaderDB.AddUpdatePOAttach(objpoattach); //objamcmcomp.AddUpdateAMCAttach(objattach);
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
                                                   // Label1.Text = baseLocation + attachID + fileExtn;
                                                    filesUploaded++;
                                                }
                                                else
                                                {
                                                    HIF.PostedFile.SaveAs(baseLocation + attachID + fileExtn);
                                                   // Label1.Text = baseLocation + attachID + fileExtn;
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
                                    POHeaderComponent objpocomp = new POHeaderComponent();
                                    result = objpocomp.DeleteGrpoAttach(attachId);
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
                            lbl_Msg.Text = "PO added/updated successfully.";
                            if (ViewState["PONO"] !=null)
                            {
                                ViewState["PONO"] = null;
                                //DataSet ds1 = new DataSet();
                                //ds1 = (DataSet)ViewState["dsAttach"]; ;
                                //gv_Attach.DataSource = ds1;
                                //gv_Attach.DataBind();
                                lbl_Msg.ForeColor = Color.Green;
                                lbl_Msg.Text = "PONO is Added/updated Successfully.\nPOID is: " + ViewState["POID"].ToString();
                                this.clearData();
                                gv_Attach.Visible = false;
                            }
                            else
                            {
                               // this.GetAMCDetails(Amcid, "0", "0");
                            }
                            //lbtn_Submit.Enabled = false;
                            return;
                        }
                        else
                        {
                            lbl_Msg.ForeColor = System.Drawing.Color.Green;
                            lbl_Msg.Text = "PO Not added/updated !";
                            //lbtn_Submit.Enabled = false;
                            if (m_PoNo==string.Empty)
                            {
                                ViewState["PONO"] = null;

                                //bindGrid("0", "0");
                            }
                            else
                            {
                                //this.GetAMCDetails(Amcid, "0", "0");
                            }
                            return;
                        }
                    }
                    lbl_Msg.ForeColor = Color.Green;
                    lbl_Msg.Text = "PONO is Added/updated Successfully.\nPOID is: " + ViewState["POID"].ToString();
                    this.clearData();
                    lbtn_Submit.Enabled = false;
                }
            }
                if (result == 0)
                {
                    lbl_Msg.ForeColor = Color.Red;
                    lbl_Msg.Text = "PONO is Not Added/updated ";
                }
                else if (result == 2)
                {
                    lbl_Msg.ForeColor = Color.Red;
                    lbl_Msg.Text = "PONO is Not Added/updated, PONO is already Exists";
                }
                else if (result == 3)
                {
                    lbl_Msg.ForeColor = Color.Red;
                    lbl_Msg.Text = "PONO is Not Added/updated, Duplicate Items in PO Details";
                }
              
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void lbtn_AddNewRow_Click(object sender, EventArgs e)
    {
        DataTable dtItem = new DataTable();
        dtItem = (DataTable)ViewState["dtItem"];
        for (int r = 0; r < dtItem.Rows.Count; r++)
        {
            dtItem.Rows[r][0] = r + 1;
            dtItem.Rows[r][1] = 0;
            dtItem.Rows[r][2] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_ICode")).Text;
            dtItem.Rows[r][3] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_IName")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_IGroup")).Text != string.Empty)
                dtItem.Rows[r][4] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_IGroup")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_Quantity")).Text != string.Empty)
                dtItem.Rows[r][5] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_Quantity")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_UnitPrice")).Text != string.Empty)
                dtItem.Rows[r][6] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_UnitPrice")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_TotalPrice")).Text != string.Empty)
                dtItem.Rows[r][7] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_TotalPrice")).Text;
            dtItem.Rows[r][8] = gv_POrder.Rows[r].Cells[8].Text;
            DropDownList ddl = (DropDownList)gv_POrder.Rows[r].FindControl("ddl_StoreName");
            if (ddl.SelectedIndex>0)
            {
                dtItem.Rows[r][8] = ddl.SelectedValue;
                dtItem.Rows[r][9] = ddl.SelectedValue;
            }
        }
        for (int r = dtItem.Rows.Count; r < gv_POrder.Rows.Count; r++)
        {
            DataRow dr = dtItem.NewRow();
            dr[0] = r + 1;
            dr[1] = 0;
            dr[2] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_ICode")).Text;
            dr[3] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_IName")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_IGroup")).Text != string.Empty)
                dtItem.Rows[r][4] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_IGroup")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_Quantity")).Text != string.Empty)
                dtItem.Rows[r][5] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_Quantity")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_UnitPrice")).Text != string.Empty)
                dtItem.Rows[r][6] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_UnitPrice")).Text;
            if (((TextBox)gv_POrder.Rows[r].FindControl("txt_TotalPrice")).Text != string.Empty)
                dtItem.Rows[r][7] = ((TextBox)gv_POrder.Rows[r].FindControl("txt_TotalPrice")).Text;
            dr[8] = 0;
            DropDownList ddl = (DropDownList)gv_POrder.Rows[r].FindControl("ddl_StoreName");
            if (ddl != null)
            {
                dr[9] = ddl.SelectedValue;
                dr[8] = ddl.SelectedValue;
            }
            dtItem.Rows.Add(dr);
        }
        DataRow dr1 = dtItem.NewRow();
        dr1[0] = dtItem.Rows.Count + 1;
        dr1[1] = 0;
        dr1[8] = 0;
        dtItem.Rows.Add(dr1);
        gv_POrder.DataSource = dtItem;
        gv_POrder.DataBind();
    }
    protected void gv_POrder_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[10].Attributes.Add("OnClick", "javascript:return confirm('Do you want to delete this row?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
        }

    }
    protected void gv_POrder_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            //DropDownList ddl = (DropDownList)e.Row.Cells[8].FindControl("ddl_StoreName");
            //if (ddl != null)
            //{
            //    DataTable dt = new DataTable();
            //    dt = (DataTable)ViewState["dtStore"];
            //    ddl.Items.Clear();
            //    ddl.DataSource = dt;
            //    ddl.DataTextField = "StoreName";
            //    ddl.DataValueField = "StoreID";
            //    ddl.DataBind();
            //    ddl.Items.Insert(0, new ListItem("---- Select ----", "0"));
            //    Utility.SetDDLValue(ddl, e.Row.Cells[8].Text);
            //}
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox boxa = e.Row.FindControl("txt_Quantity") as TextBox;
            TextBox boxb = e.Row.FindControl("txt_UnitPrice") as TextBox;
            TextBox boxc = e.Row.FindControl("txt_TotalPrice") as TextBox;
            boxc.Attributes.Add("readonly", "true");//onblur

            if (Request.Browser.Browser == "IE")
            {
                boxb.Attributes.Add("onPropertyChange", "dowork('" + boxa.ClientID + "','" + boxb.ClientID + "','" + boxc.ClientID + "')");
                boxa.Attributes.Add("onPropertyChange", "dowork('" + boxa.ClientID + "','" + boxb.ClientID + "','" + boxc.ClientID + "')");
            }
            else
            {
                boxb.Attributes.Add("OnChange", "dowork('" + boxa.ClientID + "','" + boxb.ClientID + "','" + boxc.ClientID + "')");
                boxa.Attributes.Add("OnChange", "dowork('" + boxa.ClientID + "','" + boxb.ClientID + "','" + boxc.ClientID + "')");
            }
           
        }

    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        if (m_PoNo == string.Empty)
            Response.Redirect("~/Admin/Home.aspx");
        else
            Response.Redirect("~/Admin/ViewPo.aspx");
    }
    protected void gv_POrder_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowIdx = e.RowIndex;
        DataTable dtItem = (DataTable)ViewState["dtItem"];
        //DataRow dr = dtItem.Select("sno=" + Convert.ToString(rowIdx + 1))[0];
        dtItem.Rows.RemoveAt(rowIdx);
        //
        for (int r = dtItem.Rows.Count; r < 5; r++)
        {
            DataRow dr = dtItem.NewRow();
            dr[0] = r + 1;
            dr[1] = 0;
            dr[8] = 0;
            dtItem.Rows.Add(dr);
        }
        //
        gv_POrder.DataSource = dtItem;
        gv_POrder.DataBind();
        ViewState["dtItem"] = dtItem;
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
                    txt_VendCode.Text = arrVend[1].Trim();
                    txt_VendName.Text = arrVend[0].Trim();
                }
                else
                {
                    this.clearData();
                }
            }
            else
            {
                this.clearData();
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void txt_ICode_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lbl_Msg.Text = string.Empty;

            TextBox txt = (TextBox)sender;
            GridViewRow gdv = (GridViewRow)(txt.NamingContainer);
            int rownum = gdv.RowIndex;
            TextBox txtItemCode = (TextBox)gv_POrder.Rows[rownum].Cells[2].FindControl("txt_ICode");
            TextBox txtItemName = (TextBox)gv_POrder.Rows[rownum].Cells[3].FindControl("txt_IName");
            TextBox txtItemGr = (TextBox)gv_POrder.Rows[rownum].Cells[4].FindControl("txt_IGroup");
            if (txtItemCode.Text.Trim() != string.Empty)
            {
                // ItemNmae|ItemCode
                string[] arrItem = txtItemCode.Text.Trim().Split('|');
                if (arrItem.Length == 2)
                {
                    ItemComponent objIComp = new ItemComponent();
                    Item objItem = new Item();
                    objItem = objIComp.GetItemData(arrItem[1].Trim());
                    if (objItem != null)
                    {
                        txtItemCode.Text = objItem.ItemCode;
                        txtItemName.Text = objItem.ItemName;
                        txtItemGr.Text = objItem.ItemGroup;                       
                    }
                    else
                    {
                        txtItemCode.Text =string.Empty;
                        txtItemName.Text = string.Empty;
                        txtItemGr.Text = string.Empty; 
                    }                  
                }
                else
                {
                    txtItemCode.Text = string.Empty;
                    txtItemName.Text = string.Empty;
                    txtItemGr.Text = string.Empty;
                }
              }
            else
            {
                txtItemCode.Text = string.Empty;
                txtItemName.Text = string.Empty;
                txtItemGr.Text = string.Empty; 
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    {
        //for (int i = 0; i < gv_POrder.Rows.Count; i++)
        //{
        //    DropDownList ddl = (DropDownList)gv_POrder.Rows[i].FindControl("ddl_StoreName");
        //    string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_Location.SelectedValue;
        //    clsDropDownList.FillDDL(ddl, qrystore);
        //}
        if (ddl_Location.SelectedIndex > 0)
        {
            string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_Location.SelectedValue;
           // string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_Location.SelectedValue + " AND STORENAME='GATEWAREHOUSE'";
            clsDropDownList.FillDDL(ddl_Store, qrystore);           

        }
        else
        {
            ddl_Store.Items.Clear();
            ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
        }
    }
    protected void txt_VendCode_TextChanged(object sender, EventArgs e)
    {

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
        if (fu_PO.HasFile)
        {

            string fileName = fu_PO.FileName;
            string fileSize = (fu_PO.PostedFile.ContentLength).ToString();
            arrHif.Add(fu_PO);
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
    protected void lbtn_attch_Click(object sender, EventArgs e)
    {
        if (fu_PO.HasFile)
        {
            if (fu_PO.PostedFile.ContentLength == 0)
            {
                lbl_Msg.Text = "Cannot upload zero length file";
                return;
            }
            string fileExtn = System.IO.Path.GetExtension(fu_PO.FileName);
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
            
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "You have not specified a file.";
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
    protected void gv_Attach_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/POAttach/");
        if (System.IO.Directory.Exists(path))
        {
            try
            {
                string attachPath = path + gv_Attach.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
                string filePath = path + gv_Attach.SelectedRow.Cells[1].Text;
                if (File.Exists(attachPath))
                {
                    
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
    protected void gv_Attach_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            if (m_PoNo == string.Empty)
            {
                e.Row.Cells[6].Visible = false;
            }
            else
            {
                e.Row.Cells[6].Visible = true;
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
    
}