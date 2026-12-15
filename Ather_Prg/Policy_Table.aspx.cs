using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Policy_Table : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!(Page.IsPostBack))
        {
            fillpolicyComponent();
            FillCalculation();
            FillCondition();
            FillGrid();
        }
    }
    public void fillpolicyComponent()
    {
        Drp_PComponent.DataSource = db.GetData("select * from PolicyComponent");
        Drp_PComponent.DataValueField = "CompId";
        Drp_PComponent.DataTextField = "ComponentName";
        Drp_PComponent.DataBind();
        Drp_PComponent.Items.Insert(0, "Select");
    }
    public void FillCondition()
    {
        Drp_ConditionType.DataSource = db.GetData("select * from ConditionMaster");
        Drp_ConditionType.DataValueField = "CondId";
        Drp_ConditionType.DataTextField = "CondName";
        Drp_ConditionType.DataBind();
        Drp_ConditionType.Items.Insert(0, "Select");
    }
    public void FillCalculation()
    {
        Drp_Calculation.DataSource = db.GetData("select * from CalculationMaster");
        Drp_Calculation.DataValueField = "CalId";
        Drp_Calculation.DataTextField = "CalculationType";
        Drp_Calculation.DataBind();
        Drp_Calculation.Items.Insert(0, "Select");
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        string strdlt = "Insert into PolicyMaster(DescriptionMonth,Component,Calculation,ConditionType,Amount) Values";

        strdlt += "('" + txt_Desc.Text.Trim() + "'," + Drp_PComponent.SelectedValue + "," + Drp_Calculation.SelectedValue + ", " + Drp_ConditionType.SelectedValue + " ,'" + txt_Amount.Text.Trim() + "')";
        db.ExecuteData(strdlt);
    }
    public void FillGrid()
    {
        string str = "select * from PolicyMaster where ";
        str += "PolicyId != '' order by PolicyId";
        Gv_Policy.DataSource = db.GetDataTest(str);
        Gv_Policy.DataBind();
    }
}