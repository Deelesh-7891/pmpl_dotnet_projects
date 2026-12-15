using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using RMG;
using System.Globalization;

public partial class AdminPanel_QOH_Reports : System.Web.UI.Page
{

    DB db = new DB();
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["LocationCode"] == null)
        //{
        //    Response.Redirect("SignIn.aspx", false);
        //}
        if (!(Page.IsPostBack))
        {
            //FillRegion();
            FillLocation();

            clsDropDownList.FillDDL(ddl_ProductCategory, Constants.tblItemGroup, "id", "cat_name");
            //FillVehGroupCode();

            //for (int month = 1; month <= 12; month++)
            //{
            //    string monthName = DateTimeFormatInfo.CurrentInfo.GetMonthName(month);
            //    DrpMonthName.Items.Add(new ListItem(monthName, month.ToString().PadLeft(2, '0')));
            //}
            //for (int month = 1; month <= 12; month++)
            //{
            //    DrpMonthCode.Items.Add(new ListItem(month.ToString().PadLeft(2, '0'), month.ToString().PadLeft(2, '0')));
            //}
            //DrpMonthName.SelectedIndex = 4;
            FillGrid();
        }
    }

    public void FillLocation()
    {
        DrpLocation.Items.Clear();
        //if (DrpRegion.SelectedIndex > 0)
        //{
        //DrpLocation.DataSource = db.GetDataTest("select * from Location where RegionId = " + DrpRegion.SelectedValue + " order by LocationName");
        DrpLocation.DataSource = db.GetDataTest("select * from stock_location order by loc_name");
        DrpLocation.DataTextField = "loc_name";
        DrpLocation.DataValueField = "loc_id";
        DrpLocation.DataBind();
        //}
        DrpLocation.Items.Insert(0, "Select Location");
    }

    public void FillGrid()
    {
        // string str = "select e.loc_code,c.loc_name,a.added_on,d.stock_code,d.name,b.prev_qty,b.qty,svat,stock_qty.price from stock_transaction a ";
        //string str = "select e.loc_code,c.loc_name,a.added_on,d.stock_code,d.name,b.prev_qty,b.qty,d.Price,d.GST from stock_transaction a ";
        //str += "inner join stock_transaction_qty b on a.id = b.trans_id ";
        //str += "left outer join stock_location c on a.source_loc = c.loc_id ";
        //str += "left outer join stock_location e on a.dest_loc = e.loc_id ";
        //str += "left outer join stock_master d on b.prod_qty = d.id ";
        //str += "left outer join stock_category f on d.cat_id = f.id where ";


        string str = "select a.Id,e.loc_name,a.added_on,f.cat_name,d.stock_code,d.name,b.prev_qty,b.qty,d.Price,d.GST,b.qty*d.Price as TotValue from stock_transaction a ";
        str += "inner join stock_transaction_qty b on a.id = b.trans_id ";
        str += "left outer join stock_location e on a.dest_loc = e.loc_id  ";
        str += "left outer join stock_master d on b.prod_qty = d.id ";
        
        str += "left outer join stock_category f on d.cat_id = f.id where ";

        if (DrpLocation.SelectedIndex > 0)
        {
            str += "a.dest_loc = '" + DrpLocation.SelectedValue + "' and ";
        }
        if(ddl_ProductCategory.SelectedIndex > 0)
        {
            str += "d.cat_id = '" + ddl_ProductCategory.SelectedValue + "' and ";
        }
        if (ddl_ProductCode.SelectedIndex > 0)
        {
            str += "b.prod_qty = '" + ddl_ProductCode.SelectedValue + "' and ";
        }
        if (txtFromDate.Text != "")
        {
            str += "cast(a.added_on as date) >= '" + txtFromDate.Text + "' and ";
        }
        if (txtToDate.Text != "")
        {
            str += "cast(a.added_on as date) <= '" + txtToDate.Text + "' and ";
        }

        str += "a.added_on >= '2022-01-01'";
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();

        //lblTotal.Text = ds.Tables[0].Rows.Count.ToString();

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
            Response.Redirect("CHK_Edit.aspx?id=" + e.CommandArgument.ToString() + "");
        }

        if (e.CommandName == "Pn")
        {
            //Response.Redirect("../Chk_Print.aspx?printid=" + e.CommandArgument.ToString() + "");
            //string redirect = "<script>window.open('Price_List.aspx?printid= " + e.CommandArgument.ToString() + "');</script>";
            //Response.Write(redirect);
            LinkButton linktestpage2 = (LinkButton)e.CommandArgument;
            Response.Redirect("../Chk_Print.aspx?printid=" + linktestpage2.Text);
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

    protected void ddl_ProductCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        string cat_id = ddl_ProductCategory.SelectedValue.ToString();
        clsDropDownList.FillDDLwithcat(ddl_ProductCode, Constants.tblstock_master, "id", "stock_code", cat_id);
    }
    
    protected void Grd_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Pn")
        {
            Response.Write("<script>window.open ('GatePass_Print.aspx?printid=" + e.CommandArgument + "','_blank');</script>");
        }
    }
}