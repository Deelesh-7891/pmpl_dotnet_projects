<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ViewAMCGroupDetails.aspx.cs" Inherits="Admin_ViewAMCGroupDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table class="style1">
            <tr>
                <td align="center" bgcolor="#003399" style="color: #FFFFFF; font-weight: bold;">
                    AMC&nbsp; Group Details</td>
            </tr>
            <tr>
                <td>
                    AMC Group Name:
                    <asp:Label ID="lbl_AMCGr" runat="server" Text="lbl_AMCGr"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="GV_AMCGrDetails" runat="server" AutoGenerateColumns="False" 
                        onrowcreated="GV_AMCGrDetails_RowCreated" Width="100%">
                        <Columns>
                            <asp:BoundField HeaderText="SR.No" />
                            <asp:BoundField DataField="SystemID" HeaderText="SystemID" />
                            <asp:BoundField DataField="SystemName" HeaderText="System Name" />
                            <asp:BoundField DataField="LocName" HeaderText="Location" />
                            <asp:BoundField DataField="StoreName" HeaderText="Store Name" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
