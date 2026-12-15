using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for NewSystem
/// </summary>
public class NewSystem
{
    #region NewSystem Properties
    public string SystemID { get; set; }
    public string OldSysID { get; set; }
    public string SystemName { get; set; }
    public int SystemType { get; set; }
    public int RamId { get; set; }
    public int RAMDetail { get; set; }
    public string TypeDesc { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public int StoreID { get; set; }
    public string StoreName { get; set; }
    public char TransMode { get; set; }
    public int SystemStatus { get; set; }
    public string SystemConfig { get; set; }
    public string ReleaseDate { get; set; }
    public string AllocDate { get; set; }
    public int UserID { get; set; }
    public string RAM { get; set; }
    public string EmpName { get; set; }
    public int DeptID { get; set; }
    public string DeptName { get; set; }
    public string Processor { get; set; }
    public string HardDisk { get; set; }
    public string StrMsg { get; set; }
    public string Success { get; set; }
    public int TransBy { get; set; }
    #endregion
	public NewSystem()
	{
        SystemID = string.Empty;
        OldSysID = string.Empty;
        SystemName = string.Empty;
        SystemType = 0;
        TypeDesc = string.Empty;
        LocID = 0;
        StoreID = 0;
        StoreName = string.Empty;
        TransMode = 'I';
        LocName = string.Empty;
        SystemStatus = 1;
        SystemConfig = string.Empty;
        RAM = string.Empty;
        Processor = string.Empty;
        HardDisk = string.Empty;
        AllocDate = string.Empty;
        ReleaseDate = string.Empty;
        UserID = 0;
        EmpName = string.Empty;
        DeptID = 0;
        DeptName = string.Empty;
        StrMsg = string.Empty;
        TransBy = 0;
	}

    public NewSystem(string sysid,string sysname,int typeid,string systype,int locid,string locname,int storeid,string storename,int status)
    {
        SystemID = sysid;
        SystemName = sysname;
        SystemType = typeid;
        TypeDesc = systype;
        LocID = locid;
        LocName = locname;
        StoreID = storeid;
        StoreName = storename;
        SystemStatus = status;
    }
}

public class SysHardare
{
    #region SysHardare Properties
    public int SysHwID { get; set; }
    public string SystemID { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public string ItemGroup { get; set; }
    public int Quantity { get; set; }
    public int AvailQty { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public int StoreID { get; set; }
    public string StoreName { get; set; }
    public int StoreTo { get; set; }
    public bool ManageSerialStatus { get; set; }
    public string SerialNum { get; set; }
    public string MfrSerialNum { get; set; }
    public string MfrDate { get; set; }
    public string ExpireDate { get; set; }
    public string MfrWarantyStartDt { get; set; }
    public string MfrWarantyEndDt { get; set; }
    public string Manufacturer { get; set; }
    public string MakeType { get; set; }
    public string PurchaseDate { get; set; }
    public string ScanDoc { get; set; }
    public string InvNo { get; set; }
    public string invdate { get; set; }
    public string remarks { get; set; }
    public string ItemStatus { get; set; }
    public char TransMode { get; set; }
    public string ModelNo { get; set; }
    public string ConfigDetail { get; set; }
    public int TransBy { get; set; }
    #endregion
    public SysHardare()
    {
        SysHwID = 0;
        SystemID = string.Empty;
        ItemCode = string.Empty;
        ItemName = string.Empty;
        ItemGroup = string.Empty;
        Quantity = 0;
        AvailQty = 0;
        LocID = 0;
        LocName = string.Empty;
        StoreID = 0;
        StoreTo = 0;
        StoreName = string.Empty;
        ManageSerialStatus = false;
        SerialNum = string.Empty;
        SerialNum = string.Empty;
        MfrDate = string.Empty;
        ExpireDate = string.Empty;
        MfrWarantyStartDt = string.Empty;
        MfrWarantyEndDt = string.Empty;
        Manufacturer = string.Empty;
        MakeType = string.Empty;
        PurchaseDate = string.Empty;
        ScanDoc = string.Empty;
        InvNo = string.Empty;
        invdate = string.Empty;
        remarks = string.Empty;
        ItemStatus = string.Empty;
        TransMode = 'I';
        ModelNo = string.Empty;
        ConfigDetail = string.Empty;
        TransBy = 0;
    }
    public SysHardare(string itmcode, string itmname, string itmgrp)
    {
        ItemCode = itmcode;
        ItemName = itmname;
        ItemGroup = itmgrp;
    }
}

public class SysSoftware
{
    #region SysSoftware Properties
    public int SysSwID { get; set; }
    public string SystemID { get; set; }
    public int ProdID { get; set; }
    public string ProdName { get; set; }
    public string Version { get; set; }
    public string SwType { get; set; }
    public int TransBy { get; set; }
    #endregion
    public SysSoftware()
    {
        SysSwID = 0;
        SystemID = string.Empty;
        ProdID = 0;
        ProdName = string.Empty;
        Version = string.Empty;
        SwType = string.Empty;
        TransBy = 0;
    }
}
