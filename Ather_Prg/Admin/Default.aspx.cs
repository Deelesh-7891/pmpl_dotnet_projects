using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
//using RMG;

public partial class Admin_Default : System.Web.UI.Page
{
    DB db = new DB();
    DataSet ds = new DataSet();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!(Page.IsPostBack))
        {
            FillRegion();
            //FillLocation();
            FillGrid();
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
            DrpLocation.DataSource = db.GetDataTest("select * from Location where RegionId = " + DrpRegion.SelectedValue + " order by LocationName");
            DrpLocation.DataTextField = "LocationName";
            DrpLocation.DataValueField = "LocationId";
            DrpLocation.DataBind();
        }
        DrpLocation.Items.Insert(0, "Select Location");
    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        FillGrid();
    }

    public void FillGrid()
    {
        string str = "SELECT * FROM Trans_Details where ";

        //if (DrpLocation.SelectedIndex > 0)
        //{
        //    str += "DMS_Code = '" + DrpLocation.SelectedItem.Text + "' and ";
        //}
        //if (drpcat.SelectedIndex > 0)
        //{
        //    str += "ItemCategory = '" + drpcat.SelectedItem.Text + "' and ";
        //}
        if (txtReceiptNo.Text != "")
        {
            str += "RectNo like '%" + txtReceiptNo.Text + "%' and ";
        }
        //if (txtItemName.Text != "")
        //{
        //    str += "VariantCode like '%" + txtItemName.Text + "%' and ";
        //}
        str += "Trans_Details.TransId != '' order by Trans_Details.TransDate";
        DataSet ds = db.GetDataTest(str);
        Grd.DataSource = ds;
        Grd.DataBind();

        lblTotal.Text = ds.Tables[0].Rows.Count.ToString();
    }

    protected void Grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Grd.PageIndex = e.NewPageIndex;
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

    protected void DrpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillLocation();
    }


    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Pn")
        {
            Response.Redirect("../Rect_PrintAdmin.aspx?printid=" + e.CommandArgument.ToString() + "");
        }

        if (e.CommandName == "CN")
        {
            ds = db.GetData("select * from Trans_Details where TransId = "+ e.CommandArgument +"");
           // string strdlt = "Insert into Trans_Details(RectNo,VehRegNo,TransDate,InsurerName,ModeOfPayment,TransNumber,ChequeDate,DrawerBank,DepositBank,LastDigitCC,CustomerName,PolicyNumber,InstrumentNumber,RecAmount,Remarks,LocationId,InsuType,HSBCActNo,IsActive,CreatedOn,CreatedBy,FYID,RefID) Values";
            string strdlt = "Insert into Trans_Details(RectNo,VehRegNo,IsActive) Values";
            strdlt += "('" + ds.Tables[0].Rows[0]["RectNo"] + "'+'R','" + ds.Tables[0].Rows[0]["VehRegNo"] + "',0)";
                   db.ExecuteData(strdlt);


        }
    }
}