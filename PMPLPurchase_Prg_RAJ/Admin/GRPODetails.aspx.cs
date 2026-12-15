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
using System.Drawing;

public partial class Admin_GRPODetails : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID !=Constants.rolePurchase)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["grp"] != null)
            {
                int grp = Convert.ToInt32(Request.QueryString["grp"].ToString());
                this.GetPoView(grp);
                //chk_SerialNo.Enabled = false;
            }
        }
    }
    private void GetPoView(int pono)
    {
        DataSet ds = new DataSet();
        ds = GRPODB.ViewPODetails(pono);
        if (ds.Tables[0].Rows.Count > 0)
        {
            lbl_grpono.Text = ds.Tables[0].Rows[0]["GRPONo"].ToString();
            lbl_vendcode.Text = ds.Tables[0].Rows[0]["VendorCode"].ToString();
            lbl_vendname.Text = ds.Tables[0].Rows[0]["VendorName"].ToString();
            lbl_grpostatus.Text = ds.Tables[0].Rows[0]["GRPOStatus"].ToString();
            lbl_Location.Text = ds.Tables[0].Rows[0]["LocName"].ToString();            

        }
        if (ds.Tables[1].Rows.Count > 0)
        {
            //DataTable dtItem = new DataTable();
            //dtItem = ds.Tables[1];
            //for (int r = dtItem.Rows.Count; r < 3; r++)
            //{
            //    DataRow dr = ds.Tables[1].NewRow();
            //    dr[0] = 0;
            //    //dr[1] = dtItem.Rows.Count + 1;
            //    //dr[2] = 0;
            //    dtItem.Rows.Add(dr);
            //}
            gv_grpo.DataSource = ds.Tables[1];
            gv_grpo.DataBind();
            //ViewState["dtItem"] = dtItem;
        }
        else
        {
        }
        if (ds.Tables[2].Rows.Count > 0)
        {
            //DataTable dtItem = new DataTable();
            //dtItem = ds.Tables[1];
            //for (int r = dtItem.Rows.Count; r < 3; r++)
            //{
            //    DataRow dr = ds.Tables[1].NewRow();
            //    dr[0] = 0;
            //    //dr[1] = dtItem.Rows.Count + 1;
            //    //dr[2] = 0;
            //    dtItem.Rows.Add(dr);
            //}
           gv_Attach.DataSource = ds.Tables[2];
           gv_Attach.DataBind();
            //ViewState["dtItem"] = dtItem;
        }
        else
        {
            Label1.Text = string.Empty;
            lbl_Msg.ForeColor = System.Drawing.Color.BlueViolet;
            lbl_Msg.Text = "There is no attachment for download";
        }
        ////ddl_SystemLoc_SelectedIndexChanged(new object(), new EventArgs());
        //DataTable dt = new DataTable();
        //dt = ds.Tables[1];
        //for (int r = 0; r < dt.Rows.Count; r++)
        //{
        //    if (ds.Tables[1].Rows[r]["StoreID"].ToString() != string.Empty)
        //    {
        //        DropDownList ddl = (DropDownList)gv_GRPO.Rows[r].FindControl("ddl_Store");
        //        Utility.SetDDLValue(ddl, ds.Tables[1].Rows[r]["StoreID"].ToString());
        //    }
        //}
    }
    protected void gv_grpo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_Attach_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/GRPOAttachment/");
        if (System.IO.Directory.Exists(path))
        {
            try
            {
                string attachPath = path + gv_Attach.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
                string filePath = path + gv_Attach.SelectedRow.Cells[1].Text;
                if (File.Exists(attachPath))
                {                 
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("content-disposition", "attachment; filename=" + attachPath);
                    FileStream sourceFile = null;
                    //Response.AppendHeader("content-disposition", "attachment; filename=" + attachPath);
                    sourceFile = new FileStream(attachPath, FileMode.Open);
                    //long FileSize = sourceFile.Length;
                    //byte[] getContent = new byte[(int)FileSize];
                    byte[] getContent = new byte[sourceFile.Length];
                    sourceFile.Read(getContent, 0, Convert.ToInt32(sourceFile.Length));
                    sourceFile.Close();
                    Response.BinaryWrite(getContent);
                    //try
                    //{
                    Response.End();
                    //}
                    //finally
                    //{
                    //}

                    //Response.Write(getContent);
                }
                else
                {
                    lbl_Msg.ForeColor = System.Drawing.Color.Red;
                    lbl_Msg.Text = "There is no file for download";
                }
            }
            catch (Exception ex)
            {
                //Response.Write(ex.Message);
                Response.Write(string.Empty);
                Response.End();
            }
        }
    }
    protected void gv_Attach_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
}
