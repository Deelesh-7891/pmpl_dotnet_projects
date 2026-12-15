using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for wsHelpDesk
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class wsHelpDesk : System.Web.Services.WebService {

    public wsHelpDesk () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public String[] GetRequester(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        //string sqlQry = "SELECT UserID, (EmpName + ' | ' + EmpCode) AS EmpName FROM UserMaster WHERE Status=1 AND EmpName LIKE @prefixText";
        string sqlQry = "SELECT UserID, ((empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' | ' + EmpCode) AS EmpName FROM UserMaster WHERE Status=1 AND EmpName LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 30).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrRequester = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrRequester.SetValue(dr["EmpName"].ToString(), i);
            i++;
        }
        return arrRequester;
    }
    [WebMethod]
    public String[] GetUserList(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        //string sqlQry = "SELECT UserID, (EmpName + '  ' + ISNULL(Person1MN,'') + '  ' + ISNULL(Person1LN,'') + ' | ' + EmpCode) AS EmpName1 FROM UserMaster WHERE Status=1 AND EmpName1 LIKE @prefixText";
        //string sqlQry = "SELECT UserID, (EmpName + ' | ' + EmpCode) AS EmpName FROM UserMaster WHERE Status=1 AND EmpName LIKE @prefixText";
        string sqlQry = "SELECT UserID, ((empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' | ' + EmpCode) AS EmpName FROM UserMaster WHERE Status=1 AND EmpName LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 150).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrRequester = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrRequester.SetValue(dr["EmpName"].ToString(), i);
            i++;
        }
        return arrRequester;
    }

    [WebMethod]
    public String[] GetSystemList(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        //string sqlQry = "SELECT UserID, (EmpName + '  ' + ISNULL(Person1MN,'') + '  ' + ISNULL(Person1LN,'') + ' | ' + EmpCode) AS EmpName1 FROM UserMaster WHERE Status=1 AND EmpName1 LIKE @prefixText";
        string sqlQry = "SELECT SystemID FROM SysCreateHeader WHERE SystemStatus=1 AND SystemID LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 150).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrRequester = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrRequester.SetValue(dr["SystemID"].ToString(), i);
            i++;
        }
        return arrRequester;
    }
    [WebMethod]
    public String[] GetSerialNum(String prefixText, int count)
    {
        string constring = ConfigurationManager.ConnectionStrings["sqlConnString"].ConnectionString;
        string sqlQuery = "SELECT SerialNum FROM SysCreateLine1 WHERE SerialNum is not null and SerialNum like @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQuery, constring);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 50).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrrequest = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrrequest.SetValue(dr["SerialNum"].ToString(), i);
            i++;
        }
        return arrrequest;
    }

    [WebMethod]
    public String[] GetVendorName(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        string sqlQry = "SELECT VendCode, (VendName + ' | ' + VendCode) AS VendName FROM VendorMaster WHERE Status=1  AND VendName LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 50).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrVendor = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrVendor.SetValue(dr["VendName"].ToString(), i);
            i++;
        }
        return arrVendor;
    }

    [WebMethod]
    public String[] GetSuppName(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        string sqlQry = "SELECT SuppCode, (SuppName + ' | ' + SuppCode) AS SuppName FROM SupplierMaster WHERE Status=1  AND SuppName LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 50).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrSupp = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrSupp.SetValue(dr["SuppName"].ToString(), i);
            i++;
        }
        return arrSupp;
    }
    [WebMethod]
    public string[] GetItemName(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        string sqlQry = "SELECT (ItemName + ' | ' + ItemCode) AS IName FROM ItemMaster WHERE Status=1  AND ItemName LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 50).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrItem = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrItem.SetValue(dr["IName"].ToString(), i);
            i++;
        }
        return arrItem;
    }
    [WebMethod]
    public string[] GetItemDetails(String prefixText, int count)
    {
        // Return all records whose Title starts with the prefix input string
        string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        string sqlQry = "SELECT (ItemName + ' | ' + ItemCode) AS IName FROM ItemMaster WHERE Status=1  AND ItemCode LIKE @prefixText";
        SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
        da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 50).Value = prefixText + "%";
        DataTable dt = new DataTable();
        da.Fill(dt);
        string[] arrItem = new string[dt.Rows.Count];
        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            arrItem.SetValue(dr["IName"].ToString(), i);
            i++;
        }
        return arrItem;
    }
    [WebMethod]
    public string[] GetSystemListDetails1(String prefixText, int count, string contextKey) 
        {
            //int storeid = 0;
            string storeid = string.Empty;
            string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
            string sqlQry;
            storeid = contextKey.ToString(); //Convert.ToInt32(contextKey);
            //if (contextKey == "Location")
            //    sqlQry = "SELECT SystemID FROM SysCreateHeader WHERE SystemStatus=1 AND LocID LIKE @prefixText";
            //else
            if (storeid != string.Empty)
            {
                sqlQry = "SELECT SystemID FROM SysCreateHeader WHERE SystemStatus=1 AND SystemID LIKE @prefixText " + contextKey;
            }
            else
            {
                sqlQry = "SELECT SystemID FROM SysCreateHeader WHERE SystemStatus=1 AND SystemID LIKE @prefixText";
            }

            SqlDataAdapter da = new SqlDataAdapter(sqlQry, conString);
            da.SelectCommand.Parameters.Add("@prefixText", SqlDbType.VarChar, 50).Value = prefixText + "%";
            da.SelectCommand.Parameters.Add("@storeid", SqlDbType.VarChar,100).Value = storeid;
            DataTable dt = new DataTable();
            da.Fill(dt);

            string[] items = new string[dt.Rows.Count];
            int i = 0;
            foreach (DataRow dr in dt.Rows)
            {
                items.SetValue(dr[0].ToString(), i);
                i++;
            }

            return items; 
}
    [WebMethod]
 public string[] GetSystemDetails(String prefixText, int count, string contextKey) 
{ 
     count = 10; 
      string sql;
      if (contextKey == "Store") 
        sql = "Select Country_Name from Country Where Country_Name like @prefixText"; 
      else 
    sql = "Select States_Name from States Where States_Name like @prefixText"; 
    string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
    SqlDataAdapter da = new SqlDataAdapter(sql,conString); 
      da.SelectCommand.Parameters.Add("@prefixText",SqlDbType.VarChar, 50).Value = prefixText + "%"; 
      DataTable dt = new DataTable(); 
      da.Fill(dt);

      string[] items = new string[dt.Rows.Count];
      int i = 0;
      foreach (DataRow dr in dt.Rows)
      {
          items.SetValue(dr[0].ToString(), i);
          i++;
      }

      return items; 
}
}

