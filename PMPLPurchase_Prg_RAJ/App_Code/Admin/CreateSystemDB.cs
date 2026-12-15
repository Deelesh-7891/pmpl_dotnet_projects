using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for CreateSystemDB
/// </summary>
public class CreateSystemDB
{
	public CreateSystemDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static System.Data.DataSet GetSystemList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType,SC.SystemStatus, SC.LocID,LC.LocName, ST.TypeDesc"
        //                    + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC.LocID INNER JOIN"
        //                    + " dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID";

        string queryString = "SELECT DISTINCT SC.SystemID, SC.SystemName, SC.SystemType,SC.SystemStatus,"
                            + " SC.LocID,LC.LocName, ST.TypeDesc, SC1.StoreTo,S.StoreName"
                            + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SysCreateLine1 SC1 ON SC.SystemID=SC1.SystemID"
                            + " INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC.LocID "
                            + " INNER JOIN dbo.StoreMaster S ON LC.LocID=S.LocID and SC1.StoreTo=S.StoreID"
                            + " INNER JOIN  dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID";

        //string queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType,SC.SystemStatus, SC.LocID,LC.LocName, ST.TypeDesc, SC1.StoreTo"
        //                    + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SysCreateLine1 SC1 ON SC.SystemID=SC1.SystemID INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC.LocID INNER JOIN"
        //                    + " dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetCreateSystemData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType, SC.LocID,LC.LocName, ST.TypeDesc"
                            + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC INNER JOIN"
                            + " dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetCreateSystemData(string SysID, int lc,int st)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString=string.Empty;

