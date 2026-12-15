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

public partial class Admin_SystemDetail : System.Web.UI.Page
{
    MyProfile myProfile;
    string icode = string.Empty;
    int m_lc = 0;
    int m_st = 0;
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
            clsDropDownList.FillDDL(ddl_SystemLoc, Constants.tblLocation, "LocID", "LocName");
            clsDropDownList.FillDDL(ddl_SystemType, Constants.tblSystemType, "TypeID", "TypeDesc");
            if (Request.QueryString["lc"] != null && Request.QueryString["st"] != null)
            {
                m_lc = Convert.ToInt32(Request.QueryString["lc"].ToString());
                m_st = Convert.ToInt32(Request.QueryString["st"].ToString());
            }
            if (Request.QueryString["sid"] != null && Request.QueryString["sid"].ToString().Trim() == "0")
            {
                this.GetHardwareDetail();
                txt_SystemID.Enabled = true;
                btn_hwSelect.Enabled = false;
            }
            else
            {
                txt_SystemID.Enabled = false;
                btn_hwSelect.Enabled = true;
                ltl_Head.Text = "Edit System";
                ViewState["sid"] = Request.QueryString["sid"].ToString();
                this.SystemDetails(ViewState["sid"].ToString(), m_lc, m_st);
            }
            //ViewState["lc"] = "0";

