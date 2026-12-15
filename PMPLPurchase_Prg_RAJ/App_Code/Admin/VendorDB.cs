using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for VendorDB
/// </summary>
public class VendorDB
{
	public VendorDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all vendor data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetVendorData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT name, contact_name,address,phone,email,city,status "
                            + " FROM [stock_vender] where Status = 1 ORDER BY name";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetVendorData(string ccode, string cname)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT name, contact_name,address,phone,email,city,status "
                            + " FROM [stock_vender] where 1=1";

        if (ccode != string.Empty)
        {
            queryString += " and name=@cname";
        }

        if (cname != string.Empty)
        {
            queryString += " and Name=@cname";
        }

        queryString += " ORDER BY name";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (ccode != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@cname";
            dbParam.Value = ccode;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (cname != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@cname";
            dbParam.Value = cname;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }


        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    /// <summary>
    /// To retireve Vendor data by vendid
    /// </summary>
    /// <param name="vendid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetVendorData(int vendid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (vendid > 0)
            queryString = "SELECT DISTINCT VendID,VendCode,VendName,Address,TINNo,PANNo,STNo,"
                            + "ContPerson1,Mobile1,LandLineNo1,EmailID1,ContPerson2,Mobile2,LandLineNo2,EmailID2,OthAdd,Person1MN,Person1LN,Person2MN,Person2LN,Status"
                            + " FROM [VendorMaster] WHERE ([VendID] = @vendid) ORDER BY VendCode";
        else
            queryString = "SELECT DISTINCT VendID,VendCode,VendName,Address,TINNo,PANNo,STNo,"
                            + "ContPerson1,Mobile1,LandLineNo1,EmailID1,ContPerson2,Mobile2,LandLineNo2,EmailID2,OthAdd,Person1MN,Person1LN,Person2MN,Person2LN,Status"
                            + " FROM [VendorMaster] ORDER BY VendCode";


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (vendid > 0)
        {
            dbParam.ParameterName = "@vendid";
            dbParam.Value = vendid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetVendorData(string vendcode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT ((ContPerson1 + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)))  as ContPerson1,Mobile1,LandLineNo1,EmailID1 FROM vendorMaster WHERE VendCode=@vendcode";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@vendcode";
        dbParam.Value = vendcode;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// add/update Vendor master 
    /// </summary>
    /// <param name="vend"></param>
    /// <returns></returns>
    public static int AddUpdateVendor(Vendor vend)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_VENDOR", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;


        //-----
       // prm = com.Parameters.Add("@VendID", SqlDbType.Int);
       // prm.Value = vend.VendID;

        //-----
        prm = com.Parameters.Add("@name", SqlDbType.VarChar, 200);
        prm.Value = vend.VendorName;

        //-----
        prm = com.Parameters.Add("@contact_name", SqlDbType.VarChar, 200);
        prm.Value = vend.Email;

        //-----
        prm = com.Parameters.Add("@address", SqlDbType.VarChar, 200);
        if (vend.Address == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = vend.Address;

        //-----
        prm = com.Parameters.Add("@phone", SqlDbType.VarChar, 200);
        prm.Value = vend.PhoneNo;

        //-----
        prm = com.Parameters.Add("@email", SqlDbType.VarChar, 200);
        prm.Value = vend.Email;

        //-----
        prm = com.Parameters.Add("@city", SqlDbType.VarChar, 50);
        prm.Value = vend.City;

        //-----
         prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
         prm.Value = vend.TransBy;

        prm = com.Parameters.Add("@status", SqlDbType.Bit);
        prm.Value = vend.Status;

        prm = com.Parameters.Add("@TransMode", SqlDbType.Char, 2);
        prm.Value = vend.TransMode;

        //-----
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;

        int result = 0;
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
    /// <summary>
    /// To update Vendor status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetVendorStatus(Hashtable htUser)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [VendorMaster] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([VendID] = @vendID)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@vendID";
        dbParam.Value = htUser["vendID"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htUser["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transby";
        dbParam.Value = htUser["transby"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        int rowsAffected = 0;
        dbConnection.Open();
        try
        {
            rowsAffected = dbCommand.ExecuteNonQuery();
        }
        finally
        {
            dbConnection.Close();
        }
        return rowsAffected;
    }
    public static int DeleteVendor(int vid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_VENDOR", con);
        com.CommandType = CommandType.StoredProcedure;
        // Vendor ID
        com.Parameters.Add("@VendID", SqlDbType.Int);
        com.Parameters["@VendID"].Value = vid;

        // Success
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
    public static Hashtable RemoveVendor(Vendor[] objVendor)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        //int result = 0;
        int count_delete = 0;
        int count_Inuse = 0;
        SqlConnection con = new SqlConnection(Constants.conString);

        try
        {

            con.Open();
            SqlTransaction InvTransaction = con.BeginTransaction();
            SqlCommand com;
            SqlParameter prm;

            for (int i = 0; i < objVendor.Length; i++)
            {
                com = new SqlCommand("DELETE_VENDOR", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@name", SqlDbType.Int);
                prm.Value = objVendor[i].VendorName;

                //------------------
                prm = com.Parameters.Add("@Success", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();

                if (strSuccess == "1")
                {
                    itemSuccess = true;
                    count_delete++;
                }
                else if (strSuccess == "2")
                {
                    itemSuccess = true;
                    count_Inuse++;
                }
                else if (strSuccess == "0")
                {
                    itemSuccess = false;
                    break;
                }
            }

            if (itemSuccess)
            {
                //result = 1;
                InvTransaction.Commit();
            }
            else
            {
                count_Inuse = 0;
                count_delete = 0;
                InvTransaction.Rollback();
            }
        }
        finally
        {
            con.Close();
        }
        Hashtable ht = new Hashtable();
        ht.Add("count_delete", count_delete);
        ht.Add("count_Inuse", count_Inuse);
        return ht; ;

    }
}
