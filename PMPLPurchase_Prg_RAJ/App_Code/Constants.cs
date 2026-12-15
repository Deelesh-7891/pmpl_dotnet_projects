using System;
using System.Configuration;

/// <summary>
/// Summary description for Constants
/// </summary>
public sealed class Constants
{
    // Connection string
    //public static string conString = ConfigurationManager.AppSettings["ConString"].ToString();
    public static string conString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
    // User Roles constants
    public static string roleAdmin = "ADM";
    public static string roleManager = "MGR";
    public static string roleSvcEngineer = "SER";
    public static string roleEmployee = "EMP";
    public static string rolePurchase = "PUR";
    // Request status
    public static string openStatus = "OPEN";
    public static string assignedStatus = "ASSIGNED";
    public static string pendingStatus = "PENDING";
    public static string respondedStatus = "RESPONDED";
    public static string resolvedStatus = "RESOLVED";
    public static string closedStatus = "CLOSED";
    // 
    public static string tblUser = "UserMaster";
    public static string tblDesignation = "DesignationMaster";
    public static string tblDepartment = "DepartmentMaster";
    public static string tblPlant = "PlantMaster";
    public static string tblLocation = "CompanyMaster";
    public static string tblProblemType = "ProblemTypeMaster";
    public static string tblRoleMaster = "RoleMaster";
    public static string tblItemGroup = "stock_category";
    public static string tblstock_master = "stock_master";
    public static string tblItemGroup1 = "DenominationMaster";
    public static string tblMode = "ModeMaster";
    public static string tblPriority = "PriorityMaster";
    public static string tblLevel = "LevelMaster";
    public static string tblStatus = "StatusMaster";
    public static string tblCategory = "CategoryMaster";
    public static string tblReqTemplate = "RequestTemplate";
    public static string tblSystemType = "SystemTypeMaster";
    public static string tblRamType = "RAMDetail";
    public static string tblItem = "stock_master";
    public static string tblStore = "StoreMaster";
    public static string tblsoftware = "swassetmaster";
    public static string tblEmployee = "UserMaster";
    public static string tblALocation = "stock_location";
    public static string tblPVender = "stock_vender";
   // public static string tblDenomination ="DenominationMaster";

    // Module Name Constant
    public static string MnAdmin = "Admin";
    public static string MnAssetManagement = "Asset Management";
    public static string MnUtility = "Utility";
    public static string MnKnowledegeBase = "Knowledege Base";
    public static string MnTicketing = "Ticketing";

    // Module Item Constant
    public static string MiCategory = "Category";
    public static string MiSubCategory = "SubCategory";
    public static string MiRequestItem = "RequestItem";
    public static string MiLevel = "Level";
    public static string MiMode = "Mode";
    public static string MiRequestStatus="RequestStatus";
    public static string MiPriority = "Priority";
    public static string MiProblemType = "ProblemType";
    public static string MiLocation = "Location";
    public static string MiPlant = "Plant";
    public static string MiDepartment = "Department";
    public static string MiHolidays = "Holidays";
    public static string MiWorkingHours = "WorkingHours";
    public static string MiDesignation = "Designation";
    public static string MiRole = "Role";
    public static string MiUser = "User";
    public static string MiCustomer = "Customer";
    public static string MiVendor = "Vendor";
    public static string MiSLAList = "SLAList";
    public static string MiSLADetail = "SLADetail";
    public static string MiItem = "Item";
    public static string MiItemGroup = "ItemGroup";
    public static string MiStore = "Store";
    public static string MiSystemType = "SystemType";
    public static string MiSystemAllocation = "SystemAllocation";
    public static string MiSystemList = "SystemList";
    public static string MiChangeHardware = "ChangeHardware";
    public static string MiNewSystem = "NewSystem";
    public static string MiImageUpload = "ImageUpload";
    public static string MiChangePassword = "ChangePassword";
    public static string MiViewPO = "ViewPO";
    public static string MiPO = "Purchase Order";
    public static string MiViewGRPPO = "View GRPO";
    public static string MiGRPPO = "Good Receipt Item";
    public static string MiViewInv = "View Inventory";
    public static string MiInvEntry = "Inventory Entry";
    public static string MiViewSwDetails = "View Software";
    public static string MiAddSwDetails = "Add Software";
    public static string MiNewSolution = "New Solution";
    public static string MiViewSolution = "View Solution";
    public static string MiViewRequest = "View Request";
    public static string MiNewRequest = "New Request";
    public static string MiRequestDetail = "Request Detail";
}
