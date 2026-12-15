using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections;
using System.Text;

/// <summary>
/// Summary description for POHeaderDB
/// </summary>
public class POHeaderDB
{
	public POHeaderDB()
	{
		//
	}
    public static int DeletepoAttach(string attachId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM PO_Attachment WHERE AttachID=@attachId;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@attachId";
        dbParam.Value = attachId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        //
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
    public static System.Data.DataSet GetPOHeader()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT PoNo, VendorCode, VendorName,ContactPerson,VendRefNo,PostingDate,DeliveryDate,DocDate,buyer,remarks,POStatus,Mobile1,LandLineNo1,EmailID1,Status FROM PoHeader";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet ViewPODetails(string pono)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;

        if (pono != "0")
        {
            queryString = "SELECT PO.POID, PO.PONo,PO.VendorCode,PO.VendorName,PO.ContactPerson,Convert(varchar,PO.PostingDate,103) As PostingDate,Convert(varchar,PO.CreatedOn,103) As CreatedOn,Convert(varchar,PO.DeliveryDate,103) As DeliveryDate,"
                        + "Convert(varchar,PO.DocDate,103) As DocDate,PO.Buyer,PO.Remarks,PO.LocID,PO.POStatus,VN.Mobile1,VN.EmailID1,LM.LocName FROM POHeader PO INNER JOIN VendorMaster VN on PO.VendorCode=VN.VendCode INNER JOIN LocationMaster LM on PO.LocID=LM.LocID WHERE PO.PONo=@pono;";
            queryString += " SELECT PLNO,PONo,ItemCode,ItemName,ItemGroup,Quantity,UnitPrice,TotalPrice,StoreName FROM POLine INNER JOIN StoreMaster on POLine.StoreID=StoreMaster.StoreID WHERE PONo=@pono;";
            queryString += "SELECT attachid,attachname,[filename],[size],'U' AS Status from PO_Attachment where  PONo=@pono ";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (pono != "0")
        {
            dbParam.ParameterName = "@pono";
            dbParam.Value = pono;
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
    /// To get purchase order details by po number
    /// </summary>
    /// <param name="poNo"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetPoDetails(string poNo)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT DISTINCT PoID,PoNo,Convert(varchar,PostingDate,103) AS PostingDate,Convert(varchar,DeliveryDate,103) AS DeliveryDate,"
        + "Convert(varchar,DocDate,103) AS DocDate,VendorCode,vendorName,ContactPerson,VendRefNo,Buyer,LocID,Remarks,PoStatus,Mobile1,LandLineNo1,EmailID1 FROM PoHeader WHERE PoNo=@pono;";
        queryString += "SELECT '1' AS sno, PLNo,ItemCode,ItemName,ItemGroup,Quantity,UnitPrice,TotalPrice,StoreID,ReceivedQty FROM PoLine WHERE PoNo=@pono;";
        queryString += "select distinct storeid from poline where pono=@pono;";
        queryString += "SELECT attachid,attachname,[filename],[size],'U' AS Status from PO_Attachment where PONo=@pono ";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@pono";
        dbParam.Value = poNo;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }       
    public static System.Data.DataSet GetStoreList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT StoreID,StoreName FROM StoreMaster;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetPOID()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT IDENT_CURRENT ('PoHeader')+ 1 AS poid;";        
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static int CheckPOExistence( string pono)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select count(*) from grpoline  where refpono=@pono";
         System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@pono";
        dbParam.Value = pono;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        //
        int result = 0;
        dbConn.Open();
        try
        {
            result =Convert.ToInt32(dbCommand.ExecuteScalar());
        }
        finally
        {
            dbConn.Close();
        }
        return result;       

    }
    public static DataSet SetPOHStatus(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT PO.PoID, PO.PoNo,Po.CreatedOn,Convert(varchar,PO.PostingDate,103) AS PostingDate,Convert(varchar,PO.DeliveryDate,103) AS DeliveryDate,Convert(varchar,PO.DocDate,103) AS DocDate,PO.PoStatus,PO.VendorCode,PO.VendorName,"
            + "PO.ContactPerson,PO.Buyer AS BuyerID,UM.EmpName AS Buyer,LM.LocName FROM Poheader PO INNER JOIN LocationMaster LM ON PO.LocID=LM.LocID INNER JOIN UserMaster UM ON PO.Buyer=UM.UserID";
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
    public static Hashtable AddUpdatePOHeader(POHeader poheader, POLine[] poline)
    {
        bool itemSuccess = false;
        string  strSuccess = string.Empty;
        string connString = Constants.conString;
        Hashtable ht = new Hashtable();
        int result = 0;
        int poid = 0;
        string m_pono = string.Empty;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_POHEADER", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;

        //-----------------
        SqlParameter prm = com.Parameters.Add("@PoID", SqlDbType.Int);
        prm.Value = poheader.PoID;
        

        //-----------------
        prm = com.Parameters.Add("@PONo", SqlDbType.VarChar);
        prm.Value = poheader.PONo;
        prm.Direction = ParameterDirection.InputOutput;

        //-----------------
        prm = com.Parameters.Add("@VendorCode", SqlDbType.VarChar, 50);
        prm.Value = poheader.VendorCode;

        //-----------------
        prm = com.Parameters.Add("@VendorName", SqlDbType.VarChar, 100);
        prm.Value = poheader.VendorName;

        //-----------------
        prm = com.Parameters.Add("@ContactPerson", SqlDbType.VarChar, 50);
        if (poheader.ContactPerson != string.Empty)
        {
            prm.Value = poheader.ContactPerson;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null; 
        }

        //-----------------
        prm = com.Parameters.Add("@VendRefNo", SqlDbType.VarChar, 50);
        if (poheader.VendRefNo != string.Empty)
        {
            prm.Value = poheader.VendRefNo;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }

        //-----------------
        prm = com.Parameters.Add("@PostingDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(poheader.PostingDate);

        //-----------------
        prm = com.Parameters.Add("@DeliveryDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(poheader.DeliveryDate);

        //-----------------
        prm = com.Parameters.Add("@DocDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(poheader.DocDate);

        //-----------------
        prm = com.Parameters.Add("@buyer", SqlDbType.VarChar, 50);
        if (poheader.buyer != string.Empty)
        {
            prm.Value = poheader.buyer;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }

        //-----------------
        prm = com.Parameters.Add("@remarks", SqlDbType.VarChar, 250);
        if (poheader.remarks != string.Empty)
        {
            prm.Value = poheader.remarks;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }

        //-----------------
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        if (poheader.LocID != 0)
        {
            prm.Value = poheader.LocID;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        }

        //-----------------
        prm = com.Parameters.Add("@POStatus", SqlDbType.VarChar, 20);
        prm.Value = poheader.POStatus;

        //-----------------
        prm = com.Parameters.Add("@Mobile1", SqlDbType.VarChar, 15);
        if (poheader.Mobile1 != string.Empty)
        {
            prm.Value = poheader.Mobile1;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }
        //-----------------
        prm = com.Parameters.Add("@LandLineNo1", SqlDbType.VarChar, 20);
        if (poheader.LandLineNo1 != string.Empty)
        {
            prm.Value = poheader.LandLineNo1;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }
        //-----------------
        prm = com.Parameters.Add("@EmailID1", SqlDbType.VarChar, 60);
        if (poheader.EmailID1 != string.Empty)
        {
            prm.Value = poheader.EmailID1;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }
        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = poheader.TransBy;

        //------------------
        prm = com.Parameters.Add("@Success", SqlDbType.Int);
        prm.Direction = ParameterDirection.Output;

        try
        {

            com.ExecuteNonQuery();
            poheader.Success = com.Parameters["@Success"].Value.ToString();
            //m_pono=
            if (poheader.Success == "2")
            {
                poheader.StrMsg = "PONO already exists";
                result = 2;
            }
            else if (poheader.Success == "1")
            {
                //m_pono = com.Parameters["@PONo"].Value.ToString();
                m_pono = poheader.PONo;

                //---------------Line1 Details--------------------
                for (int i = 0; i < poline.Length; i++)
                {
                    string strSucces;
                    com = new SqlCommand("ADD_UPDATE_POLINE", con, InvTransaction);
                    com.CommandType = CommandType.StoredProcedure;

                    //-----------------
                    prm = com.Parameters.Add("@PLNo", SqlDbType.Int);
                    prm.Value = poline[i].PLNo;

                    //-----------------
                    prm = com.Parameters.Add("@PONo", SqlDbType.VarChar, 30);
                    prm.Value = m_pono;

                    //-----------------
                    prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                    prm.Value = poline[i].ItemCode;

                    //-----------------
                    prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
                    prm.Value = poline[i].ItemName;

                    //-----------------
                    prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
                    prm.Value = poline[i].ItemGroup;

                    //-----------------
                    prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
                    prm.Value = poline[i].Quantity;

                    //-----------------
                    prm = com.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                    prm.Value = poline[i].UnitPrice;

                    //-----------------
                    prm = com.Parameters.Add("@TotalPrice", SqlDbType.Decimal);
                    prm.Value = poline[i].TotalPrice;

                    //-----------------
                    prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
                    prm.Value = poline[i].StoreID;

                    //------------------
                    prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                    prm.Value = poline[i].TransBy;

                    //------------------
                    prm = com.Parameters.Add("@Success", SqlDbType.Int);
                    prm.Direction = ParameterDirection.Output;

                    com.ExecuteNonQuery();
                    poline[i].Success = com.Parameters["@Success"].Value.ToString();
                    prm = com.Parameters.Add("@Success", SqlDbType.Int);
                    prm.Direction = ParameterDirection.Output;

                    strSuccess = com.Parameters["@Success"].Value.ToString();
                    if (strSuccess == "1")
                    {
                        itemSuccess = true;
                        //ht.Add("PONO", com.Parameters["@PONo"].Value.ToString());
                    }
                    else if (strSuccess == "0")
                    {
                        itemSuccess = false;
                        break;
                    }
                    else if (strSuccess == "2")
                    {
                        itemSuccess = false;
                        break;
                    }
                }

                if (itemSuccess)
                {
                    poheader.StrMsg = "Purch Order added/updated Successfully";
                    result = 1;
                    InvTransaction.Commit();
                }
                else 
                {
                    poheader.StrMsg = "Purch Order not added/updated";
                    InvTransaction.Rollback();
                    if (strSuccess == "0")
                    {
                        result = 0;
                    }
                    else if (strSuccess == "2")
                    {
                        result = 3;
                    }
                }
           
            }
            else
            {
                poheader.StrMsg = "Purch Order not added/updated";
                result = 0;
                InvTransaction.Rollback();
            }
        }
        finally
        {
            con.Close();
        }
        ht.Add("Result", result);
        ht.Add("PONO", m_pono);
        return ht;
    }
    public static Hashtable AddUpdatePOAttach(POAttachment pocattach)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_POAttachFile", con);
        com.CommandType = CommandType.StoredProcedure;
        // AttachID
        SqlParameter prm = com.Parameters.Add("@AttachID", SqlDbType.NVarChar, 30);
        prm.Value = pocattach.AttachID;
        prm.Direction = ParameterDirection.InputOutput;
        // AID
        prm = com.Parameters.Add("@PONo", SqlDbType.VarChar,30);
        prm.Value = pocattach.PONo;
        // File Name
        prm = com.Parameters.Add("@FileName", SqlDbType.NVarChar, 100);
        prm.Value = pocattach.FileName;
        // File Extn
        prm = com.Parameters.Add("@FileExtn", SqlDbType.NVarChar, 6);
        prm.Value = pocattach.FileExtn;
        // File Size
        prm = com.Parameters.Add("@Size", SqlDbType.NVarChar, 50);
        prm.Value = pocattach.Size;

        // Count
        prm = com.Parameters.Add("@Cnt", SqlDbType.Int);
        prm.Value = pocattach.Cnt;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;

        Hashtable ht = new Hashtable();
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
            ht.Add("Result", result);
            if (result == 1)
            {
                ht.Add("AttachID", com.Parameters["@AttachID"].Value.ToString());
            }

        }
        finally
        {
            con.Close();
        }
        return ht;
    }
    public static int DeletePOAttach(string attachId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM PO_Attachment WHERE AttachID=@attachId;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@attachId";
        dbParam.Value = attachId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        //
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

    public static int UpdatePOStatus(string POId,string status)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE  POHeader SET POStatus='" + status + "',approvedOn=getdate() WHERE POID=@POId;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@POId";
        dbParam.Value = POId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        //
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
}
