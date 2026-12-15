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
using System.Collections.Generic;
using System.Collections;
using System.Data.SqlClient;

/// <summary>
/// Summary description for InventoryTransferDB
/// </summary>
public class InventoryTransferDB
{
	public InventoryTransferDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static System.Data.DataSet GetInventoryDetails(string ItmCode, int lcid,int stid,string invtype)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString=string.Empty;
        if (invtype == "Inventory")
        {
            if (ItmCode != string.Empty && lcid != 0 && stid != 0)
            {
                queryString = "SELECT InventoryNo,ItemCode,ItemName,ItemGroup,ISNULL(ItemStatus,0) as ItemStatus,ManageBySerNo,Quantity"
                                + " FROM [Inventory] WHERE ItemCode=@ItmCode AND LocID=@lcid AND StoreID=@stid;";
                
                
                queryString += "SELECT R.InvSerialID, R.SerialNum as SerialNum1"
                               + " FROM InventorySerial R where (R.ItemCode=@ItmCode) and (R.SerialCheck =0 OR R.SerialCheck is null) and InventoryNo=(select InventoryNo from Inventory where ItemCode=@ItmCode AND LocID=@lcid AND StoreID=@stid)"; //R.InvSerialID NOT IN(select InvSerialID from InvTransferSerial where R.ItemCode=@ItmCode)";

            }
        }


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        //if (ItmCode != string.Empty)
        //{
            dbParam.ParameterName = "@ItmCode";
            dbParam.Value = ItmCode;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        //}
        if (lcid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lcid";
            dbParam.Value = lcid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }
        if(stid!=0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@stid";
            dbParam.Value = stid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static int AddUpdateInventoryTransfer(InventoryTransfer objInvTrsn, InventoryTransferSerial[] objInvTransSerial)
    {
        bool itemSuccess = false;
        string strSuccess = string.Empty;
        string strSuccess1 = string.Empty;
        int result = 0;
        int m_invtrn = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_INVENTORYTRANSFER", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;

        //-----------------
        SqlParameter prm = com.Parameters.Add("@InvTransID", SqlDbType.Int);
        prm.Value = objInvTrsn.InvTransID;
        prm.Direction = ParameterDirection.InputOutput;

        //-----------------
        prm = com.Parameters.Add("@InventoryNo", SqlDbType.Int);
        prm.Value = objInvTrsn.InventoryNo;
        prm.Direction = ParameterDirection.InputOutput;

        //-----------------
        prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
        prm.Value = objInvTrsn.ItemCode;

        //-----------------
        prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
        prm.Value = objInvTrsn.ItemName;

        //-----------------
        prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
        prm.Value = objInvTrsn.ItemGroup;

        //-----------------
        prm = com.Parameters.Add("@ManageBySerNo", SqlDbType.Bit);
        prm.Value = objInvTrsn.ManageBySerNo;

        //-----------------
        prm = com.Parameters.Add("@FromLocID", SqlDbType.Int);
        prm.Value = objInvTrsn.FromLocID;

        //-----------------
        prm = com.Parameters.Add("@FromStoreID", SqlDbType.Int);
        prm.Value = objInvTrsn.FromStoreID;

        //-----------------
        prm = com.Parameters.Add("@ToLocID", SqlDbType.Int);
        prm.Value = objInvTrsn.ToLocID;

        //-----------------
        prm = com.Parameters.Add("@ToStoreID", SqlDbType.Int);
        prm.Value = objInvTrsn.ToStoreID;

        //-----------------
        prm = com.Parameters.Add("@TransferQty", SqlDbType.Int);
        prm.Value = objInvTrsn.TransferQty;

        //-----------------
        //prm = com.Parameters.Add("@ItemStatus", SqlDbType.VarChar, 20);
        //if (objInvTrsn.ItemStatus != string.Empty)
        //    prm.Value = objInvTrsn.ItemStatus;
        //else
        //    prm.Value = System.Data.SqlTypes.SqlString.Null;

        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objInvTrsn.TransBy;

        //------------------
        prm = com.Parameters.Add("@Success", SqlDbType.Int);
        prm.Direction = ParameterDirection.Output;

        try
        {

            com.ExecuteNonQuery();
            objInvTrsn.Success = com.Parameters["@Success"].Value.ToString();
            objInvTrsn.InventoryNo = Convert.ToInt32(com.Parameters["@InventoryNo"].Value.ToString());
            if (objInvTrsn.Success == "1")
            {
                m_invtrn = Convert.ToInt32(com.Parameters["@InvTransID"].Value.ToString());
                //------------ Inventory Transfer Child Level Details----------
                for (int i = 0; i < objInvTransSerial.Length; i++)
                {
                    com = new SqlCommand("ADD_UPDATE_INVTRANSSERIAL", con, InvTransaction);
                    com.CommandType = CommandType.StoredProcedure;

                    //-----------------
                    prm = com.Parameters.Add("@ItmTransSerialID", SqlDbType.Int);
                    prm.Value = objInvTransSerial[i].ItmTransSerialID;

                    //-----------------
                    prm = com.Parameters.Add("@InvTransID", SqlDbType.Int);
                    prm.Value = m_invtrn;

                    //-----------------
                    prm = com.Parameters.Add("@InvSerialID", SqlDbType.Int);
                    prm.Value = objInvTransSerial[i].InvSerialID;

                    //-----------------
                    prm = com.Parameters.Add("@InvNo", SqlDbType.Int);
                    prm.Value = objInvTrsn.InventoryNo;

                    //-----------------
                    prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                    prm.Value = objInvTransSerial[i].ItemCode;

                    //-----------------
                    prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                    if (objInvTransSerial[i].SerialNum == string.Empty)
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    else
                        prm.Value = objInvTransSerial[i].SerialNum;

                    //-----------------
                    //prm = com.Parameters.Add("@ItemStatus", SqlDbType.VarChar, 20);
                    //prm.Value = System.Data.SqlTypes.SqlString.Null;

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
                    objInvTrsn.StrMsg = "Inventory Transfered Successfully";
                    result = 1;
                    InvTransaction.Commit();
                }
                else
                {
                    if (strSuccess == "2")
                    {
                        objInvTrsn.StrMsg = "ItemCode Already Exists!";
                    }
                    else if (strSuccess == "0")
                    {
                        objInvTrsn.StrMsg = "GRPO not added/updated";
                    }
                    InvTransaction.Rollback();
                    result = 0;
                }
            }
            else if (objInvTrsn.Success == "2")
            {
                objInvTrsn.StrMsg = "There is no Quantity to Transfer !";
                result = 0;
                InvTransaction.Rollback();
            }
            else if (objInvTrsn.Success == "3")
            {
                objInvTrsn.StrMsg = "Transfered Quantity can not be greater than total quantity ";
                result = 0;
                InvTransaction.Rollback();
            }
            else
            {
                objInvTrsn.StrMsg = "GRPO not added/updated";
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

    public static int AddUpdateGRPOTransfer(GRPOTransfer objGrpoTrsn, GRPOInventorySerial[] objGrpoInvSerial)
    {
        bool itemSuccess = false;
        string strSuccess = string.Empty;
        string strSuccess1 = string.Empty;
        int result = 0;
        int m_invtrn = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_GRPOTRANSFER", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;

        //-----------------
         SqlParameter prm = com.Parameters.Add("@InventoryNo", SqlDbType.Int);
        prm.Value = objGrpoTrsn.InventoryNo;
        prm.Direction = ParameterDirection.InputOutput;

        //-----------------
        prm = com.Parameters.Add("@GRPONo", SqlDbType.Int);
        prm.Value = objGrpoTrsn.GRPONo;

        //-----------------
        prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
        prm.Value = objGrpoTrsn.ItemCode;

        //-----------------
        prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
        prm.Value = objGrpoTrsn.ItemName;

        //-----------------
        prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
        prm.Value = objGrpoTrsn.ItemGroup;

        //-----------------
        prm = com.Parameters.Add("@ManageBySerNo", SqlDbType.Bit);
        prm.Value = objGrpoTrsn.ManageBySerNo;

        //-----------------
        prm = com.Parameters.Add("@TransferQty", SqlDbType.Int);
        prm.Value = objGrpoTrsn.TransferQty;

        //-----------------
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = objGrpoTrsn.LocID;

        //-----------------
        prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
        prm.Value = objGrpoTrsn.StoreID;

        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objGrpoTrsn.TransBy;

        //------------------
        prm = com.Parameters.Add("@Success", SqlDbType.Int);
        prm.Direction = ParameterDirection.Output;

        try
        {
            com.ExecuteNonQuery();
            objGrpoTrsn.Success = com.Parameters["@Success"].Value.ToString();
        
        
        if (objGrpoTrsn.Success == "1")
        {
            m_invtrn = Convert.ToInt32(com.Parameters["@InventoryNo"].Value.ToString());
            //------------ Inventory Transfer Child Level Details----------
            for (int i = 0; i < objGrpoInvSerial.Length; i++)
            {
                com = new SqlCommand("ADD_UPDATE_GRPOINVSERIAL", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@InventoryNo", SqlDbType.Int);
                prm.Value = m_invtrn;

                //-----------------
                prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                prm.Value = objGrpoInvSerial[i].ItemCode;

                //-----------------
                prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                if (objGrpoInvSerial[i].SerialNum == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].SerialNum;

                prm = com.Parameters.Add("@serialcheck", SqlDbType.Bit);
                prm.Value = objGrpoInvSerial[i].serialcheck;
                    //-----------------
                    prm = com.Parameters.Add("@MfrSerialNum", SqlDbType.VarChar, 50);
                if (objGrpoInvSerial[i].MfrSerialNum == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].MfrSerialNum;

                //-----------------
                prm = com.Parameters.Add("@MfrDate", SqlDbType.DateTime);
                if (objGrpoInvSerial[i].MfrDate != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpoInvSerial[i].MfrDate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                }


                //-----------------
                prm = com.Parameters.Add("@ExpireDate", SqlDbType.DateTime);
                if (objGrpoInvSerial[i].ExpireDate != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpoInvSerial[i].ExpireDate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                }


                //-----------------
                prm = com.Parameters.Add("@MfrWarantyStartDt", SqlDbType.DateTime);
                if (objGrpoInvSerial[i].MfrWarantyStartDt != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpoInvSerial[i].MfrWarantyStartDt);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                }


                //-----------------
                prm = com.Parameters.Add("@MfrWarantyEndDt", SqlDbType.DateTime);
                if (objGrpoInvSerial[i].MfrWarantyEndDt != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpoInvSerial[i].MfrWarantyEndDt);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                }

                //-----------------
                prm = com.Parameters.Add("@Manufacturer", SqlDbType.VarChar, 50);
                if (objGrpoInvSerial[i].Manufacturer == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].Manufacturer;

                //-----------------
                prm = com.Parameters.Add("@MakeType", SqlDbType.VarChar, 50);
                if (objGrpoInvSerial[i].MakeType == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].MakeType;

                //-----------------
                prm = com.Parameters.Add("@PurchaseDate", SqlDbType.DateTime);
                if (objGrpoInvSerial[i].PurchaseDate != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpoInvSerial[i].PurchaseDate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                }

                //-----------------
                prm = com.Parameters.Add("@GRPONo", SqlDbType.Int);
                if (objGrpoInvSerial[i].GRPONo == 0)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].GRPONo;


                //-----------------
                prm = com.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 30);
                if (objGrpoInvSerial[i].InvoiceNo == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].InvoiceNo;

                //-----------------
                prm = com.Parameters.Add("@ModelNo", SqlDbType.VarChar, 30);
                if (objGrpoInvSerial[i].ModelNo == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].ModelNo;

                //-----------------
                prm = com.Parameters.Add("@ConfigDetail", SqlDbType.VarChar, 30);
                if (objGrpoInvSerial[i].ConfigDetail == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].ConfigDetail;


                //-----------------
                prm = com.Parameters.Add("@Invoicedate", SqlDbType.DateTime);
                if (objGrpoInvSerial[i].Invoicedate != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(objGrpoInvSerial[i].Invoicedate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                }


                //-----------------
                prm = com.Parameters.Add("@Remarks", SqlDbType.VarChar, 250);
                if (objGrpoInvSerial[i].Remarks == string.Empty)
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                else
                    prm.Value = objGrpoInvSerial[i].Remarks;


                //------------------
                prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                prm.Value = objGrpoInvSerial[i].TransBy;

                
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
                objGrpoTrsn.StrMsg = "GRPO Transfered Successfully";
                result = 1;
                InvTransaction.Commit();
            }
            else
            {
                if (strSuccess == "2")
                {
                    objGrpoTrsn.StrMsg = "Serial Number Already Exists!";
                }
                else if (strSuccess == "0")
                {
                    objGrpoTrsn.StrMsg = "GRPO not Transfered";
                }
                InvTransaction.Rollback();
                result = 0;
            }
        }
        else if (objGrpoTrsn.Success == "2")
        {
            objGrpoTrsn.StrMsg = "There is no Quantity to Transfer !";
            result = 0;
            InvTransaction.Rollback();
        }
        else if (objGrpoTrsn.Success == "3")
        {
            objGrpoTrsn.StrMsg = "Transfered Quantity can not be greater than total quantity ";
            result = 0;
            InvTransaction.Rollback();
        }
        else
        {
            objGrpoTrsn.StrMsg = "GRPO not added/updated";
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
