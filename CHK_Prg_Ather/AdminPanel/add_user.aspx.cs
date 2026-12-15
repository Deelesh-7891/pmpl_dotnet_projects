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
    DB db = new DB();
    SqlConnection con = new SqlConnection();
    SqlCommand cmd = new SqlCommand();
    string Folder = "../upload/user/";
    string filename1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!(Page.IsPostBack))
        {
            FillLocation();
            FillUserType();
        }
    }

    public void FillLocation()
    {
        drpOutlet.DataSource = db.GetData("select * from Location order by LocationName");
        drpOutlet.DataTextField = "LocationName";
        drpOutlet.DataValueField = "LocationId";
        drpOutlet.DataBind();
        drpOutlet.Items.Insert(0,"Select Outlet");
    }

    public void FillUserType()
    {
        drpUserType.Items.Add("Admin");
        drpUserType.Items.Add("Manager");
        drpUserType.Items.Add("EDP Executive");
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        //string pid = "";
        DataSet ds = db.GetData("select ident_current('UserLogins')");

        if (FlpUpload1.HasFile)
        {
            if (File.Exists(Server.MapPath(Folder) + FlpUpload1.FileName))
            {
                filename1 = "1_" + ds.Tables[0].Rows[0][0].ToString() + FlpUpload1.FileName;
            }
            else
            {
                filename1 = "1_" + FlpUpload1.FileName;
            }

            ResizeImages(filename1, FlpUpload1);
        }

        string str = "insert into UserLogins(UserName,UserId,Pass,UserType,LocationId,IsActive) values ";
        str += "(@UserName,@UserId,@Pass,@UserType,@LocationId,@IsActive)";

            con.ConnectionString = db.GetConnectionString();
            con.Open();
            cmd.CommandText = str;
            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@UserName", txtUserName.Text);
            cmd.Parameters.AddWithValue("@UserId", txtLoginId.Text);
            cmd.Parameters.AddWithValue("@Pass", txtPass.Text);
            cmd.Parameters.AddWithValue("@UserType", drpUserType.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@LocationId", drpOutlet.SelectedValue);
            cmd.Parameters.AddWithValue("@IsActive", "True");

        SqlParameter pr = new SqlParameter("@return", SqlDbType.Int);
            pr.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(pr);
            int res = cmd.ExecuteNonQuery();
            
            Functions.MsgBox("User Saved Successfully !");
            Response.Redirect("Users.aspx");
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