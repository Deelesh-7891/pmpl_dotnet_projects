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
          
        

        //string str1 = "select LocationName,ItemTypeName,count(*) as TotalQty from AssetMaster ";
        //str1 += "left outer join Location on AssetMaster.LoctionId = Location.LocationId ";
        //str1 += "left outer join RegionMaster on Location.RegionId = RegionMaster.RegionId ";
        //str1 += "left outer join ItemType on AssetMaster.TypeId = ItemType.TypeId ";
        //str1 += "group by LocationName,ItemTypeName order by LocationName,ItemTypeName";

        //DataSet ds = db.GetData(str1);
        //lblQty.Text = ds.Tables[0].Rows.Count.ToString();
        //Grd.DataSource = ds;
        //Grd.DataBind();
    }
}