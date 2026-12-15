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
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Summary description for Utility
/// </summary>
public class Utility
{
	public Utility()
	{
		//
	}

    /// <summary>
    /// To Set DropDownList item by value
    /// </summary>
    /// <param name="ddl"></param>
    /// <param name="strVal"></param>
    public static void SetDDLValue(DropDownList ddl, string strVal)
    {
        ddl.SelectedIndex = -1;
        for (int i = 0; i < ddl.Items.Count; i++)
        {
            if (ddl.Items[i].Value == strVal.Trim())
            {
                ddl.Items[i].Selected = true;
                break;
            }
            else
            {
                ddl.Items[i].Selected = false;
            }
        }

    }
    /// <summary>
    /// To Set DropDownList item by text
    /// </summary>
    /// <param name="ddl"></param>
    /// <param name="strText"></param>
    public static void SetDDLText(DropDownList ddl, string strText)
    {
        ddl.SelectedIndex = -1;
        for (int i = 0; i < ddl.Items.Count; i++)
        {
            if (ddl.Items[i].Text.Trim() == strText.Trim())
            {
                ddl.Items[i].Selected = true;
                break;
            }
            else
            {
                ddl.Items[i].Selected = false;
            }
        }
    }
    /// <summary>
    /// To Set ListBox item by value
    /// </summary>
    /// <param name="ListBx"></param>
    /// <param name="strVal"></param>
    public static void SetListBoxValue(ListBox ListBx, string strVal)
    {
        for (int i = 0; i < ListBx.Items.Count; i++)
        {
            if (ListBx.Items[i].Value == strVal.Trim())
            {
                ListBx.Items[i].Selected = true;
                break;
            }
        }
    }
      /// <summary>
    /// To Set ListBox multiple items by value
    /// </summary>
    /// <param name="ListBx"></param>
    /// <param name="strVal"></param>
    public static void SetListBoxValueAll(ListBox ListBx, string strVal)
    {
        if (strVal != string.Empty)
        {
            string[] arrVal = strVal.Split(',');
            for (int i = 0; i < arrVal.Length; i++)
            {
                if (arrVal[i] != string.Empty)
                {
                    for (int j = 0; j < ListBx.Items.Count; j++)
                    {
                        if (ListBx.Items[j].Value == arrVal[i].Trim())
                        {
                            ListBx.Items[j].Selected = true;
                            break;
                        }
                    }
                }
            }
        }
    }
    /// <summary>
    /// To Set RadioButonList item by value
    /// </summary>
    /// <param name="RadioBtnList"></param>
    /// <param name="strVal"></param>
    public static void SetRadioBtnListValue(RadioButtonList RadioBtnList, string strVal)
    {
        RadioBtnList.SelectedIndex = -1;
        for (int i = 0; i < RadioBtnList.Items.Count; i++)
        {
            if (RadioBtnList.Items[i].Value == strVal.Trim())
            {
                RadioBtnList.Items[i].Selected = true;
                break;
            }
            else
            {
                RadioBtnList.Items[i].Selected = false;
            }
        }
    }

    #region Date Selection Method
    public static DateTime GetStartOfQuarter(int Year, int Qtr)
    {
        if (Qtr == 1)    // 1st Quarter = April 1 to June 30
            return new DateTime(Year, 4, 1, 0, 0, 0, 0);
        else if (Qtr == 2) // 2nd Quarter = July 1 to September 30
            return new DateTime(Year, 7, 1, 0, 0, 0, 0);
        else if (Qtr == 3) // 3rd Quarter = October 1 to December 31
            return new DateTime(Year, 10, 1, 0, 0, 0, 0);
        else // 4th Quarter = January 1 to March 31
            return new DateTime(Year+1, 1, 1, 0, 0, 0, 0);
    }

    public static DateTime GetEndOfQuarter(int Year, int Qtr)
    {
        //http://www.codeproject.com/KB/cs/csdatetimelibrary.aspx
        if (Qtr == 1)    // 1st Quarter = April 1 to June 
            return new DateTime(Year, 6,
                   DateTime.DaysInMonth(Year, 6), 23, 59, 59, 999);

        else if (Qtr == 2) // 2nd Quarter = July 1 to September 30
             return new DateTime(Year, 9,
                   DateTime.DaysInMonth(Year, 9), 23, 59, 59, 999);
        else if (Qtr == 3) // 3rd Quarter = October 1 to December 31
            return new DateTime(Year, 12,
                   DateTime.DaysInMonth(Year, 12), 23, 59, 59, 999);
        else // 4th Quarter = January 1 to March 31
            return new DateTime(Year+1, 3,
                   DateTime.DaysInMonth(Year+1, 3), 23, 59, 59, 999);
    }

    public static DateTime GetStartOfYear(int Year)
    {
        return new DateTime(Year, 4, 1, 0, 0, 0, 0);
    }

    public static DateTime GetEndOfYear(int Year)
    {
        return new DateTime(Year+1, 3,
          DateTime.DaysInMonth(Year+1, 3), 23, 59, 59, 999);
    }

