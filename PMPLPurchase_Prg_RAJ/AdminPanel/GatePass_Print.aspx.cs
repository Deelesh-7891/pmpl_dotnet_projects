using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using RMG;

public partial class Transaction_Voucher_Print : System.Web.UI.Page
{
    DB db = new DB();
    decimal sumFooterValue = 0;
    decimal total = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["LocationCode"] == null)
        //{
        //    Response.Redirect("User_Login.aspx", false);
        //}

        if (!Page.IsPostBack)
        {
            filldetails();
        }
    }

    public void filldetails()
    {
        string str = " select e.loc_code as destloc,c.loc_name as sourceloc,b.LoginName,d.stock_code,d.name,a.* from stock_transaction a left outer join stock_transaction_qty f on a.id = f.trans_id left outer join stock_location c on a.source_loc = c.loc_id left outer join stock_location e on a.dest_loc = e.loc_id left outer join stock_master d on f.prod_qty = d.id left outer join UserMaster b on a.added_by = b.UserID where a.id = " + Request.QueryString["printid"] + "";

        DataSet ds = db.GetData(str);
        lblTransId.Text = ds.Tables[0].Rows[0]["id"].ToString();
        lblSourceLoc.Text = ds.Tables[0].Rows[0]["sourceloc"].ToString();
        lbldestLoc.Text = ds.Tables[0].Rows[0]["destloc"].ToString();
        lblRemarks.Text = ds.Tables[0].Rows[0]["remark"].ToString();
        lblRcdBy.Text = ds.Tables[0].Rows[0]["rec_by"].ToString();
        lblRecdDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["gatepass_date"]).ToShortDateString();
        lblIssueBy.Text = ds.Tables[0].Rows[0]["issu_by"].ToString();
        lblCreatedDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["added_on"]).ToShortDateString();
        lblstatus.Text = ds.Tables[0].Rows[0]["status"].ToString();
        

        string str1 = "select b.*,d.stock_code,d.name from stock_transaction_qty b ";
        str1 += "left outer join stock_master d on b.prod_qty = d.id where b.trans_id = " + Request.QueryString["printid"] + "";

        DataSet ds1 = db.GetDataTest(str1);
        gv_Item.DataSource = ds1;
        gv_Item.DataBind();

    }
    }