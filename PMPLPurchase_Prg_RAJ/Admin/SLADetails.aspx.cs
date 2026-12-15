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

public partial class Admin_SLADetails : System.Web.UI.Page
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
            this.SetUserAuthentication();
            ddl_CriteriaVal.Items.Insert(0, "---- Select ----");
            BindEscalate();
            restd.Visible = false;
            resdiv.Visible = false;
            string slaName = string.Empty;
            if (Request.QueryString["slaname"] != null)
            {
                slaName = Request.QueryString["slaname"].ToString();
            }
            if (slaName != string.Empty)
            {
                if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
                {
                    lbtn_Add.Visible = false;
                    lbtn_AddSLA.Visible = false;
                }
                else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
                {
                    lbtn_Add.Visible = true;
                    lbtn_AddSLA.Visible = true;
                }
                else
                {
                    Response.Write("This page is not allowed to view.");
                    Response.End();
                }

                ltl_Head.Text = "Edit SLA - " + slaName;
                lbtn_AddSLA.Text = "Update";
                this.GetSLADetails(slaName);
            }
            else
            {
                pnl_LEsc.Visible = false;
                pnl_L1Esc.Visible = false;
                pnl_L2Esc.Visible = false;
                pnl_L3Esc.Visible = false;
                pnl_L4Esc.Visible = false;
            }
        }
    }

    #region Method Definition
    private void SetUserAuthentication()
    {
        DataSet ds = new DataSet();
        ds = UserDB.GetUserPermissionDetails(myProfile.RoleID, Constants.MnAdmin, Constants.MiSLADetail);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0][0].ToString() != string.Empty)
                ViewState["bViewOnly"] = ds.Tables[0].Rows[0][0].ToString();
            if (ds.Tables[0].Rows[0][1].ToString() != string.Empty)
                ViewState["bFullControl"] = ds.Tables[0].Rows[0][1].ToString();
            if (Convert.ToBoolean(ViewState["bViewOnly"].ToString()))
            {
                lbtn_Add.Visible = false;
                lbtn_AddSLA.Visible = false;
            }
            else if (Convert.ToBoolean(ViewState["bFullControl"].ToString()))
            {
                lbtn_Add.Visible = true;
                lbtn_AddSLA.Visible = true;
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
    private void BindEscalate()
    {
        string sqlQry = "SELECT UserID AS 'ID',(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS 'Name' FROM UserMaster WHERE RoleID='" + Constants.roleSvcEngineer + "'";
        clsDropDownList.FillDDL(ddl_LEsc, sqlQry);

        clsDropDownList.FillDDL(ddl_L1Esc, sqlQry);

        clsDropDownList.FillDDL(ddl_L2Esc, sqlQry);

        clsDropDownList.FillDDL(ddl_L3Esc, sqlQry);

        clsDropDownList.FillDDL(ddl_L4Esc, sqlQry);

        //DataSet ds = new DataSet();
        //ds = UserDB.GetUserList();
        //ddl_LEsc.DataSource = ds.Tables[0];
        //ddl_LEsc.DataTextField = "EmpName";
        //ddl_LEsc.DataValueField = "UserID";
        //ddl_LEsc.DataBind();
        ////
        //ddl_L1Esc.DataSource = ds.Tables[0];
        //ddl_L1Esc.DataTextField = "EmpName";
        //ddl_L1Esc.DataValueField = "UserID";
        //ddl_L1Esc.DataBind();
        ////
        //ddl_L2Esc.DataSource = ds.Tables[0];
        //ddl_L2Esc.DataTextField = "EmpName";
        //ddl_L2Esc.DataValueField = "UserID";
        //ddl_L2Esc.DataBind();
        ////
        //ddl_L3Esc.DataSource = ds.Tables[0];
        //ddl_L3Esc.DataTextField = "EmpName";
        //ddl_L3Esc.DataValueField = "UserID";
        //ddl_L3Esc.DataBind();
        ////
        //ddl_L4Esc.DataSource = ds.Tables[0];
        //ddl_L4Esc.DataTextField = "EmpName";
        //ddl_L4Esc.DataValueField = "UserID";
        //ddl_L4Esc.DataBind();
        //ddl_LEsc.Items.Insert(0, "---- Select ----");
        //ddl_L1Esc.Items.Insert(0, "---- Select ----");
        //ddl_L2Esc.Items.Insert(0, "---- Select ----");
        //ddl_L3Esc.Items.Insert(0, "---- Select ----");
        //ddl_L4Esc.Items.Insert(0, "---- Select ----");
    }
    private void CreateRule()
    {
        DataTable dtRule = new DataTable();
        if (ViewState["Rules"] == null)
        {
            dtRule = CreateDataTableColumns();
        }
        else
        {
            dtRule = (DataTable)ViewState["Rules"];
        }
        //
        string optr = rbtnList_Match.SelectedValue;
        string critName = ddl_CriteriaName.SelectedItem.Text;
        int critValue = Convert.ToInt32(ddl_CriteriaVal.SelectedValue);
        string criteria = ((ddl_CriteriaName.SelectedItem.Text) + " is " + (ddl_CriteriaVal.SelectedItem.Text));
        DataRow dr = dtRule.NewRow();
        if (dtRule.Rows.Count == 0)
        {
            dr[1] = critName;
            dr[2] = critValue;
            dr[3] = criteria;
            dtRule.Rows.Add(dr);
            Gv_SlaRule.DataSource = dtRule;
            Gv_SlaRule.DataBind();
            ViewState["Rules"] = dtRule;
        }
        else
        {
            dr[0] = optr;
            dr[1] = critName;
            dr[2] = critValue;
            dr[3] = criteria;
            dtRule.Rows.Add(dr);
            Gv_SlaRule.DataSource = dtRule;
            Gv_SlaRule.DataBind();
            ViewState["Rules"] = dtRule;
        }
    }
    private DataTable CreateDataTableColumns()
    {
        DataTable dtRule = new DataTable();
        DataColumn dc = new DataColumn("Crit_Op", typeof(System.String));
        dtRule.Columns.Add(dc);
        dc = new DataColumn("Crit_Name", typeof(System.String));
        dtRule.Columns.Add(dc);
        dc = new DataColumn("Crit_Value", typeof(System.Int32));
        dtRule.Columns.Add(dc);
        dc = new DataColumn("Criteria", typeof(System.String));
        dtRule.Columns.Add(dc);
        return dtRule;
    }
    private void addupdateSLA()
    {
        Page.Validate();
        if (!Page.IsValid)
        {
            return;
        }
        if (Gv_SlaRule.Rows.Count == 0)
        {
            lbl_Msg.Text = "Please add atleast one SLA Rule.";
            return;
        }
        try
        {
            SlaMaster objSla = new SlaMaster();
            if (ViewState["SLAID"] != null)
                objSla.SLAId = Convert.ToInt32(ViewState["SLAID"].ToString());
            else
                objSla.SLAId = 0;
            objSla.SLAName = txt_SlaName.Text.Trim();
            objSla.SLADesc = txt_Desc.Text.Trim();
            objSla.RespTimeD = Convert.ToInt32(ddl_RptDays.SelectedValue);
            objSla.RespTimeH = Convert.ToInt32(ddl_RptHrs.SelectedValue);
            objSla.RespTimeM = Convert.ToInt32(ddl_RptMin.SelectedValue);
            objSla.ResoTimeD = Convert.ToInt32(ddl_RstDays.SelectedValue);
            objSla.ResoTimeH = Convert.ToInt32(ddl_RsttHrs.SelectedValue);
            objSla.ResoTimeM = Convert.ToInt32(ddl_RstMins.SelectedValue);
            if (chk_Rs_Rp.Checked)
            {
                objSla.Irresp_OpHrs = true;
            }
            else
            {
                objSla.Irresp_OpHrs = false;
            }
            // grid value
            for (int r = 0; r < Gv_SlaRule.Rows.Count; r++)
            {
                string Crit_Name = Gv_SlaRule.Rows[r].Cells[2].Text;
                int critValue = Convert.ToInt32(Gv_SlaRule.Rows[r].Cells[3].Text);
                string Crit_Op = Gv_SlaRule.Rows[r].Cells[1].Text.Replace("&nbsp;", "");
                if (Crit_Name == "Category")
                    objSla.CatID = critValue;
                else if (Crit_Name == "Department")
                    objSla.DeptID = critValue;
                else if (Crit_Name == "Level")
                    objSla.LevelID = critValue;
                else if (Crit_Name == "Priority")
                    objSla.Priority = critValue;
                else if (Crit_Name == "Requester")
                    objSla.UserID = critValue;
                objSla.Operator = Crit_Op;
            }
            // Enable response level-1 escalation
            if (chk_LavelEsc.Checked)
            {
                objSla.RespL1Escal = true;
                objSla.RespL1EscalTo = Convert.ToInt32(ddl_LEsc.SelectedValue);
                objSla.RespL1EscalDays = Convert.ToInt32(ddl_LDays.SelectedValue);
                objSla.RespL1EscalHrs = Convert.ToInt32(ddl_LHrs.SelectedValue);
                objSla.RespL1EscalMins = Convert.ToInt32(ddl_LMin.SelectedValue);
            }
            else
            {
                objSla.RespL1Escal = false;
                objSla.RespL1EscalDays = 0;
                objSla.RespL1EscalHrs = 0;
                objSla.RespL1EscalMins = 0;
                objSla.RespL1EscalTo = 0;
            }
            // Enable resolution level-1 escalation
            if (chk_Lavel1Esc.Checked)
            {
                objSla.ResoL1Escal = true;
                objSla.ResoL1EscalTo = Convert.ToInt32(ddl_L1Esc.SelectedValue);
                objSla.ResoL1EscalDays = Convert.ToInt32(ddl_L1Days.SelectedValue);
                objSla.ResoL1EscalHrs = Convert.ToInt32(ddl_L1Hrs.SelectedValue);
                objSla.ResoL1EscalMins = Convert.ToInt32(ddl_L1Min.SelectedValue);
            }
            else
            {
                objSla.ResoL1Escal = false;
                objSla.ResoL1EscalTo = 0;
                objSla.ResoL1EscalDays = 0;
                objSla.ResoL1EscalHrs = 0;
                objSla.ResoL1EscalMins = 0;
            }
            // Enable resolution level-2 escalation
            if (chk_Lavel2Esc.Checked)
            {
                objSla.ResoL2Escal = true;
                objSla.ResoL2EscalTo = Convert.ToInt32(ddl_L2Esc.SelectedValue);
                objSla.ResoL2EscalDays = Convert.ToInt32(ddl_L2Days.SelectedValue);
                objSla.ResoL2EscalHrs = Convert.ToInt32(ddl_L2Hrs.SelectedValue);
                objSla.ResoL2EscalMins = Convert.ToInt32(ddl_L2Min.SelectedValue);
            }
            else
            {
                objSla.ResoL2Escal = false;
                objSla.ResoL2EscalTo = 0;
                objSla.ResoL2EscalDays = 0;
                objSla.ResoL2EscalHrs = 0;
                objSla.ResoL2EscalMins = 0;
            }
            // Enable resolution level-3 escalation
            if (chk_Lavel3Esc.Checked)
            {
                objSla.ResoL3Escal = true;
                objSla.ResoL3EscalTo = Convert.ToInt32(ddl_L3Esc.SelectedValue);
                objSla.ResoL3EscalDays = Convert.ToInt32(ddl_L3Days.SelectedValue);
                objSla.ResoL3EscalHrs = Convert.ToInt32(ddl_L3Hrs.SelectedValue);
                objSla.ResoL3EscalMins = Convert.ToInt32(ddl_L3Min.SelectedValue);
            }
            else
            {
                objSla.ResoL3Escal = false;
                objSla.ResoL3EscalTo = 0;
                objSla.ResoL3EscalDays = 0;
                objSla.ResoL3EscalHrs = 0;
                objSla.ResoL3EscalMins = 0;
            }
            // Enable resolution level-4 escalation
            if (chk_Lavel4Esc.Checked)
            {
                objSla.ResoL4Escal = true;
                objSla.ResoL4EscalTo = Convert.ToInt32(ddl_L4Esc.SelectedValue);
                objSla.ResoL4EscalDays = Convert.ToInt32(ddl_L4Days.SelectedValue);
                objSla.ResoL4EscalHrs = Convert.ToInt32(ddl_L4Hrs.SelectedValue);
                objSla.ResoL4EscalMins = Convert.ToInt32(ddl_L4Min.SelectedValue);
            }
            else
            {
                objSla.ResoL4Escal = false;
                objSla.ResoL4EscalTo =0;
                objSla.ResoL4EscalDays =0;
                objSla.ResoL4EscalHrs =0;
                objSla.ResoL4EscalMins =0;
            }
            objSla.TransBy = myProfile.UserID;
            Hashtable ht = new Hashtable();
            SlaMasterComp objslacomp = new SlaMasterComp();
            ht = SlaMasterDB.AddUpdateSla(objSla);
            int result = Convert.ToInt32(ht["Result"].ToString());
            if (result == 2)
            {
                lbl_Msg.Text = "SLA Name already exists!";
            }
            else if (result == 1)
            {
                ViewState["SLAID"] = ht["SlaID"].ToString();
                lbl_Msg.ForeColor = System.Drawing.Color.Green;
                //lbl_Msg.Text = "SLA added/updated successfully.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('SLA Added/Updated successfully');", true);
                this.clearData();
            }
            else
            {
                lbl_Msg.ForeColor = System.Drawing.Color.Red;
                lbl_Msg.Text = "SLA not added/updated!";
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
    private void GetSLADetails(string slaName)
    {
        DataSet ds = new DataSet();
        ds = SlaMasterDB.GetSLAData(slaName);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ViewState["SLAID"] = ds.Tables[0].Rows[0]["SLAID"].ToString();
            txt_SlaName.Text = ds.Tables[0].Rows[0]["SLAName"].ToString();
            txt_SlaName.Attributes.Add("ReadOnly", "True");
            txt_Desc.Text = ds.Tables[0].Rows[0]["SLADesc"].ToString();
            if (ds.Tables[0].Rows[0]["Irresp_OpHrs"].ToString() == string.Empty)
                chk_Rs_Rp.Checked = false;
            else
                chk_Rs_Rp.Checked = chk_Rs_Rp.Checked = true;
            if (ds.Tables[0].Rows[0]["RespTimeD"].ToString() == string.Empty)
                ddl_RptDays.SelectedIndex = 0;
            else
                Utility.SetDDLValue(ddl_RptDays, ds.Tables[0].Rows[0]["RespTimeD"].ToString());
            if (ds.Tables[0].Rows[0]["RespTimeH"].ToString() == string.Empty)
                ddl_RptDays.SelectedIndex = 0;
            else
                Utility.SetDDLValue(ddl_RptHrs, ds.Tables[0].Rows[0]["RespTimeH"].ToString());
            if (ds.Tables[0].Rows[0]["RespTimeM"].ToString() == string.Empty)
                ddl_RptDays.SelectedIndex = 0;
            else
                Utility.SetDDLValue(ddl_RptMin, ds.Tables[0].Rows[0]["RespTimeM"].ToString());
            if (ds.Tables[0].Rows[0]["ResoTimeD"].ToString() == string.Empty)
                ddl_RptDays.SelectedIndex = 0;
            else
                Utility.SetDDLValue(ddl_RstDays, ds.Tables[0].Rows[0]["ResoTimeD"].ToString());
            if (ds.Tables[0].Rows[0]["ResoTimeH"].ToString() == string.Empty)
                ddl_RptDays.SelectedIndex = 0;
            else
                Utility.SetDDLValue(ddl_RsttHrs, ds.Tables[0].Rows[0]["ResoTimeH"].ToString());
            if (ds.Tables[0].Rows[0]["ResoTimeM"].ToString() == string.Empty)
                ddl_RptDays.SelectedIndex = 0;
            else
                Utility.SetDDLValue(ddl_RstMins, ds.Tables[0].Rows[0]["ResoTimeM"].ToString());
            // Enable Response Level 1 Escalation
            bool bLevelEsc = Convert.ToBoolean(ds.Tables[0].Rows[0]["RespL1Escal"].ToString());
            chk_LavelEsc.Checked = bLevelEsc;
            if (bLevelEsc)
            {
                pnl_LEsc.Visible = true;
                Utility.SetDDLValue(ddl_LEsc, ds.Tables[0].Rows[0]["RespL1EscalTo"].ToString());
                Utility.SetDDLValue(ddl_LDays, ds.Tables[0].Rows[0]["RespL1EscalDays"].ToString());
                Utility.SetDDLValue(ddl_LHrs, ds.Tables[0].Rows[0]["RespL1EscalHrs"].ToString());
                Utility.SetDDLValue(ddl_LMin, ds.Tables[0].Rows[0]["RespL1EscalMins"].ToString());
            }
            else
            {
                ddl_LEsc.SelectedIndex=0;
                ddl_LDays.SelectedIndex=0;
                ddl_LHrs.SelectedIndex=0;
                ddl_LMin.SelectedIndex=0;
                pnl_LEsc.Visible = false;
            }
            // Enable Resolution Level 1 Escalation
            bLevelEsc = Convert.ToBoolean(ds.Tables[0].Rows[0]["ResoL1Escal"].ToString());
            chk_Lavel1Esc.Checked = bLevelEsc;
            if (bLevelEsc)
            {
                pnl_L1Esc.Visible = true;
                Utility.SetDDLValue(ddl_L1Esc, ds.Tables[0].Rows[0]["ResoL1EscalTo"].ToString());
                Utility.SetDDLValue(ddl_L1Days, ds.Tables[0].Rows[0]["ResoL1EscalDays"].ToString());
                Utility.SetDDLValue(ddl_L1Hrs, ds.Tables[0].Rows[0]["ResoL1EscalHrs"].ToString());
                Utility.SetDDLValue(ddl_L1Min, ds.Tables[0].Rows[0]["ResoL1EscalMins"].ToString());
            }
            else
            {
                ddl_L1Esc.SelectedIndex = 0;
                ddl_L1Days.SelectedIndex = 0;
                ddl_L1Hrs.SelectedIndex = 0;
                ddl_L1Min.SelectedIndex = 0;
                pnl_L1Esc.Visible = false;
            }
            // Enable Resolution Level 2 Escalation
            bLevelEsc = Convert.ToBoolean(ds.Tables[0].Rows[0]["ResoL2Escal"].ToString());
            chk_Lavel2Esc.Checked = bLevelEsc;
            if (bLevelEsc)
            {
                pnl_L2Esc.Visible = true;
                Utility.SetDDLValue(ddl_L2Esc, ds.Tables[0].Rows[0]["ResoL2EscalTo"].ToString());
                Utility.SetDDLValue(ddl_L2Days, ds.Tables[0].Rows[0]["ResoL2EscalDays"].ToString());
                Utility.SetDDLValue(ddl_L2Hrs, ds.Tables[0].Rows[0]["ResoL2EscalHrs"].ToString());
                Utility.SetDDLValue(ddl_L2Min, ds.Tables[0].Rows[0]["ResoL2EscalMins"].ToString());
            }
            else
            {
                ddl_L2Esc.SelectedIndex = 0;
                ddl_L2Days.SelectedIndex = 0;
                ddl_L2Hrs.SelectedIndex = 0;
                ddl_L2Min.SelectedIndex = 0;
                pnl_L2Esc.Visible = false;
            }
            // Enable Resolution Level 3 Escalation
            bLevelEsc = Convert.ToBoolean(ds.Tables[0].Rows[0]["ResoL3Escal"].ToString());
            chk_Lavel3Esc.Checked = bLevelEsc;
            if (bLevelEsc)
            {
                pnl_L3Esc.Visible = true;
                Utility.SetDDLValue(ddl_L3Esc, ds.Tables[0].Rows[0]["ResoL3EscalTo"].ToString());
                Utility.SetDDLValue(ddl_L3Days, ds.Tables[0].Rows[0]["ResoL3EscalDays"].ToString());
                Utility.SetDDLValue(ddl_L3Hrs, ds.Tables[0].Rows[0]["ResoL3EscalHrs"].ToString());
                Utility.SetDDLValue(ddl_L3Min, ds.Tables[0].Rows[0]["ResoL3EscalMins"].ToString());
            }
            else
            {
                ddl_L3Esc.SelectedIndex = 0;
                ddl_L3Days.SelectedIndex = 0;
                ddl_L3Hrs.SelectedIndex = 0;
                ddl_L3Min.SelectedIndex = 0;
                pnl_L3Esc.Visible = false;
            }
            // Enable Resolution Level 4 Escalation
            bLevelEsc = Convert.ToBoolean(ds.Tables[0].Rows[0]["ResoL4Escal"].ToString());
            chk_Lavel4Esc.Checked = bLevelEsc;
            if (bLevelEsc)
            {
                pnl_L4Esc.Visible = true;
                Utility.SetDDLValue(ddl_L4Esc, ds.Tables[0].Rows[0]["ResoL4EscalTo"].ToString());
                Utility.SetDDLValue(ddl_L4Days, ds.Tables[0].Rows[0]["ResoL4EscalDays"].ToString());
                Utility.SetDDLValue(ddl_L4Hrs, ds.Tables[0].Rows[0]["ResoL4EscalHrs"].ToString());
                Utility.SetDDLValue(ddl_L4Min, ds.Tables[0].Rows[0]["ResoL4EscalMins"].ToString());
            }
            else
            {
                ddl_L4Esc.SelectedIndex = 0;
                ddl_L4Days.SelectedIndex = 0;
                ddl_L4Hrs.SelectedIndex = 0;
                ddl_L4Min.SelectedIndex = 0;
                pnl_L4Esc.Visible = false;
            }
            // Create datatable for sla rules
            DataTable dtRule = new DataTable();
            dtRule = CreateDataTableColumns();
            bool bOperator = false;
            // Add DataRows in SLA rules DataTable
            string prId = ds.Tables[0].Rows[0]["Priority"].ToString();
            if (prId != string.Empty)
            {
                DataRow dr = dtRule.NewRow();
                dr[1] = "Priority";
                dr[2] = prId;
                dr[3] = "Priority is " + ds.Tables[0].Rows[0]["PrName"].ToString();
                dtRule.Rows.Add(dr);
                bOperator = true;
            }
            //
            string catId = ds.Tables[0].Rows[0]["CatID"].ToString();
            if (catId != string.Empty)
            {
                DataRow dr = dtRule.NewRow();
                if(bOperator)
                    dr[0] = ds.Tables[0].Rows[0]["Operator"].ToString();
                dr[1] = "CatID";
                dr[2] = catId;
                dr[3] = "Category is " + ds.Tables[0].Rows[0]["Category"].ToString();
                dtRule.Rows.Add(dr);
                bOperator = true;
            }
            //
            string levelId = ds.Tables[0].Rows[0]["LevelID"].ToString();
            if (levelId != string.Empty)
            {
                DataRow dr = dtRule.NewRow();
                if (bOperator)
                    dr[0] = ds.Tables[0].Rows[0]["Operator"].ToString();
                dr[1] = "LevelID";
                dr[2] = levelId;
                dr[3] = "Level is " + ds.Tables[0].Rows[0]["LevelName"].ToString();
                dtRule.Rows.Add(dr);
                bOperator = true;
            }
            //
            string deptId = ds.Tables[0].Rows[0]["DeptID"].ToString();
            if (deptId != string.Empty)
            {
                DataRow dr = dtRule.NewRow();
                if (bOperator)
                    dr[0] = ds.Tables[0].Rows[0]["Operator"].ToString();
                dr[1] = "DeptID";
                dr[2] = deptId;
                dr[3] = "Department is " + ds.Tables[0].Rows[0]["DeptName"].ToString();
                dtRule.Rows.Add(dr);
                bOperator = true;
            }
            //
            string userId = ds.Tables[0].Rows[0]["UserID"].ToString();
            if (userId != string.Empty)
            {
                DataRow dr = dtRule.NewRow();
                if (bOperator)
                    dr[0] = ds.Tables[0].Rows[0]["Operator"].ToString();
                dr[1] = "UserID";
                dr[2] = userId;
                dr[3] = "Requester is " + ds.Tables[0].Rows[0]["EmpName"].ToString();
                dtRule.Rows.Add(dr);
            }
            Gv_SlaRule.DataSource = dtRule;
            Gv_SlaRule.DataBind();
            ViewState["Rules"] = dtRule;
        }
    }
    private void clearData()
    {
        txt_SlaName.Text= string.Empty;
        txt_Desc.Text = string.Empty;
        Utility.SetDDLValue(ddl_RptDays, "0");
        Utility.SetDDLValue(ddl_RptHrs, "0");
        Utility.SetDDLValue(ddl_RptMin, "0");
        Utility.SetDDLValue(ddl_RstDays, "0");
        Utility.SetDDLValue(ddl_RsttHrs, "0");
        Utility.SetDDLValue(ddl_RstMins, "0");
        chk_Rs_Rp.Checked = false;
        //
        chk_LavelEsc.Checked = false;
        Utility.SetDDLValue(ddl_LEsc, "0");
        Utility.SetDDLValue(ddl_LDays, "0");
        Utility.SetDDLValue(ddl_LHrs, "0");
        Utility.SetDDLValue(ddl_LMin, "0");
        // Level1
        chk_Lavel1Esc.Checked = false;
        Utility.SetDDLValue(ddl_L1Esc, "0");
        Utility.SetDDLValue(ddl_L1Days, "0");
        Utility.SetDDLValue(ddl_L1Hrs, "0");
        Utility.SetDDLValue(ddl_L1Min, "0");
        // Level2
        chk_Lavel2Esc.Checked = false;
        Utility.SetDDLValue(ddl_L2Esc, "0");
        Utility.SetDDLValue(ddl_L2Days, "0");
        Utility.SetDDLValue(ddl_L2Hrs, "0");
        Utility.SetDDLValue(ddl_L2Min, "0");
        // Level3
        chk_Lavel3Esc.Checked = false;
        Utility.SetDDLValue(ddl_L3Esc, "0");
        Utility.SetDDLValue(ddl_L3Days, "0");
        Utility.SetDDLValue(ddl_L3Hrs, "0");
        Utility.SetDDLValue(ddl_L3Min, "0");
        // Level4
        chk_Lavel4Esc.Checked = false;
        Utility.SetDDLValue(ddl_L4Esc, "0");
        Utility.SetDDLValue(ddl_L4Days, "0");
        Utility.SetDDLValue(ddl_L4Hrs, "0");
        Utility.SetDDLValue(ddl_L4Min, "0");
        //
        //txt_SAID.Text = string.Empty;
        //Utility.SetDDLValue(ddl_Vendor, "0");

        //lbtn_Add.Enabled = true;
        //lbtn_Update.Enabled = false;
        //lbl_Msg.Text = string.Empty;
        //if (ViewState["AmcID"] != null)
        //{
        //    lbl_Msg.Text = "Update Transaction Canceled";
        //    ViewState["AmcID"] = null;
        //}
    }

    #endregion

    protected void lbtn_AddSLA_Click(object sender, EventArgs e)
    {
        // Add new SLA
        this.addupdateSLA();
      
    }
    protected void lbtn_Cancel_Click(object sender, EventArgs e)
    {
        if (ViewState["SLAID"] != null)
            Response.Redirect("~/Admin/SLAList.aspx");
        else
            Response.Redirect("~/Admin/Home.aspx");
    }
    protected void lbtn_Add_Click(object sender, EventArgs e)
    {
        lbl_Msg0.Text = string.Empty;
        if (ddl_CriteriaName.SelectedIndex <= 0 || ddl_CriteriaVal.SelectedIndex <= 0)
        {
            lbl_Msg0.Text = "Please Select Criteria";
            return;
        }
        this.CreateRule();
        ddl_CriteriaName.SelectedIndex = 0;
        ddl_CriteriaVal.SelectedIndex = 0;
    }
    protected void ddl_CriteriaName_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_CriteriaVal.Items.Clear();
        string sqlQuery = string.Empty;
        if (ddl_CriteriaName.SelectedIndex > 0)
        {
            if (ddl_CriteriaName.SelectedValue.Equals("Priority"))
            {
                sqlQuery = "SELECT PrName AS Name, PrID AS ID FROM PriorityMaster";
            }
            else if (ddl_CriteriaName.SelectedValue.Equals("LevelID"))
            {
                sqlQuery = "SELECT LevelName AS Name, LevelID AS ID FROM LevelMaster";
            }
            else if (ddl_CriteriaName.SelectedValue.Equals("CatID"))
            {
                sqlQuery = "SELECT Category AS Name, CatID AS ID FROM CategoryMaster";
            }
            else if (ddl_CriteriaName.SelectedValue.Equals("DeptID"))
            {
                sqlQuery = "SELECT DeptName AS Name, DeptID AS ID FROM DepartmentMaster";
            }
            else if (ddl_CriteriaName.SelectedValue.Equals("UserID"))
            {
                sqlQuery = "SELECT EmpName AS Name, UserID AS ID FROM UserMaster";
            }
            clsDropDownList.FillDDL(ddl_CriteriaVal, sqlQuery);
        }
        else
        {
            ddl_CriteriaVal.Items.Insert(0, "---- Select ----");
        }
    }
    protected void chk_LavelEsc1_CheckedChanged(object sender, EventArgs e)
    {
        if ((chk_LavelEsc.Checked))
        {
           pnl_LEsc.Visible = true;
        }
        else
        {
            pnl_LEsc.Visible = false;
        }
    }
    protected void chk_Lavel1Esc_CheckedChanged(object sender, EventArgs e)
    {
        if ((chk_Lavel1Esc.Checked))
        {
            pnl_L1Esc.Visible = true;
        }
        else
        {
            pnl_L1Esc.Visible = false;
        }
    }
    protected void chk_Lavel2Esc_CheckedChanged(object sender, EventArgs e)
    {
        if ((chk_Lavel2Esc.Checked))
        {
            pnl_L2Esc.Visible = true;
        }
        else
        {
            pnl_L2Esc.Visible = false;
        }
    }
    protected void chk_Lavel3Esc_CheckedChanged(object sender, EventArgs e)
    {
        if ((chk_Lavel3Esc.Checked))
        {
            pnl_L3Esc.Visible = true;
        }
        else
        {
            pnl_L3Esc.Visible = false;
        }
    }
    protected void chk_Lavel4Esc_CheckedChanged(object sender, EventArgs e)
    {
        if ((chk_Lavel4Esc.Checked))
        {
            pnl_L4Esc.Visible = true;
        }
        else
        {
            pnl_L4Esc.Visible = false;
        }
    }
    protected void chk_LavelEsc_CheckedChanged(object sender, EventArgs e)
    {
        if ((chk_LavelEsc.Checked))
        {
           pnl_LEsc.Visible = true;
        }
        else
        {
            pnl_LEsc.Visible = false;
        }
    }
    protected void Gv_SlaRule_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["Rules"] != null)
        {
            DataTable dtRule = new DataTable();
            dtRule = (DataTable)ViewState["Rules"];
            dtRule.Rows.RemoveAt(e.RowIndex);
            Gv_SlaRule.DataSource = dtRule;
            Gv_SlaRule.DataBind();
            ViewState["Rules"] = dtRule;
        }
    }
    protected void rbtnList_Match_SelectedIndexChanged(object sender, EventArgs e)
    {
        //
        if (ViewState["Rules"] != null)
        {
            DataTable dtRule = new DataTable();
            dtRule = (DataTable)ViewState["Rules"];
            if (dtRule.Rows.Count > 1)
            {
                for (int r = 1; r < dtRule.Rows.Count; r++)
                {
                    dtRule.Rows[r][0] = rbtnList_Match.SelectedValue;
                }
                Gv_SlaRule.DataSource = dtRule;
                Gv_SlaRule.DataBind();
                ViewState["Rules"] = dtRule;
            }
        }
    }


   
}
