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

/// <summary>
/// Summary description for CreateSystem
/// </summary>
public class CreateSystem
{
    #region CreateSystem Properties
    public string SystemID { get; set; }
    public string SystemName { get; set; }
    public int SystemType { get; set; }
    public string TypeDesc { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public int StoreID { get; set; }
    public string StoreName { get; set; }
    public char TransMode { get; set; }
    public int SystemStatus { get; set; }
    public string StrMsg { get; set; }
    public string Success { get; set; }
    public int TransBy { get; set; }
    #endregion
    public CreateSystem()
	{
		//
		// TODO: Add constructor logic here
		//
        SystemID = string.Empty;
        SystemName = string.Empty;
        SystemType = 0;
        TypeDesc = string.Empty;
        LocID = 0;
        StoreID = 0;
        StoreName = string.Empty;
        TransMode = 'I';
        LocName = string.Empty;
        SystemStatus = 1;
        StrMsg = string.Empty;
        TransBy = 0;
	}
    public CreateSystem(string sid,string snm,int stid,string stdes,int lcid, string lcnm,int store,string storenm,int status)
    {
        SystemID = sid;
        SystemName = snm;
        SystemType = stid;
        TypeDesc = stdes;
        LocID = lcid;
        LocName = lcnm;
        StoreID = store;
        StoreName = storenm;
        SystemStatus = status;
    }
}
public class SysCreateLine1
{
    #region SysCreateLine1 Properties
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
    public int TransBy { get; set; }
    #endregion
    public SysCreateLine1()
    {
        SysHwID=0;
        SystemID=string.Empty;
        ItemCode=string.Empty;
        ItemName=string.Empty;
        ItemGroup=string.Empty;
        Quantity=0;
        AvailQty=0;
        LocID=0;
        LocName=string.Empty;
        StoreID=0;
        StoreTo = 0;
        StoreName=string.Empty;
        ManageSerialStatus=false;
        SerialNum=string.Empty;
        SerialNum=string.Empty;
        MfrDate=string.Empty;
        ExpireDate=string.Empty;
        MfrWarantyStartDt=string.Empty;
        MfrWarantyEndDt=string.Empty;
        Manufacturer=string.Empty;
        MakeType=string.Empty;
        PurchaseDate=string.Empty;
        ScanDoc=string.Empty;
        InvNo=string.Empty;
        invdate=string.Empty;
        remarks=string.Empty;
        ItemStatus=string.Empty;
        TransMode = 'I';
        TransBy = 0;
    }
    public SysCreateLine1(string itmcode, string itmname, string itmgrp)
    {
        ItemCode = itmcode;
        ItemName = itmname;
        ItemGroup = itmgrp;
    }
}
public class SysCreateLine2
{
    #region SysCreateLine2 Properties
    public int SysSwID { get; set; }
    public string SystemID { get; set; }
    public int ProdID { get; set; }
    public string ProdName { get; set; }
    public string Version { get; set; }
    public string SwType { get; set; }
    public int TransBy { get; set; }
    #endregion
    public SysCreateLine2()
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