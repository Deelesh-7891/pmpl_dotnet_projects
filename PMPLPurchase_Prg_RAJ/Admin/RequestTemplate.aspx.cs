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
using System.Collections.Generic;
using System.Text.RegularExpressions;

public partial class Admin_RequestTemplate : System.Web.UI.Page
{
    MyProfile myProfile;
    //int Gen_tempid = 0;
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
        if (!Page.IsPostBack)
        {
            string sqlCat = "select CatID as ID,Category as NAME from Categorymaster";
            clsDropDownList.FillDDL(ddl_Category, sqlCat);
            //clsDropDownList.FillDDL(ddl_ItemCode, Constants.tblItem, "ItemCode", "ItemName");
            ddl_Category_SelectedIndexChanged(new object(), new EventArgs());
            txt_TempName.Focus();
            if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "E")
            {
                if (Request.QueryString["tid"] != null)
                {
                    ViewState["Gen_tempid"] = Request.QueryString["tid"].ToString();
                    this.ShowTemplateByID(Convert.ToInt32(ViewState["Gen_tempid"].ToString()));
                }
                else
                {
                    lbtn_add.Enabled = false;
                }
            }
        }
    }
    #region Method Definition
    private void addupdateReqTemplate(int tmpid)
    {
        RequestTemplate objreq = new RequestTemplate();
        objreq.TempID = tmpid;
        objreq.TempName = txt_TempName.Text.Trim();
        objreq.TempComment = txt_TempComment.Text.Trim();
        objreq.TempStatus = ddl_TempStatus.SelectedValue;

        objreq.CatID = Convert.ToInt32(ddl_Category.SelectedValue);
        objreq.SubCatID = Convert.ToInt32(ddl_SubCategory.SelectedValue);
        objreq.ItemCode = ddl_ItemCode.SelectedValue;
        objreq.TempSubject = txt_TempSubject.Text.Trim();
        string FreeTBContent1 = txt_TempDesc.Text;
        string FreeTBContent2 = txt_Resolution.Text;
        objreq.TempDesc = FreeTBContent1.ToString();
        objreq.TempResolution = FreeTBContent2.ToString();
        objreq.TransBy = myProfile.UserID;
        int result = RequestTemplateDB.AddUpdateRequestTemplate(objreq);
        if (result == 1)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            if (tmpid == 0)
               
                lbl_Msg.Text = "Template added successfully.";
            else
                lbl_Msg.Text = "Template updated successfully.";

            lbtn_add.Enabled = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Blue;
            lbl_Msg.Text = "Template Name already exists !";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Template not added/updated!";
        }
    }
    private void ShowTemplateByID(int tpid)
    {
        DataSet ds = RequestTemplateDB.GetTemplateByID(tpid);
        if (ds.Tables[0].Rows.Count == 1)
        {
            txt_TempName.Text = ds.Tables[0].Rows[0]["TempName"].ToString();
            txt_TempComment.Text = ds.Tables[0].Rows[0]["TempComment"].ToString();
            Utility.SetDDLValue(ddl_TempStatus,ds.Tables[0].Rows[0]["TempStatus"].ToString());
            Utility.SetDDLValue(ddl_Category, ds.Tables[0].Rows[0]["CatID"].ToString());
            ddl_Category_SelectedIndexChanged(new object(), new EventArgs());
            Utility.SetDDLValue(ddl_SubCategory, ds.Tables[0].Rows[0]["SubCatID"].ToString());
            ddl_SubCategory_SelectedIndexChanged(new object(), new EventArgs());
            Utility.SetDDLValue(ddl_ItemCode, ds.Tables[0].Rows[0]["ItemCode"].ToString());
            txt_TempSubject.Text = ds.Tables[0].Rows[0]["TempSubject"].ToString();
            txt_TempDesc.Text = ds.Tables[0].Rows[0]["TempDesc"].ToString();
            txt_Resolution.Text = ds.Tables[0].Rows[0]["TempResolution"].ToString();
            string htmlText = ds.Tables[0].Rows[0]["TempDesc"].ToString();
            string plainttext = Regex.Replace(htmlText, "<[^>]+?>", "");
            //lbl_Msg.Text = plainttext;
        }
        else
        {
            lbtn_add.Enabled = false;
        }
    }
    
    #endregion

    protected void ddl_Category_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_SubCategory.Items.Clear();
        ddl_ItemCode.Items.Clear();
        if (ddl_Category.SelectedIndex > 0)
        {
            string sqlSubcat = "select SubCatID as ID, SubCatName as NAME from SubCategoryMaster where CatID=" + ddl_Category.SelectedValue;
            clsDropDownList.FillDDL(ddl_SubCategory, sqlSubcat);
        }
        else
        {
            //ddl_SubCategory.Items.Clear();
            //ddl_ItemCode.Items.Clear();
            ddl_SubCategory.Items.Insert(0, new ListItem("---- Select ----", "0"));
            
        }
        ddl_ItemCode.Items.Insert(0, new ListItem("---- Select ----", "0"));
    }
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "N")
        {
            this.addupdateReqTemplate(0);
        }
        else if (Request.QueryString["mode"] != null && Request.QueryString["mode"] == "E")
        {
            this.addupdateReqTemplate(Convert.ToInt32(ViewState["Gen_tempid"].ToString()));
        }
    }
    protected void lbtn_Close_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin/ViewReqTemplate.aspx");
    }
    protected void ddl_SubCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_ItemCode.Items.Clear();
        ddl_ItemCode.Items.Insert(0, new ListItem("---- Select ----", "0"));
        if (ddl_SubCategory.SelectedIndex > 0)
        {
            string sqlQry = "SELECT ReqItmID AS 'ID',ReqItem AS 'Name' FROM ReqItemMaster WHERE SubCatID=" + ddl_SubCategory.SelectedValue + " and CatID="+ ddl_Category.SelectedValue+";";
            clsDropDownList.FillDDL(ddl_ItemCode, sqlQry);
        }
        else
        {
            ddl_ItemCode.Items.Clear();
            ddl_ItemCode.Items.Insert(0, new ListItem("---- Select ----", "0"));
        }
    }
}
