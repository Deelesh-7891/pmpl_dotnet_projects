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

public partial class Admin_Reports_InvItemStatusReport : System.Web.UI.Page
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
            pnl_Print.Visible = false;
            clsDropDownList.FillDDLAll(ddl_AllItems, Constants.tblItem, "ItemCode", "ItemName");
            clsDropDownList.FillDDL(ddl_Location, "LocationMaster", "LocID", "LocName");
            ddl_Store.Items.Insert(0, new ListItem("---- Select ----", "0"));
            pnl_Print.Visible = false;
            this.ddl_AllItems.Focus();
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        this.bindGridView();
    }
    public void bindGridView()
    {
        StringBuilder sbCond = new StringBuilder();
        if (ddl_AllItems.SelectedIndex > 0)
        {
            sbCond.Append(" AND SC1.ItemCode='" + ddl_AllItems.SelectedValue + "'");
        }
        if (ddl_Location.SelectedIndex > 0)
        {
            sbCond.Append(" AND SH.LocID='" + ddl_Location.SelectedValue + "'");
        }
        if (ddl_Store.SelectedIndex > 0)
        {
            sbCond.Append(" AND SH.StoreID='" + ddl_Store.SelectedValue + "'");
        }
        if (ddl_Status.SelectedIndex > 0)
        {
            sbCond.Append(" AND SC1.ItemStatus='" + ddl_Status.SelectedValue + "'");
        }
        DataSet ds = new DataSet();
        ds = InventoryDB.GetInvItemStatusReportData(sbCond);
        gdv_Inventry.DataSource = ds;
        gdv_Inventry.DataBind();      
        if (ds.Tables[0].Rows.Count == 0)
        {
            lbl_Status.ForeColor = System.Drawing.Color.Red;
            lbl_Status.Text = "No Record Found!";           
            gdv_Inventry.Visible = false;
            pnl_Print.Visible = false;
        }
        else
        {
            gdv_Inventry.Visible = true;
            pnl_Print.Visible = true;
            lbl_Status.Text = string.Empty;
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
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=Inventory Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter stw = new StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        form.Controls.Add(gdv_Inventry);
        this.Controls.Add(form);
        form.RenderControl(htextw);
        Response.Write(stw.ToString());
        Response.End();
    }
}
