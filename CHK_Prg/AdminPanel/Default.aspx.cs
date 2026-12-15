using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class AdminPanel_Default : System.Web.UI.Page
{
    DB db = new DB();

    protected void Page_Load(object sender, EventArgs e)
    {
        FillDetails();
        FillGrid();
    }

    public void FillDetails()
    {
        
    }

    public void FillGrid()
    {
       

    }
}