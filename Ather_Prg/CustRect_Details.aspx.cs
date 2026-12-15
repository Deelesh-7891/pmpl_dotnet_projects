using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

//using RMG;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_CheckList_Details1 : System.Web.UI.Page
{
    DB db = new DB();
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["recname"] == null)
        {
            Response.Redirect("SignIn.aspx", false);
        }
        if (!(Page.IsPostBack))
        {
            fillPaymentMode();
            ViewState["IsSearch"] = false;
            FillGrid(false);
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
        DrpPaymentMode.Items.Add("NET BANKING");
        DrpPaymentMode.Items.Add("UPI / QR CODE");
        DrpPaymentMode.Items.Add("RTGS / NEFT");
        DrpPaymentMode.Items.Insert(0, "Select Payment Mode");
    }

    //public void FillGrid()
    //{
    //    string str = "SELECT top 100* FROM Rect_Details where ";

    //    if (DrpPaymentMode.SelectedIndex > 0)
    //    {
    //        str += "ModeOfPayment = '" + DrpPaymentMode.SelectedItem.Text + "' and ";
    //    }
    //    if (txtFromDate.Text != "")
    //    {
    //        str += "cast(RecDate as date)  >= '" + txtFromDate.Text + "' and ";
    //    }
    //    if (txtToDate.Text != "")
    //    {
    //        str += "cast(RecDate as date) <= '" + txtToDate.Text + "' and ";
    //    }
    //    if (txtRctNo.Text != "")
    //    {
    //        str += "RectNo like '%" + txtRctNo.Text + "%' and ";
    //    }

    //    if (txtCustomerId.Text != "")
    //    {
    //        str += "CustId like '%" + txtCustomerId.Text + "%' and ";
    //    }

    //    str += "Rect_Details.LocationId = '" + Session["LocationCode"] + "' order by Rect_Details.TransId desc";
    //    DataSet ds = db.GetDataTest(str);
    //    Grd.DataSource = ds;
    //    Grd.DataBind();

    //    lblTotal.Text = ds.Tables[0].Rows.Count.ToString();

    //}

    public void FillGrid(bool isSearch = false)
    {
        string str = "SELECT ";

        // Default: TOP 100
        // Search: All matching records
        if (!isSearch)
        {
            str += "TOP 100 ";
        }

        str += "* FROM Rect_Details WHERE ";

        if (DrpPaymentMode.SelectedIndex > 0)
        {
            str += "ModeOfPayment = '" + DrpPaymentMode.SelectedItem.Text + "' AND ";
        }

        if (txtFromDate.Text != "")
        {
            str += "CAST(RecDate AS date) >= '" + txtFromDate.Text + "' AND ";
        }

        if (txtToDate.Text != "")
        {
            str += "CAST(RecDate AS date) <= '" + txtToDate.Text + "' AND ";
        }

        if (txtRctNo.Text != "")
        {
            str += "RectNo LIKE '%" + txtRctNo.Text + "%' AND ";
        }

        if (txtCustomerId.Text != "")
        {
            str += "CustId LIKE '%" + txtCustomerId.Text + "%' AND ";
        }

        str += "Rect_Details.IsDelete = 0 and Rect_Details.LocationId = '" + Session["LocationCode"] + "' ";

        str += "ORDER BY Rect_Details.TransId DESC";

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
        ViewState["IsSearch"] = true;
        FillGrid(true);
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

        if (e.CommandName == "Cn")
        {
            int id = Convert.ToInt32(e.CommandArgument);

            string query = @"
                BEGIN TRY
                    BEGIN TRANSACTION;

                    -- Insert new cancelled receipt record
                    INSERT INTO Rect_Details
                    (
                        FYID, LocationId, RectNo, RecDate, OrderId,
                        CustId, CustomerName, Cust_GSTNo, Cust_PANNo,
                        PhoneNo, Add1, City, State, Pin, ChassisNo,
                        ModeOfPayment, TransNumber, ChequeDate, DrawerBank,
                        DepositBank, RecAmount, Remarks, CreatedOn,
                        CreatedBy, IsActive, IsDelete, REC_TYPE, VehNo,
                        VINNo, InvoiceNo, ModelId, SalPerId, IntStatus
                    )
                    SELECT
                        FYID, LocationId, RectNo + 'R', RecDate, OrderId,
                        CustId, CustomerName, Cust_GSTNo, Cust_PANNo,
                        PhoneNo, Add1, City, State, Pin, ChassisNo,
                        ModeOfPayment, TransNumber, ChequeDate, DrawerBank,
                        DepositBank, RecAmount, Remarks, GETDATE(),
                        CreatedBy, IsActive, 1, REC_TYPE, VehNo,
                        VINNo, InvoiceNo, ModelId, SalPerId, IntStatus
                    FROM Rect_Details
                    WHERE TransId = @TransId
                    AND ISNULL(IsDelete, 0) = 0;

                    IF @@ROWCOUNT = 0
                        THROW 50001, 'Receipt already cancelled or not found.', 1;

                    -- Update original receipt
                    UPDATE Rect_Details
                    SET IsDelete = 1
                    WHERE TransId = @TransId
                    AND ISNULL(IsDelete, 0) = 0;

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;

                    THROW;
                END CATCH";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["YourConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@TransId", SqlDbType.Int).Value = id;

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();

                        ScriptManager.RegisterStartupScript(
                            this, this.GetType(), "msg",
                            "alert('Receipt cancelled successfully.');", true);
                    }
                    catch (Exception ex)
                    {
                        string message = ex.Message.Replace("'", "\\'");

                        ScriptManager.RegisterStartupScript(
                            this, this.GetType(), "error",
                            "alert('" + message + "');", true);
                    }
                }
            }

            FillGrid(false);
        }
    }


    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtFromDate.Text = "";
        txtToDate.Text = "";
        txtRctNo.Text = "";
        DrpPaymentMode.SelectedIndex = 0;
        FillGrid();
    }

    //protected void btnExport_Click(object sender, EventArgs e)
    //{
    //    Response.Clear();
    //    Response.Buffer = true;
    //    Response.AddHeader("content-disposition", "attachment;filename=AtherReceipts.xls");
    //    Response.Charset = "";
    //    Response.ContentType = "application/vnd.ms-excel";
    //    using (StringWriter sw = new StringWriter())
    //    {
    //        HtmlTextWriter hw = new HtmlTextWriter(sw);

    //        //To Export all pages
    //        Grd.AllowPaging = false;
    //        FillGrid(true);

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

    protected void btnExport_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition",
            "attachment;filename=AtherReceipts.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        using (StringWriter sw = new StringWriter())
        {
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            Grd.AllowPaging = false;

            bool isSearch = ViewState["IsSearch"] != null &&
                            Convert.ToBoolean(ViewState["IsSearch"]);

            FillGrid(isSearch);

            foreach (TableCell cell in Grd.HeaderRow.Cells)
            {
                cell.BackColor = Color.White;
            }

            foreach (GridViewRow row in Grd.Rows)
            {
                foreach (TableCell cell in row.Cells)
                {
                    if (row.RowIndex % 2 == 0)
                        cell.BackColor = Grd.AlternatingRowStyle.BackColor;
                    else
                        cell.BackColor = Grd.RowStyle.BackColor;

                    cell.CssClass = "textmode";
                }
            }

            Grd.RenderControl(hw);

            string style = @"<style>.textmode { }</style>";

            Response.Write(style);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
    }


}