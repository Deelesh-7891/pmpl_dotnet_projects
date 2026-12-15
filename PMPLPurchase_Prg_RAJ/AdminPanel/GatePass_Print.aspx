<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GatePass_Print.aspx.cs" Inherits="Transaction_Voucher_Print" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
    <title>Prem MOtors Pvt. LTD. - Gate Pass</title>
     <link rel="shortcut icon" href="images/dd_icon.png" />
    <style>
        @media print {
        .noprint {
      visibility: hidden;
        }
        }
</style>
</head>
<body>
    <form id="form1" runat="server">
    <div id="noprint" style="text-align:right;"><span><a href="Default.aspx">BACK TO HOME</a></span>
        
    </div>
    <div style="width:760px; padding-left:10px; padding-right:10px; margin: 0 auto; font-size:14px; font-family:'Times New Roman'; margin-top:40px; border: 1px solid #ccc;">
        <table width="100%">
            <tr>
                <td width="10%" align="left">
                <img src="../images/client-logo.png" width="160px" alt="#" /><br />
                </td>
                <td colspan="4" width="80%" align="center">
                    <span style=" font-size:24px;"><b>Prem Motors Pvt. Ltd.</b></span><br />
                    <span style=" font-size:24px;"><b></b></span><br />
                    <span style=" font-size:15px; background-color:antiquewhite;">&nbsp;(Authorised Maruti Suzuki Dealer)</span>
                </td>
                <td width="10%" align="right">
               
                </td>
            </tr>
            <tr >
                <td style="border-bottom:1px solid #ccc; font-size:26px;" colspan="6" align="center">Stock Out Material Gate Pass
                    
                </td>
            </tr>
            
            <tr height="30px;">
                
                <td colspan="6" width="38%" style="text-align:center; border-bottom:1px solid #ccc;">Gate Pass Details</td>
            </tr>
            
            <tr>
                <td colspan="2" width="40%"><span>Transaction Id:</span>&nbsp;&nbsp;&nbsp;
                </td>
               
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblTransId" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2" width="40%"><span>Source Location:</span>&nbsp;&nbsp;&nbsp;
                </td>
               
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblSourceLoc" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2" width="40%"><span>Destination Location:</span>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblCustName" runat="server" ForeColor="Blue"></asp:Label>
                </td>
               
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lbldestLoc" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>


            <tr>
                <td colspan="2" width="40%"><span>Remarks:</span>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblInsurerName" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblRemarks" runat="server" ForeColor="Blue"></asp:Label>
                </td>
           
            </tr>

            <tr>
                <td colspan="2" width="40%"><span>Received By:</span>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblInsutype" runat="server" ForeColor="Blue"></asp:Label>
                  
                </td>
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblRcdBy" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2" width="40%"><span>Received Date:</span>&nbsp;&nbsp;&nbsp;
                </td>
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblRecdDate" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

              <tr>
                <td colspan="2" width="40%"><span>Issued By:</span>&nbsp;&nbsp;&nbsp;
                   
                  
                </td>
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblIssueBy" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

            
              <tr>
                <td colspan="2" width="40%"><span>Created Date:</span>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="Label4" runat="server" ForeColor="Blue"></asp:Label>
                  
                </td>
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblCreatedDate" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

              <tr>
                <td colspan="2" width="40%"><span>Status:</span>&nbsp;&nbsp;&nbsp;
                   
                  
                </td>
                <td colspan="4" width="60%"><span></span>
                    <asp:Label ID="lblstatus" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

             
        </table>

        <table>
            <tr>
                <td colspan="6">
                     <asp:GridView ID="gv_Item" runat="server" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" CssClass="Grid_Text" DataKeyNames="stock_code" PageSize="15" Width="100%">
                        <RowStyle Height="20px" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#C4C4C4" Font-Bold="true" ForeColor="White" />
                        <Columns>
                          <asp:TemplateField HeaderText="Stock_Code">
                                <ItemTemplate>
                                    <%# Eval("stock_code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="280px"/>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Product Description">
                                <ItemTemplate>
                                    <%# Eval("name")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="280px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="QTY">
                                <ItemTemplate>
                                    <%# Eval("qty")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="180px"/>
                            </asp:TemplateField>
                            
                        </Columns>
                        <PagerStyle BackColor="#005AAA" ForeColor="White" HorizontalAlign="Center" />
                        <PagerStyle Font-Bold="True" HorizontalAlign="Center" />
                        <HeaderStyle HorizontalAlign="Left" />
                        <AlternatingRowStyle Height="20px" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
   
            
        <div style="margin-top:10px;"></div>
   
        <div style="margin-top:10px;"></div>   
 
       <div style="margin-top:10px;"></div>
       <%-- <fieldset>  
            <legend style="font-family:Arial Black;color:navy;">Payment Details</legend>     
            <table width="100%">
                <tr style="text-align:left;">
                <th>Payment Mode</th>
                <th>Reference Number</th>
                <th>Cheque Date</th>
                <th>Drawer Bank</th>
                <th>Depositer Bank</th>
                <th>Amount</th>
                </tr>
                <tr>
                    <td><asp:Label id="lblPayMode" runat="server"></asp:Label></td>
                    <td><asp:Label id="lblTransNo" runat="server"></asp:Label></td>
                    <td><asp:Label id="lblChqDate" runat="server"></asp:Label></td>
                    <td><asp:Label id="lblDrawerBank" runat="server"></asp:Label></td>
                    <td><asp:Label id="lblDepositerBank" runat="server"></asp:Label></td>
                    <td><asp:Label id="lblAmount" runat="server"></asp:Label></td>
                </tr>
            </table>
       </fieldset>--%>
        <table>
            <tr>
                <td colspan="4" width="78%">
                    <br /><br /><br />
                    <Span>Received By</Span>
                </td>
                <td colspan="2" width="22%">
                    <div style="text-align:right; min-height:50px; padding-top:10px;">For Prem Motors Pvt. Ltd.)</div>
                    <div style="text-align:right; min-height:20px; ">Authorized Signatory</div>
                </td>
            </tr>
        </table>
        
        
    </div>
    </form>
</body>
</html>
