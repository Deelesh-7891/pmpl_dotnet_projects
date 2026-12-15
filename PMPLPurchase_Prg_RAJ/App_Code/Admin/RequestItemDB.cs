using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for RequestItemDB
/// </summary>
public class RequestItemDB
{
	public RequestItemDB()
	{
		//
	}
    /// <summary>
    /// To get RequestItem data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetRequestItemData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT R.ReqItmID,R.ReqItem, R.CatID, R.SubCatID,S.SubCatName, C.Category"
                           + " FROM ReqItemMaster R INNER JOIN SubCategoryMaster S ON R.SubCatID = S.SubCatID"
                           + " INNER JOIN CategoryMaster C ON R.CatID = C.CatID AND S.CatID =  C.CatID";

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
    ///  Get request Item data by itemrequest id
    /// </summary>
    /// <param name="ItmReqid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetRequestItemData(int ItmReqid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (ItmReqid > 0)
            queryString = "SELECT R.ReqItmID,R.ReqItem, R.CatID, R.SubCatID,S.SubCatName, C.Category"
                           + " FROM ReqItemMaster R INNER JOIN SubCategoryMaster S ON R.SubCatID = S.SubCatID"
                           + " INNER JOIN CategoryMaster C ON R.CatID = C.CatID AND S.CatID =  C.CatID WHERE (R.ReqItmID=@ItmReqid)";
        else
            queryString = "SELECT R.ReqItmID,R.ReqItem, R.CatID, R.SubCatID,S.SubCatName, C.Category"
                           + " FROM ReqItemMaster R INNER JOIN SubCategoryMaster S ON R.SubCatID = S.SubCatID"
                           + " INNER JOIN CategoryMaster C ON R.CatID = C.CatID AND S.CatID =  C.CatID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (ItmReqid > 0)
        {
            dbParam.ParameterName = "@ItmReqid";
            dbParam.Value = ItmReqid;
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
    /// To Add Update Item request
    /// </summary>
    /// <param name="ItmReq"></param>
    /// <returns></returns>
    public static int AddUpdateRequestItem(RequestItem ItmReq)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_REQUESTITEM", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Request Item ID
        prm = com.Parameters.Add("@ReqItmID", SqlDbType.Int);
        prm.Value = ItmReq.ReqItmID;
        // Request Item
        prm = com.Parameters.Add("@ReqItem", SqlDbType.VarChar, 50);
        prm.Value = ItmReq.ReqItem;
        // CatID
        prm = com.Parameters.Add("@CatID", SqlDbType.Int);
        prm.Value = ItmReq.CatID;
        // SubCatID
        prm = com.Parameters.Add("@SubCatID", SqlDbType.Int);
        prm.Value = ItmReq.SubCatID;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = ItmReq.TransBy;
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
    /// Delete Request Item data
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int DeleteRequestItem(Hashtable htUser)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_REQUESTITEM", con);
        com.CommandType = CommandType.StoredProcedure;
        // RequestItem ID
        com.Parameters.Add("@ReqItmID", SqlDbType.Int);
        com.Parameters["@ReqItmID"].Value = htUser["ReqItmID"].ToString();

        // Category ID
        com.Parameters.Add("@CatID", SqlDbType.Int);
        com.Parameters["@CatID"].Value = htUser["CatID"].ToString();

        // SubCategory ID
        com.Parameters.Add("@SubCatID", SqlDbType.Int);
        com.Parameters["@SubCatID"].Value = htUser["SubCatID"].ToString();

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
    //public static int RemoveItem(string itms)
    //{






    //    //string connString = Constants.conString;
    //    //System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
    //    //string queryString = string.Empty;
    //    //queryString = "Delete from ReqItemMaster where ReqItmID in (" + itms + ")";
    //    //System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
    //    //dbCommand.CommandText = queryString;
    //    //dbCommand.Connection = dbConnection;
    //    ////// holi id
    //    ////System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
    //    ////dbParam.ParameterName = "@itms";
    //    ////dbParam.Value = itms;
    //    ////dbParam.DbType = System.Data.DbType.String;
    //    ////dbCommand.Parameters.Add(dbParam);

    //    //int rowsAffected = 0;
    //    //dbConnection.Open();
    //    //try
    //    //{
    //    //    rowsAffected = dbCommand.ExecuteNonQuery();
    //    //}
    //    //finally
    //    //{
    //    //    dbConnection.Close();
    //    //}
    //    //return rowsAffected;
    //}
    //public static int RemoveSingleItem(int itms)
    //{
    //    string connString = Constants.conString;
    //    System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
    //    string queryString = string.Empty;
    //    queryString = "Delete from ReqItemMaster where ReqItmID =@itms";
    //    System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
    //    dbCommand.CommandText = queryString;
    //    dbCommand.Connection = dbConnection;
    //    //// holi id
    //    System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
    //    dbParam.ParameterName = "@itms";
    //    dbParam.Value = itms;
    //    dbParam.DbType = System.Data.DbType.Int32;
    //    dbCommand.Parameters.Add(dbParam);

    //    int rowsAffected = 0;
    //    dbConnection.Open();
    //    try
    //    {
    //        rowsAffected = dbCommand.ExecuteNonQuery();
    //    }
    //    finally
    //    {
    //        dbConnection.Close();
    //    }
    //    return rowsAffected;
    //}

    /// <summary>
    /// To Delete Multiple Records
    /// </summary>
    /// <param name="objCat"></param>
    /// <returns></returns>
    public static Hashtable RemoveItem(RequestItem[] objReqItm)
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

            for (int i = 0; i < objReqItm.Length; i++)
            {
                com = new SqlCommand("DELETE_REQUESTITEM", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@ReqItmID", SqlDbType.Int);
                prm.Value = objReqItm[i].ReqItmID;

                //-----------------
                prm = com.Parameters.Add("@CatID", SqlDbType.Int);
                prm.Value = objReqItm[i].CatID;

                //-----------------
                prm = com.Parameters.Add("@SubCatID", SqlDbType.Int);
                prm.Value = objReqItm[i].SubCatID;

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
