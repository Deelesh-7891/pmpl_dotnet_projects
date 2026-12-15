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

public partial class Admin_ItemDetails : System.Web.UI.Page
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
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["invno"] != null)
            {
                int invNo = Convert.ToInt32(Request.QueryString["invno"].ToString());
                this.GetItemDetails(invNo);
                chk_SerialNo.Enabled = false;
            }
        }
    }
    /// <summary>
    /// To get inventory item details by inventory no
    /// </summary>
    /// <param name="inventNo"></param>
    private void GetItemDetails(int inventNo)
    {
        DataSet ds = new DataSet();
        ds = InventComponent.GetItemDetails(inventNo);
        if (ds.Tables[0].Rows.Count == 1)
        {
            lbl_ItemCode.Text = ds.Tables[0].Rows[0]["ItemCode"].ToString();
            lbl_ItemName.Text = ds.Tables[0].Rows[0]["ItemName"].ToString();
            lbl_ItemGroup.Text = ds.Tables[0].Rows[0]["ItemGroup"].ToString();
            lbl_Location.Text = ds.Tables[0].Rows[0]["LocName"].ToString();
            lbl_Store.Text = ds.Tables[0].Rows[0]["StoreName"].ToString();
            lbl_InvNo.Text = ds.Tables[0].Rows[0]["InventoryNo"].ToString();
            if(ds.Tables[0].Rows[0]["ManageBySerNo"].ToString()=="True")
                chk_SerialNo.Checked = true;
            else
                chk_SerialNo.Checked = false;
            lbl_Quantity.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
            lbl_Status.Text = ds.Tables[0].Rows[0]["ItemStatus"].ToString();
            lbl_InvDate.Text = ds.Tables[0].Rows[0]["CreatedOn"].ToString();
            //
            if (ds.Tables[1].Rows.Count > 0)
            {
                gv_Inventory.DataSource = ds.Tables[1];
                gv_Inventory.DataBind();
                ViewState["dtItem"] = ds.Tables[1];
            }
            else {
                //gv_Inventory.EmptyDataText = "No Record was found";
                tdMsg.InnerText = "No Record was found";
            }
        }
    }
    protected void gv_Inventory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
}