            //this.bindHardwareGrid();
            this.bindSoftwareGrid();
        }
    }

    #region Method Definition
    public void SystemDetails(string Sysid, int mlc, int mst)
    {
        ViewState["lc"] = mlc;

        this.bindHardwareGrid();
        DataSet ds = new DataSet();
        ds = CreateSystemDB.GetCreateSystemData(Sysid, mlc, mst);
        if (ds.Tables[0].Rows.Count > 0)
        {
            txt_SystemID.Text = ds.Tables[0].Rows[0]["SystemID"].ToString();
            txt_SystemName.Text = ds.Tables[0].Rows[0]["SystemName"].ToString();
            Utility.SetDDLValue(ddl_SystemType, ds.Tables[0].Rows[0]["SystemType"].ToString());
            Utility.SetDDLValue(ddl_SystemLoc, ds.Tables[0].Rows[0]["LocID"].ToString());
        }
        if (ds.Tables[1].Rows.Count > 0)
        {
            DataTable dtItem = new DataTable();
            dtItem = ds.Tables[1];
            for (int r = dtItem.Rows.Count; r < 5; r++)
            {
                DataRow dr = ds.Tables[1].NewRow();
                dr[0] = 0;
                dtItem.Rows.Add(dr);
            }
            gv_HwDetail.DataSource = dtItem;
            gv_HwDetail.DataBind();
            ViewState["dtItem"] = dtItem;
        }
        else
        {
            this.GetHardwareDetail();
        }
        if (ds.Tables[2].Rows.Count > 0)
        {
            DataTable dtSoft = new DataTable();
            dtSoft = ds.Tables[2];
            Gv_SwDetails.DataSource = dtSoft;
            Gv_SwDetails.DataBind();
        }
        else
        {
        }
        //ddl_SystemLoc_SelectedIndexChanged(new object(), new EventArgs());

        for (int i = 0; i < gv_HwDetail.Rows.Count; i++)
        {
            DropDownList ddl = (DropDownList)gv_HwDetail.Rows[i].FindControl("ddl_Store");
            DropDownList ddl_StoreTo = (DropDownList)gv_HwDetail.Rows[i].FindControl("ddl_StoreTo");
            string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue;
            clsDropDownList.FillDDL(ddl, qrystore);
            string qryStoreTo = string.Empty;
            //string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue;
            //clsDropDownList.FillDDL(ddl, qrystore);
            if (gv_HwDetail.Rows[i].Cells[2].Text.Trim() == "0")
            {
                qryStoreTo = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue + " and StoreName='System Store'";
            }
            else
            {
                qryStoreTo = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue;
            }
            //string qryStoreTo = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue + " and StoreName='System Store'";
            clsDropDownList.FillDDL(ddl_StoreTo, qryStoreTo);
        }

        DataTable dt = new DataTable();
        dt = ds.Tables[1];
        for (int r = 0; r < dt.Rows.Count; r++)
        {
            if (ds.Tables[1].Rows[r]["StoreID"].ToString() != string.Empty)
            {
                string itcode = ds.Tables[1].Rows[r]["ItemCode"].ToString();
                string srno = ds.Tables[1].Rows[r]["SerialNum"].ToString();
                DropDownList ddl = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_Store");
                DropDownList ddl_Storeto = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_StoreTo");
                Utility.SetDDLValue(ddl, ds.Tables[1].Rows[r]["StoreID"].ToString());
                Utility.SetDDLValue(ddl_Storeto, ds.Tables[1].Rows[r]["StoreTo"].ToString());

                DropDownList ddl1 = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_SerialNum");
                //string strserial = "select SerialNum as 'ID', SerialNum as 'NAME' from InventorySerial where ItemCode='" + itcode + "'";

                string strserial = "select serialnum as ID, serialnum as NAME from inventoryserial where Itemcode='" + itcode + " '" + "and SerialNum='" + srno + "'";
                strserial += " union all select serialnum as ID,serialnum as NAME from inventoryserial where serialcheck=0 ";

                clsDropDownList.FillDDL(ddl1, strserial);

                Utility.SetDDLValue(ddl1, ds.Tables[1].Rows[r]["SerialNum"].ToString());
                //ddl_Store_SelectedIndexChanged(new object(), new EventArgs());
                //Utility.SetDDLValue(ddl, ds.Tables[1].Rows[r]["StoreID"].ToString());
                //ViewState["ddlStore"] = ddl;
                //ViewState["ddlStore"] = ds.Tables[1].Rows[r]["StoreID"].ToString();
                //ViewState["ddlSnum"]

            }
        }
    }
    public void GetHardwareDetail()
    {
        //Hardware Items details---Old Code
        /*DataTable dthard = new DataTable();
        DataColumn dc = new DataColumn("SysHwID", typeof(System.Int32));
        dthard.Columns.Add(dc);        
        dc = new DataColumn("ItemCode", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ItemName", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ItemGroup", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("StoreID", typeof(System.Int32));
        dthard.Columns.Add(dc);
        dc = new DataColumn("MfrDate", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("Quantity", typeof(System.Int32));
        dthard.Columns.Add(dc);
        dc = new DataColumn("AvailQty", typeof(System.Int32));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ManageSerialStatus", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("SerialNum", typeof(System.String));
        dthard.Columns.Add(dc);*/

        //New Code---

        DataTable dthard = new DataTable();
        DataColumn dc = new DataColumn("SysHwID", typeof(System.Int32));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ItemCode", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ItemName", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ItemGroup", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ManageBySerNo", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("AvailQty", typeof(System.Int32));
        dthard.Columns.Add(dc);
        dc = new DataColumn("UsedQuantity", typeof(System.Int32));
        dthard.Columns.Add(dc);
        dc = new DataColumn("SerialNum", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("MfrSerialNum", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("MfrDate", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ExpireDate", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("MfrWarantyStartDt", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("MfrWarantyEndDt", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("Manufacturer", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("MakeType", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("PurchaseDate", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("InvoiceNo", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("Invoicedate", typeof(System.DateTime));
        dthard.Columns.Add(dc);
        dc = new DataColumn("Remarks", typeof(System.String));
        dthard.Columns.Add(dc);


        for (int r = 0; r < 5; r++)
        {
            DataRow dr = dthard.NewRow();
            dr[0] = 0;
            dthard.Rows.Add(dr);
        }
        gv_HwDetail.DataSource = dthard;
        gv_HwDetail.DataBind();
        lbl_Msg.Text = gv_HwDetail.Columns.Count.ToString();
        ViewState["dtItem"] = dthard;
    }
    public void bindHardwareGrid()
    {
        //int lcid =Convert.ToInt32(ddl_SystemLoc.SelectedValue);
        DataSet ds = new DataSet();
        ds = CreateSystemDB.GetItemDetails(Convert.ToInt32(ViewState["lc"]));
        if (ds.Tables[0].Rows.Count > 0)
        {
            gv_Hw.DataSource = ds;
            gv_Hw.DataBind();
            btn_hwSelect.Enabled = true;
        }
        else
        {
            gv_Hw.Visible = false;
            btn_hwSelect.Enabled = false;
        }
    }
    public void bindSoftwareGrid()
    {
        DataSet ds = new DataSet();
        ds = CreateSystemDB.GetSoftwareDetails();
        if (ds.Tables[0].Rows.Count > 0)
        {
            gv_Sw.DataSource = ds;
            gv_Sw.DataBind();
            btn_gdselect.Enabled = true;
        }
        else
        {
            btn_gdselect.Enabled = false;
        }
    }
    #endregion

    protected void gv_HwDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[2].Text.Trim() != "0")
            {
                e.Row.Cells[0].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            }
            //PostBackTrigger fullpagetriger = new PostBackTrigger();

            e.Row.Cells[1].Text = Convert.ToString(e.Row.RowIndex + 1);
            DropDownList ddl = (DropDownList)e.Row.FindControl("ddl_Store");
            ddl.Items.Insert(0, new ListItem("---- Select ----", "0"));
            DropDownList ddl_storeTo = (DropDownList)e.Row.FindControl("ddl_StoreTo");
            ddl_storeTo.Items.Insert(0, new ListItem("---- Select ----", "0"));
            //string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue;
            //clsDropDownList.FillDDL(ddl, qrystore);
            //clsDropDownList.FillDDL(ddl_sysstore, qrystore);


            //ScriptManager sm1 = (ScriptManager)Page.Master.FindControl("ScriptManager1");
            //sm1.RegisterAsyncPostBackControl(ddl);
            //sm1.RegisterPostBackControl(ddl);
            //fullpagetriger.ControlID = ddl.ID;
            //UpdatePanel1.Triggers.Add(fullpagetriger);
        }
    }
    protected void ddl_SystemLoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_SystemLoc.SelectedIndex > 0)
        {
            pnl_hide.Visible = true;
            for (int i = 0; i < gv_HwDetail.Rows.Count; i++)
            {
                DropDownList ddl = (DropDownList)gv_HwDetail.Rows[i].FindControl("ddl_Store");
                DropDownList ddl_StoreTo = (DropDownList)gv_HwDetail.Rows[i].FindControl("ddl_StoreTo");
                if (ddl != null)
                {

                    string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue;
                    clsDropDownList.FillDDL(ddl, qrystore);

                }
                if (ddl_StoreTo != null)
                {

                    string qryStoreTo = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLoc.SelectedValue + " and StoreName='System Store'";
                    clsDropDownList.FillDDL(ddl_StoreTo, qryStoreTo);

                }
            }
            ViewState["lc"] = Convert.ToInt32(ddl_SystemLoc.SelectedValue);
            //this.GetHardwareDetail();
            this.bindHardwareGrid();

        }
        else
        {
            pnl_hide.Visible = false;
        }

    }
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

        for (int r = 0; r < gv_HwDetail.Rows.Count; r++)
        {
            try
            {
                string itemcode = string.Empty;
                string itemname = string.Empty;
                string itemgroup = string.Empty;
                int quantity = 0;
                int store = 0;
                int storeto = 0;
                int availqty = 0;
                string serno = string.Empty;
                TextBox txt = (TextBox)gv_HwDetail.Rows[r].Cells[3].FindControl("txt_ItemCode");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemcode = txt.Text.Trim();

                txt = (TextBox)gv_HwDetail.Rows[r].FindControl("txt_Quantity");
                if (txt != null && txt.Text.Trim() != string.Empty && txt.Text.Trim() != "0")
                    quantity = Convert.ToInt32(txt.Text.Trim());

                DropDownList ddl = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_Store");
                if (ddl != null && ddl.SelectedIndex > 0)
                    store = Convert.ToInt32(ddl.SelectedValue);
                DropDownList ddlSto = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_StoreTo");
                if (ddlSto != null && ddlSto.SelectedIndex > 0)
                    storeto = Convert.ToInt32(ddlSto.SelectedValue);
                DropDownList ddl1 = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_SerialNum");
                if (ddl1 != null && ddl1.SelectedIndex > 0)
                    serno = ddl1.SelectedValue.ToString();
                if (gv_HwDetail.Rows[r].Cells[8].Text.Replace("&nbsp;", "").Replace("&amp;", "&") != string.Empty)
                {
                    availqty = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[8].Text.Trim());
                }
                if (itemcode == string.Empty && store == 0)
                {
                    isCount++;
                    isCheck = false;
                }
                else
                {
                    isCheck = true;
                }
                if (itemcode != string.Empty && store > 0)
                {
                    isValid++;
                }
                if (isCheck)
                {
                    if ((itemcode == string.Empty) && ((store == 0) || (store > 0)) && ((storeto == 0) || (storeto > 0)))
                    {
                        lbl_Msg.Text = "ItemDetails can not be Empty";
                        return;
                    }
                    else if ((itemcode != string.Empty) && (store == 0) && ((storeto == 0) || (storeto > 0)))
                    {
                        lbl_Msg.Text = "To Store can not be Empty";
                        return;
                    }
                    else if ((itemcode != string.Empty) && (store == 0 || store > 0) && (storeto == 0))
                    {
                        lbl_Msg.Text = "From Store can not be Empty";
                        return;
                    }
                    else if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "yes")
                    {
                        if (serno == string.Empty)
                        {
                            lbl_Msg.Text = "Please select Serial No...";
                            return;
                        }
                    }
                    else if (availqty == 0 && quantity > 0)
                    {
                        lbl_Msg.Text = "No quantity available..";
                        return;
                    }
                    else if (availqty < quantity)
                    {
                        lbl_Msg.Text = "Quantity is excess";
                        return;
                    }
                }

            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
        if (isValid == 0 && isCount == gv_HwDetail.Rows.Count)
        {
            lbl_Msg.Text = "There is No Hardware Details to submit";
            return;
        }
        if (Gv_SwDetails.Rows.Count == 0)
        {
            lbl_Msg.Text = "There is No Software Details to submit";
            return;
        }
        try
        {
            CreateSystem objCreateSys = new CreateSystem();
            if (ViewState["sid"] != null)
            {
                objCreateSys.SystemID = ViewState["sid"].ToString();
                objCreateSys.TransMode = 'U';
            }
            else
            {
                objCreateSys.SystemID = txt_SystemID.Text.Trim();
                objCreateSys.TransMode = 'I';
            }
            objCreateSys.SystemName = txt_SystemName.Text.Trim();
            objCreateSys.SystemType = Convert.ToInt32(ddl_SystemType.SelectedValue);
            objCreateSys.LocID = Convert.ToInt32(ddl_SystemLoc.SelectedValue);
            objCreateSys.TransBy = myProfile.UserID;

            int j = 0;
            int p = 0;
            SysCreateLine1[] objHwDetail = new SysCreateLine1[isValid];
            for (int r = 0; r < gv_HwDetail.Rows.Count; r++)
            {
                string itemcode = string.Empty;
                int sysHwid = 0;
                int store = 0;
                int storeto = 0;
                string serno = string.Empty;
                int quantity = 0;


                TextBox txt = (TextBox)gv_HwDetail.Rows[r].Cells[3].FindControl("txt_ItemCode");
                if (txt != null && txt.Text.Trim() != string.Empty)
                    itemcode = txt.Text.Trim();

                txt = (TextBox)gv_HwDetail.Rows[r].FindControl("txt_Quantity");
                if (txt != null && txt.Text.Trim() != string.Empty && txt.Text.Trim() != "0")
                    quantity = Convert.ToInt32(txt.Text.Trim());

                DropDownList ddl = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_Store");
                if (ddl != null && ddl.SelectedIndex > 0)
                    store = Convert.ToInt32(ddl.SelectedValue);

                DropDownList ddlSto = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_StoreTo");
                if (ddlSto != null && ddlSto.SelectedIndex > 0)
                    storeto = Convert.ToInt32(ddlSto.SelectedValue);

                if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "yes")
                {
                    DropDownList ddl1 = (DropDownList)gv_HwDetail.Rows[r].FindControl("ddl_SerialNum");
                    if (ddl1 != null && ddl1.SelectedIndex > 0)
                        serno = ddl1.SelectedValue.ToString();
                }
                else if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "no")
                {
                    serno = string.Empty;
                }


                sysHwid = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[2].Text.Trim());

                if (itemcode != string.Empty && store > 0)
                {
                    objHwDetail[j] = new SysCreateLine1();
                    objHwDetail[j].SysHwID = sysHwid;
                    objHwDetail[j].SystemID = txt_SystemID.Text.Trim();
                    objHwDetail[j].ItemCode = itemcode;
                    objHwDetail[j].ItemName = gv_HwDetail.Rows[r].Cells[4].Text.Trim();
                    objHwDetail[j].ItemGroup = gv_HwDetail.Rows[r].Cells[5].Text.Trim();

                    if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "yes")
                    {
                        objHwDetail[j].ManageSerialStatus = true;
                        objHwDetail[j].SerialNum = serno;
                        objHwDetail[j].MfrSerialNum = gv_HwDetail.Rows[r].Cells[11].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].MfrDate = gv_HwDetail.Rows[r].Cells[12].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].ExpireDate = gv_HwDetail.Rows[r].Cells[13].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].MfrWarantyStartDt = gv_HwDetail.Rows[r].Cells[14].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].MfrWarantyEndDt = gv_HwDetail.Rows[r].Cells[15].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].Manufacturer = gv_HwDetail.Rows[r].Cells[16].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].MakeType = gv_HwDetail.Rows[r].Cells[17].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].PurchaseDate = gv_HwDetail.Rows[r].Cells[18].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].InvNo = gv_HwDetail.Rows[r].Cells[19].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].invdate = gv_HwDetail.Rows[r].Cells[20].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                        objHwDetail[j].remarks = gv_HwDetail.Rows[r].Cells[21].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    }
                    else if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "no")
                    {
                        objHwDetail[j].ManageSerialStatus = false;
                        objHwDetail[j].SerialNum = string.Empty;
                        objHwDetail[j].MfrSerialNum = string.Empty;
                        objHwDetail[j].MfrDate = string.Empty;
                        objHwDetail[j].ExpireDate = string.Empty;
                        objHwDetail[j].MfrWarantyStartDt = string.Empty;
                        objHwDetail[j].MfrWarantyEndDt = string.Empty;
                        objHwDetail[j].Manufacturer = string.Empty;
                        objHwDetail[j].MakeType = string.Empty;
                        objHwDetail[j].PurchaseDate = string.Empty;
                        objHwDetail[j].InvNo = string.Empty;
                        objHwDetail[j].invdate = string.Empty;
                        objHwDetail[j].remarks = string.Empty;
                    }
                    objHwDetail[j].StoreID = store;
                    objHwDetail[j].StoreTo = storeto;
                    objHwDetail[j].Quantity = quantity;

                    objHwDetail[j].TransBy = myProfile.UserID;
                    j++;
                }

            }
            SysCreateLine2[] objSwDetail = new SysCreateLine2[Gv_SwDetails.Rows.Count];
            for (int r = 0; r < Gv_SwDetails.Rows.Count; r++)
            {
                objSwDetail[p] = new SysCreateLine2();
                objSwDetail[p].SysSwID = Convert.ToInt32(Gv_SwDetails.Rows[r].Cells[1].Text);
                objSwDetail[p].SystemID = txt_SystemID.Text.Trim();
                objSwDetail[p].ProdID = Convert.ToInt32(Gv_SwDetails.Rows[r].Cells[2].Text);
                objSwDetail[p].ProdName = Gv_SwDetails.Rows[r].Cells[3].Text;
                objSwDetail[p].Version = Gv_SwDetails.Rows[r].Cells[4].Text;
                objSwDetail[p].SwType = Gv_SwDetails.Rows[r].Cells[5].Text;
                objSwDetail[p].TransBy = myProfile.UserID;
                p++;
            }
            if (j > 0 && p > 0)
            {
                int result = CreateSystemDB.AddUpdateCreateSystem(objCreateSys, objHwDetail, objSwDetail);
                lbl_Msg.Text = objCreateSys.StrMsg;
                if (result == 1)
                {
                    btn_submit.Enabled = false;
                }
                else
                {
                    btn_submit.Enabled = true;
                }
            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void btn_gdselect_Click(object sender, EventArgs e)
    {
        DataTable dtsoft = new DataTable();
        DataColumn dc = new DataColumn("SysSwID", typeof(System.Int32));
        dtsoft.Columns.Add(dc);
        dc = new DataColumn("ProdID", typeof(System.Int32));
        dtsoft.Columns.Add(dc);
        dc = new DataColumn("ProdName", typeof(System.String));
        dtsoft.Columns.Add(dc);
        dc = new DataColumn("Version", typeof(System.String));
        dtsoft.Columns.Add(dc);
        dc = new DataColumn("SwType", typeof(System.String));
        dtsoft.Columns.Add(dc);
        foreach (GridViewRow row in gv_Sw.Rows)
        {
            CheckBox chk = (CheckBox)row.Cells[0].FindControl("chk_sw");
            if (chk != null)
            {
                if (chk.Checked)
                {
                    DataRow dr = dtsoft.NewRow();
                    dr[0] = 0;
                    dr[1] = row.Cells[1].Text.Trim();
                    dr[2] = row.Cells[2].Text.Trim();
                    dr[3] = row.Cells[3].Text.Trim();
                    dr[4] = row.Cells[4].Text.Trim();
                    dtsoft.Rows.Add(dr);
                }
            }
        }
        Gv_SwDetails.DataSource = dtsoft;
        Gv_SwDetails.DataBind();
    }
    protected void gv_Hw_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            RadioButton rdo = (RadioButton)e.Row.Cells[0].FindControl("rbt_hw");
            if (rdo != null)
            {
                rdo.Attributes.Add("onclick", "SetUniqueRadioButton1('MyGroupName',this)");
            }
        }
    }
    protected void btn_hwSelect_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        foreach (GridViewRow row in gv_Hw.Rows)
        {
            RadioButton rd = (RadioButton)row.Cells[0].FindControl("rbt_hw");
            if (rd != null)
            {
                if (rd.Checked)
                {
                    for (int r = 0; r < gv_HwDetail.Rows.Count; r++)
                    {
                        TextBox txt_ICode = (TextBox)gv_HwDetail.Rows[r].Cells[3].FindControl("txt_ItemCode");
                        if (txt_ICode != null && txt_ICode.Text.Trim() == string.Empty)
                        {
                            txt_ICode.Text = row.Cells[1].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[4].Text = row.Cells[2].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[5].Text = row.Cells[3].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[6].Text = row.Cells[4].Text.Trim();
                            break;
                        }
                    }
                }
            }
        }
    }
    protected void Gv_SwDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void Gv_SwDetails_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
        }
    }
    protected void gv_Sw_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
    }
    protected void gv_HwDetail_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            //e.Row.Cells[0].Visible = false;

            //e.Row.Cells[2].Visible = false;
            //e.Row.Cells[21].Visible = false;
            //e.Row.Cells[14].Visible = false;
            //e.Row.Cells[15].Visible = false;
            //e.Row.Cells[16].Visible = false;
            //e.Row.Cells[17].Visible = false;
            //e.Row.Cells[18].Visible = false;
            //e.Row.Cells[19].Visible = false;
            //e.Row.Cells[20].Visible = false;
            //e.Row.Cells[22].Visible = false;

        }
        //else if (e.Row.RowType == DataControlRowType.Pager && e.Row.RowType == DataControlRowType.Footer)
        //{
        //    e.Row.Cells[21].Visible = false;
        //}
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[14].Visible = false;
            //e.Row.Cells[15].Visible = false;
            //e.Row.Cells[16].Visible = false;
            //e.Row.Cells[17].Visible = false;
            //e.Row.Cells[18].Visible = false;
            //e.Row.Cells[19].Visible = false;
            //e.Row.Cells[20].Visible = false;
            //e.Row.Cells[21].Visible = false;
            //if (e.Row.Cells[2].Text.Trim() != "0")
            //{
            //    e.Row.Cells[0].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //}
            //DropDownList ddl = (DropDownList)e.Row.FindControl("ddl_Store");
            //UpdatePanel1.Triggers.
        }
    }
    protected void gv_Sw_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (ViewState["sid"] != null)
            {
                DataSet ds = new DataSet();
                ds = CreateSystemDB.GetCreateSystemData(ViewState["sid"].ToString(), m_lc, m_st);
                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        if (ds.Tables[2].Rows[i]["ProdID"].ToString() == e.Row.Cells[1].Text.Trim())
                        {
                            CheckBox chk = (CheckBox)e.Row.Cells[0].FindControl("chk_sw");
                            chk.Checked = true;
                        }
                    }
                }
            }
        }
    }
    protected void gv_HwDetail_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox txt_ICode = (TextBox)gv_HwDetail.SelectedRow.Cells[3].FindControl("txt_ItemCode");
        DropDownList ddl_store = (DropDownList)gv_HwDetail.SelectedRow.FindControl("ddl_Store");
        DropDownList ddl_serialnum = (DropDownList)gv_HwDetail.SelectedRow.FindControl("ddl_SerialNum");
        TextBox txt_UsedQty = (TextBox)gv_HwDetail.SelectedRow.Cells[9].FindControl("txt_Quantity");
        if (gv_HwDetail.SelectedRow.Cells[2].Text.Trim() == "0")
        {
            txt_ICode.Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[2].Text = "0";
            gv_HwDetail.SelectedRow.Cells[4].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[5].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[6].Text = string.Empty;
            Utility.SetDDLValue(ddl_store, "0");
            gv_HwDetail.SelectedRow.Cells[8].Text = string.Empty;
            txt_UsedQty.Text = string.Empty;
            ddl_serialnum.Items.Clear();
            ddl_serialnum.Items.Insert(0, new ListItem("---- Select ----", "0"));
            gv_HwDetail.SelectedRow.Cells[11].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[12].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[13].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[14].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[15].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[16].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[17].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[18].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[19].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[20].Text = string.Empty;
            gv_HwDetail.SelectedRow.Cells[21].Text = string.Empty;
        }
        else
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Are you sure, to delete this record completely');", true);
            int syshwid = Convert.ToInt32(gv_HwDetail.SelectedRow.Cells[2].Text.Trim());
            string systemid = txt_SystemID.Text.Trim();
            string itemcode = txt_ICode.Text.Trim();
            string serno = ddl_serialnum.SelectedValue.ToString();
            string mgbysrno = gv_HwDetail.SelectedRow.Cells[6].Text.Trim();
            int result = CreateSystemDB.Delete_Hardware(syshwid, itemcode, systemid, serno, mgbysrno);
            if (result == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Record Deleted Successfully');", true);
                txt_ICode.Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[2].Text = "0";
                gv_HwDetail.SelectedRow.Cells[4].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[5].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[6].Text = string.Empty;
                Utility.SetDDLValue(ddl_store, "0");
                gv_HwDetail.SelectedRow.Cells[8].Text = string.Empty;
                txt_UsedQty.Text = string.Empty;
                ddl_serialnum.Items.Clear();
                ddl_serialnum.Items.Insert(0, new ListItem("---- Select ----", "0"));
                gv_HwDetail.SelectedRow.Cells[11].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[12].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[13].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[14].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[15].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[16].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[17].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[18].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[19].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[20].Text = string.Empty;
                gv_HwDetail.SelectedRow.Cells[21].Text = string.Empty;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Record Not Deleted !');", true);
            }
        }
        //TextBox txt_ICode = (TextBox)gv_HwDetail.SelectedRow.Cells[3].FindControl("txt_ItemCode");
        //TextBox txt_IName = (TextBox)gv_HwDetail.SelectedRow.Cells[4].FindControl("txt_ItemName");
        //TextBox txt_IGroup = (TextBox)gv_HwDetail.SelectedRow.Cells[5].FindControl("txt_ItemGroup");
        //DropDownList ddl = (DropDownList)gv_HwDetail.SelectedRow.Cells[6].FindControl("ddl_Store");
        //TextBox txt_mfgdate = (TextBox)gv_HwDetail.SelectedRow.Cells[7].FindControl("txt_MfgDate");
        //TextBox txt_Quantity = (TextBox)gv_HwDetail.SelectedRow.Cells[8].FindControl("txt_Quantity");
        //TextBox txt_AvailQty = (TextBox)gv_HwDetail.SelectedRow.Cells[9].FindControl("txt_AvailQty");
        //TextBox txt_ManageserialStatus = (TextBox)gv_HwDetail.SelectedRow.Cells[10].FindControl("txt_MgSerialStatus");
        //TextBox txt_SerialNum = (TextBox)gv_HwDetail.SelectedRow.Cells[11].FindControl("txt_SerialNum"); 
        //txt_ICode.Text = string.Empty;
        //txt_IName.Text = string.Empty;
        //txt_IGroup.Text = string.Empty;
        //txt_mfgdate.Text = string.Empty;
        //txt_Quantity.Text = string.Empty;
        //txt_AvailQty.Text = string.Empty;
        //txt_ManageserialStatus.Text = string.Empty;
        //txt_SerialNum.Text = string.Empty;
        //Utility.SetDDLValue(ddl, "0");
    }
    protected void ddl_Store_SelectedIndexChanged(object sender, EventArgs e)
    {
        //System.Web.UI.WebControls.DropDownList ddl;
        //if (ViewState["ddlStore"] != null)
        //{
        //    ddl = (DropDownList)ViewState["ddlStore"];
        //}
        //else
        //{
        //    ddl = (System.Web.UI.WebControls.DropDownList)sender;
        //}
        DropDownList ddl = (DropDownList)sender;
        GridViewRow gvr = (GridViewRow)(ddl.NamingContainer);
        int x = Convert.ToInt32(ddl.SelectedValue);
        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            //DropDownList ddlStore = (DropDownList)gv_OrderItem.Rows[rowNum].Cells[5].FindControl("ddl_Store");
            TextBox txtcode = (TextBox)gv_HwDetail.Rows[rowNum].FindControl("txt_ItemCode");
            //Label lbl_AvailQuantity = (Label)gv_HwDetail.Rows[rowNum].FindControl("lbl_AvailQuantity");
            DropDownList ddl2 = (DropDownList)gv_HwDetail.Rows[rowNum].FindControl("ddl_SerialNum");
            string itcode = txtcode.Text;//gv_HwDetail.Rows[rowNum].Cells[3].Text.Trim();
            int lcid = Convert.ToInt32(ddl_SystemLoc.SelectedValue);
            int stid = Convert.ToInt32(ddl.SelectedValue);
            if (ddl.SelectedIndex > 0)
            {
                DataSet ds = new DataSet();
                ds = CreateSystemDB.GetQuantity(itcode, lcid, stid);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["Quantity"].ToString()) > 0)
                    {
                        gv_HwDetail.Rows[rowNum].Cells[8].Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                        if (gv_HwDetail.Rows[rowNum].Cells[6].Text.Trim() == "yes")
                        {
                            string strserial = "select SerialNum as 'ID', SerialNum as 'NAME' from InventorySerial where ItemCode='" + itcode + "' and SerialCheck=0";
                            clsDropDownList.FillDDL(ddl2, strserial);
                        }
                        else if (gv_HwDetail.Rows[rowNum].Cells[6].Text.Trim() == "no")
                        {
                            ddl2.Items.Clear();
                            ddl2.Items.Insert(0, new ListItem("---- Select ----", "0"));
                            int invno =Convert.ToInt32(ds.Tables[0].Rows[0]["InventoryNo"].ToString());
                            DataSet ds_SerNo = new DataSet();
                            ds_SerNo = CreateSystemDB.GetDetailsWithoutSerialwise(itcode, invno);
                            if (ds_SerNo.Tables[0].Rows.Count == 1)
                            {
                                ddl2.Attributes.Add("readonly", "True");
                                gv_HwDetail.Rows[rowNum].Cells[11].Text = ds_SerNo.Tables[0].Rows[0]["MfrSerialNum"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[12].Text = ds_SerNo.Tables[0].Rows[0]["MfrDate"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[13].Text = ds_SerNo.Tables[0].Rows[0]["ExpireDate"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[14].Text = ds_SerNo.Tables[0].Rows[0]["MfrWarantyStartDt"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[15].Text = ds_SerNo.Tables[0].Rows[0]["MfrWarantyEndDt"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[16].Text = ds_SerNo.Tables[0].Rows[0]["Manufacturer"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[17].Text = ds_SerNo.Tables[0].Rows[0]["MakeType"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[18].Text = ds_SerNo.Tables[0].Rows[0]["PurchaseDate"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[19].Text = ds_SerNo.Tables[0].Rows[0]["InvoiceNo"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[20].Text = ds_SerNo.Tables[0].Rows[0]["Invoicedate"].ToString();
                                gv_HwDetail.Rows[rowNum].Cells[21].Text = ds_SerNo.Tables[0].Rows[0]["Remarks"].ToString();
                            }
                            else
                            {
                            }
                        }
                    }
                    else
                    {
                        gv_HwDetail.Rows[rowNum].Cells[8].Text = "0";
                        ddl2.Items.Clear();
                        ddl2.Items.Insert(0, new ListItem("---- Select ----", "0"));
                    }

                }
                else
                {
                    gv_HwDetail.Rows[rowNum].Cells[8].Text = "0";
                    ddl2.Items.Clear();
                    ddl2.Items.Insert(0, new ListItem("---- Select ----", "0"));
                }
                //string strserial = "select SerialNum as 'ID', SerialNum as 'NAME' from InventorySerial where ItemCode='" + itcode + "' and SerialCheck=0";
                //clsDropDownList.FillDDL(ddl2, strserial);
            }
            else
            {
                //lbl_AvailQuantity.Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[8].Text = string.Empty;
                ddl2.Items.Clear();
                ddl2.Items.Insert(0, new ListItem("---- Select ----", "0"));

            }
        }
        //if (ViewState["ddlStore"] != null)
        //    ViewState["ddlStore"] = null;
    }
    protected void ddl_SerialNum_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;
        GridViewRow gvr = (GridViewRow)(ddl.NamingContainer);
        //int x = Convert.ToInt32(ddl.SelectedValue);

        int rowNum = gvr.RowIndex;
        if (rowNum >= 0)
        {
            TextBox txtcode = (TextBox)gv_HwDetail.Rows[rowNum].FindControl("txt_ItemCode");
            string itcode = txtcode.Text;
            string srno = ddl.SelectedValue.ToString();
            if (ddl.SelectedIndex > 0)
            {
                DataSet ds = new DataSet();
                ds = CreateSystemDB.GetDetailsSerialwise(itcode, srno);
                if (ds.Tables[0].Rows.Count == 1)
                {
                    gv_HwDetail.Rows[rowNum].Cells[11].Text = ds.Tables[0].Rows[0]["MfrSerialNum"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[12].Text = ds.Tables[0].Rows[0]["MfrDate"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[13].Text = ds.Tables[0].Rows[0]["ExpireDate"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[14].Text = ds.Tables[0].Rows[0]["MfrWarantyStartDt"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[15].Text = ds.Tables[0].Rows[0]["MfrWarantyEndDt"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[16].Text = ds.Tables[0].Rows[0]["Manufacturer"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[17].Text = ds.Tables[0].Rows[0]["MakeType"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[18].Text = ds.Tables[0].Rows[0]["PurchaseDate"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[19].Text = ds.Tables[0].Rows[0]["InvoiceNo"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[20].Text = ds.Tables[0].Rows[0]["Invoicedate"].ToString();
                    gv_HwDetail.Rows[rowNum].Cells[21].Text = ds.Tables[0].Rows[0]["Remarks"].ToString();

                }
            }
            else
            {
                gv_HwDetail.Rows[rowNum].Cells[11].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[12].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[13].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[14].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[15].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[16].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[17].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[18].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[19].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[20].Text = string.Empty;
                gv_HwDetail.Rows[rowNum].Cells[21].Text = string.Empty;

            }
        }
    }
}
