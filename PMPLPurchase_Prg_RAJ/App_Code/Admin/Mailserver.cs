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
/// Summary description for Mailserver
/// </summary>
public class Mailserver
{  
    #region MAilserver Properties

    public int SMTPID { get; set; }
    public string SMTPMailServer { get; set; }
    public string SMTPUserName { get; set; }
    public string SMTPPassword { get; set; }
    public string EmailTo { get; set; }
    public string ErrorEmailFrom { get; set; }

    #endregion
	public Mailserver()
	{
        this.SMTPID= 0;
        this.SMTPMailServer = string.Empty;
        this.SMTPUserName = string.Empty;
        this.SMTPPassword = string.Empty;
        this.EmailTo = string.Empty;
        this.ErrorEmailFrom=string.Empty;
	}
    public Mailserver(int smtpid,string SmtpMailServer, string SmtpUserName, string SmtpPassword, string Emailto, string ErrorEmailfrom)
    {
        SMTPID = SMTPID;
        SMTPMailServer =SmtpMailServer;
        SMTPUserName =SmtpUserName;
        SMTPPassword=SmtpPassword;
        EmailTo=Emailto;
        ErrorEmailFrom = ErrorEmailfrom;
    }
}
