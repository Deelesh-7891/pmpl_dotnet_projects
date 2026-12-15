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

public partial class Admin_Permission : System.Web.UI.Page
{
    MyProfile myProfile;
    string roleid = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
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
            if (Request.QueryString["RoleID"] != null)
            {
                ViewState["RoleID"] = Request.QueryString["RoleID"].ToString();
                ViewState["RoleName"] = Request.QueryString["RoleName"].ToString();
                hdn_RoleID.Value = ViewState["RoleID"].ToString();
                lbl_Role.Text = ViewState["RoleName"].ToString();
                roleid = hdn_RoleID.Value;
                this.BindGrid(roleid);
            }
            else
            {
                lbl_Msg.ForeColor = System.Drawing.Color.Red;
                lbl_Msg.Text = "Please Select Role";
            }
                          
        }
    }
    #region MethodDefinition
    private void GenerateUniqueData(int cellno)
    {
        string initialnamevalue = Gdv_Permission.Rows[0].Cells[3].Text;
        for (int i = 1; i < Gdv_Permission.Rows.Count; i++)
        {
            if (Gdv_Permission.Rows[i].Cells[3].Text == initialnamevalue)
                Gdv_Permission.Rows[i].Cells[3].Text = string.Empty;
            else
                initialnamevalue = Gdv_Permission.Rows[i].Cells[3].Text;
        }
    }
    private void addupdatePermission(string PerID)
    {
        if (lbl_Role.Text != string.Empty)
        {
            Page.Validate();
            if (!Page.IsValid)
            {
                return;
            }
            int isValid = 0;
            int isCount = 0;
            bool isCheck = true;

            for (int r = 0; r < Gdv_Permission.Rows.Count; r++)
            {
                try
                {
                    string roleid = string.Empty;
                    int permid = 0;
                    int modid = 0;
                    int moditemid = 0;
                    bool viewonly = false;
                    bool fullctrl = false;
                    roleid = Gdv_Permission.Rows[r].Cells[0].Text;
                    modid = Convert.ToInt32(Gdv_Permission.Rows[r].Cells[1].Text);
                    moditemid = Convert.ToInt32(Gdv_Permission.Rows[r].Cells[2].Text);
                    CheckBox chk_ViewOnly = (CheckBox)Gdv_Permission.Rows[r].Cells[5].FindControl("chk_ViewOnly");
                    CheckBox chk_FullCtrl = (CheckBox)Gdv_Permission.Rows[r].Cells[6].FindControl("chk_FullCtrl");
                    if (roleid != string.Empty && modid != 0 && moditemid != 0)
                    {
                        //if ((chk_ViewOnly.Checked) || (chk_FullCtrl.Checked))
                        //{
                            isValid++;
                        //}
                    }
                    else if (isCheck)
                    {
                        lbl_Msg.ForeColor = System.Drawing.Color.Red;
                        if (roleid == string.Empty && modid == 0 && moditemid == 0)
                        {
                            lbl_Msg.Text = "role can not be Empty";
                            return;
                        }
                    }

                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                    Response.End();
                }
            }
            if (isValid == 0 && isCount == Gdv_Permission.Rows.Count)
            {
                return;
            }
            try
            {
                int j = 0;
                Permission[] objper = new Permission[isValid];
                for (int r = 0; r < Gdv_Permission.Rows.Count; r++)
                {
                    string roleid = string.Empty;
                    //int permid = 0;
                    int modid = 0;
                    int moditemid = 0;
                    bool viewonly = false;
                    bool fullctrl = false;
                    roleid = Gdv_Permission.Rows[r].Cells[0].Text;
                    modid = Convert.ToInt32(Gdv_Permission.Rows[r].Cells[1].Text);
                    moditemid = Convert.ToInt32(Gdv_Permission.Rows[r].Cells[2].Text);
                    CheckBox chk_ViewOnly = (CheckBox)Gdv_Permission.Rows[r].Cells[5].FindControl("chk_ViewOnly");
                    if (chk_ViewOnly.Checked)
                    {
                        viewonly = true;
                    }
                    else
                    {
                        viewonly = false;
                    }
                    CheckBox chk_FullCtrl = (CheckBox)Gdv_Permission.Rows[r].Cells[6].FindControl("chk_FullCtrl");
                    if (chk_ViewOnly.Checked)
                    {
                        fullctrl = true;
                    }
                    else
                    {
                        fullctrl = false;
                    }
                    if (roleid != string.Empty && modid != 0 && moditemid != 0)
                    {
                        //if ((chk_ViewOnly.Checked) || (chk_FullCtrl.Checked))
                        //{
                            if (chk_ViewOnly.Checked==true)
                            {
                                viewonly = true;
                            }
                            else
                            {
                                viewonly = false;
                            }
                            if (chk_FullCtrl.Checked == true)
                            {
                                fullctrl = true;
                            }
                            else
                            {
                                fullctrl = false;
                            }
                            objper[j] = new Permission();
                            objper[j].RoleID = roleid;
                            objper[j].ModID = modid;
                            objper[j].ModItemID = moditemid;
                            objper[j].ViewOnly = viewonly;
                            objper[j].FullControl = fullctrl;
                            j++;
                        //}
                    }
                }
                if (j > 0)
                {
                    int result = PermissionDB.AddUpdatePermission(objper);
                    if (result == 1)
                    {
                        lbl_Msg.ForeColor = System.Drawing.Color.Green;
                        lbl_Msg.Text = "Permission Updated successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
        else
        {
            lbl_Msg.ForeColor = System.Drawing.Color.Red;
            lbl_Msg.Text ="Role Name can't be blank";
        }
    }
    private void BindGrid(string roleid)
    {
        roleid = hdn_RoleID.Value;       
            DataSet ds = new DataSet();
            ds = PermissionDB.GetRoleData(roleid);
            Gdv_Permission.DataSource = ds;
            Gdv_Permission.DataBind();
            if (Gdv_Permission.Rows.Count == 0)
            {
                lbl_Msg.ForeColor = System.Drawing.Color.Red;
                lbl_Msg.Text = "No Record Found!";
            }
            else
            {
                GenerateUniqueData(0);
            }
       
    }
    #endregion  
    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        lbl_Msg.Text = string.Empty;
        // Add new Permission
        string perid = hdn_RoleID.Value;
        this.addupdatePermission(perid);
    }
    protected void Gdv_Permission_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager && e.Row.RowType != DataControlRowType.Footer)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
           // e.Row.Cells[3].Visible = false;
        }
    }
    protected void Gdv_Permission_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk1 = (CheckBox)e.Row.FindControl("chk_ViewOnly");
            CheckBox chk2 = (CheckBox)e.Row.FindControl("chk_FullCtrl");
            chk1.Attributes.Add("onclick", "ValidateCheckBox('" + chk1.ClientID + "','" + chk2.ClientID + "')");
            chk2.Attributes.Add("onclick", "ValidateCheckBox('" + chk2.ClientID + "','" + chk1.ClientID + "')") ;
        }
    }
    //protected void Gdv_Permission_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    //Gdv_Permission.PageIndex = e.NewPageIndex;
    //    //this.BindGrid("0");
    //}
}
