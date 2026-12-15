using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class AdminPanel_Users : System.Web.UI.Page
{
    DB db = new DB();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillGrid();
        }
    }

    public void FillGrid()
    {
        string str = "select Location.LocationName, UserLogins.* from UserLogins inner join Location on UserLogins.LocationId = Location.LocationId where ";
        if (txUserName.Text != "")
        {
            str += "UserName like '%" + txUserName.Text.Trim().Replace("'", "") + "%' and ";
        }

        str += "RLoginId !='' order by UserName";
        grduser.DataSource = db.GetDataTest(str);
        grduser.DataBind();
    }

    protected void grduser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "Ac")
        //{
        //    db.ExecuteData("update Product_Master set IsActive = (case when IsActive=1 then 0 else 1 end) where ProductId=" + e.CommandArgument + "");
        //    FillGrid();
        //}
        if (e.CommandName == "Ed")
        {
            Response.Redirect("edit_user.aspx?id=" + e.CommandArgument.ToString() + "");
        }
        //if (e.CommandName == "De")
        //{
        //    db.ExecuteData("delete from Product_Master where ProductId=" + e.CommandArgument.ToString() + "");
        //    FillGrid();
        //}
    }


    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        FillGrid();
    }
}