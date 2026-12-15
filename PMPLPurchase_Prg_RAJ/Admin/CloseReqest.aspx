<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CloseReqest.aspx.cs" Inherits="Admin_CloseReqest" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Close Request(s)</title>
    <script src="../jScripts/jquery-1.4.2.js" type="text/javascript"></script>
    <script src="../jScripts/jquery-1.4.1-vsdoc.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
    function Done()
    {
        var ParmA = $('#hdn_SRIDs').val();
        var MyArgs = new Array(ParmA);
        window.returnValue = MyArgs;
        window.close();
    }
    function doInit()
    {
        var ParmA = "SRID";
        var MyArgs = new Array(ParmA);
        MyArgs = window.dialogArguments;
        if (MyArgs != null)
        {
            $('#hdn_SRIDs').val(MyArgs[0].toString());
        }
    }
    </script>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            height: 23px;
        }
    </style>
</head>
<body onload="doInit();">
    <form id="form1" runat="server">
    <div>
    <fieldset id="fldCloseRequest" runat="server" style="width:100%">
        <table class="style1">
            <tr>
                <td bgcolor="#CCCCFF">
                    Close Request</td>
            </tr>
            <tr>
                <td>
                    Comment:</td>
            </tr>
            <tr>
                <td class="style2">
                    <asp:TextBox ID="txt_Comments" runat="server" TextMode="MultiLine" Width="50%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btn_Close" runat="server" Text="Close Request" />
                    &nbsp;&nbsp;<asp:Button ID="btn_Cancel" runat="server" Text="Cancel" />
                    <asp:HiddenField ID="hdn_SRIDs" runat="server" />
                </td>
            </tr>
            </table>
    </fieldset>
    </div>
    </form>
</body>
</html>
