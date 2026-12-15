using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;
using System.IO;

/// <summary>
/// Summary description for UserDB
/// </summary>
public class UserDB
{
	public UserDB()
	{
		//
	}
    /// <summary>
    /// To get user data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetUserData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT UserID,LoginName,Password,RoleID,RoleName,EmpCode,EmpName as EmpName1,DesigID,DesigName,DeptID,DeptName,ContactNo,Extn,Mobile,Other,EmailID,ViewRequest,Status,Person1MN,Person1LN,LocID,LocName, (EmpName  + ' ' + ISNULL(Person1MN,'') + ' '+ ISNULL(Person1LN,'')) as EmpName FROM Vw_UserDetails ORDER BY LoginName;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static DataSet GetUserReportData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select ROW_NUMBER()  OVER (ORDER BY  V.UserID) As SrNo, V.UserID,V.FullName,V.EmpCode,V.LoginName,V.Extn,V.ContactNo,V.Other,V.DesigName,V.DesigID,V.DeptName,V.DeptID,V.LocName,V.LocID,V.RoleName,V.RoleID,V.EmailID,V.Mobile,V.LoginName,V.Extn,V.ContactNo,V.Other from Vw_UserDetails V  where (1=1)";// left outer join systemallocation S on V.userid=S.userid where (1=1)";// order by V.userid
        if (sbCond.ToString() != string.Empty)
            queryString += " " + sbCond.ToString() + ";";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetUserData(string ccode, string cname)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT UserID,LoginName,Password,RoleID,RoleName,EmpCode,EmpName as EmpName1,DesigID,DesigName,DeptID,DeptName,ContactNo,Extn,Mobile,Other,EmailID,ViewRequest,Status,Person1MN,Person1LN,LocID,LocName, (EmpName  + ' ' + ISNULL(Person1MN,'') + ' '+ ISNULL(Person1LN,'')) as EmpName FROM Vw_UserDetails where 1=1";// ORDER BY LoginName;";

        if (ccode != string.Empty)
        {
            queryString += " and EmpCode=@ccode";
        }

        if (cname != string.Empty)
        {
            queryString += " and FullName like @cname";
        }