    #endregion

}
public class clsDropDownList
{
    /// <summary>
    /// To fill dropdwon list by using sql query as a parameter
    /// </summary>
    /// <param name="ddl"></param>
    /// <param name="sqlQuery"></param>
    public static void FillDDL(DropDownList ddl, string sqlQuery)
    {
        List<IdName> results = GenericMethods.GetListFromDB<IdName>(sqlQuery);
        results.Insert(0, new IdName("0", "---- Select ----"));
        //
        ddl.DataSource = results;
        ddl.DataTextField = "Name";
        ddl.DataValueField = "Id";
        ddl.DataBind();
        Utility.SetDDLValue(ddl, "0");
    }
    /// <summary>
    /// To fill dropdwon list having active items by using tablename, id and name as parameter
    /// </summary>
    /// <param name="ddl"></param>
    /// <param name="tableName"></param>
    /// <param name="valueField"></param>
    /// <param name="textField"></param>
    public static void FillDDL(DropDownList ddl, string tableName, string valueField, string textField)
    {
        string strQuery = @"SELECT Distinct [" + valueField + "] AS 'Id',[" + textField + "] AS 'Name' FROM [" + tableName + "] WHERE [Status]=1 ORDER BY " + textField;
        List<IdName> results = GenericMethods.GetListFromDB<IdName>(strQuery);
        results.Insert(0, new IdName("0", "---- Select ----"));
        //
        ddl.DataSource = results;
        ddl.DataTextField = "Name";
        ddl.DataValueField = "Id";
        ddl.DataBind();
        Utility.SetDDLValue(ddl, "0");
    }

    public static void FillDDLwithcat(DropDownList ddl, string tableName, string valueField, string textField, string cat_id)
    {
        string strQuery = @"SELECT Distinct [" + valueField + "] AS 'Id',[" + textField + "] AS 'Name' FROM [" + tableName + "] WHERE [Status]=1 and [cat_id] = " + cat_id + "  ORDER BY " + textField;
        List<IdName> results = GenericMethods.GetListFromDB<IdName>(strQuery);
        results.Insert(0, new IdName("0", "---- Select ----"));
        //
        ddl.DataSource = results;
        ddl.DataTextField = "Name";
        ddl.DataValueField = "Id";
        ddl.DataBind();
        Utility.SetDDLValue(ddl, "0");
    }


    /// <summary>
    /// To fill dropdwon list having all items by using tablename, id and name as parameter
    /// </summary>
    /// <param name="ddl"></param>
    /// <param name="tableName"></param>
    /// <param name="valueField"></param>
    /// <param name="textField"></param>
    public static void FillDDLAll(DropDownList ddl, string tableName, string valueField, string textField)
    {
        string strQuery = @"SELECT Distinct [" + valueField + "] AS 'Id',[" + textField + "] AS 'Name' FROM [" + tableName + "] ORDER BY " + textField;
        List<IdName> results = GenericMethods.GetListFromDB<IdName>(strQuery);
        results.Insert(0, new IdName("0", "---- Select ----"));
        //
        ddl.DataSource = results;
        ddl.DataTextField = "Name";
        ddl.DataValueField = "Id";
        ddl.DataBind();
        Utility.SetDDLValue(ddl, "0");
    }
    public static void FillDDLList(DropDownList ddl, string sqlQuery)
    {
        List<IdName> results = GenericMethods.GetListFromDB<IdName>(sqlQuery);
        //
        ddl.DataSource = results;
        ddl.DataTextField = "Name";
        ddl.DataValueField = "Id";
        ddl.DataBind();
        Utility.SetDDLValue(ddl, "0");
    }

    public static void fill_ListBox(ListBox listBox, string tableName, string valueField, string textField, string constr)
    {
        int i;
        SqlConnection con;
        DataTable MyTable = new DataTable();
        SqlDataAdapter da;

        string strquery = "select Distinct " + valueField + "," + textField + " from " + tableName + " order by " + textField + " ";
        con = new SqlConnection(constr);
        if (con.State == System.Data.ConnectionState.Open)
        {
            con.Close();
        }
        con.Open();
        da = new SqlDataAdapter(strquery, con);
        da.Fill(MyTable);
        con.Close();
        i = MyTable.Rows.Count;
        if (i > 0)
        {
            listBox.DataSource = MyTable;
            listBox.DataTextField = textField;
            listBox.DataValueField = valueField;
            listBox.DataBind();
            listBox.SelectedIndex = -1;
        }
        else
        {
            listBox.Items.Clear();
        }
        da.Dispose();
    }
    public static void fill_ListBox_Query(ListBox listBox, string strQuery, string valueField, string textField, string constr)
    {
        int i;
        SqlConnection con;
        DataTable MyTable = new DataTable();
        SqlDataAdapter da;

        con = new SqlConnection(constr);
        if (con.State == System.Data.ConnectionState.Open)
        {
            con.Close();
        }
        con.Open();
        da = new SqlDataAdapter(strQuery, con);
        da.Fill(MyTable);
        i = MyTable.Rows.Count;
        if (i > 0)
        {
            listBox.DataSource = MyTable;
            listBox.DataTextField = textField;
            listBox.DataValueField = valueField;
            listBox.DataBind();
            listBox.SelectedIndex = -1;
        }
        else
        {
            listBox.Items.Clear();
        }
        da.Dispose();
    }
    public static int fill_ChkBox_Query(CheckBoxList ChkBox, string strQuery, string valueField, string textField, string constr)
    {
        int i;
        SqlConnection con;
        DataTable MyTable = new DataTable();
        SqlDataAdapter da;

        con = new SqlConnection(constr);
        if (con.State == System.Data.ConnectionState.Open)
        {
            con.Close();
        }
        con.Open();
        da = new SqlDataAdapter(strQuery, con);
        da.Fill(MyTable);
        i = MyTable.Rows.Count;
        if (i > 0)
        {
            ChkBox.DataSource = MyTable;
            ChkBox.DataTextField = textField;
            ChkBox.DataValueField = valueField;
            ChkBox.DataBind();
            ChkBox.SelectedIndex = -1;
        }
        else
        {
            ChkBox.Items.Clear();
        }
        da.Dispose();
        return i;
    }
}
