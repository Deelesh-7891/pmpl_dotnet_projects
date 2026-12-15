<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GRPODetails.aspx.cs" Title="GRPO Details" Inherits="Admin_GRPODetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <style type="text/css">
* {
 padding: 0;
	margin-left: 0;
	margin-right: 0;
	margin-top: 0;
}

*
{
	padding:0px;
	margin:0px;
}
a
{
	font-family:Arial, Helvetica, sans-serif;
	font-size:12px;
	font-weight:normal;
	color:Black;
	text-decoration:none;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div runat="server" id="divmain">
        <table bgcolor="#E8E8E8" align="center" width="100%">
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>    
            <tr>
                <td align="right" width="22%">
                    GRPO No:</td>
                <td align="left" width="25%">
                    <asp:Label ID="lbl_grpono" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right" width="22%">
                    GRPO Status:</td>
                <td align="left">
                    <asp:Label ID="lbl_grpostatus" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" width="20%">
                    Vendor Code:</td>
                <td align="left" width="15%">
                    <asp:Label ID="lbl_vendcode" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right" width="20%">
                    Location:</td>
                <td align="left">
                    <asp:Label ID="lbl_Location" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    Vendor Name:</td>
                <td align="left">
                    <asp:Label ID="lbl_vendname" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right">
                    &nbsp;</td>
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="right">
                </td>
                <td align="left">
                    &nbsp;</td>
                <td align="right">
                    &nbsp;</td>
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="4"  align="center">
                        <asp:GridView ID="gv_grpo" runat="server" AutoGenerateColumns="False" 
                            onrowdatabound="gv_grpo_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="Sl No" />
                                <asp:BoundField DataField="GRPOLineId" HeaderText="GRPOLineId" />
                                <asp:BoundField DataField="RefPONo" HeaderText="RefPONo" />
                                <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" />
                                <asp:BoundField DataField="ItemName" 
                                    HeaderText="ItemName" />
                                <asp:BoundField DataField="ItemGroup" 
                                    HeaderText="ItemGroup" />
                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                                <asp:BoundField DataField="StoreName" HeaderText="StoreName" />                                
                            </Columns>
                            <FooterStyle HorizontalAlign="Left" />
                        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="#0000CC" 
                        Text="GRPO Document Details"></asp:Label>
                    </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                        <asp:GridView ID="gv_Attach" runat="server" AutoGenerateColumns="False"
                            OnRowDataBound="gv_Attach_RowDataBound"
                            Width="80%" OnSelectedIndexChanged="gv_Attach_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField HeaderText="S.No" />
                                <asp:BoundField DataField="AttachID" HeaderText="AttachID" />
                                <asp:BoundField DataField="AttachName" HeaderText="AttachName" />
                                <asp:BoundField DataField="FileName" HeaderText="FileName" />
                                <asp:BoundField DataField="Size" HeaderText="Size" />
                                <asp:ButtonField CommandName="Select" Text="Download" >
                                    <ControlStyle Font-Bold="True" Font-Underline="True" ForeColor="#990033" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </td>
            </tr>
        </table>
        </div>
    </form>
</body>
</html>
