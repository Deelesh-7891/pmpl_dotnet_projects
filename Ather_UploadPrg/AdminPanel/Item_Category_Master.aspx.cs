using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RMG;
using System.Data;

public partial class Master_CategoryMaster : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!(Page.IsPostBack))
        {
            FillGrid();
        }
    }

    public void FillGrid()
    {
        string str = "select * from Category where ";
        if (txtSearch.Text != "")
        {
            str += "CategoryName like '%" + txtSearch.Text.Trim().Replace("'", "") + "%' ";
        }
        str += "CategoryName != '' order by CategoryName";
        Grd.DataSource = db.GetDataTest(str);
        Grd.DataBind();
    }

    public void clear()
    {
        txtName.Text = "";
        hd.Value = "";
        BtnSubmit.Text = "Submit";
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        if (hd.Value == "")
        {
            bool chk = db.ExistTest("select * from Category where CategoryName='" + txtName.Text + "'");
            if (chk)
            {
                Functions.MsgBox("Category Name Already Exists!");
            }
            else
            {
                db.ExecuteDataTest("insert into Category (CategoryName) values ('" + txtName.Text.Trim() + "')");
                clear();
                Functions.MsgBox("Category Added Successfully!");
                FillGrid();
            }
        }
        else
        {
            bool chk = db.ExistTest("select * from Category where CategoryName='" + txtName.Text + "' and ID!=" + hd.Value + "");
            if (chk)
            {
                Functions.MsgBox("Category Name Already Exists!");
            }
            else
            {
                db.ExecuteDataTest("update Category set CategoryName='" + txtName.Text.Trim() + "' where ID=" + hd.Value + "");
                clear();
                Functions.MsgBox("Category Update Successfully!");
                FillGrid();
            }
        }
    }
    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        FillGrid();
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        FillGrid();
    }
    protected void Grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Ed")
        {
            DataSet ds = db.GetDataTest("select * from Category where ID=" + e.CommandArgument + "");
            if (ds.Tables[0].Rows.Count > 0)
            {
                hd.Value = e.CommandArgument.ToString();
                txtName.Text = ds.Tables[0].Rows[0]["CategoryName"].ToString();
                BtnSubmit.Text = "Update";
            }
        }
        if (e.CommandName == "De")
        {
            db.ExecuteData("delete from Category where ID=" + e.CommandArgument + "");
            clear();
            FillGrid();
        }
    }
    protected void Grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Grd.PageIndex = e.NewPageIndex;
        FillGrid();
    }
    protected void Grd_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}