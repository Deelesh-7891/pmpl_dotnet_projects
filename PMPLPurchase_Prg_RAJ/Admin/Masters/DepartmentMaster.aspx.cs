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
using System.Drawing;

public partial class Admin_Masters_DepartmentMaster : System.Web.UI.Page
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
        if (myProfile.RoleID != Constants.roleAdmin && myProfile.RoleID != Constants.roleSvcEngineer)
        {
            Response.Redirect("~/Login.aspx");
        }
        if (!Page.IsPostBack)
        {
            this.SetUserAuthentication();
            lbtn_DeleteDept.Attributes.Add("onClick", "return ConfirmDelete();");
            fldSetAddUpdate.Visible = false;
            ViewState["SortField"] = "DeptName";
            ViewState["SortDir"] = "ASC";
            //clsDropDownList.FillDDL(ddl_Location, Constants.tblLocation, "LocID", "LocName");
            //ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
            this.bindGridView();
        }
    }

    #region Methods Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiDepartment);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Department.Visible = false;
                lbtn_DeleteDept.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Department.Visible = true;
                lbtn_DeleteDept.Visible = true;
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
    private void bindGridView()
    {
        string sortExpression = ViewState["SortField"].ToString();
        if (ViewState["SortDir"].ToString() == "DESC")
            sortExpression += " DESC";
        List<Department> departmentlist = new List<Department>();
        DepartmentComponent objdept = new DepartmentComponent();
        departmentlist = objdept.GetDepartmentData();
        departmentlist.Sort(new DepartmentComparer(sortExpression));
        gv_Department.DataSource = departmentlist;
        gv_Department.DataBind();
        if (gv_Department.Rows.Count == 0)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "No Record Found!";
            gv_Department.Visible = false;
        }
        else
        {
            gv_Department.Visible = true;
        }
    }
    private void clearData()
    {
        txt_DeptName.Text = string.Empty;
        txt_DeptDesc.Text = string.Empty;
        //Utility.SetDDLValue(ddl_Location, "0");
        //Utility.SetDDLValue(ddl_Plant, "0");
        lbtn_add.Enabled = true;
        lbtn_update.Enabled = false;
        lbl_Msg.Text = string.Empty;
        if (ViewState["DeptID"] != null)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Update Transaction Canceled";
            ViewState["DeptID"] = null;
        }
    }
    private void addupdateDepartment(int deptid)
    {
        Department objdept = new Department();
        objdept.DeptID = deptid;
        objdept.DeptName = txt_DeptName.Text.Trim().ToUpper();
        objdept.DeptDesc = txt_DeptDesc.Text.Trim().ToUpper();
        //objdept.LocID = Convert.ToInt32(ddl_Location.SelectedValue);
        //objdept.PlantID = Convert.ToInt32(ddl_Plant.SelectedValue);
        objdept.TransBy = myProfile.UserID;
        DepartmentComponent objdeptcomp = new DepartmentComponent();
        int result = objdeptcomp.AddUpdateDepartment(objdept);
        if (result == 1)
        {
            this.bindGridView();
            this.clearData();
            lbl_Msg.ForeColor = Color.Green;
            if (deptid == 0)
                lbl_Msg.Text = "Department added successfully.";
            else
                lbl_Msg.Text = "Department updated successfully.";
            fldSetAddUpdate.Visible = false;
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Department Name already exists !";
        }
        else
        {
            lbl_Msg.ForeColor = Color.Red;
            lbl_Msg.Text = "Department not added/updated!";
        }
    }
    //private void changeStatus(int deptid, int status, int transby)
    //{
    //    Hashtable ht = new Hashtable();
    //    ht.Add("deptId", deptid);
    //    ht.Add("status", status);
    //    ht.Add("transby", transby);

    //    int result = DepartmentComponent.SetDepartmentStatus(ht);
    //    this.bindGridView();
    //    if (result == 1)
    //    {
    //        lbl_Msg.ForeColor = Color.Green;
    //        if (status == 1)
    //            lbl_Msg.Text = "Department Activated Successfully.";
    //        else if (status == 0)
    //            lbl_Msg.Text = "Department Deactivated Successfully.";
    //    }
    //    else
    //    {
    //        lbl_Msg.ForeColor = Color.Red;
    //        lbl_Msg.Text = "Department not activated/deactivated";
    //    }
    //}

    private void DeleteDepartment(int deptid)
    {
        int result = DepartmentDB.DeleteDepartment(deptid);
        if (result == 1)
        {
            this.bindGridView();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "Department Deleted Successfully.";
        }
        else if (result == 2)
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Department already in use. Department can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "Department not Deleted";
        }
    }
    #endregion

    protected void gv_Department_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[6].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To delete this record?');");
            //e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Are you sure! To activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[7].Visible = false;
        }
    }
    //protected void ddl_Location_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    ddl_Plant.Items.Clear();
    //    if (ddl_Location.SelectedIndex > 0)
    //    {
    //        string qryplant = "Select PlantID AS 'ID',PlantName AS 'Name' from plantmaster where LocID=" + ddl_Location.SelectedValue;
    //        clsDropDownList.FillDDL(ddl_Plant, qryplant);
    //    }
    //    else
    //    {
    //        ddl_Plant.Items.Insert(0, new ListItem("---- Select ----", "0"));
    //    }
    //    Utility.SetDDLValue(ddl_Plant, "0");
    //}
    protected void gv_Department_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            //if (e.Row.Cells[4].Text == "0")
            //{
            //    e.Row.Cells[5].Enabled = false;
            //    e.Row.Cells[6].Visible = false;
            //    e.Row.Cells[7].Visible = true;
            //    e.Row.ForeColor = System.Drawing.Color.Gray;
            //}
            //else
            //{
            //    e.Row.Cells[5].Enabled = true;
            //    e.Row.Cells[6].Visible = true;
            //    e.Row.Cells[7].Visible = false;
            //}
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[5].Visible = false;
                //e.Row.Cells[6].Visible = false;
                //e.Row.Cells[7].Visible = false;
            }
        }
        if ((e.Row.RowType == DataControlRowType.Header))
        {
            //adding an attribut for onclick event on the check box in the hearder and passing the ClientID of the Select All checkbox
            CheckBox chk = (CheckBox)e.Row.FindControl("chk");
            if (chk != null)
                chk.Attributes.Add("onclick", "javascript:SelectAll('" + chk.ClientID + "')");
        }
    }
    protected void gv_Department_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void gv_Department_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Edit Department";
        ViewState["DeptID"] = gv_Department.SelectedRow.Cells[1].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_DeptName.Text = gv_Department.SelectedRow.Cells[2].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        txt_DeptDesc.Text = gv_Department.SelectedRow.Cells[3].Text.Replace("&nbsp;", " ").Replace("&amp;", "&");
        //if (gv_Department.SelectedRow.Cells[4].Text.Trim() != string.Empty)
        //{
        //    Utility.SetDDLValue(ddl_Location, gv_Department.SelectedRow.Cells[4].Text.Trim());
        //    ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
        //    if (gv_Department.SelectedRow.Cells[6].Text.Trim() != string.Empty)
        //    {
        //        Utility.SetDDLValue(ddl_Plant, gv_Department.SelectedRow.Cells[6].Text.Trim());
        //    }
        //    else
        //    {
        //        Utility.SetDDLValue(ddl_Plant, "0");
        //    }
        //}
        //else
        //{            
        //    Utility.SetDDLValue(ddl_Location, "0");
        //    ddl_Location_SelectedIndexChanged(new object(), new EventArgs());
        //}
        lbtn_add.Enabled = false;
        lbtn_update.Enabled = true;
        txt_DeptName.Focus();
    }
    protected void lbtn_Department_Click(object sender, EventArgs e)
    {
        lbl_Msg.Text = string.Empty;
        fldSetAddUpdate.Visible = true;
        ld.InnerText = "Add Department";
        this.clearData();
    }
    //protected void gv_Department_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    gv_Department.PageIndex = e.NewPageIndex;
    //    this.bindGridView();
    //}
    protected void lbtn_add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Department
        this.addupdateDepartment(0);
    }
    protected void lbtn_update_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        if (ViewState["DeptID"] != null)
        {
            // Update Department
            int deptid = Convert.ToInt32(ViewState["DeptID"].ToString());
            this.addupdateDepartment(deptid);
        }
    }
    protected void lbtn_cancel_Click(object sender, EventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
    }
    protected void gv_Department_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        this.clearData();
        fldSetAddUpdate.Visible = false;
        //
        int deptid = Convert.ToInt32(gv_Department.DataKeys[e.RowIndex].Value);
        //int status = Convert.ToInt32(gv_Department.Rows[e.RowIndex].Cells[4].Text.Trim());
        //int transby = myProfile.UserID;
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        //
        //this.changeStatus(deptid, status, transby); 
        DeleteDepartment(deptid);
    }
    protected void lbtn_DeleteDept_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues = gv_Department.GetSelectedItems("chk");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove Department
            int j = 0;
            Department[] objDept = new Department[arrSelectedValues.Count];

            for (int r = 0; r < gv_Department.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)gv_Department.Rows[r].FindControl("chk");
                if (chk != null && chk.Checked)
                {
                    objDept[j] = new Department();
                    objDept[j].DeptID = Convert.ToInt32(gv_Department.Rows[r].Cells[1].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht = DepartmentDB.RemoveDepartment(objDept);
                if (ht != null)
                {
                    int count_delete = Convert.ToInt32(ht["count_delete"].ToString());
                    int count_Inuse = Convert.ToInt32(ht["count_Inuse"].ToString());
                    if (count_delete == 0 && count_Inuse == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Records Not Deleted !');", true);
                        return;
                    }
                    else
                    {
                        string msg = string.Empty;
                        if (count_delete >= 0)
                        {
                            msg = count_delete + " Records Deleted";
                        }
                        if (count_Inuse >= 0)
                        {
                            msg += " and " + count_Inuse + " Records are in Use";
                        }
                        string alertmsg = "alert('" + msg + "');";
                        lbl_Msg.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", alertmsg, true);

                        bindGridView();
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    protected void gv_Department_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Department.PageIndex = e.NewPageIndex;
        bindGridView();
    }
}
