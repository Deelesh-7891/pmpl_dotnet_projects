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
            //FillRegion();
            //FillLocation();
           // FillVehGroupCode();
            FillGrid();
            //CheckUser();
        }
    }

    public void FillGrid()
    {
        string str = "SELECT * FROM CHKMaster where ";

        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    str += "Region = '" + DrpRegion.SelectedItem.Text + "' and ";
        //}
        //if (DrpLocation.SelectedIndex > 0)
        //{
        //    str += "Location = '" + DrpLocation.SelectedItem.Text + "' and ";
        //}
        //if (drpcat.SelectedIndex > 0)
        //{
        //    str += "ItemCategory = '" + drpcat.SelectedItem.Text + "' and ";
        //}
        if (txtprdcode.Text != "")
        {
            str += "ChassisNumber like '%" + txtprdcode.Text + "%' and ";
        }
        if (txtItemName.Text != "")
        {
            str += "CustId like '%" + txtItemName.Text + "%' and ";
        }
        str += "CHKMaster.CHKId != '' order by CHKMaster.CHKId desc";
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();

        lblTotal.Text = ds.Tables[0].Rows.Count.ToString();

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
    //protected void btnExporttoExcel_Click(object sender, EventArgs e)
    //{
    //    Response.Clear();
    //    Response.Buffer = true;
    //    Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
    //    Response.Charset = "";
    //    Response.ContentType = "application/vnd.ms-excel";
    //    using (StringWriter sw = new StringWriter())
    //    {
    //        HtmlTextWriter hw = new HtmlTextWriter(sw);

    //        //To Export all pages
    //        Grd.AllowPaging = false;
    //        FillGrid();

    //        //Grd.HeaderRow.BackColor = Color.White;
    //        foreach (TableCell cell in Grd.HeaderRow.Cells)
    //        {
    //            cell.BackColor = Grd.HeaderStyle.BackColor;
    //        }
    //        foreach (GridViewRow row in Grd.Rows)
    //        {
    //            //row.BackColor = Color.White;
    //            foreach (TableCell cell in row.Cells)
    //            {
    //                if (row.RowIndex % 2 == 0)
    //                {
    //                    cell.BackColor = Grd.AlternatingRowStyle.BackColor;
    //                }
    //                else
    //                {
    //                    cell.BackColor = Grd.RowStyle.BackColor;
    //                }
    //                cell.CssClass = "textmode";
    //            }
    //        }

    //        Grd.RenderControl(hw);

    //        //style to format numbers to string
    //        string style = @"<style> .textmode { } </style>";
    //        Response.Write(style);
    //        Response.Output.Write(sw.ToString());
    //        Response.Flush();
    //        Response.End();
    //    }
    //}
    //protected void Grd_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        Label lblType = (Label)e.Row.FindControl("lblType");
    //        Label lblAmt = (Label)e.Row.FindControl("lblAmt");
    //        if (lblType != null)
    //        {
    //            int typeId = Convert.ToInt32(lblType.Text);
    //            bool chk = db.Exist("select ItemRate from Purchase_Details where ProductId = " + typeId + "");
    //            if (chk)
    //            {
    //                DataSet ds = db.GetData("select avg(ItemRate) as avgprice from Purchase_Details where ProductId = " + typeId + "");

    //                //lblType.Text = Convert.ToDouble((db.GetData("select avg(ItemRate) from Purchase_Details where ProductId = " + typeId + "")).Tables[0].Rows[0][0]).ToString("n0");
    //                Label lblBalQty = (Label)e.Row.FindControl("lblBalQty");
    //                lblAmt.Text = (Convert.ToDouble(lblBalQty.Text) * Convert.ToDouble(ds.Tables[0].Rows[0]["avgprice"])).ToString("n0");
    //            }
    //            else
    //            {
    //                //lblType.Text = "0.00";
    //                Label lblBalQty = (Label)e.Row.FindControl("lblBalQty");
    //                DataSet ds1 = db.GetData("select CP from Product_Master where ProductId = " + typeId + "");
    //                lblAmt.Text = (Convert.ToDouble(lblBalQty.Text) * Convert.ToDouble(ds1.Tables[0].Rows[0]["CP"])).ToString("n0");
                    
    //            }
    //        }
    //    }
    //}

    protected void DrpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        //FillLocation();
    }

    protected void Grd_RowCommand1(object sender, GridViewCommandEventArgs e)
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
}