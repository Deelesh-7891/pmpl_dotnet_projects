using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using RMG;
using TestDatabaseTableAdapters;

public partial class quick_view : System.Web.UI.Page
{
    DB db = new DB();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["AccountNum"] != null)
            {
                ViewState["AccountNum"] = Request.QueryString["AccountNum"];
                FillPaymentDlt();
                lblAccount.Text = ViewState["AccountNum"].ToString();
            }
        }
    }

    public void FillPaymentDlt()
    {
        string str = "SELECT * FROM harish.CustomerRecipts WHERE harish.CustomerRecipts.VOUCHER = '" + ViewState["AccountNum"] + "' and ";
        str += "harish.CustomerRecipts.Id != 0 order by RctDate desc";
        DataSet ds = db.GetData(str);
        grdContact1.DataSource = ds;
        grdContact1.DataBind();
    }


    protected void grdContact_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CustomerReciptsTableAdapter CustomerRecipts = new CustomerReciptsTableAdapter();
        //DataTable CustomerRecipt = CustomerRecipts.GetData1();
        //DataTable CustomerRecipt1 = CustomerRecipts.GetData2();
        //MainLogTableAdapter unitMaster = new MainLogTableAdapter();
        //DataTable UnitMasters = unitMaster.GetData();

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblType = (Label)e.Row.FindControl("lblType");
            if (lblType != null)
            {
                string typeId = lblType.Text;

                //lblType.Text = (string)productMaster.GetTypeById(typeId);
            }
            DropDownList cmbType = (DropDownList)e.Row.FindControl("cmbType");
            if (cmbType != null)
            {
                //cmbType.DataSource = CustomerRecipt1;
                //cmbType.DataTextField = "IssueStatus";
                //cmbType.DataValueField = "IssueID";
                cmbType.DataBind();
                //cmbType.SelectedValue = grdContact.DataKeys[e.Row.RowIndex].Values[1].ToString();
            }

            //Label lblSex = (Label)e.Row.FindControl("lblSex");
            //if (lblSex != null)
            //{
                //string sexId = lblSex.Text;
                //lblSex.Text = (string)unitMaster.GetUnitById(sexId);
            //}
            //DropDownList ddlSex = (DropDownList)e.Row.FindControl("ddlSex");
            //if (ddlSex != null)
            //{
            //    ddlSex.DataSource = UnitMasters;
            //    ddlSex.DataTextField = "LocationName";
            //    ddlSex.DataValueField = "LocationId";
            //    ddlSex.DataBind();
            //    ddlSex.SelectedValue = grdContact.DataKeys[e.Row.RowIndex].Values[1].ToString();
            //}

        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //DropDownList cmbNewType = (DropDownList)e.Row.FindControl("cmbNewType");
            //cmbNewType.DataSource = MainLogs1;
            //cmbNewType.DataBind();
            //cmbNewType.Items.Insert(0, "Pending");

            //DropDownList ddlNewSex = (DropDownList)e.Row.FindControl("ddlNewSex");
            ////ddlNewSex.DataSource = UnitMasters;
            //ddlNewSex.DataBind();
            //ddlNewSex.Items.Insert(0, "Select Unit");
        }
    }


    protected void grdContact_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdContact1.EditIndex = -1;
        FillPaymentDlt();
    }

    protected void grdContact_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        CustomerReciptsTableAdapter CustomerRecipts = new CustomerReciptsTableAdapter();
        //bool flag = false;
        Label Id = (Label)grdContact1.Rows[e.RowIndex].FindControl("Id");

        //TextBox txtName = (TextBox)grdContact.Rows[e.RowIndex].FindControl("txtName");
        //DropDownList cmbType = (DropDownList)grdContact.Rows[e.RowIndex].FindControl("cmbType");

        TextBox txtRctNo = (TextBox)grdContact1.Rows[e.RowIndex].FindControl("txtRctNo");
        TextBox txtRctDate = (TextBox)grdContact1.Rows[e.RowIndex].FindControl("txtRctDate");
        TextBox txtRctAmt = (TextBox)grdContact1.Rows[e.RowIndex].FindControl("txtRctAmt");
        TextBox txtRemarks = (TextBox)grdContact1.Rows[e.RowIndex].FindControl("txtRemarks");
        //TextBox txtNewIssueDescription = (TextBox)grdContact.Rows[e.RowIndex].FindControl("txtIssueDescription");
        //TextBox txtNewRemarks = (TextBox)grdContact.Rows[e.RowIndex].FindControl("txtRemarks");
        //DropDownList cmbNewType = (DropDownList)grdContact.Rows[e.RowIndex].FindControl("cmbType");
        //TextBox txtNewClosingDate = (TextBox)grdContact.Rows[e.RowIndex].FindControl("txtClosingDate");
        //if (chkActive.Checked) flag = true; else flag = false;

        CustomerRecipts.UpdateQuery(ViewState["AccountNum"].ToString(),txtRctNo.Text, Convert.ToDateTime(txtRctDate.Text), Convert.ToDecimal(txtRctAmt.Text), txtRemarks.Text, Convert.ToInt32(Id.Text));
        grdContact1.EditIndex = -1;
        FillPaymentDlt();
    }

    protected void grdContact_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        CustomerReciptsTableAdapter CustomerRecipts = new CustomerReciptsTableAdapter();
        int id = Convert.ToInt32(grdContact1.DataKeys[e.RowIndex].Values[0].ToString());
        //MainLog.DeleteContact(id);
        FillPaymentDlt();
    }

    protected void grdContact_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        CustomerReciptsTableAdapter CustomerRecipts = new CustomerReciptsTableAdapter();
        //bool flag = false;
       
        if (e.CommandName.Equals("Insert"))
        {
            TextBox txtNewRctNo = (TextBox)grdContact1.HeaderRow.FindControl("txtNewRctNo");
            TextBox txtNewRctDate = (TextBox)grdContact1.HeaderRow.FindControl("txtNewRctDate");
            TextBox txtNewRctAmt = (TextBox)grdContact1.HeaderRow.FindControl("txtNewRctAmt");
            TextBox txtNewRemarks = (TextBox)grdContact1.HeaderRow.FindControl("txtNewRemarks");
            //DropDownList cmbNewType = (DropDownList)grdContact1.HeaderRow.FindControl("cmbNewType");

            //int SPID = Convert.ToInt32(DrpLocation.SelectedValue);
            //if (chkNewActive.Checked) flag = true; else flag = false;
            CustomerRecipts.InsertQuery(ViewState["AccountNum"].ToString(), txtNewRctNo.Text, Convert.ToDateTime(txtNewRctDate.Text),Convert.ToDecimal(txtNewRctAmt.Text),Convert.ToInt32(Session["recid"]),txtNewRemarks.Text);
            FillPaymentDlt();
        }

        if (e.CommandName == "De")
        {

            //DataSet ds = db.GetData("select * from  where TransInId=" + e.CommandArgument.ToString() + "");
            db.ExecuteData("delete from harish.CustomerRecipts where Id=" + e.CommandArgument.ToString() + "");
            //Functions.MsgBox("Transaction Cancelled Sucessfully");
            FillPaymentDlt();
        }
    }

    protected void grdContact_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdContact1.EditIndex = e.NewEditIndex;
        FillPaymentDlt();
    }


    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
       
        //bool chk = db.Exist("select * from CustomerMaster where CustomerName='" + txtName.Text + "'");
        //    if (chk)
        //    {
        //        Functions.MsgBox("Customer Name Already Exists!");
        //    }
        //    else
        //    {
        //        db.ExecuteData("insert into CustomerMaster(CustomerName,Add1,Add2,City,StateName,MobileNo,Email) values ('" + txtName.Text.Trim() + "','" + txtAdd1.Text.Trim() + "','" + txtAdd2.Text.Trim() + "','" + txtCityName.Text.Trim() + "','" + txtStateName.Text.Trim() + "','" + txtMobileNo.Text.Trim() + "','" + txtEmail.Text.Trim() + "')");
        //        clear();

        //        lblMsg.Visible = true;
        //        lblMsg.Text = "CustomerMaster Update Successfully!";
        //    }
    }

    //public void add()
    //{
    //    if(Request.QueryString["TaxId"] == null)
    //    {
    //        bool chk = db.Exist("select * from SalesTax where SalesTaxName='" + txtTaxName.Text + "'");
    //        if (chk)
    //        {
    //            Functions.MsgBox("Tax Already Exists!");
    //        }
    //        else
    //        {
    //            db.ExecuteData("insert into SalesTax(SalesTaxName,Per) values ('" + txtTaxName.Text.Trim() + "', " + txtPer.Text + ")");
    //            clear();
    //            Functions.MsgBox("New Tax Added Successfully!");
    //        }
    //    }
    //    else
    //    {
    //        bool chk = db.Exist("select * from SalesTax where SalesTaxName='" + txtTaxName.Text + "' and TaxId!=" + Request.QueryString["TaxId"] + "");
    //        if (chk)
    //        {
    //            Functions.MsgBox("Tax Name Already Exists!");
    //        }
    //        else
    //        {
    //            db.ExecuteData("update SalesTax set SalesTaxName='" + txtTaxName.Text.Trim() + "', Per = '" + txtPer.Text.Trim() + "' where TaxId=" + Request.QueryString["TaxId"] + "");
    //            clear();
    //            Functions.MsgBox("Tax Name Update Successfully!");
    //            Response.Redirect("Tax_Config.aspx");
    //        }
    //    }
    //}

    public void clear()
    {
        //txtTaxName.Text = "";
        //txtPer.Text = "";
        //hd.Value = "";
       
    }

    
}