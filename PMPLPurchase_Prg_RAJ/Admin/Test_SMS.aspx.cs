using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Net;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Xsl;
using System.Data;
using System.Data.SqlClient;

public partial class Test_SMS : System.Web.UI.Page
{
    string ENABLE_SMS = ConfigurationSettings.AppSettings["ENABLE_SMS"].ToString();
    string SMS_URL = "http://partner.vsnl.com/callme.aspx?vendorid=TICPVS0001033&action=authenticate";
    string SMS_USER = "precision.pipes@vsnl.net";
    string SMS_PASSWORD = "reset123";
    string SMS_SENDER = "testing accent";//"919958546904";
    
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    protected void btnSendSMS_Click(object sender, EventArgs e)
    {
        bool msg = this.SendSMS("919873014093", txtSMSBody.Text);
    } 
    public static string GetMessageBody(XmlDocument xmlDoc, string xslStylesheet)
    {
        string sBody = "";
        try
        {
            if (xmlDoc == null) return sBody;
            XslTransform transform = new XslTransform();
            //Load the stylesheet into the memory
            transform.Load(xslStylesheet);
            //Create an instance of StringWriter object to hold the transformed HTML
            StringWriter writer = new StringWriter();
            //Transform the xml contents into HTML by applying the stylesheet
            transform.Transform(xmlDoc, null, writer, null);
            //Get the body of the mail from the StringWriter object
            sBody = writer.ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return sBody;
    }
    public bool SendSMS(string _phoneNumbers, string _message)
    {
        bool _sendSMS = false;

        //Declare an HTTP-specific implementation of the WebRequest class. 
        HttpWebRequest objHttpWebRequest;
        
        //Declare an HTTP-specific implementation of the WebResponse class 
        HttpWebResponse objHttpWebResponse = null;
        
        //Creates an HttpWebRequest for the specified URL. 
        _phoneNumbers = _phoneNumbers.Replace("-", "");
        
        if (ENABLE_SMS == "YES")
        {
            if (_phoneNumbers.Length > 0)
            {
                if (_phoneNumbers.Substring(0, 2) == "91")
                {
                    objHttpWebRequest = (HttpWebRequest)WebRequest.Create(SMS_URL +"&username="+ SMS_USER + "&password=" + SMS_PASSWORD + "&sender=" + SMS_SENDER + "&cdmasender=&to=" + _phoneNumbers + "&message=" + _message);
                    try
                    {
                        
                        //Sends the HttpWebRequest, and waits for a response. 
                        objHttpWebResponse = (HttpWebResponse)objHttpWebRequest.GetResponse();
                        //---------- Start HttpResponse 
                        if (objHttpWebResponse.StatusCode == HttpStatusCode.OK)
                        {
                            _sendSMS = true;
                        }

                        //Close HttpWebResponse 
                        objHttpWebResponse.Close();
                    }
                    catch (WebException we)
                    {
                        _sendSMS = false;

                    }
                    catch (Exception ex)
                    {
                        _sendSMS = false;
                    }
                    finally
                    {
                        objHttpWebResponse = null;
                        objHttpWebRequest = null;
                    }
                }
            }
        }
        //Return 
        return _sendSMS;
    }
    public static XmlDocument CreateXmlDocumentForResetPwd(DataTable dtUserDetail, string sPwd)
    {
        XmlDocument xmlDoc = new XmlDocument();
        DataRow objDR;
        try
        {
            if (dtUserDetail.Rows.Count > 0)
                objDR = dtUserDetail.Rows[0];
            else
                return xmlDoc;

            //Create a root node that acts as the parent for all the nodes
            XmlNode rootNode = xmlDoc.CreateNode(XmlNodeType.Element, "MailRoot", null);
            XmlNode childNode;
            XmlNode childNode1;

            childNode = xmlDoc.CreateNode(XmlNodeType.Element, "UserName", null);
            childNode.InnerText = objDR["UserName"].ToString();
            rootNode.AppendChild(childNode);

            childNode = xmlDoc.CreateNode(XmlNodeType.Element, "Password", null);
            childNode.InnerText = sPwd;
            rootNode.AppendChild(childNode);

            xmlDoc.AppendChild(rootNode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return xmlDoc;
    }

    protected void txtSMSBody_TextChanged(object sender, EventArgs e)
    {

    }
    protected void btn_SendMe_Click(object sender, EventArgs e)
    {
        //bool msg = this.SendSMS("919873014093", txtSMSBody.Text);
        string demouser = "50504150"; //"rajeev";//"demouser";
        string DM = "PPAP";// "DM";//
        string Pwd = "4db94214b9d2c"; //"DWZVAS";//"1206797512";
        string mobile = "9873014093"; //"9958546904";//73014093
        string Msg = "hello ";
        //HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create("http://bulksms.mysmsmantra.com:8080/WebSMS/SMSAPI.jsp?username=" + demouser + "&password=" + Pwd + "&sendername=" + DM + "&mobileno=" + mobile + "&message=" + Msg);
        HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create("http://login.bulksmsnoida.com/api/sms.php?uid=" + demouser + "&pin=" + Pwd + "&sender=" + DM + "&route=0&mobile=" + mobile + "&message=" + Msg);
        //myReq.Timeout = 3600 * 1000;
        //myReq.ReadWriteTimeout = 3600 * 1000;
        WebResponse myresponce = myReq.GetResponse();
        //WebResponse MyResponse = myReq.GetResponse();
        //Label1.Text = "Message Sent Sucessfully!";
    }
    }
