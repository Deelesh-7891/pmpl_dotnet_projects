using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using RMG;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Drawing.Drawing2D;


public partial class Master_Items : System.Web.UI.Page
{
    DB db = new DB();
    public int SNO = 0;
    public int SNO1 = 0;
    string pid = "";
    DataTable tbl = new DataTable();
    SqlDataReader dr;
    SqlConnection con = new SqlConnection();
    SqlCommand cmd = new SqlCommand();
    public static string tpId = "";
    string Folder = "../upload/";
    string filename1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!(Page.IsPostBack))
        {
            tpId = "0";
            //FillRegion();
            FillLocation();
            //rvDate.MaximumValue = DateTime.Today.ToString("dd/MM/yyyy");
        }
    }

    public void FillLocation()
    {
        DrpToLocation.DataSource = db.GetDataTest("select * from Location order by LocationName");
        DrpToLocation.DataTextField = "DMS_Code";
        DrpToLocation.DataValueField = "LocationId";
        DrpToLocation.DataBind();
        DrpToLocation.Items.Insert(0, "Select Location");
    }

    public void FillRegion()
    {
        //DrpRegion.Items.Clear();
        //DrpRegion.DataSource = db.GetDataTest("select * from RegionMaster order by Region");
        //DrpRegion.DataTextField = "Region";
        //DrpRegion.DataValueField = "ID";
        //DrpRegion.DataBind();
        //DrpRegion.Items.Insert(0, "Select Region");
    }

    

    //protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //   if (e.CommandName == "De")
    //   {
    //       string cartitemid = e.CommandArgument.ToString();
    //       string preid = "";
    //       DataTable tbl = (DataTable)ViewState["tbl"];
    //       for (int k = 0; k < tbl.Rows.Count; k++)
    //       {
    //           //preid = tbl.Rows[k]["ProductId"].ToString();
    //           preid = k.ToString();
    //           if (cartitemid == preid)
    //           {
    //               //ViewState["VQty"] = (Convert.ToDouble(ViewState["VQty"]) - Convert.ToDouble(tbl.Rows[k]["Qty"]));
    //               //ViewState["VTotal"] = (Convert.ToDouble(ViewState["VTotal"]) - Convert.ToDouble(tbl.Rows[k]["ItemTotal"]));
    //               //ViewState["VGTotal"] = (Convert.ToDouble(ViewState["VGTotal"]) - Convert.ToDouble(tbl.Rows[k]["Total"]));
    //               tbl.Rows[k].Delete();
    //           }
    //       }
    //       //Grd.DataSource = tbl;
    //       //Grd.DataBind();
    //       //lblTotal.Text = ViewState["VGTotal"].ToString();
    //       //lblQty.Text = ViewState["VQty"].ToString();
    //   }

    //}
    protected void Grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //Grd.PageIndex = e.NewPageIndex;
    }
   
    //protected void btnAdd_Click1(object sender, EventArgs e)
    //{
    //    double tax = 0.00;
    //    if (DrpItemMaster.SelectedIndex > 0)
    //    {
    //            if (txtQty.Text != "")
    //            {
    //                DataSet ds = db.GetDataTest("select * from ItemMaster where ID = " + DrpItemMaster.SelectedValue + "");
    //                if (ViewState["tbl"] != null)
    //                {
    //                    tbl = (DataTable)ViewState["tbl"];
    //                    SNO = tbl.Rows.Count;
    //                    DataRow dtrow = tbl.NewRow();
    //                    dtrow["SNO"] = SNO + 1;
    //                    //dtrow["Image"] = ds.Tables[0].Rows[0]["Image"];
    //                    dtrow["Region"] = txtRegion.Text;
    //                    dtrow["Location"] = txtLocation.Text;
    //                    dtrow["SubLocation"] = txtSubLocation.Text;
    //                    dtrow["Make"] = txtMake.Text;
    //                    dtrow["ItemCategory"] = DrpItemMaster.SelectedItem.Text;
    //                    dtrow["Item"] = txtItemName.Text;
    //                    dtrow["ItemDes"] = txtItemDes.Text;
    //                    dtrow["Qty"] = txtQty.Text;
    //                    dtrow["CostAmount"] = txtCostAmount.Text;
    //                    dtrow["Remarks"] = txtREmarks.Text;

    //                //dtrow["ItemTotal"] = (Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtRate.Text)).ToString("#.##");
    //                //dtrow["Total"] = (Convert.ToDouble(dtrow["ItemTotal"]) + Convert.ToDouble(dtrow["IGST"]) + Convert.ToDouble(dtrow["CGST"]) + Convert.ToDouble(dtrow["SGST"])).ToString();
    //                //ViewState["VQty"] = (Convert.ToDouble(ViewState["VQty"]) + Convert.ToDouble(dtrow["Qty"]));
    //                //ViewState["VTotal"] = (Convert.ToDouble(ViewState["VTotal"]) + Convert.ToDouble(dtrow["ItemTotal"]));
    //                //ViewState["GrandTotal"] = (Convert.ToDouble(ViewState["GrandTotal"]) + Convert.ToDouble(dtrow["Total"]));
    //                //ViewState["IGSTTotal"] = (Convert.ToDouble(ViewState["IGSTTotal"]) + Convert.ToDouble(dtrow["IGST"]));
    //                //ViewState["CGSTTotal"] = (Convert.ToDouble(ViewState["CGSTTotal"]) + Convert.ToDouble(dtrow["CGST"]));
    //                //ViewState["SGSTTotal"] = (Convert.ToDouble(ViewState["SGSTTotal"]) + Convert.ToDouble(dtrow["SGST"]));
    //                tbl.Rows.Add(dtrow);
    //                    Grd.DataSource = tbl;
    //                    Grd.DataBind();
    //                }
    //                else
    //                {
    //                    SNO = 1;
    //                    DataColumn cl1 = new DataColumn();
    //                    cl1.ColumnName = "SNO";
    //                    DataColumn cl2 = new DataColumn();
    //                    cl2.ColumnName = "Image";
    //                    DataColumn cl3 = new DataColumn();
    //                    cl3.ColumnName = "Region";
    //                    DataColumn cl4 = new DataColumn();
    //                    cl4.ColumnName = "Location";
    //                    DataColumn cl5 = new DataColumn();
    //                    cl5.ColumnName = "SubLocation";
    //                    DataColumn cl6 = new DataColumn();
    //                    cl6.ColumnName = "Make";
    //                    DataColumn cl7 = new DataColumn();
    //                    cl7.ColumnName = "ItemCategory";
    //                    DataColumn cl8 = new DataColumn();
    //                    cl8.ColumnName = "Item";
    //                    DataColumn cl9 = new DataColumn();
    //                    cl9.ColumnName = "ItemDes";
    //                    DataColumn cl10 = new DataColumn();
    //                    cl10.ColumnName = "Qty";
    //                    DataColumn cl11 = new DataColumn();
    //                    cl11.ColumnName = "CostAmount";
    //                    DataColumn cl12 = new DataColumn();
    //                    cl12.ColumnName = "Remarks";

    //                    tbl.Columns.Add(cl1);
    //                    tbl.Columns.Add(cl2);
    //                    tbl.Columns.Add(cl3);
    //                    tbl.Columns.Add(cl4);
    //                    tbl.Columns.Add(cl5);
    //                    tbl.Columns.Add(cl6);
    //                    tbl.Columns.Add(cl7);
    //                    tbl.Columns.Add(cl8);
    //                    tbl.Columns.Add(cl9);
    //                    tbl.Columns.Add(cl10);
    //                    tbl.Columns.Add(cl11);
    //                    tbl.Columns.Add(cl12);


    //                    DataRow dtrow = tbl.NewRow();
    //                    dtrow["SNO"] = SNO;
    //                    //dtrow["Image"] = ds.Tables[0].Rows[0]["Image"];
    //                    dtrow["Region"] = txtRegion.Text;
    //                    dtrow["Location"] = txtLocation.Text;
    //                    dtrow["SubLocation"] = txtSubLocation.Text;
    //                    dtrow["Make"] = txtMake.Text;
    //                    dtrow["ItemCategory"] = DrpItemMaster.SelectedItem.Text;
    //                    dtrow["Item"] = txtItemName.Text;
    //                    dtrow["ItemDes"] = txtItemDes.Text;
    //                    //dtrow["ID"] = txtItemDes.Text;
    //                    dtrow["Qty"] = txtQty.Text;
    //                    dtrow["CostAmount"] = txtCostAmount.Text;
    //                    dtrow["Remarks"] = txtREmarks.Text;

    //                    //dtrow["ItemTotal"] = (Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtRate.Text)).ToString("#.##");
    //                    //dtrow["Total"] = (Convert.ToDouble(dtrow["ItemTotal"]) + Convert.ToDouble(dtrow["IGST"]) + Convert.ToDouble(dtrow["CGST"]) + Convert.ToDouble(dtrow["SGST"])).ToString();
    //                    //ViewState["VQty"] = Convert.ToDouble(dtrow["Qty"]);
    //                    //ViewState["VTotal"] = Convert.ToDouble(dtrow["ItemTotal"]);
    //                    //ViewState["GrandTotal"] = Convert.ToDouble(dtrow["Total"]);
    //                    //ViewState["IGSTTotal"] = Convert.ToDouble(dtrow["IGST"]);
    //                    //ViewState["CGSTTotal"] = Convert.ToDouble(dtrow["CGST"]);
    //                    //ViewState["SGSTTotal"] = Convert.ToDouble(dtrow["SGST"]);


    //                    tbl.Rows.Add(dtrow);
    //                    Grd.DataSource = tbl;
    //                    Grd.DataBind();
    //                    ViewState["tbl"] = tbl;
    //                }
    //                clear();
    //                lblTotal.Text = tbl.Rows.Count.ToString();
    //                tpId = "0";
    //            }
    //            else
    //            {
    //                Functions.MsgBox("Please Enter Qty !");
    //            }
    //    }
    //    else
    //    {
    //        Functions.MsgBox("Please Select Product !");
    //    }
    //}
    protected void DrpItemMaster_SelectedIndexChanged(object sender, EventArgs e)
    {
        //tpId = "0";
    }
    protected void btnclear_Click(object sender, EventArgs e)
    {
        //clearall();
    }
    public void clearall()
    {
        txtChasisNo.Text = "";
        txtLocation.Text = "";
        txtVariantCode.Text = "";
        txtEngineNumber.Text = "";
        txtKeyNumber.Text = "";
        txtColorCode.Text = "";
        txtColorDescription.Text = "";
        txtREmarks.Text = "";
        DrpToLocation.SelectedIndex = 0;
    }

    //public void ResizeImages(string Filename, FileUpload FlpDownload)
    //{
    //    // Resize Image Before Uploading to DataBase
    //    System.Drawing.Image imageToBeResized = System.Drawing.Image.FromStream(FlpDownload.PostedFile.InputStream);
    //    int imageHeight = imageToBeResized.Height;
    //    int imageWidth = imageToBeResized.Width;

    //    System.IO.MemoryStream stream = new System.IO.MemoryStream(FlpDownload.FileBytes);
    //    Bitmap source = new Bitmap(stream);

    //    Bitmap target = new Bitmap(imageWidth, imageHeight);
    //    Graphics g = Graphics.FromImage(target);

    //    EncoderParameters e;
    //    g.CompositingQuality = CompositingQuality.HighSpeed;
    //    g.InterpolationMode = InterpolationMode.Low;

    //    Rectangle recCompression = new Rectangle(0, 0, imageWidth, imageHeight);
    //    g.DrawImage(source, recCompression);

    //    e = new EncoderParameters(2);
    //    e.Param[0] = new EncoderParameter(Encoder.Quality, 70);
    //    e.Param[1] = new EncoderParameter(Encoder.Compression, (long)EncoderValue.CompressionLZW);
    //    target.Save(Server.MapPath(Folder) + Filename, ImageFormat.Jpeg);
    //    g.Dispose();
    //}

    protected void valDateRange_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //DateTime minDate = DateTime.Parse("2015/01/01");
        //DateTime maxDate = DateTime.Today;
        //DateTime dt;

        //args.IsValid = (DateTime.TryParse(args.Value, out dt)
        //                && dt <= maxDate
        //                && dt >= minDate);
    }
    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    string grndate = (Convert.ToDateTime(txtGRNDate.Text)).ToString("MM/dd/yyyy");
    //    DataSet ds = db.GetDataTest("select ident_current('ItemMaster')");
    //    if (FlpUpload1.HasFile)
    //    {
    //        if (File.Exists(Server.MapPath(Folder) + FlpUpload1.FileName))
    //        {
    //            filename1 = "1_" + ds.Tables[0].Rows[0][0].ToString() + FlpUpload1.FileName;
    //        }
    //        else
    //        {
    //            filename1 = "1_" + FlpUpload1.FileName;
    //        }
    //        //image resize
    //        ResizeImages(filename1, FlpUpload1);
    //    }



    //    string str = "insert into ItemMaster(Region,Location,SubLocation,ItemCategory,Make,ItemDescription,Qty,CostAmount,PictureUrl,PartyName,PurchaseDate,Remarks,ItemRate,Barcode) values ";
    //        str += "(@Region,@Location,@SubLocation,@ItemCategory,@Make,@ItemDescription,@Qty,@CostAmount,@PictureUrl,@PartyName,@PurchaseDate,@Remarks,@ItemRate,@Barcode)";

    //        con.ConnectionString = db.GetConnectionStringTest();
    //        con.Open();
    //        cmd.CommandText = str;
    //        cmd.Connection = con;
    //        cmd.Parameters.AddWithValue("@Region", DrpRegion.SelectedItem.Text);
    //        cmd.Parameters.AddWithValue("@Location", DrpLocation.SelectedItem.Text);
    //        cmd.Parameters.AddWithValue("@SubLocation", txtSubLocation.Text);
    //        cmd.Parameters.AddWithValue("@ItemCategory", DrpItemMaster.SelectedItem.Text);
    //        cmd.Parameters.AddWithValue("@Make", txtMake.Text);
    //        cmd.Parameters.AddWithValue("@ItemDescription", txtItemDes.Text);
    //        cmd.Parameters.AddWithValue("@Qty", txtQty.Text);
    //        cmd.Parameters.AddWithValue("@CostAmount", txtCostAmount.Text);
    //        cmd.Parameters.AddWithValue("@PictureUrl", filename1);
    //        cmd.Parameters.AddWithValue("@PartyName", txtSupplier.Text);
    //        cmd.Parameters.AddWithValue("@PurchaseDate", grndate);
    //        cmd.Parameters.AddWithValue("@Remarks", txtREmarks.Text);
    //        cmd.Parameters.AddWithValue("@ItemRate", txtRate.Text);
    //        cmd.Parameters.AddWithValue("@Barcode", txtBarcode.Text);

    //    SqlParameter pr = new SqlParameter("@return", SqlDbType.Int);
    //        pr.Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add(pr);
    //        int res = cmd.ExecuteNonQuery();
    //        clearall();
    //    lblMsg.Visible = true;
    //    lblMsg.Text = "Record Saved Successfully !";
    //}

    protected void DrpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        //FillLocation();
    }

    protected void txtRate_TextChanged(object sender, EventArgs e)
    {
        //if (txtQty.Text != "")
        //{
        //    txtCostAmount.Text = (Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtRate.Text)).ToString();
        //}
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtChasisNo.Text != "")
        {
            DataSet ds = db.GetData("select * from CHK_Vechile_Purchase where ChassisNumber = '" + txtChasisNo.Text + "'");
            txtLocation.Text = ds.Tables[0].Rows[0]["Location_Code"].ToString();
            txtVariantCode.Text = ds.Tables[0].Rows[0]["VariantCode"].ToString();
            txtEngineNumber.Text = ds.Tables[0].Rows[0]["EngineNumber"].ToString();
            txtKeyNumber.Text = ds.Tables[0].Rows[0]["KeyNumber"].ToString();
            txtColorCode.Text = ds.Tables[0].Rows[0]["ColorCode"].ToString();
            txtColorDescription.Text = ds.Tables[0].Rows[0]["ColorDescription"].ToString();
        }
    }

    protected void btnTransfer_Click(object sender, EventArgs e)
    {
        db.ExecuteData("update CHK_Vechile_Purchase set Location_Code = '"+DrpToLocation.SelectedItem.Text+ "' where ChassisNumber = '"+txtChasisNo.Text+"'");
        clearall();
        lblMsgnew.Text = "Chasis Transfers Sucessfully";
    }
}