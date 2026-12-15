using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using Microsoft.Office.Interop.Word;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging; 


public partial class Admin_ImgUpload : System.Web.UI.Page
{
    MyProfile myProfile;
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
        if (myProfile.RoleID != Constants.roleAdmin)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            ScriptManager.GetCurrent(this).RegisterPostBackControl(lbtn_Upload);
        }
    }
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnUtility, Constants.MiImageUpload);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Upload.Visible=false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Upload.Visible = true;
            }
            else
            {
                Response.Write("This page is not allowed to view.");
                Response.End();
            }
        }
        else
        {
            Response.Write("This page is not allowed to view.");
            Response.End();
        }
    }
    protected void lbtn_Upload_Click(object sender, EventArgs e)
    {
        if (fu_Logo.HasFile)
        {
            if (fu_Logo.PostedFile.ContentLength == 0)
            {
                lbl_Msg.Text = "Cannot upload zero length file";
                return;
            }
            string fileExtn = System.IO.Path.GetExtension(fu_Logo.FileName);
            if (fileExtn.ToLower().Equals(".png"))// || fileExtn.ToLower().Equals(".jpeg") || fileExtn.ToLower().Equals(".gif") || fileExtn.ToLower().Equals(".png"))
            {
                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Admin/Admin_images/Logo-PPAP.png");
                //System.Drawing.Image Upldimg=System.Drawing.Image.FromStream(fu_Logo
                

               

                try
                {

                    #region Commented : Code Added By Prince

                    //Bitmap originalimg = new Bitmap(fu_Logo.FileContent);
                    //int origWidth = originalimg.Width;
                    //int origHeight = originalimg.Height;
                    //int newWidth = 193;
                    //int newHeight = 50;

                    //// Create a new bitmap which will hold the previous resized bitmap
                    //Bitmap newBMP = new Bitmap(originalimg, newWidth, newHeight);
                    //// Create a graphic based on the new bitmap
                    //Graphics oGraphics = Graphics.FromImage(newBMP);

                    //// Set the properties for the new graphic file
                    //oGraphics.SmoothingMode = SmoothingMode.AntiAlias;
                    //oGraphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                    //// Draw the new graphic based on the resized bitmap
                    //oGraphics.DrawImage(originalimg, 0, 0, newWidth, newHeight);

                    //newBMP.Save(filePath, ImageFormat.Png);
                    //originalimg.Dispose();
                    //newBMP.Dispose();
                    //oGraphics.Dispose();  

                    #endregion

                    Bitmap originalimg = new Bitmap(fu_Logo.FileContent);
                    int origWidth = originalimg.Width;
                    int origHeight = originalimg.Height;
                    if (origWidth <= 193 && origHeight <= 50)
                    {


                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                        fu_Logo.PostedFile.SaveAs(filePath);
                        //img_Logo.ImageUrl = filePath;
                        lbl_Msg.Text = "File name: " + fu_Logo.FileName + "<br>" +
                            fu_Logo.PostedFile.ContentLength + " Kb<br>" +
                            "Content type: " + fu_Logo.PostedFile.ContentType + "<br>" + " uploaded successfully.";
                        lbl_Msg.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lbl_Msg.Text = "PNG Image size should be 193(max) X 50(max)";
                    }
                }
                catch (Exception ex)
                {
                    lbl_Msg.Text = "ERROR: File could not be uploaded." + ex.Message;
                }
            }
            else
            {
                lbl_Msg.Text = "Only .png file type allowed!";
            }
        }
    }
}
