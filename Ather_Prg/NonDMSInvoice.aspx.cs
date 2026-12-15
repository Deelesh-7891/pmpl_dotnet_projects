using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class CounterSale : System.Web.UI.Page
{
    DB db = new DB();
    DataTable tbl = new DataTable();
    SqlCommand cmd = new SqlCommand();
    string str = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
    SqlConnection con = new SqlConnection("Data Source=localhost;Initial Catalog= BasePage_BO;Integrated Security= true;");

    public object Functions { get; private set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        // ddl_billtype.Items.Insert(0, "Select");
        if (!IsPostBack)
        {
            fillcustsegment();
            fillmodel();
        }
        DateTime dt = DateTime.Today;
        txt_Date.Text = dt.ToString("yyyy/MM/dd");
    }

    public void fillcustsegment()
    {
        ddl_segment.DataSource = db.GetData("select * from CustSegment");
        ddl_segment.DataValueField = "CustId";
        ddl_segment.DataTextField = "CustSegName";
        ddl_segment.DataBind();
        ddl_segment
            .Items.Insert(0, "Select");

    }

    public void fillmodel()
    {
        ddl_model.DataSource = db.GetData("select * from VechileModel");
        ddl_model.DataValueField = "ModelId";
        ddl_model.DataTextField = "ModelNo";
        ddl_model.DataBind();
        ddl_model.Items.Insert(0, "select");
    }

    public void clear()
    {
        ddl_billtype.SelectedIndex = 0;
        txt_billNo.Text = "";
        // txt_Date.Text = "";
        ddl_paymentmode.SelectedIndex = 0;
        ddl_segment.SelectedIndex = 0;
        txt_receiptno.Text = "";
        txt_CustName.Text = "";
        ddl_Saletype.SelectedIndex = 0;
        txt_mobno.Text = "";
        txt_custid.Text = "";
        txt_discountvalue.Text = "";
        txt_discountamount.Text = "";
        txt_ticketno.Text = "";
        txt_billvalue.Text = "";
        txt_placeofsupply.Text = "";
        txt_vin.Text = "";
        ddl_model.SelectedIndex = 0;
        txt_remarks.Text = "";
        txt_panno.Text = "";
        txt_basevalue.Text = "";


    }


    protected void btn_Save_Click(object sender, EventArgs e)
    {
        string pid = "";
        SqlDataReader dr;
        // string RECNO = txt_receiptno.Text;
        string strdlt = "Insert into InvoiceHeader(BillType,BillNumber,Date,PaymentMode,CustomerSegment,ReceiptNo,CustomerName,SaleType,MobileNo,CustomerID,DiscountValue,DiscountAmt,PickTicketNum,BillValue,Placeofsupply,VIN,BaseValue,PANNo,ModelNo,Remarks)Values";
        strdlt += "('" + ddl_billtype.SelectedItem.Text + "','" + txt_billNo.Text + "','" + txt_Date.Text + "','" + ddl_paymentmode.SelectedItem.Text + "'," + ddl_segment.SelectedValue + ",'" + txt_receiptno.Text + "','" + txt_CustName.Text + "','" + ddl_Saletype.SelectedItem.Text + "','" + txt_mobno.Text + "','" + txt_custid.Text + "','" + txt_discountvalue.Text + "','" + txt_discountamount.Text + "','" + txt_ticketno.Text + "','" + txt_billvalue.Text + "','" + txt_placeofsupply.Text + "','" + txt_vin.Text + "','" + txt_billvalue.Text + "','" + txt_panno.Text + "'," + ddl_model.SelectedValue + ",'" + txt_remarks.Text + "')";
        cmd.CommandText = strdlt;
        //lbl_msg.Text = "Record Updated Sucessfully";
        //clear();

        //Response.Redirect("../Invoiceprint.aspx?InvHeadId=" + ViewState["InvHeadId"] + "");
        //Response.Redirect("Invoiceprint.aspx");
        SqlParameter pr = new SqlParameter("@return", SqlDbType.Int);
        pr.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(pr);
        con.Open();
        int res = cmd.ExecuteNonQuery();

        if (res == 1)
        {
            string query = "select max(InvHeadId) as MaxInvHeadId from InvoiceHeader";
            dr = db.datareader(query);
            if (dr.Read())
            {
                pid = dr["MaxInvHeadId"].ToString();
                // ViewState["print_id"] = pid;
            }
            for (int i = 0; i < GrdDetail.Rows.Count; i++)
            {
                Label PartNumber = (Label)GrdDetail.Rows[i].FindControl("PartNumber");
                Label SellingPrice = (Label)GrdDetail.Rows[i].FindControl("SellingPrice");
                Label BillType = (Label)GrdDetail.Rows[i].FindControl("BillType");
                Label BillQuantity = (Label)GrdDetail.Rows[i].FindControl("BillQuantity");
                Label Disc = (Label)GrdDetail.Rows[i].FindControl("Disc");

                // DateTime dt = DateTime.Parse(RecDate.Text);
                //string date = dt.ToString("dd/MM/yyyy");
                //string date = dt.ToString("yyyy-MM-dd");

                string strdlt1 = "insert into InvoiceDetail(InvHeadId,PartNumber,SellingPrice,Billquantity,BillType,Disc) values ";
                strdlt1 += "('" + pid + "','" + txt_partNo.Text + "','" + txt_sellingprice.Text + "','" + txt_billQuantity.Text + "','" + ddl_billtype2.SelectedItem.Text + "','" + txt_disc.Text + "')";
                db.ExecuteData(strdlt1);

            }
            //ClearAll();

            //Functions.MsgBox("Check List Saved Sucessfully");
            //Response.Redirect("Reports/CheckList_Details.aspx");
        }
    }

    protected void btn_Add_Click(object sender, EventArgs e)
    {
        int SNO = 0;
        if (GrdDetail.Rows.Count > 0)
        {
        }


        if (ViewState["tbl"] != null)
        {
            tbl = (DataTable)ViewState["tbl"];
            SNO = tbl.Rows.Count;
            DataRow dtrow = tbl.NewRow();
            dtrow["SNO"] = SNO + 1;
            dtrow["PartNumber"] = txt_partNo.Text;
            dtrow["SellingPrice"] = txt_sellingprice.Text;
            dtrow["BillType"] = ddl_billtype2.SelectedItem.Text;
            dtrow["BillQuantity"] = txt_billQuantity.Text;
            dtrow["Disc%"] = txt_disc.Text;
            tbl.Rows.Add(dtrow);
            GrdDetail.DataSource = tbl;
            GrdDetail.DataBind();
        }
        else
        {
            SNO = 1;
            DataColumn cl1 = new DataColumn();
            cl1.ColumnName = "SNO";
            DataColumn cl2 = new DataColumn();
            cl2.ColumnName = "PartNumber";
            DataColumn cl3 = new DataColumn();
            cl3.ColumnName = "SellingPrice";
            DataColumn cl4 = new DataColumn();
            cl4.ColumnName = "BillType";
            DataColumn cl5 = new DataColumn();
            cl5.ColumnName = "BillQuantity";
            DataColumn cl6 = new DataColumn();
            cl6.ColumnName = "Disc%";

            tbl.Columns.Add(cl1);
            tbl.Columns.Add(cl2);
            tbl.Columns.Add(cl3);
            tbl.Columns.Add(cl4);
            tbl.Columns.Add(cl5);
            tbl.Columns.Add(cl6);

            DataRow dtrow = tbl.NewRow();
            dtrow["SNO"] = SNO;
            dtrow["PartNumber"] = txt_partNo.Text;
            dtrow["SellingPrice"] = txt_sellingprice.Text;
            dtrow["BillType"] = ddl_billtype2.SelectedItem.Text;
            dtrow["BillQuantity"] = txt_billQuantity.Text;
            dtrow["Disc%"] = txt_disc.Text;

            tbl.Rows.Add(dtrow);
            GrdDetail.DataSource = tbl;
            GrdDetail.DataBind();
            ViewState["tbl"] = tbl;
        }
        ddl_billtype2.SelectedIndex = 0;
        txt_partNo.Text = "";
        txt_sellingprice.Text = "";
        txt_billQuantity.Text = "";
        txt_disc.Text = "";
        // CalcTotReceipts();
        // CalcOnRoadPrice();


    }

    protected void btn_print_click(object sender, EventArgs e)
    {
        Response.Redirect("Invoiceprint.aspx");
    }


}
