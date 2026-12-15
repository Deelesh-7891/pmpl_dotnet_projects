using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for CustomerDB
/// </summary>
public class CustomerDB
{
	public CustomerDB()
	{
		//
	}
    /// <summary>
    /// To retrieve all Customer data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetCustomerData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT SuppID,SuppCode,SuppName,Address,TINNo,PANNo,STNo,ContPerson1,Mobile1,LandLineNo1,EmailID1,"
            + "(ContPerson1 + ' ' + ISNULL(Person1MN,'') + ' ' + ISNULL(Person1LN,'')) as FullPerson1,(ContPerson2 + ' ' + ISNULL(Person2MN,'') + ' ' + ISNULL(Person2LN,'')) as FullPerson2,"
            + "ContPerson2,Mobile2,LandLineNo2,EmailID2,OthAdd,Person1MN,Person1LN,Person2MN,Person2LN,Status FROM [SupplierMaster] ORDER BY SuppCode";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To retireve Customer data by suppid
    /// </summary>
    /// <param name="suppid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetCustomerData(int suppid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT SuppID,SuppCode,SuppName,Address,TINNo,PANNo,STNo,ContPerson1,Mobile1,LandLineNo1,EmailID1,"
            + "ContPerson2,Mobile2,LandLineNo2,EmailID2,OthAdd,Person1MN,Person1LN,Person2MN,Person2LN,Status FROM [SupplierMaster] ORDER BY SuppCode";

        if (suppid > 0)
        {
            queryString = "SELECT DISTINCT SuppID,SuppCode,SuppName,Address,TINNo,PANNo,STNo,ContPerson1,Mobile1,LandLineNo1,EmailID1,"
                + "ContPerson2,Mobile2,LandLineNo2,EmailID2,OthAdd,Person1MN,Person1LN,Person2MN,Person2LN,Status FROM [SupplierMaster] WHERE ([SuppID]=@suppid) ORDER BY SuppCode";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (suppid > 0)
        {
            dbParam.ParameterName = "@suppid";
            dbParam.Value = suppid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetCustomerData(string ccode,string cname)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT SuppID,SuppCode,SuppName,Address,TINNo,PANNo,STNo,ContPerson1,Mobile1,LandLineNo1,EmailID1,"
            + "(ContPerson1 + ' ' + ISNULL(Person1MN,'') + ' ' + ISNULL(Person1LN,'')) as FullPerson1,(ContPerson2 + ' ' + ISNULL(Person2MN,'') + ' ' + ISNULL(Person2LN,'')) as FullPerson2,"
            + "ContPerson2,Mobile2,LandLineNo2,EmailID2,OthAdd,Person1MN,Person1LN,Person2MN,Person2LN,Status FROM [SupplierMaster]  where 1=1";//ORDER BY SuppCode";

        if (ccode != string.Empty)
        {
            queryString += " and SuppCode=@ccode";
        }

        if (cname != string.Empty)
        {
            queryString += " and SuppName=@cname";
        }

        queryString += " ORDER BY SuppCode";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (ccode!=string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@ccode";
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
    /// To add/update Customer details
    /// </summary>
    /// <param name="cust"></param>
    /// <returns></returns>
    public static int AddUpdateCustomer(Customer cust)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SUPPLIER", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Supplier ID
        prm = com.Parameters.Add("@SuppID", SqlDbType.Int);
        prm.Value = cust.SuppID;
        // Supplier Code
        prm = com.Parameters.Add("@SuppCode", SqlDbType.VarChar, 50);
        prm.Value = cust.SuppCode;
        // Supplier Name
        prm = com.Parameters.Add("@SuppName", SqlDbType.VarChar, 50);
        prm.Value = cust.SuppName;
        // Address
        prm = com.Parameters.Add("@Address", SqlDbType.VarChar, 150);
        if (cust.Address==string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Address;
        // Other Address
        prm = com.Parameters.Add("@OthAdd", SqlDbType.VarChar, 150);
        if (cust.OthAdd == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.OthAdd;
        // TINNo
        prm = com.Parameters.Add("@TINNo", SqlDbType.VarChar, 20);
        if (cust.TINNo == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.TINNo;

        // PANNo
        prm = com.Parameters.Add("@PANNo", SqlDbType.VarChar, 20);
        if (cust.PANNo == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.PANNo;
        // STNo
        prm = com.Parameters.Add("@STNo", SqlDbType.VarChar, 20);
        if (cust.STNo == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.STNo;
        // ContPerson1
        prm = com.Parameters.Add("@ContPerson1", SqlDbType.VarChar, 50);
        if (cust.ContPerson1 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.ContPerson1;

        // Person1_Middle
        prm = com.Parameters.Add("@Person1MN", SqlDbType.VarChar, 50);
        if (cust.Person1MN == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Person1MN;

        // Person1_Last
        prm = com.Parameters.Add("@Person1LN", SqlDbType.VarChar, 50);
        if (cust.Person1LN == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Person1LN;
        // Mobile1
        prm = com.Parameters.Add("@Mobile1", SqlDbType.VarChar, 15);
        if (cust.Mobile1 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Mobile1;
        // LandLineNo1
        prm = com.Parameters.Add("@LandLineNo1", SqlDbType.VarChar, 20);
        if (cust.LandLineNo1 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.LandLineNo1;
        // EmailID1
        prm = com.Parameters.Add("@EmailID1", SqlDbType.VarChar, 60);
        if (cust.EmailID1 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.EmailID1;
        // ContPerson2
        prm = com.Parameters.Add("@ContPerson2", SqlDbType.VarChar, 50);
        if (cust.ContPerson2 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.ContPerson2;

        // Person2_Middle
        prm = com.Parameters.Add("@Person2MN", SqlDbType.VarChar, 50);
        if (cust.Person2MN == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Person2MN;

        // Person2_Last
        prm = com.Parameters.Add("@Person2LN", SqlDbType.VarChar, 50);
        if (cust.Person2LN == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Person2LN;
        // Mobile2
        prm = com.Parameters.Add("@Mobile2", SqlDbType.VarChar, 15);
        if (cust.Mobile2 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.Mobile2;
        // LandLineNo2
        prm = com.Parameters.Add("@LandLineNo2", SqlDbType.VarChar, 20);
        if (cust.LandLineNo2 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.LandLineNo2;
        // EmailID2
        prm = com.Parameters.Add("@EmailID2", SqlDbType.VarChar, 60);
        if (cust.EmailID2 == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = cust.EmailID2;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = cust.TransBy;
        // Success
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
    /// To update Customer status
    /// </summary>
    /// <param name="ht"></param>
    /// <returns></returns>
    public static int SetCustomerStatus(Hashtable ht)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [SupplierMaster] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([SuppID] = @suppID)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@suppID";
        dbParam.Value = ht["suppID"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = ht["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transby";
        dbParam.Value = ht["transby"].ToString();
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

    public static int DeleteCustomer(int sid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM [SupplierMaster] WHERE ([SuppID] = @sid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // Status ID
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@sid";
        dbParam.Value = sid;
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
    public static Hashtable RemoveCustomer(Customer[] objCustomer)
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

            for (int i = 0; i < objCustomer.Length; i++)
            {
                com = new SqlCommand("DELETE_SUPPLIER", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@SuppID", SqlDbType.Int);
                prm.Value = objCustomer[i].SuppID;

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
