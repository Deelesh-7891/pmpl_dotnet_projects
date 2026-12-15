using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for ItemDB
/// </summary>
public class StockInDB
{
	public StockInDB()
	{
	}

    /// <summary>
    /// To retreive all Item Data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetItemData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,I.ItemNo,IG.ItemGrpName,I.ManageBySerialNo,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode ORDER BY I.ItemName;";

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
    /// To retreive all Item Data w.r.t Item Code
    /// </summary>
    /// <param name="itemcode"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetItemData(string itemcode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (itemcode != string.Empty)
            queryString = "SELECT I.ItemCode,I.ItemName,I.ItemNo,I.ItemGroup,IG.ItemGrpName,I.ManageBySerialNo,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode WHERE (I.ItemCode = @itemcode) ORDER BY I.ItemName;";
        else
            queryString = "SELECT I.ItemCode,I.ItemName,I.ItemNo,I.ItemGroup,IG.ItemGrpName,I.ManageBySerialNo,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (itemcode != string.Empty)
        {
            dbParam.ParameterName = "@itemcode";
            dbParam.Value = itemcode;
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
    public static int AddUpdateItem(Stock Itm)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_STOCKIN", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Item Code
        prm = com.Parameters.Add("@source_loc", SqlDbType. Int);
        prm.Value = Itm.LocationName;
        // Item Name
        prm = com.Parameters.Add("@stock_code", SqlDbType.Int);
        prm.Value = Itm.ProductCode;
        // ItemGroup
        prm = com.Parameters.Add("@qty", SqlDbType.Decimal);
        prm.Value = Itm.QTY;
        // ItemNo
        prm = com.Parameters.Add("@bill_date", SqlDbType.Date);
        prm.Value = Itm.BillDate;
        // Manage by serial number
        prm = com.Parameters.Add("@bill_no", SqlDbType.VarChar, 100);
        prm.Value = Itm.BillNo;
        //BillNo
        prm = com.Parameters.Add("@vender", SqlDbType.VarChar, 100);
        prm.Value = Itm.Vendor;
        //Price
        prm = com.Parameters.Add("@price", SqlDbType.Decimal);
        prm.Value = Itm.Price;
        //Svat
        prm = com.Parameters.Add("@svat", SqlDbType.Decimal);
        prm.Value = Itm.Vat;
        //Status
        prm = com.Parameters.Add("@Status", SqlDbType.TinyInt);
        prm.Value = Itm.Status;
        // TransMode
        prm = com.Parameters.Add("@TransMode", SqlDbType.Char, 2);
        prm.Value = Itm.TransMode;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = Itm.TransBy;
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
    /// To Update Item status
    /// </summary>
    /// <param name="Itm"></param>
    /// <returns></returns>
    public static int Status_Item(Stock Itm)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_STOCKIN", con);
        com.CommandType = CommandType.StoredProcedure;
        // ItemCode
        com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
        com.Parameters["@ItemCode"].Value = Itm.ProductCode;
        // ItemGroup
        com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
        com.Parameters["@ItemGroup"].Value = Itm.LocationName;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = Itm.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = Itm.TransBy;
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

    public static Hashtable RemoveItem(Stock[] objItem)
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

            for (int i = 0; i < objItem.Length; i++)
            {
                com = new SqlCommand("DELETE_ITEMMASTER", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                prm.Value = objItem[i].ProductCode;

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

    public static int DeleteItem(string itm)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_ITEMMASTER", con);
        com.CommandType = CommandType.StoredProcedure;
        // Role ID
        com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
        com.Parameters["@ItemCode"].Value = itm;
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
