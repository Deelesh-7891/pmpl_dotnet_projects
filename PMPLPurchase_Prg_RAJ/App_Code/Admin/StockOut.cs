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
/// Summary description for Item
/// </summary>
public class StockOut
{
    #region Item Properties
    public int SourceLocation { get; set; }
    public int DestinationLocation { get; set; }
    public string Quantity { get; set; }
    public string Remark { get; set; }
    public string ReceivedBy { get; set; }
    public string IssuedBy { get; set; }
    public char TransMode { get; set; }
    public int Status { get; set; }
    public int TransBy { get; set; }
    #endregion

	public StockOut()
	{
        SourceLocation = int.MaxValue;
        DestinationLocation = int.MaxValue;
        Remark = string.Empty;
        ReceivedBy = string.Empty;
        IssuedBy = string.Empty;
        Status = 1;
        TransMode = 'I';
        TransBy = 0;
	}
    public StockOut(int SlLoc, int DlLoc, String ScQut, String ScRem, String Recby, string Isby,  int status)
    {
        SourceLocation = SlLoc;
        DestinationLocation = DlLoc;
        Quantity = ScQut;
        Remark = ScRem;
        ReceivedBy = Recby;
        IssuedBy = Isby;
        Status = status;
    }
}
