using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections;

/// <summary>
/// Summary description for Extension
/// </summary>
public static class Extension
{
    public static ArrayList GetSelectedItems(this GridView gdView, string chkBoxId)
    {
        ArrayList selectedValues = new ArrayList();
        for (int r = 0; r < gdView.Rows.Count; r++)
        {
            //HtmlInputCheckBox chkBox = (HtmlInputCheckBox)gdView.Rows[r].FindControl(chkBoxId);
            CheckBox chkBox = (CheckBox)gdView.Rows[r].FindControl(chkBoxId);
            if (chkBox != null && chkBox.Checked)
                selectedValues.Add(gdView.Rows[r].Cells[1].Text);
        }
        return selectedValues;
    }
    public static ArrayList GetSelectedItems(this Repeater rpt, string chkBoxId)
    {
        ArrayList selectedValues = new ArrayList();
        for (int i = 0; i < rpt.Items.Count; i++)
        {
            HtmlInputCheckBox chkBox = (HtmlInputCheckBox)rpt.Items[i].FindControl(chkBoxId);
            //var chkBox = rpt.Items[i].FindControl(chkBoxId) as HtmlInputCheckBox;
            if (chkBox != null && chkBox.Checked)
                selectedValues.Add(chkBox.Value);
        }
        return selectedValues;
    }
}
