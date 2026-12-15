using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data.SqlClient;        
using ADODB;
using System.Configuration;
using System.IO;
using System.Data;
using System.Globalization;
using RMG;

public partial class AdminPanel_Import_Product : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        ADODB.Connection oConn = new ADODB.ConnectionClass();
        ADODB.Recordset oRS = new ADODB.RecordsetClass();
        if (!Page.IsPostBack)
        {
            FillLocation();
            FillFileFormat();
            FillGSTIN();
            for (int month = 1; month <= 12; month++)
            {
                string monthName = DateTimeFormatInfo.CurrentInfo.GetMonthName(month);
                //DrpMonthName.Items.Add(new ListItem(monthName, month.ToString().PadLeft(2, '0')));
            }
            for (int month = 1; month <= 12; month++)
            {
                //DrpMonthCode.Items.Add(new ListItem(month.ToString().PadLeft(2, '0'), month.ToString().PadLeft(2, '0')));
            }
        }
    }


    public void FillLocation()
    {
        //DrpLocation.DataSource = db.GetDataTest("select * from Location where DMS_Code != '' order by LocationName");
        //DrpLocation.DataTextField = "LocationName";
        //DrpLocation.DataValueField = "DMS_Code";
        //DrpLocation.DataBind();
        //DrpLocation.Items.Insert(0, "Select Location");
    }

    public void FillGSTIN()
    {
        //DrpGSTIN.Items.Insert(0, "Select GSTIN to upload");
        //DrpGSTIN.Items.Insert(1, "08AABCP2035Q1Z6");
        //DrpGSTIN.Items.Insert(2, "09AABCP2035Q2Z3");
        //DrpGSTIN.Items.Insert(3, "07AABCP2035Q1Z8");
        //DrpGSTIN.Items.Insert(4, "23AABCP2035Q1ZE");
        //DrpGSTIN.Items.Insert(5, "06AABCP2035Q1ZA");
        //DrpGSTIN.Items.Insert(6, "06AABCP2035Q2Z9");
        //DrpGSTIN.Items.Insert(7, "23AASFP5938L1ZJ");
    }

    public void FillFileFormat()
    {
        DrpFile.Items.Insert(0, "Select File to upload");
        DrpFile.Items.Insert(1, "ATHER Customer Booking");
        DrpFile.Items.Insert(2, "ATHER Product info");
        DrpFile.Items.Insert(3, "ATHER Vehicle Sale");
        DrpFile.Items.Insert(4, "ATHER Vehicle Purchase");
        DrpFile.Items.Insert(5, "ATHER Counter Sale");
        DrpFile.Items.Insert(6, "ATHER Workshop Sale");
        DrpFile.Items.Insert(7, "Ather Part Purchase");
        //DrpFile.Items.Insert(8, "Ather Customer Master");
    }



    protected void btImport_Click(object sender, EventArgs e)
    {
        //Upload and save the file
        if (DrpFile.SelectedIndex > 0)
        {
            string excelPath = Server.MapPath("~/upload/") + Path.GetFileName(FileUpload.PostedFile.FileName);
            FileUpload.SaveAs(excelPath);

            string conString = string.Empty;
            string extension = Path.GetExtension(FileUpload.PostedFile.FileName);
            switch (extension)
            {
                case ".xls": //Excel 97-03
                    conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                    break;
                case ".xlsx": //Excel 07 or higher
                    conString = ConfigurationManager.ConnectionStrings["Excel07+ConString"].ConnectionString;
                    break;
            }
            conString = string.Format(conString, excelPath);
            using (OleDbConnection excel_con = new OleDbConnection(conString))
            {
                if (DrpFile.SelectedItem.Text == "ATHER Vehicle Sale")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[46] { new DataColumn("Order", typeof(string)),
                    new DataColumn("Invoice : Order : Order ID",typeof(string)),
                    new DataColumn("Invoice Type",typeof(string)),
                   // new DataColumn("Invoice : Order : Billing Address",typeof(string)),
                   // new DataColumn("Invoice : Order : Billing State/Province (text only)",typeof(string)),
                    new DataColumn("Invoice : Order : Bill to Phone",typeof(string)),
                    new DataColumn("Invoice Number",typeof(string)),
                    new DataColumn("Invoice Date",typeof(DateTime)),
                    new DataColumn("Invoice : Branch : Zone",typeof(string)),
                    new DataColumn("Dealer", typeof(string)),
                    new DataColumn("Invoice : Order : Dealer Code", typeof(string)),
                    new DataColumn("Branch", typeof(string)),
                    new DataColumn("Invoice : Order : Branch Code", typeof(string)),
                    new DataColumn("Invoice : Order : Account Name",typeof(string)),
                    new DataColumn("Customer GSTIN", typeof(string)),
                    //new DataColumn("Product Family", typeof(string)),
                    //new DataColumn("Product Material Id", typeof(string)),
                    //new DataColumn("Product Name", typeof(string)),
                    new DataColumn("HSN/SAC Code", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : VIN", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : Serial Number", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : Motor Number", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : Manufacture Date", typeof(DateTime)),
                    new DataColumn("Invoice Line : Order Item SNo : Registration Number", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : Battery Number", typeof(string)),
                    new DataColumn("Invoice : Order : Financier Name", typeof(string)),
                    new DataColumn("Invoice : Order : Order Date", typeof(DateTime)),
                    new DataColumn("Invoice : Order : Order source", typeof(string)),
                    new DataColumn("Subsidy Added", typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Unit Price", typeof(string)),
                    new DataColumn("Discount Amount", typeof(string)),
                    new DataColumn("Ather Credit Amount", typeof(string)),
                    new DataColumn("Taxable Amount", typeof(string)),
                    new DataColumn("CGST (%)", typeof(string)),
                    new DataColumn("CGST", typeof(string)),
                    new DataColumn("SGST %", typeof(string)),
                    new DataColumn("SGST", typeof(string)),
                    new DataColumn("IGST %", typeof(string)),
                    new DataColumn("IGST", typeof(string)),
                    new DataColumn("Tax Amount", typeof(string)),
                    new DataColumn("Total Amount", typeof(string)),
                    new DataColumn("Central Subsidy", typeof(string)),
                    new DataColumn("State Subsidy", typeof(string)),
                    new DataColumn("Total Post GST Discount", typeof(string)),
                    new DataColumn("Invoice : Order : Order Total", typeof(string)),
                    new DataColumn("Invoice : Order : Status", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : Status", typeof(string)),
                    new DataColumn("Cancellation Date", typeof(DateTime)),
                    new DataColumn("Invoice : Order : Type", typeof(string)),
                    new DataColumn("Invoice : Order : Billing Address", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_sale";
                            sqlBulkCopy.ColumnMappings.Add("Order", "OrderId");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order ID", "Invoice_Order_ID");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Type", "Invoice_Type");
                            //sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Billing Address", "Invoice_Order_Billing_Address");
                            //sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Billing State/Province (text only)", "Invoice_Order_Billing_State_Province");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Bill to Phone", "Invoice_Order_Bill_to_Phone");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Number", "Invoice_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Date", "Invoice_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Branch : Zone", "Invoice_Branch_Zone");
                            sqlBulkCopy.ColumnMappings.Add("Dealer", "Dealer");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Dealer Code", "Invoice_Order_Dealer_Code");
                            sqlBulkCopy.ColumnMappings.Add("Branch", "Branch");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Branch Code", "Invoice_Order_Branch_Code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Account Name", "Invoice_Order_Account_Name");
                            sqlBulkCopy.ColumnMappings.Add("Customer GSTIN", "Customer_GSTIN");
                            //sqlBulkCopy.ColumnMappings.Add("Product Family", "Product_Family");
                            //sqlBulkCopy.ColumnMappings.Add("Product Material Id", "Product_Material_Id");
                            //sqlBulkCopy.ColumnMappings.Add("Product Name", "Product_Name");
                            sqlBulkCopy.ColumnMappings.Add("HSN/SAC Code", "HSN_SAC_Code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : VIN", "Invoice_Line_Order_Item_SNo_VIN");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Serial Number", "Invoice_Line_Order_Item_SNo_Serial_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Motor Number", "Invoice_Line_Order_Item_SNo_Motor_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Manufacture Date", "Invoice_Line_Order_Item_SNo_Manufacture_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Registration Number", "Invoice_Line_Order_Item_SNo_Registration_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Battery Number", "Invoice_Line_Order_Item_SNo_Battery_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Financier Name", "Invoice_Order_Financier_Name");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order Date", "Invoice_Order_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order source", "Invoice_Order_source");
                            sqlBulkCopy.ColumnMappings.Add("Subsidy Added", "Subsidy_Added");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Unit Price", "Unit_Price");
                            sqlBulkCopy.ColumnMappings.Add("Discount Amount", "Discount_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Ather Credit Amount", "Ather_Credit_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Amount", "Taxable_Amount");
                            sqlBulkCopy.ColumnMappings.Add("CGST (%)", "CGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST %", "SGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("IGST %", "IGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("Tax Amount", "Tax_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Total Amount", "Total_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Central Subsidy", "Central_Subsidy");
                            sqlBulkCopy.ColumnMappings.Add("State Subsidy", "State_Subsidy");
                            sqlBulkCopy.ColumnMappings.Add("Total Post GST Discount", "Total_Post_GST_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order Total", "Invoice_Order_Total");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Status", "Invoice_Order_Status");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Status", "Invoice_Line_Order_Item_SNo_Status");
                            sqlBulkCopy.ColumnMappings.Add("Cancellation Date", "Cancellation_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Type", "Invoice_Order_Type");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Billing Address", "Billing_Address");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Part Purchase

                else if (DrpFile.SelectedItem.Text == "Ather Part Purchase")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[26] { new DataColumn("Invoice date", typeof(string)),
                    new DataColumn("Invoice Number",typeof(string)),
                    new DataColumn("Ather Order ID", typeof(string)),
                    new DataColumn("Invoice Quantity",typeof(string)),
                    new DataColumn("Ship to Code", typeof(string)),
                    new DataColumn("SAP reference Number", typeof(string)),
                    new DataColumn("Material number", typeof(string)),
                    new DataColumn("Material Description",typeof(string)),
                    new DataColumn("Billing Doc Type", typeof(string)),
                    new DataColumn("Price",typeof(string)),
                    new DataColumn("Pre GST Discount", typeof(string)),
                    new DataColumn("Taxable Amount", typeof(string)),
                    new DataColumn("Plant GST regNo", typeof(string)),
                    new DataColumn("Region of del plant Desc", typeof(string)),
                    new DataColumn("Shipping Plant Description", typeof(string)),
                    new DataColumn("SAP FI Document",typeof(string)),
                    new DataColumn("Billing Type Description", typeof(string)),
                    new DataColumn("Supply Type(B2B/B2C/EXPORT/SEZ)", typeof(string)),
                    new DataColumn("Shipping Plant", typeof(string)),
                    new DataColumn("IGST", typeof(string)),
                    new DataColumn("Qty*Price", typeof(string)),
                    new DataColumn("Document Type(Invoice/DN/CN)",typeof(string)),
                    new DataColumn("IGST in %", typeof(string)),
                    new DataColumn("Total Tax Amount", typeof(string)),
                    new DataColumn("Total Invoice Amount", typeof(string)),
                    new DataColumn("HSN/SAC code", typeof(string)),

                    });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_Part_Purchase";
                            sqlBulkCopy.ColumnMappings.Add("Invoice date", "InvoiceDate");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Number", "InvoiceNumber");
                            sqlBulkCopy.ColumnMappings.Add("Ather Order ID", "AtherOrderID");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Quantity", "InvoiceQuantity");
                            sqlBulkCopy.ColumnMappings.Add("Ship to Code", "ShiptoCode");
                            sqlBulkCopy.ColumnMappings.Add("SAP reference Number", "SAPReferenceNumber");
                            sqlBulkCopy.ColumnMappings.Add("Material number", "MaterialNumber");
                            sqlBulkCopy.ColumnMappings.Add("Material Description", "MaterialDescription");
                            sqlBulkCopy.ColumnMappings.Add("Billing Doc Type", "BillingDocType");
                            sqlBulkCopy.ColumnMappings.Add("Price", "Price");
                            sqlBulkCopy.ColumnMappings.Add("Pre GST Discount", "PreGSTDiscount");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Amount", "TaxableAmount");
                            sqlBulkCopy.ColumnMappings.Add("Plant GST regNo", "PlantGSTregNo");
                            sqlBulkCopy.ColumnMappings.Add("Region of del plant Desc", "RegionDelplantDesc");
                            sqlBulkCopy.ColumnMappings.Add("Shipping Plant Description", "ShippingDescription");
                            sqlBulkCopy.ColumnMappings.Add("SAP FI Document", "SAP_FI_Document");
                            sqlBulkCopy.ColumnMappings.Add("Billing Type Description", "BillingTypeDescription");
                            sqlBulkCopy.ColumnMappings.Add("Supply Type(B2B/B2C/EXPORT/SEZ)", "SupplyType_B2B_B2C_EXPORT_SEZ");
                            sqlBulkCopy.ColumnMappings.Add("Shipping Plant", "ShippingPlant");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("Qty*Price", "QtyPrice");
                            sqlBulkCopy.ColumnMappings.Add("Document Type(Invoice/DN/CN)", "DocumentTypeInvoice_DN_CN");
                            sqlBulkCopy.ColumnMappings.Add("IGST in %", "IGSTrt");
                            sqlBulkCopy.ColumnMappings.Add("Total Tax Amount", "TotalTaxAmount");
                            sqlBulkCopy.ColumnMappings.Add("Total Invoice Amount", "TotalInvoiceAmount");
                            sqlBulkCopy.ColumnMappings.Add("HSN/SAC code", "HSN_SAC_Code");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            //db.ExecuteDataMSIL("update Ather_Part_Purchase set IsActive = 0 where IsActive is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Part Purchase

                else if (DrpFile.SelectedItem.Text == "ATHER Vehicle Purchase")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[32] { new DataColumn("Inv DT", typeof(string)),
                    new DataColumn("Inv No",typeof(string)),
                    new DataColumn("GR No", typeof(string)),
                    new DataColumn("GR DT",typeof(string)),
                    new DataColumn("QTY", typeof(string)),
                    new DataColumn("Dealer Code", typeof(string)),
                    new DataColumn("Mfg Serial No", typeof(string)),
                    new DataColumn("LOB",typeof(string)),
                    new DataColumn("Material", typeof(string)),
                    new DataColumn("Colour",typeof(string)),
                    new DataColumn("Total Basic Value", typeof(string)),
                    new DataColumn("Part Disc", typeof(string)),
                    new DataColumn("Fame Disc", typeof(string)),
                    new DataColumn("Taxable Value", typeof(string)),
                    new DataColumn("Logistics Ins Handling", typeof(string)),
                    new DataColumn("ATHER GSTN No",typeof(string)),
                    new DataColumn("Supplier_Name", typeof(string)),
                    new DataColumn("VIN Number", typeof(string)),
                    new DataColumn("Motor number", typeof(string)),
                    new DataColumn("Veh Reg No", typeof(string)),
                    new DataColumn("Transporter", typeof(string)),
                    new DataColumn("Mode of Trans",typeof(string)),
                    new DataColumn("E-Way Bill No", typeof(string)),
                    new DataColumn("CGST AMT", typeof(string)),
                    new DataColumn("SGST AMT", typeof(string)),
                    new DataColumn("IGST AMT", typeof(string)),
                    new DataColumn("CGST RATE", typeof(string)),
                    new DataColumn("SGST RATE", typeof(string)),
                    new DataColumn("IGST RATE", typeof(string)),
                    new DataColumn("SO Number", typeof(string)),
                    new DataColumn("Charger Serial No", typeof(string)),
                    new DataColumn("HSN Code", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_Purchase";
                            sqlBulkCopy.ColumnMappings.Add("Inv DT", "Inv_DT");
                            sqlBulkCopy.ColumnMappings.Add("Inv No", "Inv_No");
                            sqlBulkCopy.ColumnMappings.Add("GR No", "GR_No");
                            sqlBulkCopy.ColumnMappings.Add("GR DT", "GR_DT");
                            sqlBulkCopy.ColumnMappings.Add("QTY", "QTY");
                            sqlBulkCopy.ColumnMappings.Add("Dealer Code", "Dealer_Code");
                            sqlBulkCopy.ColumnMappings.Add("Mfg Serial No", "Mfg_Serial_No");
                            sqlBulkCopy.ColumnMappings.Add("LOB", "LOB");
                            sqlBulkCopy.ColumnMappings.Add("Material", "Material");
                            sqlBulkCopy.ColumnMappings.Add("Colour", "Colour");
                            sqlBulkCopy.ColumnMappings.Add("Total Basic Value", "Total_Basic_Value");
                            sqlBulkCopy.ColumnMappings.Add("Part Disc", "Discount");
                            sqlBulkCopy.ColumnMappings.Add("Fame Disc", "Discount1");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
                            sqlBulkCopy.ColumnMappings.Add("Logistics Ins Handling", "Logistics_Ins_Handling");
                            sqlBulkCopy.ColumnMappings.Add("ATHER GSTN No", "ATHER_GSTN_No");
                            sqlBulkCopy.ColumnMappings.Add("Supplier_Name", "Supplier_Name");
                            sqlBulkCopy.ColumnMappings.Add("VIN Number", "VIN_Number");
                            sqlBulkCopy.ColumnMappings.Add("Motor number", "Motor_Number");
                            sqlBulkCopy.ColumnMappings.Add("Veh Reg No", "Veh_Reg_No");
                            sqlBulkCopy.ColumnMappings.Add("Transporter", "Transporter");
                            sqlBulkCopy.ColumnMappings.Add("Mode of Trans", "Mode_of_Trans");
                            sqlBulkCopy.ColumnMappings.Add("E-Way Bill No", "E_Way_Bill_No");
                            sqlBulkCopy.ColumnMappings.Add("CGST AMT", "CGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("SGST AMT", "SGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("IGST AMT", "IGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("CGST RATE", "CGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("SGST RATE", "SGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("IGST RATE", "IGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("SO Number", "SO_Number");
                            sqlBulkCopy.ColumnMappings.Add("Charger Serial No", "Charger_Serial_No");
                            sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_Code");

                            
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update Ather_Purchase set IntStatus = 0 where IntStatus is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Product info

                else if (DrpFile.SelectedItem.Text == "ATHER Product info")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[2] { new DataColumn("Order Number", typeof(string)),
                    new DataColumn("Product Code",typeof(string)),
                   

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_Productnfo";
                            sqlBulkCopy.ColumnMappings.Add("Order Number", "Order_Id");
                            sqlBulkCopy.ColumnMappings.Add("Product Code", "Product_Code");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            //db.ExecuteDataMSIL("update Ather_Purchase set IntStatus = 0 where IntStatus is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //product info
                else if (DrpFile.SelectedItem.Text == "ATHER Counter Sale")
                {
                   
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("Order_Id", typeof(string)),
                    
                    new DataColumn("VIN_No",typeof(string)),
                    new DataColumn("Order Type",typeof(string)),
                    new DataColumn("Invoice : Order : Order ID",typeof(string)),
                    new DataColumn("Invoice Type",typeof(string)),
                    new DataColumn("Invoice : Order : Billing Address",typeof(string)),
                    new DataColumn("Invoice : Order : Billing State/Province (text only)",typeof(string)),
                    new DataColumn("Invoice Number",typeof(string)),
                    new DataColumn("Invoice Date",typeof(DateTime)),
                    new DataColumn("Invoice : Order : Branch Code",typeof(string)),
                    new DataColumn("Invoice_Account_Name", typeof(string)),
                    new DataColumn("Customer GSTIN", typeof(string)),
                    new DataColumn("Product Material Id", typeof(string)),
                    new DataColumn("HSN/SAC Code", typeof(string)),
                    new DataColumn("Invoice Line : Order Item SNo : Serial Number",typeof(string)),
                    new DataColumn("Invoice : Order : Order Date", typeof(DateTime)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Unit Price", typeof(string)),
                    new DataColumn("Discount Amount", typeof(string)),
                    new DataColumn("Taxable Amount", typeof(string)),
                    new DataColumn("CGST (%)", typeof(string)),
                    new DataColumn("CGST", typeof(string)),
                    new DataColumn("SGST %", typeof(string)),
                    new DataColumn("SGST", typeof(string)),
                    new DataColumn("IGST %", typeof(string)),
                    new DataColumn("IGST", typeof(string)),
                    new DataColumn("Total Amount", typeof(string)),
                    new DataColumn("Total Post GST Discount", typeof(string)),
                    new DataColumn("Invoice : Order : Order Total", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_countersale";
                            
                            sqlBulkCopy.ColumnMappings.Add("Order_Id", "Order_Id");
                            sqlBulkCopy.ColumnMappings.Add("VIN_No", "VIN_No");
                            sqlBulkCopy.ColumnMappings.Add("Order Type", "Order_Type");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order ID", "Invoice_OrderID");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Type", "Invoice_Type");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Billing Address", "Billing_Address");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Billing State/Province (text only)", "Billing_State");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Number", "Invoice_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Date", "Invoice_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Branch Code", "Invoice_Branch_Code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Account_Name", "Invoice_Account_Name");
                            sqlBulkCopy.ColumnMappings.Add("Customer GSTIN", "Customer_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Product Material Id", "Product_Material_Id");
                            sqlBulkCopy.ColumnMappings.Add("HSN/SAC Code", "HSN_SAC_Code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Line : Order Item SNo : Serial Number", "Item_Serial_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order Date", "Order_Date");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Unit Price", "Unit_Price");
                            sqlBulkCopy.ColumnMappings.Add("Discount Amount", "Discount_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Amount", "Taxable_Amount");
                            sqlBulkCopy.ColumnMappings.Add("CGST (%)", "CGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST %", "SGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("IGST %", "IGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("Total Amount", "Total_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Total Post GST Discount", "Total_Post_GST_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Invoice : Order : Order Total", "Order_Total");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update Ather_countersale set createddate=getdate(),IntStatus = 0 where IntStatus is null");
                           

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "ATHER Customer Booking")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[17] { new DataColumn("PARENT_GROUP", typeof(string)),

                    new DataColumn("Order Number",typeof(string)),
                    new DataColumn("Account Name",typeof(string)),
                    new DataColumn("Account Owner",typeof(string)),
                    new DataColumn("Order Start Date",typeof(DateTime)),
                    new DataColumn("Order Type",typeof(string)),
                    new DataColumn("Order Amount",typeof(string)),
                    new DataColumn("Created Date",typeof(DateTime)),
                    new DataColumn("Order Product ID",typeof(string)),
                    new DataColumn("Product Name", typeof(string)),
                    new DataColumn("Product Code", typeof(string)),
                    new DataColumn("List Price", typeof(string)),
                    new DataColumn("Unit Price", typeof(string)),
                    new DataColumn("Quantity",typeof(string)),
                    new DataColumn("Total Price", typeof(string)),
                    new DataColumn("Branch Zone", typeof(string)),
                    new DataColumn("Status",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_Booking";
                            sqlBulkCopy.ColumnMappings.Add("Order Number", "Order_Number");
                            sqlBulkCopy.ColumnMappings.Add("Account Name", "Account_Name");
                            sqlBulkCopy.ColumnMappings.Add("Account Owner", "Account_Owner");
                            sqlBulkCopy.ColumnMappings.Add("Order Start Date", "Order_Start_Date");
                            sqlBulkCopy.ColumnMappings.Add("Order Type", "Order_Type");
                            sqlBulkCopy.ColumnMappings.Add("Order Amount", "Order_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Created Date", "Created_Date");
                            sqlBulkCopy.ColumnMappings.Add("Order Product ID", "Order_Product_ID");
                            sqlBulkCopy.ColumnMappings.Add("Product Name", "Product_Name");
                            sqlBulkCopy.ColumnMappings.Add("Product Code", "Product_Code");
                            sqlBulkCopy.ColumnMappings.Add("List Price", "List_Price");
                            sqlBulkCopy.ColumnMappings.Add("Unit Price", "Unit_Price");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Total Price", "Total_Price");
                            sqlBulkCopy.ColumnMappings.Add("Branch Zone", "Branch_Zone");
                            sqlBulkCopy.ColumnMappings.Add("Status", "Status");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "ATHER Workshop Sale")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[36] { new DataColumn("Order_Id", typeof(string)),

                    new DataColumn("Job Card Number",typeof(string)),
                    new DataColumn("Invoice Number",typeof(string)),
                    new DataColumn("Created Date",typeof(DateTime)),
                    new DataColumn("Invoiced Date",typeof(DateTime)),
                    new DataColumn("Vehicle: Registration Number",typeof(string)),
                    new DataColumn("Vehicle: VIN",typeof(string)),
                    new DataColumn("Account: Account Name",typeof(string)),
                    new DataColumn("Service Technician: Full Name",typeof(string)),
                    new DataColumn("Vehicle: Asset Name",typeof(string)),
                    new DataColumn("Product Material Id",typeof(string)),
                    new DataColumn("Product Name", typeof(string)),
                    new DataColumn("Product HSN Code", typeof(string)),
                    new DataColumn("Product Family", typeof(string)),
                    new DataColumn("Job Card Type", typeof(string)),
                    new DataColumn("Repair Type",typeof(string)),
                    new DataColumn("Amount", typeof(string)),
                    new DataColumn("Pre GST Discount", typeof(string)),
                    new DataColumn("Odometer Reading", typeof(string)),
                    new DataColumn("EInvoice IRN", typeof(string)),
                    new DataColumn("Account: Billing Address", typeof(string)),
                    new DataColumn("Branch: DMS Branch Code", typeof(string)),
                    new DataColumn("Branch: Account Name", typeof(string)),
                    new DataColumn("Branch: GSTIN", typeof(string)),
                    new DataColumn("Branch: Billing City", typeof(string)),
                    new DataColumn("Payment Mode", typeof(string)),
                    new DataColumn("IGST %", typeof(string)),
                    new DataColumn("IGST", typeof(string)),
                    new DataColumn("CGST %", typeof(string)),
                    new DataColumn("CGST", typeof(string)),
                    new DataColumn("SGST %", typeof(string)),
                    new DataColumn("SGST", typeof(string)),
                    new DataColumn("Total Tax", typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Total Amount", typeof(string)),
                    new DataColumn("Customer GSTIN", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis8"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.Ather_WorkshopSale";
                            sqlBulkCopy.ColumnMappings.Add("Order_Id", "Order_Id");
                            sqlBulkCopy.ColumnMappings.Add("Job Card Number", "Job_Card_Number");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Number", "Invoice_Number");
                            sqlBulkCopy.ColumnMappings.Add("Created Date", "Created_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invoiced Date", "Invoiced_Date");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle: Registration Number", "Vehicle_Reg_Number");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle: VIN", "Vehicle_VIN");
                            sqlBulkCopy.ColumnMappings.Add("Account: Account Name", "Account_Account_Name");
                            sqlBulkCopy.ColumnMappings.Add("Service Technician: Full Name", "Service_Tech_Name");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle: Asset Name", "Vehicle_Asset_Name");
                            sqlBulkCopy.ColumnMappings.Add("Product Material Id", "Product_Material_Id");
                            sqlBulkCopy.ColumnMappings.Add("Product Name", "Product_Name");
                            sqlBulkCopy.ColumnMappings.Add("Product HSN Code", "HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("Product Family", "Product_Family");
                            sqlBulkCopy.ColumnMappings.Add("Job Card Type", "Job_Card_Type");
                            sqlBulkCopy.ColumnMappings.Add("Repair Type", "Repair_Type");
                            sqlBulkCopy.ColumnMappings.Add("Amount", "Amount");
                            sqlBulkCopy.ColumnMappings.Add("Pre GST Discount", "Pre_GST_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Odometer Reading", "Odometer_Reading");
                            sqlBulkCopy.ColumnMappings.Add("EInvoice IRN", "EInvoice_IRN");
                            sqlBulkCopy.ColumnMappings.Add("Account: Billing Address", "Billing_Address");
                            sqlBulkCopy.ColumnMappings.Add("Branch: DMS Branch Code", "DMS_Branch_Code");
                            sqlBulkCopy.ColumnMappings.Add("Branch: Account Name", "Branch_Account_Name");
                            sqlBulkCopy.ColumnMappings.Add("Branch: GSTIN", "Branch_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Branch: Billing City", "Billing_City");
                            sqlBulkCopy.ColumnMappings.Add("Payment Mode", "Payment_Mode");
                            sqlBulkCopy.ColumnMappings.Add("IGST %", "IGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("CGST %", "CGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST %", "SGST_Rate");
                            sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("Total Tax", "Total_Tax");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Total Amount", "Total_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Customer GSTIN", "Customer_GSTIN");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update Ather_WorkshopSale set Order_Id = '',createddate=getdate(),IntStatus = 0 where IntStatus is null");
                            db.ExecuteDataMSIL("update Ather_WorkshopSale set Order_Id = RIGHT(Vehicle_VIN, 7) where IntStatus = 0");
                            

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else
                    lblmsg.Text = "Please select correct File!";
            }
        }
        else
            Functions.MsgBox("Please Select File to Import !");   
    }

    //protected void btnDMSImport_Click(object sender, EventArgs e)
    //{
    //    if (DrpFile.SelectedIndex > 0)
    //    {
    //        string excelPath = Server.MapPath("~/upload/") + Path.GetFileName(FileUpload.PostedFile.FileName);
    //        FileUpload.SaveAs(excelPath);

    //        string conString = string.Empty;
    //        string extension = Path.GetExtension(FileUpload.PostedFile.FileName);
    //        switch (extension)
    //        {
    //            case ".xls": //Excel 97-03
    //                conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
    //                break;
    //            case ".xlsx": //Excel 07 or higher
    //                conString = ConfigurationManager.ConnectionStrings["Excel07+ConString"].ConnectionString;
    //                break;
    //        }
    //        conString = string.Format(conString, excelPath);
    //        using (OleDbConnection excel_con = new OleDbConnection(conString))
    //        {
    //            if (DrpFile.SelectedItem.Text == "DMS Sale Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();

    //                //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
    //                dtExcelData.Columns.AddRange(new DataColumn[115] {
    //            new DataColumn("Outlet1",typeof(string)),
    //            new DataColumn("Location_Code",typeof(string)),
    //            new DataColumn("Sale_TYPE",typeof(string)),
    //            new DataColumn("Status",typeof(string)),
    //            new DataColumn("Inv_No",typeof(string)),
    //            new DataColumn("Inv_dt",typeof(DateTime)),
    //            new DataColumn("CANCEL_No",typeof(string)),
    //            new DataColumn("CANCEL_DATE",typeof(DateTime)),
    //            new DataColumn("Del_DT",typeof(DateTime)),
    //            new DataColumn("Prom_Delv._Date",typeof(DateTime)),
    //            new DataColumn("Model",typeof(string)),
    //            new DataColumn("Fuel_Type",typeof(string)),
    //            new DataColumn("Variant_cd",typeof(string)),
    //            new DataColumn("Variant_DESC",typeof(string)),
    //            new DataColumn("Clr_cd",typeof(string)),
    //            new DataColumn("Clr_DESC",typeof(string)),
    //            new DataColumn("Chassis",typeof(string)),
    //            new DataColumn("Engine",typeof(string)),
    //            new DataColumn("MUL_INV_No",typeof(string)),
    //            new DataColumn("Mul_Inv_Dt",typeof(DateTime)),
    //            new DataColumn("Customer_id",typeof(string)),
    //            new DataColumn("Salutation",typeof(string)),
    //            new DataColumn("Customer_Name",typeof(string)),
    //            new DataColumn("ADD1",typeof(string)),
    //            new DataColumn("ADD2",typeof(string)),
    //            new DataColumn("ADD3",typeof(string)),
    //            new DataColumn("City",typeof(string)),
    //            new DataColumn("Pincode",typeof(string)),
    //            new DataColumn("Pin_DESC",typeof(string)),
    //            new DataColumn("Team_Lead",typeof(string)),
    //            new DataColumn("DSE",typeof(string)),
    //            new DataColumn("DSA",typeof(string)),
    //            new DataColumn("Hypo",typeof(string)),
    //            new DataColumn("Hyp_Address",typeof(string)),
    //            new DataColumn("Hyp_Amount",typeof(string)),
    //            new DataColumn("Reg_No",typeof(string)),
    //            new DataColumn("EW_Type",typeof(string)),
    //            new DataColumn("STD_code",typeof(string)),
    //            new DataColumn("Res_Phone",typeof(string)),
    //            new DataColumn("STD_Code_comp",typeof(string)),
    //            new DataColumn("OFF_Phone",typeof(string)),
    //            new DataColumn("Mobile1",typeof(string)),
    //            new DataColumn("Mobile2",typeof(string)),
    //            new DataColumn("E-mail_Id",typeof(string)),
    //            new DataColumn("Basic_Price",typeof(string)),
    //            new DataColumn("CESS On Vehicle",typeof(string)),
    //            new DataColumn("Central GST",typeof(string)),
    //            new DataColumn("Discount for Corp/Institutional Customer",typeof(string)),
    //            new DataColumn("Discount",typeof(string)),
    //            new DataColumn("Exchange / Loyalty Bonus Discount",typeof(string)),
    //            new DataColumn("Integrated GST",typeof(string)),
    //            new DataColumn("State GST",typeof(string)),
    //            new DataColumn("ROUND_OFF",typeof(string)),
    //            new DataColumn("Inv_Amt",typeof(string)),
    //            new DataColumn("Purchase_price",typeof(string)),
    //            new DataColumn("PAN_No",typeof(string)),
    //            new DataColumn("Enquiry_No",typeof(string)),
    //            new DataColumn("Enq_Source",typeof(string)),
    //            new DataColumn("Enq_Sub-Source",typeof(string)),
    //            new DataColumn("Buyer_Type",typeof(string)),
    //            new DataColumn("TradeIn",typeof(string)),
    //            new DataColumn("Individual_Scheme",typeof(string)),
    //            new DataColumn("Corporate",typeof(string)),
    //            new DataColumn("ORDER_NUMBER",typeof(string)),
    //            new DataColumn("ORDER_DATE",typeof(DateTime)),
    //            new DataColumn("Allotment_DATE",typeof(DateTime)),
    //            new DataColumn("Area_Code",typeof(string)),
    //            new DataColumn("Area_Type",typeof(string)),
    //            new DataColumn("MGA_Sold_Amt",typeof(string)),
    //            new DataColumn("Evaluator_Name_MSPIN",typeof(string)),
    //            new DataColumn("Old_Car_Reg_Num",typeof(string)),
    //            new DataColumn("Old_Car_Manufacturer",typeof(string)),
    //            new DataColumn("Old_Car_Model_Code",typeof(string)),
    //            new DataColumn("Old_Car_Status",typeof(string)),
    //            new DataColumn("Old_Car_Owner",typeof(string)),
    //            new DataColumn("Old_Car_Relation",typeof(string)),
    //            new DataColumn("Exch_Canc_Date",typeof(DateTime)),
    //            new DataColumn("Exch_Canc_Reason",typeof(string)),
    //            new DataColumn("Reference_Type",typeof(string)),
    //            new DataColumn("Referred_By",typeof(string)),
    //            new DataColumn("Refference_No.",typeof(string)),
    //            new DataColumn("Ref_Vehicle_Regn_No.",typeof(string)),
    //            new DataColumn("Ref_Mobile_No.",typeof(string)),
    //            new DataColumn("MI_Name",typeof(string)),
    //            new DataColumn("MI_Flag",typeof(string)),
    //            new DataColumn("MI_Date",typeof(DateTime)),
    //            new DataColumn("State_Desc",typeof(string)),
    //            new DataColumn("District",typeof(string)),
    //            new DataColumn("Tehsil_Desc",typeof(string)),
    //            new DataColumn("Village_Desc",typeof(string)),
    //            new DataColumn("HSN",typeof(string)),
    //            new DataColumn("CUST GST NUMBER",typeof(string)),
    //            new DataColumn("CESS %",typeof(string)),
    //            new DataColumn("CGS %",typeof(string)),
    //            new DataColumn("SGS %",typeof(string)),
    //            new DataColumn("IGS %",typeof(string)),
    //            new DataColumn("Vin",typeof(string)),
    //            new DataColumn("Place of Supply",typeof(string)),
    //            new DataColumn("Taxable Value",typeof(string)),
    //            new DataColumn("Ship Address1",typeof(string)),
    //            new DataColumn("Ship Address2",typeof(string)),
    //            new DataColumn("Ship Address3",typeof(string)),
    //            new DataColumn("Ship City",typeof(string)),
    //            new DataColumn("Ship Pin",typeof(string)),
    //            new DataColumn("Ship State",typeof(string)),
    //            new DataColumn("Ship Full Name",typeof(string)),
    //            new DataColumn("Ship Pan",typeof(string)),
    //            new DataColumn("Ship Gst Num",typeof(string)),
    //            new DataColumn("Ship_UIN",typeof(string)),
    //            new DataColumn("Maruti Driving School(MDS)",typeof(string)),
    //            new DataColumn("Relationship",typeof(string)),
    //            new DataColumn("Relationship Name",typeof(string)),
    //            new DataColumn("TCS Amount",typeof(string)),
    //            new DataColumn("Enquiry Strength",typeof(string)),
    //            new DataColumn("Trade Discount",typeof(string)),
               
    //        });
    //                //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        //Set the database table name
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_Saleimport";

    //                        //[OPTIONAL]: Map the Excel columns with that of the database table
    //                        //sqlBulkCopy.ColumnMappings.Add("ID", "ID");
    //                        //sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Outlet1", "Outlet1");
    //                        sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Sale_TYPE", "Sale_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("Status", "Inv_Status");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv_No", "Inv_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv_dt", "Inv_dt");
    //                        sqlBulkCopy.ColumnMappings.Add("CANCEL_No", "CANCEL_No");
    //                        sqlBulkCopy.ColumnMappings.Add("CANCEL_DATE", "CANCEL_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Del_DT", "Del_DT");
    //                        sqlBulkCopy.ColumnMappings.Add("Prom_Delv._Date", "Prom_Delv_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Model", "Model");
    //                        sqlBulkCopy.ColumnMappings.Add("Fuel_Type", "Fuel_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("Variant_cd", "Variant_cd");
    //                        sqlBulkCopy.ColumnMappings.Add("Variant_DESC", "Variant_DESC");
    //                        sqlBulkCopy.ColumnMappings.Add("Clr_cd", "Clr_cd");
    //                        sqlBulkCopy.ColumnMappings.Add("Clr_DESC", "Clr_DESC");
    //                        sqlBulkCopy.ColumnMappings.Add("Chassis", "Chassis");
    //                        sqlBulkCopy.ColumnMappings.Add("Engine", "Engine");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL_INV_No", "MUL_INV_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Mul_Inv_Dt", "Mul_Inv_Dt");
    //                        sqlBulkCopy.ColumnMappings.Add("Customer_id", "Customer_id");
    //                        sqlBulkCopy.ColumnMappings.Add("Salutation", "Salutation");
    //                        sqlBulkCopy.ColumnMappings.Add("Customer_Name", "Customer_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("ADD1", "ADD1");
    //                        sqlBulkCopy.ColumnMappings.Add("ADD2", "ADD2");
    //                        sqlBulkCopy.ColumnMappings.Add("ADD3", "ADD3");
    //                        sqlBulkCopy.ColumnMappings.Add("City", "City");
    //                        sqlBulkCopy.ColumnMappings.Add("Pincode", "Pincode");
    //                        sqlBulkCopy.ColumnMappings.Add("Pin_DESC", "Pin_DESC");
    //                        sqlBulkCopy.ColumnMappings.Add("Team_Lead", "Team_Lead");
    //                        sqlBulkCopy.ColumnMappings.Add("DSE", "DSE");
    //                        sqlBulkCopy.ColumnMappings.Add("DSA", "DSA");
    //                        sqlBulkCopy.ColumnMappings.Add("Hypo", "Hypo");
    //                        sqlBulkCopy.ColumnMappings.Add("Hyp_Address", "Hyp_Address");
    //                        sqlBulkCopy.ColumnMappings.Add("Hyp_Amount", "Hyp_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Reg_No", "Reg_No");
    //                        sqlBulkCopy.ColumnMappings.Add("EW_Type", "EW_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("STD_code", "STD_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Res_Phone", "Res_Phone");
    //                        sqlBulkCopy.ColumnMappings.Add("STD_Code_comp", "STD_Code_comp");
    //                        sqlBulkCopy.ColumnMappings.Add("OFF_Phone", "OFF_Phone");
    //                        sqlBulkCopy.ColumnMappings.Add("Mobile1", "Mobile1");
    //                        sqlBulkCopy.ColumnMappings.Add("Mobile2", "Mobile2");
    //                        sqlBulkCopy.ColumnMappings.Add("E-mail_Id", "E_mail_Id");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic_Price", "Basic_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("CESS On Vehicle", "CESS_On_Vehicle");
    //                        sqlBulkCopy.ColumnMappings.Add("Central GST", "Central_GST");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount for Corp/Institutional Customer", "Discount_Corp");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Consu");
    //                        sqlBulkCopy.ColumnMappings.Add("Exchange / Loyalty Bonus Discount", "Exchange_Bonus_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("Integrated GST", "Integrated_GST");
    //                        sqlBulkCopy.ColumnMappings.Add("State GST", "State_GST");
    //                        sqlBulkCopy.ColumnMappings.Add("ROUND_OFF", "ROUND_OFF");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv_Amt", "Inv_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Purchase_price", "Purchase_price");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN_No", "PAN_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Enquiry_No", "Enquiry_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Enq_Source", "Enq_Source");
    //                        sqlBulkCopy.ColumnMappings.Add("Enq_Sub-Source", "Enq_Sub_Source");
    //                        sqlBulkCopy.ColumnMappings.Add("Buyer_Type", "Buyer_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("TradeIn", "TradeIn");
    //                        sqlBulkCopy.ColumnMappings.Add("Individual_Scheme", "Individual_Scheme");
    //                        sqlBulkCopy.ColumnMappings.Add("Corporate", "Corporate");
    //                        sqlBulkCopy.ColumnMappings.Add("ORDER_NUMBER", "ORDER_NUMBER");
    //                        sqlBulkCopy.ColumnMappings.Add("ORDER_DATE", "ORDER_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Allotment_DATE", "Allotment_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Area_Code", "Area_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Area_Type", "Area_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("MGA_Sold_Amt", "MGA_Sold_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Evaluator_Name_MSPIN", "Evaluator_Name_MSPIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Reg_Num", "Old_Car_Reg_Num");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Manufacturer", "Old_Car_Manufacturer");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Model_Code", "Old_Car_Model_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Status", "Old_Car_Status");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Owner", "Old_Car_Owner");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Relation", "Old_Car_Relation");
    //                        sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Date", "Exch_Canc_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Reason", "Exch_Canc_Reason");
    //                        sqlBulkCopy.ColumnMappings.Add("Reference_Type", "Reference_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("Referred_By", "Referred_By");
    //                        sqlBulkCopy.ColumnMappings.Add("Refference_No.", "Refference_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Ref_Vehicle_Regn_No.", "Ref_Vehicle_Regn_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Ref_Mobile_No.", "Ref_Mobile_No");
    //                        sqlBulkCopy.ColumnMappings.Add("MI_Name", "MI_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("MI_Flag", "MI_Flag");
    //                        sqlBulkCopy.ColumnMappings.Add("MI_Date", "MI_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("State_Desc", "State_Desc");
    //                        sqlBulkCopy.ColumnMappings.Add("District", "District");
    //                        sqlBulkCopy.ColumnMappings.Add("Tehsil_Desc", "Tehsil_Desc");
    //                        sqlBulkCopy.ColumnMappings.Add("Village_Desc", "Village_Desc");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("CUST GST NUMBER", "CUST_GST_NUMBER");
    //                        sqlBulkCopy.ColumnMappings.Add("CESS %", "CESS");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS %", "CGS");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS %", "SGS");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS %", "IGS");
    //                        sqlBulkCopy.ColumnMappings.Add("Vin", "Vin");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "Place_of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Address1", "Ship_Address1");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Address2", "Ship_Address2");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Address3", "Ship_Address3");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship City", "Ship_City");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Pin", "Ship_Pin");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship State", "Ship_State");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Full Name", "Ship_Full_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Pan", "Ship_Pan");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Gst Num", "Ship_Gst_Num");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship_UIN", "Ship_UIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Maruti Driving School(MDS)", "Maruti_Driving_School");
    //                        sqlBulkCopy.ColumnMappings.Add("Relationship", "Relationship");
    //                        sqlBulkCopy.ColumnMappings.Add("Relationship Name", "Relationship_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Enquiry Strength", "Enquiry_Strength");
    //                        sqlBulkCopy.ColumnMappings.Add("Trade Discount", "Trade_Discount");

    //                        con.Open();

    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            else if (DrpFile.SelectedItem.Text == "DMS Purchase Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[49] { new DataColumn(" Variant code", typeof(string)),
    //                new DataColumn(" Variant Description", typeof(string)),
    //                new DataColumn(" Chassis number",typeof(string)),
    //                new DataColumn(" Engine number", typeof(string)),
    //                new DataColumn("Key number",typeof(string)),
    //                new DataColumn("Color code", typeof(string)),
    //                new DataColumn("Color Description",typeof(string)),
    //                new DataColumn(" Purchase Price", typeof(string)),
    //                new DataColumn("SPOT Discount",typeof(string)),
    //                new DataColumn("Discount", typeof(string)),
    //                new DataColumn("Tax On Vehicle", typeof(string)),
    //                new DataColumn("Tax On Accessories",typeof(string )),
    //                new DataColumn("Vehicle In Transit/Received", typeof(string)),
    //                new DataColumn("MUL Invoice number",typeof(string)),
    //                new DataColumn("MUL Invoice Date", typeof(DateTime)),
    //                new DataColumn("GRN Received Date",typeof(DateTime)),
    //                new DataColumn("GRN Date", typeof(DateTime)),
    //                new DataColumn("GRN number",typeof(string)),
    //                new DataColumn("Finance Control number", typeof(string)),
    //                new DataColumn("Dealer Name", typeof(string)),
    //                new DataColumn(" Location Description",typeof(string )),
    //                new DataColumn(" MUL defined Area code", typeof(string)),
    //                new DataColumn("Outlet code",typeof(string)),
    //                new DataColumn("City code", typeof(string)),
    //                new DataColumn("Alloted number", typeof(string)),
    //                new DataColumn("Delivery Note number",typeof(string)),
    //                new DataColumn("Available Location code", typeof(string)),
    //                new DataColumn("Invoice number",typeof(string)),
    //                new DataColumn("Truck Number", typeof(string)),
    //                new DataColumn("Mode of Transport", typeof(string)),
    //                new DataColumn("Financier Name",typeof(string )),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("Taxable Value",typeof(string)),
    //                new DataColumn("CGST Amount", typeof(string)),
    //                new DataColumn("SGST Amount", typeof(string)),
    //                new DataColumn("IGST Amount", typeof(string)),
    //                new DataColumn("Cess Amount",typeof(string )),
    //                new DataColumn("GST No. of Plant", typeof(string)),
    //                new DataColumn("State",typeof(string)),
    //                new DataColumn("CESS Rate", typeof(string)),
    //                new DataColumn("VIN", typeof(string)),
    //                new DataColumn("Net Basic",typeof(string)),
    //                new DataColumn("Transport Amount", typeof(string)),
    //                new DataColumn("Service Charges",typeof(string)),
    //                new DataColumn("Subtotal(Services)", typeof(string)),
    //                new DataColumn("CGST Service", typeof(string)),
    //                new DataColumn("SGST Service",typeof(string )),
    //                new DataColumn("IGST Service", typeof(string)),
    //                new DataColumn("Cess Service", typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_Purchaseimport";
    //                        sqlBulkCopy.ColumnMappings.Add(" Variant code", "Variant_code");
    //                        sqlBulkCopy.ColumnMappings.Add(" Variant Description", "Variant_Description");
    //                        sqlBulkCopy.ColumnMappings.Add(" Chassis number", "Chassis_number");
    //                        sqlBulkCopy.ColumnMappings.Add(" Engine number", "Engine_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Key number", "Key_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Color code", "Color_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Color Description", "Color_Description");
    //                        sqlBulkCopy.ColumnMappings.Add(" Purchase Price", "Purchase_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("SPOT Discount", "SPOT_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax On Vehicle", "Tax_On_Vehicle");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax On Accessories", "Tax_On_Accessories");
    //                        sqlBulkCopy.ColumnMappings.Add("Vehicle In Transit/Received", "Vehicle_In_Transit_Received");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL Invoice number", "MUL_Invoice_number");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL Invoice Date", "MUL_Invoice_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN Received Date", "GRN_Received_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRN_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN number", "GRN_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Finance Control number", "Finance_Control_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Dealer Name", "Dealer_Name");
    //                        sqlBulkCopy.ColumnMappings.Add(" Location Description", "Location_Description");
    //                        sqlBulkCopy.ColumnMappings.Add(" MUL defined Area code", "MUL_defined_Area_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Outlet code", "Outlet_code");
    //                        sqlBulkCopy.ColumnMappings.Add("City code", "City_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Alloted number", "Alloted_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Delivery Note number", "Delivery_Note_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Available Location code", "Available_Location_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice number", "Invoice_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Truck Number", "Truck_Number");
    //                        sqlBulkCopy.ColumnMappings.Add("Mode of Transport", "Mode_of_Transport");
    //                        sqlBulkCopy.ColumnMappings.Add("Financier Name", "Financier_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Amount", "CGST_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Amount", "SGST_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Amount", "IGST_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Cess Amount", "Cess_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("GST No. of Plant", "GST_No_of_Plant");
    //                        sqlBulkCopy.ColumnMappings.Add("State", "State_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("CESS Rate", "CESS_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Net Basic", "Net_Basic");
    //                        sqlBulkCopy.ColumnMappings.Add("Transport Amount", "Transport_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Service Charges", "Service_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add("Subtotal(Services)", "Subtotal_Services");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Service", "CGST_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Service", "SGST_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Service", "IGST_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("Cess Service", "Cess_Service");
    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "DMS Counter Sale")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("Location", typeof(string)),
    //                new DataColumn("Srl",typeof(string)),
    //                new DataColumn("Bill Number/", typeof(string)),
    //                new DataColumn("BillDate",typeof(DateTime)),
    //                new DataColumn("Payment Mode", typeof(string)),
    //                new DataColumn("Recipt No",typeof(string)),
    //                new DataColumn("MBill Date", typeof(DateTime)),
    //                new DataColumn("MBill Num",typeof(string)),
    //                new DataColumn("Order Type", typeof(string)),
    //                new DataColumn("Party Code", typeof(string)),
    //                new DataColumn("Name",typeof(string )),
    //                new DataColumn("Segment", typeof(string)),
    //                new DataColumn("Place Of Supply",typeof(string)),
    //                new DataColumn("GST", typeof(string)),
    //                new DataColumn("VIN",typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("SAC",typeof(string)),
    //                new DataColumn("Bill", typeof(string)),
    //                new DataColumn("Part Amount", typeof(string)),
    //                new DataColumn("Discount",typeof(string )),
    //                new DataColumn("CGS1", typeof(string)),
    //                new DataColumn("CGS2",typeof(string)),
    //                new DataColumn("SGS3", typeof(string)),
    //                new DataColumn("SGS4", typeof(string)),
    //                new DataColumn("IGS5",typeof(string)),
    //                new DataColumn("IGS6", typeof(string)),
    //                new DataColumn("Charges/",typeof(string)),
    //                //new DataColumn("Lab7", typeof(string)),
    //                //new DataColumn("Lab8", typeof(string)),
    //                //new DataColumn("CGS9", typeof(string)),
    //                //new DataColumn("CGS10",typeof(string)),
    //                //new DataColumn("SGS11", typeof(string)),
    //                //new DataColumn("SGS12", typeof(string)),
    //                //new DataColumn("IGS13",typeof(string)),
    //                //new DataColumn("IGS14", typeof(string)),
    //                //new DataColumn("Charges/",typeof(string )),
    //                new DataColumn("Round Off", typeof(string)),
    //                new DataColumn("Net Bill",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_counterSale";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
    //                        sqlBulkCopy.ColumnMappings.Add("Bill Number/", "BillNumber");
    //                        sqlBulkCopy.ColumnMappings.Add("BillDate", "Bill_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Payment Mode", "Payment_Mode");
    //                        sqlBulkCopy.ColumnMappings.Add("Recipt No", "Recipt_No");
    //                        sqlBulkCopy.ColumnMappings.Add("MBill Date", "MBill_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("MBill Num", "MBill_Num");
    //                        sqlBulkCopy.ColumnMappings.Add("Order Type", "Order_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Name", "Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Segment", "Segment");
    //                        sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("GST", "GST");
    //                        sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
    //                        sqlBulkCopy.ColumnMappings.Add("Bill", "Bill");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Amount", "Part_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS1", "CGS%");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS2", "CGSAmt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS3", "SGS%");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS4", "SGSAmt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS5", "IGS%");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS6", "IGSAmt");
    //                        sqlBulkCopy.ColumnMappings.Add("Charges/", "Charges_Taxes_Amt");
    //                        //sqlBulkCopy.ColumnMappings.Add("Lab7", "ISL_Share");
    //                        //sqlBulkCopy.ColumnMappings.Add("Lab8", "Dealer_Share");
    //                        //sqlBulkCopy.ColumnMappings.Add("CGS9", "Valid_From");
    //                        //sqlBulkCopy.ColumnMappings.Add("CGS10", "Valid_UPTO");
    //                        //sqlBulkCopy.ColumnMappings.Add("SGS11", "Offer_Description");
    //                        //sqlBulkCopy.ColumnMappings.Add("SGS12", "Offer_Header");
    //                        //sqlBulkCopy.ColumnMappings.Add("IGS13", "Offer_Type");
    //                        //sqlBulkCopy.ColumnMappings.Add("IGS14", "Valid_From");
    //                        //sqlBulkCopy.ColumnMappings.Add("Charges/", "Valid_UPTO");
    //                        sqlBulkCopy.ColumnMappings.Add("Round Off", "Round_Off_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Net Bill", "Net_Bill_Amount");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //25052024

    //            else if (DrpFile.SelectedItem.Text == "PMPL_IssueStock_Transfer")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[32] { new DataColumn("Trans_Location", typeof(string)),
    //                new DataColumn("SrNo", typeof(string)),
    //                new DataColumn("Document_No_Invoice_No",typeof(string)),
    //                new DataColumn("Trans_Date", typeof(DateTime)),
    //                new DataColumn("Location_Name_Pick_Ticket_No",typeof(string)),
    //                new DataColumn("GST_Number", typeof(string)),
    //                new DataColumn("Place_Of_Supply",typeof(string)),
    //                new DataColumn("Party_Segment", typeof(string)),
    //                new DataColumn("Payment_Mode", typeof(string)),
    //                new DataColumn("Part_Category",typeof(string )),
    //                new DataColumn("Segment", typeof(string)),
    //                new DataColumn("Place Of Supply",typeof(string)),
    //                new DataColumn("Srl", typeof(string)),
    //                new DataColumn("Part_No",typeof(string)),
    //                new DataColumn("trans_Description", typeof(string)),
    //                new DataColumn("Batch",typeof(string)),
    //                new DataColumn("HSN_Code", typeof(string)),
    //                new DataColumn("SAC", typeof(string)),
    //                new DataColumn("CGS",typeof(string )),
    //                new DataColumn("CGS_Amt", typeof(string)),
    //                new DataColumn("SGS",typeof(string)),
    //                new DataColumn("SGS_Amt", typeof(string)),
    //                new DataColumn("IGS", typeof(string)),
    //                new DataColumn("IGS_Amt",typeof(string)),
    //                new DataColumn("Total_Stock_tax", typeof(string)),
    //                new DataColumn("Transfer_Price",typeof(string)),
    //                new DataColumn("Requested_Quantity", typeof(string)),
    //                new DataColumn("Issued_Quantity",typeof(string)),
    //                new DataColumn("Part_Amount",typeof(string)),
    //                new DataColumn("Part_Discount", typeof(string)),
    //                new DataColumn("trans_Value",typeof(string)),
    //                new DataColumn("Scan_Quantity",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_IssueStock_Transfer";
    //                        sqlBulkCopy.ColumnMappings.Add("Trans_Location", "Trans_Location");
    //                        sqlBulkCopy.ColumnMappings.Add("SrNo", "SrNo");
    //                        sqlBulkCopy.ColumnMappings.Add("Document_No_Invoice_No", "Document_No_Invoice_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Trans_Date", "Trans_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Location_Name_Pick_Ticket_No", "Location_Name_Pick_Ticket_No");
    //                        sqlBulkCopy.ColumnMappings.Add("GST_Number", "GST_Number");
    //                        sqlBulkCopy.ColumnMappings.Add("Place_Of_Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("Party_Segment", "Party_Segment");
    //                        sqlBulkCopy.ColumnMappings.Add("Payment_Mode", "Payment_Mode");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_No", "Part_No");
    //                        sqlBulkCopy.ColumnMappings.Add("trans_Description", "trans_Description");
    //                        sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN_Code", "HSN_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS", "CGS");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS_Amt", "CGS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS", "SGS");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS_Amt", "SGS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS", "IGS");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS_Amt", "IGS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Total_Stock_tax", "Total_Stock_tax");
    //                        sqlBulkCopy.ColumnMappings.Add("Transfer_Price", "Transfer_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("Requested_Quantity", "Requested_Quantity");
    //                        sqlBulkCopy.ColumnMappings.Add("Issued_Quantity", "Issued_Quantity");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_Amount", "Part_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_Discount", "Part_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("trans_Value", "trans_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("Scan_Quantity", "Scan_Quantity");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //

    //            else if (DrpFile.SelectedItem.Text == "PMPL_IssueCounter_Salnvoice")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[30] { new DataColumn("Trans_Location", typeof(string)),
    //                new DataColumn("SrNo", typeof(string)),
    //                new DataColumn("Document_No_Invoice_No",typeof(string)),
    //                new DataColumn("trans_Date", typeof(DateTime)),
    //                new DataColumn("Party_Name_Cust_Ref_No",typeof(string)),
    //                new DataColumn("GST_Number", typeof(string)),
    //                new DataColumn("Place_Of_Supply",typeof(string)),
    //                new DataColumn("Party_Segment", typeof(string)),
    //                new DataColumn("Payment_Mode", typeof(string)),
    //                new DataColumn("Part_Category",typeof(string )),
    //                new DataColumn("Srl", typeof(string)),
    //                new DataColumn("Part_No",typeof(string)),
    //                new DataColumn("trans_Description", typeof(string)),
    //                new DataColumn("Batch",typeof(string)),
    //                new DataColumn("HSN_Code", typeof(string)),
    //                new DataColumn("SAC", typeof(string)),
    //                new DataColumn("CGS",typeof(string )),
    //                new DataColumn("CGS_Amt", typeof(string)),
    //                new DataColumn("SGS",typeof(string)),
    //                new DataColumn("SGS_Amt", typeof(string)),
    //                new DataColumn("IGS", typeof(string)),
    //                new DataColumn("IGS_Amt",typeof(string)),
    //                new DataColumn("Total_tax", typeof(string)),
    //                new DataColumn("Selling_Price",typeof(string)),
    //                new DataColumn("Requested_Quantity", typeof(string)),
    //                new DataColumn("Issued_Quantity",typeof(string)),
    //                new DataColumn("Part_Amount",typeof(string)),
    //                new DataColumn("Part_Discount", typeof(string)),
    //                new DataColumn("trans_Value",typeof(string)),
    //                new DataColumn("Scan_Quantity",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_IssueCounter_Salnvoice";
    //                        sqlBulkCopy.ColumnMappings.Add("trans_Location", "trans_Location");
    //                        sqlBulkCopy.ColumnMappings.Add("SrNo", "SrNo");
    //                        sqlBulkCopy.ColumnMappings.Add("Document_No_Invoice_No", "Document_No_Invoice_No");
    //                        sqlBulkCopy.ColumnMappings.Add("trans_Date", "trans_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Party_Name_Cust_Ref_No", "Party_Name_Cust_Ref_No");
    //                        sqlBulkCopy.ColumnMappings.Add("GST_Number", "GST_Number");
    //                        sqlBulkCopy.ColumnMappings.Add("Place_Of_Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("Party_Segment", "Party_Segment");
    //                        sqlBulkCopy.ColumnMappings.Add("Payment_Mode", "Payment_Mode");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_No", "Part_No");
    //                        sqlBulkCopy.ColumnMappings.Add("teans_Description", "teans_Description");
    //                        sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN_Code", "HSN_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS", "CGS");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS_Amt", "CGS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS", "SGS");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS_Amt", "SGS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS", "IGS");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS_Amt", "IGS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Total_tax", "Total_tax");
    //                        sqlBulkCopy.ColumnMappings.Add("Selling_Price", "Selling_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("Requested_Quantity", "Requested_Quantity");
    //                        sqlBulkCopy.ColumnMappings.Add("Issued_Quantity", "Issued_Quantity");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_Amount", "Part_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Part_Discount", "Part_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("trans_Value", "trans_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("Scan_Quantity", "Scan_Quantity");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //25052024

    //            else if (DrpFile.SelectedItem.Text == "DMS Workshop Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn(" Location", typeof(string)),
    //                new DataColumn("Srl no", typeof(string)),
    //                new DataColumn(" Bill No",typeof(string)),
    //                new DataColumn(" MCP No", typeof(string)),
    //                new DataColumn(" Bill Date",typeof(DateTime)),
    //                new DataColumn(" Job Card No", typeof(string)),
    //                new DataColumn(" Service Type",typeof(string)),
    //                new DataColumn(" Registration No", typeof(string)),
    //                new DataColumn(" Customer ID", typeof(string)),
    //                new DataColumn(" Party Name", typeof(string)),
    //                new DataColumn(" GST Num",typeof(string )),
    //                new DataColumn(" Place Of Supply", typeof(string)),
    //                new DataColumn(" Parts basic Amount",typeof(string)),
    //                new DataColumn("Parts Discount", typeof(string)),
    //                new DataColumn(" Parts charges",typeof(string)),
    //                new DataColumn(" Labour Basic Amt", typeof(string)),
    //                new DataColumn(" Labour Discount",typeof(string)),
    //                new DataColumn(" Labour charges", typeof(string)),
    //                new DataColumn(" Round off Amt", typeof(string)),
    //                new DataColumn(" Bill Amt",typeof(string )),
    //                new DataColumn(" Salvage", typeof(string)),
    //                new DataColumn(" Deductible",typeof(string)),
    //                new DataColumn(" Dealer Name", typeof(string)),
    //                new DataColumn(" Dealer City", typeof(string)),
    //                new DataColumn(" group_By",typeof(string )),
    //                new DataColumn(" Ins Claim Number", typeof(string)),
    //                new DataColumn(" Ins Claim Date",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_Workshopimport";
    //                        sqlBulkCopy.ColumnMappings.Add(" Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Srl no", "Srl");
    //                        sqlBulkCopy.ColumnMappings.Add(" Bill No", "Bill_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" MCP No", "MCP_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Bill Date", "Bill_Date");
    //                        sqlBulkCopy.ColumnMappings.Add(" Job Card No", "Job_Card_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Service Type", "Service_Type");
    //                        sqlBulkCopy.ColumnMappings.Add(" Registration No", "Registration_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Customer ID", "Customer_ID");
    //                        sqlBulkCopy.ColumnMappings.Add(" Party Name", "Party_Name");
    //                        sqlBulkCopy.ColumnMappings.Add(" GST Num", "GSTIN_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add(" Parts basic Amount", "Part_Basic");
    //                        sqlBulkCopy.ColumnMappings.Add("Parts Discount", "Part_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Parts charges", "Part_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add(" Labour Basic Amt", "Labour_Basic");
    //                        sqlBulkCopy.ColumnMappings.Add(" Labour Discount", "Labour_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Labour charges", "Labour_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add(" Round off Amt", "Round_off_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Bill Amt", "Bill_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Salvage", "Salvage");
    //                        sqlBulkCopy.ColumnMappings.Add(" Deductible", "Deducant");
    //                        sqlBulkCopy.ColumnMappings.Add(" Dealer Name", "DealerName");
    //                        sqlBulkCopy.ColumnMappings.Add(" Dealer City", "DealerCity");
    //                        sqlBulkCopy.ColumnMappings.Add(" group_By", "GroupBy");
    //                        sqlBulkCopy.ColumnMappings.Add(" Ins Claim Number", "InsClaimNo");
    //                        sqlBulkCopy.ColumnMappings.Add(" Ins Claim Date", "InsClaimDate");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //TATA D upload

                

    //            //hs
    //            else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Sales")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[38] { new DataColumn("PARENT_GROUP", typeof(string)),

    //                new DataColumn("DEALER_MAP_CD",typeof(string)),
    //                new DataColumn("LOC_CD",typeof(string)),
    //                new DataColumn("COMP_FA",typeof(string)),
    //                new DataColumn("MUL_DEALER_CD",typeof(string)),
    //                new DataColumn("OUTLET_CD",typeof(string)),
    //                new DataColumn("TRANS_TYPE",typeof(string)),
    //                new DataColumn("AX_FLAG",typeof(string)),
    //                new DataColumn("Invoice_Date",typeof(DateTime)),
    //                new DataColumn("Invoice_No",typeof(string)),
    //                new DataColumn("Order_No", typeof(string)),
    //                new DataColumn("Order_Dt", typeof(string)),
    //                new DataColumn("Quantity", typeof(string)),
    //                new DataColumn("Narration", typeof(string)),
    //                new DataColumn("Invoice Status",typeof(string)),
    //                new DataColumn("Chassis_No", typeof(string)),
    //                new DataColumn("LOB", typeof(string)),
    //                new DataColumn("VC_No", typeof(string)),
    //                new DataColumn("GSTIN", typeof(string)),
    //                new DataColumn("Place of Supply", typeof(string)),
    //                new DataColumn("Account_Name", typeof(string)),
    //                new DataColumn("SALES_Ledger_name", typeof(string)),
    //                new DataColumn("Salesperson_Name", typeof(string)),
    //                new DataColumn("Account_Code", typeof(string)),
    //                new DataColumn("PAN", typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("Output CGST", typeof(string)),
    //                new DataColumn("Output SGST", typeof(string)),
    //                new DataColumn("Output IGST", typeof(string)),
    //                new DataColumn("Output GST Cess", typeof(string)),
    //                new DataColumn("CGST Assessible Amount", typeof(string)),
    //                new DataColumn("SGST Assessible Amount", typeof(string)),
    //                new DataColumn("IGST Assessible Amount", typeof(string)),
    //                new DataColumn("Concession", typeof(string)),
    //                new DataColumn("CGST Classification", typeof(string)),
    //                new DataColumn("SGST Classification", typeof(string)),
    //                new DataColumn("IGST Classification", typeof(string)),
    //                new DataColumn("GST Cess Classification", typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
    //                        sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
    //                        sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("Order_Dt", "TRANS_REF_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
    //                        sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Status", "TRANS_SEGMENT");
    //                        sqlBulkCopy.ColumnMappings.Add("Chassis_No", "VIN");
    //                        sqlBulkCopy.ColumnMappings.Add("LOB", "MODEL_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("VC_No", "VARIANT_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PLACE_OF_SUPPLY");
    //                        sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
    //                        sqlBulkCopy.ColumnMappings.Add("SALES_Ledger_name", "EXECUTIVE");
    //                        sqlBulkCopy.ColumnMappings.Add("Salesperson_Name", "TEAM_HEAD");
    //                        sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN", "GE10");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
    //                        sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
    //                        sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
    //                        sqlBulkCopy.ColumnMappings.Add("Output GST Cess", "GE4");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amount", "GE6");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amount", "GE7");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amount", "GE8");
    //                        sqlBulkCopy.ColumnMappings.Add("Concession", "GE5");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
    //                        sqlBulkCopy.ColumnMappings.Add("GST Cess Classification", "GE14");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            //sales

    //            //CI
    //            else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_OTC_Details")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[26] { new DataColumn("PARENT_GROUP", typeof(string)),

    //                new DataColumn("DEALER_MAP_CD",typeof(string)),
    //                new DataColumn("LOC_CD",typeof(string)),
    //                new DataColumn("COMP_FA",typeof(string)),
    //                new DataColumn("MUL_DEALER_CD",typeof(string)),
    //                new DataColumn("OUTLET_CD",typeof(string)),
    //                new DataColumn("TRANS_TYPE",typeof(string)),
    //                new DataColumn("AX_FLAG",typeof(string)),
    //                new DataColumn("Invoice_Date",typeof(DateTime)),
    //                new DataColumn("Invoice_No",typeof(string)),
    //                new DataColumn("Order_No", typeof(string)),
    //                new DataColumn("Quantity", typeof(string)),
    //                new DataColumn("Invoice_Status",typeof(string)),
    //                new DataColumn("GSTIN", typeof(string)),
    //                new DataColumn("Place of Supply", typeof(string)),
    //                new DataColumn("Account_Name", typeof(string)),
    //                new DataColumn("Account_Code", typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("Output CGST", typeof(string)),
    //                new DataColumn("Output SGST", typeof(string)),
    //                new DataColumn("Output IGST", typeof(string)),
    //                new DataColumn("Net_Amount", typeof(string)),
    //                new DataColumn("Discount", typeof(string)),
    //                new DataColumn("CGST Classification", typeof(string)),
    //                new DataColumn("SGST Classification", typeof(string)),
    //                new DataColumn("IGST Classification", typeof(string)),


    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
    //                        sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
    //                        sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
    //                        sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PLACE_OF_SUPPLY");
    //                        sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
    //                        sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
    //                        sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
    //                        sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
    //                        sqlBulkCopy.ColumnMappings.Add("Net_Amount", "BASIC_PRICE");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "GE5");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");


    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            //CI

    //            //WI
    //            else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_JOB_Card_Details")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[30] { new DataColumn("PARENT_GROUP", typeof(string)),

    //                new DataColumn("DEALER_MAP_CD",typeof(string)),
    //                new DataColumn("LOC_CD",typeof(string)),
    //                new DataColumn("COMP_FA",typeof(string)),
    //                new DataColumn("MUL_DEALER_CD",typeof(string)),
    //                new DataColumn("OUTLET_CD",typeof(string)),
    //                new DataColumn("TRANS_TYPE",typeof(string)),
    //                new DataColumn("AX_FLAG",typeof(string)),
    //                new DataColumn("Invoice_Date",typeof(DateTime)),
    //                new DataColumn("Invoice_No",typeof(string)),
    //                new DataColumn("Job Card_No", typeof(string)),
    //                new DataColumn("Quantity", typeof(string)),
    //                new DataColumn("Invoice_Status",typeof(string)),
    //                new DataColumn("GSTIN", typeof(string)),
    //                new DataColumn("Place of Supply", typeof(string)),
    //                new DataColumn("Account_Name", typeof(string)),
    //                new DataColumn("Account_Code", typeof(string)),
    //                new DataColumn("HSN Code", typeof(string)),
    //                new DataColumn("Mode_Of_Payment", typeof(string)),
    //                new DataColumn("Output CGST", typeof(string)),
    //                new DataColumn("Output SGST", typeof(string)),
    //                new DataColumn("Output IGST", typeof(string)),
    //                new DataColumn("Net_Amount", typeof(string)),
    //                new DataColumn("Discount", typeof(string)),
    //                new DataColumn("CGST Classification", typeof(string)),
    //                new DataColumn("SGST Classification", typeof(string)),
    //                new DataColumn("IGST Classification", typeof(string)),
    //                new DataColumn("CGST Assessible Amt", typeof(string)),
    //                new DataColumn("SGST Assessible Amt", typeof(string)),
    //                new DataColumn("IGST Assessible Amt", typeof(string)),


    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
    //                        sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
    //                        sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("Job Card_No", "TRANS_REF_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
    //                        sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PLACE_OF_SUPPLY");
    //                        sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
    //                        sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Mode_Of_Payment", "PAYMENT_MODE");
    //                        sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
    //                        sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
    //                        sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
    //                        sqlBulkCopy.ColumnMappings.Add("Net_Amount", "BASIC_PRICE");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "GE5");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amt", "GE6");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amt", "GE7");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amt", "GE8");


    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //WI

    //            //PP
    //            else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Part_Purchase")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[14] { new DataColumn("PARENT_GROUP", typeof(string)),

    //                //new DataColumn("DEALER_MAP_CD",typeof(string)),
    //                //new DataColumn("LOC_CD",typeof(string)),
    //                //new DataColumn("COMP_FA",typeof(string)),
    //                //new DataColumn("MUL_DEALER_CD",typeof(string)),
    //                //new DataColumn("OUTLET_CD",typeof(string)),
    //                //new DataColumn("TRANS_TYPE",typeof(string)),
    //                //new DataColumn("AX_FLAG",typeof(string)),

    //                new DataColumn("Invoice_Date",typeof(DateTime)),
    //                new DataColumn("Invoice",typeof(string)),
    //                new DataColumn("Order #",typeof(string)),
    //                new DataColumn("Purchase_Order_Date",typeof(string)),
    //                new DataColumn("Qty", typeof(string)),
    //                new DataColumn("Vendor Name", typeof(string)),

    //                new DataColumn("Division Name", typeof(string)),
    //                new DataColumn("Net Amount", typeof(string)),
    //                new DataColumn("Input CGST", typeof(string)),
    //                new DataColumn("Input SGST", typeof(string)),
    //                new DataColumn("Input IGST", typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("GST Invoice", typeof(string)),


    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
    //                        //sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
    //                        //sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
    //                        //sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
    //                        //sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
    //                        //sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
    //                        //sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
    //                        //sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
    //                        //sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");

    //                        sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice", "TRANS_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("Order #", "TRANS_REF_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("Purchase_Order_Date", "TRANS_REF_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Qty", "TRANS_QTY");
    //                        sqlBulkCopy.ColumnMappings.Add("Division Name", "TRANS_SEGMENT");
    //                        sqlBulkCopy.ColumnMappings.Add("Net Amount", "BASIC_PRICE");
    //                        // Discount not coming in case of PP
    //                        sqlBulkCopy.ColumnMappings.Add("Net Amount", "TAXABLE_VALUE");
    //                        //coming from Header
    //                        sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");

    //                        sqlBulkCopy.ColumnMappings.Add("Vendor Name", "CUST_NAME");
    //                        sqlBulkCopy.ColumnMappings.Add("Input CGST", "GE1");
    //                        sqlBulkCopy.ColumnMappings.Add("Input SGST", "GE2");
    //                        sqlBulkCopy.ColumnMappings.Add("Input IGST", "GE3");
    //                        sqlBulkCopy.ColumnMappings.Add("GST Invoice #", "GE13");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
                           

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);

    //                        db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 'LLP',OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'PP',AX_FLAG = 0 where AX_FLAG is null");
    //                        db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set MUL_DEALER_CD = 'PMIDSR',LOC_CD = 'IND' where AX_FLAG is null and trans_type = 'PP' and (TRANS_SEGMENT like '%Indore%' or TRANS_SEGMENT like 'PREM MOTORS INDIA LLP' or  TRANS_SEGMENT like 'ANUPAM MOTORS-100B190')");
    //                        db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set MUL_DEALER_CD = 'PMBPSR',LOC_CD = 'BHP' where AX_FLAG is null and trans_type = 'PP' and TRANS_SEGMENT like '100B930-Sv&Pa-Bhopal-PreMll'");


    //                        db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set PAYMENT_FOR = 'SGR',replace(BASIC_PRICE,'Rs.','') where AX_FLAG is null");
    //                        db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set GE6 = (GE1+GE2+GE3)/TAXABLE_VALUE*100 where AX_FLAG is null");
    //                        db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set CUST_ID = substring(GST_NO,1,2) + loc_cd where AX_FLAG is null");
                            

    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            //PP

    //            //customer
    //            else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Customer")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[16] { new DataColumn("PARENT_GROUP", typeof(string)),

    //                new DataColumn("DEALER_MAP_CD",typeof(string)),
    //                new DataColumn("LOC_CD",typeof(string)),
    //                new DataColumn("COMP_FA",typeof(string)),
    //                new DataColumn("MUL_DEALER_CD",typeof(string)),
    //                new DataColumn("OUTLET_CD",typeof(string)),
    //                new DataColumn("AX_FLAG",typeof(string)),
    //                new DataColumn("Customer_Code",typeof(string)),
    //                new DataColumn("Customer_Name",typeof(string)),
    //                new DataColumn("Addr_L_1", typeof(string)),
    //                new DataColumn("Addr_L_2", typeof(string)),
    //                new DataColumn("Pin_Code", typeof(string)),
    //                new DataColumn("City", typeof(string)),
    //                new DataColumn("Phone",typeof(string)),
    //                new DataColumn("Email", typeof(string)),
    //                new DataColumn("State", typeof(string)),
                   

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans_customer";
    //                        sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
    //                        sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
    //                        sqlBulkCopy.ColumnMappings.Add("Customer_Code", "CUST_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("Customer_Name", "CUST_NAME");
    //                        sqlBulkCopy.ColumnMappings.Add("Addr_L_1", "RES_ADDRESS1");
    //                        sqlBulkCopy.ColumnMappings.Add("Addr_L_2", "RES_ADDRESS2");
    //                        sqlBulkCopy.ColumnMappings.Add("Pin_Code", "RES_PIN_CD");
    //                        sqlBulkCopy.ColumnMappings.Add("City", "RES_CITY");
    //                        sqlBulkCopy.ColumnMappings.Add("Phone", "MOBILE2");
    //                        sqlBulkCopy.ColumnMappings.Add("Email", "EMAIL_ID");
    //                        sqlBulkCopy.ColumnMappings.Add("State", "STATE");
                            

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            //customer

    //            //TATA D upload

    //            // HSN Register

    //            else if (DrpFile.SelectedItem.Text == "DMS HSN Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn("Location", typeof(string)),
    //                new DataColumn("INVOICE NUM",typeof(string)),
    //                new DataColumn("INVOICE DATE", typeof(DateTime)),
    //                new DataColumn("Place of Supply",typeof(string)),
    //                new DataColumn("Name of Customer", typeof(string)),
    //                new DataColumn("Goods/Service",typeof(string)),
    //                new DataColumn("Reverse Charges", typeof(string)),
    //                new DataColumn("Invoice Type", typeof(string)),
    //                new DataColumn("GST NUM", typeof(string)),
    //                new DataColumn("Part Labor Code",typeof(string )),
    //                new DataColumn("HSN/SAC CODE", typeof(string)),
    //                new DataColumn("PAN",typeof(string)),
    //                new DataColumn("UQC", typeof(string)),
    //                new DataColumn("Quantity",typeof(string)),
    //                new DataColumn("Total Invoice Value", typeof(string)),
    //                new DataColumn("TAXABLE VALUE",typeof(string)),
    //                new DataColumn("IGST RATE", typeof(string)),
    //                new DataColumn("IGST AMT", typeof(string)),
    //                new DataColumn("CGST RATE",typeof(string )),
    //                new DataColumn("CGST AMT", typeof(string)),
    //                new DataColumn("SGST RATE",typeof(string)),
    //                new DataColumn("SGST AMT", typeof(string)),
    //                new DataColumn("Kerala Flood Cess Rate", typeof(string)),
    //                new DataColumn("Kerala Flood Cess Amount",typeof(string )),
    //                new DataColumn("TCS Rate", typeof(string)),
    //                new DataColumn("TCS Amount",typeof(string)),
    //                new DataColumn("Gross Amount",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_HSNimport";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("INVOICE NUM", "INVOICE_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("INVOICE DATE", "INVOICE_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PlaceofSupply");
    //                        sqlBulkCopy.ColumnMappings.Add("Name of Customer", "NameofCustomer");
    //                        sqlBulkCopy.ColumnMappings.Add("Goods/Service", "Goods_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("Reverse Charges", "Reverse_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Type", "Invoice_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("GST NUM", "GST_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Labor Code", "Part_Labor_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN/SAC CODE", "HSN_SAC_CODE");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN", "PAN");
    //                        sqlBulkCopy.ColumnMappings.Add("UQC", "UQC");
    //                        sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
    //                        sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("TAXABLE VALUE", "TAXABLE_VALUE");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST RATE", "IGST_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST AMT", "IGST_AMT");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST RATE", "CGST_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST AMT", "CGST_AMT");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST RATE", "SGST_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST AMT", "SGST_AMT");
    //                        sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Rate", "Kerala_Flood_Cess_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Amount", "Kerala_Flood_Cess_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Rate", "TCS_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Gross Amount", "Gross_Amount");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            //DDPM
    //            else if (DrpFile.SelectedItem.Text == "DDPM_DMS Purchase Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[49] { new DataColumn(" Variant code", typeof(string)),
    //                new DataColumn(" Variant Description", typeof(string)),
    //                new DataColumn(" Chassis number",typeof(string)),
    //                new DataColumn(" Engine number", typeof(string)),
    //                new DataColumn("Key number",typeof(string)),
    //                new DataColumn("Color code", typeof(string)),
    //                new DataColumn("Color Description",typeof(string)),
    //                new DataColumn(" Purchase Price", typeof(string)),
    //                new DataColumn("SPOT Discount",typeof(string)),
    //                new DataColumn("Discount", typeof(string)),
    //                new DataColumn("Tax On Vehicle", typeof(string)),
    //                new DataColumn("Tax On Accessories",typeof(string )),
    //                new DataColumn("Vehicle In Transit/Received", typeof(string)),
    //                new DataColumn("MUL Invoice number",typeof(string)),
    //                new DataColumn("MUL Invoice Date", typeof(DateTime)),
    //                new DataColumn("GRN Received Date",typeof(DateTime)),
    //                new DataColumn("GRN Date", typeof(DateTime)),
    //                new DataColumn("GRN number",typeof(string)),
    //                new DataColumn("Finance Control number", typeof(string)),
    //                new DataColumn("Dealer Name", typeof(string)),
    //                new DataColumn(" Location Description",typeof(string )),
    //                new DataColumn(" MUL defined Area code", typeof(string)),
    //                new DataColumn("Outlet code",typeof(string)),
    //                new DataColumn("City code", typeof(string)),
    //                new DataColumn("Alloted number", typeof(string)),
    //                new DataColumn("Delivery Note number",typeof(string)),
    //                new DataColumn("Available Location code", typeof(string)),
    //                new DataColumn("Invoice number",typeof(string)),
    //                new DataColumn("Truck Number", typeof(string)),
    //                new DataColumn("Mode of Transport", typeof(string)),
    //                new DataColumn("Financier Name",typeof(string )),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("Taxable Value",typeof(string)),
    //                new DataColumn("CGST Amount", typeof(string)),
    //                new DataColumn("SGST Amount", typeof(string)),
    //                new DataColumn("IGST Amount", typeof(string)),
    //                new DataColumn("Cess Amount",typeof(string )),
    //                new DataColumn("GST No. of Plant", typeof(string)),
    //                new DataColumn("State",typeof(string)),
    //                new DataColumn("CESS Rate", typeof(string)),
    //                new DataColumn("VIN", typeof(string)),
    //                new DataColumn("Net Basic",typeof(string)),
    //                new DataColumn("Transport Amount", typeof(string)),
    //                new DataColumn("Service Charges",typeof(string)),
    //                new DataColumn("Subtotal(Services)", typeof(string)),
    //                new DataColumn("CGST Service", typeof(string)),
    //                new DataColumn("SGST Service",typeof(string )),
    //                new DataColumn("IGST Service", typeof(string)),
    //                new DataColumn("Cess Service", typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_Purchaseimport";
    //                        sqlBulkCopy.ColumnMappings.Add(" Variant code", "Variant_code");
    //                        sqlBulkCopy.ColumnMappings.Add(" Variant Description", "Variant_Description");
    //                        sqlBulkCopy.ColumnMappings.Add(" Chassis number", "Chassis_number");
    //                        sqlBulkCopy.ColumnMappings.Add(" Engine number", "Engine_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Key number", "Key_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Color code", "Color_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Color Description", "Color_Description");
    //                        sqlBulkCopy.ColumnMappings.Add(" Purchase Price", "Purchase_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("SPOT Discount", "SPOT_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax On Vehicle", "Tax_On_Vehicle");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax On Accessories", "Tax_On_Accessories");
    //                        sqlBulkCopy.ColumnMappings.Add("Vehicle In Transit/Received", "Vehicle_In_Transit_Received");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL Invoice number", "MUL_Invoice_number");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL Invoice Date", "MUL_Invoice_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN Received Date", "GRN_Received_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRN_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN number", "GRN_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Finance Control number", "Finance_Control_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Dealer Name", "Dealer_Name");
    //                        sqlBulkCopy.ColumnMappings.Add(" Location Description", "Location_Description");
    //                        sqlBulkCopy.ColumnMappings.Add(" MUL defined Area code", "MUL_defined_Area_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Outlet code", "Outlet_code");
    //                        sqlBulkCopy.ColumnMappings.Add("City code", "City_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Alloted number", "Alloted_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Delivery Note number", "Delivery_Note_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Available Location code", "Available_Location_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice number", "Invoice_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Truck Number", "Truck_Number");
    //                        sqlBulkCopy.ColumnMappings.Add("Mode of Transport", "Mode_of_Transport");
    //                        sqlBulkCopy.ColumnMappings.Add("Financier Name", "Financier_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Amount", "CGST_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Amount", "SGST_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Amount", "IGST_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Cess Amount", "Cess_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("GST No. of Plant", "GST_No_of_Plant");
    //                        sqlBulkCopy.ColumnMappings.Add("State", "State_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("CESS Rate", "CESS_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Net Basic", "Net_Basic");
    //                        sqlBulkCopy.ColumnMappings.Add("Transport Amount", "Transport_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Service Charges", "Service_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add("Subtotal(Services)", "Subtotal_Services");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Service", "CGST_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Service", "SGST_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Service", "IGST_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("Cess Service", "Cess_Service");
    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            if (DrpFile.SelectedItem.Text == "DDPM_DMS Sale Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();

    //                //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
    //                dtExcelData.Columns.AddRange(new DataColumn[116] {
    //            new DataColumn("Outlet1",typeof(string)),
    //            new DataColumn("Location_Code",typeof(string)),
    //            new DataColumn("Sale_TYPE",typeof(string)),
    //            new DataColumn("Status",typeof(string)),
    //            new DataColumn("Inv_No",typeof(string)),
    //            new DataColumn("Inv_dt",typeof(DateTime)),
    //            new DataColumn("CANCEL_No",typeof(string)),
    //            new DataColumn("CANCEL_DATE",typeof(DateTime)),
    //            new DataColumn("Del_DT",typeof(DateTime)),
    //            new DataColumn("Prom_Delv._Date",typeof(DateTime)),
    //            new DataColumn("Model",typeof(string)),
    //            new DataColumn("Fuel_Type",typeof(string)),
    //            new DataColumn("Variant_cd",typeof(string)),
    //            new DataColumn("Variant_DESC",typeof(string)),
    //            new DataColumn("Clr_cd",typeof(string)),
    //            new DataColumn("Clr_DESC",typeof(string)),
    //            new DataColumn("Chassis",typeof(string)),
    //            new DataColumn("Engine",typeof(string)),
    //            new DataColumn("MUL_INV_No",typeof(string)),
    //            new DataColumn("Mul_Inv_Dt",typeof(DateTime)),
    //            new DataColumn("Customer_id",typeof(string)),
    //            new DataColumn("Salutation",typeof(string)),
    //            new DataColumn("Customer_Name",typeof(string)),
    //            new DataColumn("ADD1",typeof(string)),
    //            new DataColumn("ADD2",typeof(string)),
    //            new DataColumn("ADD3",typeof(string)),
    //            new DataColumn("City",typeof(string)),
    //            new DataColumn("Pincode",typeof(string)),
    //            new DataColumn("Pin_DESC",typeof(string)),
    //            new DataColumn("Team_Lead",typeof(string)),
    //            new DataColumn("DSE",typeof(string)),
    //            new DataColumn("DSA",typeof(string)),
    //            new DataColumn("Hypo",typeof(string)),
    //            new DataColumn("Hyp_Address",typeof(string)),
    //            new DataColumn("Hyp_Amount",typeof(string)),
    //            new DataColumn("Reg_No",typeof(string)),
    //            new DataColumn("EW_Type",typeof(string)),
    //            new DataColumn("STD_code",typeof(string)),
    //            new DataColumn("Res_Phone",typeof(string)),
    //            new DataColumn("STD_Code_comp",typeof(string)),
    //            new DataColumn("OFF_Phone",typeof(string)),
    //            new DataColumn("Mobile1",typeof(string)),
    //            new DataColumn("Mobile2",typeof(string)),
    //            new DataColumn("E-mail_Id",typeof(string)),
    //            new DataColumn("Basic_Price",typeof(string)),
    //            new DataColumn("CESS On Vehicle",typeof(string)),
    //            new DataColumn("Central GST",typeof(string)),
    //            new DataColumn("Discount for Corp/Institutional Customer",typeof(string)),
    //            new DataColumn("Discount",typeof(string)),
    //            new DataColumn("Exchange / Loyalty Bonus Discount",typeof(string)),
    //            new DataColumn("Integrated GST",typeof(string)),
    //            new DataColumn("State GST",typeof(string)),
    //            new DataColumn("ROUND_OFF",typeof(string)),
    //            new DataColumn("Inv_Amt",typeof(string)),
    //            new DataColumn("Purchase_price",typeof(string)),
    //            new DataColumn("PAN_No",typeof(string)),
    //            new DataColumn("Enquiry_No",typeof(string)),
    //            new DataColumn("Enq_Source",typeof(string)),
    //            new DataColumn("Enq_Sub-Source",typeof(string)),
    //            new DataColumn("Buyer_Type",typeof(string)),
    //            new DataColumn("TradeIn",typeof(string)),
    //            new DataColumn("Individual_Scheme",typeof(string)),
    //            new DataColumn("Corporate",typeof(string)),
    //            new DataColumn("ORDER_NUMBER",typeof(string)),
    //            new DataColumn("ORDER_DATE",typeof(DateTime)),
    //            new DataColumn("Allotment_DATE",typeof(DateTime)),
    //            new DataColumn("Area_Code",typeof(string)),
    //            new DataColumn("Area_Type",typeof(string)),
    //            new DataColumn("MGA_Sold_Amt",typeof(string)),
    //            new DataColumn("Evaluator_Name_MSPIN",typeof(string)),
    //            new DataColumn("Old_Car_Reg_Num",typeof(string)),
    //            new DataColumn("Old_Car_Manufacturer",typeof(string)),
    //            new DataColumn("Old_Car_Model_Code",typeof(string)),
    //            new DataColumn("Old_Car_Status",typeof(string)),
    //            new DataColumn("Old_Car_Owner",typeof(string)),
    //            new DataColumn("Old_Car_Relation",typeof(string)),
    //            new DataColumn("Exch_Canc_Date",typeof(DateTime)),
    //            new DataColumn("Exch_Canc_Reason",typeof(string)),
    //            new DataColumn("Reference_Type",typeof(string)),
    //            new DataColumn("Referred_By",typeof(string)),
    //            new DataColumn("Refference_No.",typeof(string)),
    //            new DataColumn("Ref_Vehicle_Regn_No.",typeof(string)),
    //            new DataColumn("Ref_Mobile_No.",typeof(string)),
    //            new DataColumn("MI_Name",typeof(string)),
    //            new DataColumn("MI_Flag",typeof(string)),
    //            new DataColumn("MI_Date",typeof(DateTime)),
    //            new DataColumn("State_Desc",typeof(string)),
    //            new DataColumn("District",typeof(string)),
    //            new DataColumn("Tehsil_Desc",typeof(string)),
    //            new DataColumn("Village_Desc",typeof(string)),
    //            new DataColumn("HSN",typeof(string)),
    //            new DataColumn("CUST GST NUMBER",typeof(string)),
    //            new DataColumn("CESS %",typeof(string)),
    //            new DataColumn("CGS %",typeof(string)),
    //            new DataColumn("SGS %",typeof(string)),
    //            new DataColumn("IGS %",typeof(string)),
    //            new DataColumn("Vin",typeof(string)),
    //            new DataColumn("Place of Supply",typeof(string)),
    //            new DataColumn("Taxable Value",typeof(string)),
    //            new DataColumn("Ship Address1",typeof(string)),
    //            new DataColumn("Ship Address2",typeof(string)),
    //            new DataColumn("Ship Address3",typeof(string)),
    //            new DataColumn("Ship City",typeof(string)),
    //            new DataColumn("Ship Pin",typeof(string)),
    //            new DataColumn("Ship State",typeof(string)),
    //            new DataColumn("Ship Full Name",typeof(string)),
    //            new DataColumn("Ship Pan",typeof(string)),
    //            new DataColumn("Ship Gst Num",typeof(string)),
    //            new DataColumn("Ship_UIN",typeof(string)),
    //            new DataColumn("Maruti Driving School(MDS)",typeof(string)),
    //            new DataColumn("Relationship",typeof(string)),
    //            new DataColumn("Relationship Name",typeof(string)),
    //            new DataColumn("TCS Amount",typeof(string)),
    //            new DataColumn("Enquiry Strength",typeof(string)),
    //            new DataColumn("Trade Discount",typeof(string)),
    //            new DataColumn("CCP Sale",typeof(string)),

    //        });
    //                //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        //Set the database table name
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_Saleimport";

    //                        //[OPTIONAL]: Map the Excel columns with that of the database table
    //                        //sqlBulkCopy.ColumnMappings.Add("ID", "ID");
    //                        //sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Outlet1", "Outlet1");
    //                        sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Sale_TYPE", "Sale_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("Status", "Inv_Status");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv_No", "Inv_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv_dt", "Inv_dt");
    //                        sqlBulkCopy.ColumnMappings.Add("CANCEL_No", "CANCEL_No");
    //                        sqlBulkCopy.ColumnMappings.Add("CANCEL_DATE", "CANCEL_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Del_DT", "Del_DT");
    //                        sqlBulkCopy.ColumnMappings.Add("Prom_Delv._Date", "Prom_Delv_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Model", "Model");
    //                        sqlBulkCopy.ColumnMappings.Add("Fuel_Type", "Fuel_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("Variant_cd", "Variant_cd");
    //                        sqlBulkCopy.ColumnMappings.Add("Variant_DESC", "Variant_DESC");
    //                        sqlBulkCopy.ColumnMappings.Add("Clr_cd", "Clr_cd");
    //                        sqlBulkCopy.ColumnMappings.Add("Clr_DESC", "Clr_DESC");
    //                        sqlBulkCopy.ColumnMappings.Add("Chassis", "Chassis");
    //                        sqlBulkCopy.ColumnMappings.Add("Engine", "Engine");
    //                        sqlBulkCopy.ColumnMappings.Add("MUL_INV_No", "MUL_INV_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Mul_Inv_Dt", "Mul_Inv_Dt");
    //                        sqlBulkCopy.ColumnMappings.Add("Customer_id", "Customer_id");
    //                        sqlBulkCopy.ColumnMappings.Add("Salutation", "Salutation");
    //                        sqlBulkCopy.ColumnMappings.Add("Customer_Name", "Customer_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("ADD1", "ADD1");
    //                        sqlBulkCopy.ColumnMappings.Add("ADD2", "ADD2");
    //                        sqlBulkCopy.ColumnMappings.Add("ADD3", "ADD3");
    //                        sqlBulkCopy.ColumnMappings.Add("City", "City");
    //                        sqlBulkCopy.ColumnMappings.Add("Pincode", "Pincode");
    //                        sqlBulkCopy.ColumnMappings.Add("Pin_DESC", "Pin_DESC");
    //                        sqlBulkCopy.ColumnMappings.Add("Team_Lead", "Team_Lead");
    //                        sqlBulkCopy.ColumnMappings.Add("DSE", "DSE");
    //                        sqlBulkCopy.ColumnMappings.Add("DSA", "DSA");
    //                        sqlBulkCopy.ColumnMappings.Add("Hypo", "Hypo");
    //                        sqlBulkCopy.ColumnMappings.Add("Hyp_Address", "Hyp_Address");
    //                        sqlBulkCopy.ColumnMappings.Add("Hyp_Amount", "Hyp_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Reg_No", "Reg_No");
    //                        sqlBulkCopy.ColumnMappings.Add("EW_Type", "EW_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("STD_code", "STD_code");
    //                        sqlBulkCopy.ColumnMappings.Add("Res_Phone", "Res_Phone");
    //                        sqlBulkCopy.ColumnMappings.Add("STD_Code_comp", "STD_Code_comp");
    //                        sqlBulkCopy.ColumnMappings.Add("OFF_Phone", "OFF_Phone");
    //                        sqlBulkCopy.ColumnMappings.Add("Mobile1", "Mobile1");
    //                        sqlBulkCopy.ColumnMappings.Add("Mobile2", "Mobile2");
    //                        sqlBulkCopy.ColumnMappings.Add("E-mail_Id", "E_mail_Id");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic_Price", "Basic_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("CESS On Vehicle", "CESS_On_Vehicle");
    //                        sqlBulkCopy.ColumnMappings.Add("Central GST", "Central_GST");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount for Corp/Institutional Customer", "Discount_Corp");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Consu");
    //                        sqlBulkCopy.ColumnMappings.Add("Exchange / Loyalty Bonus Discount", "Exchange_Bonus_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("Integrated GST", "Integrated_GST");
    //                        sqlBulkCopy.ColumnMappings.Add("State GST", "State_GST");
    //                        sqlBulkCopy.ColumnMappings.Add("ROUND_OFF", "ROUND_OFF");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv_Amt", "Inv_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Purchase_price", "Purchase_price");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN_No", "PAN_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Enquiry_No", "Enquiry_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Enq_Source", "Enq_Source");
    //                        sqlBulkCopy.ColumnMappings.Add("Enq_Sub-Source", "Enq_Sub_Source");
    //                        sqlBulkCopy.ColumnMappings.Add("Buyer_Type", "Buyer_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("TradeIn", "TradeIn");
    //                        sqlBulkCopy.ColumnMappings.Add("Individual_Scheme", "Individual_Scheme");
    //                        sqlBulkCopy.ColumnMappings.Add("Corporate", "Corporate");
    //                        sqlBulkCopy.ColumnMappings.Add("ORDER_NUMBER", "ORDER_NUMBER");
    //                        sqlBulkCopy.ColumnMappings.Add("ORDER_DATE", "ORDER_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Allotment_DATE", "Allotment_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Area_Code", "Area_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Area_Type", "Area_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("MGA_Sold_Amt", "MGA_Sold_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Evaluator_Name_MSPIN", "Evaluator_Name_MSPIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Reg_Num", "Old_Car_Reg_Num");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Manufacturer", "Old_Car_Manufacturer");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Model_Code", "Old_Car_Model_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Status", "Old_Car_Status");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Owner", "Old_Car_Owner");
    //                        sqlBulkCopy.ColumnMappings.Add("Old_Car_Relation", "Old_Car_Relation");
    //                        sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Date", "Exch_Canc_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Reason", "Exch_Canc_Reason");
    //                        sqlBulkCopy.ColumnMappings.Add("Reference_Type", "Reference_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("Referred_By", "Referred_By");
    //                        sqlBulkCopy.ColumnMappings.Add("Refference_No.", "Refference_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Ref_Vehicle_Regn_No.", "Ref_Vehicle_Regn_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Ref_Mobile_No.", "Ref_Mobile_No");
    //                        sqlBulkCopy.ColumnMappings.Add("MI_Name", "MI_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("MI_Flag", "MI_Flag");
    //                        sqlBulkCopy.ColumnMappings.Add("MI_Date", "MI_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("State_Desc", "State_Desc");
    //                        sqlBulkCopy.ColumnMappings.Add("District", "District");
    //                        sqlBulkCopy.ColumnMappings.Add("Tehsil_Desc", "Tehsil_Desc");
    //                        sqlBulkCopy.ColumnMappings.Add("Village_Desc", "Village_Desc");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("CUST GST NUMBER", "CUST_GST_NUMBER");
    //                        sqlBulkCopy.ColumnMappings.Add("CESS %", "CESS");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS %", "CGS");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS %", "SGS");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS %", "IGS");
    //                        sqlBulkCopy.ColumnMappings.Add("Vin", "Vin");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "Place_of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Address1", "Ship_Address1");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Address2", "Ship_Address2");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Address3", "Ship_Address3");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship City", "Ship_City");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Pin", "Ship_Pin");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship State", "Ship_State");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Full Name", "Ship_Full_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Pan", "Ship_Pan");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship Gst Num", "Ship_Gst_Num");
    //                        sqlBulkCopy.ColumnMappings.Add("Ship_UIN", "Ship_UIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Maruti Driving School(MDS)", "Maruti_Driving_School");
    //                        sqlBulkCopy.ColumnMappings.Add("Relationship", "Relationship");
    //                        sqlBulkCopy.ColumnMappings.Add("Relationship Name", "Relationship_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Enquiry Strength", "Enquiry_Strength");
    //                        sqlBulkCopy.ColumnMappings.Add("Trade Discount", "Trade_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add("CCP Sale", "CCP_Sale");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            else if (DrpFile.SelectedItem.Text == "DDPM_DMS Counter Sale")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("Location", typeof(string)),
    //                new DataColumn("Srl",typeof(string)),
    //                new DataColumn("Bill Number/", typeof(string)),
    //                new DataColumn("BillDate",typeof(DateTime)),
    //                new DataColumn("Payment Mode", typeof(string)),
    //                new DataColumn("Recipt No",typeof(string)),
    //                new DataColumn("MBill Date", typeof(DateTime)),
    //                new DataColumn("MBill Num",typeof(string)),
    //                new DataColumn("Order Type", typeof(string)),
    //                new DataColumn("Party Code", typeof(string)),
    //                new DataColumn("Name",typeof(string )),
    //                new DataColumn("Segment", typeof(string)),
    //                new DataColumn("Place Of Supply",typeof(string)),
    //                new DataColumn("GST", typeof(string)),
    //                new DataColumn("VIN",typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("SAC",typeof(string)),
    //                new DataColumn("Bill", typeof(string)),
    //                new DataColumn("Part Amount", typeof(string)),
    //                new DataColumn("Discount",typeof(string )),
    //                new DataColumn("CGS1", typeof(string)),
    //                new DataColumn("CGS2",typeof(string)),
    //                new DataColumn("SGS3", typeof(string)),
    //                new DataColumn("SGS4", typeof(string)),
    //                new DataColumn("IGS5",typeof(string)),
    //                new DataColumn("IGS6", typeof(string)),
    //                new DataColumn("Charges/",typeof(string)),
    //                //new DataColumn("Lab7", typeof(string)),
    //                //new DataColumn("Lab8", typeof(string)),
    //                //new DataColumn("CGS9", typeof(string)),
    //                //new DataColumn("CGS10",typeof(string)),
    //                //new DataColumn("SGS11", typeof(string)),
    //                //new DataColumn("SGS12", typeof(string)),
    //                //new DataColumn("IGS13",typeof(string)),
    //                //new DataColumn("IGS14", typeof(string)),
    //                //new DataColumn("Charges/",typeof(string )),
    //                new DataColumn("Round Off", typeof(string)),
    //                new DataColumn("Net Bill",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_counterSale";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
    //                        sqlBulkCopy.ColumnMappings.Add("Bill Number/", "BillNumber");
    //                        sqlBulkCopy.ColumnMappings.Add("BillDate", "Bill_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Payment Mode", "Payment_Mode");
    //                        sqlBulkCopy.ColumnMappings.Add("Recipt No", "Recipt_No");
    //                        sqlBulkCopy.ColumnMappings.Add("MBill Date", "MBill_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("MBill Num", "MBill_Num");
    //                        sqlBulkCopy.ColumnMappings.Add("Order Type", "Order_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Name", "Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Segment", "Segment");
    //                        sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("GST", "GST");
    //                        sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
    //                        sqlBulkCopy.ColumnMappings.Add("Bill", "Bill");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Amount", "Part_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS1", "CGS%");
    //                        sqlBulkCopy.ColumnMappings.Add("CGS2", "CGSAmt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS3", "SGS%");
    //                        sqlBulkCopy.ColumnMappings.Add("SGS4", "SGSAmt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS5", "IGS%");
    //                        sqlBulkCopy.ColumnMappings.Add("IGS6", "IGSAmt");
    //                        sqlBulkCopy.ColumnMappings.Add("Charges/", "Charges_Taxes_Amt");
    //                        //sqlBulkCopy.ColumnMappings.Add("Lab7", "ISL_Share");
    //                        //sqlBulkCopy.ColumnMappings.Add("Lab8", "Dealer_Share");
    //                        //sqlBulkCopy.ColumnMappings.Add("CGS9", "Valid_From");
    //                        //sqlBulkCopy.ColumnMappings.Add("CGS10", "Valid_UPTO");
    //                        //sqlBulkCopy.ColumnMappings.Add("SGS11", "Offer_Description");
    //                        //sqlBulkCopy.ColumnMappings.Add("SGS12", "Offer_Header");
    //                        //sqlBulkCopy.ColumnMappings.Add("IGS13", "Offer_Type");
    //                        //sqlBulkCopy.ColumnMappings.Add("IGS14", "Valid_From");
    //                        //sqlBulkCopy.ColumnMappings.Add("Charges/", "Valid_UPTO");
    //                        sqlBulkCopy.ColumnMappings.Add("Round Off", "Round_Off_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Net Bill", "Net_Bill_Amount");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "DDPM_DMS Workshop Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn("Location", typeof(string)),
    //                new DataColumn("Srl no", typeof(string)),
    //                new DataColumn(" Bill No",typeof(string)),
    //                new DataColumn(" MCP No", typeof(string)),
    //                new DataColumn(" Bill Date",typeof(DateTime)),
    //                new DataColumn(" Job Card No", typeof(string)),
    //                new DataColumn(" Service Type",typeof(string)),
    //                new DataColumn(" Registration No", typeof(string)),
    //                new DataColumn(" Customer ID", typeof(string)),
    //                new DataColumn(" Party Name", typeof(string)),
    //                new DataColumn(" GST Num",typeof(string )),
    //                new DataColumn(" Place Of Supply", typeof(string)),
    //                new DataColumn(" Parts basic Amount",typeof(string)),
    //                new DataColumn("Parts Discount", typeof(string)),
    //                new DataColumn(" Parts charges",typeof(string)),
    //                new DataColumn(" Labour Basic Amt", typeof(string)),
    //                new DataColumn(" Labour Discount",typeof(string)),
    //                new DataColumn(" Labour charges", typeof(string)),
    //                new DataColumn(" Round off Amt", typeof(string)),
    //                new DataColumn(" Bill Amt",typeof(string )),
    //                new DataColumn(" Salvage", typeof(string)),
    //                new DataColumn(" Deductible",typeof(string)),
    //                new DataColumn(" Dealer Name", typeof(string)),
    //                new DataColumn(" Dealer City", typeof(string)),
    //                new DataColumn(" group_By",typeof(string )),
    //                new DataColumn(" Ins Claim Number", typeof(string)),
    //                new DataColumn(" Ins Claim Date",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_Workshopimport";
    //                        sqlBulkCopy.ColumnMappings.Add(" Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Srl no", "Srl");
    //                        sqlBulkCopy.ColumnMappings.Add(" Bill No", "Bill_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" MCP No", "MCP_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Bill Date", "Bill_Date");
    //                        sqlBulkCopy.ColumnMappings.Add(" Job Card No", "Job_Card_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Service Type", "Service_Type");
    //                        sqlBulkCopy.ColumnMappings.Add(" Registration No", "Registration_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Customer ID", "Customer_ID");
    //                        sqlBulkCopy.ColumnMappings.Add(" Party Name", "Party_Name");
    //                        sqlBulkCopy.ColumnMappings.Add(" GST Num", "GSTIN_No");
    //                        sqlBulkCopy.ColumnMappings.Add(" Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add(" Parts basic Amount", "Part_Basic");
    //                        sqlBulkCopy.ColumnMappings.Add("Parts Discount", "Part_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Parts charges", "Part_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add(" Labour Basic Amt", "Labour_Basic");
    //                        sqlBulkCopy.ColumnMappings.Add(" Labour Discount", "Labour_Discount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Labour charges", "Labour_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add(" Round off Amt", "Round_off_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Bill Amt", "Bill_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add(" Salvage", "Salvage");
    //                        sqlBulkCopy.ColumnMappings.Add(" Deductible", "Deducant");
    //                        sqlBulkCopy.ColumnMappings.Add(" Dealer Name", "DealerName");
    //                        sqlBulkCopy.ColumnMappings.Add(" Dealer City", "DealerCity");
    //                        sqlBulkCopy.ColumnMappings.Add(" group_By", "GroupBy");
    //                        sqlBulkCopy.ColumnMappings.Add(" Ins Claim Number", "InsClaimNo");
    //                        sqlBulkCopy.ColumnMappings.Add(" Ins Claim Date", "InsClaimDate");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "DDPM_DMS HSN Register")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn("Location", typeof(string)),
    //                new DataColumn("INVOICE NUM",typeof(string)),
    //                new DataColumn("INVOICE DATE", typeof(DateTime)),
    //                new DataColumn("Place of Supply",typeof(string)),
    //                new DataColumn("Name of Customer", typeof(string)),
    //                new DataColumn("Goods/Service",typeof(string)),
    //                new DataColumn("Reverse Charges", typeof(string)),
    //                new DataColumn("Invoice Type", typeof(string)),
    //                new DataColumn("GST NUM", typeof(string)),
    //                new DataColumn("Part Labor Code",typeof(string )),
    //                new DataColumn("HSN/SAC CODE", typeof(string)),
    //                new DataColumn("PAN",typeof(string)),
    //                new DataColumn("UQC", typeof(string)),
    //                new DataColumn("Quantity",typeof(string)),
    //                new DataColumn("Total Invoice Value", typeof(string)),
    //                new DataColumn("TAXABLE VALUE",typeof(string)),
    //                new DataColumn("IGST RATE", typeof(string)),
    //                new DataColumn("IGST AMT", typeof(string)),
    //                new DataColumn("CGST RATE",typeof(string )),
    //                new DataColumn("CGST AMT", typeof(string)),
    //                new DataColumn("SGST RATE",typeof(string)),
    //                new DataColumn("SGST AMT", typeof(string)),
    //                new DataColumn("Kerala Flood Cess Rate", typeof(string)),
    //                new DataColumn("Kerala Flood Cess Amount",typeof(string )),
    //                new DataColumn("TCS Rate", typeof(string)),
    //                new DataColumn("TCS Amount",typeof(string)),
    //                new DataColumn("Gross Amount",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_HSNimport";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("INVOICE NUM", "INVOICE_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("INVOICE DATE", "INVOICE_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PlaceofSupply");
    //                        sqlBulkCopy.ColumnMappings.Add("Name of Customer", "NameofCustomer");
    //                        sqlBulkCopy.ColumnMappings.Add("Goods/Service", "Goods_Service");
    //                        sqlBulkCopy.ColumnMappings.Add("Reverse Charges", "Reverse_Charges");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Type", "Invoice_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("GST NUM", "GST_NUM");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Labor Code", "Part_Labor_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN/SAC CODE", "HSN_SAC_CODE");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN", "PAN");
    //                        sqlBulkCopy.ColumnMappings.Add("UQC", "UQC");
    //                        sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
    //                        sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
    //                        sqlBulkCopy.ColumnMappings.Add("TAXABLE VALUE", "TAXABLE_VALUE");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST RATE", "IGST_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST AMT", "IGST_AMT");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST RATE", "CGST_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST AMT", "CGST_AMT");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST RATE", "SGST_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST AMT", "SGST_AMT");
    //                        sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Rate", "Kerala_Flood_Cess_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Amount", "Kerala_Flood_Cess_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Rate", "TCS_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Gross Amount", "Gross_Amount");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //          else if (DrpFile.SelectedItem.Text == "DDPM_DMS_PART_PURCHASE")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Receipt No",typeof(string)),
    //                new DataColumn("Receipt Date", typeof(DateTime)),
    //                new DataColumn("Fin Ctrl No",typeof(string)),
    //                new DataColumn("Invoice No", typeof(string)),
    //                new DataColumn("HSN Code",typeof(string)),
    //                new DataColumn("Invoice Qty", typeof(string)),
    //                new DataColumn("Received Qty", typeof(string)),
    //                new DataColumn("Invoice Date", typeof(DateTime)),
    //                new DataColumn("Invh Source",typeof(string )),
    //                new DataColumn("Supplier Name", typeof(string)),
    //                new DataColumn("Supplier GSTIN",typeof(string)),
    //                new DataColumn("Receipt Status", typeof(string)),
    //                new DataColumn("Basic Amt Invoiced",typeof(string)),
    //                new DataColumn("Basic AmtReceived", typeof(string)),
    //                new DataColumn("VOR Amt",typeof(string)),
    //                new DataColumn("MrnAmt", typeof(string)),
    //                new DataColumn("CGST", typeof(string)),
    //                new DataColumn("CGST Amt.",typeof(string )),
    //                new DataColumn("SGST", typeof(string)),
    //                new DataColumn("SGST Amt",typeof(string)),
    //                new DataColumn("IGST", typeof(string)),
    //                new DataColumn("IGST Amt", typeof(string)),
    //                new DataColumn("TCS",typeof(string )),
    //                new DataColumn("Inv Level", typeof(string)),
    //                new DataColumn("Tax Amt",typeof(string)),
    //                new DataColumn("Invoice Amt",typeof(string)),
    //                  new DataColumn("DiffAmt",typeof(string)),
    //                new DataColumn("Locd",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PART_PURCHASE";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt Date", "Receipt_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice No", "InvoiceNo");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Qty", "Invoice_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Date", "Invoice_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Invh Source", "Invh_Source");
    //                        sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Supplier GSTIN", "Supplier_GSTIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt Status", "Receipt_Status");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic Amt Invoiced", "Basic_Amt_Invoiced");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic AmtReceived", "Basic_Amt_Received");
    //                        sqlBulkCopy.ColumnMappings.Add("VOR Amt", "VOR_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("MrnAmt", "Mrn_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Amt", "CGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Amt", "SGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Amt", "IGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv Level", "Inv_Level");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax Amt", "Tax_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Amt", "Invoice_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("DiffAmt", "Diff_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Locd", "Locd");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "DDPM_PartPurchaseDetail")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[33] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Receipt No",typeof(string)),
    //                new DataColumn("Date", typeof(DateTime)),
    //                new DataColumn("Fin Ctrl No",typeof(string)),
    //                new DataColumn("Invoice No", typeof(string)),
    //                new DataColumn("Invoice Date",typeof(DateTime)),
    //                new DataColumn("Supplier Name", typeof(string)),
    //                new DataColumn("Invoice Source", typeof(string)),
    //                new DataColumn("GRN No", typeof(string)),
    //                new DataColumn("GRN Date",typeof(DateTime)),
    //                new DataColumn("Part No", typeof(string)),
    //                new DataColumn("Part Description",typeof(string)),
    //                new DataColumn("Part", typeof(string)),
    //                new DataColumn("Batch",typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("Bin Location",typeof(string)),
    //                new DataColumn("Received Stock", typeof(string)),
    //                new DataColumn("Issued Qty", typeof(string)),
    //                new DataColumn("Received Qty",typeof(string )),
    //                new DataColumn("Purchase", typeof(string)),
    //                new DataColumn("Unit Rate",typeof(string)),
    //                new DataColumn("VOR Amount", typeof(string)),
    //                new DataColumn("Landed Cost", typeof(string)),
    //                new DataColumn("Discount",typeof(string )),
    //                new DataColumn("CGST", typeof(string)),
    //                new DataColumn("CGST_Amt",typeof(string)),
    //                new DataColumn("SGST",typeof(string)),
    //                new DataColumn("SGST_Amt",typeof(string)),
    //                new DataColumn("IGST",typeof(string)),
    //                new DataColumn("IGST_Amt",typeof(string)),
    //                new DataColumn("Tax",typeof(string)),
    //                new DataColumn("Total  Amount",typeof(string)),
    //                new DataColumn("LocationCd",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PartPurchaseDetail";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Date", "Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice No", "Invoice_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Date", "InvoiceDate");
    //                        sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Source", "InvoiceSource");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN No", "GRNNo");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRNDate");
    //                        sqlBulkCopy.ColumnMappings.Add("Part No", "Part_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Description", "Part_Description");
    //                        sqlBulkCopy.ColumnMappings.Add("Part", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("Bin Location", "Bin_Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Received Stock", "Received_Stock");
    //                        sqlBulkCopy.ColumnMappings.Add("Issued Qty", "Issued_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Purchase", "Purchase_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("Unit Rate", "Unit_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("VOR Amount", "VOR_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Landed Cost", "Landed_Cost");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST_Amt", "CGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST_Amt", "SGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST_Amt", "IGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax", "Tax");
    //                        sqlBulkCopy.ColumnMappings.Add("Total  Amount", "Total_Amount_With_Tax");
    //                        sqlBulkCopy.ColumnMappings.Add("LocationCd", "LocationCd");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "DDPM_DMS_PartIssueWorkshop")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[4] { new DataColumn("location", typeof(string)),
    //                new DataColumn("BILL TYPE",typeof(string)),
    //                new DataColumn("Part Category", typeof(string)),
    //                new DataColumn("Document Amt",typeof(string)),
                   

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PartIssueWorkshop";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("BILL TYPE", "BILL_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");
                          

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
                
    //            else if (DrpFile.SelectedItem.Text == "DDPM_IssueRegister_StockTransfer")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[12] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Document No",typeof(string)),
    //                new DataColumn("Date", typeof(DateTime)),
    //                new DataColumn("Location Name",typeof(string)),
    //                new DataColumn("Pick Ticket No", typeof(string)),
    //                new DataColumn("GST number",typeof(string)),
    //                new DataColumn("Place Of Supply", typeof(string)),
    //                new DataColumn("PAN No", typeof(string)),
    //                new DataColumn("TCS RATE", typeof(string)),
    //                new DataColumn("TCS Amt",typeof(string)),
    //                new DataColumn("Part Category", typeof(string)),
    //                new DataColumn("Document Amt",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_IssueRegister_StockTransfer";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Date", "Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Location Name", "Location_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Pick Ticket No", "Pick_Ticket_No");
    //                        sqlBulkCopy.ColumnMappings.Add("GST number", "GST_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");


    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }
    //            else if (DrpFile.SelectedItem.Text == "DDPM_DMS_PartIssueReg")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[14] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Document No",typeof(string)),
    //                new DataColumn("Date", typeof(DateTime)),
    //                new DataColumn("Party Code",typeof(string)),
    //                new DataColumn("Party Name", typeof(string)),
    //                new DataColumn("CustRefNo",typeof(string)),
    //                new DataColumn("Party Type", typeof(string)),
    //                new DataColumn("GST number", typeof(string)),
    //                new DataColumn("Place Of Supply", typeof(string)),
    //                new DataColumn("PAN No",typeof(string)),
    //                new DataColumn("TCS RATE", typeof(string)),
    //                new DataColumn("TCS Amt",typeof(string)),
    //                new DataColumn("Part Category", typeof(string)),
    //                new DataColumn("Document Amt",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PartIssueReg";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Date", "Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Name", "Party_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("CustRefNo", "CustRefNo");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Type", "Party_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("GST number", "GST_numbe");
    //                        sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Document Amt", "DocumentAmt");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //DDPM

    //            //PMPL

    //            else if (DrpFile.SelectedItem.Text == "PMPL_DMS_PART_PURCHASE")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Receipt No",typeof(string)),
    //                new DataColumn("Receipt Date", typeof(DateTime)),
    //                new DataColumn("Fin Ctrl No",typeof(string)),
    //                new DataColumn("Invoice No", typeof(string)),
    //                new DataColumn("HSN Code",typeof(string)),
    //                new DataColumn("Invoice Qty", typeof(string)),
    //                new DataColumn("Received Qty", typeof(string)),
    //                new DataColumn("Invoice Date", typeof(DateTime)),
    //                new DataColumn("Invh Source",typeof(string )),
    //                new DataColumn("Supplier Name", typeof(string)),
    //                new DataColumn("Supplier GSTIN",typeof(string)),
    //                new DataColumn("Receipt Status", typeof(string)),
    //                new DataColumn("Basic Amt Invoiced",typeof(string)),
    //                new DataColumn("Basic AmtReceived", typeof(string)),
    //                new DataColumn("VOR Amt",typeof(string)),
    //                new DataColumn("MrnAmt", typeof(string)),
    //                new DataColumn("CGST", typeof(string)),
    //                new DataColumn("CGST Amt.",typeof(string )),
    //                new DataColumn("SGST", typeof(string)),
    //                new DataColumn("SGST Amt.",typeof(string)),
    //                new DataColumn("IGST", typeof(string)),
    //                new DataColumn("IGST Amt.", typeof(string)),
    //                new DataColumn("TCS",typeof(string )),
    //                new DataColumn("Inv Level", typeof(string)),
    //                new DataColumn("Tax Amt",typeof(string)),
    //                new DataColumn("Invoice Amt",typeof(string)),
    //                  new DataColumn("DiffAmt",typeof(string)),
    //                new DataColumn("Locd",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PART_PURCHASE";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt Date", "Receipt_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice No", "InvoiceNo");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Qty", "Invoice_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Date", "Invoice_Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Invh Source", "Invh_Source");
    //                        sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Supplier GSTIN", "Supplier_GSTIN");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt Status", "Receipt_Status");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic Amt Invoiced", "Basic_Amt_Invoiced");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic AmtReceived", "Basic_Amt_Received");
    //                        sqlBulkCopy.ColumnMappings.Add("VOR Amt", "VOR_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("MrnAmt", "Mrn_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST Amt", "CGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST Amt", "SGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST Amt", "IGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
    //                        sqlBulkCopy.ColumnMappings.Add("Inv Level", "Inv_Level");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax Amt", "Tax_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Amt", "Invoice_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("DiffAmt", "Diff_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Locd", "Locd");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "PMPL_PartPurchaseDetail")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[33] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Receipt No",typeof(string)),
    //                new DataColumn("Date", typeof(DateTime)),
    //                new DataColumn("Fin Ctrl No",typeof(string)),
    //                new DataColumn("Invoice No", typeof(string)),
    //                new DataColumn("Invoice Date",typeof(DateTime)),
    //                new DataColumn("Supplier Name", typeof(string)),
    //                new DataColumn("Invoice Source", typeof(string)),
    //                new DataColumn("GRN No", typeof(string)),
    //                new DataColumn("GRN Date",typeof(DateTime)),
    //                new DataColumn("Part No", typeof(string)),
    //                new DataColumn("Part Description",typeof(string)),
    //                new DataColumn("Part", typeof(string)),
    //                new DataColumn("Batch",typeof(string)),
    //                new DataColumn("HSN", typeof(string)),
    //                new DataColumn("Bin Location",typeof(string)),
    //                new DataColumn("Received Stock", typeof(string)),
    //                new DataColumn("Issued Qty", typeof(string)),
    //                new DataColumn("Received Qty",typeof(string )),
    //                new DataColumn("Purchase", typeof(string)),
    //                new DataColumn("Unit Rate",typeof(string)),
    //                new DataColumn("VOR Amount", typeof(string)),
    //                new DataColumn("Landed Cost", typeof(string)),
    //                new DataColumn("Discount",typeof(string )),
    //                new DataColumn("CGST", typeof(string)),
    //                new DataColumn("CGST_Amt",typeof(string)),
    //                new DataColumn("SGST",typeof(string)),
    //                new DataColumn("SGST_Amt",typeof(string)),
    //                new DataColumn("IGST",typeof(string)),
    //                new DataColumn("IGST_Amt",typeof(string)),
    //                new DataColumn("Tax",typeof(string)),
    //                new DataColumn("Total  Amount",typeof(string)),
    //                new DataColumn("LocationCd",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PartPurchaseDetail";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Date", "Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice No", "Invoice_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Date", "InvoiceDate");
    //                        sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice Source", "InvoiceSource");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN No", "GRNNo");
    //                        sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRNDate");
    //                        sqlBulkCopy.ColumnMappings.Add("Part No", "Part_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Description", "Part_Description");
    //                        sqlBulkCopy.ColumnMappings.Add("Part", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
    //                        sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
    //                        sqlBulkCopy.ColumnMappings.Add("Bin Location", "Bin_Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Received Stock", "Received_Stock");
    //                        sqlBulkCopy.ColumnMappings.Add("Issued Qty", "Issued_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
    //                        sqlBulkCopy.ColumnMappings.Add("Purchase", "Purchase_Price");
    //                        sqlBulkCopy.ColumnMappings.Add("Unit Rate", "Unit_Rate");
    //                        sqlBulkCopy.ColumnMappings.Add("VOR Amount", "VOR_Amount");
    //                        sqlBulkCopy.ColumnMappings.Add("Landed Cost", "Landed_Cost");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
    //                        sqlBulkCopy.ColumnMappings.Add("CGST_Amt", "CGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
    //                        sqlBulkCopy.ColumnMappings.Add("SGST_Amt", "SGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST_Amt", "IGST_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Tax", "Tax");
    //                        sqlBulkCopy.ColumnMappings.Add("Total  Amount", "Total_Amount_With_Tax");
    //                        sqlBulkCopy.ColumnMappings.Add("LocationCd", "LocationCd");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "PMPL_DMS_PartIssueWorkshop")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[4] { new DataColumn("location", typeof(string)),
    //                new DataColumn("BILL TYPE",typeof(string)),
    //                new DataColumn("Part Category", typeof(string)),
    //                new DataColumn("Document Amt",typeof(string)),


    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PartIssueWorkshop";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("BILL TYPE", "BILL_TYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "PMPL_IssueRegister_StockTransfer")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
    //                dtExcelData.Columns.AddRange(new DataColumn[12] { new DataColumn("location", typeof(string)),
    //                new DataColumn("Document No",typeof(string)),
    //                new DataColumn("Date", typeof(DateTime)),
    //                new DataColumn("Location Name",typeof(string)),
    //                new DataColumn("Pick Ticket No", typeof(string)),
    //                new DataColumn("GST number",typeof(string)),
    //                new DataColumn("Place Of Supply", typeof(string)),
    //                new DataColumn("PAN No", typeof(string)),
    //                new DataColumn("TCS RATE", typeof(string)),
    //                new DataColumn("TCS Amt",typeof(string)),
    //                new DataColumn("Part Category", typeof(string)),
    //                new DataColumn("Document Amt",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_IssueRegister_StockTransfer";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Date", "Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Location Name", "Location_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("Pick Ticket No", "Pick_Ticket_No");
    //                        sqlBulkCopy.ColumnMappings.Add("GST number", "GST_number");
    //                        sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            else if (DrpFile.SelectedItem.Text == "PMPL_DMS_PartIssueReg")
    //            {
    //                        excel_con.Open();
    //                        string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                        DataTable dtExcelData = new DataTable();
    //                        dtExcelData.Columns.AddRange(new DataColumn[14] { new DataColumn("location", typeof(string)),
    //                        new DataColumn("Document No",typeof(string)),
    //                        new DataColumn("Date", typeof(DateTime)),
    //                        new DataColumn("Party Code",typeof(string)),
    //                        new DataColumn("Party Name", typeof(string)),
    //                        new DataColumn("CustRefNo",typeof(string)),
    //                        new DataColumn("Party Type", typeof(string)),
    //                        new DataColumn("GST number", typeof(string)),
    //                        new DataColumn("Place Of Supply", typeof(string)),
    //                        new DataColumn("PAN No",typeof(string)),
    //                        new DataColumn("TCS RATE", typeof(string)),
    //                        new DataColumn("TCS Amt",typeof(string)),
    //                        new DataColumn("Part Category", typeof(string)),
    //                        new DataColumn("Document Amt",typeof(string)),

    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PartIssueReg";
    //                        sqlBulkCopy.ColumnMappings.Add("Location", "Location");
    //                        sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
    //                        sqlBulkCopy.ColumnMappings.Add("Date", "Date");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Name", "Party_Name");
    //                        sqlBulkCopy.ColumnMappings.Add("CustRefNo", "CustRefNo");
    //                        sqlBulkCopy.ColumnMappings.Add("Party Type", "Party_Type");
    //                        sqlBulkCopy.ColumnMappings.Add("GST number", "GST_numbe");
    //                        sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
    //                        sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
    //                        sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
    //                        sqlBulkCopy.ColumnMappings.Add("Document Amt", "DocumentAmt");

    //                        con.Open();
    //                        sqlBulkCopy.WriteToServer(dtExcelData);
    //                        con.Close();
    //                        lblmsg.Text = "Record uploaded Sucessfully!";
    //                    }
    //                }
    //            }

    //            //PMPL

    //            //56

    //            else if (DrpFile.SelectedItem.Text == "PMPL_DMS_WholeSale")
    //            {
    //                excel_con.Open();
    //                string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
    //                DataTable dtExcelData = new DataTable();
                    
    //                dtExcelData.Columns.AddRange(new DataColumn[32] { new DataColumn("DELR", typeof(string)),
    //                //new DataColumn("DELR",typeof(string)),
    //                new DataColumn("CITY", typeof(string)),
    //                new DataColumn("INVOICETYPE",typeof(string)),
    //                new DataColumn("Fin No", typeof(string)),
    //                new DataColumn("Invoice GP No", typeof(string)),
    //                new DataColumn("GR No", typeof(string)),
    //                new DataColumn("ACCOUNTCODE",typeof(string)),
    //                new DataColumn("MODELCODE", typeof(string)),
    //                new DataColumn("COLOR",typeof(string)),
    //                new DataColumn("CHASSISPREFIX", typeof(string)),
    //                new DataColumn("CHASSISNO", typeof(string)),
    //                new DataColumn("ENGINENO", typeof(string)),
    //                new DataColumn("INVOICEDATE", typeof(DateTime)),
    //                new DataColumn("INV_DATE_FOR_ROAD_PERMIT", typeof(DateTime)),
    //                new DataColumn("Basic Value", typeof(string)),
    //                new DataColumn("Discount",typeof(string)),
    //                new DataColumn("DRF", typeof(string)),
    //                new DataColumn("Assessable Value", typeof(string)),
    //                new DataColumn("IGST", typeof(string)),
    //                new DataColumn("Cess", typeof(string)),
    //                new DataColumn("TCS", typeof(string)),
    //                new DataColumn("InvoiceAmt", typeof(string)),
    //                new DataColumn("ORDERCATEGORY", typeof(string)),
    //                new DataColumn("PLANT", typeof(string)),
    //                new DataColumn("TIN", typeof(string)),
    //                new DataColumn("SENTBY", typeof(string)),
    //                new DataColumn("TRIPNO_CONSIGNMENTNO", typeof(string)),
    //                new DataColumn("TRANSPORTREGNUMBER", typeof(string)),
    //                new DataColumn("INDENT_ALLOTNO", typeof(string)),
    //                new DataColumn("TRANSNAME", typeof(string)),
    //                new DataColumn("EMAILID", typeof(string)),
    //                new DataColumn("FINANCIER", typeof(string)),


    //            });
    //                using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
    //                {
    //                    oda.Fill(dtExcelData);
    //                }
    //                excel_con.Close();

    //                string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
    //                using (SqlConnection con = new SqlConnection(consString))
    //                {
    //                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
    //                    {
    //                        sqlBulkCopy.DestinationTableName = "dbo.PMPL_Dispatch";

    //                        //sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
    //                        sqlBulkCopy.ColumnMappings.Add("DELR", "DELR");
    //                        sqlBulkCopy.ColumnMappings.Add("CITY", "CITY");
    //                        sqlBulkCopy.ColumnMappings.Add("INVOICETYPE", "INVOICETYPE");
    //                        sqlBulkCopy.ColumnMappings.Add("Fin No", "FIN_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("Invoice GP No", "INVOICE_GP_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("GR No", "GR_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("ACCOUNTCODE", "ACCOUNTCODE");
    //                        sqlBulkCopy.ColumnMappings.Add("MODELCODE", "MODELCODE");
    //                        sqlBulkCopy.ColumnMappings.Add("COLOR", "COLOR");
    //                        sqlBulkCopy.ColumnMappings.Add("CHASSISPREFIX", "CHASSISPREFIX");
    //                        sqlBulkCopy.ColumnMappings.Add("CHASSISNO", "CHASSIS_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("ENGINENO", "ENGINE_NO");
    //                        sqlBulkCopy.ColumnMappings.Add("INVOICEDATE", "INVOICE_DATE");
    //                        sqlBulkCopy.ColumnMappings.Add("INV_DATE_FOR_ROAD_PERMIT", "INV_DATE_FOR_ROAD_PERMIT");
    //                        sqlBulkCopy.ColumnMappings.Add("Basic Value", "BASIC_VALUE");
    //                        sqlBulkCopy.ColumnMappings.Add("Discount", "DISCOUNT");
    //                        sqlBulkCopy.ColumnMappings.Add("DRF", "DRF");
    //                        sqlBulkCopy.ColumnMappings.Add("Assessable Value", "ASSESSABLE_VALUE");
    //                        sqlBulkCopy.ColumnMappings.Add("IGST", "IGST_28_PER");
    //                        sqlBulkCopy.ColumnMappings.Add("Cess", "CESS");
    //                        sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
    //                        sqlBulkCopy.ColumnMappings.Add("InvoiceAmt", "INVOICE_AMT_RS");
    //                        sqlBulkCopy.ColumnMappings.Add("ORDERCATEGORY", "ORDERCATEGORY");
    //                        sqlBulkCopy.ColumnMappings.Add("PLANT", "PLANT");
    //                        sqlBulkCopy.ColumnMappings.Add("TIN", "TIN");
    //                        sqlBulkCopy.ColumnMappings.Add("SENTBY", "SENTBY");
    //                        sqlBulkCopy.ColumnMappings.Add("TRIPNO_CONSIGNMENTNO", "TRIPNO_CONSIGNMENTNO");
    //                        sqlBulkCopy.ColumnMappings.Add("TRANSPORTREGNUMBER", "TRANSPORTREGNUMBER");
    //                        sqlBulkCopy.ColumnMappings.Add("INDENT_ALLOTNO", "INDENT_ALLOTNO");
    //                        sqlBulkCopy.ColumnMappings.Add("TRANSNAME", "TRANSNAME");
    //                        sqlBulkCopy.ColumnMappings.Add("EMAILID", "EMAILID");
    //                        sqlBulkCopy.ColumnMappings.Add("FINANCIER", "FINANCIER");

                            
    //                        //ex
    //                        try
    //                        {
    //                            con.Open();
    //                            sqlBulkCopy.WriteToServer(dtExcelData);
    //                            db.ExecuteData_222("update PMPL_Dispatch set VIN = concat(CHASSISPREFIX,CHASSIS_NO) where VIN is null");
    //                            con.Close();
    //                            lblmsg.Text = "Record uploaded Sucessfully!";
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            // Log or show the error
    //                            Console.WriteLine(ex.Message);
    //                        }
    //                        //ex


    //                    }
    //                }
    //            }

    //            //56

    //        }
    //    }
    //    else
    //        Functions.MsgBox("Please Select File to Import !");
    //}

    protected void btnRemoveDup_Click(object sender, EventArgs e)
    {
        //Booking
        string str = "";
        str = "WITH cte AS(SELECT Location_Code, CustomerId,ROW_NUMBER() OVER(PARTITION BY Location_Code, CustomerId ORDER BY Location_Code) row_num FROM CHK_Booking_Master) DELETE FROM cte WHERE row_num > 1";
        db.ExecuteData(str);

        //Purchase
        str = "WITH cte AS(SELECT Location_Code, ChassisNumber,VIN,ROW_NUMBER() OVER(PARTITION BY Location_Code, ChassisNumber, VIN ORDER BY Location_Code) row_num FROM CHK_Vechile_Purchase) DELETE FROM cte WHERE row_num > 1";
        db.ExecuteData(str);

        //Customer Receipts
        str = "WITH cte AS(SELECT CustomerId, RECEIPT_NO,ROW_NUMBER() OVER(PARTITION BY CustomerId, RECEIPT_NO ORDER BY RECEIPT_NO) row_num FROM CHK_Customer_Receipts) DELETE FROM cte WHERE row_num > 1";
        db.ExecuteData(str);
    }

   
   
  
}