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

public partial class Admin_NewSystem : System.Web.UI.Page
{
    MyProfile myProfile;
    int m_lc = 0;
    int m_st = 0;
    string m_sid = "0";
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
            clsDropDownList.FillDDL(ddl_SystemLocation, Constants.tblLocation, "LocID", "LocName");
            clsDropDownList.FillDDL(ddl_SystemType, Constants.tblSystemType, "TypeID", "TypeDesc");
            ddl_SystemLocation_SelectedIndexChanged(new object(), new EventArgs());
            lbtn_chgsys.Visible = false;
            //
            lbtn_cgnsw.Visible = false;
            //lbtn_chid.Visible = false;
            //this.SetUserAuthentication();
            if (Request.QueryString["lc"] != null && Request.QueryString["st"] != null && Request.QueryString["sid"]!=null)
            {
                m_lc = Convert.ToInt32(Request.QueryString["lc"].ToString());
                m_st = Convert.ToInt32(Request.QueryString["st"].ToString());
                m_sid = Request.QueryString["sid"].ToString();
                txt_SystemID.Enabled = false;
                ViewState["OldSysID"] = m_sid;
                ddl_SystemLocation.Enabled = false;
                ddl_Store.Enabled = false;
                lbtn_chgsys.Visible = true;
                //
                lbtn_cgnsw.Visible = true;
                lbtn_chid.Visible = false;
                chk_id.Visible = true;

                ViewState["sid"] = Request.QueryString["sid"].ToString();
                this.SetUserAuthentication();
                this.SystemDetail(m_sid,m_lc,m_st);
            }
            else if (Request.QueryString["lc"] == null && Request.QueryString["st"] == null && Request.QueryString["sid"] == null)
            {
                this.SetUserAuthentication();
                lbtn_add.Enabled = true;
                lbtn_chgsys.Visible = false;
                //
                lbtn_cgnsw.Visible = false;
                lbtn_chid.Visible = false;
                chk_id.Visible = false;
            }
            else
            {
                this.SetUserAuthentication();
                lbtn_add.Enabled = false;
                lbtn_chgsys.Visible = false;
                //
                lbtn_cgnsw.Visible = false;
                lbtn_chid.Visible = false;
                chk_id.Visible = false;
            }
        }
    }

    #region Method definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAssetManagement, Constants.MiNewSystem);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_add.Visible = false;
                lbtn_chgsys.Visible = false;
                //
                lbtn_cgnsw.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_add.Visible = true;
                lbtn_chgsys.Visible = true;
                //
                lbtn_cgnsw.Visible = true;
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
    private void GetHardwareDetail()
    {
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
        dc = new DataColumn("ModelNo", typeof(System.String));
        dthard.Columns.Add(dc);
        dc = new DataColumn("ConfigDetail", typeof(System.String));
        dthard.Columns.Add(dc);


        for (int r = 0; r < 20; r++)
        {
            DataRow dr = dthard.NewRow();
            dr[0] = 0;
            dthard.Rows.Add(dr);
        }
        gv_HwDetail.DataSource = dthard;
        gv_HwDetail.DataBind();
        //lbl_Msg.Text = gv_HwDetail.Columns.Count.ToString();
        ViewState["dtItem"] = dthard;
    }
    private void bindHardwareGrid()
    {
        //int lcid =Convert.ToInt32(ddl_SystemLoc.SelectedValue);
        int lcid = Convert.ToInt32(ddl_SystemLocation.SelectedValue);
        int stid = Convert.ToInt32(ddl_Store.SelectedValue);
        DataSet ds = new DataSet();
        ds = NewSystemDB.GetHardwareDetails(lcid,stid);
        if (ds.Tables[0].Rows.Count > 0)
        {
            gv_hw.Visible = true;
            gv_hw.DataSource = ds;
            gv_hw.DataBind();
            btnSave.Enabled = true;
        }
        else
        {
           // gv_hw.Visible = false;
            btnSave.Enabled = false;
        }
    }
    private void bindSoftwareGrid()
    {
        DataSet ds = new DataSet();
        ds = NewSystemDB.GetSoftwareDetails();
        if (ds.Tables[0].Rows.Count > 0)
        {
            gv_Sw.DataSource = ds;
            gv_Sw.DataBind();
            btnSaveSw.Enabled = true;
        }
        else
        {
            btnSaveSw.Enabled = false;
        }
    }
    private void Update_SystemID()
    {
        NewSystem objnew = new NewSystem();
        objnew.SystemID = txt_SystemID.Text.Trim();
        objnew.OldSysID = ViewState["OldSysID"].ToString();
        objnew.TransBy = myProfile.UserID;

        int result = NewSystemDB.Update_SystemID(objnew);
        if (result == 1)
        {
            lbl_Msg.Text = "System ID updated successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.Text = "System ID already in Use";
        }
        else if (result == 3)
        {
            lbl_Msg.Text = "System ID already exists";
        }
        else
        {
            lbl_Msg.Text = "System Info not added/updated!";
        }
    }
    private void Update_SystemBasicDetails()
    {
        NewSystem objnew = new NewSystem();
        objnew.SystemID = txt_SystemID.Text.Trim();
        objnew.SystemName = txt_SystemName.Text.Trim();
        objnew.SystemConfig = txt_CofigDetails.Text.Trim();
        objnew.SystemType = Convert.ToInt32(ddl_SystemType.SelectedValue);
        objnew.LocID = Convert.ToInt32(ddl_SystemLocation.SelectedValue);
        objnew.StoreID = Convert.ToInt32(ddl_Store.SelectedValue);
        objnew.TransBy = myProfile.UserID;

        int result = NewSystemDB.Update_BasicDetail(objnew);
        if (result == 1)
        {
            lbl_Msg.Text = "System Info updated successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.Text = "System Name already exists for the given Location";
        }
        else
        {
            lbl_Msg.Text = "System Info not added/updated!";
        }
    }
    private void SystemDetail(string sysid,int mlc,int mst)
    {
        this.bindHardwareGrid();
        DataSet ds = NewSystemDB.GetSystemDetail(sysid, mlc, mst);

        if (ds.Tables[0].Rows.Count == 1)
        {
            txt_SystemID.Text = ds.Tables[0].Rows[0]["SystemID"].ToString();
            txt_SystemName.Text = ds.Tables[0].Rows[0]["SystemName"].ToString();
            Utility.SetDDLValue(ddl_SystemType, ds.Tables[0].Rows[0]["SystemType"].ToString());
            Utility.SetDDLValue(ddl_SystemLocation, ds.Tables[0].Rows[0]["LocID"].ToString());
            ddl_SystemLocation_SelectedIndexChanged(new object(), new EventArgs());
            Utility.SetDDLValue(ddl_Store, ds.Tables[0].Rows[0]["StoreID"].ToString());
            txt_CofigDetails.Text = ds.Tables[0].Rows[0]["SystemConfig"].ToString();
            ddl_Store_SelectedIndexChanged(new object(), new EventArgs());
        }
        else
        {
            lbtn_add.Enabled = false;
            return;
        }

        if (ds.Tables[1].Rows.Count > 0)
        {
            DataTable dtItem = new DataTable();
            dtItem = ds.Tables[1];
            for (int r = dtItem.Rows.Count; r < 20; r++)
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
            gv_SwDetail.DataSource = dtSoft;
            gv_SwDetail.DataBind();
        }
    }
    #endregion
    protected void ddl_SystemLocation_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_SystemLocation.SelectedIndex > 0)
        {
            string qrystore = "select StoreID as 'ID', StoreName as 'NAME' FROM StoreMaster where LocID=" + ddl_SystemLocation.SelectedValue;
            clsDropDownList.FillDDL(ddl_Store, qrystore);
        }
        else
        {
            ddl_Store.Items.Clear();
            ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
        }
        ddl_Store_SelectedIndexChanged(new object(), new EventArgs());
    }
    protected void ddl_Store_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Store.SelectedIndex > 0)
        {
            SwHwDetails.Visible = true;
            this.GetHardwareDetail();
            this.bindHardwareGrid();
            this.bindSoftwareGrid();
        }
        else
        {
            SwHwDetails.Visible = false;
        }
    }
    protected void gv_HwDetail_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
            e.Row.Cells[12].Visible = false;
            e.Row.Cells[13].Visible = false;
            e.Row.Cells[14].Visible = false;
            e.Row.Cells[15].Visible = false;
            e.Row.Cells[16].Visible = false;
            e.Row.Cells[17].Visible = false;
            e.Row.Cells[18].Visible = false;
            e.Row.Cells[19].Visible = false;
            e.Row.Cells[20].Visible = false;
        }
    }
    protected void gv_hw_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //RadioButton rdo = (RadioButton)e.Row.Cells[0].FindControl("rbt_hw");
            //if (rdo != null)
            //{
            //    rdo.Attributes.Add("onclick", "SetUniqueRadioButton1('MyGroupName',this)");
            //}
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow row in gv_hw.Rows)
        {
            //RadioButton rd = (RadioButton)row.Cells[0].FindControl("rbt_hw");
            CheckBox chk = (CheckBox)row.Cells[0].FindControl("chk_hw");
            //if (rd != null)
            if(chk!=null)
            {
                if(chk.Checked)
                {
                    for (int r = 0; r < gv_HwDetail.Rows.Count; r++)
                    {
                        //TextBox txt_ICode = (TextBox)gv_HwDetail.Rows[r].Cells[3].FindControl("txt_ItemCode");
                        HyperLink hlnk = (HyperLink)gv_HwDetail.Rows[r].FindControl("hlnk_SerialNum");
                        HyperLink hlnk_itcode = (HyperLink)gv_HwDetail.Rows[r].FindControl("hlnk_ItemCode");
                        TextBox txt_availqty = (TextBox)gv_HwDetail.Rows[r].FindControl("txt_Quantity");
                        if (hlnk_itcode.Text.Trim() == string.Empty)
                        {
                            hlnk_itcode.Text = row.Cells[1].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[4].Text = row.Cells[2].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[5].Text = row.Cells[3].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[6].Text = row.Cells[4].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[7].Text = row.Cells[5].Text.Trim();
                            hlnk.Text = row.Cells[6].Text.Trim();
                            txt_availqty.Text = "1";
                            gv_HwDetail.Rows[r].Cells[10].Text = row.Cells[7].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[11].Text = row.Cells[8].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[12].Text = row.Cells[9].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[13].Text = row.Cells[10].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[14].Text = row.Cells[11].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[15].Text = row.Cells[12].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[16].Text = row.Cells[13].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[17].Text = row.Cells[14].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[18].Text = row.Cells[15].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[19].Text = row.Cells[16].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[20].Text = row.Cells[17].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[21].Text = row.Cells[18].Text.Trim();
                            gv_HwDetail.Rows[r].Cells[22].Text = row.Cells[19].Text.Trim();
                            chk.Checked = false;
                            break;
                        }
                    }
                }
            }
        }
    }
    protected void btnSaveSw_Click(object sender, EventArgs e)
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
        //dc = new DataColumn("No_License", typeof(System.Int32));
        //dtsoft.Columns.Add(dc);
        //dc = new DataColumn("No_Installation", typeof(System.Int32));
        //dtsoft.Columns.Add(dc);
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
                    dr[3] = row.Cells[4].Text.Trim();
                    dr[4] = row.Cells[5].Text.Trim();                    
                    dtsoft.Rows.Add(dr);
                }
            }
        }
        gv_SwDetail.DataSource = dtsoft;
        gv_SwDetail.DataBind();
    }
    protected void gv_hw_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
            e.Row.Cells[12].Visible = false;
            e.Row.Cells[13].Visible = false;
            e.Row.Cells[14].Visible = false;
            e.Row.Cells[15].Visible = false;
            e.Row.Cells[16].Visible = false;
            e.Row.Cells[17].Visible = false;
        }
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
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
                int quantity = 0;
                int availqty = 0;
                TextBox txt_usedqty = (TextBox)gv_HwDetail.Rows[r].FindControl("txt_Quantity");
                HyperLink hlnk_itcode = (HyperLink)gv_HwDetail.Rows[r].FindControl("hlnk_ItemCode");
                if (txt_usedqty != null)
                {
                    if (txt_usedqty.Text != string.Empty)
                    {
                        quantity = Convert.ToInt32(txt_usedqty.Text.Trim());
                    }
                }
                if (hlnk_itcode.Text.Trim() != string.Empty)
                {
                    //itemcode = gv_HwDetail.Rows[r].Cells[3].Text.Trim();
                    itemcode = hlnk_itcode.Text.Trim();
                }
                if (gv_HwDetail.Rows[r].Cells[7].Text.Replace("&nbsp;", "").Replace("&amp;", "&") != string.Empty)
                {
                    availqty = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[7].Text.Trim());
                }
                //availqty = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[7].Text.Trim());
                if (itemcode == string.Empty)
                {
                    isCount++;
                    isCheck = false;
                }
                else
                {
                    isCheck = true;
                    if (availqty == 0)
                    {
                        isCheck = false;
                        isCount++;
                    }
                }

                if (itemcode != string.Empty)
                {
                    if (availqty != 0)
                    {
                        isValid++;
                    }
                }

                if (isCheck)
                {
                    if (quantity == 0)
                    {
                        lbl_Msg.Text = "Used Quantity cannot be Empty, should be greater than Zero";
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
        if (gv_SwDetail.Rows.Count == 0)
        {
            lbl_Msg.Text = "There is No Software Details to submit";
            return;
        }

        try
        {
            #region New System Creattion Details
            NewSystem objCreateSys = new NewSystem();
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
            objCreateSys.LocID = Convert.ToInt32(ddl_SystemLocation.SelectedValue);
            objCreateSys.StoreID = Convert.ToInt32(ddl_Store.SelectedValue);
            objCreateSys.SystemConfig = txt_CofigDetails.Text.Trim();
            objCreateSys.TransBy = myProfile.UserID;
            #endregion

            int j = 0;
            int p = 0;

            #region New System Hardware Configuration
            SysHardare[] objHwDetail = new SysHardare[isValid];
            for (int r = 0; r < gv_HwDetail.Rows.Count; r++)
            {
                string itemcode = string.Empty;
                int sysHwid = 0;
                int store = 0;
                int storeto = 0;
                int quantity = 0;
                int availqty = 0;

                TextBox txt_usedqty = (TextBox)gv_HwDetail.Rows[r].FindControl("txt_Quantity");
                HyperLink hlnk = (HyperLink)gv_HwDetail.Rows[r].FindControl("hlnk_SerialNum");
                HyperLink hlnk_itcode = (HyperLink)gv_HwDetail.Rows[r].FindControl("hlnk_ItemCode");
                if (txt_usedqty != null)
                {
                    if (txt_usedqty.Text != string.Empty)
                    {
                        quantity = Convert.ToInt32(txt_usedqty.Text.Trim());
                    }
                }
                if (hlnk_itcode.Text.Trim() != string.Empty)
                {
                    //itemcode = gv_HwDetail.Rows[r].Cells[3].Text.Trim();
                    itemcode = hlnk_itcode.Text.Trim();
                }
                if (hlnk_itcode.Text.Trim() != string.Empty)
                {
                    availqty = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[7].Text.Trim());
                }
                //availqty = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[7].Text.Trim());

                if (itemcode != string.Empty && availqty>0)
                {
                    objHwDetail[j] = new SysHardare();
                    objHwDetail[j].SysHwID = Convert.ToInt32(gv_HwDetail.Rows[r].Cells[2].Text.Trim());
                    objHwDetail[j].SystemID = txt_SystemID.Text.Trim();
                    //objHwDetail[j].ItemCode = gv_HwDetail.Rows[r].Cells[3].Text.Trim();
                    objHwDetail[j].ItemCode = hlnk_itcode.Text.Trim();
                    objHwDetail[j].ItemName = gv_HwDetail.Rows[r].Cells[4].Text.Trim();
                    objHwDetail[j].ItemGroup = gv_HwDetail.Rows[r].Cells[5].Text.Trim();
                    if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "yes")
                    {
                        objHwDetail[j].ManageSerialStatus = true;
                        objHwDetail[j].SerialNum = hlnk.Text.Trim(); 
                    }
                    else if (gv_HwDetail.Rows[r].Cells[6].Text.Trim() == "no")
                    {
                        objHwDetail[j].ManageSerialStatus = false;
                        objHwDetail[j].SerialNum = string.Empty;
                    }
                    objHwDetail[j].Quantity = quantity;                    
                    objHwDetail[j].MfrSerialNum = gv_HwDetail.Rows[r].Cells[10].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].MfrDate = gv_HwDetail.Rows[r].Cells[11].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].ExpireDate = gv_HwDetail.Rows[r].Cells[12].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].MfrWarantyStartDt = gv_HwDetail.Rows[r].Cells[13].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].MfrWarantyEndDt = gv_HwDetail.Rows[r].Cells[14].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].Manufacturer = gv_HwDetail.Rows[r].Cells[15].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].MakeType = gv_HwDetail.Rows[r].Cells[16].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].PurchaseDate = gv_HwDetail.Rows[r].Cells[17].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].InvNo = gv_HwDetail.Rows[r].Cells[18].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].invdate = gv_HwDetail.Rows[r].Cells[19].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].remarks = gv_HwDetail.Rows[r].Cells[20].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].ModelNo = gv_HwDetail.Rows[r].Cells[21].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].ConfigDetail = gv_HwDetail.Rows[r].Cells[22].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
                    objHwDetail[j].TransBy = myProfile.UserID;
                    j++;
                }
            }
            #endregion

            #region New System Software Configuration

            SysSoftware[] objSwDetail = new SysSoftware[gv_SwDetail.Rows.Count];
            for (int r = 0; r < gv_SwDetail.Rows.Count; r++)
            {
                objSwDetail[p] = new SysSoftware();
                objSwDetail[p].SysSwID = Convert.ToInt32(gv_SwDetail.Rows[r].Cells[0].Text);
                objSwDetail[p].SystemID = txt_SystemID.Text.Trim();
                objSwDetail[p].ProdID = Convert.ToInt32(gv_SwDetail.Rows[r].Cells[1].Text);
                objSwDetail[p].ProdName = gv_SwDetail.Rows[r].Cells[2].Text;
                objSwDetail[p].Version = gv_SwDetail.Rows[r].Cells[3].Text;
                objSwDetail[p].SwType = gv_SwDetail.Rows[r].Cells[4].Text;
                objSwDetail[p].TransBy = myProfile.UserID;
                p++;
            }
            #endregion

            if (j > 0 && p > 0)
            {
                int result = NewSystemDB.AddUpdateCreateSystem(objCreateSys, objHwDetail, objSwDetail);
                lbl_Msg.Text = objCreateSys.StrMsg;
                if (result == 1)
                {
                    lbtn_add.Enabled = false;
                }
                else
                {
                    lbtn_add.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void gv_HwDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[2].Text != "0")
            {
                e.Row.Cells[0].Enabled = false;
            }
            else
            {
                e.Row.Cells[0].Enabled = true;
            }
            HyperLink hlnk_itcode = (HyperLink)e.Row.Cells[3].FindControl("hlnk_ItemCode");
            HyperLink hlnk = (HyperLink)e.Row.Cells[9].FindControl("hlnk_SerialNum");
            if (hlnk_itcode != null && hlnk!=null && hlnk_itcode.Text.Trim()!=string.Empty)
            {
                hlnk_itcode.NavigateUrl = "#";
                int lcid=Convert.ToInt32(ddl_SystemLocation.SelectedValue);
                int stid=Convert.ToInt32(ddl_Store.SelectedValue);
                string itcode=hlnk_itcode.Text.Trim();
                string srno=hlnk.Text.Trim();
                //if (e.Row.Cells[6].Text.Trim() == "yes")
                //{
                //    hlnk_itcode.Attributes.Add("OnClick", "javascript:window.open('GRPODetails.aspx?grp=" + hlnk.Text + "','mywindow','menubar=0,resizable=0,width=800,height=450,scrollbars=0,titlebar=0,toolbar=0');");
                //}
                //else if (e.Row.Cells[6].Text.Trim() == "no")
                //{
                //}
                hlnk_itcode.Attributes.Add("OnClick", "javascript:window.open('ItemSerialDetail.aspx?itc=" + itcode + "&lc=" + lcid + "&st=" + stid + "&sr=" + srno + "','mywindow','menubar=0,resizable=0,width=800,height=450,scrollbars=0,titlebar=0,toolbar=0');");
                //hlnk.Attributes.Add("OnClick", "javascript:window.open('GRPODetails.aspx?grp=" + e.Row.Cells[7].Text + "','mywindow','menubar=0,resizable=0,width=800,height=450,scrollbars=0,titlebar=0,toolbar=0');");
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            ////------ User permission setting
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[0].Enabled = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                if (e.Row.Cells[2].Text != "0")
                {
                    e.Row.Cells[0].Enabled = false;
                }
                else
                {
                    e.Row.Cells[0].Enabled = true;
                }
            }
            ////-------
        }
    }
    protected void lbtn_Close_Click(object sender, EventArgs e)
    {
        Response.Redirect("SystemList.aspx");
    }
    protected void gv_HwDetail_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox txt_usedqty = (TextBox)gv_HwDetail.SelectedRow.FindControl("txt_Quantity");
        HyperLink hlnk = (HyperLink)gv_HwDetail.SelectedRow.FindControl("hlnk_SerialNum");
        HyperLink hlnk_itcode = (HyperLink)gv_HwDetail.SelectedRow.FindControl("hlnk_ItemCode");

        //gv_HwDetail.SelectedRow.Cells[3].Text = string.Empty;
        if (hlnk_itcode != null)
        {
            hlnk_itcode.Text = string.Empty;
        }
        gv_HwDetail.SelectedRow.Cells[4].Text = string.Empty;
        gv_HwDetail.SelectedRow.Cells[5].Text = string.Empty;
        gv_HwDetail.SelectedRow.Cells[6].Text = string.Empty;
        gv_HwDetail.SelectedRow.Cells[7].Text = string.Empty;
        if(txt_usedqty!=null)
            txt_usedqty.Text = string.Empty;
        if (hlnk != null)
            hlnk.Text = string.Empty;
        gv_HwDetail.SelectedRow.Cells[10].Text = string.Empty;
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
        gv_HwDetail.SelectedRow.Cells[22].Text = string.Empty;
    }
    protected void lbtn_chgsys_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        this.Update_SystemBasicDetails();
    }
    protected void lbtn_cgnsw_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        int isCount = 0;

        if (gv_SwDetail.Rows.Count == 0)
        {
            lbl_Msg.Text = "There is No Software Details To Submit";
        }

        try
        {
            try
            {
                #region Software Detail
                int p = 0;
                SysSoftware[] objSwDetail = new SysSoftware[gv_SwDetail.Rows.Count];
                for (int r = 0; r < gv_SwDetail.Rows.Count; r++)
                {
                    objSwDetail[p] = new SysSoftware();
                    objSwDetail[p].SysSwID = Convert.ToInt32(gv_SwDetail.Rows[r].Cells[0].Text);
                    objSwDetail[p].SystemID = txt_SystemID.Text.Trim();
                    objSwDetail[p].ProdID = Convert.ToInt32(gv_SwDetail.Rows[r].Cells[1].Text);
                    objSwDetail[p].ProdName = gv_SwDetail.Rows[r].Cells[2].Text;
                    objSwDetail[p].Version = gv_SwDetail.Rows[r].Cells[3].Text;
                    objSwDetail[p].SwType = gv_SwDetail.Rows[r].Cells[4].Text;
                    objSwDetail[p].TransBy = myProfile.UserID;
                    p++;
                }
                #endregion

                if (p > 0)
                {
                    int result = NewSystemDB.RemoveSoftware(objSwDetail);
                    if (result == 1)
                    {
                        lbl_Msg.Text = "Software Details Added Successfully";
                    }
                    else
                    {
                        lbl_Msg.Text = "Software Not Details Added Successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void gv_SwDetail_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[1].Visible = false;
        }
    }
    protected void lbtn_chid_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        Update_SystemID();
    }
    protected void chk_id_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_id.Checked)
        {
            txt_SystemID.Enabled = true;
            lbtn_chgsys.Visible = false;
            lbtn_chid.Visible = true;
        }
        else
        {
            txt_SystemID.Enabled = false;
            lbtn_chgsys.Visible = true;
            lbtn_chid.Visible = false;
        }
    }
}
