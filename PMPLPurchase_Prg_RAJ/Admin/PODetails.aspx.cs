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

public partial class Admin_PODetails : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.rolePurchase)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["pono"] != null)
            {
                string pono = (Request.QueryString["pono"].ToString());
                this.GetPoView(pono);
                //chk_SerialNo.Enabled = false;
            }
        }
    }

    private void GetPoView(string pono)
    {
        DataSet ds = new DataSet();
        ds =POHeaderDB.ViewPODetails(pono);
        if (ds.Tables[0].Rows.Count > 0)
        {
            lbl_pono.Text = ds.Tables[0].Rows[0]["PONo"].ToString();
            lbl_vendcode.Text = ds.Tables[0].Rows[0]["VendorCode"].ToString();
            lbl_vendname.Text = ds.Tables[0].Rows[0]["VendorName"].ToString();
            lbl_postatus.Text = ds.Tables[0].Rows[0]["POStatus"].ToString();
            lbl_Location.Text = ds.Tables[0].Rows[0]["LocName"].ToString();
            lbl_CreatedOn.Text = ds.Tables[0].Rows[0]["CreatedOn"].ToString();
            lblPOID.Text = ds.Tables[0].Rows[0]["POID"].ToString();
            if (ds.Tables[0].Rows[0]["POStatus"].ToString() == "New" && myProfile.RoleID == Constants.roleAdmin)
            {
                lbtn_Go.Visible = true;
                lnkReject.Visible = true;

            }
            else
            {
                lbtn_Go.Visible = false;
                lnkReject.Visible = false;
            }
        }
        if (ds.Tables[1].Rows.Count > 0)
        {
            
            gv_po.DataSource = ds.Tables[1];
            gv_po.DataBind();
            
        }
        else
        {
        }
        if (ds.Tables[2].Rows.Count > 0)
        {
            gv_Attach.DataSource = ds.Tables[2];
            gv_Attach.DataBind();
         
        }
        else
        {
            Label1.Text = string.Empty;
            lbl_Msg.ForeColor = System.Drawing.Color.BlueViolet;
            lbl_Msg.Text = "There is no attachment for download";
        }
       
    }
    protected void gv_po_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
    protected void gv_Attach_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }

    }
    protected void gv_Attach_SelectedIndexChanged(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/Attachment/POAttach/");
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
    protected void lbtn_Go_Click(object sender, EventArgs e)
    {
      int toRow=  POHeaderDB.UpdatePOStatus(lblPOID.Text,"Open");
      if (toRow > 0)
      {
          lbl_Msg.Text = "PO Approved Sucessfully";
      }
    }
    protected void lnkReject_Click(object sender, EventArgs e)
    {
        int toRow = POHeaderDB.UpdatePOStatus(lblPOID.Text,"Rejected");
        if (toRow > 0)
        {
            lbl_Msg.Text = "PO Rejected Sucessfully";
        }
    }
}
