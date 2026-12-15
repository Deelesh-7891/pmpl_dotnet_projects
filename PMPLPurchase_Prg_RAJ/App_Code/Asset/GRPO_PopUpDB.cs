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

/// <summary>
/// Summary description for GRPO_PopUpDB
/// </summary>
public class GRPO_PopUpDB
{
	public GRPO_PopUpDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static System.Data.DataSet GetPopUpVendor()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT VendID,VendCode,VendName,Address,"
                            + "ContPerson1,Mobile1,EmailID1 FROM [VendorMaster] WHERE Status=1 ORDER BY VendCode";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetPOList(string vcode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string qrypono = string.Empty;
        if (vcode != string.Empty)
        {
            qrypono = "SELECT PoNo AS 'ID',PoNo AS 'Name' FROM POHeader WHERE VendorCode=@vcode AND POStatus='Open'";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = qrypono;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (vcode != string.Empty)
        {
            dbParam.ParameterName = "@vcode";
            dbParam.Value = vcode;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}
