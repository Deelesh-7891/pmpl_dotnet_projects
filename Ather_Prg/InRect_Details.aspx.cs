using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
//using RMG;
using System.Globalization;

public partial class Reports_CheckList_Details1 : System.Web.UI.Page
{
    DB db = new DB();
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["recname"] == null)
        {
            Response.Redirect("User_Login.aspx", false);
        }
        if (!(Page.IsPostBack))
        {
            fillPaymentMode();
            FillGrid();
        }
    }
      
    public void FillLocation()
    {
        //DrpLocation.Items.Clear();
        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    DrpLocation.DataSource = db.GetDataTest("select * from Location where RegionId = " + DrpRegion.SelectedValue + " order by LocationName");
        //    DrpLocation.DataTextField = "LocationName";
        //    DrpLocation.DataValueField = "LocationId";
        //    DrpLocation.DataBind();
        //}
        //DrpLocation.Items.Insert(0, "Select Location");
    }

    public void fillPaymentMode()
    {
        DrpPaymentMode.Items.Add("CASH");
        DrpPaymentMode.Items.Add("CHEQUE");
        DrpPaymentMode.Items.Add("CREDIT/DEBIT CARD");
        DrpPaymentMode.Items.Add("RTGS/NEFT");
        DrpPaymentMode.Items.Add("UPI");
        DrpPaymentMode.Items.Add("PAYTM");
        DrpPaymentMode.Items.Add("INSTA MOJO");
        DrpPaymentMode.Items.Insert(0, "Select Payment Mode");
    }

    public void FillGrid()
    {
        string str = "SELECT * FROM Trans_Details where ";

        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    str += "Region = '" + DrpRegion.SelectedItem.Text + "' and ";
        //}
        //if (DrpLocation.SelectedIndex > 0)
        //{
        //    str += "Location = '" + DrpLocation.SelectedItem.Text + "' and ";
        //}
        if (DrpPaymentMode.SelectedIndex > 0)
        {
            str += "ModeOfPayment = '" + DrpPaymentMode.SelectedItem.Text + "' and ";
        }
        if (txtFromDate.Text != "")
        {
            str += "cast(TransDate as date)  >= '" + txtFromDate.Text + "' and ";
        }
        if (txtToDate.Text != "")
        {
            str += "cast(TransDate as date) <= '" + txtToDate.Text + "' and ";
        }

        if (txtVehRegNo.Text != "")
        {
            str += "VehRegNo like '%" + txtVehRegNo.Text + "%' and ";
        }
        if (txtRctNo.Text != "")
        {
            str += "RectNo like '%" + txtRctNo.Text + "%' and ";
        }
        //if (txtChkListNo.Text != "")
        //{
        //    str += "CHKListNo like '%" + txtChkListNo.Text + "%' and ";
        //}

        str += "Trans_Details.LocationId = '" + Session["LocationCode"] + "' order by Trans_Details.TransId desc";
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();

        lblTotal.Text = ds.Tables[0].Rows.Count.ToString();
        //string str1 = "select sum(RecAmount) as RecAmount from Trans_Details where ";
        //if (DrpPaymentMode.SelectedIndex > 0)
        //{
        //    str1 += "ModeOfPayment = '" + DrpPaymentMode.SelectedItem.Text + "' and ";
        //}
        //if (txtFromDate.Text != "")
        //{
        //    str1 += "cast(TransDate as date)  >= '" + txtFromDate.Text + "' and ";
        //}
        //if (txtToDate.Text != "")
        //{
        //    str1 += "cast(TransDate as date) <= '" + txtToDate.Text + "' and ";
        //}

        //if (txtVehRegNo.Text != "")
        //{
        //    str1 += "VehRegNo like '%" + txtVehRegNo.Text + "%' and ";
        //}
        //if (txtRctNo.Text != "")
        //{
        //    str1 += "RectNo like '%" + txtRctNo.Text + "%' and ";
        //}
        //str1 += "Trans_Details.LocationId = '" + Session["LocationCode"] + "'";
        //DataSet ds1 = db.GetDataTest(str1);
        //if (ds1.Tables[0].Rows.Count > 0)
        //{
        //    lblTotAmt.Text = Convert.ToDecimal(ds1.Tables[0].Rows[0]["RecAmount"]).ToString();
        //}

    }
    public void FillVehGroupCode()
    {
        //DrpVehGroupCode.DataSource = db.GetDataTest("select distinct Model_Group from CHKPriceList_Normal order by Model_Group");
        //DrpVehGroupCode.DataTextField = "Model_Group";
        //DrpVehGroupCode.DataValueField = "FinId";
        //DrpVehGroupCode.DataBind();
        //DrpVehGroupCode.Items.Insert(0, "Select VehGroup Code");
    }

    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "Ac")
        //{
        //    db.ExecuteData("update Product_Master set IsActive = (case when IsActive=1 then 0 else 1 end) where ProductId=" + e.CommandArgument + "");
        //    FillGrid();
        //}
        //if (e.CommandName == "Ed")
        //{
        //    Response.Redirect("../Chklst_Edit.aspx?id=" + e.CommandArgument.ToString() + "");
        //}

        //if (e.CommandName == "Pn")
        //{
        //    Response.Redirect("../Rect_Print.aspx?printid=" + e.CommandArgument.ToString() + "");
        //}

        //if (e.CommandName == "De")
        //{
        //    db.ExecuteData("delete from Product_Master where ProductId=" + e.CommandArgument.ToString() + "");
        //    FillGrid();
        //}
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


    protected void btnsearch_Click(object sender, EventArgs e)
    {
        FillGrid();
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
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label lblType = (Label)e.Row.FindControl("lblType");
        //    Label lblAmt = (Label)e.Row.FindControl("lblAmt");
        //    if (lblType != null)
        //    {
        //        int typeId = Convert.ToInt32(lblType.Text);
        //        bool chk = db.Exist("select ItemRate from Purchase_Details where ProductId = " + typeId + "");
        //        if (chk)
        //        {
        //            DataSet ds = db.GetData("select avg(ItemRate) as avgprice from Purchase_Details where ProductId = " + typeId + "");
        //            //lblType.Text = Convert.ToDouble((db.GetData("select avg(ItemRate) from Purchase_Details where ProductId = " + typeId + "")).Tables[0].Rows[0][0]).ToString("n0");
        //            Label lblBalQty = (Label)e.Row.FindControl("lblBalQty");
        //            lblAmt.Text = (Convert.ToDouble(lblBalQty.Text) * Convert.ToDouble(ds.Tables[0].Rows[0]["avgprice"])).ToString("n0");
        //        }
        //        else
        //        {
        //            //lblType.Text = "0.00";
        //            Label lblBalQty = (Label)e.Row.FindControl("lblBalQty");
        //            DataSet ds1 = db.GetData("select CP from Product_Master where ProductId = " + typeId + "");
        //            lblAmt.Text = (Convert.ToDouble(lblBalQty.Text) * Convert.ToDouble(ds1.Tables[0].Rows[0]["CP"])).ToString("n0");
        //        }
        //    }
        //}
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        // Confirms that an HtmlForm control is rendered for the
        //specified ASP.NET server control at run time.
    }

    protected void DrpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillLocation();
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        //ds = db.GetData("Select CHKId from CHKMaster where CHKListNo = '" + txtChkListNo.Text + "'");
        //if (ds.Tables[0].Rows.Count > 0)
        //{
        //    int chkid = Convert.ToInt32((db.GetData("Select CHKId from CHKMaster where CHKListNo = '" + txtChkListNo.Text + "'").Tables[0].Rows[0]["CHKId"]));
        //    //string redirect = "<script>window.open(../Chk_Print.aspx?printid='" + chkid + "');</script>";
        //    //Response.Write(redirect);
        //    Response.Redirect("../Chk_Print.aspx?printid='" + chkid + "'");
        //}
        //else
            //Functions.MsgBox("Check List No. does not exist!");
    }

    protected void Grd_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Ac")
        {
            //db.ExecuteData("update Product_Master set IsActive = (case when IsActive=1 then 0 else 1 end) where ProductId=" + e.CommandArgument + "");
            //FillGrid();
        }
        if (e.CommandName == "Ed")
        {
            //Response.Redirect("../Chklst_Edit.aspx?id=" + e.CommandArgument.ToString() + "");
        }

        if (e.CommandName == "Pn")
        {
            //Response.Redirect("Rect_Print.aspx?printid=" + e.CommandArgument.ToString() + "");

            Response.Write("<script>");
            Response.Write("window.open('Rect_PrintUser.aspx?printid=" + e.CommandArgument.ToString() + "','_blank')");
            Response.Write("</script>");
        }

        if (e.CommandName == "De")
        {
            //db.ExecuteData("delete from Product_Master where ProductId=" + e.CommandArgument.ToString() + "");
            //FillGrid();
        }
    }

}