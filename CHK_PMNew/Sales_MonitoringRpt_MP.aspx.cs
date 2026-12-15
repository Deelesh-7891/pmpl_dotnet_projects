using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Drawing;


public partial class _Default : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["LocationCode"] == null)
        //{
        //    Response.Redirect("SignIn.aspx", false);
        //}
        if (!(Page.IsPostBack))
        {
            //FillRegion();
            //FillVehGroupCode();
            FillGrid();
        }
    }

    public void CheckUser()
    {
        DataSet ds = db.GetData("select UserType from UserLogins where RLoginId = " + Session["recid"] + "");
        if (ds.Tables[0].Rows[0]["UserType"].ToString() == "Cashier" || ds.Tables[0].Rows[0]["UserType"].ToString() == "Manager")
        {
            //DrpLocation.Enabled = false;
        }
    }

    public void FillRegion()
    {
        //DrpRegion.Items.Clear();
        //DrpRegion.DataSource = db.GetDataTest("select * from RegionMaster order by RegionName");
        //DrpRegion.DataTextField = "RegionName";
        //DrpRegion.DataValueField = "RegionId";
        //DrpRegion.DataBind();
        //DrpRegion.Items.Insert(0, "Select Region");
    }

    public void FillLocation()
    {
        //DrpLocation.Items.Clear();
        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    DrpLocation.DataSource = db.GetDataTest("select * from Location where DMS_Code != '' and RegionId = " + DrpRegion.SelectedValue + " order by LocationName");
        //    DrpLocation.DataTextField = "LocationName";
        //    DrpLocation.DataValueField = "DMS_Code";
        //    DrpLocation.DataBind();
        //}
        //DrpLocation.Items.Insert(0, "Select Location");
    }

    public void FillGrid()
    {
        string str = "select CHKMaster.CHKListNo,CHKListDate,Location_Code,CustId,DMSInvoiceNo,DMSInvoiceDate,CustomerType,CUSTOMER_NAME,MobileNo,FINANCER,FINANCERBranch,LoanType,PayoutAmount,";
        str += "Model_Group,VariantCode,ChassisNumber,EngineNumber,ColorDescription,Corp_Description,DSE_1,DSE_2,Team_Leader,Ex_Showroom,Corp_Amount,Cons_Offer,Exch_Offer,MSSFOffer,";
        str += "Addnl_Offer,Cost_OfVehicle,TCS_Deduction,Insu_Type,Insu_Amount,EW_Type,EW_Amount,RTP_Type,RTO_Amount,MGA_Scheme,MGA_Amount,AutoCard_Amount,";
        str += "MCP_Charges,FastTag_Amount,OnRoad_Amount,CHKStatus,CHKDescription,VIN,MCDParkChrg,HPNchrg,DOAmount,sum(PaymentAmount) as totrecd,sum(PaymentAmount)- OnRoad_Amount as BalAmt from CHKMaster, CHKPaymentDtl where ";
        str += "month(CHKMaster.CHKListDate) = month(getdate()) and CHKMaster.CHKId = CHKPaymentDtl.CHKId and fyid = " + Session["FYId"] + " and ";

        //if (DrpRegion.SelectedIndex > 0)
        //{
        //    str += "Region = '" + DrpRegion.SelectedItem.Text + "' and ";
        //}

        //if (DrpLocation.SelectedIndex > 0)
        //{
        //    str += "Location_Code = '" + DrpLocation.SelectedValue + "' and ";
        //}

        //if (drpcat.SelectedIndex > 0)
        //{
        //    str += "ItemCategory = '" + drpcat.SelectedItem.Text + "' and ";
        //}

        if (txtCustId.Text != "")
        {
            str += "CustId like '%" + txtCustId.Text + "%' and ";
        }
        if (txtChassisNumber.Text != "")
        {
            str += "ChassisNumber = '" + txtChassisNumber.Text + "' and ";
        }
        if (txtFromDate.Text != "")
        {
            str += "CHKListDate >= '" + txtFromDate.Text + "' and ";
        }
        if (txtToDate.Text != "")
        {
            str += "CHKListDate <= '" + txtToDate.Text + "' and ";
        }

        str += "CHKMaster.CHKId != '' and CHKMaster.CHKStatus = 'Open' and CHKMaster.Location_Code in ('GLR','AGS','BDR','EWH','MOR','OAD','SAN','SPU','SHI','AHO','BEE','RTO','GNA','GUN','GWZ') group by ";
        str += "CHKMaster.CHKListNo,CHKListDate,Location_Code,CustId,DMSInvoiceNo,DMSInvoiceDate,CustomerType,CUSTOMER_NAME,MobileNo,FINANCER,FINANCERBranch,LoanType,PayoutAmount,";
        str += "Model_Group,VariantCode,ChassisNumber,EngineNumber,ColorDescription,Corp_Description,DSE_1,DSE_2,Team_Leader,Ex_Showroom,Corp_Amount,Cons_Offer,Exch_Offer,";
        str += "Addnl_Offer,MSSFOffer,Cost_OfVehicle,TCS_Deduction,Insu_Type,Insu_Amount,EW_Type,EW_Amount,RTP_Type,RTO_Amount,MGA_Scheme,MGA_Amount,AutoCard_Amount,";
        str += "MCP_Charges,FastTag_Amount,OnRoad_Amount,CHKDescription,VIN,MCDParkChrg,HPNchrg,DOAmount,CHKStatus";
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();

        lblTotal.Text = ds.Tables[0].Rows.Count.ToString();
    }
    public void FillVehGroupCode()
    {
        //DrpVehGroupCode.DataSource = db.GetDataTest("select distinct Model_Group from CHKPriceList_Normal order by Model_Group");
        //DrpVehGroupCode.DataTextField = "Model_Group";
        //DrpVehGroupCode.DataValueField = "FinId";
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
        //if (e.CommandName == "Ac")
        //{
        //    db.ExecuteData("update Product_Master set IsActive = (case when IsActive=1 then 0 else 1 end) where ProductId=" + e.CommandArgument + "");
        //    FillGrid();
        //}
        //if (e.CommandName == "Ed")
        //{
        //    Response.Redirect("Product_Edit.aspx?id=" + e.CommandArgument.ToString() + "");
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
        //Response.Clear();
        //Response.Buffer = true;
        //Response.AddHeader("content-disposition", "attachment;filename=CheckListDetails" + DateTime.Now.ToShortDateString() + ".xls");
        //Response.Charset = "";
        //Response.ContentType = "application/vnd.ms-excel";
        //using (StringWriter sw = new StringWriter())
        //{
        //    HtmlTextWriter hw = new HtmlTextWriter(sw);

        //    //To Export all pages
        //    Grd.AllowPaging = false;
        //    FillGrid();

        //    //Grd.HeaderRow.BackColor = Color.White;
        //    //foreach (TableCell cell in Grd.HeaderRow.Cells)
        //    //{
        //    //    cell.BackColor = Grd.HeaderStyle.BackColor;
        //    //}
        //    //foreach (GridViewRow row in Grd.Rows)
        //    //{
        //    //    //row.BackColor = Color.White;
        //    //    foreach (TableCell cell in row.Cells)
        //    //    {
        //    //        if (row.RowIndex % 2 == 0)
        //    //        {
        //    //            cell.BackColor = Grd.AlternatingRowStyle.BackColor;
        //    //        }
        //    //        else
        //    //        {
        //    //            cell.BackColor = Grd.AlternatingRowStyle.BackColor;
        //    //        }
        //    //        cell.CssClass = "textmode";
        //    //    }
        //    //}

        //    Grd.RenderControl(hw);

        //    //style to format numbers to string
        //    string style = @"<style> .textmode { } </style>";
        //    Response.Write(style);
        //    Response.Output.Write(sw.ToString());
        //    Response.Flush();
        //    Response.End();

            //New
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
                this.FillGrid();

                Grd.HeaderRow.BackColor = Color.White;
                foreach (TableCell cell in Grd.HeaderRow.Cells)
                {
                    cell.BackColor = Grd.HeaderStyle.BackColor;
                }
            //foreach (GridViewRow row in Grd.Rows)
            //{
            //    row.BackColor = Color.White;
            //    foreach (TableCell cell in row.Cells)
            //    {
            //        if (row.RowIndex % 2 == 0)
            //        {
            //            //cell.BackColor = Grd.AlternatingRowStyle.BackColor;
            //            cell.BackColor = row.BackColor;
            //        }
            //        else
            //        {
            //            cell.BackColor = row.BackColor;
            //        }
            //        cell.CssClass = "textmode";
            //    }
            //}

            Grd.RenderControl(hw);

                //style to format numbers to string
                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }

            //New
            

        
    }
    protected void Grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //double dbvalue = Convert.ToDouble(e.Row.Cells[35].Text);
            //e.Row.Cells[7].Text = String.Format("{0:0.00}", dbvalue);

            DataRowView drv = e.Row.DataItem as DataRowView;

            if (Convert.ToDouble(drv["BalAmt"]) < 0)
            {
                
                e.Row.BackColor = System.Drawing.Color.Red;
                e.Row.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                e.Row.BackColor = System.Drawing.Color.Green;
                e.Row.ForeColor = System.Drawing.Color.White;
            }
        }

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

    protected void DrpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillLocation();
    }



}