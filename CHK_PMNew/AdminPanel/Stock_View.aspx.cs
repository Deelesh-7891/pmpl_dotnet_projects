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
            DrpLocation.DataSource = db.GetDataTest("select * from Location where  DMS_Code != '' and RegionId = " + DrpRegion.SelectedValue + " order by LocationName");
            DrpLocation.DataTextField = "LocationName";
            DrpLocation.DataValueField = "DMS_Code";
            DrpLocation.DataBind();
        }
        DrpLocation.Items.Insert(0, "Select Location");
    }

    public void FillGrid()
    {
        string str = "select T0.Location_Code,T0.VariantCode,T0.VariantDescription,T0.ColorDescription,T0.PurchaseQty,T1.InvoiceQty,T2.DispatchQty from ";
str += "(select Location_Code, VariantCode, VariantDescription, ColorDescription, count(*) as PurchaseQty from CHK_Vechile_Purchase ";
str += "group by Location_Code, VariantCode, VariantDescription, ColorDescription) as T0 ";
        str += "inner join";
        str += "(select Location_Code, VariantCode, VariantDescription, ColorDescription, count(*) as InvoiceQty from CHKMaster ";
        str += "group by Location_Code, VariantCode, VariantDescription, ColorDescription) as T1 on T0.Location_Code = T1.Location_Code and T0.VariantCode = T1.VariantCode ";
        str += "inner join";
        str += "(select Location_Code, VariantCode, VariantDescription, ColorDescription, count(*) as DispatchQty from CHKMaster ";
str += "group by Location_Code, VariantCode, VariantDescription, ColorDescription) as T2 on T2.Location_Code = T1.Location_Code and T2.VariantCode = T1.VariantCode ";


        //if (DrpLocation.SelectedIndex > 0)
        //{
        //    str += "Location_Code = '" + DrpLocation.SelectedValue + "' and ";
        //}
        ////if (drpcat.SelectedIndex > 0)
        ////{
        ////    str += "ItemCategory = '" + drpcat.SelectedItem.Text + "' and ";
        ////}
        //if (txtprdcode.Text != "")
        //{
        //    str += "ChassisNumber like '%" + txtprdcode.Text + "%' and ";
        //}
        //if ( txtItemName.Text != "")
        //{
        //    str += "VariantCode like '%" + txtItemName.Text + "%' and ";
        //}
        //str += "T0.Location_Code != ''";
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();
       
        lblTotal.Text = ds.Tables[0].Rows.Count.ToString();
       
    }
    public void FillVehGroupCode()
    {
        DrpVehGroupCode.DataSource = db.GetDataTest("select distinct Model_Group from CHKPriceList_Normal order by Model_Group");
        DrpVehGroupCode.DataTextField = "Model_Group";
        //DrpVehGroupCode.DataValueField = "FinId";
        DrpVehGroupCode.DataBind();
        DrpVehGroupCode.Items.Insert(0, "Select VehGroup Code");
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
            db.ExecuteData("delete from Product_Master where ProductId=" + e.CommandArgument.ToString() + "");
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