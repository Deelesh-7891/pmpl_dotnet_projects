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
/// Summary description for Reminder
/// </summary>
public class Reminder
{
    #region Reminder properties
    public int RMID{get;set;}
    public string ReminderName{get;set;}
    public string ReminderDesc{get;set;}
    public string ReminderDate{get;set;}
    public string ReminderTimeHH{get;set;}
    public string ReminderTimeMM{get;set;}
    public int TransBy { get; set; }
    #endregion
    public Reminder()
	{
        RMID=0;
        ReminderName=string.Empty;
        ReminderDesc=string.Empty;
        ReminderDate=string.Empty;
        ReminderTimeHH=string.Empty;
        ReminderTimeMM=string.Empty;
        TransBy = 0;
	}
    public Reminder(int remid,string remname,string remdesc,string remdate)
    {
        RMID = remid;
        ReminderName = remname;
        ReminderDesc = remdesc;
        ReminderDate = remdate;
    }
}
