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
/// Summary description for ScheduleTask
/// </summary>
public class ScheduleTask
{
    #region ScheduleTask Properties
    public int TaskID{get;set;}
    public string TaskTitle{get;set;}
    public string TaskDesc{get;set;}
    public string SchStrtDate{get;set;}
    public string SchStrtTimeHH{get;set;}
    public string SchStrtTimeMM{get;set;}
    public string SchEndDate{get;set;}
    public string SchEndTimeHH{get;set;}
    public string SchEndTimeMM{get;set;}
    public string TaskPeriod { get; set; }
    public int TPMon { get; set; }
    public int TPTue { get; set; }
    public int TPWed { get; set; }
    public int TPThurs { get; set; }
    public int TPFri { get; set; }
    public int TPSat { get; set; }
    //public string ActStartDate{get;set;}
    //public string ActStartTimeHH{get;set;}
    //public string ActStartTimeMM{get;set;}
    //public string ActEndDate{get;set;}
    //public string ActEndTimeHH{get;set;}
    //public string ActEndTimeMM{get;set;}
    public string EmpName { get; set; }
    public int TechnicianID{get;set;}
    public string SchStatus{get;set;}
    public string Comments { get; set; }
    public int TransBy { get; set; }
    #endregion
    public ScheduleTask()
	{
        TaskID=0;
        TaskTitle=string.Empty;
        TaskDesc=string.Empty;
        SchStrtDate=string.Empty;
        SchStrtTimeHH=string.Empty;
        SchStrtTimeMM=string.Empty;
        SchEndDate=string.Empty;
        SchEndTimeHH=string.Empty;
        SchEndTimeMM=string.Empty;
        //ActStartDate=string.Empty;
        //ActStartTimeHH=string.Empty;
        //ActStartTimeMM=string.Empty;
        //ActEndDate=string.Empty;
        //ActEndTimeHH=string.Empty;
        //ActEndTimeMM=string.Empty;
        TaskPeriod = string.Empty;
        TPMon = 0;
        TPTue = 0;
        TPWed = 0;
        TPThurs = 0;
        TPFri = 0;
        TPSat = 0;
        TechnicianID=0;
        SchStatus=string.Empty;
        Comments = string.Empty;
        EmpName = string.Empty;
        TransBy = 0;
	}
    public ScheduleTask(int tskid,string tasktitle,string tskdesc,string schstart,string schend,int tec,string schstatus,string empname)
    {
        TaskID = tskid;
        TaskTitle = tasktitle;
        TaskDesc = tskdesc;
        SchStrtDate = schstart;
        SchEndDate = schend;
        TechnicianID = tec;
        SchStatus = schstatus;
        EmpName = empname;
    }
}
