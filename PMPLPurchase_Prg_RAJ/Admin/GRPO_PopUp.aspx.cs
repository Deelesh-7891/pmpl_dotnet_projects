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

public partial class Admin_GRPO_PopUp : System.Web.UI.Page
{
    //string str1 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            this.bindGridView();
        }
    }
    private void bindGridView()
    {
        //string sortExpression = ViewState["SortField"].ToString();
        //if (ViewState["SortDir"].ToString() == "DESC")
        //    sortExpression += " DESC";
        List<GRPO_PopUp> vendorlist = new List<GRPO_PopUp>();
        GRPO_PopUpComponent objgrpo_popup = new GRPO_PopUpComponent();
        vendorlist = objgrpo_popup.GetPopUpVendor();
        //vendorlist.Sort(new PriorityComparer(sortExpression));
        gv_VendDetails.DataSource = vendorlist;
        gv_VendDetails.DataBind();
        if (gv_VendDetails.Rows.Count == 0)
        {
            //lbl_Msg.Text = "No Record Found!";
            gv_VendDetails.Visible = false;
        }
        else
        {
            gv_VendDetails.Visible = true;
        }
    }    
    protected void gv_VendDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            RadioButton rdo = (RadioButton)e.Row.Cells[0].FindControl("rbtn");
            string vcode = e.Row.Cells[2].Text.Trim();
            string vname = e.Row.Cells[3].Text.Trim();
            ArrayList arr1=new ArrayList();
            if (rdo != null)
            {       
                rdo.Attributes.Add("onclick", "SetUniqueRadioButton1('MyGroupName',this,'" + vcode + "','" + vname + "')");
            }
        }
    }    
}