        if (SysID != string.Empty)
        {
            queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType, SC.LocID,LC.LocName, ST.TypeDesc"
                            + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC.LocID INNER JOIN"
                            + " dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID WHERE (SC.SystemID=@SysID and SC.LocID=@lc);";
            queryString += " SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,H.Quantity as UsedQuantity,I.Quantity as AvailQty,H.ItemGroup,H.StoreID,H.StoreTo,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.SerialNum,H.MfrSerialNum,Convert(varchar,H.MfrDate,103) AS MfrDate,Convert(varchar,H.ExpireDate,103) AS ExpireDate,Convert(varchar,H.MfrWarantyStartDt,103) AS MfrWarantyStartDt,Convert(varchar,H.MfrWarantyEndDt,103) AS MfrWarantyEndDt,H.Manufacturer,H.MakeType,Convert(varchar,H.PrurchaseDate,103) AS PurchaseDate,H.InvNo as InvoiceNo,Convert(varchar,H.invdate,103) AS Invoicedate,H.remarks as Remarks  FROM SysCreateLine1 H INNER JOIN StoreMaster S ON H.StoreID=S.StoreID INNER JOIN Inventory I ON H.ItemCode=I.ItemCode WHERE (H.SystemID=@SysID and I.StoreID=@st and I.LocID=@lc);";
            queryString += " SELECT SysSwID,SystemID,ProdID,ProdName,Version,SwType FROM [SysCreateLine2] WHERE SystemID=@SysID ORDER BY ProdName";
        }
        //else
        //    queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType, SC.LocID,LC.LocName, ST.TypeDesc"
        //                    + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC INNER JOIN"
        //                    + " dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (SysID != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@SysID";
            dbParam.Value = SysID;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);


            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lc";
            dbParam.Value = lc;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);

            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@st";
            dbParam.Value = st;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);


        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetQuantity(string ItmCode, int lcid, int stid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT Quantity,InventoryNo FROM [Inventory] WHERE Status=1 and ItemCode=@ItmCode";
        if (lcid > 0)
        {
            queryString += " and LocID=@lcid";
        }
        if (stid > 0)
        {
            queryString += " and StoreID=@stid";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@ItmCode";
        dbParam.Value = ItmCode;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        if (lcid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lcid";
            dbParam.Value = lcid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }
        if (stid != 0)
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

    public static System.Data.DataSet GetDetailsSerialwise(string ItmCode, string Srno)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT MfrSerialNum,Convert(varchar,MfrDate,103) AS MfrDate,Convert(varchar,ExpireDate,103) AS ExpireDate, "
                    + " Convert(varchar,MfrWarantyStartDt,103) AS MfrWarantyStartDt,Convert(varchar,MfrWarantyEndDt,103) AS MfrWarantyEndDt, "
                    + " Manufacturer,MakeType,Convert(varchar,PurchaseDate,103) AS PurchaseDate ,InvoiceNo,Convert(varchar,Invoicedate,103) AS Invoicedate,Remarks FROM [InventorySerial] WHERE Status=1 and ItemCode=@ItmCode";

        if (Srno != string.Empty)
        {
            queryString += " and SerialNum=@Srno";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@ItmCode";
        dbParam.Value = ItmCode;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        if (Srno != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@Srno";
            dbParam.Value = Srno;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetDetailsWithoutSerialwise(string ItmCode, int inventoryno)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT MfrSerialNum,Convert(varchar,MfrDate,103) AS MfrDate,Convert(varchar,ExpireDate,103) AS ExpireDate, "
                    + " Convert(varchar,MfrWarantyStartDt,103) AS MfrWarantyStartDt,Convert(varchar,MfrWarantyEndDt,103) AS MfrWarantyEndDt, "
                    + " Manufacturer,MakeType,Convert(varchar,PurchaseDate,103) AS PurchaseDate ,InvoiceNo,Convert(varchar,Invoicedate,103) AS Invoicedate,Remarks FROM [InventorySerial] WHERE Status=1 and ItemCode=@ItmCode";

        if (inventoryno > 0)
        {
            queryString += " and InventoryNo=@inventoryno";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@ItmCode";
        dbParam.Value = ItmCode;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        if (inventoryno > 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@inventoryno";
            dbParam.Value = inventoryno;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetItemDetails(int lcid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,IG.ItemGrpName,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode WHERE I.Status=1 ORDER BY I.ItemName;";
        string queryString = "SELECT ItemCode,ItemName,ItemGroup,case ManageBySerNo when 1 then 'yes' else 'no' end as ManageBySerNo ,"
                            +" Quantity as AvailQty,Status FROM [Inventory]  WHERE Status=1 and LocID=@lcid ORDER BY ItemName;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@lcid";
        dbParam.Value = lcid;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetSoftwareDetails()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT ProdID,ProdName,Version,SwType FROM [SwAssetMaster] WHERE Status=1 ORDER BY ProdName";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }   
    public static int AddUpdateCreateSystem(CreateSystem objsystem, SysCreateLine1[] objLine1,SysCreateLine2[] objLine2)
    {
        bool itemSuccess = false;
        string strSuccess=string.Empty;
        string strSuccess1 = string.Empty;
        string tempcode=string.Empty;
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_SYSTEM", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;
        // System ID
        SqlParameter prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar,30);
        prm.Value = objsystem.SystemID;
        //System Name
        prm = com.Parameters.Add("@SystemName", SqlDbType.VarChar, 50);
        prm.Value = objsystem.SystemName;
        // SystemType
        prm = com.Parameters.Add("@SystemType", SqlDbType.Int);
        prm.Value = objsystem.SystemType;
        //LocID
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = objsystem.LocID;
        //Trans Mode
        prm = com.Parameters.Add("@TransMode", SqlDbType.Char);
        prm.Value = objsystem.TransMode;
        //TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objsystem.TransBy;
        //Success
        prm = com.Parameters.Add("@Success", SqlDbType.Int);
        prm.Direction = ParameterDirection.Output;
        try
        {
            com.ExecuteNonQuery();
            objsystem.Success = com.Parameters["@Success"].Value.ToString();

            if (objsystem.Success == "2")
            {
                objsystem.StrMsg = "SystemID already exists";
                result = 0;
            }
            else if (objsystem.Success == "3")
            {
                objsystem.StrMsg = "System Name already exists for the given Location";
                result = 0;
            }
            else if (objsystem.Success == "1")
            {
                //------------ Hardware Details----------
                for (int i = 0; i < objLine1.Length; i++)
                {
                    
                    com = new SqlCommand("ADD_UPDATE_HARDWARE_DETAILS", con, InvTransaction);
                    com.CommandType = CommandType.StoredProcedure;

                    // System HwID 
                    prm = com.Parameters.Add("@SysHwID", SqlDbType.Int);
                    prm.Value = objLine1[i].SysHwID;
                    // SystemID
                    prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                    prm.Value = objLine1[i].SystemID;
                    // Item Code
                    prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                    prm.Value = objLine1[i].ItemCode;
                    tempcode = objLine1[i].ItemCode;
                    // Item Name
                    prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
                    prm.Value = objLine1[i].ItemName;
                    // Item Group
                    prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
                    prm.Value = objLine1[i].ItemGroup;
                    // Manage Serial Status
                    prm = com.Parameters.Add("@ManageSerialStatus", SqlDbType.Bit);
                    prm.Value = objLine1[i].ManageSerialStatus;
                    // StoreID
                    prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
                    prm.Value = objLine1[i].StoreID;
                    // StoreTo
                    prm = com.Parameters.Add("@StoreTo", SqlDbType.Int);
                    prm.Value = objLine1[i].StoreTo;
                    // LocID
                    prm = com.Parameters.Add("@LocID", SqlDbType.Int);
                    prm.Value = objsystem.LocID;
                    // Quantity
                    prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
                    prm.Value = objLine1[i].Quantity;
                    // SerialNum
                    prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                    if (objLine1[i].SerialNum != string.Empty)
                    {
                        prm.Value = objLine1[i].SerialNum;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    // MfrSerialNum
                    prm = com.Parameters.Add("@MfrSerialNum", SqlDbType.VarChar, 50);
                    if (objLine1[i].MfrSerialNum != string.Empty)
                    {
                        prm.Value = objLine1[i].MfrSerialNum;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    // MfrDate
                    prm = com.Parameters.Add("@MfrDate", SqlDbType.DateTime);
                    if (objLine1[i].MfrDate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].MfrDate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }
                    // ExpireDate
                    prm = com.Parameters.Add("@ExpireDate", SqlDbType.DateTime);
                    if (objLine1[i].ExpireDate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].ExpireDate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    // MfrWarantyStartDt
                    prm = com.Parameters.Add("@MfrWarantyStartDt", SqlDbType.DateTime);
                    if (objLine1[i].MfrWarantyStartDt != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].MfrWarantyStartDt);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    // MfrWarantyEndDt
                    prm = com.Parameters.Add("@MfrWarantyEndDt", SqlDbType.DateTime);
                    if (objLine1[i].MfrWarantyEndDt != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].MfrWarantyEndDt);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    // Manufacturer
                    prm = com.Parameters.Add("@Manufacturer", SqlDbType.VarChar, 50);
                    if (objLine1[i].Manufacturer != string.Empty)
                    {
                        prm.Value = objLine1[i].Manufacturer;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    // MakeType
                    prm = com.Parameters.Add("@MakeType", SqlDbType.VarChar, 50);
                    if (objLine1[i].MakeType != string.Empty)
                    {
                        prm.Value = objLine1[i].MakeType;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    // PrurchaseDate
                    prm = com.Parameters.Add("@PrurchaseDate", SqlDbType.DateTime);
                    if (objLine1[i].PurchaseDate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].PurchaseDate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    // InvNo
                    prm = com.Parameters.Add("@InvNo", SqlDbType.VarChar, 10);
                    if (objLine1[i].InvNo != string.Empty)
                    {
                        prm.Value = objLine1[i].InvNo;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    // invdate
                    prm = com.Parameters.Add("@invdate", SqlDbType.DateTime);
                    if (objLine1[i].invdate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].invdate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    // remarks
                    prm = com.Parameters.Add("@remarks", SqlDbType.VarChar, 200);
                    if (objLine1[i].remarks != string.Empty)
                    {
                        prm.Value = objLine1[i].remarks;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }


                    // TransBy
                    prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                    prm.Value = objLine1[i].TransBy;

                    // Success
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
                    //-------- Software Details--------------
                    for (int i = 0; i < objLine2.Length; i++)
                    {
                        com = new SqlCommand("ADD_UPDATE_SOFTWARE_DETAILS", con, InvTransaction);
                        com.CommandType = CommandType.StoredProcedure;

                        // System SwID
                        prm = com.Parameters.Add("@SysSwID", SqlDbType.Int);
                        prm.Value = objLine2[i].SysSwID;

                        //-----------------
                        prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                        prm.Value = objLine2[i].SystemID;

                        // Product ID
                        prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
                        prm.Value = objLine2[i].ProdID;

                        // Product Name
                        prm = com.Parameters.Add("@ProdName", SqlDbType.NVarChar, 50);
                        prm.Value = objLine2[i].ProdName;

                        // Version
                        prm = com.Parameters.Add("@Version", SqlDbType.NVarChar, 10);
                        prm.Value = objLine2[i].Version;

                        // SwType
                        prm = com.Parameters.Add("@SwType", SqlDbType.NVarChar, 10);
                        prm.Value = objLine2[i].SwType;

                        // TransBy
                        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                        prm.Value = objLine2[i].TransBy;

                        // Success
                        prm = com.Parameters.Add("@Success", SqlDbType.Int);
                        prm.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();
                        strSuccess1 = com.Parameters["@Success"].Value.ToString();

                        if (strSuccess1 == "1")
                        {
                            itemSuccess = true;
                        }
                        else if (strSuccess1 == "2")
                        {
                            itemSuccess = false;
                            break;
                        }
                        else if (strSuccess1 == "0")
                        {
                            itemSuccess = false;
                            break;
                        }
                    }
                    if (itemSuccess)
                    {
                        objsystem.StrMsg = "System added/updated Successfully";
                        result = 1;
                        InvTransaction.Commit();
                    }
                    else
                    {
                        if (strSuccess1 == "2")
                        {
                            objsystem.StrMsg = "ProdID Already Exist for the given system!";
                            result = 0;
                        }
                        else if (strSuccess1 == "0")
                        {
                            objsystem.StrMsg = "System not added/updated, Problems in Software Details!";
                            result = 0;
                        }
                        InvTransaction.Rollback();
                    }

                }
                else
                {
                    if (strSuccess == "2")
                    {
                        objsystem.StrMsg = "Serial Number in Hardware Already Exist for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "3")
                    {
                        objsystem.StrMsg = "System not added/updated, There is no Quantity Available for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "4")
                    {
                        objsystem.StrMsg = "System not added/updated, Transfered Quantity More than Available Quantity for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "0")
                    {
                        objsystem.StrMsg = "System not added/updated, Problems in Hardware Details!";
                        result = 0;
                    }
                    InvTransaction.Rollback();

                }
            }
            else
            {
                objsystem.StrMsg = "System not added/updated";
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
    public static int Delete_Hardware(int syshwid,string itemcode,string sysid,string serialnum,string mgbtsrno)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_HARDWARE", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@SysHwID", SqlDbType.Int);
        com.Parameters["@SysHwID"].Value = syshwid;
        // SystemID
        com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
        com.Parameters["@SystemID"].Value = sysid;
        //
        // ItemCode
        com.Parameters.Add("@ItemCode", SqlDbType.VarChar,20);
        com.Parameters["@ItemCode"].Value = itemcode;

        // SerialNum
        com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
        com.Parameters["@SerialNum"].Value = serialnum;

        // ManageBySrNo
        com.Parameters.Add("@ManageBySrNo", SqlDbType.VarChar,5);
        com.Parameters["@ManageBySrNo"].Value = mgbtsrno;
        // Success
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        int result = 0;
        if (con.State != ConnectionState.Open)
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
    
}
