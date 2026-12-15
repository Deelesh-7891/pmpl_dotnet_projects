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

/// <summary>
/// Summary description for PermissionDB
/// </summary>
public class PermissionDB
{
    public PermissionDB()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    /// <summary>
    /// To get permission data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetPermissionData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT PermID,RoleID,ModID,ModItemID,ViewOnly,FullControl FROM Permission";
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
    /// get role data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetRoleData(string roleid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "select P.permid,P.roleid,P.modid,P.moditemid,P.viewonly,P.fullcontrol,MI.Moduleitemname,MM.modname,MM.ModName from permission P Inner join moduleitem MI on P.moditemid=MI.moditemid Inner JOIN modulemaster MM on MM.modid=P.modid where P.roleid =@roleid order by MM.modname";
        string queryString = "SELECT RoleID,RoleName,ModName,ModID,ModuleItemName,ModItemID,isnull(ViewOnly,0) As ViewOnly,isnull (FullControl,0) as FullControl from VW_Permission WHERE RoleID=@roleid";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        if (roleid != string.Empty)
        {
            System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@roleid";
            dbParam.Value = roleid;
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
    /// To Add/Update Permission
    /// </summary>
    /// <param name="perm"></param>
    /// <returns></returns>
    public static int AddUpdatePermission(Permission[] perm)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        try
        {
            con.Open();
            SqlTransaction InvTransaction = con.BeginTransaction();
            SqlCommand com;
            SqlParameter prm;

            for (int i = 0; i < perm.Length; i++)
            {
                com = new SqlCommand("ADD_UPDATE_PERMISSION", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                // Permission ID
                //prm = com.Parameters.Add("@PermID", SqlDbType.Int);
                //prm.Value = perm[i].PermID;

                // RoleID
                prm = com.Parameters.Add("@RoleID", SqlDbType.VarChar, 10);
                prm.Value = perm[i].RoleID;

                // Module ID
                prm = com.Parameters.Add("@ModID", SqlDbType.Int);
                prm.Value = perm[i].ModID;

                // Module ItemID
                prm = com.Parameters.Add("@ModItemID", SqlDbType.Int);
                prm.Value = perm[i].ModItemID;

                // ViewOnly       
                prm = com.Parameters.Add("@ViewOnly", SqlDbType.Bit);
                if (perm[i].ViewOnly == false)
                    prm.Value = 0;
                else
                    prm.Value = 1;

                // FullControl
                prm = com.Parameters.Add("@FullControl", SqlDbType.Bit);
                if (perm[i].FullControl == false)
                    prm.Value = 0;
                else
                    prm.Value = 1;

                // Success
                prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
                prm.Direction = ParameterDirection.Output;

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();

                if (strSuccess == "1")
                {
                    itemSuccess = true;
                }
                else if (strSuccess == "0")
                {
                    itemSuccess = false;
                    break;
                }
            }

            if (itemSuccess)
            {
                result = 1;
                InvTransaction.Commit();
            }
            else
            {
                result = 0;
                InvTransaction.Rollback();
            }
        }
        finally
        {
            con.Close();
        }
        return result;
              
    }
}