        queryString += " ORDER BY LoginName";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (ccode != string.Empty)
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
            dbParam.Value = cname+"%";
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
    /// Get the User Permission details
    /// </summary>
    /// <param name="roleId"></param>
    /// <param name="modName"></param>
    /// <param name="modItmName"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetUserPermissionDetails(string roleId, string modName, string modItmName)
    {
        System.Data.DataSet ds = new System.Data.DataSet();
        string connString = Constants.conString;
        using (System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString))
        {
            //string sqlQuery = "SELECT ModID,ModItmID,ViewOnly,FullControl FROM Permission WHERE RoleID=@RoleID AND ModName=@ModName AND ModItmName=@ModItmName;";
            string sqlQuery = "SELECT ViewOnly,FullControl FROM Permission WHERE RoleID=@RoleID AND ModID=(SELECT ModID FROM ModuleMaster WHERE ModName=@ModName) AND ModItemID=(SELECT ModItemID FROM ModuleItem WHERE ModuleItemName=@ModItmName);";
            //
            System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
           dbCommand.CommandText = sqlQuery;
            dbCommand.Connection = dbConn;
            //
            System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@RoleID";
            dbParam.Value = roleId;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
            //
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@ModName";
            dbParam.Value = modName;
            dbParam.DbType = System.Data.DbType.StringFixedLength;
            dbCommand.Parameters.Add(dbParam);
            //
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@ModItmName";
            dbParam.Value = modItmName;
            dbParam.DbType = System.Data.DbType.StringFixedLength;
            dbCommand.Parameters.Add(dbParam);

            System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
            dataAdapter.SelectCommand = dbCommand;
            dataAdapter.Fill(ds);
        }
        return ds;
    }
    /// <summary>
    /// To get details of a user by UserId
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetUserData(int userId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT UserID,LoginName,Password,RoleID,RoleName,EmpCode,EmpName,DesigID,DesigName,DeptID,DeptName,ContactNo,Extn,Mobile,Other,EmailID,ViewRequest,Person1MN,Person1LN,Status FROM Vw_UserDetails WHERE UserID=@userId;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@userId";
        dbParam.Value = userId;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To get details of a user by EmpCode
    /// </summary>
    /// <param name="empCode"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetUserData(string empCode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT UserID,LoginName,EmpCode,EmpName,DesigID,DesigName,DeptID,DeptName,ContactNo,Extn,Mobile,Other,EmailID,ViewRequest,FullName,Status FROM Vw_UserDetails WHERE EmpCode=@EmpCode;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@EmpCode";
        dbParam.Value = empCode;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To get User list
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetUserList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT UserID,LoginName,EmpName FROM [UserMaster] WHERE Status=1 ORDER BY LoginName;";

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
    /// To add/update user in database
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public static int AddUpdateUser(User user)
    {
        //string connString = Constants.conString;
        SqlConnection dbConn = new SqlConnection(Constants.conString);
        SqlCommand dbCommand = new SqlCommand();
        dbCommand.CommandType = CommandType.StoredProcedure;
        dbCommand.CommandText = "ADD_UPDATE_USER";
        dbCommand.Connection = dbConn;
        // UserID
        dbCommand.Parameters.Add("@UserID", SqlDbType.Int);
        dbCommand.Parameters["@UserID"].Value = user.UserId;
        // LoginName
        dbCommand.Parameters.Add("@LoginName", SqlDbType.VarChar, 30);
        dbCommand.Parameters["@LoginName"].Value = user.LoginName;
        // Password
        dbCommand.Parameters.Add("@Password", SqlDbType.VarChar, 100);
        dbCommand.Parameters["@Password"].Value = user.CurrentPswd;
        // RoleID
        dbCommand.Parameters.Add("@RoleID", SqlDbType.VarChar, 10);
        dbCommand.Parameters["@RoleID"].Value = user.RoleId;
        // EmpCode
        dbCommand.Parameters.Add("@EmpCode", SqlDbType.VarChar, 20);
        dbCommand.Parameters["@EmpCode"].Value = user.EmpCode;
        // EmpName
        dbCommand.Parameters.Add("@EmpName", SqlDbType.VarChar, 50);
        dbCommand.Parameters["@EmpName"].Value = user.EmpName;
        // Designation ID
        dbCommand.Parameters.Add("@DesigID", SqlDbType.Int);
        dbCommand.Parameters["@DesigID"].Value = user.DesigId;
        // Department ID
        dbCommand.Parameters.Add("@DeptID", SqlDbType.Int);
        dbCommand.Parameters["@DeptID"].Value = user.DeptId;
        // Location ID
        dbCommand.Parameters.Add("@LocID", SqlDbType.Int);
        dbCommand.Parameters["@LocID"].Value = user.LocID;
        // ContactNo
        dbCommand.Parameters.Add("@ContactNo", SqlDbType.VarChar, 20);
        dbCommand.Parameters["@ContactNo"].Value = user.ContactNo;
        // Extention
        dbCommand.Parameters.Add("@Extn", SqlDbType.VarChar, 10);
        dbCommand.Parameters["@Extn"].Value = user.Extn;
        // Mobile
        dbCommand.Parameters.Add("@Mobile", SqlDbType.VarChar, 15);
        dbCommand.Parameters["@Mobile"].Value = user.Mobile;
        // Other
        dbCommand.Parameters.Add("@Other", SqlDbType.VarChar, 20);
        dbCommand.Parameters["@Other"].Value = user.OtherNo;
        // Email ID
        dbCommand.Parameters.Add("@EmailID", SqlDbType.VarChar, 60);
        dbCommand.Parameters["@EmailID"].Value = user.EmailId;
        // Allow to view requests
        dbCommand.Parameters.Add("@ViewRequest", SqlDbType.VarChar, 10);
        dbCommand.Parameters["@ViewRequest"].Value = System.Data.SqlTypes.SqlString.Null;//user.ViewRequest;

        // Person1_Middle
        dbCommand.Parameters.Add("@Person1MN", SqlDbType.VarChar, 50);
        if (user.Person1MN == string.Empty)
            dbCommand.Parameters["@Person1MN"].Value = System.Data.SqlTypes.SqlString.Null;
        else
            dbCommand.Parameters["@Person1MN"].Value = user.Person1MN;

        // Person1_Last
        dbCommand.Parameters.Add("@Person1LN", SqlDbType.VarChar, 50);
        if (user.Person1LN == string.Empty)
            dbCommand.Parameters["@Person1LN"].Value = System.Data.SqlTypes.SqlString.Null;
        else
            dbCommand.Parameters["@Person1LN"].Value = user.Person1LN;

        // TransBy
        dbCommand.Parameters.Add("@TransBy", SqlDbType.Int);
        dbCommand.Parameters["@TransBy"].Value = user.TransBy;
        // Success
        dbCommand.Parameters.Add("@Success", SqlDbType.Int);
        dbCommand.Parameters["@Success"].Direction = ParameterDirection.Output;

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
    /// <summary>
    /// To activate/deactivate user in database
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static int SetUserStatus(Hashtable htUser)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [UserMaster] SET [Status]=@status, UpdatedOn=getdate(), UpdatedBy=@transBy WHERE ([UserID] = @userId)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // userId
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@userId";
        dbParam.Value = htUser["uid"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // status 
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htUser["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // transby
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = htUser["transby"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        int rowsAffected = 0;
        dbConn.Open();
        try
        {
            rowsAffected = dbCommand.ExecuteNonQuery();
        }
        finally
        {
            dbConn.Close();
        }
        return rowsAffected;
    }
    /// <summary>
    /// To change user password
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public static int ChangeUserPswd(User user)
    {
        SqlConnection dbConn = new SqlConnection(Constants.conString);
        SqlCommand dbCommand = new SqlCommand();
        dbCommand.CommandType = CommandType.StoredProcedure;
        dbCommand.CommandText = "CHANGE_USERPASSWORD";
        dbCommand.Connection = dbConn;
        // UserID
        dbCommand.Parameters.Add("@UserID", SqlDbType.Int);
        dbCommand.Parameters["@UserID"].Value =user.UserId;
        // CurrentPswd
        dbCommand.Parameters.Add("@CurrentPswd", SqlDbType.VarChar, 25);
        dbCommand.Parameters["@CurrentPswd"].Value =user.CurrentPswd;
        // NewPswd
        dbCommand.Parameters.Add("@NewPswd", SqlDbType.VarChar, 25);
        dbCommand.Parameters["@NewPswd"].Value =user.NewPswd;
        // TransBy
        dbCommand.Parameters.Add("@TransBy", SqlDbType.Int);
        dbCommand.Parameters["@TransBy"].Value =user.TransBy;
        // Success
        dbCommand.Parameters.Add("@Success", SqlDbType.VarChar, 30);
        dbCommand.Parameters["@Success"].Direction = ParameterDirection.Output;
        // Flag_pwd
        dbCommand.Parameters.Add("@Flag_pwd", SqlDbType.Bit);
        dbCommand.Parameters["@Flag_pwd"].Value = user.Flag_pwd;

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
    public static int ChangeUserPswdadmin(User user)
    {
        SqlConnection dbConn = new SqlConnection(Constants.conString);
        SqlCommand dbCommand = new SqlCommand();
        dbCommand.CommandType = CommandType.StoredProcedure;
        dbCommand.CommandText = "CHANGE_USERPASSWORD_ADMIN";
        dbCommand.Connection = dbConn;
        // UserID
        dbCommand.Parameters.Add("@UserID", SqlDbType.Int);
        dbCommand.Parameters["@UserID"].Value = user.UserId;
        // CurrentPswd
        dbCommand.Parameters.Add("@CurrentPswd", SqlDbType.VarChar, 25);
        dbCommand.Parameters["@CurrentPswd"].Value = user.CurrentPswd;
        // NewPswd
        dbCommand.Parameters.Add("@NewPswd", SqlDbType.VarChar, 25);
        dbCommand.Parameters["@NewPswd"].Value = user.NewPswd;
        // TransBy
        dbCommand.Parameters.Add("@TransBy", SqlDbType.Int);
        dbCommand.Parameters["@TransBy"].Value = user.TransBy;
        // Success
        dbCommand.Parameters.Add("@Success", SqlDbType.VarChar, 30);
        dbCommand.Parameters["@Success"].Direction = ParameterDirection.Output;
        // Flag_pwd
        dbCommand.Parameters.Add("@Flag_pwd", SqlDbType.Bit);
        dbCommand.Parameters["@Flag_pwd"].Value = user.Flag_pwd;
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

    public static Hashtable RemoveUser(User[] objUser)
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

            for (int i = 0; i < objUser.Length; i++)
            {
                com = new SqlCommand("DELETE_USER", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@UserID", SqlDbType.Int);
                prm.Value = objUser[i].UserId;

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
        return ht;
    }

    public static int DeleteUser(int userid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_USER", con);
        com.CommandType = CommandType.StoredProcedure;
        // Designation ID
        com.Parameters.Add("@UserID", SqlDbType.Int);
        com.Parameters["@UserID"].Value = userid;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        int result = 0;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        try
        {
            result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
    public static System.Data.DataSet GetFlag_PWD(int userid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT Flag_pwd from [UserMaster] WHERE Status=1 AND UserID=@userid";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (userid > 0)
        {
            dbParam.ParameterName = "@userid";
            dbParam.Value = userid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}
