using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for ItemGroupDB
/// </summary>
public class ItemGroupDB
{
	public ItemGroupDB()
	{
	}
    /// <summary>
    /// To retreive all ItemGroup Data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetItemGroupData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT cat_code,cat_name,Status FROM [stock_category]";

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
    /// To retreive all ItemGroup Data w.r.t ItemGroup Code
    /// </summary>
    /// <param name="itemgrcode"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetItemGroupData(string itemgrcode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (itemgrcode!= string.Empty)
            queryString = "SELECT cat_code,cat_name,Status FROM [stock_category] WHERE cat_code=@itemgrcode";
        else
            queryString = "SELECT cat_code,cat_name, Status FROM [stock_category]";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (itemgrcode != string.Empty)
        {
            dbParam.ParameterName = "@cat_code";
            dbParam.Value = itemgrcode;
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
    /// To add/update ItemGroup
    /// </summary>
    /// <param name="ig"></param>
    /// <returns></returns>
    public static int AddUpdateItemGroup(ItemGroup ig)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_CATEGORY", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;

        // ItemGroup Code
        prm = com.Parameters.Add("@cat_code", SqlDbType.VarChar,50);
        prm.Value = ig.CategoryCode;

        // ItemGrpoup Name
        prm = com.Parameters.Add("@cat_name", SqlDbType.VarChar, 255);
        prm.Value = ig.CategoryName;

        // ItemGroupDescription
        prm = com.Parameters.Add("@cat_desc", SqlDbType.VarChar, 255);
        prm.Value = ig.Description;

        // TransMode
        prm = com.Parameters.Add("@TransMode", SqlDbType.Char, 2);
        prm.Value = ig.TransMode;

        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = ig.TransBy;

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
    /// To Update ItemGroup status
   /// </summary>
   /// <param name="Ig"></param>
   /// <returns></returns>
    public static int Status_ItemGroup(ItemGroup Ig)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_CATEGORY", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@cat_code", SqlDbType.VarChar,20);
        com.Parameters["@cat_code"].Value = Ig.CategoryCode;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = Ig.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = Ig.TransBy;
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

    public static Hashtable RemoveItemGroup(ItemGroup[] objItemGrp)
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

            for (int i = 0; i < objItemGrp.Length; i++)
            {
                com = new SqlCommand("DELETE_CATEGORY", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@stock_code", SqlDbType.VarChar, 255);
                prm.Value = objItemGrp[i].CategoryCode;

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

    public static int DeleteItemGroup(string itmgrp)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_ITEMGROUP", con);
        com.CommandType = CommandType.StoredProcedure;
        // Role ID
        com.Parameters.Add("@ItemGrpCode", SqlDbType.VarChar, 20);
        com.Parameters["@ItemGrpCode"].Value = itmgrp;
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
}
