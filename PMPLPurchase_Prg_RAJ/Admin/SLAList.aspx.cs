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

public partial class Admin_SLAList : System.Web.UI.Page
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
            this.BindGrid();
        }
    }

    #region Method Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiSLAList);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_AddNew.Visible = false;
                lbtn_Delete.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_AddNew.Visible = true;
                lbtn_Delete.Visible = true;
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
    private void BindGrid()
    {
        DataSet ds = new DataSet();
        ds = SlaMasterDB.GetSLAData();
        Gv_SLA.DataSource = ds;
        Gv_SLA.DataBind();
    }
    private void changeStatus(string slaname, int status, int transby)
    {
        Hashtable ht = new Hashtable();
        ht.Add("slaname", slaname);
        ht.Add("status", status);
        ht.Add("transby", transby);

        int result =SlaMasterComp.SetSlaStatus(ht);
        this.BindGrid();
        if (result == 1)
        {
            if (status == 1)
                lbl_Msg.Text = "SLA Activated";
            else if (status == 0)
                lbl_Msg.Text = "SLA Deactivated";
        }
        else
        {
            lbl_Msg.Text = "SLA not activated/deactivated";
        }
    }
    private void DeleteSLA(string slaname)
    {
        //Hashtable ht = new Hashtable();
        //ht.Add("AmcID", amcid);
        //this.clearData();
        //fldSetAddUpdate.Visible = false;
        SlaMasterComp objslacomp = new SlaMasterComp();
        string result = objslacomp.DeleteSLA(slaname);
        if (result == "1")
        {
            this.BindGrid();
            lbl_Msg.ForeColor = System.Drawing.Color.Green;
            lbl_Msg.Text = "SLA  Deleted Successfully.";
        }
        else if (result =="2")
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "SLA already in use. SLA  can not Deleted.";
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text = "SLA  not Deleted";
        }
    }
    #endregion

    protected void lbtn_AddNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("SLADetails.aspx");
    }
    protected void Gv_SLA_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        //
        string slaName =Convert.ToString(Gv_SLA.DataKeys[e.RowIndex].Value);
        this.DeleteSLA(slaName);
        //int status = Convert.ToInt32(Gv_SLA.Rows[e.RowIndex].Cells[4].Text.Trim());
        //int transby = 0;
        //if (status == 0)
        //    status = 1;
        //else if (status == 1)
        //    status = 0;
        ////
        //this.changeStatus(slaName, status, transby);

    }
    protected void Gv_SLA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
            if (e.Row.Cells[5].Text == "0")
            {
                e.Row.Cells[6].Enabled = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = true;
                e.Row.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                e.Row.Cells[6].Enabled = true;
                e.Row.Cells[7].Visible = true;
                e.Row.Cells[8].Visible = false;
            }
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = false;
            }
        }
    }
    protected void Gv_SLA_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("OnClick", "javascript:return confirm('Do you want to delete this record?');");
            e.Row.Cells[8].Attributes.Add("OnClick", "javascript:return confirm('Do you want to activate this record?');");
        }
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[8].Visible = false;
        }
    }
    protected void lbtn_Delete_Click(object sender, EventArgs e)
    {
        ArrayList arrSelectedValues =Gv_SLA.GetSelectedItems("chk_Delete");
        if (arrSelectedValues == null || arrSelectedValues.Count == 0)
        {
            //lbl_Msg.Text = "No row selected to delete request";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('No row selected to delete request !');", true);
            return;
        }

        try
        {
            #region Remove SLA
            int j = 0;
            SlaMaster[] objsla = new SlaMaster[arrSelectedValues.Count];

            for (int r = 0; r < Gv_SLA.Rows.Count; r++)
            {
                CheckBox chk = (CheckBox)Gv_SLA.Rows[r].FindControl("chk_Delete");
                if (chk != null && chk.Checked)
                {
                    objsla[j] = new SlaMaster();
                    objsla[j].SLAName= (Gv_SLA.Rows[r].Cells[2].Text.Trim());
                    j++;
                }
            }
            #endregion

            if (j > 0)
            {
                Hashtable ht = new Hashtable();
                ht =SlaMasterDB.RemoveSLA(objsla);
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

                        BindGrid();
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
}
