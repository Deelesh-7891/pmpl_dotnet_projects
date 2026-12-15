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

public partial class Admin_InventoryTransfer : System.Web.UI.Page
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
        
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            lbl_Text.ForeColor = System.Drawing.Color.Black;
            lbl_Text.Font.Bold = false;
            lbl_Text.Text = "Store";
            clsDropDownList.FillDDL(ddl_Loc, Constants.tblLocation, "LocID", "LocName");
            clsDropDownList.FillDDL(ddl_LocTo, Constants.tblLocation, "LocID", "LocName");
            ddl_Loc_SelectedIndexChanged(new object(), new EventArgs());
            //ddl_Store_SelectedIndexChanged(new object(), new EventArgs());
            ddl_LocTo_SelectedIndexChanged(new object(), new EventArgs());

            txt_ItemCode.Attributes.Add("readOnly", "True");
            txt_ItemName.Attributes.Add("readOnly", "True");
            txt_ItemGroup.Attributes.Add("readOnly", "True");
            txt_InventoryNo.Attributes.Add("readOnly", "True");
            txt_Quantity.Attributes.Add("readOnly", "True");
            ddl_ItemStatus.Attributes.Add("readOnly", "True");
            ddl_ItemStatus.Visible = false;
            chk_MSno.Enabled = false;
            //pnl_inv.Visible = false;
            this.ddl_Loc.Focus();
        }
    }
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiInvEntry);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Transfer.Visible = false;                
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Transfer.Visible = true;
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
    protected void Clear_Data()
    {
        txt_ItemCode.Text = string.Empty;
        txt_ItemName.Text = string.Empty;
        txt_ItemGroup.Text = string.Empty;
        txt_InventoryNo.Text = string.Empty;
        txt_Quantity.Text = string.Empty;
        txt_TransQty.Text = string.Empty;
        chk_MSno.Checked = false;
        Utility.SetDDLValue(ddl_ItemStatus, "0");
    }
    protected void ddl_Loc_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Store.Items.Clear();
        ddl_Items.Items.Clear();
        //ddl_Store_SelectedIndexChanged(new object(), new EventArgs());
        if (ddl_Loc.SelectedIndex > 0)
        {
            if (RbtnLst_InvType.SelectedValue == "Inventory")
            {
                lbl_Text.ForeColor=System.Drawing.Color.Black;
                lbl_Text.Text = "Store";
                lbl_Text0.Text = "Inventory No";
                string sqlQry = "SELECT StoreID AS 'ID',StoreName AS 'Name' FROM StoreMaster WHERE Status=1 AND LocID=" + ddl_Loc.SelectedValue;
                clsDropDownList.FillDDL(ddl_Store, sqlQry);
            }
            else if (RbtnLst_InvType.SelectedValue == "GRPO")
            {
                lbl_Text.ForeColor = System.Drawing.Color.Black;
                lbl_Text.Text = "PO NO";
                lbl_Text0.Text = "GRPO No";
                string sqlQry = "SELECT GRPONO AS 'ID',GRPONO AS 'Name' FROM GRPOHeader WHERE Status=1 AND GRPOStatus='Open' AND LocID=" + ddl_Loc.SelectedValue ;
                clsDropDownList.FillDDL(ddl_Store, sqlQry);
            }
            //pnl_inv.Visible = true;
        }
        else
        {
            ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
            Clear_Data();
            pnl_inv.Visible = false;
        }
        ddl_Items.Items.Insert(0, new ListItem("---- Select ----", "0"));
        Utility.SetDDLValue(ddl_Store, "0");
        Utility.SetDDLValue(ddl_Items, "0");
    }
    protected void ddl_LocTo_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_StoreTo.Items.Clear();
        if (ddl_LocTo.SelectedIndex > 0)
        {
            string sqlQry = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_LocTo.SelectedValue + " AND STORENAME!='GATEWAREHOUSE'";
            //string sqlQry = "SELECT StoreID AS 'ID',StoreName AS 'Name' FROM StoreMaster WHERE LocID=" + ddl_LocTo.SelectedValue ;
            clsDropDownList.FillDDL(ddl_StoreTo, sqlQry);
        }
        else
        {
            ddl_StoreTo.Items.Insert(0, new ListItem("---- Select ----", "0"));
        }

        Utility.SetDDLValue(ddl_StoreTo, "0");
    }
    protected void ddl_Store_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ddl_Items.Items.Clear();
        //if (ddl_Store.SelectedIndex > 0)
        //{
        //    string sqlQry = "SELECT ItemCode AS 'ID',ItemName AS 'Name' FROM Inventory WHERE Status=1 AND LocID=" + ddl_Loc.SelectedValue +" AND StoreID="+ ddl_Store.SelectedValue;
        //    clsDropDownList.FillDDL(ddl_Store, sqlQry);
        //}
        //else
        //{
        //    ddl_Items.Items.Insert(0, new ListItem("---- Select ----", "0"));
        //}
        //Utility.SetDDLValue(ddl_Items, "0");
        if (RbtnLst_InvType.SelectedValue == "Inventory")
        {
            string sqlQry = "SELECT ItemCode AS 'ID',ItemName AS 'Name' FROM Inventory WHERE Status=1 AND Quantity!=0 and LocID=" + ddl_Loc.SelectedValue + " AND StoreID=" + ddl_Store.SelectedValue;
            clsDropDownList.FillDDL(ddl_Items, sqlQry);
        }
        else if (RbtnLst_InvType.SelectedValue == "GRPO")
        {
            string sqlQry = "SELECT ItemCode AS 'ID',ItemName AS 'Name' FROM GRPOLine WHERE Status=1 AND GRPONO=" + ddl_Store.SelectedValue;
            clsDropDownList.FillDDL(ddl_Items, sqlQry);
        }
        ddl_Items_SelectedIndexChanged(new object(), new EventArgs());
    }
    protected void ddl_Items_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Items.SelectedIndex > 0)
        {
            DataSet ds = new DataSet();
            string ICode = ddl_Items.SelectedValue;
            int lcid = Convert.ToInt32(ddl_Loc.SelectedValue);
            int stid = Convert.ToInt32(ddl_Store.SelectedValue);
            string invtype = RbtnLst_InvType.SelectedValue.ToString();
            ds = InventoryTransferDB.GetInventoryDetails(ICode,lcid,stid,invtype);
            pnl_inv.Visible = true;
            if (ds.Tables[0].Rows.Count == 1)
            {
                txt_ItemCode.Text=ds.Tables[0].Rows[0]["ItemCode"].ToString();
                txt_ItemName.Text=ds.Tables[0].Rows[0]["ItemName"].ToString();
                txt_ItemGroup.Text = ds.Tables[0].Rows[0]["ItemGroup"].ToString();
                //Utility.SetDDLValue(ddl_ItemStatus, ds.Tables[0].Rows[0]["ItemStatus"].ToString());
                txt_InventoryNo.Text = ds.Tables[0].Rows[0]["InventoryNo"].ToString();
                txt_Quantity.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                txt_TransQty.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                if (RbtnLst_InvType.SelectedValue == "GRPO")
                {
                    ViewState["itno"] = ds.Tables[0].Rows[0]["ItemNo"].ToString();
                    ViewState["grstore"] = ds.Tables[0].Rows[0]["StoreID"].ToString();
                }
                if (ds.Tables[0].Rows[0]["ManageBySerNo"].ToString().ToLower() == "true")
                {
                    chk_MSno.Checked = true;
                }
                else
                {
                    chk_MSno.Checked = false;
                }
            }
            if (invtype == "GRPO")
            {
                DataTable dthard = new DataTable();
                DataColumn dc = new DataColumn("SerialNum", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("MfrSerialNum", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("MfrDate", typeof(System.DateTime));
                dthard.Columns.Add(dc);
                dc = new DataColumn("ExpiryDate", typeof(System.DateTime));
                dthard.Columns.Add(dc);
                dc = new DataColumn("MfrWarantyStartDt", typeof(System.DateTime));
                dthard.Columns.Add(dc);
                dc = new DataColumn("MfrWarantyEndDt", typeof(System.DateTime));
                dthard.Columns.Add(dc);
                dc = new DataColumn("Manufactrer", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("MakeType", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("PurchaseDate", typeof(System.DateTime));
                dthard.Columns.Add(dc);
                dc = new DataColumn("InvoiceNo", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("Invoicedate", typeof(System.DateTime));
                dthard.Columns.Add(dc);
                //
                dc = new DataColumn("ModelNo", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("ConfigDetail", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("Remarks", typeof(System.String));
                dthard.Columns.Add(dc);
                dc = new DataColumn("InvSerialID", typeof(System.Int32));
                dthard.Columns.Add(dc);
                dc = new DataColumn("SerialNum1", typeof(System.String));
                dthard.Columns.Add(dc);
               
           

                int ccount = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows[0]["ManageBySerNo"].ToString().ToLower() == "true")
                    {
                        ccount = Convert.ToInt32(ds.Tables[0].Rows[0]["Quantity"].ToString());
                    }
                    else
                    {
                        ccount = 1;
                    }
                }
                for (int r = 0; r < ccount; r++)
                {
                    DataRow dr = dthard.NewRow();                   
                    dthard.Rows.Add(dr);
                }
                GV_Details.DataSource = dthard;
                GV_Details.DataBind();
                ViewState["dtItem"] = dthard;

            }
            if (invtype == "Inventory")
            {
                if (ds.Tables[1].Rows.Count > 0)
                {
                    DataTable dthard = new DataTable();
                    DataColumn dc = new DataColumn("SerialNum", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("MfrSerialNum", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("MfrDate", typeof(System.DateTime));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("ExpiryDate", typeof(System.DateTime));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("MfrWarantyStartDt", typeof(System.DateTime));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("MfrWarantyEndDt", typeof(System.DateTime));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("Manufactrer", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("MakeType", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("PurchaseDate", typeof(System.DateTime));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("InvoiceNo", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("Invoicedate", typeof(System.DateTime));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("ModelNo", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("ConfigDetail", typeof(System.String));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("Remarks", typeof(System.String));
                    dthard.Columns.Add(dc);   
                    //
                    dc = new DataColumn("InvSerialID", typeof(System.Int32));
                    dthard.Columns.Add(dc);
                    dc = new DataColumn("SerialNum1", typeof(System.String));
                    dthard.Columns.Add(dc);

                    int ccount = 0;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["ManageBySerNo"].ToString().ToLower() == "true")
                        {
                            ccount = Convert.ToInt32(ds.Tables[0].Rows[0]["Quantity"].ToString());
                        }
                        else
                        {
                            ccount = 1;
                        }
                        
                        for (int r = 0; r < ccount; r++)
                        {
                            DataRow dr = dthard.NewRow();
                            dr[14] = ds.Tables[1].Rows[r]["InvSerialID"].ToString();
                            dr[15] = ds.Tables[1].Rows[r]["SerialNum1"].ToString();
                            //if (ds.Tables[1].Rows[r]["SerialNum1"].ToString() != "NULL")
                            //{
                            //    dr[15] = ds.Tables[1].Rows[r]["SerialNum1"].ToString();
                            //}
                            //else
                            //{
                            //    dr[15] = string.Empty;
                            //}
                            dthard.Rows.Add(dr);
                        }
                    }
                    GV_Details.DataSource = dthard;
                    GV_Details.DataBind();
                    ViewState["dtItem"] = dthard;
                }
            }
            //if (ds.Tables[1].Rows.Count > 0)
            //{
            //    GV_Details.DataSource = ds.Tables[1];
            //    GV_Details.DataBind();
            //}
        }
        else
        {
            pnl_inv.Visible = false;            
        }
    }
    protected void lbtn_Transfer_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        if (Convert.ToInt32(ddl_Loc.SelectedValue) == Convert.ToInt32(ddl_LocTo.SelectedValue))
        {
            if (RbtnLst_InvType.SelectedValue == "Inventory")
            {
                if (Convert.ToInt32(ddl_Store.SelectedValue) == Convert.ToInt32(ddl_StoreTo.SelectedValue))
                {
                    lbl_Msg.Text = "Transfer Cannot be done on same store";
                    return;
                }
            }
            else if (RbtnLst_InvType.SelectedValue == "GRPO")
            {
                if (Convert.ToInt32(ViewState["grstore"].ToString()) == Convert.ToInt32(ddl_StoreTo.SelectedValue))
                {
                    lbl_Msg.Text = "Transfer Cannot be done on same store";
                    return;
                }
            }
        }

        int itmqty = Convert.ToInt32(txt_Quantity.Text.Trim());
        int trsqty = Convert.ToInt32(txt_TransQty.Text.Trim());
        int cnt = 0;
        if (itmqty < trsqty)
        {
            lbl_Msg.Text = "Transfered Quantity can not be greater than total quantity";
            return;
        }
        if (itmqty ==0 && trsqty==0)
        {
            lbl_Msg.Text = "No quantity is available to transfer!";
            return;
        }
        for (int i = 0; i < GV_Details.Rows.Count; i++)
        {
            CheckBox chk = (CheckBox)GV_Details.Rows[i].FindControl("chk_trans");
            if (chk != null && chk.Checked)
            {
                cnt++;
            }
        }
        if (cnt != trsqty && cnt>0)
        {
            if (chk_MSno.Checked)
            {
                lbl_Msg.Text = "Checked Items not Equal to Transfered quantity!";
                return;
            }
        }
        if (cnt == 0)
        {
            lbl_Msg.Text = "There is no Items to Transfered !";
            return;
        }
        else
        {
            try
            {
                if (RbtnLst_InvType.SelectedValue == "Inventory")
                {
                    //------ Inventory Transfer Header Level Details
                    InventoryTransfer objInvTrsn = new InventoryTransfer();
                    objInvTrsn.InvTransID = 0;
                    objInvTrsn.InventoryNo = Convert.ToInt32(txt_InventoryNo.Text.Trim());
                    objInvTrsn.ItemCode = txt_ItemCode.Text.Trim();
                    objInvTrsn.ItemName = txt_ItemName.Text.Trim();
                    objInvTrsn.ItemGroup = txt_ItemGroup.Text.Trim();
                    if (chk_MSno.Checked)
                    {
                        objInvTrsn.ManageBySerNo = true;
                    }
                    else
                    {
                        objInvTrsn.ManageBySerNo = false;
                    }
                    objInvTrsn.FromLocID = Convert.ToInt32(ddl_Loc.SelectedValue);
                    objInvTrsn.FromStoreID = Convert.ToInt32(ddl_Store.SelectedValue);
                    objInvTrsn.ToLocID = Convert.ToInt32(ddl_LocTo.SelectedValue);
                    objInvTrsn.ToStoreID = Convert.ToInt32(ddl_StoreTo.SelectedValue);
                    objInvTrsn.TransferQty = Convert.ToInt32(txt_TransQty.Text.Trim());
                    //if (ddl_ItemStatus.SelectedIndex > 0)
                    //{
                    //    objInvTrsn.ItemStatus = ddl_ItemStatus.SelectedValue.ToString();
                    //}
                    //else
                    //{
                    //    objInvTrsn.ItemStatus = string.Empty;
                    //}
                    objInvTrsn.TransBy = myProfile.UserID;

                    //------Inventory Transfer child Level Details
                    int j = 0;
                    InventoryTransferSerial[] objInvTransSerial = new InventoryTransferSerial[cnt];
                    for (int r = 0; r < GV_Details.Rows.Count; r++)
                    {
                        CheckBox chk = (CheckBox)GV_Details.Rows[r].FindControl("chk_trans");
                        if (chk != null && chk.Checked)
                        {
                            objInvTransSerial[j] = new InventoryTransferSerial();
                            objInvTransSerial[j].ItmTransSerialID = 0;
                            objInvTransSerial[j].InvSerialID = Convert.ToInt32(GV_Details.Rows[r].Cells[15].Text.Trim());
                            objInvTransSerial[j].ItemCode = txt_ItemCode.Text.Trim();
                            objInvTransSerial[j].SerialNum = GV_Details.Rows[r].Cells[16].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                            j++;
                        }
                    }
                    if (j > 0)
                    {
                        //-----Call the Add/update Method
                        int result = InventoryTransferDB.AddUpdateInventoryTransfer(objInvTrsn, objInvTransSerial);
                        lbl_Msg.Text = objInvTrsn.StrMsg;
                        if (result == 1)
                        {
                            lbl_Msg.ForeColor = System.Drawing.Color.Green;
                            lbtn_Transfer.Enabled = false;
                        }
                        else
                        {
                            lbl_Msg.ForeColor = System.Drawing.Color.Red;
                            lbtn_Transfer.Enabled = true;
                        }
                    }
                }
                else if (RbtnLst_InvType.SelectedValue == "GRPO")
                {
                    //------ GRPO Transfer Header Level Details
                    GRPOTransfer objGrpoTrsn = new GRPOTransfer();
                    objGrpoTrsn.InventoryNo = 0;
                    objGrpoTrsn.GRPONo =Convert.ToInt32(txt_InventoryNo.Text.Trim());
                    objGrpoTrsn.ItemCode = txt_ItemCode.Text.Trim();
                    objGrpoTrsn.ItemName = txt_ItemName.Text.Trim();
                    objGrpoTrsn.ItemGroup = txt_ItemGroup.Text.Trim();
                    objGrpoTrsn.TransferQty = Convert.ToInt32(txt_TransQty.Text.Trim());
                    if (chk_MSno.Checked)
                    {
                        objGrpoTrsn.ManageBySerNo = true;
                    }
                    else
                    {
                        objGrpoTrsn.ManageBySerNo = false;
                    }
                    objGrpoTrsn.LocID = Convert.ToInt32(ddl_LocTo.SelectedValue);
                    objGrpoTrsn.StoreID = Convert.ToInt32(ddl_StoreTo.SelectedValue);
                    objGrpoTrsn.TransBy = myProfile.UserID;

                    //------GRPO Transfer child Level Details
                    int j = 0;
                    GRPOInventorySerial[] objGrpoInvSerial = new GRPOInventorySerial[cnt];
                    for (int r = 0; r < GV_Details.Rows.Count; r++)
                    {
                        CheckBox chk = (CheckBox)GV_Details.Rows[r].FindControl("chk_trans");
                        string serialnum=string.Empty;
                        string mfrserno = string.Empty;
                        string mfrdate=string.Empty;
                        string expdate=string.Empty;
                        string mfrwarstdate=string.Empty;
                        string mfrwarenddate=string.Empty;
                        string manufacturer=string.Empty;
                        string maketype=string.Empty;
                        string purdate=string.Empty;
                        int refgrpono = Convert.ToInt32(txt_InventoryNo.Text.Trim());
                        string invoiceno=string.Empty;
                        string invoicedate=string.Empty;
                        string remarks=string.Empty;
                        string modelno = string.Empty;
                        string configdetail = string.Empty;

                        TextBox txt = (TextBox)GV_Details.Rows[r].Cells[1].FindControl("txt_SerialNum");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            serialnum = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[2].FindControl("txt_MfrSrNum");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            mfrserno = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[3].FindControl("txt_MfrDate");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            mfrdate = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[4].FindControl("txt_ExpiryDate");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            expdate = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[5].FindControl("txt_MfrWarrStrDate");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            mfrwarstdate = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[6].FindControl("txt_MfrWarrEndDate");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            mfrwarenddate = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[7].FindControl("txt_Manufacturer");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            manufacturer = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[8].FindControl("txt_MakeType");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            maketype = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[9].FindControl("txt_purdate");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            purdate = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[10].FindControl("txt_InvoiceNo");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            invoiceno = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[11].FindControl("txt_InvoiceDate");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            invoicedate = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[12].FindControl("txt_Remarks");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            remarks = txt.Text.Trim();

                        txt = (TextBox)GV_Details.Rows[r].Cells[15].FindControl("txt_ModelNo");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            modelno = txt.Text.Trim();
                        txt = (TextBox)GV_Details.Rows[r].Cells[16].FindControl("txt_ConfigDetail");
                        if (txt != null && txt.Text.Trim() != string.Empty)
                            configdetail = txt.Text.Trim();


                        if (chk != null && chk.Checked)
                        {
                            objGrpoInvSerial[j] = new GRPOInventorySerial();
                            objGrpoInvSerial[j].ItemCode = txt_ItemCode.Text.Trim();
                            objGrpoInvSerial[j].SerialNum = serialnum;
                            objGrpoInvSerial[j].MfrSerialNum = mfrserno;
                            objGrpoInvSerial[j].MfrDate = mfrdate;
                            objGrpoInvSerial[j].ExpireDate = expdate;
                            objGrpoInvSerial[j].MfrWarantyStartDt = mfrwarstdate;
                            objGrpoInvSerial[j].MfrWarantyEndDt = mfrwarenddate;
                            objGrpoInvSerial[j].Manufacturer = manufacturer;
                            objGrpoInvSerial[j].MakeType = maketype;
                            objGrpoInvSerial[j].PurchaseDate = purdate;
                            objGrpoInvSerial[j].GRPONo = refgrpono;
                            objGrpoInvSerial[j].InvoiceNo = invoiceno;
                            objGrpoInvSerial[j].Invoicedate = invoicedate;
                            objGrpoInvSerial[j].Remarks = remarks;
                            //
                            objGrpoInvSerial[j].ModelNo =modelno;
                            objGrpoInvSerial[j].ConfigDetail=configdetail;
                            objGrpoInvSerial[j].TransBy = myProfile.UserID;                            
                            j++;
                        }
                    }
                    if (j > 0)
                    {
                        //-----Call the Add/update Method
                        int result = InventoryTransferDB.AddUpdateGRPOTransfer(objGrpoTrsn, objGrpoInvSerial);
                        lbl_Msg.Text = objGrpoTrsn.StrMsg;
                        if (result == 1)
                        {
                            lbl_Msg.ForeColor = System.Drawing.Color.Green;
                            lbtn_Transfer.Enabled = false;
                        }
                        else
                        {
                            lbtn_Transfer.Enabled = true;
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
        
    }
    protected void GV_Details_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox txt_Mfrdate = (TextBox)e.Row.FindControl("txt_MfrDate");
            TextBox txt_Expdate = (TextBox)e.Row.FindControl("txt_ExpiryDate");
            TextBox txt_MfrWSdate = (TextBox)e.Row.FindControl("txt_MfrWarrStrDate");
            TextBox txt_MfrWEdate = (TextBox)e.Row.FindControl("txt_MfrWarrEndDate");
            TextBox txt_Purdate = (TextBox)e.Row.FindControl("txt_purdate");
            TextBox txt_Invdate = (TextBox)e.Row.FindControl("txt_InvoiceDate");
            TextBox txt_Mfrsrno = (TextBox)e.Row.FindControl("txt_MfrSrNum");

            if (RbtnLst_InvType.SelectedValue == "GRPO")
            {
                if (txt_Mfrsrno != null && ViewState["itno"] != null)
                {
                    txt_Mfrsrno.Text = ViewState["itno"].ToString();
                    //txtitno.Attributes.Add("ReadOnly", "True");

                }
            }

            //System.Web.UI.HtmlControls.HtmlImage img_mfgdate = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("img_MfgDate");
            //System.Web.UI.HtmlControls.HtmlImage img_expdate = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("img_ExpDate");
            //System.Web.UI.HtmlControls.HtmlImage img_mfrwsdate = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("img_MfrWarrStrDate");
            //System.Web.UI.HtmlControls.HtmlImage img_mfrwedate = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("img_MfrWarrEndDate");
            //System.Web.UI.HtmlControls.HtmlImage img_purdate = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("img_PurDate");
            //System.Web.UI.HtmlControls.HtmlImage img_invdate = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("img_InvoiceDate");

            //img_mfgdate.Attributes.Add("onclick", "displayCalendar(" + txt_Mfrdate.ClientID + ",'dd/mm/yyyy'," + txt_Mfrdate.ClientID + ")");
            //img_expdate.Attributes.Add("onclick", "displayCalendar(" + txt_Expdate.ClientID + ",'dd/mm/yyyy'," + txt_Expdate.ClientID + ")");
            //img_mfrwsdate.Attributes.Add("onclick", "displayCalendar(" + txt_MfrWSdate.ClientID + ",'dd/mm/yyyy'," + txt_MfrWSdate.ClientID + ")");
            //img_mfrwedate.Attributes.Add("onclick", "displayCalendar(" + txt_MfrWEdate.ClientID + ",'dd/mm/yyyy'," + txt_MfrWEdate.ClientID + ")");
            //img_purdate.Attributes.Add("onclick", "displayCalendar(" + txt_Purdate.ClientID + ",'dd/mm/yyyy'," + txt_Purdate.ClientID + ")");
            //img_invdate.Attributes.Add("onclick", "displayCalendar(" + txt_Invdate.ClientID + ",'dd/mm/yyyy'," + txt_Invdate.ClientID + ")");



            //CheckBox chk = (CheckBox)e.Row.Cells[0].FindControl("chk_trans");
            //if (e.Row.Cells[4].Text != "0")
            //{
            //    chk.Checked = false;
            //    chk.Enabled = false;
            //}
            //else
            //{
            //    chk.Checked = true;
            //    chk.Enabled = true;
            //}
        }
    }
    protected void GV_Details_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (RbtnLst_InvType.SelectedValue == "Inventory")
            {
                
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;
                e.Row.Cells[11].Visible = false;
                e.Row.Cells[12].Visible = false;
                e.Row.Cells[13].Visible = false;
                e.Row.Cells[14].Visible = false;
                e.Row.Cells[15].Visible = true;

                if (chk_MSno.Checked)
                {
                    e.Row.Cells[16].Visible = true;
                }
                else
                {
                    e.Row.Cells[16].Visible = false;
                }
            }
            else if (RbtnLst_InvType.SelectedValue == "GRPO")
            {
                if (chk_MSno.Checked)
                {
                    e.Row.Cells[1].Visible = true;
                }
                else
                {
                    e.Row.Cells[1].Visible = false;
                }
                //e.Row.Cells[1].Visible = true;
                e.Row.Cells[2].Visible = true;
                e.Row.Cells[3].Visible = true;
                e.Row.Cells[4].Visible = true;
                e.Row.Cells[5].Visible = true;
                e.Row.Cells[6].Visible = true;
                e.Row.Cells[7].Visible = true;
                e.Row.Cells[8].Visible = true;
                e.Row.Cells[9].Visible = true;
                e.Row.Cells[10].Visible = true;
                e.Row.Cells[11].Visible = true;
                e.Row.Cells[12].Visible = true;
                e.Row.Cells[13].Visible = true;
                e.Row.Cells[14].Visible = true;
                e.Row.Cells[15].Visible = false;
                e.Row.Cells[16].Visible = false;
            }
        }
    }
    protected void lbtn_Close_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
    protected void RbtnLst_InvType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(RbtnLst_InvType.SelectedValue=="GRPO")
        {
            lbl_Text.ForeColor = System.Drawing.Color.Black;
            lbl_Text.Font.Bold = false;
            lbl_Text.Text = "PO NO";

        }
        else if (RbtnLst_InvType.SelectedValue=="Inventory")
        {
            lbl_Text.ForeColor = System.Drawing.Color.Black;
            lbl_Text.Font.Bold = false;
            lbl_Text.Text = "Store";
        }
        Utility.SetDDLValue(ddl_Loc, "0");
        ddl_Loc_SelectedIndexChanged(new object(), new EventArgs());
        pnl_inv.Visible = false;        
    }
   
}
