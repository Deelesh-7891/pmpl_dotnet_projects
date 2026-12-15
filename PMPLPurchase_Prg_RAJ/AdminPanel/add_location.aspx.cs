using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RMG;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public partial class AdminPanel_add_user : System.Web.UI.Page
{
    MyProfile myProfile;
    DB db = new DB();
    SqlConnection con = new SqlConnection();
    SqlCommand cmd = new SqlCommand();
    string Folder = "../upload/user/";
    string filename1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["My_Profile"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        myProfile = (MyProfile)Session["My_Profile"];
        if (myProfile == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!(Page.IsPostBack))
        {
         
        }
       // clearData();
    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        this.AddUpdateLocation(0);
    }

    private void AddUpdateLocation (int Locid)
    {
        Location objlocation = new Location();
        objlocation.LocationCode = txtlocationCode.Text.Trim().ToUpper();
        objlocation.Name = txtlocationname.Text.Trim().ToUpper();
        objlocation.Address = txtlocationaddress.Text.Trim().ToUpper();
        objlocation.City = txtcity.Text.Trim().ToUpper();
        objlocation.State = txtstate.Text.Trim().ToUpper();
        objlocation.LocationStatus = ddl_Status.SelectedItem.Text.Trim();
        objlocation.TransBy = myProfile.UserID;
        LocationComponent objLocComp = new LocationComponent();
        int result = objLocComp.AddUpdateLocation(objlocation);
         if (result == 1)
         {
            //this.bindGridView();
            this.clearData();
            lbl_msg.ForeColor = System.Drawing.Color.Green;
            if (Locid == 0)
                lbl_msg.Text = "Location added successfully.";
            //else
            //    lbl_Msg.Text = "Location updated successfully.";
            //fldSetAddUpdate.Visible = false;
        }

    }

    public void clearData()
    {
        txtlocationCode.Text = string.Empty;
        txtlocationname.Text = string.Empty;
        txtlocationaddress.Text = string.Empty;
        txtcity.Text = string.Empty;
        txtstate.Text = string.Empty;
        ddl_Status.Text = "";
    }



    public void ResizeImages(string Filename, FileUpload FlpDownload)
    {
        // Resize Image Before Uploading to DataBase
        System.Drawing.Image imageToBeResized = System.Drawing.Image.FromStream(FlpDownload.PostedFile.InputStream);
        int imageHeight = imageToBeResized.Height;
        int imageWidth = imageToBeResized.Width;
        System.IO.MemoryStream stream = new System.IO.MemoryStream(FlpDownload.FileBytes);
        Bitmap source = new Bitmap(stream);

        Bitmap target = new Bitmap(imageWidth, imageHeight);
        Graphics g = Graphics.FromImage(target);

        EncoderParameters e;
        g.CompositingQuality = CompositingQuality.HighSpeed;
        g.InterpolationMode = InterpolationMode.Low;

        Rectangle recCompression = new Rectangle(0, 0, imageWidth, imageHeight);
        g.DrawImage(source, recCompression);

        e = new EncoderParameters(2);
        e.Param[0] = new EncoderParameter(Encoder.Quality, 70);
        e.Param[1] = new EncoderParameter(Encoder.Compression, (long)EncoderValue.CompressionLZW);
        target.Save(Server.MapPath(Folder) + Filename, ImageFormat.Jpeg);
        g.Dispose();
    }
}