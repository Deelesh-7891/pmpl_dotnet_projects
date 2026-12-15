<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GatePass_Print.aspx.cs" Inherits="Transaction_Voucher_Print" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
    <title>PREM MOTORS PVT. LTD.-Gate PassT</title>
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
    <div id="noprint" style="text-align:right;"><span><a href="InsReceipts.aspx">BACK TO HOME</a></span>
        
    </div>
    <div style="width:760px; padding-left:10px; padding-right:10px; margin: 0 auto; font-size:14px; font-family:'Times New Roman'; margin-top:40px; border: 1px solid #ccc;">
        <table width="100%">
            <tr>
                <td width="10%" align="left">
                <img src="images/ddmotorslogo.png" width="160px" alt="#" /><br />
                </td>
                <td colspan="4" width="80%" align="center">
                    <span style=" font-size:24px;"><b>PREM MOTORS PVT. LTD.</b></span><br />
                   <%-- <span style=" font-size:24px;"><b>(D.D. Prem Pvt. Ltd.)</b></span><br />--%>
                    <span style=" font-size:15px; background-color:antiquewhite;">&nbsp;(Authorised Maruti Suzuki Dealer)</span>
                </td>
                <td width="10%" align="right">
               
                </td>
            </tr>
            <tr >
                <td style="border-bottom:1px solid #ccc; font-size:26px;" colspan="6" align="center">GATE PASS</td>
            </tr>
            
            <tr height="30px;">
                <td colspan="4" width="62%" style="border-right:1px solid #ccc; text-align:center; border-bottom:1px solid #ccc;"><span>CUSTOMER INFORMATION</span></td>
                <td colspan="2" width="38%" style="border-bottom:1px solid #ccc;">GATE PASS DETAILS</td>
            </tr>
            
            <tr>
                <td colspan="4" width="62%"><span>Customer Name:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Label ID="lblCustomerName" runat="server" ForeColor="Blue"></asp:Label>
                    
                </td>

                <td colspan="2" width="38%"><span>Gate Pass No.:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Label ID="lblGPNo" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="4" width="62%"><span>Invoice No.:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Label ID="lblInvNo" runat="server" ForeColor="Blue"></asp:Label>
                    
                </td>
               
                <td colspan="2" width="38%"><span>Gate Pass Date:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="lblGPDate" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="4" width="62%"><span>Invoice Date:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Label ID="lblInvDate" runat="server" ForeColor="Blue"></asp:Label>
                </td>
               
                <td colspan="2" width="38%"><span>Gate Pass Date:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="Label2" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>


         <%--   <tr>
                <td colspan="4" width="62%"><span>Customer Id:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblcustId" runat="server" ForeColor="Blue"></asp:Label>
                </td>
               
                <td colspan="2" width="38%"><span>Invoice No.</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblInvNo" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="4" width="62%"><span>Customer Name:</span>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblCustName" runat="server" ForeColor="Blue"></asp:Label>
                </td>
               
                <td colspan="2" width="38%"><span>Policy Number</span>&nbsp;&nbsp;
                    <asp:Label ID="lblPolicyNo" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>--%>

            <tr>
                <td colspan="6" width="100%"><span>Remarks:</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblRemarks" runat="server" ForeColor="Blue"></asp:Label>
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

        <div style="text-align:right; min-height:50px; padding-top:10px;">For PREM MOTORS PVT. LTD.</div>
        <div style="text-align:right; min-height:20px; padding-top:5px;">Authorized Signatory</div>
    
        <div style="text-align:center;">THANKS FOR DOING BUSINESS WITH US</div>
    </div>
    </form>
</body>
</html>
