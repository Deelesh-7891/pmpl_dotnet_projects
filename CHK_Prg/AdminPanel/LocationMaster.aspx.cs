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
            FillCategory();
        }
    }

    public void FillCategory()
    {
        DrpRegion.DataSource = db.GetDataTest("select * from RegionMaster order by RegionName");
        DrpRegion.DataTextField = "RegionName";
        DrpRegion.DataValueField = "RegionId";
        DrpRegion.DataBind();
        DrpRegion.Items.Insert(0, "Select Region");
    }

    public void FillGrid()
    {
        string str = "select * from Location where ";
        if (txtSearch.Text != "")
        {
            str += "LocationName like '%" + txtSearch.Text.Trim().Replace("'", "") + "%' and ";
        }

        if (DrpRegion.SelectedValue != null)
        {
            str += "RegionId = '" + DrpRegion.SelectedValue + "' and ";
        }

        str += "LocationName !='' order by LocationName";
        Grd.DataSource = db.GetDataTest(str);
        Grd.DataBind();
    }

    public void clear()
    {
        txtName.Text = "";
        txtDMSCode.Text = "";
        txtLERPLocCode.Text = "";
        //txtTax.Text = "";
        hd.Value = "";
        BtnSubmit.Text = "Submit";
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        if (hd.Value == "")
        {
            bool chk = db.ExistTest("select * from Location where LocationName='" + txtName.Text + "' and LocationId = " + DrpRegion.SelectedValue + "");
            if (chk)
            {
                Functions.MsgBox("Location Name Already Exists!");
            }
            else
            {
                db.ExecuteDataTest("insert into Location (LocationName,DMS_Code,ERP_Code,RegionId) values ('" + txtName.Text.Trim() + "','" + txtDMSCode.Text.Trim() + "','" + txtLERPLocCode.Text.Trim() + "'," + DrpRegion.SelectedValue + ")");
                clear();
                Functions.MsgBox("Location Added Successfully!");
                FillGrid();
            }
        }
        else
        {
            bool chk = db.ExistTest("select * from Location where LocationName='" + txtName.Text + "' and LocationId=" + hd.Value + "");
            if (chk)
            {
                Functions.MsgBox("Location Name Already Exists!");
            }
            else
            {
                db.ExecuteDataTest("update Location set LocationName = '" + txtName.Text.Trim() + "',DMS_Code = '" + txtDMSCode.Text.Trim() + "',ERP_Code = '" + txtLERPLocCode.Text.Trim() + "' where LocationId =" + hd.Value + "");
                clear();
                Functions.MsgBox("Location Update Successfully!");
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
            DataSet ds = db.GetDataTest("select * from Location where LocationId =" + e.CommandArgument + "");
            if (ds.Tables[0].Rows.Count > 0)
            {
                hd.Value = e.CommandArgument.ToString();
                txtName.Text = ds.Tables[0].Rows[0]["LocationName"].ToString();
                txtDMSCode.Text = ds.Tables[0].Rows[0]["DMS_Code"].ToString();
                txtLERPLocCode.Text = ds.Tables[0].Rows[0]["ERP_Code"].ToString();
                BtnSubmit.Text = "Update";
            }
        }
        if (e.CommandName == "De")
        {
            db.ExecuteData("delete from Location where LocationId = " + e.CommandArgument + "");
            clear();
            FillGrid();
        }
    }
    protected void Grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Grd.PageIndex = e.NewPageIndex;
        FillGrid();
    }
    protected void DrpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillGrid();
    }
}