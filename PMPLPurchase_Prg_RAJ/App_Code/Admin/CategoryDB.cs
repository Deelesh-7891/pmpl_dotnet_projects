using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for CategoryDB
/// </summary>
public class CategoryDB
{
	public CategoryDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Category  data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetCategoryData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT C.CatID, C.Category, C.CatDesc FROM CategoryMaster C Order By C.Category";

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
    /// To retireve Category data by Category id
    /// </summary>
    /// <param name="catid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetCategoryData(int catid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (catid > 0)
            queryString = "SELECT C.CatID, C.Category, C.CatDesc FROM CategoryMaster C  WHERE (C.CatID=@catid) Order By C.Category";
        else
            queryString = "SELECT C.CatID, C.Category, C.CatDesc FROM CategoryMaster C Order By C.Category";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (catid > 0)
        {
            dbParam.ParameterName = "@catid";
            dbParam.Value = catid;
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
    /// add/update Category master 
    /// </summary>
    /// <param name="Cat"></param>
    /// <returns></returns>
    public static int AddUpdateCategory(Category Cat)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_CATEGORY", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Category ID
        prm = com.Parameters.Add("@CatID", SqlDbType.Int);
        prm.Value = Cat.CatID;
        // Category
        prm = com.Parameters.Add("@Category", SqlDbType.VarChar, 50);
        prm.Value = Cat.CatName;
        // Category description
        prm = com.Parameters.Add("@CatDesc", SqlDbType.VarChar, 100);
        if(Cat.CatDesc==string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = Cat.CatDesc;
        //// Technician
        //prm = com.Parameters.Add("@Technician", SqlDbType.Int);
        //if (Cat.Technician == 0)
        //    prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        //else
        //    prm.Value = Cat.Technician;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = Cat.TransBy;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;
        //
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
    ///  To delete Category 
  /// </summary>
  /// <param name="htUser"></param>
  /// <returns></returns>
    public static int DeleteCategory(Hashtable htUser)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_CATEGORY", con);
        com.CommandType = CommandType.StoredProcedure;
        // Category ID
        com.Parameters.Add("@CatID", SqlDbType.Int);
        com.Parameters["@CatID"].Value = htUser["CatID"].ToString();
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

    /// <summary>
    /// To Delete Multiple Records
    /// </summary>
    /// <param name="objCat"></param>
    /// <returns></returns>
    public static Hashtable RemoveCategory(Category[] objCat)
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

            for (int i = 0; i < objCat.Length; i++)
            {
                com = new SqlCommand("DELETE_CATEGORY", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@CatID", SqlDbType.Int);
                prm.Value = objCat[i].CatID;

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
