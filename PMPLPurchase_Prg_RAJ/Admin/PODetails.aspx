<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PODetails.aspx.cs" Inherits="Admin_PODetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PO Details</title>   
    <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />   
    <script src="../js/jquery-1.4.2.js" type="text/javascript"></script>
    <script src="../js/jquery-1.4.2.min.js" type="text/javascript"></script> 
    <script src= "../js/JS_Utility.js" type="text/javascript"></script>   
    <style type="text/css">


*
{
	padding:0px;
	margin:0px;
}
* {
 padding: 0;
	margin-left: 0;
	margin-right: 0;
	margin-top: 0;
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
    <div>
    
        <table bgcolor="#E8E8E8" align="center" width="100%" class="text-font">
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
                <td align="right" width="22%" 
                    style="font-family: 'Times New Roman', Times, serif; font-size: 15px; font-weight: normal; font-style: normal">
                                        PO No:</td>
                <td align="left" width="25%">
                    <asp:Label ID="lbl_pono" runat="server" SkinID="BlackLableSkin"></asp:Label>
                       <asp:Label ID="lblPOID" runat="server" SkinID="BlackLableSkin" Visible="false"></asp:Label>
                </td>
                <td align="right" width="22%" 
                    style="font-family: 'Times New Roman', Times, serif; font-size: 15px; font-weight: normal; font-style: normal">
                                        PO Status:</td>
                <td align="left">
                    <asp:Label ID="lbl_postatus" runat="server" SkinID="BlackLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" width="20%" 
                    style="font-family: 'Times New Roman', Times, serif; font-size: 15px; font-weight: normal; font-style: normal">
                    Vendor Code:</td>
                <td align="left" width="15%">
                    <asp:Label ID="lbl_vendcode" runat="server" SkinID="BlackLableSkin"></asp:Label>
                </td>
                <td align="right" width="20%" 
                    style="font-family: 'Times New Roman', Times, serif; font-size: 15px; font-weight: normal; font-style: normal">
                    Location:</td>
                <td align="left">
                    <asp:Label ID="lbl_Location" runat="server" SkinID="BlackLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" 
                    style="font-family: 'Times New Roman', Times, serif; font-size: 15px; font-weight: normal; font-style: normal">
                    Vendor Name:</td>
                <td align="left">
                    <asp:Label ID="lbl_vendname" runat="server" SkinID="BlackLableSkin"></asp:Label>
                </td>
                <td align="right" 
                    style="font-family: 'Times New Roman', Times, serif; font-size: small; font-weight: normal; font-style: normal">
                    Created On:</td>
                <td align="left">
                    <asp:Label ID="lbl_CreatedOn" runat="server" SkinID="BlackLableSkin"></asp:Label>
                </td>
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
                <td align="right">
                    &nbsp;</td>
                <td align="left" colspan="2">
                        <asp:GridView ID="gv_po" runat="server" AutoGenerateColumns="False" 
                            onrowdatabound="gv_po_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="Sl No" />
                                <asp:BoundField DataField="PLNO" HeaderText="POLineId" />
                                <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" />
                                <asp:BoundField DataField="ItemName" 
                                    HeaderText="ItemName" />
                                <asp:BoundField DataField="ItemGroup" 
                                    HeaderText="ItemGroup" />
                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                                <asp:BoundField DataField="StoreName" HeaderText="StoreName" />                                
                                <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" />
                                <asp:BoundField DataField="TotalPrice" HeaderText="Total Price"/>
                            </Columns>
                            <FooterStyle HorizontalAlign="Left" />
                        </asp:GridView>
                </td>
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="right">
                    &nbsp;</td>
                <td align="left" colspan="2">
                    &nbsp;</td>
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="right">
                    &nbsp;</td>
                <td align="left" colspan="2">
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="#0000CC" 
                        Text="PO Document Details"></asp:Label>
                    </td>
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="right">
                    &nbsp;</td>
                <td align="left" colspan="2">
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
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
            </tr>
            <tr>
                <td colspan="4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <asp:LinkButton ID="lbtn_Go" runat="server" CssClass="lnkSubmit" 
                            Width="60px" onclick="lbtn_Go_Click">Approve</asp:LinkButton>
                             <asp:LinkButton ID="lnkReject" runat="server" CssClass="lnkSubmit" 
                            Width="60px" onclick="lnkReject_Click">Reject</asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                        &nbsp;</td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
