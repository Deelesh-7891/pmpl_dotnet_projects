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
using System.Collections.Generic;
using System.Collections;
using System.Text;

/// <summary>
/// Summary description for GRPODB
/// </summary>
public class GRPODB
{
	public GRPODB()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public static System.Data.DataSet GetGRPOList(StringBuilder sbCriteria)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT GP.GRPONo,GP.VendorCode,GP.VendorName,GP.CreatedON,GP.LocID,GP.GRPOStatus,LM.LocName From GRPOHeader GP INNER JOIN LocationMaster LM ON GP.LocID=LM.LocID";
        
        if (sbCriteria.ToString() != string.Empty)
            queryString += sbCriteria.ToString();

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetGRPONO()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT IDENT_CURRENT ('GRPOHeader')+ 1 AS GRPONO;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetVendorData(string vcode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (vcode!=string.Empty)
             queryString = "SELECT DISTINCT VendID,VendCode,VendName,Address,"
                            + "ContPerson1,Mobile1,EmailID1 FROM [VendorMaster] WHERE Status=1 AND VendCode=@vcode";
        else
             queryString = "SELECT DISTINCT VendID,VendCode,VendName,Address,"
                            + "ContPerson1,Mobile1,EmailID1 FROM [VendorMaster] WHERE Status=1 ORDER BY VendCode";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (vcode != string.Empty)
        {
            dbParam.ParameterName = "@vcode";
            dbParam.Value = vcode;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetPODetails(string pono)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString=string.Empty;

        if (pono != string.Empty)
        {
            //queryString = "SELECT PoID, PoNo, VendRefNo,Convert(varchar,PostingDate,103) AS PostingDate,Convert(varchar,DeliveryDate,103) AS DeliveryDate,Convert(varchar,DocDate,103) AS DocDate,Buyer,Remarks,LocID,POStatus FROM POHeader WHERE PoNo=@pono AND Status=1;";
            queryString = "SELECT '0' GRPOLineId,PONo as RefPONo,ItemCode,ItemName,ItemGroup,Quantity,StoreID FROM POLine WHERE PONo=@pono;";
            queryString += " select PH.locid,PH.POStatus,PH.Remarks,PH.VendRefNO,UM.FullName from poheader PH inner  join Vw_UserDetails UM  ON PH.Buyer=UM.UserID where PONo=@pono";
        }        

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (pono != string.Empty)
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
    public static System.Data.DataSet ViewPODetails(int pono)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;

        if (pono != 0)
        {
            queryString = "SELECT GP.GRPONo,GP.VendorCode,GP.VendorName,GP.ContactPerson,GP.VendRefNo,Convert(varchar,GP.PostingDate,103) As PostingDate,Convert(varchar,GP.DeliveryDate,103) As DeliveryDate,"
                        + "Convert(varchar,GP.DocDate,103) As DocDate,GP.Buyer,GP.Remarks,GP.LocID,GP.GRPOStatus,VN.Mobile1,VN.EmailID1,LM.LocName FROM GRPOHeader GP INNER JOIN VendorMaster VN on GP.VendorCode=VN.VendCode INNER JOIN LocationMaster LM on GP.LocID=LM.LocID WHERE GP.GRPONo=@pono;";
            queryString += " SELECT GRPOLineId,GRPONo,RefPONo,ItemCode,ItemName,ItemGroup,Quantity,StoreName FROM GRPOLine INNER JOIN StoreMaster on GRPOLine.StoreID=StoreMaster.StoreID WHERE GRPONo=@pono;";
            queryString += "SELECT attachid,attachname,[filename],[size],'U' AS Status from GRPO_Attachment where  GRPONo=@pono ";
        }
       
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (pono != 0)
        {
            dbParam.ParameterName = "@pono";
            dbParam.Value = pono;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static Hashtable AddUpdateGRPO(GRPO objGrpo,GRPOLine[] objGrpoLine)
    {
        bool itemSuccess = false;
        string strSuccess = string.Empty;
        string strSuccess1 = string.Empty;
        int result = 0;
        int m_grpono = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_GRPOHEADER", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;

        //-----------------
        SqlParameter prm = com.Parameters.Add("@GRPONo", SqlDbType.Int);
        prm.Value = objGrpo.GRPONo;
        prm.Direction = ParameterDirection.InputOutput;
                

        //-----------------
        prm = com.Parameters.Add("@VendorCode", SqlDbType.VarChar, 50);
        prm.Value = objGrpo.VendorCode;

        //-----------------
        prm = com.Parameters.Add("@VendorName", SqlDbType.VarChar, 100);
        prm.Value = objGrpo.VendorName;

        //-----------------
        prm = com.Parameters.Add("@ContactPerson", SqlDbType.VarChar, 50);
        if (objGrpo.ContactPerson != string.Empty)
            prm.Value = objGrpo.ContactPerson;
        else
            prm.Value = System.Data.SqlTypes.SqlString.Null;

        //-----------------
        prm = com.Parameters.Add("@VendRefNo", SqlDbType.VarChar, 50);
        if (objGrpo.VendRefNo != string.Empty)
            prm.Value = objGrpo.VendRefNo;
        else
            prm.Value = System.Data.SqlTypes.SqlString.Null;

        //-----------------
        prm = com.Parameters.Add("@PostingDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpo.PostingDate);

        //-----------------
        prm = com.Parameters.Add("@DeliveryDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpo.DeliveryDate);

        //-----------------
        prm = com.Parameters.Add("@DocDate", SqlDbType.DateTime);
         prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpo.DocDate);

        //-----------------
        prm = com.Parameters.Add("@Buyer", SqlDbType.VarChar, 50);
        if (objGrpo.Buyer != string.Empty)
            prm.Value = objGrpo.Buyer;
        else
            prm.Value = System.Data.SqlTypes.SqlString.Null;

        //-----------------
        prm = com.Parameters.Add("@Remarks", SqlDbType.VarChar, 250);
        if (objGrpo.Remarks != string.Empty)
            prm.Value = objGrpo.Remarks;
        else
            prm.Value = System.Data.SqlTypes.SqlString.Null;

        //-----------------
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = objGrpo.LocID;

        //-----------------
        prm = com.Parameters.Add("@GRPOStatus", SqlDbType.VarChar, 20);
        prm.Value = objGrpo.GRPOStatus;

        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objGrpo.TransBy;

        //------------------
        prm = com.Parameters.Add("@Success", SqlDbType.Int);
        prm.Direction = ParameterDirection.Output;

        com.ExecuteNonQuery();
        objGrpo.Success = com.Parameters["@Success"].Value.ToString();

        if (objGrpo.Success == "1")
        {
            m_grpono = Convert.ToInt32(com.Parameters["@GRPONo"].Value.ToString());
            //------------ GRPO Line Level Details----------
            for (int i = 0; i < objGrpoLine.Length; i++)
            {
                com = new SqlCommand("ADD_UPDATE_GRPOLINE", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@GRPOLineId", SqlDbType.Int);
                prm.Value = objGrpoLine[i].GRPOLineId;

                //-----------------
                prm = com.Parameters.Add("@GRPONo", SqlDbType.Int);
                prm.Value = m_grpono;

                //-----------------
                prm = com.Parameters.Add("@RefPONo", SqlDbType.VarChar,30);
                if (objGrpoLine[i].RefPONo == "0")
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoLine[i].RefPONo;

                //-----------------
                prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                prm.Value = objGrpoLine[i].ItemCode;

                //-----------------
                prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
                prm.Value = objGrpoLine[i].ItemName;

                //-----------------
                prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
                prm.Value = objGrpoLine[i].ItemGroup;

                //-----------------
                prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
                prm.Value = objGrpoLine[i].Quantity;

                //-----------------
                prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
                prm.Value = objGrpoLine[i].StoreID;

                //------------------
                prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                prm.Value = objGrpoLine[i].TransBy;

                //------------------
                prm = com.Parameters.Add("@Success", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();

                if (strSuccess == "1")
                {
                    itemSuccess = true;
                }
                else if (strSuccess == "2")
                {
                    itemSuccess = false;
                    break;
                }
                else if (strSuccess == "0")
                {
                    itemSuccess = false;
                    break;
                }                
            }
            if (itemSuccess)
            {
                objGrpo.StrMsg = "GRPO added/updated Successfully";
                result = 1;
                InvTransaction.Commit();
            }
            else
            {
                if (strSuccess == "2")
                {
                    objGrpo.StrMsg = "ItemCode Already Exists!";
                    result = 2;
                }
                //else if (strSuccess == "3")
                //{
                //    objGrpo.StrMsg = "Inventory Serial Already Exists!";
                //}
                else if (strSuccess == "0")
                {
                    objGrpo.StrMsg = "GRPO not added/updated";
                    result = 0;
                }
                InvTransaction.Rollback();
                
            }
        }
        else
        {
            objGrpo.StrMsg = "GRPO not added/updated";
            result = 0;
            InvTransaction.Rollback();
        }
        con.Close();
        Hashtable ht = new Hashtable();
        ht.Add("result", result);
        ht.Add("grpono", m_grpono);
        return ht;

    }

    public static Hashtable AddUpdateGRPOAttach(GRPOAttachment grpoattach)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_GRPOAttachFile", con);
        com.CommandType = CommandType.StoredProcedure;
        // AttachID
        SqlParameter prm = com.Parameters.Add("@AttachID", SqlDbType.NVarChar, 30);
        prm.Value = grpoattach.AttachID;
        prm.Direction = ParameterDirection.InputOutput;
        // GRPONO
        prm = com.Parameters.Add("@GRPONO", SqlDbType.Int);
        prm.Value = grpoattach.GRPONO;
        // File Name
        prm = com.Parameters.Add("@FileName", SqlDbType.NVarChar, 100);
        prm.Value = grpoattach.FileName;
        // File Extn
        prm = com.Parameters.Add("@FileExtn", SqlDbType.NVarChar, 6);
        prm.Value = grpoattach.FileExtn;
        // File Size
        prm = com.Parameters.Add("@Size", SqlDbType.NVarChar, 50);
        prm.Value = grpoattach.Size;

        // Count
        prm = com.Parameters.Add("@Cnt", SqlDbType.Int);
        prm.Value = grpoattach.Cnt;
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
    public static int DeletegrpoAttach(string attachId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM GRPO_Attachment WHERE AttachID=@attachId;";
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
}
