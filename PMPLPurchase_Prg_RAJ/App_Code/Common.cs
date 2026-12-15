using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
//using System.Xml;
using System.IO;

/// <summary>
/// Summary description for Common
/// </summary>
public class Common
{
    public Common()
	{
		//
	}
    private static string ConvertDataTableToXML(DataTable dtBuildSQL)
    {
        DataSet dsBuildSQL = new DataSet();
        System.IO.StringWriter swSQL;
        StringBuilder sbSQL = new StringBuilder();
        swSQL = new StringWriter(sbSQL);
        dsBuildSQL.Merge(dtBuildSQL, true, MissingSchemaAction.AddWithKey);
        dsBuildSQL.Tables[0].TableName = "KBAttachment";
        foreach (DataColumn col in dsBuildSQL.Tables[0].Columns)
        {
            col.ColumnMapping = MappingType.Attribute;
        }
        dsBuildSQL.WriteXml(swSQL, XmlWriteMode.IgnoreSchema);
        string xmlString = sbSQL.ToString();
        return xmlString;
    }
    private static DataSet ConvertXMLTODataTable(string xmlString)
    {
        System.IO.StringReader sr = new System.IO.StringReader(xmlString);
        DataSet ds = new DataSet();
        ds.ReadXml(sr);
        return ds;
    }
    public static int ChangeStatus(int fldId, int status, string tblName, int trnby)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("Change_Status", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@ID", SqlDbType.Int);
        com.Parameters["@ID"].Value = fldId;
        // Table
        com.Parameters.Add("@TableName", SqlDbType.VarChar, 50);
        com.Parameters["@TableName"].Value = tblName;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = trnby;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
    public static int ChangeStatus(int fldId, int fldsub, int status, string tblName, int trnby)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("Update_Status", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@ID", SqlDbType.Int);
        com.Parameters["@ID"].Value = fldId;
        // ID1
        com.Parameters.Add("@SubID", SqlDbType.Int);
        com.Parameters["@SubID"].Value = fldsub;
        // Table
        com.Parameters.Add("@TableName", SqlDbType.VarChar, 50);
        com.Parameters["@TableName"].Value = tblName;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = status;
        // TrancBy
        com.Parameters.Add("@TrancBy", SqlDbType.Int);
        com.Parameters["@TrancBy"].Value = trnby;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
    public static int ChangeStatus(int fldId, int fldsub, int fldsub1, int status, string tblName, int trnby)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("Update_Status1", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@ID", SqlDbType.Int);
        com.Parameters["@ID"].Value = fldId;
        // ID1
        com.Parameters.Add("@SubID", SqlDbType.Int);
        com.Parameters["@SubID"].Value = fldsub;
        // ID2
        com.Parameters.Add("@SubID1", SqlDbType.Int);
        com.Parameters["@SubID1"].Value = fldsub1;
        // Table
        com.Parameters.Add("@TableName", SqlDbType.VarChar, 50);
        com.Parameters["@TableName"].Value = tblName;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = status;
        // TrancBy
        com.Parameters.Add("@TrancBy", SqlDbType.Int);
        com.Parameters["@TrancBy"].Value = trnby;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
    public static int ChangeStatus_Var(string fldId, int status, string tblName, int trnby)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("Change_Status_Var", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@ID", SqlDbType.VarChar, 50);
        com.Parameters["@ID"].Value = fldId;
        // Table
        com.Parameters.Add("@TableName", SqlDbType.VarChar, 50);
        com.Parameters["@TableName"].Value = tblName;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = trnby;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
    public static System.Data.DataSet GETSMTPSERVER()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT * FROM MailServer ";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GETAttachment(string srid)//kanak
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT AttachName FROM SRAttachment where SRID= @srid";
        //where SRID= ViewState["srid"]";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@srid";
        dbParam.Value = srid;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}
