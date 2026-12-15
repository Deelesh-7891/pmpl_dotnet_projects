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
using System.Text;
using System.IO;

public partial class Admin_Reports_RequestReport : System.Web.UI.Page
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
            pnl_Print.Visible = false;
            ViewState["SortField"] = "SRID";
            ViewState["SortDir"] = "ASC";
            //clsDropDownList.FillDDLAll(ddl_Requester, Constants.tblUser, "UserID", "EmpName");
            string sqlQry_req = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'Name' FROM UserMaster order by [Name]";
            clsDropDownList.FillDDL(ddl_Requester, sqlQry_req);
            clsDropDownList.FillDDLAll(ddl_Category, Constants.tblCategory, "CatID", "Category");
            clsDropDownList.FillDDLAll(ddl_Priority, Constants.tblPriority, "PrID", "PrName");
            //clsDropDownList.FillDDLAll(ddl_Level, Constants.tblLevel, "LevelID", "LevelName");
            clsDropDownList.FillDDLAll(ddl_Status, Constants.tblStatus, "StatusID", "StatusName");
            clsDropDownList.FillDDLAll(ddl_location, Constants.tblLocation, "LocID", "LocName");
           //img_FromDate.Attributes.Add("onclick", "displayCalendar(" + txt_FromDate.ClientID + ",'dd/mm/yyyy'," + txt_FromDate.ClientID + ")");
           //img_ToDate.Attributes.Add("onclick", "displayCalendar(" + txt_ToDate.ClientID + ",'dd/mm/yyyy'," +txt_ToDate.ClientID + ")");
           string sqlQry = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'"; //"SELECT UserID AS 'ID',EmpName AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
           ddl_Store.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---- Select ----", "0"));
           clsDropDownList.FillDDL(ddl_SvcEngg, sqlQry);
           txt_FromDate.Attributes.Add("readOnly", "true");
           txt_ToDate.Attributes.Add("readonly", "true");
            pnl_Print.Visible = false;
            //this.ddl_Status.Focus();
            ddl_Category.Focus();
        }
    }  
    public void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        bool bCond = false;
        StringBuilder sbCond = new StringBuilder();
        if (ddl_Status.SelectedIndex>0)
        {
            if (bCond)
            {
                sbCond.Append(" WHERE ReqStatusName='" + ddl_Status.SelectedItem + "'");
            }
            else
            {
                sbCond.Append(" WHERE ReqStatusName='" + ddl_Status.SelectedItem + "'");
                bCond = true;
            }
            
        }
        if (ddl_Category.SelectedIndex>0)
        {
            if (bCond)
            {
                sbCond.Append(" AND CatID='" + ddl_Category.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE CatID='" + ddl_Category.SelectedValue + "'");
                bCond = true;
            }
        }
        //if (ddl_Level.SelectedIndex>0)
        //{
        //    if (bCond)
        //    {
        //        sbCond.Append(" AND S.LevelID='" + ddl_Level.SelectedValue + "'");
        //    }
        //    else
        //    {
        //        sbCond.Append(" WHERE S.LevelID='" + ddl_Level.SelectedValue + "'");
        //        bCond = true;
        //    }
        //}
        if (ddl_Priority.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND PrID='" + ddl_Priority.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE PrID='" + ddl_Priority.SelectedValue + "'");
                bCond = true;
            }
        }
        if (ddl_SvcEngg.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND AssignedToName='" + ddl_SvcEngg.SelectedItem + "'");
            }
            else
            {
                sbCond.Append(" WHERE AssignedToName='" + ddl_SvcEngg.SelectedItem + "'");
                bCond = true;
            }
        }
        if (ddl_Requester.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND RequesterName='" + ddl_Requester.SelectedItem + "'");
            }
            else
            {
                sbCond.Append(" WHERE RequesterName='" + ddl_Requester.SelectedItem + "'");
                bCond = true;
            }
        }

        if (ddl_location.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND LocID='" + ddl_location.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE LocID='" + ddl_location.SelectedValue + "'");
                bCond = true;
            }
        }

        if (ddl_Store.SelectedIndex > 0)
        {
            if (bCond)
            {
                sbCond.Append(" AND StoreID='" + ddl_Store.SelectedValue + "'");
            }
            else
            {
                sbCond.Append(" WHERE StoreID='" + ddl_Store.SelectedValue + "'");
                bCond = true;
            }
        }

        if (txt_FromDate.Text!= string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND CreatedON>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE CreatedON>='" + Cls_ValidateDate.Validate_DateConCat(txt_FromDate.Text.Trim()) + "'");
                bCond = true;
            }
        }
        if (txt_ToDate.Text != string.Empty)
        {
            if (bCond)
            {
                sbCond.Append(" AND CreatedON<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
            }
            else
            {
                sbCond.Append(" WHERE CreatedON<='" + Cls_ValidateDate.Validate_DateConCat(txt_ToDate.Text.Trim()) + "'");
                bCond = true;
            }
        }       
        sbCond.Append(" ORDER BY " + sortExpression);
        DataSet ds = new DataSet();
        ds = SvcRequestDB.GetSvcReport_Data(sbCond);
        gdv_Report.DataSource = ds;
        gdv_Report.DataBind();
        if (ds.Tables[0].Rows.Count == 0)
        {
           lbl_Status.ForeColor = System.Drawing.Color.Red;
           lbl_Status.Text = "No Record Found!";
           gdv_Report.Visible = false;
           pnl_Print.Visible = false;
        }
        else
        {
            lbl_Status.Text = string.Empty;
            gdv_Report.Visible = true;
            pnl_Print.Visible = true;
        }
    }
    protected void gdv_Report_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (e.SortExpression == ViewState["SortField"].ToString())
        {
            switch (ViewState["SortDir"].ToString())
            {
                case "ASC":
                    ViewState["SortDir"] = "DESC";
                    break;
                case "DESC":
                    ViewState["SortDir"] = "ASC";
                    break;
            }
        }
        else
        {
            ViewState["SortField"] = e.SortExpression;
            ViewState["SortDir"] = "ASC";
        }
        this.bindGridView();
    }
    protected void Imgbtn_excel_Click(object sender, ImageClickEventArgs e)
    {
        HtmlForm form = new HtmlForm();
        string attachment = "attachment;filename=Service Request Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter stw = new StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        form.Controls.Add(gdv_Report);
        this.Controls.Add(form);
        form.RenderControl(htextw);
        Response.Write(stw.ToString());
        Response.End();
    }
    private void bindStoreDDL()
    {
        DataSet dsStore = new DataSet();
        int locId = Convert.ToInt32(ddl_location.SelectedValue);
        dsStore = InventoryDB.GetStoreList(locId);
        if (dsStore != null && dsStore.Tables[0].Rows.Count > 0)
        {
            ddl_Store.DataSource = dsStore;
            ddl_Store.DataTextField = "StoreName";
            ddl_Store.DataValueField = "StoreID";
            ddl_Store.DataBind();
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        this.bindGridView();
    }
    protected void ddl_location_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_Store.Items.Clear();
        if (ddl_location.SelectedIndex > 0)
        {
            this.bindStoreDDL();
        }
        ddl_Store.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---- Select ----", "0"));
    }
    protected void ddl_Interval_SelectedIndexChanged(object sender, EventArgs e)
    {
        int year = DateTime.Today.Year;
        int quarter = Convert.ToInt32(ddl_Interval.SelectedValue);
        DateTime firstdate_quarter = new DateTime();
        DateTime lastdate_quarter = new DateTime();

        if (ddl_Interval.SelectedIndex == 0)
        {
            txt_FromDate.Text = string.Empty;
            txt_ToDate.Text = string.Empty;
        }
        else
        {
            if (Convert.ToInt32(ddl_Interval.SelectedValue) != 5)
            {
                firstdate_quarter = Utility.GetStartOfQuarter(year, quarter);
                txt_FromDate.Text = firstdate_quarter.ToString("dd/MM/yyyy");

                lastdate_quarter = Utility.GetEndOfQuarter(year, quarter);
                txt_ToDate.Text = lastdate_quarter.ToString("dd/MM/yyyy");
            }
            else
            {
                txt_FromDate.Text = Utility.GetStartOfYear(year).ToString("dd/MM/yyyy");
                txt_ToDate.Text = Utility.GetEndOfYear(year).ToString("dd/MM/yyyy");
            }
        }
    }
    protected void gdv_Report_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
    }
}
