using ADODB;
using RMG;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;        
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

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
                DrpMonthName.Items.Add(new ListItem(monthName, month.ToString().PadLeft(2, '0')));
            }
            for (int month = 1; month <= 12; month++)
            {
                DrpMonthCode.Items.Add(new ListItem(month.ToString().PadLeft(2, '0'), month.ToString().PadLeft(2, '0')));
            }
        }
    }


    public void FillLocation()
    {
        DrpLocation.DataSource = db.GetDataTest("select * from Location where DMS_Code != '' order by LocationName");
        DrpLocation.DataTextField = "LocationName";
        DrpLocation.DataValueField = "DMS_Code";
        DrpLocation.DataBind();
        DrpLocation.Items.Insert(0, "Select Location");
    }

    public void FillGSTIN()
    {
        DrpGSTIN.Items.Insert(0, "Select GSTIN to upload");
        DrpGSTIN.Items.Insert(1, "08AABCP2035Q1Z6");
        DrpGSTIN.Items.Insert(2, "09AABCP2035Q2Z3");
        DrpGSTIN.Items.Insert(3, "07AABCP2035Q1Z8");
        DrpGSTIN.Items.Insert(4, "23AABCP2035Q1ZE");
        DrpGSTIN.Items.Insert(5, "06AABCP2035Q1ZA");
        DrpGSTIN.Items.Insert(6, "06AABCP2035Q2Z9");
        DrpGSTIN.Items.Insert(7, "23AASFP5938L1ZJ");
    }

    public void FillFileFormat()
    {
        DrpFile.Items.Insert(0, "Select File to upload");
        DrpFile.Items.Insert(1,"Purchase Master");
        DrpFile.Items.Insert(2, "Booking Master");
        DrpFile.Items.Insert(3, "Customer Receipts");
        DrpFile.Items.Insert(4, "Consumer_Offer");
        DrpFile.Items.Insert(5, "Exchange_Offer");
        DrpFile.Items.Insert(6, "Corportate_Offer");
        DrpFile.Items.Insert(7, "Price List Normal");
        DrpFile.Items.Insert(8, "Price List CSD");
        DrpFile.Items.Insert(9, "ISL_RMK List");
        DrpFile.Items.Insert(10, "DMS Sale Register");
        DrpFile.Items.Insert(11, "DMS Purchase Register");
        DrpFile.Items.Insert(12, "DMS Counter Sale");
        DrpFile.Items.Insert(13, "DMS Workshop Register");
        DrpFile.Items.Insert(14, "DMS HSN Register");
        DrpFile.Items.Insert(15, "IRN Details");
        DrpFile.Items.Insert(16, "Auto Debit");
        DrpFile.Items.Insert(17, "TATA LLP Receipts");
        DrpFile.Items.Insert(18, "TATA LLP Customer");
        DrpFile.Items.Insert(19, "TATA D365 gd_fdi_trans_Purchase");
        DrpFile.Items.Insert(20, "TATA D365 gd_fdi_trans_Sales");
        DrpFile.Items.Insert(21, "TATA D365 gd_fdi_trans_OTC_Details");
        DrpFile.Items.Insert(22, "TATA D365 gd_fdi_trans_JOB_Card_Details");
        DrpFile.Items.Insert(23, "TATA D365 gd_fdi_trans_JOB_Card_Header");
        DrpFile.Items.Insert(24, "TATA D365 gd_fdi_trans_Part_Purchase");
        DrpFile.Items.Insert(25, "TATA D365 PP GSTIN");
        DrpFile.Items.Insert(26, "FSC_Receivable");
        DrpFile.Items.Insert(27, "FSC_Payable");
        DrpFile.Items.Insert(28, "EwayBill_Inward");
        DrpFile.Items.Insert(29, "EwayBill_Outward");
        DrpFile.Items.Insert(30, "DDPM_DMS Sale Register");
        DrpFile.Items.Insert(31, "DDPM_DMS Purchase Register");
        DrpFile.Items.Insert(32, "DDPM_DMS Counter Sale");
        DrpFile.Items.Insert(33, "DDPM_DMS Workshop Register");
        DrpFile.Items.Insert(34, "DDPM_DMS HSN Register");
        DrpFile.Items.Insert(35, "DDPM_DMS_PART_PURCHASE");
        DrpFile.Items.Insert(36, "DDPM_PartPurchaseDetail");
        DrpFile.Items.Insert(37, "DDPM_DMS_PartIssueReg");
        DrpFile.Items.Insert(38, "DDPM_IssueRegister_StockTransfer");
        DrpFile.Items.Insert(39, "DDPM_DMS_PartIssueWorkshop");
        DrpFile.Items.Insert(40, "DMS_PART_PURCHASE");
        DrpFile.Items.Insert(41, "PMPL_PartPurchaseDetail");
        DrpFile.Items.Insert(42, "PMPL_DMS_PartIssueReg");
        DrpFile.Items.Insert(43, "PMPL_IssueRegister_StockTransfer");
        DrpFile.Items.Insert(44, "PMPL_DMS_PartIssueWorkshop");
        DrpFile.Items.Insert(45, "EwayBill_Other");
        DrpFile.Items.Insert(46, "BS_Claim_JObCardDtl");
        DrpFile.Items.Insert(47, "TATA D365 gd_fdi_trans_Sales_Cancel");
        DrpFile.Items.Insert(48, "TATA D365 gd_fdi_trans_OTC_Details_Cancel");
        DrpFile.Items.Insert(49, "TATA D365 gd_fdi_trans_JOB_Card_Header_Cancel");
        DrpFile.Items.Insert(50, "TATA D365 gd_fdi_trans_JOB_Card_Details_Cancel");
        DrpFile.Items.Insert(51, "PMPL_IssueStock_Transfer");
        DrpFile.Items.Insert(52, "PMPL_IssueCounter_Salnvoice");
        DrpFile.Items.Insert(53, "PSF_CampaignData");
        DrpFile.Items.Insert(54, "PSF_Manualdownload");
        DrpFile.Items.Insert(55, "PSF_Response");
        DrpFile.Items.Insert(56, "PMPL_DMS_WholeSale");
        DrpFile.Items.Insert(57, "PMPL_DMS_Stock");
        DrpFile.Items.Insert(58, "PMPL_Sales_Targets");

    }
    protected void btImport_Click(object sender, EventArgs e)
    {
        //if ((FileUpload.HasFile))
        //{

        //    if (!Convert.IsDBNull(FileUpload.PostedFile) &
        //        FileUpload.PostedFile.ContentLength > 0)
        //    {

        //        //FIRST, SAVE THE SELECTED FILE IN THE ROOT DIRECTORY.
        //        FileUpload.SaveAs(Server.MapPath(".") + "\\" + FileUpload.FileName);

        //        SqlBulkCopy oSqlBulk = null;

        //        // SET A CONNECTION WITH THE EXCEL FILE.
        //        OleDbConnection myExcelConn = new OleDbConnection
        //            ("Provider=Microsoft.ACE.OLEDB.12.0; " +
        //                "Data Source=" + Server.MapPath(".") + "\\" + FileUpload.FileName +
        //                ";Extended Properties=Excel 12.0;");
        //        try
        //        {
        //            myExcelConn.Open();

        //            // GET DATA FROM EXCEL SHEET.
        //            OleDbCommand objOleDB =
        //           new OleDbCommand("SELECT *FROM [Sheet1$]", myExcelConn);

        //            // READ THE DATA EXTRACTED FROM THE EXCEL FILE.
        //            OleDbDataReader objBulkReader = null;
        //            objBulkReader = objOleDB.ExecuteReader();

        //            // SET THE CONNECTION STRING.
        //            string sCon = "Data Source=dell-pc;Persist Security Info=False;" + "Integrated Security=SSPI;" + "Initial Catalog=my_estore;Integrated Security=True;" + "Connect Timeout=30;";

        //            //string sCon = "Data Source=198.50.235.77;Persist Security Info=False;" + "Integrated Security=SSPI;" + "Initial Catalog=my_estore;User ID=estore_admin;Password=nopass@2016#;" + "Connect Timeout=30;";


        //            using (SqlConnection con = new SqlConnection(sCon))
        //            {
        //                con.Open();

        //                // FINALLY, LOAD DATA INTO THE DATABASE TABLE.
        //                oSqlBulk = new SqlBulkCopy(con);
        //                oSqlBulk.DestinationTableName = "Product_Master"; // TABLE NAME.
        //                oSqlBulk.WriteToServer(objBulkReader);
        //            }

        //            db.ExecuteData("update Product_Master set JWRate = 0, IsActive = 1");

        //            lblConfirm.Text = "DATA IMPORTED SUCCESSFULLY.";
        //            lblConfirm.Attributes.Add("style", "color:green");

        //        }
        //        catch (Exception ex)
        //        {

        //            lblConfirm.Text = ex.Message;
        //            lblConfirm.Attributes.Add("style", "color:red");

        //        }
        //        finally
        //        {
        //            // CLEAR.
        //            oSqlBulk.Close();
        //            oSqlBulk = null;
        //            myExcelConn.Close();
        //            myExcelConn = null;
        //        }
        //    }
        //}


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
                if (DrpFile.SelectedItem.Text == "Purchase Master")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[11] {
                //new DataColumn("Location_Code", typeof(string)),
                new DataColumn(" Variant code", typeof(string)),
                new DataColumn("Chassis number", typeof(string)),
                new DataColumn(" Engine number",typeof(string)),
                new DataColumn("Key number",typeof(string)),
                new DataColumn("Color code",typeof(string)),
                new DataColumn("Color Description",typeof(string)),
                new DataColumn("MUL Invoice Date", typeof(DateTime)),
                new DataColumn("Available Location code",typeof(string)),
                new DataColumn("VIN",typeof(string)),
                new DataColumn(" Variant Description",typeof(string)),
                new DataColumn("IsActive",typeof(string)),
            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.CHK_Vechile_Purchase";

                            //[OPTIONAL]: Map the Excel columns with that of the database table
                            //sqlBulkCopy.ColumnMappings.Add("ID", "ID");
                            //sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add(" Variant code", "VariantCode");
                            sqlBulkCopy.ColumnMappings.Add("Chassis number", "ChassisNumber");
                            sqlBulkCopy.ColumnMappings.Add(" Engine number", "EngineNumber");
                            sqlBulkCopy.ColumnMappings.Add("Key number", "KeyNumber");
                            sqlBulkCopy.ColumnMappings.Add("Color code", "ColorCode");
                            sqlBulkCopy.ColumnMappings.Add("Color Description", "ColorDescription");
                            sqlBulkCopy.ColumnMappings.Add("MUL Invoice Date", "MULInvoiceDate");
                            sqlBulkCopy.ColumnMappings.Add("Available Location code", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
                            sqlBulkCopy.ColumnMappings.Add(" Variant Description", "VariantDescription");
                            sqlBulkCopy.ColumnMappings.Add("IsActive", "IsActive");

                            con.Open();

                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "Booking Master")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[20] { new DataColumn(" LOC_CD", typeof(string)),
                    new DataColumn("CUST_CD",typeof(string)),
                    new DataColumn("SALUTATION", typeof(string)),
                    new DataColumn("CUSTOMER_NAME",typeof(string)),
                    new DataColumn("ADDRESS1", typeof(string)),
                    new DataColumn("ADDRESS2", typeof(string)),
                    new DataColumn("ADDRESS3", typeof(string)),
                    new DataColumn("CITY_DESC",typeof(string)),
                    new DataColumn("PIN", typeof(string)),
                    new DataColumn("PHONE1",typeof(string)),
                    new DataColumn("E-mail Id", typeof(string)),
                    new DataColumn("VARIANT_CD", typeof(string)),
                    new DataColumn("COLOR_CODE", typeof(string)),
                    new DataColumn("COLOR_DESC", typeof(string)),
                    new DataColumn("FINANCER",typeof(string)),
                    new DataColumn("TEAM_LEAD_NAME", typeof(string)),
                    new DataColumn("SALES_MAN_CD", typeof(string)),
                    new DataColumn("EMP_NAME", typeof(string)),
                    new DataColumn("SALE_TYPE", typeof(string)),
                    new DataColumn("STATE", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.CHK_Booking_Master";
                            sqlBulkCopy.ColumnMappings.Add(" LOC_CD", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add("CUST_CD", "CustomerId");
                            sqlBulkCopy.ColumnMappings.Add("SALUTATION", "SALUTATION");
                            sqlBulkCopy.ColumnMappings.Add("CUSTOMER_NAME", "CUSTOMER_NAME");
                            sqlBulkCopy.ColumnMappings.Add("ADDRESS1", "Add1");
                            sqlBulkCopy.ColumnMappings.Add("ADDRESS2", "Add2");
                            sqlBulkCopy.ColumnMappings.Add("ADDRESS3", "Add3");
                            sqlBulkCopy.ColumnMappings.Add("CITY_DESC", "City");
                            sqlBulkCopy.ColumnMappings.Add("PIN", "Pincode");
                            sqlBulkCopy.ColumnMappings.Add("PHONE1", "MobileNo");
                            sqlBulkCopy.ColumnMappings.Add("E-mail Id", "Email");
                            sqlBulkCopy.ColumnMappings.Add("VARIANT_CD", "VariantCode");
                            sqlBulkCopy.ColumnMappings.Add("COLOR_CODE", "COLOR_CODE");
                            sqlBulkCopy.ColumnMappings.Add("COLOR_DESC", "COLOR_DESCRIPTION");
                            sqlBulkCopy.ColumnMappings.Add("FINANCER", "FINANCER");
                            sqlBulkCopy.ColumnMappings.Add("TEAM_LEAD_NAME", "TEAM_LEAD_NAME");
                            sqlBulkCopy.ColumnMappings.Add("SALES_MAN_CD", "SALES_MAN_CD");
                            sqlBulkCopy.ColumnMappings.Add("EMP_NAME", "EMP_NAME");
                            sqlBulkCopy.ColumnMappings.Add("SALE_TYPE", "Sale_Type");
                            sqlBulkCopy.ColumnMappings.Add("State", "State_Name");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "Customer Receipts")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[6] { new DataColumn(" LOC_CD", typeof(string)),
                    new DataColumn("RECEIPT_NO",typeof(string)),
                    new DataColumn("RECEIPT_DATE", typeof(DateTime)),
                    new DataColumn("CUSTOMER_CD",typeof(string)),
                    new DataColumn("PAYMENT_MODE", typeof(string)),
                    new DataColumn("RECEIPT_AMOUNT", typeof(decimal)),
                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.CHK_Customer_Receipts";
                            sqlBulkCopy.ColumnMappings.Add(" LOC_CD", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add("RECEIPT_NO", "RECEIPT_NO");
                            sqlBulkCopy.ColumnMappings.Add("RECEIPT_DATE", "RECEIPT_DATE");
                            sqlBulkCopy.ColumnMappings.Add("CUSTOMER_CD", "CustomerId");
                            sqlBulkCopy.ColumnMappings.Add("PAYMENT_MODE", "PAYMENT_MODE");
                            sqlBulkCopy.ColumnMappings.Add("RECEIPT_AMOUNT", "RECEIPT_AMOUNT");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                //oldcd
                // else if (DrpFile.SelectedItem.Text == "Price List Normal")
                // {
                //     excel_con.Open();
                //     //db.ExecuteData("update CHKPriceList_Normal set IsActive = 'False'");
                //     string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //     DataTable dtExcelData = new DataTable();
                //     dtExcelData.Columns.AddRange(new DataColumn[27] {new DataColumn("Location_Code", typeof(string)),
                //     new DataColumn("Model Code", typeof(string)),
                //     new DataColumn("Description",typeof(string)),
                //     new DataColumn("Color_Type", typeof(string)),
                //     new DataColumn("Model_with_Type",typeof(string)),
                //     new DataColumn("Model Group", typeof(string)),
                //     new DataColumn("Invoice_Price",typeof(string)),
                //     new DataColumn("Dealer Margin", typeof(string)),
                //     new DataColumn("Ex-Showroom", typeof(string)),
                //     new DataColumn("Insurance_1Plus3", typeof(string)),
                //     new DataColumn("Insurance_1Plus3_withEPRT",typeof(string)),
                //     new DataColumn("Insurance_3Plus3", typeof(string)),
                //     new DataColumn("Insurance_3Plus3_withEPRT", typeof(string)),
                //     new DataColumn("EW Royal (5th Year)",typeof(string)),
                //     new DataColumn("EW Platinum (4th Year)", typeof(string)),
                //     new DataColumn("RTO-Permanent", typeof(string)),
                //     new DataColumn("RTO-Temporary",typeof(string)),
                //     new DataColumn("MGA Basic", typeof(string)),
                //     new DataColumn("Auto_Card",typeof(string)),
                //     new DataColumn("CCPGold", typeof(string)),
                //     new DataColumn("CCPPlatinum",typeof(string)),
                //     new DataColumn("CCPRoyalPlatinum", typeof(string)),
                //     new DataColumn("Commercial",typeof(string)),
                //     new DataColumn("IsActive",typeof(Boolean)),
                //     new DataColumn("Fastag",typeof(string)),
                //     new DataColumn("HPN Charge", typeof(string)),
                //     new DataColumn("Other RTO",typeof(string)),
                // });

                //using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //     {
                //         oda.Fill(dtExcelData);
                //     }
                //     excel_con.Close();

                //     string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                //     using (SqlConnection con = new SqlConnection(consString))
                //     {
                //         using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //         {
                //             sqlBulkCopy.DestinationTableName = "dbo.CHKPriceList_Normal";
                //             sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                //             sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                //             sqlBulkCopy.ColumnMappings.Add("Description", "Description");
                //             sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                //             sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                //             sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                //             sqlBulkCopy.ColumnMappings.Add("Invoice_Price", "Invoice_Price");
                //             sqlBulkCopy.ColumnMappings.Add("Dealer Margin", "Dealer_Margin");
                //             sqlBulkCopy.ColumnMappings.Add("Ex-Showroom", "Ex_Showroom");
                //             sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3", "Insurance_1Plus3");
                //             sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3_withEPRT", "Insurance_1Plus3_withEPRT");
                //             sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3", "Insurance_3Plus3");
                //             sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3_withEPRT", "Insurance_3Plus3_withEPRT");
                //             sqlBulkCopy.ColumnMappings.Add("EW Royal (5th Year)", "EW_Royal_5th_Year");
                //             sqlBulkCopy.ColumnMappings.Add("EW Platinum (4th Year)", "EW_Platinum_4th_Year");
                //             sqlBulkCopy.ColumnMappings.Add("RTO-Permanent", "RTO_Permanent");
                //             sqlBulkCopy.ColumnMappings.Add("RTO-Temporary", "RTO_Temporary");
                //             sqlBulkCopy.ColumnMappings.Add("MGA Basic", "MGA_Basic");
                //             sqlBulkCopy.ColumnMappings.Add("Auto_Card", "Auto_Card");
                //             sqlBulkCopy.ColumnMappings.Add("CCPGold", "CCPGold");
                //             sqlBulkCopy.ColumnMappings.Add("CCPPlatinum", "CCPPlatinum");
                //             sqlBulkCopy.ColumnMappings.Add("CCPRoyalPlatinum", "CCPRoyalPlatinum");
                //             sqlBulkCopy.ColumnMappings.Add("Commercial", "Commercial");
                //             sqlBulkCopy.ColumnMappings.Add("IsActive", "IsActive");
                //             sqlBulkCopy.ColumnMappings.Add("Fastag", "FastTag");
                //             sqlBulkCopy.ColumnMappings.Add("HPN Charge", "HPNcharge");
                //             sqlBulkCopy.ColumnMappings.Add("Other RTO", "OtherStateRTO");
                //             con.Open();
                //             sqlBulkCopy.WriteToServer(dtExcelData);
                //             con.Close();
                //             lblmsg.Text = "Record uploaded Sucessfully!";
                //         }
                //     }
                // }
                //oldcd

                //new_cd
                else if (DrpFile.SelectedItem.Text == "Price List Normal")
                {
                    foreach (ListItem item in DrpLocation.Items)
                    {
                        if (item.Selected) // Only process checked locations
                        {
                            string selectedLocation = item.Value; // or item.Text based on your CheckBoxList binding

                            excel_con.Open();
                            string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                            DataTable dtExcelData = new DataTable();

                            // Load Excel data
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                            {
                                oda.Fill(dtExcelData);
                            }
                            excel_con.Close();

                            // 🔹 Overwrite Location_Code column in DataTable with selectedLocation
                            if (!dtExcelData.Columns.Contains("Location_Code"))
                            {
                                dtExcelData.Columns.Add("Location_Code", typeof(string));
                            }

                            foreach (DataRow row in dtExcelData.Rows)
                            {
                                row["Location_Code"] = selectedLocation;
                            }

                            // SQL Connection
                            string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                            using (SqlConnection con = new SqlConnection(consString))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    sqlBulkCopy.DestinationTableName = "dbo.CHKPriceList_Normal";

                                    sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Description", "Description");
                                    sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                                    sqlBulkCopy.ColumnMappings.Add("Invoice_Price", "Invoice_Price");
                                    sqlBulkCopy.ColumnMappings.Add("Dealer Margin", "Dealer_Margin");
                                    sqlBulkCopy.ColumnMappings.Add("Ex-Showroom", "Ex_Showroom");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3", "Insurance_1Plus3");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3_withEPRT", "Insurance_1Plus3_withEPRT");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3", "Insurance_3Plus3");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3_withEPRT", "Insurance_3Plus3_withEPRT");
                                    sqlBulkCopy.ColumnMappings.Add("EW Royal (5th Year)", "EW_Royal_5th_Year");
                                    sqlBulkCopy.ColumnMappings.Add("EW Platinum (4th Year)", "EW_Platinum_4th_Year");
                                    sqlBulkCopy.ColumnMappings.Add("RTO-Permanent", "RTO_Permanent");
                                    sqlBulkCopy.ColumnMappings.Add("RTO-Temporary", "RTO_Temporary");
                                    sqlBulkCopy.ColumnMappings.Add("MGA Basic", "MGA_Basic");
                                    sqlBulkCopy.ColumnMappings.Add("Auto_Card", "Auto_Card");
                                    sqlBulkCopy.ColumnMappings.Add("CCPGold", "CCPGold");
                                    sqlBulkCopy.ColumnMappings.Add("CCPPlatinum", "CCPPlatinum");
                                    sqlBulkCopy.ColumnMappings.Add("CCPRoyalPlatinum", "CCPRoyalPlatinum");
                                    sqlBulkCopy.ColumnMappings.Add("Commercial", "Commercial");
                                    sqlBulkCopy.ColumnMappings.Add("IsActive", "IsActive");
                                    sqlBulkCopy.ColumnMappings.Add("Fastag", "FastTag");
                                    sqlBulkCopy.ColumnMappings.Add("HPN Charge", "HPNcharge");
                                    sqlBulkCopy.ColumnMappings.Add("Other RTO", "OtherStateRTO");

                                    con.Open();
                                    sqlBulkCopy.WriteToServer(dtExcelData);
                                    con.Close();
                                }
                            }
                        }
                    }

                    lblmsg.Text = "Records uploaded successfully for all selected locations!";
                }

                else if (DrpFile.SelectedItem.Text == "Price List CSD")
                {
                    foreach (ListItem item in DrpLocation.Items)
                    {
                        if (item.Selected) // Only process checked locations
                        {
                            string selectedLocation = item.Value; // or item.Text based on your CheckBoxList binding

                            excel_con.Open();
                            string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                            DataTable dtExcelData = new DataTable();

                            // Load Excel data
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                            {
                                oda.Fill(dtExcelData);
                            }
                            excel_con.Close();

                            // 🔹 Overwrite Location_Code column in DataTable with selectedLocation
                            if (!dtExcelData.Columns.Contains("Location_Code"))
                            {
                                dtExcelData.Columns.Add("Location_Code", typeof(string));
                            }

                            foreach (DataRow row in dtExcelData.Rows)
                            {
                                row["Location_Code"] = selectedLocation;
                            }

                            // SQL Connection
                            string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                            using (SqlConnection con = new SqlConnection(consString))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    sqlBulkCopy.DestinationTableName = "dbo.CHKPriceList_CSD";

                                    sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Description", "Description");
                                    sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                                    sqlBulkCopy.ColumnMappings.Add("Invoice_Price", "Invoice_Price");
                                    sqlBulkCopy.ColumnMappings.Add("Dealer Margin", "Dealer_Margin");
                                    sqlBulkCopy.ColumnMappings.Add("Ex-Showroom", "Ex_Showroom");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3", "Insurance_1Plus3");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3_withEPRT", "Insurance_1Plus3_withEPRT");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3", "Insurance_3Plus3");
                                    sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3_withEPRT", "Insurance_3Plus3_withEPRT");
                                    sqlBulkCopy.ColumnMappings.Add("EW Royal (5th Year)", "EW_Royal_5th_Year");
                                    sqlBulkCopy.ColumnMappings.Add("EW Platinum (4th Year)", "EW_Platinum_4th_Year");
                                    sqlBulkCopy.ColumnMappings.Add("RTO-Permanent", "RTO_Permanent");
                                    sqlBulkCopy.ColumnMappings.Add("RTO-Temporary", "RTO_Temporary");
                                    sqlBulkCopy.ColumnMappings.Add("MGA Basic", "MGA_Basic");
                                    sqlBulkCopy.ColumnMappings.Add("Auto_Card", "Auto_Card");
                                    sqlBulkCopy.ColumnMappings.Add("CCPGold", "CCPGold");
                                    sqlBulkCopy.ColumnMappings.Add("CCPPlatinum", "CCPPlatinum");
                                    sqlBulkCopy.ColumnMappings.Add("CCPRoyalPlatinum", "CCPRoyalPlatinum");
                                    sqlBulkCopy.ColumnMappings.Add("Commercial", "Commercial");
                                    sqlBulkCopy.ColumnMappings.Add("IsActive", "IsActive");
                                    sqlBulkCopy.ColumnMappings.Add("Fastag", "FastTag");
                                    sqlBulkCopy.ColumnMappings.Add("HPN Charge", "HPNcharge");
                                    sqlBulkCopy.ColumnMappings.Add("Other RTO", "OtherStateRTO");

                                    con.Open();
                                    sqlBulkCopy.WriteToServer(dtExcelData);
                                    con.Close();
                                }
                            }
                        }
                    }

                    lblmsg.Text = "Records uploaded successfully for all selected locations!";
                }

                else if (DrpFile.SelectedItem.Text == "Consumer_Offer")
                {
                    foreach (ListItem item in DrpLocation.Items)
                    {
                        if (item.Selected) // Only process checked locations
                        {
                            string selectedLocation = item.Value; // or item.Text based on your CheckBoxList binding

                            excel_con.Open();
                            string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                            DataTable dtExcelData = new DataTable();

                            // Load Excel data
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                            {
                                oda.Fill(dtExcelData);
                            }
                            excel_con.Close();

                            // 🔹 Overwrite Location_Code column in DataTable with selectedLocation
                            if (!dtExcelData.Columns.Contains("Location_Code"))
                            {
                                dtExcelData.Columns.Add("Location_Code", typeof(string));
                            }

                            foreach (DataRow row in dtExcelData.Rows)
                            {
                                row["Location_Code"] = selectedLocation;
                            }

                            // SQL Connection
                            string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                            using (SqlConnection con = new SqlConnection(consString))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    sqlBulkCopy.DestinationTableName = "dbo.CHK_Consumer_Offer";
                                    sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Description", "Model_Description");
                                    sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                                    sqlBulkCopy.ColumnMappings.Add("Total Offer", "Total_Offer");
                                    sqlBulkCopy.ColumnMappings.Add("Offer Excl Vat", "Offer_Excl_Vat");
                                    sqlBulkCopy.ColumnMappings.Add("MSIL Share", "ISL_Share");
                                    sqlBulkCopy.ColumnMappings.Add("Dealer Share", "Dealer_Share");
                                    sqlBulkCopy.ColumnMappings.Add("Valid From", "Valid_From");
                                    sqlBulkCopy.ColumnMappings.Add("Valid UPTO", "Valid_UPTO");
                                    sqlBulkCopy.ColumnMappings.Add("Description1", "Offer_Description");
                                    sqlBulkCopy.ColumnMappings.Add("Offer Header", "Offer_Header");
                                    sqlBulkCopy.ColumnMappings.Add("Offer Type", "Offer_Type");
                                    sqlBulkCopy.ColumnMappings.Add("SPOT SUPPORT on C Form Price", "SPOT_SUPPORT_on_C_Form_Price");
                                    sqlBulkCopy.ColumnMappings.Add("CREDIT SUPPORT-DB SALES", "CREDIT_SUPPORT_DB_SALES");

                                    con.Open();
                                    sqlBulkCopy.WriteToServer(dtExcelData);
                                    con.Close();
                                }
                            }
                        }
                    }

                    lblmsg.Text = "Records uploaded successfully for all selected locations!";
                }

                else if (DrpFile.SelectedItem.Text == "Exchange_Offer")
                {
                    foreach (ListItem item in DrpLocation.Items)
                    {
                        if (item.Selected) // Only process checked locations
                        {
                            string selectedLocation = item.Value; // or item.Text based on your CheckBoxList binding

                            excel_con.Open();
                            string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                            DataTable dtExcelData = new DataTable();

                            // Load Excel data
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                            {
                                oda.Fill(dtExcelData);
                            }
                            excel_con.Close();

                            // 🔹 Overwrite Location_Code column in DataTable with selectedLocation
                            if (!dtExcelData.Columns.Contains("Location_Code"))
                            {
                                dtExcelData.Columns.Add("Location_Code", typeof(string));
                            }

                            foreach (DataRow row in dtExcelData.Rows)
                            {
                                row["Location_Code"] = selectedLocation;
                            }

                            // SQL Connection
                            string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                            using (SqlConnection con = new SqlConnection(consString))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    sqlBulkCopy.DestinationTableName = "dbo.CHK_Exchange_Offer";
                                    sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                                    sqlBulkCopy.ColumnMappings.Add("Description", "Model_Description");
                                    sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                                    sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                                    sqlBulkCopy.ColumnMappings.Add("Total Offer", "Total_Offer");
                                    sqlBulkCopy.ColumnMappings.Add("Offer Excl Vat", "Offer_Excl_Vat");
                                    sqlBulkCopy.ColumnMappings.Add("MSIL Share", "ISL_Share");
                                    sqlBulkCopy.ColumnMappings.Add("Dealer Share", "Dealer_Share");
                                    sqlBulkCopy.ColumnMappings.Add("Valid From", "Valid_From");
                                    sqlBulkCopy.ColumnMappings.Add("Valid UPTO", "Valid_UPTO");
                                    sqlBulkCopy.ColumnMappings.Add("Description1", "Offer_Description");
                                    sqlBulkCopy.ColumnMappings.Add("Offer Header", "Offer_Header");
                                    sqlBulkCopy.ColumnMappings.Add("Offer Type", "Offer_Type");

                                    con.Open();
                                    sqlBulkCopy.WriteToServer(dtExcelData);
                                    con.Close();
                                }
                            }
                        }
                    }

                    lblmsg.Text = "Records uploaded successfully for all selected locations!";
                }

                //new_cd
                //old_cd
                //else if (DrpFile.SelectedItem.Text == "Price List CSD")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[24] {new DataColumn("Location_Code", typeof(string)),
                //    new DataColumn("Model Code", typeof(string)),
                //    new DataColumn("Description",typeof(string)),
                //    new DataColumn("Color_Type", typeof(string)),
                //    new DataColumn("Model_with_Type",typeof(string)),
                //    new DataColumn("Model Group", typeof(string)),
                //    new DataColumn("Invoice_Price",typeof(string)),
                //    new DataColumn("Dealer Margin", typeof(string)),
                //    new DataColumn("Ex-Showroom", typeof(string)),
                //    new DataColumn("Insurance_1Plus3", typeof(string)),
                //    new DataColumn("Insurance_1Plus3_withEPRT",typeof(string)),
                //    new DataColumn("Insurance_3Plus3", typeof(string)),
                //    new DataColumn("Insurance_3Plus3_withEPRT", typeof(string)),
                //    new DataColumn("EW Royal (5th Year)",typeof(string)),
                //    new DataColumn("EW Platinum (4th Year)", typeof(string)),
                //    new DataColumn("RTO-Permanent", typeof(string)),
                //    new DataColumn("RTO-Temporary",typeof(string)),
                //    new DataColumn("MGA Basic", typeof(string)),
                //    new DataColumn("Auto_Card",typeof(string)),
                //    new DataColumn("CCPGold", typeof(string)),
                //    new DataColumn("CCPPlatinum",typeof(string)),
                //    new DataColumn("CCPRoyalPlatinum", typeof(string)),
                //    new DataColumn("Commercial",typeof(string)),
                //    new DataColumn("IsActive",typeof(Boolean)),
                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.CHKPriceList_CSD";
                //            sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Description", "Description");
                //            sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Price", "Invoice_Price");
                //            sqlBulkCopy.ColumnMappings.Add("Dealer Margin", "Dealer_Margin");
                //            sqlBulkCopy.ColumnMappings.Add("Ex-Showroom", "Ex_Showroom");
                //            sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3", "Insurance_1Plus3");
                //            sqlBulkCopy.ColumnMappings.Add("Insurance_1Plus3_withEPRT", "Insurance_1Plus3_withEPRT");
                //            sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3", "Insurance_3Plus3");
                //            sqlBulkCopy.ColumnMappings.Add("Insurance_3Plus3_withEPRT", "Insurance_3Plus3_withEPRT");
                //            sqlBulkCopy.ColumnMappings.Add("EW Royal (5th Year)", "EW_Royal_5th_Year");
                //            sqlBulkCopy.ColumnMappings.Add("EW Platinum (4th Year)", "EW_Platinum_4th_Year");
                //            sqlBulkCopy.ColumnMappings.Add("RTO-Permanent", "RTO_Permanent");
                //            sqlBulkCopy.ColumnMappings.Add("RTO-Temporary", "RTO_Temporary");
                //            sqlBulkCopy.ColumnMappings.Add("MGA Basic", "MGA_Basic");
                //            sqlBulkCopy.ColumnMappings.Add("Auto_Card", "Auto_Card");
                //            sqlBulkCopy.ColumnMappings.Add("CCPGold", "CCPGold");
                //            sqlBulkCopy.ColumnMappings.Add("CCPPlatinum", "CCPPlatinum");
                //            sqlBulkCopy.ColumnMappings.Add("CCPRoyalPlatinum", "CCPRoyalPlatinum");
                //            sqlBulkCopy.ColumnMappings.Add("Commercial", "Commercial");
                //            sqlBulkCopy.ColumnMappings.Add("IsActive", "IsActive");
                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //            con.Close();
                //            lblmsg.Text = "Record uploaded Sucessfully!";
                //        }
                //    }
                //}




                //else if (DrpFile.SelectedItem.Text == "Consumer_Offer")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[17] { new DataColumn("Location_Code", typeof(string)),
                //    new DataColumn("Model Code", typeof(string)),
                //    new DataColumn("Description",typeof(string)),
                //    new DataColumn("Color_Type", typeof(string)),
                //    new DataColumn("Model_with_Type",typeof(string)),
                //    new DataColumn("Model Group", typeof(string)),
                //    new DataColumn("Total Offer",typeof(string)),
                //    new DataColumn("Offer Excl. Vat", typeof(string)),
                //    new DataColumn("MSIL Share",typeof(string)),
                //    new DataColumn("Dealer Share", typeof(string)),
                //    new DataColumn("Valid From", typeof(DateTime)),
                //    new DataColumn("Valid UPTO",typeof(DateTime )),
                //    new DataColumn("Description1", typeof(string)),
                //    new DataColumn("Offer Header",typeof(string)),
                //    new DataColumn("Offer Type", typeof(string)),
                //    new DataColumn("SPOT SUPPORT on C Form Price",typeof(string)),
                //    new DataColumn("CREDIT SUPPORT-DB SALES", typeof(string)),
                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.CHK_Consumer_Offer";
                //            sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Description", "Model_Description");
                //            sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                //            sqlBulkCopy.ColumnMappings.Add("Total Offer", "Total_Offer");
                //            sqlBulkCopy.ColumnMappings.Add("Offer Excl. Vat", "Offer_Excl_Vat");
                //            sqlBulkCopy.ColumnMappings.Add("MSIL Share", "ISL_Share");
                //            sqlBulkCopy.ColumnMappings.Add("Dealer Share", "Dealer_Share");
                //            sqlBulkCopy.ColumnMappings.Add("Valid From", "Valid_From");
                //            sqlBulkCopy.ColumnMappings.Add("Valid UPTO", "Valid_UPTO");
                //            sqlBulkCopy.ColumnMappings.Add("Description1", "Offer_Description");
                //            sqlBulkCopy.ColumnMappings.Add("Offer Header", "Offer_Header");
                //            sqlBulkCopy.ColumnMappings.Add("Offer Type", "Offer_Type");
                //            sqlBulkCopy.ColumnMappings.Add("SPOT SUPPORT on C Form Price", "SPOT_SUPPORT_on_C_Form_Price");
                //            sqlBulkCopy.ColumnMappings.Add("CREDIT SUPPORT-DB SALES", "CREDIT_SUPPORT_DB_SALES");
                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //            con.Close();
                //            lblmsg.Text = "Record uploaded Sucessfully!";
                //        }
                //    }
                //}
                //else if (DrpFile.SelectedItem.Text == "Exchange_Offer")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[15] { new DataColumn("Location_Code", typeof(string)),
                //    new DataColumn("Model Code", typeof(string)),
                //    new DataColumn("Description",typeof(string)),
                //    new DataColumn("Color_Type", typeof(string)),
                //    new DataColumn("Model_with_Type",typeof(string)),
                //    new DataColumn("Model Group", typeof(string)),
                //    new DataColumn("Total Offer",typeof(string)),
                //    new DataColumn("Offer Excl. Vat", typeof(string)),
                //    new DataColumn("MSIL Share",typeof(string)),
                //    new DataColumn("Dealer Share", typeof(string)),
                //    new DataColumn("Valid From", typeof(DateTime)),
                //    new DataColumn("Valid UPTO",typeof(DateTime )),
                //    new DataColumn("Description1", typeof(string)),
                //    new DataColumn("Offer Header",typeof(string)),
                //    new DataColumn("Offer Type", typeof(string)),

                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.CHK_Exchange_Offer";
                //            sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Model Code", "Model_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Description", "Model_Description");
                //            sqlBulkCopy.ColumnMappings.Add("Color_Type", "Color_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Model_with_Type", "Model_with_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                //            sqlBulkCopy.ColumnMappings.Add("Total Offer", "Total_Offer");
                //            sqlBulkCopy.ColumnMappings.Add("Offer Excl. Vat", "Offer_Excl_Vat");
                //            sqlBulkCopy.ColumnMappings.Add("MSIL Share", "ISL_Share");
                //            sqlBulkCopy.ColumnMappings.Add("Dealer Share", "Dealer_Share");
                //            sqlBulkCopy.ColumnMappings.Add("Valid From", "Valid_From");
                //            sqlBulkCopy.ColumnMappings.Add("Valid UPTO", "Valid_UPTO");
                //            sqlBulkCopy.ColumnMappings.Add("Description1", "Offer_Description");
                //            sqlBulkCopy.ColumnMappings.Add("Offer Header", "Offer_Header");
                //            sqlBulkCopy.ColumnMappings.Add("Offer Type", "Offer_Type");
                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //            con.Close();
                //            lblmsg.Text = "Record uploaded Sucessfully!";
                //        }
                //    }
                //}

                //old_cd
                else if (DrpFile.SelectedItem.Text == "Corportate_Offer")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[7] { new DataColumn("Model Group", typeof(string)),
                    new DataColumn("Total Offer",typeof(string)),
                    new DataColumn("MSIL Offer",typeof(string)),
                    new DataColumn("Dealer Offer", typeof(string)),
                    new DataColumn("Scheme Group", typeof(string)),
                    new DataColumn("Month_Code", typeof(string)),
                    new DataColumn("Year_Code", typeof(string)),
                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.CHK_ISL_Offer";
                            sqlBulkCopy.ColumnMappings.Add("Model Group", "Model_Group");
                            sqlBulkCopy.ColumnMappings.Add("Total Offer", "Total_Offer");
                            sqlBulkCopy.ColumnMappings.Add("MSIL Offer", "ISL_Offer");
                            sqlBulkCopy.ColumnMappings.Add("Dealer Offer", "Dealer_Offer");
                            sqlBulkCopy.ColumnMappings.Add("Scheme Group", "Scheme_Group");
                            sqlBulkCopy.ColumnMappings.Add("Month_Code", "Month_Code");
                            sqlBulkCopy.ColumnMappings.Add("Year_Code", "Year_Code");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "ISL_RMK List")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[5] { new DataColumn("Corporate", typeof(string)),
                    new DataColumn("Code",typeof(string)),
                    new DataColumn("Sub_Group",typeof(string)),
                    new DataColumn("Scheme_Group", typeof(string)),
                    new DataColumn("Claim_TYPE", typeof(string)),
                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.CHK_ISL_RMK_Master";
                            sqlBulkCopy.ColumnMappings.Add("Corporate", "CorporateName");
                            sqlBulkCopy.ColumnMappings.Add("Code", "Code");
                            sqlBulkCopy.ColumnMappings.Add("Sub_Group", "Sub_Group");
                            sqlBulkCopy.ColumnMappings.Add("Scheme_Group", "Scheme_Group");
                            sqlBulkCopy.ColumnMappings.Add("Claim_TYPE", "Claim_TYPE");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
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

    protected void btnDMSImport_Click(object sender, EventArgs e)
    {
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
                if (DrpFile.SelectedItem.Text == "DMS Sale Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[121] {
                 new DataColumn("Outlet1",typeof(string)),
                 new DataColumn("Location_Code",typeof(string)),
                 new DataColumn("Sale_TYPE",typeof(string)),
                 new DataColumn("Status",typeof(string)),
                 new DataColumn("Inv_No",typeof(string)),
                 new DataColumn("Inv_dt",typeof(DateTime)),
                 new DataColumn("CANCEL_No",typeof(string)),
                 new DataColumn("CANCEL_DATE",typeof(DateTime)),
                 new DataColumn("Del_DT",typeof(DateTime)),
                 new DataColumn("Prom_Delv_Date",typeof(DateTime)),
                 new DataColumn("Model",typeof(string)),
                 new DataColumn("Fuel_Type",typeof(string)),
                 new DataColumn("Variant_cd",typeof(string)),
                 new DataColumn("Variant_DESC",typeof(string)),
                 new DataColumn("Clr_cd",typeof(string)),
                 new DataColumn("Clr_DESC",typeof(string)),
                 new DataColumn("Chassis",typeof(string)),
                 new DataColumn("Engine",typeof(string)),
                 new DataColumn("MUL_INV_No",typeof(string)),
                 new DataColumn("Mul_Inv_Dt",typeof(DateTime)),

                 new DataColumn("Customer_id",typeof(string)),
                 new DataColumn("Salutation",typeof(string)),
                 new DataColumn("Customer_Name",typeof(string)),
                 new DataColumn("Team_Lead",typeof(string)),
                 new DataColumn("DSE",typeof(string)),
                 new DataColumn("DSA",typeof(string)),
                 new DataColumn("Hypo",typeof(string)),
                 new DataColumn("Hyp_Address",typeof(string)),
                 new DataColumn("Hyp_Amount",typeof(string)),
                 new DataColumn("Reg_No",typeof(string)),

                 new DataColumn("EW_Type",typeof(string)),
                 new DataColumn("Basic_Price",typeof(string)),
                 new DataColumn("CCP Sale",typeof(string)),
                 new DataColumn("Central GST",typeof(string)),
                 new DataColumn("Discount for Corp/Institutional Customer",typeof(string)),
                 new DataColumn("Discount",typeof(string)),
                 new DataColumn("Exchange / Loyalty Bonus Discount",typeof(string)),
                 new DataColumn("Loyalty Upgrade Bonus",typeof(string)),
                 new DataColumn("PCM Bonus",typeof(string)),
                 new DataColumn("Integrated GST",typeof(string)),

                 new DataColumn("Maruti Driving School(MDS)",typeof(string)),
                 new DataColumn("State GST",typeof(string)),
                 new DataColumn("Special Schemes Discount",typeof(string)),
                 new DataColumn("Tax Collection at Source",typeof(string)),

                 new DataColumn("ACRM_Charge_Amount",typeof(string)),
                 new DataColumn("ROUND_OFF",typeof(string)),
                 new DataColumn("Inv_Amt",typeof(string)),
                 new DataColumn("Purchase_price",typeof(string)),
                 new DataColumn("Enquiry_No",typeof(string)),

                 new DataColumn("Enq_Source",typeof(string)),
                 new DataColumn("Enq_Sub-Source",typeof(string)),
                 new DataColumn("Buyer_Type",typeof(string)),
                 new DataColumn("TradeIn",typeof(string)),
                 new DataColumn("Individual_Scheme",typeof(string)),
                 new DataColumn("Corporate",typeof(string)),
                 new DataColumn("ORDER_NUMBER",typeof(string)),
                 new DataColumn("ORDER_DATE",typeof(DateTime)),
                 new DataColumn("Allotment_DATE",typeof(DateTime)),
                 new DataColumn("Area_Code",typeof(string)),

                 new DataColumn("Area_Type",typeof(string)),
                 new DataColumn("MGA_Sold_Amt",typeof(string)),
                 new DataColumn("Evaluator_Name_MSPIN",typeof(string)),
                 new DataColumn("Old_Car_Reg_Num",typeof(string)),
                 new DataColumn("Old_Car_Manufacturer",typeof(string)),
                 new DataColumn("Old_Car_Model_Code",typeof(string)),
                 new DataColumn("Old_Car_Status",typeof(string)),
                 new DataColumn("Old_Car_Owner",typeof(string)),
                 new DataColumn("Old_Car_Relation",typeof(string)),

                 new DataColumn("Exch_Canc_Date",typeof(DateTime)),
                 new DataColumn("Exch_Canc_Reason",typeof(string)),
                 new DataColumn("Reference_Type",typeof(string)),
                 new DataColumn("Referred_By",typeof(string)),
                 new DataColumn("Refference_No.",typeof(string)),
                 new DataColumn("Ref_Vehicle_Regn_No.",typeof(string)),
                 new DataColumn("MI_Name",typeof(string)),
                 new DataColumn("MI_Flag",typeof(string)),
                 new DataColumn("MI_Date",typeof(DateTime)),
                 new DataColumn("State_Desc",typeof(string)),
                 new DataColumn("District",typeof(string)),
                 new DataColumn("Tehsil_Desc",typeof(string)),
                 new DataColumn("Village_Desc",typeof(string)),
                 new DataColumn("HSN",typeof(string)),
                 new DataColumn("CUST GST NUMBER",typeof(string)),
                 new DataColumn("CESS %",typeof(string)),
                 new DataColumn("CGS %",typeof(string)),
                 new DataColumn("SGS %",typeof(string)),
                 new DataColumn("IGS %",typeof(string)),
                 new DataColumn("Vin",typeof(string)),

                 new DataColumn("Place of Supply",typeof(string)),
                 new DataColumn("Taxable Value",typeof(string)),
                 new DataColumn("Ship Address1",typeof(string)),
                 new DataColumn("Ship Address2",typeof(string)),
                 new DataColumn("Ship Address3",typeof(string)),
                 new DataColumn("Ship City",typeof(string)),
                 new DataColumn("Ship Pin",typeof(string)),
                 new DataColumn("Ship State",typeof(string)),
                 new DataColumn("Ship Full Name",typeof(string)),
                 new DataColumn("Ship Pan",typeof(string)),

                 new DataColumn("Ship Gst Num",typeof(string)),
                 new DataColumn("Ship_UIN",typeof(string)),
                 new DataColumn("Relationship",typeof(string)),
                 new DataColumn("Relationship Name",typeof(string)),
                 new DataColumn("TCS Amount",typeof(string)),

                 new DataColumn("Enquiry Strength",typeof(string)),
                 //new DataColumn("Exchange/Loyalty Bonus",typeof(string)),
                 new DataColumn("Credit Note Number",typeof(string)),
                 new DataColumn("VAH_REGNO",typeof(string)),
                 new DataColumn("VAH_CLASS",typeof(string)),

                 new DataColumn("VAH_MODEL",typeof(string)),
                 new DataColumn("VAH_VEHICLECOLOUR",typeof(string)),
                 new DataColumn("VAH_TYPE",typeof(string)),
                 new DataColumn("VAH_OWNER",typeof(string)),
                 new DataColumn("VAH_PRES_ADD",typeof(string)),
                 new DataColumn("VAH_PRES_ADD_DISTRICT",typeof(string)),
                 new DataColumn("VAH_PRES_ADD_STATE",typeof(string)),
                 new DataColumn("VAH_PRES_ADD_CITY",typeof(string)),
                 new DataColumn("VAH_PRES_ADD_PIN",typeof(string)),
                 new DataColumn("VAH_REGAUTHORITY",typeof(string)),
                 new DataColumn("VAH_REGDATE",typeof(DateTime)),
                 new DataColumn("VAH_VEHICLEINSCOMPNAME",typeof(string)),
                 new DataColumn("VAH_RCFINANCER",typeof(string)),
                 new DataColumn("VAH_ISCOMMERCIAL",typeof(string)),
                 //new DataColumn("GE1",typeof(string)),
                 //new DataColumn("GE2",typeof(string)),
                 //new DataColumn("GE3",typeof(string)),
                 //new DataColumn("GE4",typeof(string)),
                 //new DataColumn("GE5",typeof(string)),
                 //new DataColumn("GE6",typeof(string)),
                 //new DataColumn("GE7",typeof(string)),
                 //new DataColumn("GE8",typeof(string)),
                 //new DataColumn("GE9",typeof(string)),
                 //new DataColumn("GE10",typeof(string)),
            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_Saleimport";
                            sqlBulkCopy.ColumnMappings.Add("Outlet1", "Outlet1");
                            sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add("Sale_TYPE", "Sale_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("Status", "Inv_Status");
                            sqlBulkCopy.ColumnMappings.Add("Inv_No", "Inv_No");
                            sqlBulkCopy.ColumnMappings.Add("Inv_dt", "Inv_dt");
                            sqlBulkCopy.ColumnMappings.Add("CANCEL_No", "CANCEL_No");
                            sqlBulkCopy.ColumnMappings.Add("CANCEL_DATE", "CANCEL_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Del_DT", "Del_DT");
                            sqlBulkCopy.ColumnMappings.Add("Prom_Delv_Date", "Prom_Delv_Date");
                            sqlBulkCopy.ColumnMappings.Add("Model", "Model");
                            sqlBulkCopy.ColumnMappings.Add("Fuel_Type", "Fuel_Type");
                            sqlBulkCopy.ColumnMappings.Add("Variant_cd", "Variant_cd");
                            sqlBulkCopy.ColumnMappings.Add("Variant_DESC", "Variant_DESC");
                            sqlBulkCopy.ColumnMappings.Add("Clr_cd", "Clr_cd");
                            sqlBulkCopy.ColumnMappings.Add("Clr_DESC", "Clr_DESC");
                            sqlBulkCopy.ColumnMappings.Add("Chassis", "Chassis");
                            sqlBulkCopy.ColumnMappings.Add("Engine", "Engine");
                            sqlBulkCopy.ColumnMappings.Add("MUL_INV_No", "MUL_INV_No");
                            sqlBulkCopy.ColumnMappings.Add("Mul_Inv_Dt", "Mul_Inv_Dt");

                            sqlBulkCopy.ColumnMappings.Add("Customer_id", "Customer_id");
                            sqlBulkCopy.ColumnMappings.Add("Salutation", "Salutation");
                            sqlBulkCopy.ColumnMappings.Add("Customer_Name", "Customer_Name");
                            sqlBulkCopy.ColumnMappings.Add("Team_Lead", "Team_Lead");
                            sqlBulkCopy.ColumnMappings.Add("DSE", "DSE");
                            sqlBulkCopy.ColumnMappings.Add("DSA", "DSA");
                            sqlBulkCopy.ColumnMappings.Add("Hypo", "Hypo");
                            sqlBulkCopy.ColumnMappings.Add("Hyp_Address", "Hyp_Address");
                            sqlBulkCopy.ColumnMappings.Add("Hyp_Amount", "Hyp_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Reg_No", "Reg_No");

                            sqlBulkCopy.ColumnMappings.Add("EW_Type", "EW_Type");
                            sqlBulkCopy.ColumnMappings.Add("Basic_Price", "Basic_Price");
                            sqlBulkCopy.ColumnMappings.Add("CCP Sale", "CCP_Sale");
                            sqlBulkCopy.ColumnMappings.Add("Central GST", "Central_GST");
                            sqlBulkCopy.ColumnMappings.Add("Discount for Corp/Institutional Customer", "Discount_Corp");
                            sqlBulkCopy.ColumnMappings.Add("DISCOUNT", "Discount_All");
                            sqlBulkCopy.ColumnMappings.Add("Exchange / Loyalty Bonus Discount", "Exchange_Loyalty_Bonus_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Loyalty Upgrade Bonus", "Loyalty_Upgrade_Bonus");
                            sqlBulkCopy.ColumnMappings.Add("PCM Bonus", "PCM_Bonus");
                            sqlBulkCopy.ColumnMappings.Add("Integrated GST", "Integrated_GST");

                            sqlBulkCopy.ColumnMappings.Add("Maruti Driving School(MDS)", "Maruti_Driving_School");
                            sqlBulkCopy.ColumnMappings.Add("State GST", "State_GST");
                            sqlBulkCopy.ColumnMappings.Add("Special Schemes Discount", "Special_Schemes_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Tax Collection at Source", "Tax_Collection_at_Source");

                            sqlBulkCopy.ColumnMappings.Add("ACRM_Charge_Amount", "ACRM_Charge_Amount");
                            sqlBulkCopy.ColumnMappings.Add("ROUND_OFF", "ROUND_OFF");
                            sqlBulkCopy.ColumnMappings.Add("Inv_Amt", "Inv_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Purchase_price", "Purchase_price");
                            sqlBulkCopy.ColumnMappings.Add("Enquiry_No", "Enquiry_No");

                            sqlBulkCopy.ColumnMappings.Add("Enq_Source", "Enq_Source");
                            sqlBulkCopy.ColumnMappings.Add("Enq_Sub-Source", "Enq_Sub_Source");
                            sqlBulkCopy.ColumnMappings.Add("Buyer_Type", "Buyer_Type");
                            sqlBulkCopy.ColumnMappings.Add("TradeIn", "TradeIn");
                            sqlBulkCopy.ColumnMappings.Add("Individual_Scheme", "Individual_Scheme");
                            sqlBulkCopy.ColumnMappings.Add("Corporate", "Corporate");
                            sqlBulkCopy.ColumnMappings.Add("ORDER_NUMBER", "ORDER_NUMBER");
                            sqlBulkCopy.ColumnMappings.Add("ORDER_DATE", "ORDER_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Allotment_DATE", "Allotment_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Area_Code", "Area_Code");

                            sqlBulkCopy.ColumnMappings.Add("Area_Type", "Area_Type");
                            sqlBulkCopy.ColumnMappings.Add("MGA_Sold_Amt", "MGA_Sold_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Evaluator_Name_MSPIN", "Evaluator_Name_MSPIN");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Reg_Num", "Old_Car_Reg_Num");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Manufacturer", "Old_Car_Manufacturer");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Model_Code", "Old_Car_Model_Code");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Status", "Old_Car_Status");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Owner", "Old_Car_Owner");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Relation", "Old_Car_Relation");

                            sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Date", "Exch_Canc_Date");
                            sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Reason", "Exch_Canc_Reason");
                            sqlBulkCopy.ColumnMappings.Add("Reference_Type", "Reference_Type");
                            sqlBulkCopy.ColumnMappings.Add("Referred_By", "Referred_By");
                            sqlBulkCopy.ColumnMappings.Add("Refference_No.", "Refference_No");
                            sqlBulkCopy.ColumnMappings.Add("Ref_Vehicle_Regn_No.", "Ref_Vehicle_Regn_No");
                            sqlBulkCopy.ColumnMappings.Add("MI_Name", "MI_Name");
                            sqlBulkCopy.ColumnMappings.Add("MI_Flag", "MI_Flag");
                            sqlBulkCopy.ColumnMappings.Add("MI_Date", "MI_Date");
                            sqlBulkCopy.ColumnMappings.Add("State_Desc", "State_Desc");
                            sqlBulkCopy.ColumnMappings.Add("District", "District");
                            sqlBulkCopy.ColumnMappings.Add("Tehsil_Desc", "Tehsil_Desc");
                            sqlBulkCopy.ColumnMappings.Add("Village_Desc", "Village_Desc");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("CUST GST NUMBER", "CUST_GST_NUMBER");
                            sqlBulkCopy.ColumnMappings.Add("CESS %", "CESS");
                            sqlBulkCopy.ColumnMappings.Add("CGS %", "CGS");
                            sqlBulkCopy.ColumnMappings.Add("SGS %", "SGS");
                            sqlBulkCopy.ColumnMappings.Add("IGS %", "IGS");
                            sqlBulkCopy.ColumnMappings.Add("Vin", "Vin");

                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "Place_of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
                            sqlBulkCopy.ColumnMappings.Add("Ship Address1", "Ship_Address1");
                            sqlBulkCopy.ColumnMappings.Add("Ship Address2", "Ship_Address2");
                            sqlBulkCopy.ColumnMappings.Add("Ship Address3", "Ship_Address3");
                            sqlBulkCopy.ColumnMappings.Add("Ship City", "Ship_City");
                            sqlBulkCopy.ColumnMappings.Add("Ship Pin", "Ship_Pin");
                            sqlBulkCopy.ColumnMappings.Add("Ship State", "Ship_State");
                            sqlBulkCopy.ColumnMappings.Add("Ship Full Name", "Ship_Full_Name");
                            sqlBulkCopy.ColumnMappings.Add("Ship Pan", "Ship_Pan");

                            sqlBulkCopy.ColumnMappings.Add("Ship Gst Num", "Ship_Gst_Num");
                            sqlBulkCopy.ColumnMappings.Add("Ship_UIN", "Ship_UIN");
                            sqlBulkCopy.ColumnMappings.Add("Relationship", "Relationship");
                            sqlBulkCopy.ColumnMappings.Add("Relationship Name", "Relationship_Name");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");

                            sqlBulkCopy.ColumnMappings.Add("Enquiry Strength", "Enquiry_Strength");
                            //sqlBulkCopy.ColumnMappings.Add("Exchange/Loyalty Bonus", "Exchange_Loyalty_Bonus");
                            sqlBulkCopy.ColumnMappings.Add("Credit Note Number", "Credit_Note_Number");
                            sqlBulkCopy.ColumnMappings.Add("VAH_REGNO", "VAH_REGNO");
                            sqlBulkCopy.ColumnMappings.Add("VAH_CLASS", "VAH_CLASS");

                            sqlBulkCopy.ColumnMappings.Add("VAH_MODEL", "VAH_MODEL");
                            sqlBulkCopy.ColumnMappings.Add("VAH_VEHICLECOLOUR", "VAH_VEHICLECOLOUR");
                            sqlBulkCopy.ColumnMappings.Add("VAH_TYPE", "VAH_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("VAH_OWNER", "VAH_OWNER");
                            sqlBulkCopy.ColumnMappings.Add("VAH_PRES_ADD", "VAH_PRES_ADD");
                            sqlBulkCopy.ColumnMappings.Add("VAH_PRES_ADD_DISTRICT", "VAH_PRES_ADD_DISTRICT");
                            sqlBulkCopy.ColumnMappings.Add("VAH_PRES_ADD_STATE", "VAH_PRES_ADD_STATE");
                            sqlBulkCopy.ColumnMappings.Add("VAH_PRES_ADD_CITY", "VAH_PRES_ADD_CITY");
                            sqlBulkCopy.ColumnMappings.Add("VAH_PRES_ADD_PIN", "VAH_PRES_ADD_PIN");
                            sqlBulkCopy.ColumnMappings.Add("VAH_REGAUTHORITY", "VAH_REGAUTHORITY");
                            sqlBulkCopy.ColumnMappings.Add("VAH_REGDATE", "VAH_REGDATE");
                            sqlBulkCopy.ColumnMappings.Add("VAH_VEHICLEINSCOMPNAME", "VAH_VEHICLEINSCOMPNAME");
                            sqlBulkCopy.ColumnMappings.Add("VAH_RCFINANCER", "VAH_RCFINANCER");
                            sqlBulkCopy.ColumnMappings.Add("VAH_ISCOMMERCIAL", "VAH_ISCOMMERCIAL");
                            //sqlBulkCopy.ColumnMappings.Add("GE1", "GE1");
                            //sqlBulkCopy.ColumnMappings.Add("GE2", "GE2");
                            //sqlBulkCopy.ColumnMappings.Add("GE3", "GE3");
                            //sqlBulkCopy.ColumnMappings.Add("GE4", "GE4");
                            //sqlBulkCopy.ColumnMappings.Add("GE5", "GE5");
                            //sqlBulkCopy.ColumnMappings.Add("GE6", "GE6");
                            //sqlBulkCopy.ColumnMappings.Add("GE7", "GE7");
                            //sqlBulkCopy.ColumnMappings.Add("GE8", "GE8");
                            //sqlBulkCopy.ColumnMappings.Add("GE9", "GE9");
                            //sqlBulkCopy.ColumnMappings.Add("GE10", "GE10");
                            con.Open();

                            //sqlBulkCopy.WriteToServer(dtExcelData);
                            // Check numeric values before bulk insert
                            foreach (DataColumn col in dtExcelData.Columns)
                            {
                                foreach (DataRow row in dtExcelData.Rows)
                                {
                                    object value = row[col];

                                    if (value == DBNull.Value || value == null)
                                        continue;

                                    string text = value.ToString().Trim();

                                    if (text == "")
                                        continue;

                                    decimal number;

                                    if (!decimal.TryParse(
                                        text,
                                        System.Globalization.NumberStyles.Number,
                                        System.Globalization.CultureInfo.InvariantCulture,
                                        out number))
                                    {
                                        System.Diagnostics.Debug.WriteLine(
                                            "Possible invalid value - Column: " + col.ColumnName +
                                            ", Row: " + (dtExcelData.Rows.IndexOf(row) + 2) +
                                            ", Value: [" + text + "]");
                                    }
                                }
                            }

                            // Original bulk insert
                            sqlBulkCopy.WriteToServer(dtExcelData);


                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "DMS Purchase Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[54] { new DataColumn(" Variant code", typeof(string)),
                    new DataColumn(" Variant Description", typeof(string)),
                    new DataColumn(" Chassis number",typeof(string)),
                    new DataColumn(" Engine number", typeof(string)),
                    new DataColumn("Key number",typeof(string)),
                    new DataColumn("Color code", typeof(string)),
                    new DataColumn("Color Description",typeof(string)),
                    new DataColumn(" Purchase Price", typeof(string)),
                    new DataColumn("SPOT Discount",typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("Tax On Vehicle", typeof(string)),
                    new DataColumn("Tax On Accessories",typeof(string )),
                    new DataColumn("Vehicle In Transit/Received", typeof(string)),
                    new DataColumn("MUL Invoice number",typeof(string)),
                    new DataColumn("MUL Invoice Date", typeof(DateTime)),
                    new DataColumn("GRN Received Date",typeof(DateTime)),
                    new DataColumn("GRN Date", typeof(DateTime)),
                    new DataColumn("GRN number",typeof(string)),
                    new DataColumn("Finance Control number", typeof(string)),
                    new DataColumn("Dealer Name", typeof(string)),
                    new DataColumn(" Location Description",typeof(string )),
                    new DataColumn(" MUL defined Area code", typeof(string)),
                    new DataColumn("Outlet code",typeof(string)),
                    new DataColumn("City code", typeof(string)),
                    new DataColumn("Alloted number", typeof(string)),
                    new DataColumn("Delivery Note number",typeof(string)),
                    new DataColumn("Available Location code", typeof(string)),
                    new DataColumn("Invoice number",typeof(string)),
                    new DataColumn("Truck Number", typeof(string)),
                    new DataColumn("Mode of Transport", typeof(string)),
                    new DataColumn("Financier Name",typeof(string )),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("Taxable Value",typeof(string)),
                    new DataColumn("CGST Amount", typeof(string)),
                    new DataColumn("SGST Amount", typeof(string)),
                    new DataColumn("IGST Amount", typeof(string)),
                    new DataColumn("Cess Amount",typeof(string )),
                    new DataColumn("GST No. of Plant", typeof(string)),
                    new DataColumn("State",typeof(string)),
                    new DataColumn("CESS Rate", typeof(string)),
                    new DataColumn("VIN", typeof(string)),
                    new DataColumn("Net Basic",typeof(string)),
                    new DataColumn("Transport Amount", typeof(string)),
                    new DataColumn("Service Charges",typeof(string)),
                    new DataColumn("Subtotal(Services)", typeof(string)),
                    new DataColumn("CGST Service", typeof(string)),
                    new DataColumn("SGST Service",typeof(string )),
                    new DataColumn("IGST Service", typeof(string)),
                    new DataColumn("Cess Service", typeof(string)),
                    new DataColumn("TCS Amount)", typeof(string)),
                    new DataColumn("SAP Invoice Number", typeof(string)),
                    new DataColumn("SAP Fin Control Number",typeof(string )),
                    new DataColumn("Invoice Type", typeof(string)),
                    new DataColumn("DRF Amount", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_Purchaseimport";
                            sqlBulkCopy.ColumnMappings.Add(" Variant code", "Variant_code");
                            sqlBulkCopy.ColumnMappings.Add(" Variant Description", "Variant_Description");
                            sqlBulkCopy.ColumnMappings.Add(" Chassis number", "Chassis_number");
                            sqlBulkCopy.ColumnMappings.Add(" Engine number", "Engine_number");
                            sqlBulkCopy.ColumnMappings.Add("Key number", "Key_number");
                            sqlBulkCopy.ColumnMappings.Add("Color code", "Color_code");
                            sqlBulkCopy.ColumnMappings.Add("Color Description", "Color_Description");
                            sqlBulkCopy.ColumnMappings.Add(" Purchase Price", "Purchase_Price");
                            sqlBulkCopy.ColumnMappings.Add("SPOT Discount", "SPOT_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount");
                            sqlBulkCopy.ColumnMappings.Add("Tax On Vehicle", "Tax_On_Vehicle");
                            sqlBulkCopy.ColumnMappings.Add("Tax On Accessories", "Tax_On_Accessories");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle In Transit/Received", "Vehicle_In_Transit_Received");
                            sqlBulkCopy.ColumnMappings.Add("MUL Invoice number", "MUL_Invoice_number");
                            sqlBulkCopy.ColumnMappings.Add("MUL Invoice Date", "MUL_Invoice_Date");
                            sqlBulkCopy.ColumnMappings.Add("GRN Received Date", "GRN_Received_Date");
                            sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRN_Date");
                            sqlBulkCopy.ColumnMappings.Add("GRN number", "GRN_number");
                            sqlBulkCopy.ColumnMappings.Add("Finance Control number", "Finance_Control_number");
                            sqlBulkCopy.ColumnMappings.Add("Dealer Name", "Dealer_Name");
                            sqlBulkCopy.ColumnMappings.Add(" Location Description", "Location_Description");
                            sqlBulkCopy.ColumnMappings.Add(" MUL defined Area code", "MUL_defined_Area_code");
                            sqlBulkCopy.ColumnMappings.Add("Outlet code", "Outlet_code");
                            sqlBulkCopy.ColumnMappings.Add("City code", "City_code");
                            sqlBulkCopy.ColumnMappings.Add("Alloted number", "Alloted_number");
                            sqlBulkCopy.ColumnMappings.Add("Delivery Note number", "Delivery_Note_number");
                            sqlBulkCopy.ColumnMappings.Add("Available Location code", "Available_Location_code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice number", "Invoice_number");
                            sqlBulkCopy.ColumnMappings.Add("Truck Number", "Truck_Number");
                            sqlBulkCopy.ColumnMappings.Add("Mode of Transport", "Mode_of_Transport");
                            sqlBulkCopy.ColumnMappings.Add("Financier Name", "Financier_Name");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
                            sqlBulkCopy.ColumnMappings.Add("CGST Amount", "CGST_Amount");
                            sqlBulkCopy.ColumnMappings.Add("SGST Amount", "SGST_Amount");
                            sqlBulkCopy.ColumnMappings.Add("IGST Amount", "IGST_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Cess Amount", "Cess_Amount");
                            sqlBulkCopy.ColumnMappings.Add("GST No. of Plant", "GST_No_of_Plant");
                            sqlBulkCopy.ColumnMappings.Add("State", "State_Name");
                            sqlBulkCopy.ColumnMappings.Add("CESS Rate", "CESS_Rate");
                            sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("Net Basic", "Net_Basic");
                            sqlBulkCopy.ColumnMappings.Add("Transport Amount", "Transport_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Service Charges", "Service_Charges");
                            sqlBulkCopy.ColumnMappings.Add("Subtotal(Services)", "Subtotal_Services");
                            sqlBulkCopy.ColumnMappings.Add("CGST Service", "CGST_Service");
                            sqlBulkCopy.ColumnMappings.Add("SGST Service", "SGST_Service");
                            sqlBulkCopy.ColumnMappings.Add("IGST Service", "IGST_Service");
                            sqlBulkCopy.ColumnMappings.Add("Cess Service", "Cess_Service");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amount", "PE1");
                            sqlBulkCopy.ColumnMappings.Add("SAP Invoice Number", "PE2");
                            sqlBulkCopy.ColumnMappings.Add("SAP Fin Control Number", "PE3");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Type", "PE4");
                            sqlBulkCopy.ColumnMappings.Add("DRF Amount", "PE5");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "DMS Counter Sale")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[30] { new DataColumn("Location", typeof(string)),
                    new DataColumn("Srl",typeof(string)),
                    new DataColumn("Bill Number/ Ref Number", typeof(string)),
                    new DataColumn("Bill Date",typeof(DateTime)),
                    new DataColumn("Payment Mode", typeof(string)),
                    new DataColumn("Recipt No",typeof(string)),
                    new DataColumn("MBill Date", typeof(DateTime)),
                    new DataColumn("MBill Num",typeof(string)),
                    new DataColumn("Order Type", typeof(string)),
                    new DataColumn("Party Code", typeof(string)),
                    new DataColumn("Name",typeof(string )),
                    new DataColumn("Segment Name", typeof(string)),
                    new DataColumn("Place Of Supply",typeof(string)),
                    new DataColumn("GST Number", typeof(string)),
                    new DataColumn("PAN",typeof(string)),
                    new DataColumn("VIN", typeof(string)),
                    new DataColumn("HSN Number",typeof(string)),
                    new DataColumn("SAC Number", typeof(string)),
                    new DataColumn("Bill Quantity", typeof(string)),
                    new DataColumn("Part Amount", typeof(string)),
                    new DataColumn("Discount Amount",typeof(string )),
                    new DataColumn("CGS %", typeof(string)),
                    new DataColumn("CGS Amt",typeof(string)),
                    new DataColumn("SGS %", typeof(string)),
                    new DataColumn("SGS Amt", typeof(string)),
                    new DataColumn("IGS %",typeof(string)),
                    new DataColumn("IGS Amt", typeof(string)),
                    new DataColumn("Charges/ Taxes Amt",typeof(string)),
                    //new DataColumn("Lab7", typeof(string)),
                    //new DataColumn("Lab8", typeof(string)),
                    //new DataColumn("CGS9", typeof(string)),
                    //new DataColumn("CGS10",typeof(string)),
                    //new DataColumn("SGS11", typeof(string)),
                    //new DataColumn("SGS12", typeof(string)),
                    //new DataColumn("IGS13",typeof(string)),
                    //new DataColumn("IGS14", typeof(string)),
                    //new DataColumn("Charges/",typeof(string )),
                    new DataColumn("Round Off Amount", typeof(string)),
                    new DataColumn("Net Bill Amount",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_counterSale";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
                            sqlBulkCopy.ColumnMappings.Add("Bill Number/ Ref Number", "BillNumber");
                            sqlBulkCopy.ColumnMappings.Add("Bill Date", "Bill_Date");
                            sqlBulkCopy.ColumnMappings.Add("Payment Mode", "Payment_Mode");
                            sqlBulkCopy.ColumnMappings.Add("Recipt No", "Recipt_No");
                            sqlBulkCopy.ColumnMappings.Add("MBill Date", "MBill_Date");
                            sqlBulkCopy.ColumnMappings.Add("MBill Num", "MBill_Num");
                            sqlBulkCopy.ColumnMappings.Add("Order Type", "Order_Type");
                            sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
                            sqlBulkCopy.ColumnMappings.Add("Name", "Name");
                            sqlBulkCopy.ColumnMappings.Add("Segment Name", "Segment");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("GST Number", "GST");
                            sqlBulkCopy.ColumnMappings.Add("PAN", "PAN");
                            sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("HSN Number", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("SAC Number", "SAC");
                            sqlBulkCopy.ColumnMappings.Add("Bill Quantity", "BillQuantity");
                            sqlBulkCopy.ColumnMappings.Add("Part Amount", "Part_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Discount Amount", "Discount_Amount");
                            sqlBulkCopy.ColumnMappings.Add("CGS %", "CGS%");
                            sqlBulkCopy.ColumnMappings.Add("CGS Amt", "CGSAmt");
                            sqlBulkCopy.ColumnMappings.Add("SGS %", "SGS%");
                            sqlBulkCopy.ColumnMappings.Add("SGS Amt", "SGSAmt");
                            sqlBulkCopy.ColumnMappings.Add("IGS %", "IGS%");
                            sqlBulkCopy.ColumnMappings.Add("IGS Amt", "IGSAmt");
                            sqlBulkCopy.ColumnMappings.Add("Charges/ Taxes Amt", "Charges_Taxes_Amt");
                            //sqlBulkCopy.ColumnMappings.Add("Lab7", "ISL_Share");
                            //sqlBulkCopy.ColumnMappings.Add("Lab8", "Dealer_Share");
                            //sqlBulkCopy.ColumnMappings.Add("CGS9", "Valid_From");
                            //sqlBulkCopy.ColumnMappings.Add("CGS10", "Valid_UPTO");
                            //sqlBulkCopy.ColumnMappings.Add("SGS11", "Offer_Description");
                            //sqlBulkCopy.ColumnMappings.Add("SGS12", "Offer_Header");
                            //sqlBulkCopy.ColumnMappings.Add("IGS13", "Offer_Type");
                            //sqlBulkCopy.ColumnMappings.Add("IGS14", "Valid_From");
                            //sqlBulkCopy.ColumnMappings.Add("Charges/", "Valid_UPTO");
                            sqlBulkCopy.ColumnMappings.Add("Round Off Amount", "Round_Off_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Net Bill Amount", "Net_Bill_Amount");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //25052024

                else if (DrpFile.SelectedItem.Text == "PMPL_IssueStock_Transfer")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[32] { new DataColumn("Trans_Location", typeof(string)),
                    new DataColumn("SrNo", typeof(string)),
                    new DataColumn("Document_No_Invoice_No",typeof(string)),
                    new DataColumn("Trans_Date", typeof(DateTime)),
                    new DataColumn("Location_Name_Pick_Ticket_No",typeof(string)),
                    new DataColumn("GST_Number", typeof(string)),
                    new DataColumn("Place_Of_Supply",typeof(string)),
                    new DataColumn("Party_Segment", typeof(string)),
                    new DataColumn("Payment_Mode", typeof(string)),
                    new DataColumn("Part_Category",typeof(string )),
                    new DataColumn("Segment", typeof(string)),
                    new DataColumn("Place Of Supply",typeof(string)),
                    new DataColumn("Srl", typeof(string)),
                    new DataColumn("Part_No",typeof(string)),
                    new DataColumn("trans_Description", typeof(string)),
                    new DataColumn("Batch",typeof(string)),
                    new DataColumn("HSN_Code", typeof(string)),
                    new DataColumn("SAC", typeof(string)),
                    new DataColumn("CGS",typeof(string )),
                    new DataColumn("CGS_Amt", typeof(string)),
                    new DataColumn("SGS",typeof(string)),
                    new DataColumn("SGS_Amt", typeof(string)),
                    new DataColumn("IGS", typeof(string)),
                    new DataColumn("IGS_Amt",typeof(string)),
                    new DataColumn("Total_Stock_tax", typeof(string)),
                    new DataColumn("Transfer_Price",typeof(string)),
                    new DataColumn("Requested_Quantity", typeof(string)),
                    new DataColumn("Issued_Quantity",typeof(string)),
                    new DataColumn("Part_Amount",typeof(string)),
                    new DataColumn("Part_Discount", typeof(string)),
                    new DataColumn("trans_Value",typeof(string)),
                    new DataColumn("Scan_Quantity",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_IssueStock_Transfer";
                            sqlBulkCopy.ColumnMappings.Add("Trans_Location", "Trans_Location");
                            sqlBulkCopy.ColumnMappings.Add("SrNo", "SrNo");
                            sqlBulkCopy.ColumnMappings.Add("Document_No_Invoice_No", "Document_No_Invoice_No");
                            sqlBulkCopy.ColumnMappings.Add("Trans_Date", "Trans_Date");
                            sqlBulkCopy.ColumnMappings.Add("Location_Name_Pick_Ticket_No", "Location_Name_Pick_Ticket_No");
                            sqlBulkCopy.ColumnMappings.Add("GST_Number", "GST_Number");
                            sqlBulkCopy.ColumnMappings.Add("Place_Of_Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("Party_Segment", "Party_Segment");
                            sqlBulkCopy.ColumnMappings.Add("Payment_Mode", "Payment_Mode");
                            sqlBulkCopy.ColumnMappings.Add("Part_Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
                            sqlBulkCopy.ColumnMappings.Add("Part_No", "Part_No");
                            sqlBulkCopy.ColumnMappings.Add("trans_Description", "trans_Description");
                            sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
                            sqlBulkCopy.ColumnMappings.Add("HSN_Code", "HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
                            sqlBulkCopy.ColumnMappings.Add("CGS", "CGS");
                            sqlBulkCopy.ColumnMappings.Add("CGS_Amt", "CGS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("SGS", "SGS");
                            sqlBulkCopy.ColumnMappings.Add("SGS_Amt", "SGS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("IGS", "IGS");
                            sqlBulkCopy.ColumnMappings.Add("IGS_Amt", "IGS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Total_Stock_tax", "Total_Stock_tax");
                            sqlBulkCopy.ColumnMappings.Add("Transfer_Price", "Transfer_Price");
                            sqlBulkCopy.ColumnMappings.Add("Requested_Quantity", "Requested_Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Issued_Quantity", "Issued_Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Part_Amount", "Part_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Part_Discount", "Part_Discount");
                            sqlBulkCopy.ColumnMappings.Add("trans_Value", "trans_Value");
                            sqlBulkCopy.ColumnMappings.Add("Scan_Quantity", "Scan_Quantity");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //

                else if (DrpFile.SelectedItem.Text == "PMPL_IssueCounter_Salnvoice")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[30] { new DataColumn("Trans_Location", typeof(string)),
                    new DataColumn("SrNo", typeof(string)),
                    new DataColumn("Document_No_Invoice_No",typeof(string)),
                    new DataColumn("trans_Date", typeof(DateTime)),
                    new DataColumn("Party_Name_Cust_Ref_No",typeof(string)),
                    new DataColumn("GST_Number", typeof(string)),
                    new DataColumn("Place_Of_Supply",typeof(string)),
                    new DataColumn("Party_Segment", typeof(string)),
                    new DataColumn("Payment_Mode", typeof(string)),
                    new DataColumn("Part_Category",typeof(string )),
                    new DataColumn("Srl", typeof(string)),
                    new DataColumn("Part_No",typeof(string)),
                    new DataColumn("trans_Description", typeof(string)),
                    new DataColumn("Batch",typeof(string)),
                    new DataColumn("HSN_Code", typeof(string)),
                    new DataColumn("SAC", typeof(string)),
                    new DataColumn("CGS",typeof(string )),
                    new DataColumn("CGS_Amt", typeof(string)),
                    new DataColumn("SGS",typeof(string)),
                    new DataColumn("SGS_Amt", typeof(string)),
                    new DataColumn("IGS", typeof(string)),
                    new DataColumn("IGS_Amt",typeof(string)),
                    new DataColumn("Total_tax", typeof(string)),
                    new DataColumn("Selling_Price",typeof(string)),
                    new DataColumn("Requested_Quantity", typeof(string)),
                    new DataColumn("Issued_Quantity",typeof(string)),
                    new DataColumn("Part_Amount",typeof(string)),
                    new DataColumn("Part_Discount", typeof(string)),
                    new DataColumn("trans_Value",typeof(string)),
                    new DataColumn("Scan_Quantity",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_IssueCounter_Salnvoice";
                            sqlBulkCopy.ColumnMappings.Add("trans_Location", "trans_Location");
                            sqlBulkCopy.ColumnMappings.Add("SrNo", "SrNo");
                            sqlBulkCopy.ColumnMappings.Add("Document_No_Invoice_No", "Document_No_Invoice_No");
                            sqlBulkCopy.ColumnMappings.Add("trans_Date", "trans_Date");
                            sqlBulkCopy.ColumnMappings.Add("Party_Name_Cust_Ref_No", "Party_Name_Cust_Ref_No");
                            sqlBulkCopy.ColumnMappings.Add("GST_Number", "GST_Number");
                            sqlBulkCopy.ColumnMappings.Add("Place_Of_Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("Party_Segment", "Party_Segment");
                            sqlBulkCopy.ColumnMappings.Add("Payment_Mode", "Payment_Mode");
                            sqlBulkCopy.ColumnMappings.Add("Part_Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
                            sqlBulkCopy.ColumnMappings.Add("Part_No", "Part_No");
                            sqlBulkCopy.ColumnMappings.Add("teans_Description", "teans_Description");
                            sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
                            sqlBulkCopy.ColumnMappings.Add("HSN_Code", "HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
                            sqlBulkCopy.ColumnMappings.Add("CGS", "CGS");
                            sqlBulkCopy.ColumnMappings.Add("CGS_Amt", "CGS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("SGS", "SGS");
                            sqlBulkCopy.ColumnMappings.Add("SGS_Amt", "SGS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("IGS", "IGS");
                            sqlBulkCopy.ColumnMappings.Add("IGS_Amt", "IGS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Total_tax", "Total_tax");
                            sqlBulkCopy.ColumnMappings.Add("Selling_Price", "Selling_Price");
                            sqlBulkCopy.ColumnMappings.Add("Requested_Quantity", "Requested_Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Issued_Quantity", "Issued_Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Part_Amount", "Part_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Part_Discount", "Part_Discount");
                            sqlBulkCopy.ColumnMappings.Add("trans_Value", "trans_Value");
                            sqlBulkCopy.ColumnMappings.Add("Scan_Quantity", "Scan_Quantity");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //25052024

                else if (DrpFile.SelectedItem.Text == "DMS Workshop Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn("Srl no", typeof(string)),
                    new DataColumn(" Dealer Name",typeof(string)),
                    new DataColumn(" Dealer City", typeof(string)),
                    new DataColumn(" Location",typeof(string)),
                    new DataColumn(" group_by", typeof(string)),
                    new DataColumn(" Bill No",typeof(string)),
                    new DataColumn(" MCP No", typeof(string)),
                    new DataColumn(" Ins Claim Number", typeof(string)),
                    new DataColumn(" Ins Claim Date",typeof(DateTime)),
                    new DataColumn(" Bill Date",typeof(DateTime)),
                    new DataColumn(" Job Card No", typeof(string)),
                    new DataColumn(" Service Type",typeof(string)),
                    new DataColumn(" Registration No", typeof(string)),
                    new DataColumn(" Customer ID", typeof(string)),
                    new DataColumn(" Party Name", typeof(string)),
                    new DataColumn(" GST Num",typeof(string )),
                    new DataColumn(" Place of supply", typeof(string)),
                    new DataColumn(" Parts basic Amount",typeof(string)),
                    new DataColumn("Parts Discount", typeof(string)),
                    new DataColumn(" Parts charges",typeof(string)),
                    new DataColumn(" Labour Basic Amt", typeof(string)),
                    new DataColumn(" Labour Discount",typeof(string)),
                    new DataColumn(" Labour charges", typeof(string)),
                    new DataColumn(" Round off Amt", typeof(string)),
                    new DataColumn(" Bill Amt",typeof(string )),
                    new DataColumn(" Salvage", typeof(string)),
                    new DataColumn(" Deductible",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_Workshopimport";
                            sqlBulkCopy.ColumnMappings.Add("Srl no", "Srl");
                            sqlBulkCopy.ColumnMappings.Add(" Dealer Name", "DealerName");
                            sqlBulkCopy.ColumnMappings.Add(" Dealer City", "DealerCity");
                            sqlBulkCopy.ColumnMappings.Add(" Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add(" group_By", "GroupBy");
                            sqlBulkCopy.ColumnMappings.Add(" Bill No", "Bill_No");
                            sqlBulkCopy.ColumnMappings.Add(" MCP No", "MCP_No");
                            sqlBulkCopy.ColumnMappings.Add(" Ins Claim Number", "InsClaimNo");
                            sqlBulkCopy.ColumnMappings.Add(" Ins Claim Date", "InsClaimDate");
                            sqlBulkCopy.ColumnMappings.Add(" Bill Date", "Bill_Date");
                            sqlBulkCopy.ColumnMappings.Add(" Job Card No", "Job_Card_No");
                            sqlBulkCopy.ColumnMappings.Add(" Service Type", "Service_Type");
                            sqlBulkCopy.ColumnMappings.Add(" Registration No", "Registration_No");
                            sqlBulkCopy.ColumnMappings.Add(" Customer ID", "Customer_ID");
                            sqlBulkCopy.ColumnMappings.Add(" Party Name", "Party_Name");
                            sqlBulkCopy.ColumnMappings.Add(" GST Num", "GSTIN_No");
                            sqlBulkCopy.ColumnMappings.Add(" Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add(" Parts basic Amount", "Part_Basic");
                            sqlBulkCopy.ColumnMappings.Add("Parts Discount", "Part_Discount");
                            sqlBulkCopy.ColumnMappings.Add(" Parts charges", "Part_Charges");
                            sqlBulkCopy.ColumnMappings.Add(" Labour Basic Amt", "Labour_Basic");
                            sqlBulkCopy.ColumnMappings.Add(" Labour Discount", "Labour_Discount");
                            sqlBulkCopy.ColumnMappings.Add(" Labour charges", "Labour_Charges");
                            sqlBulkCopy.ColumnMappings.Add(" Round off Amt", "Round_off_Amount");
                            sqlBulkCopy.ColumnMappings.Add(" Bill Amt", "Bill_Amount");
                            sqlBulkCopy.ColumnMappings.Add(" Salvage", "Salvage");
                            sqlBulkCopy.ColumnMappings.Add(" Deductible", "Deducant");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //TATA D upload

                

                //hs
                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Sales")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[38] { new DataColumn("PARENT_GROUP", typeof(string)),

                    new DataColumn("DEALER_MAP_CD",typeof(string)),
                    new DataColumn("LOC_CD",typeof(string)),
                    new DataColumn("COMP_FA",typeof(string)),
                    new DataColumn("MUL_DEALER_CD",typeof(string)),
                    new DataColumn("OUTLET_CD",typeof(string)),
                    new DataColumn("TRANS_TYPE",typeof(string)),
                    new DataColumn("AX_FLAG",typeof(string)),
                    new DataColumn("Invoice_Date",typeof(DateTime)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Order_No", typeof(string)),
                    new DataColumn("Order_Dt", typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Narration", typeof(string)),
                    new DataColumn("Invoice Status",typeof(string)),
                    new DataColumn("Chassis_No", typeof(string)),
                    new DataColumn("LOB", typeof(string)),
                    new DataColumn("VC_No", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("SALES_Ledger_name", typeof(string)),
                    new DataColumn("Salesperson_Name", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("PAN", typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("Output GST Cess", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("Concession", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("GST Cess Classification", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
                            sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
                            sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
                            sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
                            sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
                            sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
                            sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
                            sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Order_Dt", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Chassis_No", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("LOB", "MODEL_CD");
                            sqlBulkCopy.ColumnMappings.Add("VC_No", "VARIANT_CD");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PLACE_OF_SUPPLY");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("SALES_Ledger_name", "EXECUTIVE");
                            sqlBulkCopy.ColumnMappings.Add("Salesperson_Name", "TEAM_HEAD");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("PAN", "GE10");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Output GST Cess", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amount", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amount", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amount", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("Concession", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("GST Cess Classification", "GE14");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                //sales

                //CI
                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_OTC_Details")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[26] { new DataColumn("PARENT_GROUP", typeof(string)),

                    new DataColumn("DEALER_MAP_CD",typeof(string)),
                    new DataColumn("LOC_CD",typeof(string)),
                    new DataColumn("COMP_FA",typeof(string)),
                    new DataColumn("MUL_DEALER_CD",typeof(string)),
                    new DataColumn("OUTLET_CD",typeof(string)),
                    new DataColumn("TRANS_TYPE",typeof(string)),
                    new DataColumn("AX_FLAG",typeof(string)),
                    new DataColumn("Invoice_Date",typeof(DateTime)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Order_No", typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice_Status",typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("Net_Amount", typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
                            sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
                            sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
                            sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
                            sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
                            sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
                            sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
                            sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PLACE_OF_SUPPLY");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "BASIC_PRICE");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");


                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                //CI

                //WI
                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_JOB_Card_Details")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[30] { new DataColumn("PARENT_GROUP", typeof(string)),

                    new DataColumn("DEALER_MAP_CD",typeof(string)),
                    new DataColumn("LOC_CD",typeof(string)),
                    new DataColumn("COMP_FA",typeof(string)),
                    new DataColumn("MUL_DEALER_CD",typeof(string)),
                    new DataColumn("OUTLET_CD",typeof(string)),
                    new DataColumn("TRANS_TYPE",typeof(string)),
                    new DataColumn("AX_FLAG",typeof(string)),
                    new DataColumn("Invoice_Date",typeof(DateTime)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Job Card_No", typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice_Status",typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN Code", typeof(string)),
                    new DataColumn("Mode_Of_Payment", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("Net_Amount", typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("CGST Assessible Amt", typeof(string)),
                    new DataColumn("SGST Assessible Amt", typeof(string)),
                    new DataColumn("IGST Assessible Amt", typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
                            sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
                            sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
                            sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
                            sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
                            sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
                            sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
                            sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Job Card_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PLACE_OF_SUPPLY");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_NO");
                            sqlBulkCopy.ColumnMappings.Add("Mode_Of_Payment", "PAYMENT_MODE");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "BASIC_PRICE");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amt", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amt", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amt", "GE8");


                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //WI

                //PP
                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Part_Purchase")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[14] { new DataColumn("PARENT_GROUP", typeof(string)),

                    //new DataColumn("DEALER_MAP_CD",typeof(string)),
                    //new DataColumn("LOC_CD",typeof(string)),
                    //new DataColumn("COMP_FA",typeof(string)),
                    //new DataColumn("MUL_DEALER_CD",typeof(string)),
                    //new DataColumn("OUTLET_CD",typeof(string)),
                    //new DataColumn("TRANS_TYPE",typeof(string)),
                    //new DataColumn("AX_FLAG",typeof(string)),

                    new DataColumn("Invoice_Date",typeof(DateTime)),
                    new DataColumn("Invoice",typeof(string)),
                    new DataColumn("Order #",typeof(string)),
                    new DataColumn("Purchase_Order_Date",typeof(string)),
                    new DataColumn("Qty", typeof(string)),
                    new DataColumn("Vendor Name", typeof(string)),

                    new DataColumn("Division Name", typeof(string)),
                    new DataColumn("Net Amount", typeof(string)),
                    new DataColumn("Input CGST", typeof(string)),
                    new DataColumn("Input SGST", typeof(string)),
                    new DataColumn("Input IGST", typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("GST Invoice", typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
                            //sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
                            //sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
                            //sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
                            //sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
                            //sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
                            //sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
                            //sqlBulkCopy.ColumnMappings.Add("TRANS_TYPE", "TRANS_TYPE");
                            //sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order #", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Purchase_Order_Date", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Qty", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Division Name", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Net Amount", "BASIC_PRICE");
                            // Discount not coming in case of PP
                            sqlBulkCopy.ColumnMappings.Add("Net Amount", "TAXABLE_VALUE");
                            //coming from Header
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");

                            sqlBulkCopy.ColumnMappings.Add("Vendor Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Input CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Input SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Input IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("GST Invoice #", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
                           

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 'LLP',OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'PP',AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set MUL_DEALER_CD = 'PMIDSR',LOC_CD = 'IND' where AX_FLAG is null and trans_type = 'PP' and (TRANS_SEGMENT like '%Indore%' or TRANS_SEGMENT like 'PREM MOTORS INDIA LLP' or  TRANS_SEGMENT like 'ANUPAM MOTORS-100B190')");
                            db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set MUL_DEALER_CD = 'PMBPSR',LOC_CD = 'BHP' where AX_FLAG is null and trans_type = 'PP' and TRANS_SEGMENT like '100B930-Sv&Pa-Bhopal-PreMll'");


                            db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set PAYMENT_FOR = 'SGR',replace(BASIC_PRICE,'Rs.','') where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set GE6 = (GE1+GE2+GE3)/TAXABLE_VALUE*100 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans_PMLP set CUST_ID = substring(GST_NO,1,2) + loc_cd where AX_FLAG is null");
                            

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                //PP

                //customer
                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Customer")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[16] { new DataColumn("PARENT_GROUP", typeof(string)),

                    new DataColumn("DEALER_MAP_CD",typeof(string)),
                    new DataColumn("LOC_CD",typeof(string)),
                    new DataColumn("COMP_FA",typeof(string)),
                    new DataColumn("MUL_DEALER_CD",typeof(string)),
                    new DataColumn("OUTLET_CD",typeof(string)),
                    new DataColumn("AX_FLAG",typeof(string)),
                    new DataColumn("Customer_Code",typeof(string)),
                    new DataColumn("Customer_Name",typeof(string)),
                    new DataColumn("Addr_L_1", typeof(string)),
                    new DataColumn("Addr_L_2", typeof(string)),
                    new DataColumn("Pin_Code", typeof(string)),
                    new DataColumn("City", typeof(string)),
                    new DataColumn("Phone",typeof(string)),
                    new DataColumn("Email", typeof(string)),
                    new DataColumn("State", typeof(string)),
                   

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans_customer";
                            sqlBulkCopy.ColumnMappings.Add("PARENT_GROUP", "PARENT_GROUP");
                            sqlBulkCopy.ColumnMappings.Add("DEALER_MAP_CD", "DEALER_MAP_CD");
                            sqlBulkCopy.ColumnMappings.Add("LOC_CD", "LOC_CD");
                            sqlBulkCopy.ColumnMappings.Add("COMP_FA", "COMP_FA");
                            sqlBulkCopy.ColumnMappings.Add("MUL_DEALER_CD", "MUL_DEALER_CD");
                            sqlBulkCopy.ColumnMappings.Add("OUTLET_CD", "OUTLET_CD");
                            sqlBulkCopy.ColumnMappings.Add("AX_FLAG", "AX_FLAG");
                            sqlBulkCopy.ColumnMappings.Add("Customer_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("Customer_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Addr_L_1", "RES_ADDRESS1");
                            sqlBulkCopy.ColumnMappings.Add("Addr_L_2", "RES_ADDRESS2");
                            sqlBulkCopy.ColumnMappings.Add("Pin_Code", "RES_PIN_CD");
                            sqlBulkCopy.ColumnMappings.Add("City", "RES_CITY");
                            sqlBulkCopy.ColumnMappings.Add("Phone", "MOBILE2");
                            sqlBulkCopy.ColumnMappings.Add("Email", "EMAIL_ID");
                            sqlBulkCopy.ColumnMappings.Add("State", "STATE");
                            

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                //customer

                //TATA D upload

                // HSN Register

                else if (DrpFile.SelectedItem.Text == "DMS HSN Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[26] {  new DataColumn("INVOICE NUM",typeof(string)),
                    new DataColumn("INVOICE DATE", typeof(DateTime)),
                    new DataColumn("Place of Supply",typeof(string)),
                    new DataColumn("Name of Customer", typeof(string)),
                    new DataColumn("Goods/Service",typeof(string)),
                    new DataColumn("Reverse Charges", typeof(string)),
                    new DataColumn("Invoice Type", typeof(string)),
                    new DataColumn("GST NUM", typeof(string)),
                    new DataColumn("Part Labor Code",typeof(string )),
                    new DataColumn("HSN/SAC CODE", typeof(string)),
                    new DataColumn("PAN",typeof(string)),
                    new DataColumn("UQC", typeof(string)),
                    new DataColumn("Quantity",typeof(string)),
                    new DataColumn("Total Invoice Value", typeof(string)),
                    new DataColumn("TAXABLE VALUE",typeof(string)),
                    new DataColumn("IGST RATE", typeof(string)),
                    new DataColumn("IGST AMT", typeof(string)),
                    new DataColumn("CGST RATE",typeof(string )),
                    new DataColumn("CGST AMT", typeof(string)),
                    new DataColumn("SGST RATE",typeof(string)),
                    new DataColumn("SGST AMT", typeof(string)),
                    new DataColumn("Kerala Flood Cess Rate", typeof(string)),
                    new DataColumn("Kerala Flood Cess Amount",typeof(string )),
                    new DataColumn("TCS Rate", typeof(string)),
                    new DataColumn("TCS Amount",typeof(string)),
                    new DataColumn("Gross Amount",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_HSNimport";
                            //sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("INVOICE NUM", "INVOICE_NUM");
                            sqlBulkCopy.ColumnMappings.Add("INVOICE DATE", "INVOICE_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PlaceofSupply");
                            sqlBulkCopy.ColumnMappings.Add("Name of Customer", "NameofCustomer");
                            sqlBulkCopy.ColumnMappings.Add("Goods/Service", "Goods_Service");
                            sqlBulkCopy.ColumnMappings.Add("Reverse Charges", "Reverse_Charges");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Type", "Invoice_Type");
                            sqlBulkCopy.ColumnMappings.Add("GST NUM", "GST_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Part Labor Code", "Part_Labor_Code");
                            sqlBulkCopy.ColumnMappings.Add("HSN/SAC CODE", "HSN_SAC_CODE");
                            sqlBulkCopy.ColumnMappings.Add("PAN", "PAN");
                            sqlBulkCopy.ColumnMappings.Add("UQC", "UQC");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
                            sqlBulkCopy.ColumnMappings.Add("TAXABLE VALUE", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("IGST RATE", "IGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("IGST AMT", "IGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("CGST RATE", "CGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("CGST AMT", "CGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("SGST RATE", "SGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("SGST AMT", "SGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Rate", "Kerala_Flood_Cess_Rate");
                            sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Amount", "Kerala_Flood_Cess_Amount");
                            sqlBulkCopy.ColumnMappings.Add("TCS Rate", "TCS_Rate");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Gross Amount", "Gross_Amount");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                //DDPM
                else if (DrpFile.SelectedItem.Text == "DDPM_DMS Purchase Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[49] { new DataColumn(" Variant code", typeof(string)),
                    new DataColumn(" Variant Description", typeof(string)),
                    new DataColumn(" Chassis number",typeof(string)),
                    new DataColumn(" Engine number", typeof(string)),
                    new DataColumn("Key number",typeof(string)),
                    new DataColumn("Color code", typeof(string)),
                    new DataColumn("Color Description",typeof(string)),
                    new DataColumn(" Purchase Price", typeof(string)),
                    new DataColumn("SPOT Discount",typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("Tax On Vehicle", typeof(string)),
                    new DataColumn("Tax On Accessories",typeof(string )),
                    new DataColumn("Vehicle In Transit/Received", typeof(string)),
                    new DataColumn("MUL Invoice number",typeof(string)),
                    new DataColumn("MUL Invoice Date", typeof(DateTime)),
                    new DataColumn("GRN Received Date",typeof(DateTime)),
                    new DataColumn("GRN Date", typeof(DateTime)),
                    new DataColumn("GRN number",typeof(string)),
                    new DataColumn("Finance Control number", typeof(string)),
                    new DataColumn("Dealer Name", typeof(string)),
                    new DataColumn(" Location Description",typeof(string )),
                    new DataColumn(" MUL defined Area code", typeof(string)),
                    new DataColumn("Outlet code",typeof(string)),
                    new DataColumn("City code", typeof(string)),
                    new DataColumn("Alloted number", typeof(string)),
                    new DataColumn("Delivery Note number",typeof(string)),
                    new DataColumn("Available Location code", typeof(string)),
                    new DataColumn("Invoice number",typeof(string)),
                    new DataColumn("Truck Number", typeof(string)),
                    new DataColumn("Mode of Transport", typeof(string)),
                    new DataColumn("Financier Name",typeof(string )),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("Taxable Value",typeof(string)),
                    new DataColumn("CGST Amount", typeof(string)),
                    new DataColumn("SGST Amount", typeof(string)),
                    new DataColumn("IGST Amount", typeof(string)),
                    new DataColumn("Cess Amount",typeof(string )),
                    new DataColumn("GST No. of Plant", typeof(string)),
                    new DataColumn("State",typeof(string)),
                    new DataColumn("CESS Rate", typeof(string)),
                    new DataColumn("VIN", typeof(string)),
                    new DataColumn("Net Basic",typeof(string)),
                    new DataColumn("Transport Amount", typeof(string)),
                    new DataColumn("Service Charges",typeof(string)),
                    new DataColumn("Subtotal(Services)", typeof(string)),
                    new DataColumn("CGST Service", typeof(string)),
                    new DataColumn("SGST Service",typeof(string )),
                    new DataColumn("IGST Service", typeof(string)),
                    new DataColumn("Cess Service", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_Purchaseimport";
                            sqlBulkCopy.ColumnMappings.Add(" Variant code", "Variant_code");
                            sqlBulkCopy.ColumnMappings.Add(" Variant Description", "Variant_Description");
                            sqlBulkCopy.ColumnMappings.Add(" Chassis number", "Chassis_number");
                            sqlBulkCopy.ColumnMappings.Add(" Engine number", "Engine_number");
                            sqlBulkCopy.ColumnMappings.Add("Key number", "Key_number");
                            sqlBulkCopy.ColumnMappings.Add("Color code", "Color_code");
                            sqlBulkCopy.ColumnMappings.Add("Color Description", "Color_Description");
                            sqlBulkCopy.ColumnMappings.Add(" Purchase Price", "Purchase_Price");
                            sqlBulkCopy.ColumnMappings.Add("SPOT Discount", "SPOT_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount");
                            sqlBulkCopy.ColumnMappings.Add("Tax On Vehicle", "Tax_On_Vehicle");
                            sqlBulkCopy.ColumnMappings.Add("Tax On Accessories", "Tax_On_Accessories");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle In Transit/Received", "Vehicle_In_Transit_Received");
                            sqlBulkCopy.ColumnMappings.Add("MUL Invoice number", "MUL_Invoice_number");
                            sqlBulkCopy.ColumnMappings.Add("MUL Invoice Date", "MUL_Invoice_Date");
                            sqlBulkCopy.ColumnMappings.Add("GRN Received Date", "GRN_Received_Date");
                            sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRN_Date");
                            sqlBulkCopy.ColumnMappings.Add("GRN number", "GRN_number");
                            sqlBulkCopy.ColumnMappings.Add("Finance Control number", "Finance_Control_number");
                            sqlBulkCopy.ColumnMappings.Add("Dealer Name", "Dealer_Name");
                            sqlBulkCopy.ColumnMappings.Add(" Location Description", "Location_Description");
                            sqlBulkCopy.ColumnMappings.Add(" MUL defined Area code", "MUL_defined_Area_code");
                            sqlBulkCopy.ColumnMappings.Add("Outlet code", "Outlet_code");
                            sqlBulkCopy.ColumnMappings.Add("City code", "City_code");
                            sqlBulkCopy.ColumnMappings.Add("Alloted number", "Alloted_number");
                            sqlBulkCopy.ColumnMappings.Add("Delivery Note number", "Delivery_Note_number");
                            sqlBulkCopy.ColumnMappings.Add("Available Location code", "Available_Location_code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice number", "Invoice_number");
                            sqlBulkCopy.ColumnMappings.Add("Truck Number", "Truck_Number");
                            sqlBulkCopy.ColumnMappings.Add("Mode of Transport", "Mode_of_Transport");
                            sqlBulkCopy.ColumnMappings.Add("Financier Name", "Financier_Name");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
                            sqlBulkCopy.ColumnMappings.Add("CGST Amount", "CGST_Amount");
                            sqlBulkCopy.ColumnMappings.Add("SGST Amount", "SGST_Amount");
                            sqlBulkCopy.ColumnMappings.Add("IGST Amount", "IGST_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Cess Amount", "Cess_Amount");
                            sqlBulkCopy.ColumnMappings.Add("GST No. of Plant", "GST_No_of_Plant");
                            sqlBulkCopy.ColumnMappings.Add("State", "State_Name");
                            sqlBulkCopy.ColumnMappings.Add("CESS Rate", "CESS_Rate");
                            sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("Net Basic", "Net_Basic");
                            sqlBulkCopy.ColumnMappings.Add("Transport Amount", "Transport_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Service Charges", "Service_Charges");
                            sqlBulkCopy.ColumnMappings.Add("Subtotal(Services)", "Subtotal_Services");
                            sqlBulkCopy.ColumnMappings.Add("CGST Service", "CGST_Service");
                            sqlBulkCopy.ColumnMappings.Add("SGST Service", "SGST_Service");
                            sqlBulkCopy.ColumnMappings.Add("IGST Service", "IGST_Service");
                            sqlBulkCopy.ColumnMappings.Add("Cess Service", "Cess_Service");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                if (DrpFile.SelectedItem.Text == "DDPM_DMS Sale Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[116] {
                new DataColumn("Outlet1",typeof(string)),
                new DataColumn("Location_Code",typeof(string)),
                new DataColumn("Sale_TYPE",typeof(string)),
                new DataColumn("Status",typeof(string)),
                new DataColumn("Inv_No",typeof(string)),
                new DataColumn("Inv_dt",typeof(DateTime)),
                new DataColumn("CANCEL_No",typeof(string)),
                new DataColumn("CANCEL_DATE",typeof(DateTime)),
                new DataColumn("Del_DT",typeof(DateTime)),
                new DataColumn("Prom_Delv._Date",typeof(DateTime)),
                new DataColumn("Model",typeof(string)),
                new DataColumn("Fuel_Type",typeof(string)),
                new DataColumn("Variant_cd",typeof(string)),
                new DataColumn("Variant_DESC",typeof(string)),
                new DataColumn("Clr_cd",typeof(string)),
                new DataColumn("Clr_DESC",typeof(string)),
                new DataColumn("Chassis",typeof(string)),
                new DataColumn("Engine",typeof(string)),
                new DataColumn("MUL_INV_No",typeof(string)),
                new DataColumn("Mul_Inv_Dt",typeof(DateTime)),
                new DataColumn("Customer_id",typeof(string)),
                new DataColumn("Salutation",typeof(string)),
                new DataColumn("Customer_Name",typeof(string)),
                new DataColumn("ADD1",typeof(string)),
                new DataColumn("ADD2",typeof(string)),
                new DataColumn("ADD3",typeof(string)),
                new DataColumn("City",typeof(string)),
                new DataColumn("Pincode",typeof(string)),
                new DataColumn("Pin_DESC",typeof(string)),
                new DataColumn("Team_Lead",typeof(string)),
                new DataColumn("DSE",typeof(string)),
                new DataColumn("DSA",typeof(string)),
                new DataColumn("Hypo",typeof(string)),
                new DataColumn("Hyp_Address",typeof(string)),
                new DataColumn("Hyp_Amount",typeof(string)),
                new DataColumn("Reg_No",typeof(string)),
                new DataColumn("EW_Type",typeof(string)),
                new DataColumn("STD_code",typeof(string)),
                new DataColumn("Res_Phone",typeof(string)),
                new DataColumn("STD_Code_comp",typeof(string)),
                new DataColumn("OFF_Phone",typeof(string)),
                new DataColumn("Mobile1",typeof(string)),
                new DataColumn("Mobile2",typeof(string)),
                new DataColumn("E-mail_Id",typeof(string)),
                new DataColumn("Basic_Price",typeof(string)),
                new DataColumn("CESS On Vehicle",typeof(string)),
                new DataColumn("Central GST",typeof(string)),
                new DataColumn("Discount for Corp/Institutional Customer",typeof(string)),
                new DataColumn("Discount",typeof(string)),
                new DataColumn("Exchange / Loyalty Bonus Discount",typeof(string)),
                new DataColumn("Integrated GST",typeof(string)),
                new DataColumn("State GST",typeof(string)),
                new DataColumn("ROUND_OFF",typeof(string)),
                new DataColumn("Inv_Amt",typeof(string)),
                new DataColumn("Purchase_price",typeof(string)),
                new DataColumn("PAN_No",typeof(string)),
                new DataColumn("Enquiry_No",typeof(string)),
                new DataColumn("Enq_Source",typeof(string)),
                new DataColumn("Enq_Sub-Source",typeof(string)),
                new DataColumn("Buyer_Type",typeof(string)),
                new DataColumn("TradeIn",typeof(string)),
                new DataColumn("Individual_Scheme",typeof(string)),
                new DataColumn("Corporate",typeof(string)),
                new DataColumn("ORDER_NUMBER",typeof(string)),
                new DataColumn("ORDER_DATE",typeof(DateTime)),
                new DataColumn("Allotment_DATE",typeof(DateTime)),
                new DataColumn("Area_Code",typeof(string)),
                new DataColumn("Area_Type",typeof(string)),
                new DataColumn("MGA_Sold_Amt",typeof(string)),
                new DataColumn("Evaluator_Name_MSPIN",typeof(string)),
                new DataColumn("Old_Car_Reg_Num",typeof(string)),
                new DataColumn("Old_Car_Manufacturer",typeof(string)),
                new DataColumn("Old_Car_Model_Code",typeof(string)),
                new DataColumn("Old_Car_Status",typeof(string)),
                new DataColumn("Old_Car_Owner",typeof(string)),
                new DataColumn("Old_Car_Relation",typeof(string)),
                new DataColumn("Exch_Canc_Date",typeof(DateTime)),
                new DataColumn("Exch_Canc_Reason",typeof(string)),
                new DataColumn("Reference_Type",typeof(string)),
                new DataColumn("Referred_By",typeof(string)),
                new DataColumn("Refference_No.",typeof(string)),
                new DataColumn("Ref_Vehicle_Regn_No.",typeof(string)),
                new DataColumn("Ref_Mobile_No.",typeof(string)),
                new DataColumn("MI_Name",typeof(string)),
                new DataColumn("MI_Flag",typeof(string)),
                new DataColumn("MI_Date",typeof(DateTime)),
                new DataColumn("State_Desc",typeof(string)),
                new DataColumn("District",typeof(string)),
                new DataColumn("Tehsil_Desc",typeof(string)),
                new DataColumn("Village_Desc",typeof(string)),
                new DataColumn("HSN",typeof(string)),
                new DataColumn("CUST GST NUMBER",typeof(string)),
                new DataColumn("CESS %",typeof(string)),
                new DataColumn("CGS %",typeof(string)),
                new DataColumn("SGS %",typeof(string)),
                new DataColumn("IGS %",typeof(string)),
                new DataColumn("Vin",typeof(string)),
                new DataColumn("Place of Supply",typeof(string)),
                new DataColumn("Taxable Value",typeof(string)),
                new DataColumn("Ship Address1",typeof(string)),
                new DataColumn("Ship Address2",typeof(string)),
                new DataColumn("Ship Address3",typeof(string)),
                new DataColumn("Ship City",typeof(string)),
                new DataColumn("Ship Pin",typeof(string)),
                new DataColumn("Ship State",typeof(string)),
                new DataColumn("Ship Full Name",typeof(string)),
                new DataColumn("Ship Pan",typeof(string)),
                new DataColumn("Ship Gst Num",typeof(string)),
                new DataColumn("Ship_UIN",typeof(string)),
                new DataColumn("Maruti Driving School(MDS)",typeof(string)),
                new DataColumn("Relationship",typeof(string)),
                new DataColumn("Relationship Name",typeof(string)),
                new DataColumn("TCS Amount",typeof(string)),
                new DataColumn("Enquiry Strength",typeof(string)),
                new DataColumn("Trade Discount",typeof(string)),
                new DataColumn("CCP Sale",typeof(string)),

            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_Saleimport";

                            //[OPTIONAL]: Map the Excel columns with that of the database table
                            //sqlBulkCopy.ColumnMappings.Add("ID", "ID");
                            //sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add("Outlet1", "Outlet1");
                            sqlBulkCopy.ColumnMappings.Add("Location_Code", "Location_Code");
                            sqlBulkCopy.ColumnMappings.Add("Sale_TYPE", "Sale_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("Status", "Inv_Status");
                            sqlBulkCopy.ColumnMappings.Add("Inv_No", "Inv_No");
                            sqlBulkCopy.ColumnMappings.Add("Inv_dt", "Inv_dt");
                            sqlBulkCopy.ColumnMappings.Add("CANCEL_No", "CANCEL_No");
                            sqlBulkCopy.ColumnMappings.Add("CANCEL_DATE", "CANCEL_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Del_DT", "Del_DT");
                            sqlBulkCopy.ColumnMappings.Add("Prom_Delv._Date", "Prom_Delv_Date");
                            sqlBulkCopy.ColumnMappings.Add("Model", "Model");
                            sqlBulkCopy.ColumnMappings.Add("Fuel_Type", "Fuel_Type");
                            sqlBulkCopy.ColumnMappings.Add("Variant_cd", "Variant_cd");
                            sqlBulkCopy.ColumnMappings.Add("Variant_DESC", "Variant_DESC");
                            sqlBulkCopy.ColumnMappings.Add("Clr_cd", "Clr_cd");
                            sqlBulkCopy.ColumnMappings.Add("Clr_DESC", "Clr_DESC");
                            sqlBulkCopy.ColumnMappings.Add("Chassis", "Chassis");
                            sqlBulkCopy.ColumnMappings.Add("Engine", "Engine");
                            sqlBulkCopy.ColumnMappings.Add("MUL_INV_No", "MUL_INV_No");
                            sqlBulkCopy.ColumnMappings.Add("Mul_Inv_Dt", "Mul_Inv_Dt");
                            sqlBulkCopy.ColumnMappings.Add("Customer_id", "Customer_id");
                            sqlBulkCopy.ColumnMappings.Add("Salutation", "Salutation");
                            sqlBulkCopy.ColumnMappings.Add("Customer_Name", "Customer_Name");
                            sqlBulkCopy.ColumnMappings.Add("ADD1", "ADD1");
                            sqlBulkCopy.ColumnMappings.Add("ADD2", "ADD2");
                            sqlBulkCopy.ColumnMappings.Add("ADD3", "ADD3");
                            sqlBulkCopy.ColumnMappings.Add("City", "City");
                            sqlBulkCopy.ColumnMappings.Add("Pincode", "Pincode");
                            sqlBulkCopy.ColumnMappings.Add("Pin_DESC", "Pin_DESC");
                            sqlBulkCopy.ColumnMappings.Add("Team_Lead", "Team_Lead");
                            sqlBulkCopy.ColumnMappings.Add("DSE", "DSE");
                            sqlBulkCopy.ColumnMappings.Add("DSA", "DSA");
                            sqlBulkCopy.ColumnMappings.Add("Hypo", "Hypo");
                            sqlBulkCopy.ColumnMappings.Add("Hyp_Address", "Hyp_Address");
                            sqlBulkCopy.ColumnMappings.Add("Hyp_Amount", "Hyp_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Reg_No", "Reg_No");
                            sqlBulkCopy.ColumnMappings.Add("EW_Type", "EW_Type");
                            sqlBulkCopy.ColumnMappings.Add("STD_code", "STD_code");
                            sqlBulkCopy.ColumnMappings.Add("Res_Phone", "Res_Phone");
                            sqlBulkCopy.ColumnMappings.Add("STD_Code_comp", "STD_Code_comp");
                            sqlBulkCopy.ColumnMappings.Add("OFF_Phone", "OFF_Phone");
                            sqlBulkCopy.ColumnMappings.Add("Mobile1", "Mobile1");
                            sqlBulkCopy.ColumnMappings.Add("Mobile2", "Mobile2");
                            sqlBulkCopy.ColumnMappings.Add("E-mail_Id", "E_mail_Id");
                            sqlBulkCopy.ColumnMappings.Add("Basic_Price", "Basic_Price");
                            sqlBulkCopy.ColumnMappings.Add("CESS On Vehicle", "CESS_On_Vehicle");
                            sqlBulkCopy.ColumnMappings.Add("Central GST", "Central_GST");
                            sqlBulkCopy.ColumnMappings.Add("Discount for Corp/Institutional Customer", "Discount_Corp");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Consu");
                            sqlBulkCopy.ColumnMappings.Add("Exchange / Loyalty Bonus Discount", "Exchange_Bonus_Discount");
                            sqlBulkCopy.ColumnMappings.Add("Integrated GST", "Integrated_GST");
                            sqlBulkCopy.ColumnMappings.Add("State GST", "State_GST");
                            sqlBulkCopy.ColumnMappings.Add("ROUND_OFF", "ROUND_OFF");
                            sqlBulkCopy.ColumnMappings.Add("Inv_Amt", "Inv_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Purchase_price", "Purchase_price");
                            sqlBulkCopy.ColumnMappings.Add("PAN_No", "PAN_No");
                            sqlBulkCopy.ColumnMappings.Add("Enquiry_No", "Enquiry_No");
                            sqlBulkCopy.ColumnMappings.Add("Enq_Source", "Enq_Source");
                            sqlBulkCopy.ColumnMappings.Add("Enq_Sub-Source", "Enq_Sub_Source");
                            sqlBulkCopy.ColumnMappings.Add("Buyer_Type", "Buyer_Type");
                            sqlBulkCopy.ColumnMappings.Add("TradeIn", "TradeIn");
                            sqlBulkCopy.ColumnMappings.Add("Individual_Scheme", "Individual_Scheme");
                            sqlBulkCopy.ColumnMappings.Add("Corporate", "Corporate");
                            sqlBulkCopy.ColumnMappings.Add("ORDER_NUMBER", "ORDER_NUMBER");
                            sqlBulkCopy.ColumnMappings.Add("ORDER_DATE", "ORDER_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Allotment_DATE", "Allotment_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Area_Code", "Area_Code");
                            sqlBulkCopy.ColumnMappings.Add("Area_Type", "Area_Type");
                            sqlBulkCopy.ColumnMappings.Add("MGA_Sold_Amt", "MGA_Sold_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Evaluator_Name_MSPIN", "Evaluator_Name_MSPIN");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Reg_Num", "Old_Car_Reg_Num");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Manufacturer", "Old_Car_Manufacturer");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Model_Code", "Old_Car_Model_Code");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Status", "Old_Car_Status");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Owner", "Old_Car_Owner");
                            sqlBulkCopy.ColumnMappings.Add("Old_Car_Relation", "Old_Car_Relation");
                            sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Date", "Exch_Canc_Date");
                            sqlBulkCopy.ColumnMappings.Add("Exch_Canc_Reason", "Exch_Canc_Reason");
                            sqlBulkCopy.ColumnMappings.Add("Reference_Type", "Reference_Type");
                            sqlBulkCopy.ColumnMappings.Add("Referred_By", "Referred_By");
                            sqlBulkCopy.ColumnMappings.Add("Refference_No.", "Refference_No");
                            sqlBulkCopy.ColumnMappings.Add("Ref_Vehicle_Regn_No.", "Ref_Vehicle_Regn_No");
                            sqlBulkCopy.ColumnMappings.Add("Ref_Mobile_No.", "Ref_Mobile_No");
                            sqlBulkCopy.ColumnMappings.Add("MI_Name", "MI_Name");
                            sqlBulkCopy.ColumnMappings.Add("MI_Flag", "MI_Flag");
                            sqlBulkCopy.ColumnMappings.Add("MI_Date", "MI_Date");
                            sqlBulkCopy.ColumnMappings.Add("State_Desc", "State_Desc");
                            sqlBulkCopy.ColumnMappings.Add("District", "District");
                            sqlBulkCopy.ColumnMappings.Add("Tehsil_Desc", "Tehsil_Desc");
                            sqlBulkCopy.ColumnMappings.Add("Village_Desc", "Village_Desc");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("CUST GST NUMBER", "CUST_GST_NUMBER");
                            sqlBulkCopy.ColumnMappings.Add("CESS %", "CESS");
                            sqlBulkCopy.ColumnMappings.Add("CGS %", "CGS");
                            sqlBulkCopy.ColumnMappings.Add("SGS %", "SGS");
                            sqlBulkCopy.ColumnMappings.Add("IGS %", "IGS");
                            sqlBulkCopy.ColumnMappings.Add("Vin", "Vin");
                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "Place_of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Value", "Taxable_Value");
                            sqlBulkCopy.ColumnMappings.Add("Ship Address1", "Ship_Address1");
                            sqlBulkCopy.ColumnMappings.Add("Ship Address2", "Ship_Address2");
                            sqlBulkCopy.ColumnMappings.Add("Ship Address3", "Ship_Address3");
                            sqlBulkCopy.ColumnMappings.Add("Ship City", "Ship_City");
                            sqlBulkCopy.ColumnMappings.Add("Ship Pin", "Ship_Pin");
                            sqlBulkCopy.ColumnMappings.Add("Ship State", "Ship_State");
                            sqlBulkCopy.ColumnMappings.Add("Ship Full Name", "Ship_Full_Name");
                            sqlBulkCopy.ColumnMappings.Add("Ship Pan", "Ship_Pan");
                            sqlBulkCopy.ColumnMappings.Add("Ship Gst Num", "Ship_Gst_Num");
                            sqlBulkCopy.ColumnMappings.Add("Ship_UIN", "Ship_UIN");
                            sqlBulkCopy.ColumnMappings.Add("Maruti Driving School(MDS)", "Maruti_Driving_School");
                            sqlBulkCopy.ColumnMappings.Add("Relationship", "Relationship");
                            sqlBulkCopy.ColumnMappings.Add("Relationship Name", "Relationship_Name");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Enquiry Strength", "Enquiry_Strength");
                            sqlBulkCopy.ColumnMappings.Add("Trade Discount", "Trade_Discount");
                            sqlBulkCopy.ColumnMappings.Add("CCP Sale", "CCP_Sale");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "DDPM_DMS Counter Sale")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("Location", typeof(string)),
                    new DataColumn("Srl",typeof(string)),
                    new DataColumn("Bill Number/", typeof(string)),
                    new DataColumn("BillDate",typeof(DateTime)),
                    new DataColumn("Payment Mode", typeof(string)),
                    new DataColumn("Recipt No",typeof(string)),
                    new DataColumn("MBill Date", typeof(DateTime)),
                    new DataColumn("MBill Num",typeof(string)),
                    new DataColumn("Order Type", typeof(string)),
                    new DataColumn("Party Code", typeof(string)),
                    new DataColumn("Name",typeof(string )),
                    new DataColumn("Segment", typeof(string)),
                    new DataColumn("Place Of Supply",typeof(string)),
                    new DataColumn("GST", typeof(string)),
                    new DataColumn("VIN",typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("SAC",typeof(string)),
                    new DataColumn("Bill", typeof(string)),
                    new DataColumn("Part Amount", typeof(string)),
                    new DataColumn("Discount",typeof(string )),
                    new DataColumn("CGS1", typeof(string)),
                    new DataColumn("CGS2",typeof(string)),
                    new DataColumn("SGS3", typeof(string)),
                    new DataColumn("SGS4", typeof(string)),
                    new DataColumn("IGS5",typeof(string)),
                    new DataColumn("IGS6", typeof(string)),
                    new DataColumn("Charges/",typeof(string)),
                    //new DataColumn("Lab7", typeof(string)),
                    //new DataColumn("Lab8", typeof(string)),
                    //new DataColumn("CGS9", typeof(string)),
                    //new DataColumn("CGS10",typeof(string)),
                    //new DataColumn("SGS11", typeof(string)),
                    //new DataColumn("SGS12", typeof(string)),
                    //new DataColumn("IGS13",typeof(string)),
                    //new DataColumn("IGS14", typeof(string)),
                    //new DataColumn("Charges/",typeof(string )),
                    new DataColumn("Round Off", typeof(string)),
                    new DataColumn("Net Bill",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_counterSale";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Srl", "Srl");
                            sqlBulkCopy.ColumnMappings.Add("Bill Number/", "BillNumber");
                            sqlBulkCopy.ColumnMappings.Add("BillDate", "Bill_Date");
                            sqlBulkCopy.ColumnMappings.Add("Payment Mode", "Payment_Mode");
                            sqlBulkCopy.ColumnMappings.Add("Recipt No", "Recipt_No");
                            sqlBulkCopy.ColumnMappings.Add("MBill Date", "MBill_Date");
                            sqlBulkCopy.ColumnMappings.Add("MBill Num", "MBill_Num");
                            sqlBulkCopy.ColumnMappings.Add("Order Type", "Order_Type");
                            sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
                            sqlBulkCopy.ColumnMappings.Add("Name", "Name");
                            sqlBulkCopy.ColumnMappings.Add("Segment", "Segment");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("GST", "GST");
                            sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("SAC", "SAC");
                            sqlBulkCopy.ColumnMappings.Add("Bill", "Bill");
                            sqlBulkCopy.ColumnMappings.Add("Part Amount", "Part_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amount");
                            sqlBulkCopy.ColumnMappings.Add("CGS1", "CGS%");
                            sqlBulkCopy.ColumnMappings.Add("CGS2", "CGSAmt");
                            sqlBulkCopy.ColumnMappings.Add("SGS3", "SGS%");
                            sqlBulkCopy.ColumnMappings.Add("SGS4", "SGSAmt");
                            sqlBulkCopy.ColumnMappings.Add("IGS5", "IGS%");
                            sqlBulkCopy.ColumnMappings.Add("IGS6", "IGSAmt");
                            sqlBulkCopy.ColumnMappings.Add("Charges/", "Charges_Taxes_Amt");
                            //sqlBulkCopy.ColumnMappings.Add("Lab7", "ISL_Share");
                            //sqlBulkCopy.ColumnMappings.Add("Lab8", "Dealer_Share");
                            //sqlBulkCopy.ColumnMappings.Add("CGS9", "Valid_From");
                            //sqlBulkCopy.ColumnMappings.Add("CGS10", "Valid_UPTO");
                            //sqlBulkCopy.ColumnMappings.Add("SGS11", "Offer_Description");
                            //sqlBulkCopy.ColumnMappings.Add("SGS12", "Offer_Header");
                            //sqlBulkCopy.ColumnMappings.Add("IGS13", "Offer_Type");
                            //sqlBulkCopy.ColumnMappings.Add("IGS14", "Valid_From");
                            //sqlBulkCopy.ColumnMappings.Add("Charges/", "Valid_UPTO");
                            sqlBulkCopy.ColumnMappings.Add("Round Off", "Round_Off_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Net Bill", "Net_Bill_Amount");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "DDPM_DMS Workshop Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn("Location", typeof(string)),
                    new DataColumn("Srl no", typeof(string)),
                    new DataColumn(" Bill No",typeof(string)),
                    new DataColumn(" MCP No", typeof(string)),
                    new DataColumn(" Bill Date",typeof(DateTime)),
                    new DataColumn(" Job Card No", typeof(string)),
                    new DataColumn(" Service Type",typeof(string)),
                    new DataColumn(" Registration No", typeof(string)),
                    new DataColumn(" Customer ID", typeof(string)),
                    new DataColumn(" Party Name", typeof(string)),
                    new DataColumn(" GST Num",typeof(string )),
                    new DataColumn(" Place Of Supply", typeof(string)),
                    new DataColumn(" Parts basic Amount",typeof(string)),
                    new DataColumn("Parts Discount", typeof(string)),
                    new DataColumn(" Parts charges",typeof(string)),
                    new DataColumn(" Labour Basic Amt", typeof(string)),
                    new DataColumn(" Labour Discount",typeof(string)),
                    new DataColumn(" Labour charges", typeof(string)),
                    new DataColumn(" Round off Amt", typeof(string)),
                    new DataColumn(" Bill Amt",typeof(string )),
                    new DataColumn(" Salvage", typeof(string)),
                    new DataColumn(" Deductible",typeof(string)),
                    new DataColumn(" Dealer Name", typeof(string)),
                    new DataColumn(" Dealer City", typeof(string)),
                    new DataColumn(" group_By",typeof(string )),
                    new DataColumn(" Ins Claim Number", typeof(string)),
                    new DataColumn(" Ins Claim Date",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_Workshopimport";
                            sqlBulkCopy.ColumnMappings.Add(" Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Srl no", "Srl");
                            sqlBulkCopy.ColumnMappings.Add(" Bill No", "Bill_No");
                            sqlBulkCopy.ColumnMappings.Add(" MCP No", "MCP_No");
                            sqlBulkCopy.ColumnMappings.Add(" Bill Date", "Bill_Date");
                            sqlBulkCopy.ColumnMappings.Add(" Job Card No", "Job_Card_No");
                            sqlBulkCopy.ColumnMappings.Add(" Service Type", "Service_Type");
                            sqlBulkCopy.ColumnMappings.Add(" Registration No", "Registration_No");
                            sqlBulkCopy.ColumnMappings.Add(" Customer ID", "Customer_ID");
                            sqlBulkCopy.ColumnMappings.Add(" Party Name", "Party_Name");
                            sqlBulkCopy.ColumnMappings.Add(" GST Num", "GSTIN_No");
                            sqlBulkCopy.ColumnMappings.Add(" Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add(" Parts basic Amount", "Part_Basic");
                            sqlBulkCopy.ColumnMappings.Add("Parts Discount", "Part_Discount");
                            sqlBulkCopy.ColumnMappings.Add(" Parts charges", "Part_Charges");
                            sqlBulkCopy.ColumnMappings.Add(" Labour Basic Amt", "Labour_Basic");
                            sqlBulkCopy.ColumnMappings.Add(" Labour Discount", "Labour_Discount");
                            sqlBulkCopy.ColumnMappings.Add(" Labour charges", "Labour_Charges");
                            sqlBulkCopy.ColumnMappings.Add(" Round off Amt", "Round_off_Amount");
                            sqlBulkCopy.ColumnMappings.Add(" Bill Amt", "Bill_Amount");
                            sqlBulkCopy.ColumnMappings.Add(" Salvage", "Salvage");
                            sqlBulkCopy.ColumnMappings.Add(" Deductible", "Deducant");
                            sqlBulkCopy.ColumnMappings.Add(" Dealer Name", "DealerName");
                            sqlBulkCopy.ColumnMappings.Add(" Dealer City", "DealerCity");
                            sqlBulkCopy.ColumnMappings.Add(" group_By", "GroupBy");
                            sqlBulkCopy.ColumnMappings.Add(" Ins Claim Number", "InsClaimNo");
                            sqlBulkCopy.ColumnMappings.Add(" Ins Claim Date", "InsClaimDate");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "DDPM_DMS HSN Register")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[27] { new DataColumn("Location", typeof(string)),
                    new DataColumn("INVOICE NUM",typeof(string)),
                    new DataColumn("INVOICE DATE", typeof(DateTime)),
                    new DataColumn("Place of Supply",typeof(string)),
                    new DataColumn("Name of Customer", typeof(string)),
                    new DataColumn("Goods/Service",typeof(string)),
                    new DataColumn("Reverse Charges", typeof(string)),
                    new DataColumn("Invoice Type", typeof(string)),
                    new DataColumn("GST NUM", typeof(string)),
                    new DataColumn("Part Labor Code",typeof(string )),
                    new DataColumn("HSN/SAC CODE", typeof(string)),
                    new DataColumn("PAN",typeof(string)),
                    new DataColumn("UQC", typeof(string)),
                    new DataColumn("Quantity",typeof(string)),
                    new DataColumn("Total Invoice Value", typeof(string)),
                    new DataColumn("TAXABLE VALUE",typeof(string)),
                    new DataColumn("IGST RATE", typeof(string)),
                    new DataColumn("IGST AMT", typeof(string)),
                    new DataColumn("CGST RATE",typeof(string )),
                    new DataColumn("CGST AMT", typeof(string)),
                    new DataColumn("SGST RATE",typeof(string)),
                    new DataColumn("SGST AMT", typeof(string)),
                    new DataColumn("Kerala Flood Cess Rate", typeof(string)),
                    new DataColumn("Kerala Flood Cess Amount",typeof(string )),
                    new DataColumn("TCS Rate", typeof(string)),
                    new DataColumn("TCS Amount",typeof(string)),
                    new DataColumn("Gross Amount",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_HSNimport";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("INVOICE NUM", "INVOICE_NUM");
                            sqlBulkCopy.ColumnMappings.Add("INVOICE DATE", "INVOICE_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Place of Supply", "PlaceofSupply");
                            sqlBulkCopy.ColumnMappings.Add("Name of Customer", "NameofCustomer");
                            sqlBulkCopy.ColumnMappings.Add("Goods/Service", "Goods_Service");
                            sqlBulkCopy.ColumnMappings.Add("Reverse Charges", "Reverse_Charges");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Type", "Invoice_Type");
                            sqlBulkCopy.ColumnMappings.Add("GST NUM", "GST_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Part Labor Code", "Part_Labor_Code");
                            sqlBulkCopy.ColumnMappings.Add("HSN/SAC CODE", "HSN_SAC_CODE");
                            sqlBulkCopy.ColumnMappings.Add("PAN", "PAN");
                            sqlBulkCopy.ColumnMappings.Add("UQC", "UQC");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
                            sqlBulkCopy.ColumnMappings.Add("TAXABLE VALUE", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("IGST RATE", "IGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("IGST AMT", "IGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("CGST RATE", "CGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("CGST AMT", "CGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("SGST RATE", "SGST_RATE");
                            sqlBulkCopy.ColumnMappings.Add("SGST AMT", "SGST_AMT");
                            sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Rate", "Kerala_Flood_Cess_Rate");
                            sqlBulkCopy.ColumnMappings.Add("Kerala Flood Cess Amount", "Kerala_Flood_Cess_Amount");
                            sqlBulkCopy.ColumnMappings.Add("TCS Rate", "TCS_Rate");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amount", "TCS_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Gross Amount", "Gross_Amount");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
              else if (DrpFile.SelectedItem.Text == "DDPM_DMS_PART_PURCHASE")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("location", typeof(string)),
                    new DataColumn("Receipt No",typeof(string)),
                    new DataColumn("Receipt Date", typeof(DateTime)),
                    new DataColumn("Fin Ctrl No",typeof(string)),
                    new DataColumn("Invoice No", typeof(string)),
                    new DataColumn("HSN Code",typeof(string)),
                    new DataColumn("Invoice Qty", typeof(string)),
                    new DataColumn("Received Qty", typeof(string)),
                    new DataColumn("Invoice Date", typeof(DateTime)),
                    new DataColumn("Invh Source",typeof(string )),
                    new DataColumn("Supplier Name", typeof(string)),
                    new DataColumn("Supplier GSTIN",typeof(string)),
                    new DataColumn("Receipt Status", typeof(string)),
                    new DataColumn("Basic Amt Invoiced",typeof(string)),
                    new DataColumn("Basic AmtReceived", typeof(string)),
                    new DataColumn("VOR Amt",typeof(string)),
                    new DataColumn("MrnAmt", typeof(string)),
                    new DataColumn("CGST", typeof(string)),
                    new DataColumn("CGST Amt.",typeof(string )),
                    new DataColumn("SGST", typeof(string)),
                    new DataColumn("SGST Amt",typeof(string)),
                    new DataColumn("IGST", typeof(string)),
                    new DataColumn("IGST Amt", typeof(string)),
                    new DataColumn("TCS",typeof(string )),
                    new DataColumn("Inv Level", typeof(string)),
                    new DataColumn("Tax Amt",typeof(string)),
                    new DataColumn("Invoice Amt",typeof(string)),
                      new DataColumn("DiffAmt",typeof(string)),
                    new DataColumn("Locd",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PART_PURCHASE";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
                            sqlBulkCopy.ColumnMappings.Add("Receipt Date", "Receipt_Date");
                            sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
                            sqlBulkCopy.ColumnMappings.Add("Invoice No", "InvoiceNo");
                            sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Qty", "Invoice_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Date", "Invoice_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invh Source", "Invh_Source");
                            sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
                            sqlBulkCopy.ColumnMappings.Add("Supplier GSTIN", "Supplier_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Receipt Status", "Receipt_Status");
                            sqlBulkCopy.ColumnMappings.Add("Basic Amt Invoiced", "Basic_Amt_Invoiced");
                            sqlBulkCopy.ColumnMappings.Add("Basic AmtReceived", "Basic_Amt_Received");
                            sqlBulkCopy.ColumnMappings.Add("VOR Amt", "VOR_Amt");
                            sqlBulkCopy.ColumnMappings.Add("MrnAmt", "Mrn_Amt");
                            sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("CGST Amt", "CGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST Amt", "SGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("IGST Amt", "IGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
                            sqlBulkCopy.ColumnMappings.Add("Inv Level", "Inv_Level");
                            sqlBulkCopy.ColumnMappings.Add("Tax Amt", "Tax_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Amt", "Invoice_Amt");
                            sqlBulkCopy.ColumnMappings.Add("DiffAmt", "Diff_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Locd", "Locd");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "DDPM_PartPurchaseDetail")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[33] { new DataColumn("location", typeof(string)),
                    new DataColumn("Receipt No",typeof(string)),
                    new DataColumn("Date", typeof(DateTime)),
                    new DataColumn("Fin Ctrl No",typeof(string)),
                    new DataColumn("Invoice No", typeof(string)),
                    new DataColumn("Invoice Date",typeof(DateTime)),
                    new DataColumn("Supplier Name", typeof(string)),
                    new DataColumn("Invoice Source", typeof(string)),
                    new DataColumn("GRN No", typeof(string)),
                    new DataColumn("GRN Date",typeof(DateTime)),
                    new DataColumn("Part No", typeof(string)),
                    new DataColumn("Part Description",typeof(string)),
                    new DataColumn("Part", typeof(string)),
                    new DataColumn("Batch",typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("Bin Location",typeof(string)),
                    new DataColumn("Received Stock", typeof(string)),
                    new DataColumn("Issued Qty", typeof(string)),
                    new DataColumn("Received Qty",typeof(string )),
                    new DataColumn("Purchase", typeof(string)),
                    new DataColumn("Unit Rate",typeof(string)),
                    new DataColumn("VOR Amount", typeof(string)),
                    new DataColumn("Landed Cost", typeof(string)),
                    new DataColumn("Discount",typeof(string )),
                    new DataColumn("CGST", typeof(string)),
                    new DataColumn("CGST_Amt",typeof(string)),
                    new DataColumn("SGST",typeof(string)),
                    new DataColumn("SGST_Amt",typeof(string)),
                    new DataColumn("IGST",typeof(string)),
                    new DataColumn("IGST_Amt",typeof(string)),
                    new DataColumn("Tax",typeof(string)),
                    new DataColumn("Total  Amount",typeof(string)),
                    new DataColumn("LocationCd",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PartPurchaseDetail";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Date");
                            sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
                            sqlBulkCopy.ColumnMappings.Add("Invoice No", "Invoice_No");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Date", "InvoiceDate");
                            sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Source", "InvoiceSource");
                            sqlBulkCopy.ColumnMappings.Add("GRN No", "GRNNo");
                            sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRNDate");
                            sqlBulkCopy.ColumnMappings.Add("Part No", "Part_No");
                            sqlBulkCopy.ColumnMappings.Add("Part Description", "Part_Description");
                            sqlBulkCopy.ColumnMappings.Add("Part", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("Bin Location", "Bin_Location");
                            sqlBulkCopy.ColumnMappings.Add("Received Stock", "Received_Stock");
                            sqlBulkCopy.ColumnMappings.Add("Issued Qty", "Issued_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Purchase", "Purchase_Price");
                            sqlBulkCopy.ColumnMappings.Add("Unit Rate", "Unit_Rate");
                            sqlBulkCopy.ColumnMappings.Add("VOR Amount", "VOR_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Landed Cost", "Landed_Cost");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amt");
                            sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("CGST_Amt", "CGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST_Amt", "SGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("IGST_Amt", "IGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Tax", "Tax");
                            sqlBulkCopy.ColumnMappings.Add("Total  Amount", "Total_Amount_With_Tax");
                            sqlBulkCopy.ColumnMappings.Add("LocationCd", "LocationCd");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "DDPM_DMS_PartIssueWorkshop")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[4] { new DataColumn("location", typeof(string)),
                    new DataColumn("BILL TYPE",typeof(string)),
                    new DataColumn("Part Category", typeof(string)),
                    new DataColumn("Document Amt",typeof(string)),
                   

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PartIssueWorkshop";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("BILL TYPE", "BILL_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");
                          

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                
                else if (DrpFile.SelectedItem.Text == "DDPM_IssueRegister_StockTransfer")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[12] { new DataColumn("location", typeof(string)),
                    new DataColumn("Document No",typeof(string)),
                    new DataColumn("Date", typeof(DateTime)),
                    new DataColumn("Location Name",typeof(string)),
                    new DataColumn("Pick Ticket No", typeof(string)),
                    new DataColumn("GST number",typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("PAN No", typeof(string)),
                    new DataColumn("TCS RATE", typeof(string)),
                    new DataColumn("TCS Amt",typeof(string)),
                    new DataColumn("Part Category", typeof(string)),
                    new DataColumn("Document Amt",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_IssueRegister_StockTransfer";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Date");
                            sqlBulkCopy.ColumnMappings.Add("Location Name", "Location_Name");
                            sqlBulkCopy.ColumnMappings.Add("Pick Ticket No", "Pick_Ticket_No");
                            sqlBulkCopy.ColumnMappings.Add("GST number", "GST_number");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
                            sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");


                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "DDPM_DMS_PartIssueReg")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[14] { new DataColumn("location", typeof(string)),
                    new DataColumn("Document No",typeof(string)),
                    new DataColumn("Date", typeof(DateTime)),
                    new DataColumn("Party Code",typeof(string)),
                    new DataColumn("Party Name", typeof(string)),
                    new DataColumn("CustRefNo",typeof(string)),
                    new DataColumn("Party Type", typeof(string)),
                    new DataColumn("GST number", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("PAN No",typeof(string)),
                    new DataColumn("TCS RATE", typeof(string)),
                    new DataColumn("TCS Amt",typeof(string)),
                    new DataColumn("Part Category", typeof(string)),
                    new DataColumn("Document Amt",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis6"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.DDPM_DMS_PartIssueReg";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Date");
                            sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
                            sqlBulkCopy.ColumnMappings.Add("Party Name", "Party_Name");
                            sqlBulkCopy.ColumnMappings.Add("CustRefNo", "CustRefNo");
                            sqlBulkCopy.ColumnMappings.Add("Party Type", "Party_Type");
                            sqlBulkCopy.ColumnMappings.Add("GST number", "GST_numbe");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
                            sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Document Amt", "DocumentAmt");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //DDPM

                //PMPL

                else if (DrpFile.SelectedItem.Text == "DMS_PART_PURCHASE")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[28] { new DataColumn("Receipt No",typeof(string)),

                    new DataColumn("Receipt Date", typeof(DateTime)),
                    new DataColumn("Fin Ctrl No",typeof(string)),
                    new DataColumn("Invoice No", typeof(string)),
                    new DataColumn("HSN Code",typeof(string)),
                    new DataColumn("Invoice Qty", typeof(string)),
                    new DataColumn("Received Qty", typeof(string)),
                    new DataColumn("Invoice Date", typeof(DateTime)),
                    new DataColumn("Invh Source",typeof(string )),
                    new DataColumn("Supplier Name", typeof(string)),
                    new DataColumn("Supplier GSTIN",typeof(string)),
                    new DataColumn("Receipt Status", typeof(string)),
                    new DataColumn("Basic Amt Invoiced",typeof(string)),
                    new DataColumn("Basic AmtReceived", typeof(string)),
                    new DataColumn("VOR Amt",typeof(string)),
                    new DataColumn("MrnAmt", typeof(string)),
                    new DataColumn("CGST%", typeof(string)),
                    new DataColumn("CGST Amt",typeof(string )),
                    new DataColumn("SGST%", typeof(string)),
                    new DataColumn("SGST Amt",typeof(string)),
                    new DataColumn("IGST%", typeof(string)),
                    new DataColumn("IGST Amt", typeof(string)),
                    new DataColumn("TCS%",typeof(string )),
                    new DataColumn("Inv Level", typeof(string)),
                    new DataColumn("Tax Amt",typeof(string)),
                    new DataColumn("Invoice Amt",typeof(string)),
                      new DataColumn("DiffAmt",typeof(string)),
                    new DataColumn("Locd",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PART_PURCHASE";
                            //sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
                            sqlBulkCopy.ColumnMappings.Add("Receipt Date", "Receipt_Date");
                            sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
                            sqlBulkCopy.ColumnMappings.Add("Invoice No", "InvoiceNo");
                            sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Qty", "Invoice_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Date", "Invoice_Date");
                            sqlBulkCopy.ColumnMappings.Add("Invh Source", "Invh_Source");
                            sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
                            sqlBulkCopy.ColumnMappings.Add("Supplier GSTIN", "Supplier_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Receipt Status", "Receipt_Status");
                            sqlBulkCopy.ColumnMappings.Add("Basic Amt Invoiced", "Basic_Amt_Invoiced");
                            sqlBulkCopy.ColumnMappings.Add("Basic AmtReceived", "Basic_Amt_Received");
                            sqlBulkCopy.ColumnMappings.Add("VOR Amt", "VOR_Amt");
                            sqlBulkCopy.ColumnMappings.Add("MrnAmt", "Mrn_Amt");
                            sqlBulkCopy.ColumnMappings.Add("CGST%", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("CGST Amt", "CGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("SGST%", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST Amt", "SGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("IGST%", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("IGST Amt", "IGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("TCS%", "TCS");
                            sqlBulkCopy.ColumnMappings.Add("Inv Level", "Inv_Level");
                            sqlBulkCopy.ColumnMappings.Add("Tax Amt", "Tax_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Amt", "Invoice_Amt");
                            sqlBulkCopy.ColumnMappings.Add("DiffAmt", "Diff_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Locd", "Locd");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "PMPL_PartPurchaseDetail")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[33] { new DataColumn("location", typeof(string)),
                    new DataColumn("Receipt No",typeof(string)),
                    new DataColumn("Date", typeof(DateTime)),
                    new DataColumn("Fin Ctrl No",typeof(string)),
                    new DataColumn("Invoice No", typeof(string)),
                    new DataColumn("Invoice Date",typeof(DateTime)),
                    new DataColumn("Supplier Name", typeof(string)),
                    new DataColumn("Invoice Source", typeof(string)),
                    new DataColumn("GRN No", typeof(string)),
                    new DataColumn("GRN Date",typeof(DateTime)),
                    new DataColumn("Part No", typeof(string)),
                    new DataColumn("Part Description",typeof(string)),
                    new DataColumn("Part", typeof(string)),
                    new DataColumn("Batch",typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("Bin Location",typeof(string)),
                    new DataColumn("Received Stock", typeof(string)),
                    new DataColumn("Issued Qty", typeof(string)),
                    new DataColumn("Received Qty",typeof(string )),
                    new DataColumn("Purchase", typeof(string)),
                    new DataColumn("Unit Rate",typeof(string)),
                    new DataColumn("VOR Amount", typeof(string)),
                    new DataColumn("Landed Cost", typeof(string)),
                    new DataColumn("Discount",typeof(string )),
                    new DataColumn("CGST", typeof(string)),
                    new DataColumn("CGST_Amt",typeof(string)),
                    new DataColumn("SGST",typeof(string)),
                    new DataColumn("SGST_Amt",typeof(string)),
                    new DataColumn("IGST",typeof(string)),
                    new DataColumn("IGST_Amt",typeof(string)),
                    new DataColumn("Tax",typeof(string)),
                    new DataColumn("Total  Amount",typeof(string)),
                    new DataColumn("LocationCd",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PartPurchaseDetail";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Receipt No", "Receipt_No");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Date");
                            sqlBulkCopy.ColumnMappings.Add("Fin Ctrl No", "Fin_Ctrl_No");
                            sqlBulkCopy.ColumnMappings.Add("Invoice No", "Invoice_No");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Date", "InvoiceDate");
                            sqlBulkCopy.ColumnMappings.Add("Supplier Name", "Supplier_Name");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Source", "InvoiceSource");
                            sqlBulkCopy.ColumnMappings.Add("GRN No", "GRNNo");
                            sqlBulkCopy.ColumnMappings.Add("GRN Date", "GRNDate");
                            sqlBulkCopy.ColumnMappings.Add("Part No", "Part_No");
                            sqlBulkCopy.ColumnMappings.Add("Part Description", "Part_Description");
                            sqlBulkCopy.ColumnMappings.Add("Part", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Batch", "Batch");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN");
                            sqlBulkCopy.ColumnMappings.Add("Bin Location", "Bin_Location");
                            sqlBulkCopy.ColumnMappings.Add("Received Stock", "Received_Stock");
                            sqlBulkCopy.ColumnMappings.Add("Issued Qty", "Issued_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Received Qty", "Received_Qty");
                            sqlBulkCopy.ColumnMappings.Add("Purchase", "Purchase_Price");
                            sqlBulkCopy.ColumnMappings.Add("Unit Rate", "Unit_Rate");
                            sqlBulkCopy.ColumnMappings.Add("VOR Amount", "VOR_Amount");
                            sqlBulkCopy.ColumnMappings.Add("Landed Cost", "Landed_Cost");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount_Amt");
                            sqlBulkCopy.ColumnMappings.Add("CGST", "CGST");
                            sqlBulkCopy.ColumnMappings.Add("CGST_Amt", "CGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("SGST", "SGST");
                            sqlBulkCopy.ColumnMappings.Add("SGST_Amt", "SGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST");
                            sqlBulkCopy.ColumnMappings.Add("IGST_Amt", "IGST_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Tax", "Tax");
                            sqlBulkCopy.ColumnMappings.Add("Total  Amount", "Total_Amount_With_Tax");
                            sqlBulkCopy.ColumnMappings.Add("LocationCd", "LocationCd");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "PMPL_DMS_PartIssueWorkshop")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[4] { new DataColumn("location", typeof(string)),
                    new DataColumn("BILL TYPE",typeof(string)),
                    new DataColumn("Part Category", typeof(string)),
                    new DataColumn("Document Amt",typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PartIssueWorkshop";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("BILL TYPE", "BILL_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "PMPL_IssueRegister_StockTransfer")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[12] { new DataColumn("location", typeof(string)),
                    new DataColumn("Document No",typeof(string)),
                    new DataColumn("Date", typeof(DateTime)),
                    new DataColumn("Location Name",typeof(string)),
                    new DataColumn("Pick Ticket No", typeof(string)),
                    new DataColumn("GST number",typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("PAN No", typeof(string)),
                    new DataColumn("TCS RATE", typeof(string)),
                    new DataColumn("TCS Amt",typeof(string)),
                    new DataColumn("Part Category", typeof(string)),
                    new DataColumn("Document Amt",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_IssueRegister_StockTransfer";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Date");
                            sqlBulkCopy.ColumnMappings.Add("Location Name", "Location_Name");
                            sqlBulkCopy.ColumnMappings.Add("Pick Ticket No", "Pick_Ticket_No");
                            sqlBulkCopy.ColumnMappings.Add("GST number", "GST_number");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
                            sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Document Amt", "Document_Amt");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                else if (DrpFile.SelectedItem.Text == "PMPL_DMS_PartIssueReg")
                {
                            excel_con.Open();
                            string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                            DataTable dtExcelData = new DataTable();
                            dtExcelData.Columns.AddRange(new DataColumn[14] { new DataColumn("location", typeof(string)),
                            new DataColumn("Document No",typeof(string)),
                            new DataColumn("Date", typeof(DateTime)),
                            new DataColumn("Party Code",typeof(string)),
                            new DataColumn("Party Name", typeof(string)),
                            new DataColumn("CustRefNo",typeof(string)),
                            new DataColumn("Party Type", typeof(string)),
                            new DataColumn("GST number", typeof(string)),
                            new DataColumn("Place Of Supply", typeof(string)),
                            new DataColumn("PAN No",typeof(string)),
                            new DataColumn("TCS RATE", typeof(string)),
                            new DataColumn("TCS Amt",typeof(string)),
                            new DataColumn("Part Category", typeof(string)),
                            new DataColumn("Document Amt",typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_DMS_PartIssueReg";
                            sqlBulkCopy.ColumnMappings.Add("Location", "Location");
                            sqlBulkCopy.ColumnMappings.Add("Document No", "Document_No");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Date");
                            sqlBulkCopy.ColumnMappings.Add("Party Code", "Party_Code");
                            sqlBulkCopy.ColumnMappings.Add("Party Name", "Party_Name");
                            sqlBulkCopy.ColumnMappings.Add("CustRefNo", "CustRefNo");
                            sqlBulkCopy.ColumnMappings.Add("Party Type", "Party_Type");
                            sqlBulkCopy.ColumnMappings.Add("GST number", "GST_numbe");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "Place_Of_Supply");
                            sqlBulkCopy.ColumnMappings.Add("PAN No", "PAN_No");
                            sqlBulkCopy.ColumnMappings.Add("TCS RATE", "TCS_RATE");
                            sqlBulkCopy.ColumnMappings.Add("TCS Amt", "TCS_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Part Category", "Part_Category");
                            sqlBulkCopy.ColumnMappings.Add("Document Amt", "DocumentAmt");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //PMPL

                //56

                else if (DrpFile.SelectedItem.Text == "PMPL_DMS_WholeSale")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    
                    dtExcelData.Columns.AddRange(new DataColumn[32] { new DataColumn("DELR", typeof(string)),
                    //new DataColumn("DELR",typeof(string)),
                    new DataColumn("CITY", typeof(string)),
                    new DataColumn("INVOICETYPE",typeof(string)),
                    new DataColumn("Fin No", typeof(string)),
                    new DataColumn("Invoice GP No", typeof(string)),
                    new DataColumn("GR No", typeof(string)),
                    new DataColumn("ACCOUNTCODE",typeof(string)),
                    new DataColumn("MODELCODE", typeof(string)),
                    new DataColumn("COLOR",typeof(string)),
                    new DataColumn("CHASSISPREFIX", typeof(string)),
                    new DataColumn("CHASSISNO", typeof(string)),
                    new DataColumn("ENGINENO", typeof(string)),
                    new DataColumn("INVOICEDATE", typeof(DateTime)),
                    new DataColumn("INV_DATE_FOR_ROAD_PERMIT", typeof(DateTime)),
                    new DataColumn("Basic Value", typeof(string)),
                    new DataColumn("Discount",typeof(string)),
                    new DataColumn("DRF", typeof(string)),
                    new DataColumn("Assessable Value", typeof(string)),
                    new DataColumn("IGST", typeof(string)),
                    new DataColumn("Cess", typeof(string)),
                    new DataColumn("TCS", typeof(string)),
                    new DataColumn("InvoiceAmt", typeof(string)),
                    new DataColumn("ORDERCATEGORY", typeof(string)),
                    new DataColumn("PLANT", typeof(string)),
                    new DataColumn("TIN", typeof(string)),
                    new DataColumn("SENTBY", typeof(string)),
                    new DataColumn("TRIPNO_CONSIGNMENTNO", typeof(string)),
                    new DataColumn("TRANSPORTREGNUMBER", typeof(string)),
                    new DataColumn("INDENT_ALLOTNO", typeof(string)),
                    new DataColumn("TRANSNAME", typeof(string)),
                    new DataColumn("EMAILID", typeof(string)),
                    new DataColumn("FINANCIER", typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.PMPL_Dispatch";

                            //sqlBulkCopy.ColumnMappings.Add("VIN", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("DELR", "DELR");
                            sqlBulkCopy.ColumnMappings.Add("CITY", "CITY");
                            sqlBulkCopy.ColumnMappings.Add("INVOICETYPE", "INVOICETYPE");
                            sqlBulkCopy.ColumnMappings.Add("Fin No", "FIN_NO");
                            sqlBulkCopy.ColumnMappings.Add("Invoice GP No", "INVOICE_GP_NO");
                            sqlBulkCopy.ColumnMappings.Add("GR No", "GR_NO");
                            sqlBulkCopy.ColumnMappings.Add("ACCOUNTCODE", "ACCOUNTCODE");
                            sqlBulkCopy.ColumnMappings.Add("MODELCODE", "MODELCODE");
                            sqlBulkCopy.ColumnMappings.Add("COLOR", "COLOR");
                            sqlBulkCopy.ColumnMappings.Add("CHASSISPREFIX", "CHASSISPREFIX");
                            sqlBulkCopy.ColumnMappings.Add("CHASSISNO", "CHASSIS_NO");
                            sqlBulkCopy.ColumnMappings.Add("ENGINENO", "ENGINE_NO");
                            sqlBulkCopy.ColumnMappings.Add("INVOICEDATE", "INVOICE_DATE");
                            sqlBulkCopy.ColumnMappings.Add("INV_DATE_FOR_ROAD_PERMIT", "INV_DATE_FOR_ROAD_PERMIT");
                            sqlBulkCopy.ColumnMappings.Add("Basic Value", "BASIC_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("DRF", "DRF");
                            sqlBulkCopy.ColumnMappings.Add("Assessable Value", "ASSESSABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("IGST", "IGST_28_PER");
                            sqlBulkCopy.ColumnMappings.Add("Cess", "CESS");
                            sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
                            sqlBulkCopy.ColumnMappings.Add("InvoiceAmt", "INVOICE_AMT_RS");
                            sqlBulkCopy.ColumnMappings.Add("ORDERCATEGORY", "ORDERCATEGORY");
                            sqlBulkCopy.ColumnMappings.Add("PLANT", "PLANT");
                            sqlBulkCopy.ColumnMappings.Add("TIN", "TIN");
                            sqlBulkCopy.ColumnMappings.Add("SENTBY", "SENTBY");
                            sqlBulkCopy.ColumnMappings.Add("TRIPNO_CONSIGNMENTNO", "TRIPNO_CONSIGNMENTNO");
                            sqlBulkCopy.ColumnMappings.Add("TRANSPORTREGNUMBER", "TRANSPORTREGNUMBER");
                            sqlBulkCopy.ColumnMappings.Add("INDENT_ALLOTNO", "INDENT_ALLOTNO");
                            sqlBulkCopy.ColumnMappings.Add("TRANSNAME", "TRANSNAME");
                            sqlBulkCopy.ColumnMappings.Add("EMAILID", "EMAILID");
                            sqlBulkCopy.ColumnMappings.Add("FINANCIER", "FINANCIER");

                            
                            //ex
                            try
                            {
                                con.Open();
                                sqlBulkCopy.WriteToServer(dtExcelData);
                                db.ExecuteData_222("update PMPL_Dispatch set VIN = concat(CHASSISPREFIX,CHASSIS_NO) where VIN is null");
                                con.Close();
                                lblmsg.Text = "Record uploaded Sucessfully!";
                            }
                            catch (Exception ex)
                            {
                                // Log or show the error
                                Console.WriteLine(ex.Message);
                            }
                            //ex


                        }
                    }
                }

                //56

            }
        }
        else
            Functions.MsgBox("Please Select File to Import !");
    }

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

    protected void btnLLPImport_Click(object sender, EventArgs e)
    {
        string str = "";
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
                if (DrpFile.SelectedItem.Text == "TATA LLP Receipts")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[14] {
                    new DataColumn("Receipt_Date",typeof(string)),
                    new DataColumn("Receipt No",typeof(string)),
                    new DataColumn("Order_No",typeof(string)),
                    new DataColumn("Division",typeof(string)),
                    new DataColumn("Amount",typeof(string)),
                    new DataColumn("GSTIN",typeof(string)),
                    new DataColumn("Chq_DD_RO_No",typeof(string)),
                    new DataColumn("Hypothecated_to",typeof(string)),
                    new DataColumn("Drawn_on_Bank",typeof(string)),
                    new DataColumn("Deposited_On_Bank",typeof(string)),
                    new DataColumn("Account_Name",typeof(string)),
                    new DataColumn("Payment_Method",typeof(string)),
                    new DataColumn("Created Date",typeof(DateTime)),
                    new DataColumn("Account_Code",typeof(string)),

                
            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
                            sqlBulkCopy.ColumnMappings.Add("Receipt_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Receipt No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Division", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Amount", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Chq_DD_RO_No", "PAYMENT_FOR");
                            sqlBulkCopy.ColumnMappings.Add("Hypothecated_to", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Drawn_on_Bank", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("Deposited_On_Bank", "DEPOSIT_BANK");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Payment_Method", "PAYMENT_MODE");
                            sqlBulkCopy.ColumnMappings.Add("Created Date", "created_date");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'R',AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set trans_id = replace(trans_id,'PreM','') where TRANS_TYPE = 'R' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set trans_id = replace(trans_id,'-','') where TRANS_TYPE = 'R' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set trans_ref_date = trans_date,trans_qty=0,basic_price=0,discount=0,service_amount=0,GD_FDI_TRANS_ID=UTD where TRANS_TYPE = 'R' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INSSL',LOC_CD = 'INS' where AX_FLAG = 0 and trans_type = 'R' and trans_id like 'lpRCT%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'R' and trans_id like 'lpIP1%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'R' and trans_id like 'llAA2%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'R' and trans_id like 'llBP1%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BHPSL',LOC_CD = 'BHP' where AX_FLAG = 0 and trans_type = 'R' and trans_id like 'llRCT%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'TOKSL',LOC_CD = 'TOK' where AX_FLAG = 0 and trans_type = 'R' and trans_id like 'llUCRCT%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'R' and AX_FLAG = 0");

                            //Tata custome upload

                            //Tata customer upload

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
                else if (DrpFile.SelectedItem.Text == "TATA LLP Customer")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[10] {
                   
                    new DataColumn("Customer_Code",typeof(string)),
                    new DataColumn("Customer_Name", typeof(string)),
                    new DataColumn("Addr_L_1", typeof(string)),
                    new DataColumn("Addr_L_2",typeof(string)),
                    new DataColumn("City", typeof(string)),
                    new DataColumn("State", typeof(string)),
                    new DataColumn("Pin_Code",typeof(string)),
                    new DataColumn("Phone",typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Division", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans_customer";
                            sqlBulkCopy.ColumnMappings.Add("Customer_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("Customer_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Addr_L_1", "RES_ADDRESS1");
                            sqlBulkCopy.ColumnMappings.Add("Addr_L_2", "RES_ADDRESS2");
                            sqlBulkCopy.ColumnMappings.Add("City", "RES_CITY");
                            sqlBulkCopy.ColumnMappings.Add("State", "STATE");
                            sqlBulkCopy.ColumnMappings.Add("Pin_Code", "RES_PIN_CD");
                            sqlBulkCopy.ColumnMappings.Add("Phone", "MOBILE2");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Division", "COMMUNICATE_TO");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                        }

                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',DEALER_FOR_CD='MP',gd_fdi_trans_customer_id=UTD,AX_FLAG = 0 where AX_FLAG is null");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set MUL_DEALER_CD = 'INSSL',LOC_CD = 'INS' where AX_FLAG = 0 and COMMUNICATE_TO like '100A210-Sales-Indore%'");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and (COMMUNICATE_TO like '100A210-Sv&Pa-Indore%' or COMMUNICATE_TO like '2082285-Sv&PA-Indore%' or COMMUNICATE_TO like '2088696-Sv&PA-Indore%')");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and COMMUNICATE_TO like '100B930-Sv&Pa-Rangai%'");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and COMMUNICATE_TO like '100B930-Sv&Pa-Bhopal%'");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set MUL_DEALER_CD = 'BHPSL',LOC_CD = 'BHP' where AX_FLAG = 0 and COMMUNICATE_TO like '100B930-Sales-Bhopal%'");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set MUL_DEALER_CD = 'TOKSL',LOC_CD = 'TOK' where AX_FLAG = 0 and COMMUNICATE_TO like '100B930-POV-Sales-Bhopal%'");
                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set created_date = getdate() where AX_FLAG = 0");

                        db.ExecuteDataMSIL("update gd_fdi_trans_customer set SALUTATION = '', GENDER = '', MARITAL_STATUS = '', DEALER_FOR_CD = 'MP' where AX_FLAG = 0");
                        db.ExecuteDataMSIL("update a set a.GST_NUM = b.GST_NO from gd_fdi_trans_customer a,gd_fdi_trans b where a.CUST_ID = b.CUST_ID and a.AX_FLAG = 0 and b.AX_FLAG = 0 and a.GST_NUM is null and b.GST_NO is not null and b.GST_NO != ''");
                        db.ExecuteDataMSIL("update a set a.PAN_NO = b.GE10 from gd_fdi_trans_customer a,gd_fdi_trans b where a.CUST_ID = b.CUST_ID and a.AX_FLAG = 0 and b.AX_FLAG = 0 and a.PAN_NO is null and b.GE10 is not null and b.TRANS_TYPE = 'VS' and b.GE10 != ''");
                                               

                        con.Close();
                        lblmsg.Text = "Record uploaded Sucessfully!";
                    }
                }



                // WS Customer Import

                //purchase

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Purchase")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[24] { new DataColumn("PARENT_GROUP", typeof(string)),

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Quantiy", typeof(string)),
                    new DataColumn("Supplier_Name", typeof(string)),
                    new DataColumn("Chassis_No", typeof(string)),
                    new DataColumn("LOB", typeof(string)),
                    new DataColumn("VC_Number",typeof(string)),
                    new DataColumn("Total Discount",typeof(string)),
                    new DataColumn("Taxable Amount", typeof(string)),
                    new DataColumn("Delivery Charges", typeof(string)),
                    new DataColumn("TML GSTIN", typeof(string)),
                    new DataColumn("Input CGST", typeof(string)),
                    new DataColumn("Input SGST", typeof(string)),
                    new DataColumn("Input IGST", typeof(string)),
                    new DataColumn("Input GST Cess", typeof(string)),
                    new DataColumn("Input @ CGST", typeof(string)),
                    new DataColumn("Input @ SGST", typeof(string)),
                    new DataColumn("Input @ IGST", typeof(string)),
                    new DataColumn("Input @ GSTCess", typeof(string)),
                    new DataColumn("GST Invoice #", typeof(string)),
                    new DataColumn("Plant Code", typeof(string)),
                    new DataColumn("Narration", typeof(string)),
                    new DataColumn("HSN", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Quantiy", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Supplier_Name", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Chassis_No", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("LOB", "MODEL_CD");
                            sqlBulkCopy.ColumnMappings.Add("VC_Number", "VARIANT_CD");
                            sqlBulkCopy.ColumnMappings.Add("Total Discount", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("Taxable Amount", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("Delivery Charges", "SERVICE_AMOUNT");
                            sqlBulkCopy.ColumnMappings.Add("TML GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Input CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Input SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Input IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Input GST Cess", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("Input @ CGST", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("Input @ SGST", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("Input @ IGST", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("Input @ GSTCess", "GE9");
                            sqlBulkCopy.ColumnMappings.Add("GST Invoice #", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("Plant Code", "GE14");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'VP',AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set trans_ref_date = trans_date,GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GST_NO,2),Basic_Price = TAXABLE_VALUE,Cust_Name = TRANS_SEGMENT,CHASSIS_NUM = VIN,ENGINE_NUM = VIN,HSN_NO= replace(HSN_NO,'.',''),TRANS_REF_NUM = TRANS_ID,CUST_ID = TRANS_ID where TRANS_TYPE = 'VP' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INSSL',LOC_CD = 'INS' where AX_FLAG = 0 and trans_type = 'VP' and TRANS_SEGMENT like '%A210'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BHPSL',LOC_CD = 'BHP' where AX_FLAG = 0 and trans_type = 'VP' and TRANS_SEGMENT like '%B930'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE9 = 0 where GE9 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'VP' and AX_FLAG = 0");
                            //09/09/2023
                            db.ExecuteDataMSIL("update gd_fdi_trans set ECOLOR_CD = '', EXECUTIVE = '', TEAM_HEAD = '', FINC_NAME = '', PAYMENT_MODE = '', DEPOSIT_BANK = '', PAYMENT_FOR = '',GE5 ='',GE10='',GE11='',GE12='' where AX_FLAG = 0 and trans_type = 'VP'");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //purchase

                //PP GSTIN

                else if (DrpFile.SelectedItem.Text == "TATA D365 PP GSTIN")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[2] {

                   
                    new DataColumn("Invoice #",typeof(string)),
                    new DataColumn("GSTIN",typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.TATA_PP_GSTIN";

                           
                            sqlBulkCopy.ColumnMappings.Add("Invoice #", "trans_id");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GSTIN");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //PP GSTIN

                //Part Purchase

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Part_Purchase")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[14] { 

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice #",typeof(string)),
                    new DataColumn("Order #",typeof(string)),
                    new DataColumn("Qty", typeof(string)),
                    new DataColumn("Division Name", typeof(string)),
                    new DataColumn("Net Amount", typeof(string)),
                    new DataColumn("Vendor Name", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Input CGST", typeof(string)),
                    new DataColumn("Input SGST", typeof(string)),
                    new DataColumn("Input IGST", typeof(string)),
                    new DataColumn("GST Invoice #", typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("PART #", typeof(string)),
                        

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice #", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order #", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Qty", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Division Name", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Net Amount", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Vendor Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Input CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Input SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Input IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("GST Invoice #", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
                            sqlBulkCopy.ColumnMappings.Add("PART #", "ECOLOR_CD");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'PP',PAYMENT_FOR = 'SGR',DISCOUNT=0,SERVICE_AMOUNT=0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE5 = replace(GE5,'Rs.',''),GE1 = replace(GE1,'Rs.',''),GE2 = replace(GE2,'Rs.',''),GE3 = replace(GE3,'Rs.',''),HSN_NO= replace(HSN_NO,'.','') where TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE5 = replace(GE5,',',''),GE1 = replace(GE1,',',''),GE2 = replace(GE2,',',''),GE3 = replace(GE3,',',''),HSN_NO= replace(HSN_NO,'.','') where TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TAXABLE_VALUE = GE5 where TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE6 = round(GE1/TAXABLE_VALUE*100,0),GE7 = round(GE2/TAXABLE_VALUE*100,0),GE8 = round(GE3/TAXABLE_VALUE*100,0) where TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            //db.ExecuteDataMSIL("update a set a.GST_NO = b.GSTIN from gd_fdi_trans a,TATA_PP_GSTIN b where a.Trans_Id = b.trans_id and TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set trans_ref_date = trans_date,GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GST_NO,2),Basic_Price = TAXABLE_VALUE + DISCOUNT where TRANS_TYPE = 'PP' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'PP' and TRANS_SEGMENT like '%A210%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'PP' and TRANS_REF_NUM like '%A210%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'PP' and TRANS_SEGMENT like '%B930%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'PP' and TRANS_REF_NUM like '%B930%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE9 = 0 where GE9 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE6 = round(GE6,0),GE7 = round(GE7,0),GE8 = round(GE8,0) where trans_type = 'pp' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TAXABLE_VALUE =0,BASIC_PRICE=0 where TAXABLE_VALUE is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set Cust_Id = LOC_CD + left(GE13,2) where TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'PP' and AX_FLAG = 0");
                            //09-09-2023
                            db.ExecuteDataMSIL("update gd_fdi_trans set VIN = '', MODEL_CD = '', VARIANT_CD = '', ECOLOR_CD = '', EXECUTIVE = '', TEAM_HEAD = '', FINC_NAME = '', PAYMENT_MODE = '', DEPOSIT_BANK = '', GE4 = '', GE10 = '', GE11 = '', GE12 = '', GE14 = '', GE15 = '', ENGINE_NUM = '', CHASSIS_NUM = '' where AX_FLAG = 0 and trans_type = 'PP'");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Part purchase

                //TATA Vehicle Sale

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Sales")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[31] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Order_No",typeof(string)),
                    new DataColumn("Order_Dt",typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice Status", typeof(string)),
                    new DataColumn("Chassis_No", typeof(string)),
                    new DataColumn("LOB", typeof(string)),
                    new DataColumn("VC_No", typeof(string)),
                    new DataColumn("Concession", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("SALES_Ledger_name", typeof(string)),
                    new DataColumn("SalesPerson_Name", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("Output GST Cess", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("GST Cess Assessible Amount", typeof(string)),
                    new DataColumn("PAN", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("GST Cess Classification", typeof(string)),
                    new DataColumn("Narration", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Order_Dt", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Chassis_No", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("LOB", "MODEL_CD");
                            sqlBulkCopy.ColumnMappings.Add("VC_No", "VARIANT_CD");
                            sqlBulkCopy.ColumnMappings.Add("Concession", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("SALES_Ledger_name", "EXECUTIVE");
                            sqlBulkCopy.ColumnMappings.Add("SalesPerson_Name", "TEAM_HEAD");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Output GST Cess", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amount", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amount", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amount", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("GST Cess Assessible Amount", "GE9");
                            sqlBulkCopy.ColumnMappings.Add("PAN", "GE10");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("GST Cess Classification", "GE14");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'VS',SERVICE_AMOUNT=0,CHASSIS_NUM=VIN,ENGINE_NUM=VIN,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TAXABLE_VALUE = round((cast(GE6 as DECIMAL)+cast(GE7 as DECIMAL))/2+cast(GE8 as DECIMAL),cast(GE9 as DECIMAL),2) where TRANS_TYPE = 'VS' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set DISCOUNT = 0 where DISCOUNT is null and AX_FLAG = 0 and trans_type = 'VS'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE + DISCOUNT,HSN_NO= replace(HSN_NO,'.','') where TRANS_TYPE = 'VS' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INSSL',LOC_CD = 'INS' where AX_FLAG = 0 and trans_type = 'VS' and trans_id like 'IPREND%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BHPSL',LOC_CD = 'BHP' where AX_FLAG = 0 and trans_type = 'VS' and trans_id like 'IPREBH%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 = 0,GE3 = 0,GE4 = 0 where GE9 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE4 = 0 where GE4 is null and AX_FLAG = 0 and trans_type = 'VS'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 0 where GE14 is null and AX_FLAG = 0 and trans_type = 'VS'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 14,GE12 = 14,GE13 = 0 where GE11 = 'Output CGST @14%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 28 where GE13 = 'Output IGST @28%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 = 0 where GE11 = 'Output CGST @9%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 18 where GE13 = 'Output IGST @18%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 2.5,GE12 = 2.5,GE13 = 0 where GE11 = 'Output CGST @2.5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 5 where GE13 = 'Output IGST @5%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 1 where GE14 = 'Output GST Cess @1%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 3 where GE14 = 'Output GST Cess @3%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 15 where GE14 = 'Output GST Cess @15%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set BASIC_PRICE = round(BASIC_PRICE,2),TAXABLE_VALUE = round(TAXABLE_VALUE,2),DISCOUNT = round(DISCOUNT,2) where AX_FLAG = 0 and trans_type = 'VS'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'VS' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'VS' and GST_NO is null");
                            

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Vehicle Sale

                //Vehicle Sale Cancellation

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_Sales_Cancel")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[31] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Order_No",typeof(string)),
                    new DataColumn("Invoice Cancellation Date",typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice Status", typeof(string)),
                    new DataColumn("Chassis_No", typeof(string)),
                    new DataColumn("LOB", typeof(string)),
                    new DataColumn("VC_No", typeof(string)),
                    new DataColumn("Concession", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("SALES_Ledger_name", typeof(string)),
                    new DataColumn("SalesPerson_Name", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("Output GST Cess", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("GST Cess Assessible Amount", typeof(string)),
                    new DataColumn("PAN", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("GST Cess Classification", typeof(string)),
                    new DataColumn("Narration", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice Cancellation Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Chassis_No", "VIN");
                            sqlBulkCopy.ColumnMappings.Add("LOB", "MODEL_CD");
                            sqlBulkCopy.ColumnMappings.Add("VC_No", "VARIANT_CD");
                            sqlBulkCopy.ColumnMappings.Add("Concession", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("SALES_Ledger_name", "EXECUTIVE");
                            sqlBulkCopy.ColumnMappings.Add("SalesPerson_Name", "TEAM_HEAD");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Output GST Cess", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amount", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amount", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amount", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("GST Cess Assessible Amount", "GE9");
                            sqlBulkCopy.ColumnMappings.Add("PAN", "GE10");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("GST Cess Classification", "GE14");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'VC',SERVICE_AMOUNT=0,CHASSIS_NUM=VIN,ENGINE_NUM=VIN,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TAXABLE_VALUE = round((cast(GE6 as DECIMAL)+cast(GE7 as DECIMAL))/2+cast(GE8 as DECIMAL),cast(GE9 as DECIMAL),2) where TRANS_TYPE = 'VC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set DISCOUNT = 0 where DISCOUNT is null and AX_FLAG = 0 and trans_type = 'VC'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE + DISCOUNT,HSN_NO= replace(HSN_NO,'.','') where TRANS_TYPE = 'VC' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INSSL',LOC_CD = 'INS' where AX_FLAG = 0 and trans_type = 'VC' and trans_id like 'IPREND%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BHPSL',LOC_CD = 'BHP' where AX_FLAG = 0 and trans_type = 'VC' and trans_id like 'IPREBH%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 = 0,GE3 = 0,GE4 = 0 where GE9 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE4 = 0 where GE4 is null and AX_FLAG = 0 and trans_type = 'VC'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 0 where GE14 is null and AX_FLAG = 0 and trans_type = 'VC'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 14,GE12 = 14,GE13 = 0 where GE11 = 'Output CGST @14%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 28 where GE13 = 'Output IGST @28%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 = 0 where GE11 = 'Output CGST @9%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 18 where GE13 = 'Output IGST @18%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 2.5,GE12 = 2.5,GE13 = 0 where GE11 = 'Output CGST @2.5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 5 where GE13 = 'Output IGST @5%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 1 where GE14 = 'Output GST Cess @1%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 3 where GE14 = 'Output GST Cess @3%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE14 = 15 where GE14 = 'Output GST Cess @15%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set BASIC_PRICE = round(BASIC_PRICE,2),TAXABLE_VALUE = round(TAXABLE_VALUE,2),DISCOUNT = round(DISCOUNT,2) where AX_FLAG = 0 and trans_type = 'VC'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'VC' and AX_FLAG = 0");
                            //db.ExecuteDataMSIL("update gd_fdi_trans set TRANS_ID = concat(TRANS_ID,'R') where TRANS_TYPE = 'VC' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'VC' and GST_NO is null");


                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Vehicle Sale Cancellation


                //TATA OTC Sale

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_OTC_Details")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[22] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Order_No",typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice_Status", typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("Net_Amount", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("PART #", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amount", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amount", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amount", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");
                            sqlBulkCopy.ColumnMappings.Add("PART #", "ECOLOR_CD");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'CI',SERVICE_AMOUNT=0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE + DISCOUNT,HSN_NO= replace(HSN_NO,'.',''),TRANS_REF_DATE=TRANS_DATE where TRANS_TYPE = 'CI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'CI' and trans_id like 'IPREIN%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'CI' and trans_id like 'IPREBO%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'CI' and trans_id like 'IPREAB%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 14,GE12 = 14,GE13 = 0 where GE11 = 'Output CGST @14%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 28 where GE13 = 'Output IGST @28%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 = 0 where GE11 = 'Output CGST @9%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 18 where GE13 = 'Output IGST @18%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 2.5,GE12 = 2.5,GE13 = 0 where GE11 = 'Output CGST @2.5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 5 where GE13 = 'Output IGST @5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 6,GE12 = 6,GE13 = 0 where GE11 = 'Output CGST @6%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 12 where GE13 = 'Output IGST @12%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where AX_FLAG = 0 and trans_type = 'CI' and GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where AX_FLAG = 0 and trans_type = 'CI' and GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set BASIC_PRICE = round(BASIC_PRICE,2),TAXABLE_VALUE = round(TAXABLE_VALUE,2),DISCOUNT = round(DISCOUNT,2),GE1 = round(GE1,2),GE2 = round(GE2,2),GE3 = round(GE3,2),GE6 = round(GE6,2),GE7 = round(GE7,2),GE8 = round(GE8,2) where AX_FLAG = 0 and trans_type = 'CI'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'CI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'CI' and GST_NO is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //OTC Sale

                //OTC Sale Cancellation

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_OTC_Details_Cancel")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[22] {
                      
                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Order_No",typeof(string)),
                    new DataColumn("Invoice Cancellation Date",typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice_Status", typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("Net_Amount", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";
                            
                            sqlBulkCopy.ColumnMappings.Add("Invoice Cancellation Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Order_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amount", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amount", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amount", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN", "HSN_NO");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'CR',SERVICE_AMOUNT=0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE + DISCOUNT,HSN_NO= replace(HSN_NO,'.','') where TRANS_TYPE = 'CR' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'CR' and trans_id like 'IPREIN%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'CR' and trans_id like 'IPREBO%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'CR' and trans_id like 'IPREAB%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 14,GE12 = 14,GE13 = 0 where GE11 = 'Output CGST @14%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 28 where GE13 = 'Output IGST @28%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 = 0 where GE11 = 'Output CGST @9%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 18 where GE13 = 'Output IGST @18%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 2.5,GE12 = 2.5,GE13 = 0 where GE11 = 'Output CGST @2.5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 5 where GE13 = 'Output IGST @5%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 6,GE12 = 6,GE13 = 0 where GE11 = 'Output CGST @6%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 12 where GE13 = 'Output IGST @12%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where AX_FLAG = 0 and trans_type = 'CR' and GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where AX_FLAG = 0 and trans_type = 'CR' and GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set BASIC_PRICE = round(BASIC_PRICE,2),TAXABLE_VALUE = round(TAXABLE_VALUE,2),DISCOUNT = round(DISCOUNT,2),GE1 = round(GE1,2),GE2 = round(GE2,2),GE3 = round(GE3,2),GE6 = round(GE6,2),GE7 = round(GE7,2),GE8 = round(GE8,2) where AX_FLAG = 0 and trans_type = 'CR'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'CR' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'CR' and GST_NO is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TRANS_ID = concat(TRANS_ID,'R') where TRANS_TYPE = 'CR' and AX_FLAG = 0");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //OTC Sale Cancellation


                //TATA Jobcard Details

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_JOB_Card_Details")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[22] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Job Card_No",typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice_Status", typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("Net_Amount", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),
                    new DataColumn("PART #", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Job Card_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amt", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amt", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amt", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_NO");
                            sqlBulkCopy.ColumnMappings.Add("PART #", "ECOLOR_CD");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'WI',SERVICE_AMOUNT=0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE + DISCOUNT,HSN_NO= replace(HSN_NO,'.',''),TRANS_REF_DATE = TRANS_DATE where TRANS_TYPE = 'WI' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'WI' and trans_id like 'IPREIN%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'WI' and trans_id like 'IPREBO%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'WI' and trans_id like 'IPREAB%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 14,GE12 = 14,GE13 = 0 where GE11 = 'Output CGST @14%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 28 where GE13 = 'Output IGST @28%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 = 0 where GE11 = 'Output CGST @9%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 18 where GE13 = 'Output IGST @18%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 2.5,GE12 = 2.5,GE13 = 0 where GE11 = 'Output CGST @2.5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 5 where GE13 = 'Output IGST @5%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 6,GE12 = 6,GE13 = 0 where GE11 = 'Output CGST @6%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 12 where GE13 = 'Output IGST @12%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where AX_FLAG = 0 and trans_type = 'WI' and GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where AX_FLAG = 0 and trans_type = 'WI' and GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set BASIC_PRICE = round(BASIC_PRICE,2),TAXABLE_VALUE = round(TAXABLE_VALUE,2),DISCOUNT = round(DISCOUNT,2) where AX_FLAG = 0 and trans_type = 'WI'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'WI' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'WI' and GST_NO is null");
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //TATA Jobcard Details

                //TATA Jobcard Details Cancellation

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_JOB_Card_Details_Cancel")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[22] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice Cancellation Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Job Card_No",typeof(string)),
                    new DataColumn("Quantity", typeof(string)),
                    new DataColumn("Invoice_Status", typeof(string)),
                    new DataColumn("Discount", typeof(string)),
                    new DataColumn("Net_Amount", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Output CGST", typeof(string)),
                    new DataColumn("Output SGST", typeof(string)),
                    new DataColumn("Output IGST", typeof(string)),
                    new DataColumn("CGST Assessible Amount", typeof(string)),
                    new DataColumn("SGST Assessible Amount", typeof(string)),
                    new DataColumn("IGST Assessible Amount", typeof(string)),
                    new DataColumn("CGST Classification", typeof(string)),
                    new DataColumn("SGST Classification", typeof(string)),
                    new DataColumn("IGST Classification", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("HSN", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice Cancellation Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Job Card_No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Quantity", "TRANS_QTY");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Discount", "DISCOUNT");
                            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Output CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Output SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Output IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("CGST Assessible Amt", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("SGST Assessible Amt", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("IGST Assessible Amt", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("CGST Classification", "GE11");
                            sqlBulkCopy.ColumnMappings.Add("SGST Classification", "GE12");
                            sqlBulkCopy.ColumnMappings.Add("IGST Classification", "GE13");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("HSN Code", "HSN_NO");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'WC',SERVICE_AMOUNT=0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE + DISCOUNT,HSN_NO= replace(HSN_NO,'.','') where TRANS_TYPE = 'WC' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'WC' and trans_id like 'IPREIN%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'WC' and trans_id like 'IPREBO%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'WC' and trans_id like 'IPREAB%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 14,GE12 = 14,GE13 = 0 where GE11 = 'Output CGST @14%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 28 where GE13 = 'Output IGST @28%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 = 0 where GE11 = 'Output CGST @9%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 18 where GE13 = 'Output IGST @18%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 2.5,GE12 = 2.5,GE13 = 0 where GE11 = 'Output CGST @2.5%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 5 where GE13 = 'Output IGST @5%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 6,GE12 = 6,GE13 = 0 where GE11 = 'Output CGST @6%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 = 12 where GE13 = 'Output IGST @12%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE3 = 0 where AX_FLAG = 0 and trans_type = 'WC' and GE3 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE1 = 0,GE2 =0 where AX_FLAG = 0 and trans_type = 'WC' and GE1 is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set BASIC_PRICE = round(BASIC_PRICE,2),TAXABLE_VALUE = round(TAXABLE_VALUE,2),DISCOUNT = round(DISCOUNT,2) where AX_FLAG = 0 and trans_type = 'WC'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'WC' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'WC' and GST_NO is null");
                            //db.ExecuteDataMSIL("update gd_fdi_trans set TRANS_ID = concat(TRANS_ID,'R') where TRANS_TYPE = 'WC' and AX_FLAG = 0");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //TATA Jobcard Details Cancellation

                //TATA Jobcard Header

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_JOB_Card_Header")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[15] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Job Card No",typeof(string)),
                    new DataColumn("Invoice_Status", typeof(string)),
                    new DataColumn("Discount Labour", typeof(string)),
                    new DataColumn("Labour Invoice Amout", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Jobs CGST", typeof(string)),
                    new DataColumn("Jobs SGST", typeof(string)),
                    new DataColumn("Jobs IGST", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("Narration", typeof(string)),
                    new DataColumn("SR TYPE", typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Job Card No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Discount Labour", "GE9");
                            sqlBulkCopy.ColumnMappings.Add("Labour Invoice Amount", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Jobs CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Jobs SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Jobs IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
                            sqlBulkCopy.ColumnMappings.Add("SR TYPE", "PAYMENT_FOR");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'WI',SERVICE_AMOUNT=0,TRANS_QTY = 0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE4 = replace(GE4,'Rs.',''),GE9 = replace(GE9,'Rs.','') where TRANS_TYPE = 'WI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE4 = replace(GE4,',',''),GE9 = replace(GE9,',',''),GE1 = replace(GE1,'Rs.',''),GE2 = replace(GE2,'Rs.',''),GE3 = replace(GE3,'Rs.','') where TRANS_TYPE = 'WI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TAXABLE_VALUE = GE4,DISCOUNT = GE9 where TRANS_QTY = 0 and TRANS_TYPE = 'WI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE,HSN_NO= '998714',TRANS_REF_DATE = TRANS_DATE where TRANS_QTY = 0 and TRANS_TYPE = 'WI' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'WI' and trans_id like 'IPREIN%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'WI' and trans_id like 'IPREBO%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'WI' and trans_id like 'IPREAB%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 =0 where TRANS_QTY = 0 and PLACE_OF_SUPPLY = '23' and Trans_Type = 'WI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 =18 where TRANS_QTY = 0 and PLACE_OF_SUPPLY != '23' and Trans_Type = 'WI' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE6 = 0,GE7 = 0,GE8 =0 where TRANS_QTY = 0 and Trans_Type = 'WI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'WI' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'WI' and GST_NO is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //TATA Jobcard Header

                //TATA Jobcard Header Cancellation

                else if (DrpFile.SelectedItem.Text == "TATA D365 gd_fdi_trans_JOB_Card_Header_Cancel")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[16] {

                    new DataColumn("Invoice_Date",typeof(string)),
                    new DataColumn("Invoice Cancelled Date",typeof(string)),
                    new DataColumn("Invoice_No",typeof(string)),
                    new DataColumn("Job Card No",typeof(string)),
                    new DataColumn("Invoice_Status", typeof(string)),
                    new DataColumn("Discount Labour", typeof(string)),
                    new DataColumn("Labour Invoice Amout", typeof(string)),
                    new DataColumn("GSTIN", typeof(string)),
                    new DataColumn("Place Of Supply", typeof(string)),
                    new DataColumn("Account_Name", typeof(string)),
                    new DataColumn("Jobs CGST", typeof(string)),
                    new DataColumn("Jobs SGST", typeof(string)),
                    new DataColumn("Jobs IGST", typeof(string)),
                    new DataColumn("Account_Code", typeof(string)),
                    new DataColumn("Narration", typeof(string)),
                    new DataColumn("SR TYPE", typeof(string)),


                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans";

                            sqlBulkCopy.ColumnMappings.Add("Invoice Cancelled Date", "TRANS_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Job Card No", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "TRANS_SEGMENT");
                            sqlBulkCopy.ColumnMappings.Add("Discount Labour", "GE9");
                            sqlBulkCopy.ColumnMappings.Add("Labour Invoice Amount", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NO");
                            sqlBulkCopy.ColumnMappings.Add("Place Of Supply", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Account_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Jobs CGST", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("Jobs SGST", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("Jobs IGST", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("Account_Code", "CUST_ID");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "GE15");
                            sqlBulkCopy.ColumnMappings.Add("SR TYPE", "PAYMENT_FOR");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataMSIL("update gd_fdi_trans set PARENT_GROUP = 'TATA',DEALER_MAP_CD = 23,OUTLET_CD = 'MP',COMP_FA = 'TATA',TRANS_TYPE = 'WC',SERVICE_AMOUNT=0,TRANS_QTY = 0,AX_FLAG = 0 where AX_FLAG is null");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE4 = replace(GE4,'Rs.',''),GE9 = replace(GE9,'Rs.','') where TRANS_TYPE = 'WC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE4 = replace(GE4,',',''),GE9 = replace(GE9,',',''),GE1 = replace(GE1,'Rs.',''),GE2 = replace(GE2,'Rs.',''),GE3 = replace(GE3,'Rs.','') where TRANS_TYPE = 'WC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set TAXABLE_VALUE = GE4,DISCOUNT = GE9 where TRANS_QTY = 0 and TRANS_TYPE = 'WC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GD_FDI_TRANS_ID=UTD,PLACE_OF_SUPPLY = left(GE5,2),Basic_Price = TAXABLE_VALUE,HSN_NO= '998714' where TRANS_QTY = 0 and TRANS_TYPE = 'WC' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'INRSR',LOC_CD = 'INR' where AX_FLAG = 0 and trans_type = 'WC' and trans_id like 'IPREIN%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'BPSSR',LOC_CD = 'BPS' where AX_FLAG = 0 and trans_type = 'WC' and trans_id like 'IPREBO%'");
                            db.ExecuteDataMSIL("update gd_fdi_trans set MUL_DEALER_CD = 'VIDSR',LOC_CD = 'VID' where AX_FLAG = 0 and trans_type = 'WC' and trans_id like 'IPREAB%'");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 9,GE12 = 9,GE13 =0 where TRANS_QTY = 0 and PLACE_OF_SUPPLY = '23' and Trans_Type = 'WC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GE11 = 0,GE12 = 0,GE13 =18 where TRANS_QTY = 0 and PLACE_OF_SUPPLY != '23' and Trans_Type = 'WC' and AX_FLAG = 0");

                            db.ExecuteDataMSIL("update gd_fdi_trans set GE6 = 0,GE7 = 0,GE8 =0 where TRANS_QTY = 0 and Trans_Type = 'WC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set created_date = getdate() where TRANS_TYPE = 'WC' and AX_FLAG = 0");
                            db.ExecuteDataMSIL("update gd_fdi_trans set GST_NO = '' where AX_FLAG = 0 and trans_type = 'WC' and GST_NO is null");
                            //db.ExecuteDataMSIL("update gd_fdi_trans set TRANS_ID = concat(TRANS_ID,'R') where TRANS_TYPE = 'WC' and AX_FLAG = 0");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //TATA Jobcard Header Cancellation

                //else if (DrpFile.SelectedItem.Text == "TATA LLP Workshop Customer")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[9] {
                //    //new DataColumn("Date", typeof(string)),
                //    new DataColumn("Customer_Code",typeof(string)),
                //    new DataColumn("Customer_Name", typeof(string)),
                //    new DataColumn("Addr_L_1", typeof(string)),
                //    new DataColumn("Addr_L_2",typeof(string)),
                //    new DataColumn("City", typeof(string)),
                //    new DataColumn("State", typeof(string)),
                //    new DataColumn("Pin_Code",typeof(string)),
                //    new DataColumn("Phone",typeof(string)),
                //    new DataColumn("GSTIN", typeof(string)),

                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans_customer_PMLPWI";
                //            sqlBulkCopy.ColumnMappings.Add("Customer_Code", "CUST_ID");
                //            sqlBulkCopy.ColumnMappings.Add("Customer_Name", "CUST_NAME");
                //            sqlBulkCopy.ColumnMappings.Add("Addr_L_1", "RES_ADDRESS1");
                //            sqlBulkCopy.ColumnMappings.Add("Addr_L_2", "RES_ADDRESS2");
                //            sqlBulkCopy.ColumnMappings.Add("City", "RES_CITY");
                //            sqlBulkCopy.ColumnMappings.Add("State", "STATE");
                //            sqlBulkCopy.ColumnMappings.Add("Pin_Code", "RES_PIN_CD");
                //            sqlBulkCopy.ColumnMappings.Add("Phone", "MOBILE2");
                //            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GST_NUM");
                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //        }
                //        db.ExecuteDataMSIL("update gd_fdi_trans_customer_PMLPWI set MUL_DEALER_CD = 'PMLPSR',LOC_CD = 'IND',OUTLET_CD = 'IND',AX_FLAG = 0 where AX_FLAG is null");

                //        con.Close();
                //        lblmsg.Text = "Record uploaded Sucessfully!";
                //    }
                //}




                //WS Header import

                //else if (DrpFile.SelectedItem.Text == "TATA LLP WS Header")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[57] {
                //    //new DataColumn("Date", typeof(string)),
                //    new DataColumn("Invoice_No",typeof(string)),
                //    new DataColumn("Invoice_Date",typeof(DateTime)),
                //    new DataColumn("Invoice_Status",typeof(string)),
                //    new DataColumn("JobCardNo",typeof(string)),
                //    new DataColumn("Account_Name",typeof(string)),
                //    new DataColumn("FullName",typeof(string)),
                //    new DataColumn("Customer_Code",typeof(string)),
                //    new DataColumn("Account_Code",typeof(string)),
                //    new DataColumn("GSTIN",typeof(string)),
                //    new DataColumn("InvoiceType",typeof(string)),
                //    new DataColumn("ModeOfPayment",typeof(string)),
                //    new DataColumn("LabourInvoiceAmount",typeof(string)),
                //    new DataColumn("DiscountLabour",typeof(string)),
                //    new DataColumn("OtherChargesLabour",typeof(string)),
                //    new DataColumn("TotalLabourAmount",typeof(string)),
                //    new DataColumn("TotalPartsAmount",typeof(string)),
                //    new DataColumn("DiscountJobParts",typeof(string)),
                //    new DataColumn("OtherCharges",typeof(string)),
                //    new DataColumn("SparesInvoiceAmount",typeof(string)),
                //    new DataColumn("FinalInvoiceAmount_Consolidated",typeof(string)),
                //    new DataColumn("Narration",typeof(string)),
                //    new DataColumn("Division",typeof(string)),
                //    new DataColumn("ServiceTax",typeof(string)),
                //    //new DataColumn("WCT",typeof(string)),
                //    //new DataColumn("CessTax",typeof(string)),
                //    //new DataColumn("SnHE",typeof(string)),
                //    //new DataColumn("T7",typeof(string)),
                //    //new DataColumn("EntryTax",typeof(string)),
                //    //new DataColumn("TollTax",typeof(string)),
                //    //new DataColumn("ResaleTax",typeof(string)),
                //    //new DataColumn("TurnoverTax",typeof(string)),
                //    //new DataColumn("Road_Cess_and_Infrastructure_Cess",typeof(string)),
                //    new DataColumn("PartsAmount",typeof(string)),
                //    new DataColumn("LubricantAmount",typeof(string)),
                //    new DataColumn("JobsCGST",typeof(string)),
                //    new DataColumn("JobsSGST",typeof(string)),
                //    new DataColumn("JobsUTGST",typeof(string)),
                //    new DataColumn("JobsIGST",typeof(string)),
                //    new DataColumn("PartsCGST",typeof(string)),
                //    new DataColumn("PartsSGST",typeof(string)),
                //    new DataColumn("PartsUTGST",typeof(string)),
                //    new DataColumn("PartsIGST",typeof(string)),
                //    new DataColumn("StateCode",typeof(string)),
                //    new DataColumn("TCS",typeof(string)),
                //    new DataColumn("TCSAssessableAmount",typeof(string)),
                //    new DataColumn("FinalTCSAmount",typeof(string)),
                //    //new DataColumn("SwachhBharatCessAmt",typeof(string)),
                //    //new DataColumn("KrishiKalyanCessAmt",typeof(string)),
                //    new DataColumn("InvoiceCancelledDate",typeof(DateTime)),
                //    new DataColumn("PlaceofSupply",typeof(string)),
                //    //new DataColumn("Octroi",typeof(string)),
                //    //new DataColumn("LST",typeof(string)),
                //    //new DataColumn("Surcharge",typeof(string)),
                //    //new DataColumn("OutputVAT125",typeof(string)),
                //    //new DataColumn("OutputVAT20",typeof(string)),
                //    //new DataColumn("OutputVAT15",typeof(string)),
                //    //new DataColumn("OutputVAT4",typeof(string)),
                //    new DataColumn("TMVATClass1",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt1",typeof(string)),
                //    new DataColumn("TMVATClass2",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt2",typeof(string)),
                //    new DataColumn("TMVATClass3",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt3",typeof(string)),
                //    new DataColumn("TMVATClass4",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt4",typeof(string)),
                //    //new DataColumn("OtherTaxAmount",typeof(string)),
                //    new DataColumn("CustomerSTTINNo",typeof(string)),
                //    new DataColumn("SRType",typeof(string)),
                //    new DataColumn("Vat_WCT_Tax",typeof(string)),
                //    //new DataColumn("OutputVAT14",typeof(string)),
                //    //new DataColumn("OutputVAT145",typeof(string)),
                //    new DataColumn("TMVATClass5",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt5",typeof(string)),
                //    new DataColumn("TMVATClass6",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt6",typeof(string)),
                //    //new DataColumn("OutputVAT135",typeof(string)),
                //    new DataColumn("TMVATClass7",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt7",typeof(string)),
                //    //new DataColumn("OutputVAT13",typeof(string)),
                //    new DataColumn("TMVATClass8",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt8",typeof(string)),
                //    //new DataColumn("OutputVAT5",typeof(string)),
                //    new DataColumn("TMVATClass9",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt9",typeof(string)),
                //    //new DataColumn("OutputVAT1375",typeof(string)),
                //    new DataColumn("TMVATClass10",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt10",typeof(string)),
                //    //new DataColumn("OutputVAT10",typeof(string)),
                //    new DataColumn("TMVATClass11",typeof(string)),
                //    //new DataColumn("VATAssessibleAmt11",typeof(string)),
                //    //new DataColumn("JobsKeralaFloodCess",typeof(string)),
                //    //new DataColumn("PartsKeralaFloodCess",typeof(string)),
                //    //new DataColumn("KeralaCessAmt",typeof(string)),
                //    new DataColumn("IRN",typeof(string)),
                //    new DataColumn("IRNDate",typeof(DateTime)),
                //    new DataColumn("IRNStatus",typeof(string)),
                //    new DataColumn("TotalInvoiceAmount_Payable",typeof(string)),
                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.PMLP_WSHeader";

                //            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "Invoice_No");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "Invoice_Date");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "Invoice_Status");
                //            sqlBulkCopy.ColumnMappings.Add("JobCardNo", "JobCardNo");
                //            sqlBulkCopy.ColumnMappings.Add("Account_Name", "Account_Name");
                //            sqlBulkCopy.ColumnMappings.Add("FullName", "FullName");
                //            sqlBulkCopy.ColumnMappings.Add("Customer_Code", "Customer_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Account_Code", "Account_Code");
                //            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GSTIN");
                //            sqlBulkCopy.ColumnMappings.Add("InvoiceType", "InvoiceType");
                //            sqlBulkCopy.ColumnMappings.Add("ModeOfPayment", "ModeOfPayment");
                //            sqlBulkCopy.ColumnMappings.Add("LabourInvoiceAmount", "LabourInvoiceAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("DiscountLabour", "DiscountLabour1");
                //            sqlBulkCopy.ColumnMappings.Add("OtherChargesLabour", "OtherChargesLabour1");
                //            sqlBulkCopy.ColumnMappings.Add("TotalLabourAmount", "TotalLabourAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("TotalPartsAmount", "TotalPartsAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("DiscountJobParts", "DiscountJobParts1");
                //            sqlBulkCopy.ColumnMappings.Add("OtherCharges", "OtherCharges1");
                //            sqlBulkCopy.ColumnMappings.Add("SparesInvoiceAmount", "SparesInvoiceAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("FinalInvoiceAmount_Consolidated", "FinalInvoiceAmount_Consolidated1");
                //            sqlBulkCopy.ColumnMappings.Add("Narration", "Narration");
                //            sqlBulkCopy.ColumnMappings.Add("Division", "Division");
                //            sqlBulkCopy.ColumnMappings.Add("ServiceTax", "ServiceTax1");
                //            //sqlBulkCopy.ColumnMappings.Add("WCT", "WCT");
                //            //sqlBulkCopy.ColumnMappings.Add("CessTax", "CessTax");
                //            //sqlBulkCopy.ColumnMappings.Add("SnHE", "SnHE");
                //            //sqlBulkCopy.ColumnMappings.Add("T7", "T7");
                //            //sqlBulkCopy.ColumnMappings.Add("EntryTax", "EntryTax");
                //            //sqlBulkCopy.ColumnMappings.Add("TollTax", "TollTax");
                //            //sqlBulkCopy.ColumnMappings.Add("ResaleTax", "ResaleTax");
                //            //sqlBulkCopy.ColumnMappings.Add("TurnoverTax", "TurnoverTax");
                //            //sqlBulkCopy.ColumnMappings.Add("Road_Cess_and_Infrastructure_Cess", "Road_Cess_and_Infrastructure_Cess");
                //            sqlBulkCopy.ColumnMappings.Add("PartsAmount", "PartsAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("LubricantAmount", "LubricantAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("JobsCGST", "JobsCGST1");
                //            sqlBulkCopy.ColumnMappings.Add("JobsSGST", "JobsSGST1");
                //            sqlBulkCopy.ColumnMappings.Add("JobsUTGST", "JobsUTGST1");
                //            sqlBulkCopy.ColumnMappings.Add("JobsIGST", "JobsIGST1");
                //            sqlBulkCopy.ColumnMappings.Add("PartsCGST", "PartsCGST1");
                //            sqlBulkCopy.ColumnMappings.Add("PartsSGST", "PartsSGST1");
                //            sqlBulkCopy.ColumnMappings.Add("PartsUTGST", "PartsUTGST1");
                //            sqlBulkCopy.ColumnMappings.Add("PartsIGST", "PartsIGST1");
                //            sqlBulkCopy.ColumnMappings.Add("StateCode", "StateCode");
                //            sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
                //            sqlBulkCopy.ColumnMappings.Add("TCSAssessableAmount", "TCSAssessableAmount1");
                //            sqlBulkCopy.ColumnMappings.Add("FinalTCSAmount", "FinalTCSAmount");
                //            //sqlBulkCopy.ColumnMappings.Add("SwachhBharatCessAmt", "SwachhBharatCessAmt");
                //            //sqlBulkCopy.ColumnMappings.Add("KrishiKalyanCessAmt", "KrishiKalyanCessAmt");
                //            sqlBulkCopy.ColumnMappings.Add("InvoiceCancelledDate", "InvoiceCancelledDate");
                //            sqlBulkCopy.ColumnMappings.Add("PlaceofSupply", "PlaceofSupply");
                //            //sqlBulkCopy.ColumnMappings.Add("Octroi", "Octroi");
                //            //sqlBulkCopy.ColumnMappings.Add("LST", "LST");
                //            //sqlBulkCopy.ColumnMappings.Add("Surcharge", "Surcharge");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT125", "OutputVAT125");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT20", "OutputVAT20");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT15", "OutputVAT15");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT4", "OutputVAT4");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass1", "TMVATClass1");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt1", "VATAssessibleAmt1");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass2", "TMVATClass2");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt2", "VATAssessibleAmt2");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass3", "TMVATClass3");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt3", "VATAssessibleAmt3");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass4", "TMVATClass4");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt4", "VATAssessibleAmt4");
                //            //sqlBulkCopy.ColumnMappings.Add("OtherTaxAmount", "OtherTaxAmount");
                //            sqlBulkCopy.ColumnMappings.Add("CustomerSTTINNo", "CustomerSTTINNo");
                //            sqlBulkCopy.ColumnMappings.Add("SRType", "SRType");
                //            sqlBulkCopy.ColumnMappings.Add("Vat_WCT_Tax", "Vat_WCT_Tax");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT14", "OutputVAT14");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT145", "OutputVAT145");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass5", "TMVATClass5");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt5", "VATAssessibleAmt5");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass6", "TMVATClass6");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt6", "VATAssessibleAmt6");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT135", "OutputVAT135");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass7", "TMVATClass7");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt7", "VATAssessibleAmt7");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT13", "OutputVAT13");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass8", "TMVATClass8");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt8", "VATAssessibleAmt8");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT5", "OutputVAT5");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass9", "TMVATClass9");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt9", "VATAssessibleAmt9");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT1375", "OutputVAT1375");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass10", "TMVATClass10");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt10", "VATAssessibleAmt10");
                //            //sqlBulkCopy.ColumnMappings.Add("OutputVAT10", "OutputVAT10");
                //            sqlBulkCopy.ColumnMappings.Add("TMVATClass11", "TMVATClass11");
                //            //sqlBulkCopy.ColumnMappings.Add("VATAssessibleAmt11", "VATAssessibleAmt11");
                //            //sqlBulkCopy.ColumnMappings.Add("JobsKeralaFloodCess", "JobsKeralaFloodCess");
                //            //sqlBulkCopy.ColumnMappings.Add("PartsKeralaFloodCess", "PartsKeralaFloodCess");
                //            //sqlBulkCopy.ColumnMappings.Add("KeralaCessAmt", "KeralaCessAmt");
                //            sqlBulkCopy.ColumnMappings.Add("IRN", "IRN");
                //            sqlBulkCopy.ColumnMappings.Add("IRNDate", "IRNDate");
                //            sqlBulkCopy.ColumnMappings.Add("IRNStatus", "IRNStatus");
                //            sqlBulkCopy.ColumnMappings.Add("TotalInvoiceAmount_Payable", "TotalInvoiceAmount_Payable1");


                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //        }

                //        db.ExecuteDataMSIL("update PMLP_WSHeader set gdstatus = 0 where gdstatus is null");
                //        db.ExecuteDataMSIL("update PMLP_WSHeader set LabourInvoiceAmount = cast(substring(replace(LabourInvoiceAmount1, ',', ''), 4, 10) as decimal(18, 2)) where gdstatus = 0");
                //        //db.ExecuteDataMSIL("update b set  b.MUL_DEALER_CD = a.MUL_DEALER_CD from gd_fdi_trans_PMLP a, gd_fdi_trans_customer_PMLP b where a.utd = b.utd and b.AX_FLAG is null");


                //        con.Close();
                //        lblmsg.Text = "Record uploaded Sucessfully!";
                //    }
                //}

                //WS Line import 

                //else if (DrpFile.SelectedItem.Text == "TATA LLP WS Line")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[51] {
                //    //new DataColumn("Date", typeof(string)),
                //    new DataColumn("Account_Name",typeof(string)),
                //    new DataColumn("Account_Code",typeof(string)),
                //    new DataColumn("Last_Name",typeof(string)),
                //    new DataColumn("First_Name",typeof(string)),
                //    new DataColumn("Customer_Code",typeof(string)),
                //    new DataColumn("Invoice_No",typeof(string)),
                //    new DataColumn("Part",typeof(string)),
                //    new DataColumn("NTA",typeof(string)),
                //    new DataColumn("Quantity",typeof(string)),
                //    new DataColumn("Invoice_Date",typeof(DateTime)),
                //    new DataColumn("Discount",typeof(string)),
                //    new DataColumn("Net_Amount",typeof(string)),
                //    new DataColumn("UOM",typeof(string)),
                //    new DataColumn("JobCard_No",typeof(string)),
                //    new DataColumn("LastUpdatedDate",typeof(DateTime)),
                //    new DataColumn("Invoice_Type",typeof(string)),
                //    new DataColumn("Invoice_Status",typeof(string)),
                //    new DataColumn("Mode_Of_Payment",typeof(string)),
                //    new DataColumn("WareHouseName",typeof(string)),
                //    new DataColumn("ProductCategory",typeof(string)),
                //    new DataColumn("OutputCGST",typeof(string)),
                //    new DataColumn("OutputSGST",typeof(string)),
                //    new DataColumn("OutputUTGST",typeof(string)),
                //    new DataColumn("OutputIGST",typeof(string)),
                //    new DataColumn("CGSTClassification",typeof(string)),
                //    new DataColumn("SGSTClassification",typeof(string)),
                //    new DataColumn("UTGSTClassification",typeof(string)),
                //    new DataColumn("IGSTClassification",typeof(string)),
                //    new DataColumn("CGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("SGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("UTGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("IGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("HSNCode",typeof(string)),
                //    new DataColumn("GSTIN",typeof(string)),
                //    new DataColumn("StateCode",typeof(string)),
                //    new DataColumn("CampaignDiscount",typeof(string)),
                //    new DataColumn("Rate",typeof(string)),
                //    new DataColumn("TaxAmount",typeof(string)),
                //    new DataColumn("TCS",typeof(string)),
                //    new DataColumn("FinalTCSAmount",typeof(string)),
                //    new DataColumn("TCSAssessableAmount",typeof(string)),
                //    new DataColumn("VATClassification",typeof(string)),
                //    new DataColumn("InvoiceCancellationDate",typeof(DateTime)),
                //    new DataColumn("PlaceofSupply",typeof(string)),
                //    new DataColumn("Depreciation",typeof(string)),
                //    new DataColumn("OutputKeralaFloodCess",typeof(string)),
                //    new DataColumn("KeralaFloodCessClassification",typeof(string)),
                //    new DataColumn("KeralaFloodCessAssessibleAmt",typeof(string)),
                //    new DataColumn("IRN",typeof(string)),
                //    new DataColumn("IRNDate",typeof(DateTime)),
                //    new DataColumn("IRNStatus",typeof(string)),


                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.PMLP_WSLine";

                //            sqlBulkCopy.ColumnMappings.Add("Account_Name", "Account_Name");
                //            sqlBulkCopy.ColumnMappings.Add("Account_Code", "Account_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Last_Name", "Last_Name");
                //            sqlBulkCopy.ColumnMappings.Add("First_Name", "First_Name");
                //            sqlBulkCopy.ColumnMappings.Add("Customer_Code", "Customer_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "Invoice_No");
                //            sqlBulkCopy.ColumnMappings.Add("Part", "Part");
                //            sqlBulkCopy.ColumnMappings.Add("NTA", "NTA");
                //            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "Invoice_Date");
                //            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount");
                //            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "Net_Amount");
                //            sqlBulkCopy.ColumnMappings.Add("UOM", "UOM");
                //            sqlBulkCopy.ColumnMappings.Add("JobCard_No", "JobCard_No");
                //            sqlBulkCopy.ColumnMappings.Add("LastUpdatedDate", "LastUpdatedDate");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Type", "Invoice_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "Invoice_Status");
                //            sqlBulkCopy.ColumnMappings.Add("Mode_Of_Payment", "Mode_Of_Payment");
                //            sqlBulkCopy.ColumnMappings.Add("WareHouseName", "WareHouseName");
                //            sqlBulkCopy.ColumnMappings.Add("ProductCategory", "ProductCategory");
                //            sqlBulkCopy.ColumnMappings.Add("OutputCGST", "OutputCGST");
                //            sqlBulkCopy.ColumnMappings.Add("OutputSGST", "OutputSGST");
                //            sqlBulkCopy.ColumnMappings.Add("OutputUTGST", "OutputUTGST");
                //            sqlBulkCopy.ColumnMappings.Add("OutputIGST", "OutputIGST");
                //            sqlBulkCopy.ColumnMappings.Add("CGSTClassification", "CGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("SGSTClassification", "SGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("UTGSTClassification", "UTGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("IGSTClassification", "IGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("CGSTAssessibleAmt", "CGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("SGSTAssessibleAmt", "SGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("UTGSTAssessibleAmt", "UTGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("IGSTAssessibleAmt", "IGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("HSNCode", "HSNCode");
                //            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GSTIN");
                //            sqlBulkCopy.ColumnMappings.Add("StateCode", "StateCode");
                //            sqlBulkCopy.ColumnMappings.Add("CampaignDiscount", "CampaignDiscount");
                //            sqlBulkCopy.ColumnMappings.Add("Rate", "Rate");
                //            sqlBulkCopy.ColumnMappings.Add("TaxAmount", "TaxAmount");
                //            sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
                //            sqlBulkCopy.ColumnMappings.Add("FinalTCSAmount", "FinalTCSAmount");
                //            sqlBulkCopy.ColumnMappings.Add("TCSAssessableAmount", "TCSAssessableAmount");
                //            sqlBulkCopy.ColumnMappings.Add("VATClassification", "VATClassification");
                //            sqlBulkCopy.ColumnMappings.Add("InvoiceCancellationDate", "InvoiceCancellationDate");
                //            sqlBulkCopy.ColumnMappings.Add("PlaceofSupply", "PlaceofSupply");
                //            sqlBulkCopy.ColumnMappings.Add("Depreciation", "Depreciation");
                //            sqlBulkCopy.ColumnMappings.Add("OutputKeralaFloodCess", "OutputKeralaFloodCess");
                //            sqlBulkCopy.ColumnMappings.Add("KeralaFloodCessClassification", "KeralaFloodCessClassification");
                //            sqlBulkCopy.ColumnMappings.Add("KeralaFloodCessAssessibleAmt", "KeralaFloodCessAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("IRN", "IRN");
                //            sqlBulkCopy.ColumnMappings.Add("IRNDate", "IRNDate");
                //            sqlBulkCopy.ColumnMappings.Add("IRNStatus", "IRNStatus");

                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //        }

                //        db.ExecuteDataMSIL("update PMLP_WSLine set gdstatus = 0 where gdstatus is null");
                //        // Insert Line
                //        str = "insert into gd_fdi_trans_PMLPWI (LOC_CD,MUL_DEALER_CD,OUTLET_CD,TRANS_TYPE,TRANS_DATE,TRANS_ID,TRANS_REF_NUM,TRANS_REF_DATE,TRANS_QTY,BASIC_PRICE,DISCOUNT,TAXABLE_VALUE,GST_NO,PLACE_OF_SUPPLY,CUST_NAME,GE1,created_date,CUST_ID,AX_FLAG)";
                //        str += "select 'IND','PMLPSR','IND','WI',Invoice_Date,Invoice_No,JobCard_No,LastUpdatedDate,Quantity,Net_Amount,Discount,Net_Amount,GSTIN,PlaceofSupply,Account_Name,Part,getdate(),Account_Code,0  from PMLP_WSLine where gdstatus = 0";
                //        db.ExecuteDataMSIL(str);

                //        db.ExecuteDataMSIL("update PMLP_WSLine set gdstatus = 1 where gdstatus = 0");
                //        db.ExecuteDataMSIL("update b set  b.HSN_No = a.HSN_Code from HARISH_PRT_new a, gd_fdi_trans_PMLPWI b where a.Part = b.GE1 and b.AX_FLAG = 0");

                //        // Insert Labour
                //        str = "insert into gd_fdi_trans_PMLPWI (LOC_CD,MUL_DEALER_CD,OUTLET_CD,TRANS_TYPE,TRANS_DATE,TRANS_ID,TRANS_REF_NUM,TRANS_REF_DATE,TRANS_QTY,BASIC_PRICE,DISCOUNT,TAXABLE_VALUE,GST_NO,PLACE_OF_SUPPLY,CUST_NAME,GE1,created_date,CUST_ID,HSN_NO,AX_FLAG)";
                //        str += "select 'IND','PMLPSR','IND','WI',Invoice_Date,Invoice_No,'','',1,LabourInvoiceAmount,0,LabourInvoiceAmount,GSTIN,PlaceofSupply,Account_Name,'',getdate(),Account_Code,'99871418',0  from PMLP_WSHeader where gdstatus = 0";
                //        db.ExecuteDataMSIL(str);
                //        db.ExecuteDataMSIL("update PMLP_WSHeader set gdstatus = 1 where gdstatus = 0");

                //        con.Close();
                //        lblmsg.Text = "Record uploaded Sucessfully!";
                //    }
                //}

                //FSC_Receiable
                //else if (DrpFile.SelectedItem.Text == "FSC_Receivable")
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    dtExcelData.Columns.AddRange(new DataColumn[51] {
                //    //new DataColumn("Date", typeof(string)),
                //    new DataColumn("Account_Name",typeof(string)),
                //    new DataColumn("Account_Code",typeof(string)),
                //    new DataColumn("Last_Name",typeof(string)),
                //    new DataColumn("First_Name",typeof(string)),
                //    new DataColumn("Customer_Code",typeof(string)),
                //    new DataColumn("Invoice_No",typeof(string)),
                //    new DataColumn("Part",typeof(string)),
                //    new DataColumn("NTA",typeof(string)),
                //    new DataColumn("Quantity",typeof(string)),
                //    new DataColumn("Invoice_Date",typeof(DateTime)),
                //    new DataColumn("Discount",typeof(string)),
                //    new DataColumn("Net_Amount",typeof(string)),
                //    new DataColumn("UOM",typeof(string)),
                //    new DataColumn("JobCard_No",typeof(string)),
                //    new DataColumn("LastUpdatedDate",typeof(DateTime)),
                //    new DataColumn("Invoice_Type",typeof(string)),
                //    new DataColumn("Invoice_Status",typeof(string)),
                //    new DataColumn("Mode_Of_Payment",typeof(string)),
                //    new DataColumn("WareHouseName",typeof(string)),
                //    new DataColumn("ProductCategory",typeof(string)),
                //    new DataColumn("OutputCGST",typeof(string)),
                //    new DataColumn("OutputSGST",typeof(string)),
                //    new DataColumn("OutputUTGST",typeof(string)),
                //    new DataColumn("OutputIGST",typeof(string)),
                //    new DataColumn("CGSTClassification",typeof(string)),
                //    new DataColumn("SGSTClassification",typeof(string)),
                //    new DataColumn("UTGSTClassification",typeof(string)),
                //    new DataColumn("IGSTClassification",typeof(string)),
                //    new DataColumn("CGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("SGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("UTGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("IGSTAssessibleAmt",typeof(string)),
                //    new DataColumn("HSNCode",typeof(string)),
                //    new DataColumn("GSTIN",typeof(string)),
                //    new DataColumn("StateCode",typeof(string)),
                //    new DataColumn("CampaignDiscount",typeof(string)),
                //    new DataColumn("Rate",typeof(string)),
                //    new DataColumn("TaxAmount",typeof(string)),
                //    new DataColumn("TCS",typeof(string)),
                //    new DataColumn("FinalTCSAmount",typeof(string)),
                //    new DataColumn("TCSAssessableAmount",typeof(string)),
                //    new DataColumn("VATClassification",typeof(string)),
                //    new DataColumn("InvoiceCancellationDate",typeof(DateTime)),
                //    new DataColumn("PlaceofSupply",typeof(string)),
                //    new DataColumn("Depreciation",typeof(string)),
                //    new DataColumn("OutputKeralaFloodCess",typeof(string)),
                //    new DataColumn("KeralaFloodCessClassification",typeof(string)),
                //    new DataColumn("KeralaFloodCessAssessibleAmt",typeof(string)),
                //    new DataColumn("IRN",typeof(string)),
                //    new DataColumn("IRNDate",typeof(DateTime)),
                //    new DataColumn("IRNStatus",typeof(string)),


                //});
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();

                //    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                //    using (SqlConnection con = new SqlConnection(consString))
                //    {
                //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                //        {
                //            sqlBulkCopy.DestinationTableName = "dbo.PMLP_WSLine";

                //            sqlBulkCopy.ColumnMappings.Add("Account_Name", "Account_Name");
                //            sqlBulkCopy.ColumnMappings.Add("Account_Code", "Account_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Last_Name", "Last_Name");
                //            sqlBulkCopy.ColumnMappings.Add("First_Name", "First_Name");
                //            sqlBulkCopy.ColumnMappings.Add("Customer_Code", "Customer_Code");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_No", "Invoice_No");
                //            sqlBulkCopy.ColumnMappings.Add("Part", "Part");
                //            sqlBulkCopy.ColumnMappings.Add("NTA", "NTA");
                //            sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "Invoice_Date");
                //            sqlBulkCopy.ColumnMappings.Add("Discount", "Discount");
                //            sqlBulkCopy.ColumnMappings.Add("Net_Amount", "Net_Amount");
                //            sqlBulkCopy.ColumnMappings.Add("UOM", "UOM");
                //            sqlBulkCopy.ColumnMappings.Add("JobCard_No", "JobCard_No");
                //            sqlBulkCopy.ColumnMappings.Add("LastUpdatedDate", "LastUpdatedDate");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Type", "Invoice_Type");
                //            sqlBulkCopy.ColumnMappings.Add("Invoice_Status", "Invoice_Status");
                //            sqlBulkCopy.ColumnMappings.Add("Mode_Of_Payment", "Mode_Of_Payment");
                //            sqlBulkCopy.ColumnMappings.Add("WareHouseName", "WareHouseName");
                //            sqlBulkCopy.ColumnMappings.Add("ProductCategory", "ProductCategory");
                //            sqlBulkCopy.ColumnMappings.Add("OutputCGST", "OutputCGST");
                //            sqlBulkCopy.ColumnMappings.Add("OutputSGST", "OutputSGST");
                //            sqlBulkCopy.ColumnMappings.Add("OutputUTGST", "OutputUTGST");
                //            sqlBulkCopy.ColumnMappings.Add("OutputIGST", "OutputIGST");
                //            sqlBulkCopy.ColumnMappings.Add("CGSTClassification", "CGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("SGSTClassification", "SGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("UTGSTClassification", "UTGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("IGSTClassification", "IGSTClassification");
                //            sqlBulkCopy.ColumnMappings.Add("CGSTAssessibleAmt", "CGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("SGSTAssessibleAmt", "SGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("UTGSTAssessibleAmt", "UTGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("IGSTAssessibleAmt", "IGSTAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("HSNCode", "HSNCode");
                //            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GSTIN");
                //            sqlBulkCopy.ColumnMappings.Add("StateCode", "StateCode");
                //            sqlBulkCopy.ColumnMappings.Add("CampaignDiscount", "CampaignDiscount");
                //            sqlBulkCopy.ColumnMappings.Add("Rate", "Rate");
                //            sqlBulkCopy.ColumnMappings.Add("TaxAmount", "TaxAmount");
                //            sqlBulkCopy.ColumnMappings.Add("TCS", "TCS");
                //            sqlBulkCopy.ColumnMappings.Add("FinalTCSAmount", "FinalTCSAmount");
                //            sqlBulkCopy.ColumnMappings.Add("TCSAssessableAmount", "TCSAssessableAmount");
                //            sqlBulkCopy.ColumnMappings.Add("VATClassification", "VATClassification");
                //            sqlBulkCopy.ColumnMappings.Add("InvoiceCancellationDate", "InvoiceCancellationDate");
                //            sqlBulkCopy.ColumnMappings.Add("PlaceofSupply", "PlaceofSupply");
                //            sqlBulkCopy.ColumnMappings.Add("Depreciation", "Depreciation");
                //            sqlBulkCopy.ColumnMappings.Add("OutputKeralaFloodCess", "OutputKeralaFloodCess");
                //            sqlBulkCopy.ColumnMappings.Add("KeralaFloodCessClassification", "KeralaFloodCessClassification");
                //            sqlBulkCopy.ColumnMappings.Add("KeralaFloodCessAssessibleAmt", "KeralaFloodCessAssessibleAmt");
                //            sqlBulkCopy.ColumnMappings.Add("IRN", "IRN");
                //            sqlBulkCopy.ColumnMappings.Add("IRNDate", "IRNDate");
                //            sqlBulkCopy.ColumnMappings.Add("IRNStatus", "IRNStatus");

                //            con.Open();
                //            sqlBulkCopy.WriteToServer(dtExcelData);
                //        }

                //        db.ExecuteDataMSIL("update PMLP_WSLine set gdstatus = 0 where gdstatus is null");
                //        // Insert Line
                //        str = "insert into gd_fdi_trans_PMLPWI (LOC_CD,MUL_DEALER_CD,OUTLET_CD,TRANS_TYPE,TRANS_DATE,TRANS_ID,TRANS_REF_NUM,TRANS_REF_DATE,TRANS_QTY,BASIC_PRICE,DISCOUNT,TAXABLE_VALUE,GST_NO,PLACE_OF_SUPPLY,CUST_NAME,GE1,created_date,CUST_ID,AX_FLAG)";
                //        str += "select 'IND','PMLPSR','IND','WI',Invoice_Date,Invoice_No,JobCard_No,LastUpdatedDate,Quantity,Net_Amount,Discount,Net_Amount,GSTIN,PlaceofSupply,Account_Name,Part,getdate(),Account_Code,0  from PMLP_WSLine where gdstatus = 0";
                //        db.ExecuteDataMSIL(str);

                //        db.ExecuteDataMSIL("update PMLP_WSLine set gdstatus = 1 where gdstatus = 0");
                //        db.ExecuteDataMSIL("update b set  b.HSN_No = a.HSN_Code from HARISH_PRT_new a, gd_fdi_trans_PMLPWI b where a.Part = b.GE1 and b.AX_FLAG = 0");

                //        // Insert Labour
                //        str = "insert into gd_fdi_trans_PMLPWI (LOC_CD,MUL_DEALER_CD,OUTLET_CD,TRANS_TYPE,TRANS_DATE,TRANS_ID,TRANS_REF_NUM,TRANS_REF_DATE,TRANS_QTY,BASIC_PRICE,DISCOUNT,TAXABLE_VALUE,GST_NO,PLACE_OF_SUPPLY,CUST_NAME,GE1,created_date,CUST_ID,HSN_NO,AX_FLAG)";
                //        str += "select 'IND','PMLPSR','IND','WI',Invoice_Date,Invoice_No,'','',1,LabourInvoiceAmount,0,LabourInvoiceAmount,GSTIN,PlaceofSupply,Account_Name,'',getdate(),Account_Code,'99871418',0  from PMLP_WSHeader where gdstatus = 0";
                //        db.ExecuteDataMSIL(str);
                //        db.ExecuteDataMSIL("update PMLP_WSHeader set gdstatus = 1 where gdstatus = 0");

                //        con.Close();
                //        lblmsg.Text = "Record uploaded Sucessfully!";
                //    }
                //}

                //FSC_Receiable




            }
        }
        else
            Functions.MsgBox("Please Select File to Import !");
    }

    protected void btnIRNImport_Click(object sender, EventArgs e)
    {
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
                if (DrpFile.SelectedItem.Text == "IRN Details")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[11] {
                    new DataColumn("GSTIN",typeof(string)),
                    new DataColumn("Ack No",typeof(string)),
                    new DataColumn("Ack Date",typeof(string)),
                    new DataColumn("Doc No",typeof(string)),
                    new DataColumn("Doc Date",typeof(string)),
                    new DataColumn("Doc Type",typeof(string)),
                    new DataColumn("Inv Value",typeof(string)),
                    new DataColumn("Recipient GSTIN",typeof(string)),
                    new DataColumn("Status",typeof(string)),
                    new DataColumn("IRN",typeof(string)),
                    new DataColumn("SignedQrCOde",typeof(string)),
            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis4"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.einv_generate_resp";

                            //[OPTIONAL]: Map the Excel columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("GSTIN", "GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Ack No", "AckNo");
                            sqlBulkCopy.ColumnMappings.Add("Ack Date", "AckDate");
                            sqlBulkCopy.ColumnMappings.Add("Doc No", "DocNo");
                            sqlBulkCopy.ColumnMappings.Add("Doc Date", "DocDate");
                            sqlBulkCopy.ColumnMappings.Add("Doc Type", "DocType");
                            sqlBulkCopy.ColumnMappings.Add("Inv Value", "Inv_Value");
                            sqlBulkCopy.ColumnMappings.Add("Recipient GSTIN", "Cust_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Status", "Status");
                            sqlBulkCopy.ColumnMappings.Add("IRN", "Irn");
                            sqlBulkCopy.ColumnMappings.Add("SignedQrCOde", "SignedQRCode");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
            }
        }
        else
            Functions.MsgBox("Please Select File to Import !");
    }

    protected void btnAutoDebit_Click(object sender, EventArgs e)
    {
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
                if (DrpFile.SelectedItem.Text == "Auto Debit")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[18] {
                    new DataColumn("REQUEST_ID",typeof(string)),
                    new DataColumn("POLICY_NO",typeof(string)),
                    new DataColumn("TRANSACTION_ID",typeof(string)),
                    new DataColumn("Customer_Name",typeof(string)),
                    new DataColumn("Registration_No",typeof(string)),
                    new DataColumn("TRANSACTION_OUTLET",typeof(string)),
                    new DataColumn("TRANSACTION_TYPE",typeof(string)),
                    new DataColumn("TRANSACTION_AMOUNT",typeof(string)),
                    new DataColumn("DESCRIPTION",typeof(string)),
                    new DataColumn("TRANS/AMNT_DEDUCTION DATE",typeof(string)),
                    new DataColumn("720858",typeof(string)),
                    new DataColumn("DSE_Name",typeof(string)),
                    new DataColumn("Remarks",typeof(string)),
                    new DataColumn("Receipt_No",typeof(string)),
                    new DataColumn("Receipt_Date",typeof(string)),
                    new DataColumn("Amount",typeof(string)),
                    new DataColumn("Location",typeof(string)),
                    new DataColumn("Master",typeof(string)),
            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.gd_fdi_trans_AutoDebit";

                            //[OPTIONAL]: Map the Excel columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("REQUEST_ID", "PAYMENT_FOR");
                            sqlBulkCopy.ColumnMappings.Add("POLICY_NO", "TRANS_REF_NUM");
                            sqlBulkCopy.ColumnMappings.Add("TRANSACTION_ID", "TRANS_ID");
                            sqlBulkCopy.ColumnMappings.Add("Customer_Name", "CUST_NAME");
                            sqlBulkCopy.ColumnMappings.Add("Registration_No", "GE1");
                            sqlBulkCopy.ColumnMappings.Add("TRANSACTION_OUTLET", "MUL_DEALER_CD");
                            sqlBulkCopy.ColumnMappings.Add("TRANSACTION_TYPE", "TRANS_TYPE");
                            sqlBulkCopy.ColumnMappings.Add("TRANSACTION_AMOUNT", "TAXABLE_VALUE");
                            sqlBulkCopy.ColumnMappings.Add("DESCRIPTION", "GE2");
                            sqlBulkCopy.ColumnMappings.Add("TRANS/AMNT_DEDUCTION DATE", "TRANS_REF_DATE");
                            sqlBulkCopy.ColumnMappings.Add("720858", "GE3");
                            sqlBulkCopy.ColumnMappings.Add("DSE_Name", "EXECUTIVE");
                            sqlBulkCopy.ColumnMappings.Add("Remarks", "GE4");
                            sqlBulkCopy.ColumnMappings.Add("Receipt_No", "GE5");
                            sqlBulkCopy.ColumnMappings.Add("Receipt_Date", "GE6");
                            sqlBulkCopy.ColumnMappings.Add("Amount", "GE7");
                            sqlBulkCopy.ColumnMappings.Add("Location", "GE8");
                            sqlBulkCopy.ColumnMappings.Add("Master", "GE9");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
            }
        }
        else
            Functions.MsgBox("Please Select File to Import !");
    }

    protected void btnEwayBill_Click(object sender, EventArgs e)
    {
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
                if (DrpFile.SelectedItem.Text == "EwayBill_Inward")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[29] { new DataColumn("EWB No", typeof(string)),

                    new DataColumn("EWB Date",typeof(DateTime)),
                    new DataColumn("Supply Type",typeof(string)),
                    new DataColumn("DocNo",typeof(string)),
                    new DataColumn("DocDate",typeof(DateTime)),
                    new DataColumn("DocType",typeof(string)),
                    new DataColumn("Other Party GSTIN",typeof(string)),
                    new DataColumn("Transporter Details",typeof(string)),
                    new DataColumn("From GSTIN",typeof(string)),
                    new DataColumn("TO GSTIN", typeof(string)),
                    new DataColumn("From GSTIN Info",typeof(string)),
                    new DataColumn("TO GSTIN Info", typeof(string)),
                    new DataColumn("status",typeof(string)),
                    new DataColumn("No of Items", typeof(string)),
                    new DataColumn("Main HSN Code", typeof(string)),
                    new DataColumn("Main HSN Desc", typeof(string)),
                    new DataColumn("Assessable Value",typeof(string)),
                    new DataColumn("SGST Value", typeof(string)),
                    new DataColumn("CGST Value",typeof(string)),
                    new DataColumn("IGST Value", typeof(string)),
                    new DataColumn("CESS Value", typeof(string)),
                    new DataColumn("CESS NonAdvol Value", typeof(string)),
                    new DataColumn("Other Value", typeof(string)),
                    new DataColumn("Total Invoice Value",typeof(string)),
                    new DataColumn("Valid Till Date", typeof(DateTime)),
                    new DataColumn("Mode of Generation", typeof(string)),
                    new DataColumn("Cancelled By", typeof(string)),
                    new DataColumn("Cancelled Date", typeof(DateTime)),
                    new DataColumn("IRN", typeof(string)),


                });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis5"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "EwayBill_Inward";
                           
                            sqlBulkCopy.ColumnMappings.Add("EWB No", "EWB_No");
                            sqlBulkCopy.ColumnMappings.Add("EWB Date", "EWB_Date");
                            sqlBulkCopy.ColumnMappings.Add("Supply Type", "Supply_Type");
                            sqlBulkCopy.ColumnMappings.Add("DocNo", "Doc_No");
                            sqlBulkCopy.ColumnMappings.Add("DocDate", "Doc_Date");
                            sqlBulkCopy.ColumnMappings.Add("DocType", "Doc_Type");
                            sqlBulkCopy.ColumnMappings.Add("Other Party GSTIN", "Other_Party_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Transporter Details", "Transporter_Details");
                            sqlBulkCopy.ColumnMappings.Add("From GSTIN", "FromGSTIN");
                            sqlBulkCopy.ColumnMappings.Add("TO GSTIN", "ToGSTIN");
                            sqlBulkCopy.ColumnMappings.Add("From GSTIN Info", "From_GSTIN_Info");
                            sqlBulkCopy.ColumnMappings.Add("TO GSTIN Info", "TO_GSTIN_Info");
                            sqlBulkCopy.ColumnMappings.Add("status", "Ewaystatus");
                            sqlBulkCopy.ColumnMappings.Add("No of Items", "No_of_Items");
                            sqlBulkCopy.ColumnMappings.Add("Main HSN Code", "Main_HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("Main HSN Desc", "Main_HSN_Desc");
                            sqlBulkCopy.ColumnMappings.Add("Assessable Value", "Assessable_Value");
                            sqlBulkCopy.ColumnMappings.Add("SGST Value", "SGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("CGST Value", "CGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("IGST Value", "IGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("CESS Value", "CESS_Value");
                            sqlBulkCopy.ColumnMappings.Add("CESS NonAdvol Value", "CESS_Non_Advol_Value");
                            sqlBulkCopy.ColumnMappings.Add("Other Value", "Other_Value");
                            sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
                            sqlBulkCopy.ColumnMappings.Add("Valid Till Date", "Valid_Till_Date");
                            sqlBulkCopy.ColumnMappings.Add("Mode of Generation", "Mode_of_Generation");
                            sqlBulkCopy.ColumnMappings.Add("Cancelled By", "Cancelled_By");
                            sqlBulkCopy.ColumnMappings.Add("Cancelled Date", "Cancelled_Date");
                            sqlBulkCopy.ColumnMappings.Add("IRN", "IRN");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataEway("update EwayBill_Inward set CompanyGSTIN = '"+ DrpGSTIN.SelectedItem.Text + "' where IsUpload is null");
                            db.ExecuteDataEway("update EwayBill_Inward set IsUpload = 1 where IsUpload is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //outward
                else if (DrpFile.SelectedItem.Text == "EwayBill_Outward")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[28] {

                    new DataColumn("EWB No", typeof(string)),
                    new DataColumn("EWB Date",typeof(DateTime)),
                    new DataColumn("Supply Type",typeof(string)),
                    new DataColumn("DocNo",typeof(string)),
                    new DataColumn("DocDate",typeof(DateTime)),
                    new DataColumn("DocType",typeof(string)),
                    new DataColumn("Other Party GSTIN",typeof(string)),
                    new DataColumn("Transporter Details",typeof(string)),
                    new DataColumn("From GSTIN",typeof(string)),
                    new DataColumn("TO GSTIN", typeof(string)),
                    new DataColumn("From GSTIN Info",typeof(string)),
                    new DataColumn("TO GSTIN Info", typeof(string)),
                    new DataColumn("status",typeof(string)),
                    new DataColumn("No of Items", typeof(string)),
                    new DataColumn("Main HSN Code", typeof(string)),
                    new DataColumn("Main HSN Desc", typeof(string)),
                    new DataColumn("Assessable Value",typeof(string)),
                    new DataColumn("SGST Value", typeof(string)),
                    new DataColumn("CGST Value",typeof(string)),
                    new DataColumn("IGST Value", typeof(string)),
                    new DataColumn("CESS Value", typeof(string)),
                    new DataColumn("CESS NonAdvol Value", typeof(string)),
                    new DataColumn("Other Value", typeof(string)),
                    new DataColumn("Total Invoice Value",typeof(string)),
                    new DataColumn("Valid Till Date", typeof(DateTime)),
                    new DataColumn("Other Party Rejection Status", typeof(string)),
                    new DataColumn("IRN", typeof(string)),
                    new DataColumn("GenMode", typeof(string)),
                    //new DataColumn("Cancelled By", typeof(string)),
                    //new DataColumn("Cancelled Date", typeof(DateTime)),
                    

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis5"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.EwayBill_Outward";

                            sqlBulkCopy.ColumnMappings.Add("EWB No", "EWB_No");
                            sqlBulkCopy.ColumnMappings.Add("EWB Date", "EWB_Date");
                            sqlBulkCopy.ColumnMappings.Add("Supply Type", "Supply_Type");
                            sqlBulkCopy.ColumnMappings.Add("DocNo", "Doc_No");
                            sqlBulkCopy.ColumnMappings.Add("DocDate", "Doc_Date");
                            sqlBulkCopy.ColumnMappings.Add("DocType", "Doc_Type");
                            sqlBulkCopy.ColumnMappings.Add("Other Party GSTIN", "Other_Party_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Transporter Details", "Transporter_Details");
                            sqlBulkCopy.ColumnMappings.Add("From GSTIN", "FromGSTIN");
                            sqlBulkCopy.ColumnMappings.Add("TO GSTIN", "ToGSTIN");
                            sqlBulkCopy.ColumnMappings.Add("From GSTIN Info", "From_GSTIN_Info");
                            sqlBulkCopy.ColumnMappings.Add("TO GSTIN Info", "TO_GSTIN_Info");
                            sqlBulkCopy.ColumnMappings.Add("status", "Ewaystatus");
                            sqlBulkCopy.ColumnMappings.Add("No of Items", "No_of_Items");
                            sqlBulkCopy.ColumnMappings.Add("Main HSN Code", "Main_HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("Main HSN Desc", "Main_HSN_Desc");
                            sqlBulkCopy.ColumnMappings.Add("Assessable Value", "Assessable_Value");
                            sqlBulkCopy.ColumnMappings.Add("SGST Value", "SGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("CGST Value", "CGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("IGST Value", "IGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("CESS Value", "CESS_Value");
                            sqlBulkCopy.ColumnMappings.Add("CESS NonAdvol Value", "CESS_Non_Advol_Value");
                            sqlBulkCopy.ColumnMappings.Add("Other Value", "Other_Value");
                            sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
                            sqlBulkCopy.ColumnMappings.Add("Valid Till Date", "Valid_Till_Date");
                            sqlBulkCopy.ColumnMappings.Add("Other Party Rejection Status", "Rejection_Status");
                            //sqlBulkCopy.ColumnMappings.Add("Cancelled By", "Cancelled_By");
                            //sqlBulkCopy.ColumnMappings.Add("Cancelled Date", "Cancelled_Date");
                            sqlBulkCopy.ColumnMappings.Add("IRN", "IRN");
                            sqlBulkCopy.ColumnMappings.Add("GenMode", "Mode_of_Generation");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataEway("update EwayBill_Outward set CompanyGSTIN = '" + DrpGSTIN.SelectedItem.Text + "' where IsUpload is null");
                            db.ExecuteDataEway("update EwayBill_Outward set IsUpload = 1 where IsUpload is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //outward

                //Other

                else if (DrpFile.SelectedItem.Text == "EwayBill_Other")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[34] {

                    new DataColumn("EWBNo", typeof(string)),
                    new DataColumn("EWB Date",typeof(DateTime)),
                    new DataColumn("Supply Type",typeof(string)),
                    new DataColumn("Sub Supply Type",typeof(string)),
                    new DataColumn("Doc No",typeof(string)),
                    new DataColumn("Doc Date",typeof(DateTime)),
                    new DataColumn("Doc Type",typeof(string)),
                    new DataColumn("Generated By",typeof(string)),
                    new DataColumn("From GSTIN",typeof(string)),
                    new DataColumn("From Trader Name",typeof(string)),
                    new DataColumn("From Address",typeof(string)),
                    new DataColumn("From Place",typeof(string)),
                    new DataColumn("From Pincode",typeof(string)),
                    new DataColumn("To GSTIN",typeof(string)),
                    new DataColumn("To Trader Name",typeof(string)),
                    new DataColumn("To Address",typeof(string)),
                    new DataColumn("To Place",typeof(string)),
                    new DataColumn("To Pincode",typeof(string)),
                    new DataColumn("status",typeof(string)),
                    new DataColumn("No of Items", typeof(string)),
                    new DataColumn("Main HSN Code", typeof(string)),
                    new DataColumn("HSN Desc", typeof(string)),
                    new DataColumn("Assessable Value",typeof(string)),
                    new DataColumn("SGST Value", typeof(string)),
                    new DataColumn("CGST Value",typeof(string)),
                    new DataColumn("IGST Value", typeof(string)),
                    new DataColumn("CESS Value", typeof(string)),
                    new DataColumn("CESS NonAdvol Value", typeof(string)),
                    new DataColumn("Other Value", typeof(string)),
                    new DataColumn("Total Invoice Value",typeof(string)),
                    new DataColumn("Valid Till Date", typeof(DateTime)),
                    new DataColumn("Mode of GEN", typeof(string)),
                    //new DataColumn("Cancelled By", typeof(string)),
                    //new DataColumn("Cancelled Date", typeof(DateTime)),
                    new DataColumn("IRN", typeof(string)),
                    new DataColumn("Source", typeof(string)),

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis5"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.EwayBill_Other";

                            sqlBulkCopy.ColumnMappings.Add("EWB No", "EWB_No");
                            sqlBulkCopy.ColumnMappings.Add("EWB Date", "EWB_Date");
                            sqlBulkCopy.ColumnMappings.Add("Supply Type", "Supply_Type");
                            sqlBulkCopy.ColumnMappings.Add("Sub Supply Type", "Sub_Supply_Type");
                            sqlBulkCopy.ColumnMappings.Add("DocNo", "Doc_No");
                            sqlBulkCopy.ColumnMappings.Add("DocDate", "Doc_Date");
                            sqlBulkCopy.ColumnMappings.Add("DocType", "Doc_Type");
                            sqlBulkCopy.ColumnMappings.Add("Other Party GSTIN", "Other_Party_GSTIN");
                            sqlBulkCopy.ColumnMappings.Add("Transporter Details", "Transporter_Details");
                            sqlBulkCopy.ColumnMappings.Add("From GSTIN Info", "From_GSTIN_Info");
                            sqlBulkCopy.ColumnMappings.Add("TO GSTIN Info", "TO_GSTIN_Info");
                            sqlBulkCopy.ColumnMappings.Add("status", "Ewaystatus");
                            sqlBulkCopy.ColumnMappings.Add("No of Items", "No_of_Items");
                            sqlBulkCopy.ColumnMappings.Add("Main HSN Code", "Main_HSN_Code");
                            sqlBulkCopy.ColumnMappings.Add("Main HSN Desc", "Main_HSN_Desc");
                            sqlBulkCopy.ColumnMappings.Add("Assessable Value", "Assessable_Value");
                            sqlBulkCopy.ColumnMappings.Add("SGST Value", "SGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("CGST Value", "CGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("IGST Value", "IGST_Value");
                            sqlBulkCopy.ColumnMappings.Add("CESS Value", "CESS_Value");
                            sqlBulkCopy.ColumnMappings.Add("CESS NonAdvol Value", "CESS_Non_Advol_Value");
                            sqlBulkCopy.ColumnMappings.Add("Other Value", "Other_Value");
                            sqlBulkCopy.ColumnMappings.Add("Total Invoice Value", "Total_Invoice_Value");
                            sqlBulkCopy.ColumnMappings.Add("Valid Till Date", "Valid_Till_Date");
                            sqlBulkCopy.ColumnMappings.Add("Mode of Generation", "Mode_of_Generation");
                            sqlBulkCopy.ColumnMappings.Add("Cancelled By", "Cancelled_By");
                            sqlBulkCopy.ColumnMappings.Add("Cancelled Date", "Cancelled_Date");
                            sqlBulkCopy.ColumnMappings.Add("IRN", "IRN");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            db.ExecuteDataEway("update EwayBill_Other set CompanyGSTIN = '" + DrpGSTIN.SelectedItem.Text + "' where IsUpload is null");
                            db.ExecuteDataEway("update EwayBill_Other set IsUpload = 1 where IsUpload is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //other
                
                else
                    Functions.MsgBox("Please Select File to Import !");
            }

        }
    }

    protected void btnBSClaim_Dtl_Click(object sender, EventArgs e)
    {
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
                if (DrpFile.SelectedItem.Text == "BS_Claim_JObCardDtl")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[59] {
                    new DataColumn("srl no", typeof(string)),
                    new DataColumn(" Dealer Name", typeof(string)),
                    new DataColumn(" Dealer City", typeof(string)),
                    new DataColumn(" Location", typeof(string)),
                    new DataColumn(" Job Card No", typeof(string)),
                    new DataColumn(" JC Date & Time", typeof(DateTime)),
                    new DataColumn(" service type", typeof(string)),
                    new DataColumn("Repeat/Revisit", typeof(string)),
                    new DataColumn("Customer Name", typeof(string)),
                    new DataColumn(" Phone ", typeof(string)),
                    new DataColumn("Mobile No", typeof(string)),
                    new DataColumn("Customer Catg", typeof(string)),
                    new DataColumn("psf_status", typeof(string)),
                    new DataColumn(" registration no", typeof(string)),
                    new DataColumn(" CHASSIS", typeof(string)),
                    new DataColumn("ENGINE NUM", typeof(string)),
                    new DataColumn("color", typeof(string)),
                    new DataColumn("variant", typeof(string)),
                    new DataColumn("Model", typeof(string)),
                    new DataColumn("mi_yn", typeof(string)),
                    new DataColumn("Sale Date", typeof(DateTime)),
                    new DataColumn("Group", typeof(string)),
                    new DataColumn("SA", typeof(string)),
                    new DataColumn(" Technician", typeof(string)),
                    new DataColumn(" Circular No", typeof(string)),
                    new DataColumn("Service Type", typeof(string)),
                    new DataColumn("Mileage", typeof(string)),
                    new DataColumn("EstLab Amt", typeof(string)),
                    new DataColumn("EstPart Amt", typeof(string)),
                    new DataColumn("Promised Dt", typeof(DateTime)),
                    new DataColumn("Rev Promised Dt", typeof(DateTime)),
                    new DataColumn("Ready Date & Time", typeof(DateTime)),
                    new DataColumn("Rev EstPart Amt", typeof(string)),
                    new DataColumn("Rev Est Lab Amt", typeof(string)),
                    new DataColumn("JC Source", typeof(string)),
                    new DataColumn("app_sent_date", typeof(DateTime)),
                    new DataColumn("app_REJ_date", typeof(DateTime)),
                    new DataColumn("Approval Status", typeof(string)),
                    new DataColumn("Cust Remarks", typeof(string)),
                    new DataColumn("Dlr Remarks", typeof(string)),
                    new DataColumn("Status", typeof(string)),
                    new DataColumn("Bill No", typeof(string)),
                    new DataColumn("Bill Date", typeof(DateTime)),
                    new DataColumn("Labour Amt", typeof(string)),
                    new DataColumn("Part Amt", typeof(string)),
                    new DataColumn("Pickup Required", typeof(string)),
                    new DataColumn("Pickup Date", typeof(DateTime)),
                    new DataColumn("Pickup Location", typeof(string)),
                    new DataColumn("Bill Amount", typeof(string)),
                    new DataColumn(" Address1", typeof(string)),
                    new DataColumn("Address2", typeof(string)),
                    new DataColumn("Address3", typeof(string)),
                    new DataColumn("City", typeof(string)),
                    new DataColumn("Pin", typeof(string)),
                    new DataColumn("Dob", typeof(DateTime)),
                    new DataColumn("DOA", typeof(DateTime)),
                    new DataColumn("Email", typeof(string)),
                    new DataColumn("CHKIN_DT", typeof(DateTime)),
                    new DataColumn("CHKOUT_DT", typeof(DateTime)),
                    
            });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis7"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.Job_Card_Details";

                            sqlBulkCopy.ColumnMappings.Add("srl no", "Loc_Cd");
                            sqlBulkCopy.ColumnMappings.Add(" Dealer Name", "Dealer_Name");
                            sqlBulkCopy.ColumnMappings.Add(" Dealer City", "Dealer_City");
                            sqlBulkCopy.ColumnMappings.Add(" Location", "Trans_Location");
                            sqlBulkCopy.ColumnMappings.Add(" Job Card No", "Job_Card_No");
                            sqlBulkCopy.ColumnMappings.Add(" JC Date & Time", "JC_Date_Time");
                            sqlBulkCopy.ColumnMappings.Add(" service type", "Service_type");
                            sqlBulkCopy.ColumnMappings.Add("Repeat/Revisit", "Repeat_Revisit");
                            sqlBulkCopy.ColumnMappings.Add("Customer Name", "Customer_Name");
                            sqlBulkCopy.ColumnMappings.Add(" Phone ", "Phone");
                            sqlBulkCopy.ColumnMappings.Add("Mobile No", "Mobile_No");
                            sqlBulkCopy.ColumnMappings.Add("Customer Catg", "Customer_Catg");
                            sqlBulkCopy.ColumnMappings.Add("psf_status", "Psf_status");
                            sqlBulkCopy.ColumnMappings.Add(" registration no", "Registration_no");
                            sqlBulkCopy.ColumnMappings.Add(" CHASSIS", "CHASSIS");
                            sqlBulkCopy.ColumnMappings.Add("ENGINE NUM", "ENGINE_NUM");
                            sqlBulkCopy.ColumnMappings.Add("color", "Color");
                            sqlBulkCopy.ColumnMappings.Add("variant", "Variant");
                            sqlBulkCopy.ColumnMappings.Add("Model", "Model");
                            sqlBulkCopy.ColumnMappings.Add("mi_yn", "Mi_yn");
                            sqlBulkCopy.ColumnMappings.Add("Sale Date", "Sale_Date");
                            sqlBulkCopy.ColumnMappings.Add("Group", "Trans_Group");
                            sqlBulkCopy.ColumnMappings.Add("SA", "S_A");
                            sqlBulkCopy.ColumnMappings.Add(" Technician", "Technician");
                            sqlBulkCopy.ColumnMappings.Add(" Circular No", "Circular_No");
                            sqlBulkCopy.ColumnMappings.Add("Service Type", "Service_Type_1");
                            sqlBulkCopy.ColumnMappings.Add("Mileage", "Mileage");
                            sqlBulkCopy.ColumnMappings.Add("EstLab Amt", "Est_Lab_Amt");
                            sqlBulkCopy.ColumnMappings.Add("EstPart Amt", "Est_Part_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Promised Dt", "Promised_Dt");
                            sqlBulkCopy.ColumnMappings.Add("Rev Promised Dt", "Rev_Promised_Dt");
                            sqlBulkCopy.ColumnMappings.Add("Ready Date & Time", "Ready_Date_Time");
                            sqlBulkCopy.ColumnMappings.Add("Rev EstPart Amt", "Rev_Est_Part_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Rev Est Lab Amt", "Rev_Est_Lab_Amt");
                            sqlBulkCopy.ColumnMappings.Add("JC Source", "JC_Source");
                            sqlBulkCopy.ColumnMappings.Add("app_sent_date", "App_sent_date");
                            sqlBulkCopy.ColumnMappings.Add("app_REJ_date", "App_REJ_date");
                            sqlBulkCopy.ColumnMappings.Add("Approval Status", "Approval_Status");
                            sqlBulkCopy.ColumnMappings.Add("Cust Remarks", "Cust_Remarks");
                            sqlBulkCopy.ColumnMappings.Add("Dlr Remarks", "Dlr_Remarks");
                            sqlBulkCopy.ColumnMappings.Add("Status", "Trans_Status");
                            sqlBulkCopy.ColumnMappings.Add("Bill No", "Bill_No");
                            sqlBulkCopy.ColumnMappings.Add("Bill Date", "Bill_Date");
                            sqlBulkCopy.ColumnMappings.Add("Labour Amt", "Labour_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Part Amt", "Part_Amt");
                            sqlBulkCopy.ColumnMappings.Add("Pickup Required", "Pickup_Required");
                            sqlBulkCopy.ColumnMappings.Add("Pickup Date", "Pickup_Date");
                            sqlBulkCopy.ColumnMappings.Add("Pickup Location", "Pickup_Location");
                            sqlBulkCopy.ColumnMappings.Add("Bill Amount", "Bill_Amount");
                            sqlBulkCopy.ColumnMappings.Add(" Address1", "Address1");
                            sqlBulkCopy.ColumnMappings.Add("Address2", "Address2");
                            sqlBulkCopy.ColumnMappings.Add("Address3", "Address3");
                            sqlBulkCopy.ColumnMappings.Add("City", "City");
                            sqlBulkCopy.ColumnMappings.Add("Pin", "Pin");
                            sqlBulkCopy.ColumnMappings.Add("Dob", "Dob");
                            sqlBulkCopy.ColumnMappings.Add("DOA", "DOA");
                            sqlBulkCopy.ColumnMappings.Add("Email", "Email");
                            sqlBulkCopy.ColumnMappings.Add("CHKIN_DT", "CHKIN_DT");
                            sqlBulkCopy.ColumnMappings.Add("CHKOUT_DT", "CHKOUT_DT");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }
            }
        }


        else
            Functions.MsgBox("Please Select File to Import !");
    }

    protected void btnPSFData_Click(object sender, EventArgs e)
    {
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
                if (DrpFile.SelectedItem.Text == "PSF_CampaignData")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[7] { new DataColumn("CampaignType", typeof(string)),

                    new DataColumn("Customer Name",typeof(string)),
                    new DataColumn("Customer Number",typeof(string)),
                    new DataColumn("Vehicle Model",typeof(string)),
                    new DataColumn("Vehicle Reg No",typeof(string)),
                    new DataColumn("SA Name",typeof(string)),
                    new DataColumn("Date",typeof(DateTime)),

                });
                    //var command = new OleDbCommand("Select DISTINCT ID,Data FROM [Sheet1$]", excel_con);
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis7"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "CAMPAIGN_BASE";

                            sqlBulkCopy.ColumnMappings.Add("CampaignType", "Campaign_Type");
                            sqlBulkCopy.ColumnMappings.Add("Customer Name", "Customer_Name");
                            sqlBulkCopy.ColumnMappings.Add("Customer Number", "Mobile_No");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle Model", "Model");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle Reg No", "RegNo");
                            sqlBulkCopy.ColumnMappings.Add("SA Name", "SA_RMName");
                            sqlBulkCopy.ColumnMappings.Add("Date", "Srv_Date");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            //db.ExecuteDataEway("update EwayBill_Inward set CompanyGSTIN = '" + DrpGSTIN.SelectedItem.Text + "' where IsUpload is null");
                            //db.ExecuteDataEway("update EwayBill_Inward set IsUpload = 1 where IsUpload is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Manualdownload
                else if (DrpFile.SelectedItem.Text == "PSF_Manualdownload")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[5] {

                    new DataColumn("phone", typeof(string)),
                    new DataColumn("status",typeof(string)),
                    new DataColumn("response",typeof(string)),
                    new DataColumn("datetime",typeof(DateTime)),
                    new DataColumn("response_datetime",typeof(DateTime)),
                   

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis7"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.MANUAL_CAMPAIGN";

                            sqlBulkCopy.ColumnMappings.Add("phone", "Phone");
                            sqlBulkCopy.ColumnMappings.Add("status", "PSF_status");
                            sqlBulkCopy.ColumnMappings.Add("response", "Response");
                            sqlBulkCopy.ColumnMappings.Add("datetime", "Campaign_date");
                            sqlBulkCopy.ColumnMappings.Add("response_datetime", "Response_datetime");
                            

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            //db.ExecuteDataEway("update EwayBill_Outward set CompanyGSTIN = '" + DrpGSTIN.SelectedItem.Text + "' where IsUpload is null");
                            //db.ExecuteDataEway("update EwayBill_Outward set IsUpload = 1 where IsUpload is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //Manualdownload

                //55

                else if (DrpFile.SelectedItem.Text == "PSF_Response")
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();
                    dtExcelData.Columns.AddRange(new DataColumn[17] {

                    new DataColumn("sender_name", typeof(string)),
                    new DataColumn("sender_email",typeof(string)),
                    new DataColumn("sender_phone",typeof(string)),
                    new DataColumn("first_seen",typeof(DateTime)),
                    new DataColumn("last_seen",typeof(DateTime)),
                    new DataColumn("Feedback for PSF Yes or No",typeof(string)),
                    new DataColumn("Last Service Date",typeof(DateTime)),
                    new DataColumn("Q1",typeof(string)),
                    new DataColumn("Q2",typeof(string)),
                    new DataColumn("Q3", typeof(string)),
                    new DataColumn("Q4",typeof(string)),
                    new DataColumn("Q5", typeof(string)),
                    new DataColumn("SA NAME", typeof(string)),
                    new DataColumn("Status", typeof(string)),
                    new DataColumn("Vehicle Model",typeof(string)),
                    new DataColumn("Vehicle Reg No", typeof(string)),
                    new DataColumn("whatsapp_last_message",typeof(DateTime)),
                   

                });
                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["cis7"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo.RESPONSE_CAMPAIGN";

                            sqlBulkCopy.ColumnMappings.Add("sender_name", "Sender_name");
                            sqlBulkCopy.ColumnMappings.Add("sender_email", "Sender_email");
                            sqlBulkCopy.ColumnMappings.Add("sender_phone", "Phone");
                            sqlBulkCopy.ColumnMappings.Add("Feedback for PSF Yes or No", "Feedback_Yes_or_No");
                            sqlBulkCopy.ColumnMappings.Add("first_seen", "First_seen");
                            sqlBulkCopy.ColumnMappings.Add("last_seen", "Last_seen");
                            sqlBulkCopy.ColumnMappings.Add("Last Service Date", "Last_Srv_Date");
                            sqlBulkCopy.ColumnMappings.Add("Q1", "Q1");
                            sqlBulkCopy.ColumnMappings.Add("Q2", "Q2");
                            sqlBulkCopy.ColumnMappings.Add("Q3", "Q3");
                            sqlBulkCopy.ColumnMappings.Add("Q4", "Q4");
                            sqlBulkCopy.ColumnMappings.Add("Q5", "Q5");
                            sqlBulkCopy.ColumnMappings.Add("SA NAME", "SA_Name");
                            sqlBulkCopy.ColumnMappings.Add("Status", "PSF_status");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle Model", "Vehicle_Model");
                            sqlBulkCopy.ColumnMappings.Add("Vehicle Reg No", "Vehicle_Reg_No");
                            sqlBulkCopy.ColumnMappings.Add("whatsapp_last_message", "Whatsapp_last_message");
                           

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);

                            //db.ExecuteDataEway("update EwayBill_Other set CompanyGSTIN = '" + DrpGSTIN.SelectedItem.Text + "' where IsUpload is null");
                            //db.ExecuteDataEway("update EwayBill_Other set IsUpload = 1 where IsUpload is null");

                            con.Close();
                            lblmsg.Text = "Record uploaded Sucessfully!";
                        }
                    }
                }

                //55

              

                else
                    Functions.MsgBox("Please Select File to Import !");
            }
        }
    }

    protected void DrpFile_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DrpFile.SelectedItem.Text == "PMPL_DMS_WholeSale")
        {
            lbllastupd.Text = Convert.ToDateTime(db.GetData_222("select max(INVOICE_DATE) as lastupdate from PMPL_Dispatch").Tables[0].Rows[0]["lastupdate"]).ToString("dd/MM/yyyy");
            lblNOofRecord.Text = db.GetData_222("select count(*) as NOR from PMPL_Dispatch where month(INVOICE_DATE) = MONTH(getdate()) and year(INVOICE_DATE) = year(getdate())").Tables[0].Rows[0]["NOR"].ToString();
        }
        else
        {
            lbllastupd.Text = "";
            lblNOofRecord.Text = "";
        }
    }
}