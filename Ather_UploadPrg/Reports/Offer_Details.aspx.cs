using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;


public partial class Master_Items : System.Web.UI.Page
{
    DB db = new DB();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!(Page.IsPostBack))
        {
            FillRegion();
            //FillLocation();
            FillVehGroupCode();
            FillOfferType();
            FillGrid();
            
            //CheckUser();
        }
    }

    public void CheckUser()
    {
        DataSet ds = db.GetData("select UserType from UserLogins where RLoginId = " + Session["recid"] + "");
        if (ds.Tables[0].Rows[0]["UserType"].ToString() == "Cashier" || ds.Tables[0].Rows[0]["UserType"].ToString() == "Manager")
        {
            DrpLocation.Enabled = false;
        }
    }

    public void FillOfferType()
    {
        DrpOfferType.Items.Add("Consumer Offer");
        DrpOfferType.Items.Add("Exchange Offer");
        DrpOfferType.Items.Add("Corporate Offer");
        //DrpOfferType.Items.Insert(0, "Select");
        //DrpOfferType.Items.Insert(1, "Exchange Offer");
    }

    public void FillRegion()
    {
        DrpRegion.Items.Clear();
        DrpRegion.DataSource = db.GetDataTest("select * from RegionMaster order by RegionName");
        DrpRegion.DataTextField = "RegionName";
        DrpRegion.DataValueField = "RegionId";
        DrpRegion.DataBind();
        DrpRegion.Items.Insert(0, "Select Region");
    }

    public void FillLocation()
    {
        DrpLocation.Items.Clear();
        if (DrpRegion.SelectedIndex > 0)
        {
            DrpLocation.DataSource = db.GetDataTest("select * from Location where DMS_Code != '' and RegionId = " + DrpRegion.SelectedValue + " order by LocationName");
            DrpLocation.DataTextField = "LocationName";
            DrpLocation.DataValueField = "DMS_Code";
            DrpLocation.DataBind();
        }
        DrpLocation.Items.Insert(0, "Select Location");
    }

    public void FillGrid()
    {
        string str = "";
        if (DrpOfferType.SelectedItem.Text == "Consumer Offer")
        {
            str = "SELECT top 1000* FROM CHK_Consumer_Offer where ";
        }
        else
        {
            str = "SELECT top 1000* FROM CHK_Exchange_Offer where ";
        }

        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    str += "Region = '" + DrpRegion.SelectedItem.Text + "' and ";
        //}
        if (DrpLocation.SelectedIndex > 0)
        {
            str += "Location_Code = '" + DrpLocation.SelectedValue + "' and ";
        }
        //}
        //else
        //{
        //    str = "SELECT * FROM Exchange Offer where ";
        //}

        //else if (DrpOfferType.SelectedItem.Text == "Exchange Offer")
        //{ 
        //    str = "SELECT * FROM CHK_Exchange_Offer where ";
        //}

        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    str += "Region = '" + DrpRegion.SelectedItem.Text + "' and ";
        //}

        //if (drpcat.SelectedIndex > 0)
        //{
        //    str += "ItemCategory = '" + drpcat.SelectedItem.Text + "' and ";
        //}
        if (txtFromDate.Text != "")
        {
            str += "CHK_Consumer_Offer.Valid_From >= '" + txtFromDate.Text + "' and ";
        }
        if (txtToDate.Text != "")
        {
            str += "CHK_Consumer_Offer.Valid_UPTO <= '" + txtToDate.Text + "' and ";
        }
        if (txtItemName.Text != "")
        {
            str += "Model_Code like '%" + txtItemName.Text + "%' and ";
        }
        if (txtprdcode.Text != "")
        {
            str += "Model_Group like '%" + txtprdcode.Text + "%' and ";
        }
        if (DrpOfferType.SelectedItem.Text == "Consumer Offer")
        {
            str += "CHK_Consumer_Offer.C_OfferId != '' and month(Valid_UPTO) = month(getdate()) and CHK_Consumer_Offer.Valid_From >= '2020-06-01' order by CHK_Consumer_Offer.Model_with_Type";
        }
        else
        {
            str += "CHK_Exchange_Offer.E_OfferId != '' and month(Valid_UPTO) = month(getdate()) order by CHK_Exchange_Offer.Model_with_Type";
        }
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();
       
        lblTotal.Text = ds.Tables[0].Rows.Count.ToString();
       
    }
    public void FillVehGroupCode()
    {
        //DrpVehGroupCode.DataSource = db.GetDataTest("select distinct Model_Group from CHKPriceList_Normal order by Model_Group");
        //DrpVehGroupCode.DataTextField = "Model_Group";
        ////DrpVehGroupCode.DataValueField = "FinId";
        //DrpVehGroupCode.DataBind();
        //DrpVehGroupCode.Items.Insert(0, "Select VehGroup Code");
    }

    public void fillsubcat()
    {
        //if (drpcat.SelectedIndex > 0)
        //{
        //    drpsubcat.DataSource = db.GetData("select * from SubCategory where CatId = '" + drpcat.SelectedValue + "'");
        //    drpsubcat.DataValueField = "SubCatId";
        //    drpsubcat.DataTextField = "SubCatName";
        //    drpsubcat.DataBind();
        //    drpsubcat.Items.Insert(0, "All");
        //}

    }

    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Ac")
        {
            db.ExecuteData("update Product_Master set IsActive = (case when IsActive=1 then 0 else 1 end) where ProductId=" + e.CommandArgument + "");
            FillGrid();
        }
        if (e.CommandName == "Ed")
        {
            Response.Redirect("Product_Edit.aspx?id=" + e.CommandArgument.ToString() + "");
        }
        if (e.CommandName == "De")
        {
            db.ExecuteData("delete from CHK_Consumer_Offer where C_OfferId=" + e.CommandArgument.ToString() + "");
            FillGrid();
        }
    }

    protected void Grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Grd.PageIndex = e.NewPageIndex;
        FillGrid();
    }
    protected void drpcat_SelectedIndexChanged(object sender, EventArgs e)
    {
        fillsubcat();  
    }
   
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        FillGrid();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        // Confirms that an HtmlForm control is rendered for the
        //specified ASP.NET server control at run time.
    }

    protected void btnExporttoExcel_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";
        using (StringWriter sw = new StringWriter())
        {
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            //To Export all pages
            Grd.AllowPaging = false;
            FillGrid();

            //Grd.HeaderRow.BackColor = Color.White;
            foreach (TableCell cell in Grd.HeaderRow.Cells)
            {
                cell.BackColor = Grd.HeaderStyle.BackColor;
            }
            foreach (GridViewRow row in Grd.Rows)
            {
                //row.BackColor = Color.White;
                foreach (TableCell cell in row.Cells)
                {
                    if (row.RowIndex % 2 == 0)
                    {
                        cell.BackColor = Grd.AlternatingRowStyle.BackColor;
                    }
                    else
                    {
                        cell.BackColor = Grd.RowStyle.BackColor;
                    }
                    cell.CssClass = "textmode";
                }
            }
            Grd.RenderControl(hw);
            //style to format numbers to string
            string style = @"<style> .textmode { } </style>";
            Response.Write(style);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
    }
    protected void Grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblType = (Label)e.Row.FindControl("lblType");
            Label lblAmt = (Label)e.Row.FindControl("lblAmt");
            if (lblType != null)
            {
                int typeId = Convert.ToInt32(lblType.Text);
                bool chk = db.Exist("select ItemRate from Purchase_Details where ProductId = " + typeId + "");
                if (chk)
                {
                    DataSet ds = db.GetData("select avg(ItemRate) as avgprice from Purchase_Details where ProductId = " + typeId + "");
                    //lblType.Text = Convert.ToDouble((db.GetData("select avg(ItemRate) from Purchase_Details where ProductId = " + typeId + "")).Tables[0].Rows[0][0]).ToString("n0");
                    Label lblBalQty = (Label)e.Row.FindControl("lblBalQty");
                    lblAmt.Text = (Convert.ToDouble(lblBalQty.Text) * Convert.ToDouble(ds.Tables[0].Rows[0]["avgprice"])).ToString("n0");
                }
                else
                {
                    //lblType.Text = "0.00";
                    Label lblBalQty = (Label)e.Row.FindControl("lblBalQty");
                    DataSet ds1 = db.GetData("select CP from Product_Master where ProductId = " + typeId + "");
                    lblAmt.Text = (Convert.ToDouble(lblBalQty.Text) * Convert.ToDouble(ds1.Tables[0].Rows[0]["CP"])).ToString("n0");
                }
            }
        }
    }

    protected void DrpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillLocation();
    }
}