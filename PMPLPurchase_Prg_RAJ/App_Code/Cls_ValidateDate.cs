using System;
using System.Configuration;
using System.Globalization;

/// <summary>
/// Summary description for Cls_ValidateDate
/// </summary>
public class Cls_ValidateDate
{
    static public string dbDateFormat = ConfigurationManager.AppSettings["dbDateFormat"].ToString();
    static public string DateTimeFormat = ConfigurationManager.AppSettings["DateTimeFormat"].ToString();
    static public string dbDateTimeFormat = ConfigurationManager.AppSettings["dbDateTimeFormat"].ToString();
    static public string inputDateFormat = ConfigurationManager.AppSettings["inputDateFormat"].ToString();
    
    public static IFormatProvider Culture = new CultureInfo("en-US");

    public Cls_ValidateDate()
    {
        
    }

    public static string ToMMddyyyy(string dateString)
    {
        DateTime dateValue;
        dateString += " 12:15:12 PM";
        // Parse to convert string formatted according to conventions of fr-FR culture.
        dateString = dateString + " 12:15:12";
        dateValue = DateTime.Parse(dateString, new CultureInfo("fr-FR", false));
        return dateValue.ToShortDateString();
    }
    //public static string ToMMddyyyy1(string dateString)
    //{
    //    // Specify exactly how to interpret the string.
    //    IFormatProvider culture = new System.Globalization.CultureInfo("fr-FR", true);
    //    // Alternate choice: If the string has been input by an end user, you might 
    //    // want to format it according to the current culture:
    //    IFormatProvider culture = System.Threading.Thread.CurrentThread.CurrentCulture;
    //    DateTime dt2 = DateTime.Parse(date, culture, System.Globalization.DateTimeStyles.AssumeLocal);

    //    // Assume the current culture is en-US. 
    //    // The date is February 16, 2008, 12 hours, 15 minutes and 12 seconds.

    //    // Use standard en-US date and time value
    //    DateTime dateValue;
    //    dateString += " 12:15:12 PM";
    //    try
    //    {
    //        dateValue = DateTime.Parse(dateString);
    //        Console.WriteLine("'{0}' converted to {1}.", dateString, dateValue);
    //    }
    //    catch (FormatException)
    //    {
    //        Console.WriteLine("Unable to convert '{0}'.", dateString);
    //    }

    //    // Reverse month and day to conform to the fr-FR culture.
    //    // The date is February 16, 2008, 12 hours, 15 minutes and 12 seconds.
    //    dateString = dateString + " 12:15:12";
    //    try
    //    {
    //        dateValue = DateTime.Parse(dateString);
    //    }
    //    catch (FormatException)
    //    {
    //        //Console.WriteLine("Unable to convert '{0}'.", dateString);
    //    }

    //    // Parse to convert string formatted according to conventions of fr-FR culture.
    //    dateString = dateString + " 12:15:12";
    //    try
    //    {
    //        dateValue = DateTime.Parse(dateString, new CultureInfo("fr-FR", false));
    //        //Console.WriteLine("'{0}' converted to {1}.", dateString, dateValue);
    //    }
    //    catch (FormatException)
    //    {
    //        //Console.WriteLine("Unable to convert '{0}'.", dateString);
    //    }

    //    // Parse string with date but no time component.
    //    //dateString = "2/16/2008";
    //    try
    //    {
    //        dateValue = DateTime.Parse(dateString);
    //    }
    //    catch (FormatException)
    //    {
    //        //Console.WriteLine("Unable to convert '{0}'.", dateString);
    //    }
    //}
    /// <summary>
    /// Valdate DateTime Field 
    /// </summary>
    /// <param name="tbox"></param>
    /// <returns></returns>
    public static string Validate_Date(string strDt)
    {
        DateTime dt=new DateTime();
        //try
        //{
            dt = DateTime.ParseExact(strDt, inputDateFormat, Culture, DateTimeStyles.NoCurrentDateDefault);
        //}
        //catch
        //{
        //    dt = DateTime.Parse("1/1/1900");
        //}
        return dt.ToString(dbDateFormat);
    }
    /// <summary>
    /// Valdate DateTime Field for Concatinate Query
    /// </summary>
    /// <param name="tbox"></param>
    /// <returns></returns>
    public static string Validate_DateConCat(string strDt)
    {
        DateTime dt = new DateTime();
        //try
        //{
            dt = DateTime.ParseExact(strDt, inputDateFormat, Culture, DateTimeStyles.NoCurrentDateDefault);
        //}
        //catch
        //{
        //    dt = DateTime.Parse("1/1/1900");
        //}
        return dt.ToString("MM/dd/yyyy");
    }
    /// <summary>
    /// Retrive DateTime Field from DataBase
    /// </summary>
    /// <param name="tbox"></param>
    /// <returns></returns>
    public static string Retrive_DateTimeStr(string MyDate)
    {
        DateTime dt;
        //try
        //{
        if (MyDate == string.Empty) return string.Empty;

        dt = DateTime.ParseExact(MyDate, dbDateTimeFormat, Culture, DateTimeStyles.NoCurrentDateDefault);
        MyDate = dt.ToString("dd/MM/yyyy hh:mm tt");
        if (MyDate.Contains("01/01/1900"))
            MyDate = string.Empty;
        //}
        //catch
        //{
        //    MyDate = string.Empty;
        //}
        return MyDate;
    }
    public static DateTime Retrive_Date(string MyDate,string curFormat)
    {
        DateTime dt;
        //try
        //{
        if (MyDate == string.Empty) MyDate = "01/01/1900";
        if (curFormat == "dbformat")
            curFormat = dbDateTimeFormat;
        dt = DateTime.ParseExact(MyDate, curFormat, Culture, DateTimeStyles.NoCurrentDateDefault);
        //}
        //catch
        //{
        //    MyDate = string.Empty;
        //}
        return dt;
    }
    /// <summary>
    /// Retrive DateTime Field's date from DataBase
    /// </summary>
    /// <param name="tbox"></param>
    /// <returns></returns>
    public static string Retrive_DateStr(string MyDate)
    {
        DateTime dt;
        //try
        //{
        if (MyDate == string.Empty)
            return string.Empty;
        dt = DateTime.ParseExact(MyDate, dbDateTimeFormat, Culture, DateTimeStyles.NoCurrentDateDefault);
        MyDate = dt.ToString("dd/MM/yyyy");
        if (MyDate.Contains("01/01/1900"))
            MyDate = string.Empty;
        //}
        //catch
        //{
        //    MyDate = string.Empty;
        //}
        return MyDate;
    }
}
