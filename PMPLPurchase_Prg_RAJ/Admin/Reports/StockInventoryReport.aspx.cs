using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text;
using System.IO;

public partial class Admin_Reports_StockInventoryReport : System.Web.UI.Page
{
    string str;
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
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            pnl_Print.Visible = false;
            //str = "select ItemGroup from Inventory";
            clsDropDownList.FillDDLAll(ddl_ItemGroup, Constants.tblItem, "ItemCode", "ItemGroup");
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
            pnl_Print.Visible = false;
            //this.ddl_AllItems.Focus();
        }
    }
    protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Store.Items.Clear();
        if (ddl_Location.SelectedIndex > 0)
        {
            this.bindStoreDDL();
        }
        ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
    }
    private void bindStoreDDL()
    {
        DataSet dsStore = new DataSet();
        int locId = Convert.ToInt32(ddl_Location.SelectedValue);
        dsStore = InventoryDB.GetStoreList(locId);
        if (dsStore != null && dsStore.Tables[0].Rows.Count > 0)
        {
            ddl_Store.DataSource = dsStore;
            ddl_Store.DataTextField = "StoreName";
            ddl_Store.DataValueField = "StoreID";
            ddl_Store.DataBind();
        }

    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }
    public void bindGridView()
    {
        StringBuilder sbCond = new StringBuilder();
        if (txt_ItemName.Text != string.Empty)
        {
            sbCond.Append(" AND Iv.ItemCode='" + txt_ItemCode.Text + "'");
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            sbCond.Append(" AND LM.LocID='" + ddl_Location.SelectedValue + "'");
        }
        if (ddl_Store.SelectedIndex > 0)
        {
            sbCond.Append(" AND SM.StoreID='" + ddl_Store.SelectedValue + "'");
        }
        if (ddl_ItemGroup.SelectedItem.Text != "---- Select ----")
        {
             //have to do 2moro //Select Iv.ItemCode,Iv.ItemName,LM.LocName,SM.StoreName,SUM(Iv.Quantity) As BalanceQty From Inventory Iv INNER JOIN LocationMaster LM ON Iv.LocID=LM.LocID INNER JOIN StoreMaster SM ON Iv.StoreID=SM.StoreID Where Iv.ItemGroup = 'CPU-ASSEMBLE' group by Iv.ItemGroup,Iv.ItemCode,Iv.ItemName,LM.LocName,SM.StoreName
            sbCond.Append(" AND Iv.ItemGroup='" + ddl_ItemGroup.SelectedItem.Text + "'");
        }
        //if (ddl_Status.SelectedIndex > 0)
        //{
        //    sbCond.Append(" AND SC1.ItemStatus='" + ddl_Status.SelectedValue + "'");
        //}
        DataSet ds = new DataSet();
        ds = InventoryDB.GetInvItemStatusReportData1(sbCond);
        gdv_Report.DataSource = ds;
        gdv_Report.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Status.ForeColor = System.Drawing.Color.Red;
            lbl_Status.Text = "No Record Found!";
            gdv_Report.Visible = false;
            pnl_Print.Visible = false;
        }
        else
        {
            gdv_Report.Visible = true;
            pnl_Print.Visible = true;
            lbl_Status.Text = string.Empty;
        }
    }
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=Inventory Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter stw = new StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        form.Controls.Add(gdv_Report);
        this.Controls.Add(form);
        form.RenderControl(htextw);
        Response.Write(stw.ToString());
        Response.End();
    }
    protected void gdv_Report_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
        }
    }
    protected void txt_ItemName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //lbl_Msg.Text = string.Empty;
            if (txt_ItemName.Text.Trim() != string.Empty)
            {
                // ItemNmae|ItemCode
                string[] arrItem = txt_ItemName.Text.Trim().Split('|');
                if (arrItem.Length == 2)
                {
                    this.GetItemDetails(arrItem[1].Trim());
                    txt_ItemCode.Text = arrItem[1].Trim();
                    txt_ItemName.Text = arrItem[0].Trim();
                    //lbl_msg1.Text = string.Empty;
                }
                else
                {
                   
                }
            }
            else
            {
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    private void GetItemDetails(string itemcode)
    {
        ItemComponent objIComp = new ItemComponent();
        Item objItem = new Item();
        objItem = objIComp.GetItemData(itemcode);
        if (objItem != null)
        {
            txt_ItemName.Text = objItem.ProductName;
            //txt_ItemGroup.Text = objItem.ItemGroup;
           // chk_SerialNo.Checked = objItem.ManageBy;
            //itno = objItem.ItemNo;
            //ViewState["itno"] = objItem.ItemNo;
           // ViewState["itno1"] = objItem.ItemNo;
            //txt_Quantity.Text = "1";
           // this.txt_Quantity_TextChanged(new object(), new EventArgs());
        }
        else
        {
            //this.clearData();
        }
    }
    protected void gdv_Report_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[8].Text == "True")
            {
                HyperLink hlnk = (HyperLink)e.Row.Cells[3].FindControl("hlnk_ItemCode");
                hlnk.NavigateUrl = "#";
                hlnk.Attributes.Add("OnClick", "javascript:PopupCenter('../ItemDetails.aspx?invno=" + e.Row.Cells[1].Text + "','mywindow','800','450');");
            }
            //HyperLink hlnk = (HyperLink)e.Row.Cells[3].FindControl("hlnk_ItemCode");
            //hlnk.NavigateUrl = "#";
            //hlnk.Attributes.Add("OnClick", "javascript:window.open('../ItemDetails.aspx?invno=" + e.Row.Cells[1].Text + "','mywindow','menubar=0,resizable=1,width=800,height=450,scrollbars=1,titlebar=0,toolbar=0');");
        }
    }
    protected void gdv_Report_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string invno = gdv_Report.SelectedRow.Cells[1].Text;
        //Response.Redirect("~/Admin/InventeryEntry.aspx?invno=" + invno);
    }
    protected void gdv_Report_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //gdv_Report.PageIndex = e.NewPageIndex;
        //bindGridView();
    }
}