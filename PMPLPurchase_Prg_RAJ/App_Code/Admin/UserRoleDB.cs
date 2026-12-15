using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;

/// <summary>
/// Summary description for UserRoleDB
/// </summary>
public class UserRoleDB
{
	public UserRoleDB()
	{
		//
	}
    /// <summary>
    /// To get User role data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetUserRoles()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT RoleID,RoleName,Status FROM RoleMaster";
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
    /// To get User role data by role id
    /// </summary>
    /// <param name="roleId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetUserRoles(int roleId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT RoleID,RoleName,Status FROM RoleMaster";
        if (roleId > 0)
            queryString = "SELECT RoleID,RoleName,Status FROM RoleMaster WHERE [RoleID] = @RoleId";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (roleId > 0)
        {
            dbParam.ParameterName = "@RoleId";
            dbParam.Value = roleId;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To get User role list
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetUserRoleList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT RoleID,RoleName FROM [RoleMaster] WHERE Status=1 ORDER BY RoleName;";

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
    /// To add update user role
    /// </summary>
    /// <param name="urole"></param>
    /// <returns></returns>
    public static int AddUpdateUserRole(UserRole urole)
    {
        string connString = Constants.conString;
        SqlConnection dbConn = new SqlConnection(connString);
        SqlCommand dbCommand = new SqlCommand();
        dbCommand.CommandType = CommandType.StoredProcedure;
        dbCommand.CommandText = "ADD_UPDATE_USERROLE";
        dbCommand.Connection = dbConn;
        // RoleID
        dbCommand.Parameters.Add("@RoleID", SqlDbType.VarChar, 10);
        dbCommand.Parameters["@RoleID"].Value = urole.RoleCode;
        // RoleName
        dbCommand.Parameters.Add("@RoleName", SqlDbType.VarChar, 50);
        dbCommand.Parameters["@RoleName"].Value = urole.RoleName;
        // TransBy user
        dbCommand.Parameters.Add("@TransBy", SqlDbType.Int);
        dbCommand.Parameters["@TransBy"].Value = urole.TransBy;
        // Result Success
        dbCommand.Parameters.Add("@Success", SqlDbType.Int);
        dbCommand.Parameters["@Success"].Direction = ParameterDirection.Output;
        // Output
        int result = 0;
        dbConn.Open();
        try
        {
            dbCommand.ExecuteNonQuery();
            result = Convert.ToInt32(dbCommand.Parameters["@Success"].Value);
        }
        finally
        {
            dbConn.Close();
        }
        return result;
    }
}
