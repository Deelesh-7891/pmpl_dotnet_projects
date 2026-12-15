using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for SubCategoryDB
/// </summary>
public class SubCategoryDB
{
	public SubCategoryDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To get subcategory data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetSubCategoryData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT DISTINCT PlantID,PlantName,Status FROM [PlantMaster]";
        string queryString = "SELECT S.SubCatID,S.SubCatName,S.SubCatDesc,S.CatID,C.Category FROM SubCategoryMaster S INNER JOIN CategoryMaster C ON S.CatID=C.CatID";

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
    /// To get subcategory data based on subcatid
    /// </summary>
    /// <param name="subcatid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSubCategoryData(int subcatid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (subcatid > 0)
            queryString = "SELECT S.SubCatID,S.SubCatName,S.SubCatDesc,S.CatID,C.Category FROM SubCategoryMaster S INNER JOIN CategoryMaster C ON S.CatID=C.CatID WHERE (S.SubCatID = @subcatid)";
        else
            queryString = "SELECT S.SubCatID,S.SubCatName,S.SubCatDesc,S.CatID,C.Category FROM SubCategoryMaster S INNER JOIN CategoryMaster C ON S.CatID=C.CatID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (subcatid > 0)
        {
            dbParam.ParameterName = "@subcatid";
            dbParam.Value = subcatid;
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
    /// Add/Update subcategory
    /// </summary>
    /// <param name="SCat"></param>
    /// <returns></returns>
    public static int AddUpdateSubCategory(SubCategory SCat)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SUBCATEGORY", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // SubCatID
        prm = com.Parameters.Add("@SubCatID", SqlDbType.Int);
        prm.Value = SCat.SubCatID;
        // SubCategory Name
        prm = com.Parameters.Add("@SubCatName", SqlDbType.VarChar, 50);
        prm.Value = SCat.SubCatName;
        // Sub category Description
        prm = com.Parameters.Add("@SubCatDesc", SqlDbType.VarChar, 100);
        prm.Value = SCat.SubCatDesc;
        // Category ID
        prm = com.Parameters.Add("@CatID", SqlDbType.Int);
        prm.Value = SCat.CatID;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = SCat.TransBy;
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
    /// Delete subcategory
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int DeleteSubCategory(Hashtable htUser)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_SUBCATEGORY", con);
        com.CommandType = CommandType.StoredProcedure;
        // Category ID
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

    /// <summary>
    /// To Delete Multiple Records
    /// </summary>
    /// <param name="objSubCategory"></param>
    /// <returns></returns>
    public static Hashtable RemoveSubCategory(SubCategory[] objSubCat)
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

            for (int i = 0; i < objSubCat.Length; i++)
            {
                com = new SqlCommand("DELETE_SUBCATEGORY", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@SubCatID", SqlDbType.Int);
                prm.Value = objSubCat[i].SubCatID;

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
