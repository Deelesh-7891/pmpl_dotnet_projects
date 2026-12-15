using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Invoiceprint : System.Web.UI.Page
{
    DB db = new DB();
    DataSet ds = new DataSet();
    DataTable tbl = new DataTable();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        fillDetails();
    }

    public void fillDetails()
    {
        string str1 = "select CustomerID,BillNumber,CustomerName,SaleType,Placeofsupply,VIN,VechileModel.ModelNo,PANNo,MobileNo from InvoiceHeader";
        str1 += " INNER JOIN VechileModel on InvoiceHeader.ModelNo = VechileModel.ModelId";
        str1 += " where InvHeadId = 1015";
        DataSet ds = db.GetData(str1);
        lbl_CustomerId.Text = ds.Tables[0].Rows[0]["CustomerID"].ToString();
        lbl_InvoiceNo.Text = ds.Tables[0].Rows[0]["BillNumber"].ToString();
        lbl_Custname.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        lbl_SaleType.Text = ds.Tables[0].Rows[0]["SaleType"].ToString();
        lbl_placeofsupply.Text = ds.Tables[0].Rows[0]["Placeofsupply"].ToString();
        lbl_vinno.Text = ds.Tables[0].Rows[0]["VIN"].ToString();
        lbl_vehiclemodel.Text = ds.Tables[0].Rows[0]["ModelNo"].ToString();
        lbl_panno.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
        lbl_contno.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();



    }
}