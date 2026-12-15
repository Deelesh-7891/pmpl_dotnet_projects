<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Chk_Print.aspx.cs" Inherits="Transaction_Voucher_Print" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PREM MOTORS PVT. LTD.</title>
</head>
<body>
    <form id="form1" runat="server">
           <div style="float: right; width: 270px; ">
                        <a href="Reports/CheckList_Details.aspx">
                            <img src="../images/close.gif" alt="" border="0" /></a>
            </div>

    <div style="width:760px; padding-left:10px; padding-right:1px; margin: 0 auto; font-size:14px; font-family:'Times New Roman'; margin-top:10px; border: 1px solid #ccc;">
        <table width="100%">
            <tr>
                <td width="10%" align="left">
                <img src="images/ddmotorslogo.png" width="140px" alt="#" /><br />
                </td>
                <td colspan="4" width="90%" align="center">
                    <span style=" font-size:24px;"><b>PREM MOTORS PVT. LTD.</b></span><br />
                    <span style=" font-size:15px; background-color:antiquewhite;">&nbsp;(Authorised Maruti Suzuki Dealer)</span>
                </td>
                <td align="right">
                <img src="images/maruti_logo.jpg" width="150px" alt="#" /><br />
                </td>
            </tr>
            <tr >
                <td style="border-bottom:1px solid #ccc; font-size:26px;" colspan="6" align="center">BILLING - CHECKLIST</td>
            </tr>
            
            <tr height="30px;">
                <td colspan="4" width="90%" style="border-right:1px solid #ccc; text-align:center; border-bottom:1px solid #ccc;"><span>CUSTOMER INFORMATION</span></td>
                <td colspan="2" width="10%" style="border-bottom:1px solid #ccc;">INVOICE INFORMATION</td>
            </tr>
            
            <tr>
                <td width="10%"><span>Customer Name</span><br /><asp:Label ID="lblFtitle" runat="server"></asp:Label></td>
                <td colspan="3" width="65%" style="border-right:1px solid #ccc;"><b><asp:Label ID="lblCustName" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lblFName" runat="server" ForeColor="Blue"></asp:Label>
                </td>
               
                <td width="25%"><span>Invoice No.</span><br />Invoice Date</td>
                <td><asp:Label ID="lblInvNo" runat="server" ForeColor="Blue"></asp:Label><br />
                    <asp:Label ID="lblInvDate" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>

            <tr>
                <td width="10%"><span>Address</span></td>
                <td colspan="3" width="80%" style="border-right:1px solid #ccc;"><asp:Label ID="lblAdd" runat="server" ForeColor="Blue"></asp:Label></td>
               
                <td width="10%"><span>Checklist No</span></td>
                <td><asp:Label ID="lblCHKNo" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

             <tr>
                <td><span>Email ID</span></td>
                <td><asp:Label ID="lblEmail" runat="server" ForeColor="Blue"></asp:Label></td>
                <td><span>PAN No.</span></td>
                <td style="border-right:1px solid #ccc;"><asp:Label ID="lblPAN" runat="server" ForeColor="Blue"></asp:Label></td>
                <td><span>Customer Id</span></td>
                <td><asp:Label ID="lblCustId" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

            <tr>
                <td><span>City</span></td>
                <td><asp:Label ID="lblCity" runat="server" ForeColor="Blue"></asp:Label></td>
                <td><span>PIN</span></td>
                <td style="border-right:1px solid #ccc;"><asp:Label ID="lblPin" runat="server" ForeColor="Blue"></asp:Label></td>
                <td><span>DO Amount</span></td>
                <td><asp:Label ID="lblDOB" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

            <tr>
                <td><span>Mobile No.</span></td>
                <td><asp:Label ID="lblMobileNo" runat="server" ForeColor="Blue"></asp:Label></td>
                <td><span>GSTIN</span></td>
                <td style="border-right:1px solid #ccc;"><asp:Label ID="lblPhone" runat="server" ForeColor="Blue"></asp:Label></td>
                <td><span>Sale Type</span></td>
                <td><asp:Label ID="lblDOM" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

            <tr>
                <td style="border-bottom:1px solid #ccc;" ><span>Nominee Name</span></td>
                <td style="border-bottom:1px solid #ccc;" ><asp:Label ID="lblNominee" runat="server" ForeColor="Blue"></asp:Label></td>
                <td style="border-bottom:1px solid #ccc;" ><span>Relation</span></td>
                <td style="border-bottom:1px solid #ccc; border-right:1px solid #ccc;"><asp:Label ID="lblNomineeRelation" runat="server" ForeColor="Blue"></asp:Label></td>
                <td style="border-bottom:1px solid #ccc;" ><span>Nom. Age</span></td>
                <td style="border-bottom:1px solid #ccc;" ><asp:Label ID="lblNomineeAge" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>
        
        </table>
            </fieldset> 
        <div style="margin-top:10px;"></div>
        <table width="100%">
             <tr>
                <td width="12%"><span>Financier</span></td>
                <td width="19%"><asp:Label ID="lblFinancier" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="12%"><span>Branch</span></td>
                <td width="19%"><asp:Label ID="lblFinancierBranch" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="15%" align="left"><span>Loan Type</span></td>
                <td width="23%"><b><asp:Label ID="lblLoanType" runat="server" ForeColor="Blue"></asp:Label></b></td>
            </tr>

             <tr>
                <td width="12%"><span>Model</span></td>
                <td width="19%"><b><asp:Label ID="lblVehModel" runat="server" ForeColor="Blue"></asp:Label></b></td>
                <td width="12%"><span>Chassis No.</span></td>
                <td width="19%"><b><asp:Label ID="lblChassis" runat="server" ForeColor="Blue"></asp:Label></b></td>
                <td width="15%"><span>Payout Amt.</span></td>
                <td width="23%"><b><asp:Label ID="lblPayoutAmt" runat="server" ForeColor="Blue"></asp:Label></b></td>
            </tr>

             <tr>
                <td style="border-bottom:1px solid #ccc;" width="12%"><span>Color</span></td>
                <td style="border-bottom:1px solid #ccc;" width="19%"><asp:Label ID="lblColor" runat="server" ForeColor="Blue"></asp:Label></td>
                <td style="border-bottom:1px solid #ccc;" width="12%"><span>Engine No.</span></td>
                <td style="border-bottom:1px solid #ccc;" width="19%"><asp:Label ID="lblEngineNo" runat="server" ForeColor="Blue"></asp:Label></td>
                <td style="border-bottom:1px solid #ccc;" width="15%"><span>Key No.</span></td>
                <td style="border-bottom:1px solid #ccc;" width="23%"><asp:Label ID="lblKey" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

            <tr>
                <td width="20%"><span>Corporate Scheme</span></td>
                <td colspan="3" width="42%"><asp:Label ID="lblCorpName" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="15%"><span>Corp. Discount</span></td>
                <td width="23%"><asp:Label ID="lblCorpOffer" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

            <tr>
                <td width="12%"><span>Corporate Code</span></td>
                <td width="19%"><asp:Label ID="lblCorpCode" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="17%"><span>Exchange Offer</span></td>
                <td width="14%"><asp:Label ID="lblexchOffer" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="15%"><span>Cons. Discount</span></td>
                <td width="23%"><asp:Label ID="lblConsOffer" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

             <tr>
                <td width="12%" style="border-bottom:1px solid #ccc;"><span>MSSF Offer</span></td>
                <td style="border-bottom:1px solid #ccc;" width="19%"><asp:Label ID="lblMSSFOffer" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="12%" style="border-bottom:1px solid #ccc;"><span>Additional Discount</span></td>
                <td style="border-bottom:1px solid #ccc;" width="19%"><asp:Label ID="lblAddnlOffer" runat="server" ForeColor="Blue"></asp:Label></td>
                <td width="15%" style="border-bottom:1px solid #ccc;"><span>Total Offer</span></td>
                <td width="23%" style="border-bottom:1px solid #ccc;"><asp:Label ID="lblTotalOffer" runat="server" ForeColor="Blue"></asp:Label></td>
            </tr>

             <tr>
                <td width="12%"><span>PARTICULARS</span></td>
                <td width="25%" style="border-right:1px solid #ccc;">VEHICLE COSTING</td>
                <td colspan="4" width="68%"><span>PAYMENT DETAILS</span></td>
            </tr>

             <tr>
                <td width="11%" style="border-bottom:1px solid #ccc;"></td>
                <td width="25%" style="border-bottom:1px solid #ccc; border-right:1px solid #ccc;""></td>
                <td colspan="4" rowspan="11" width="63%" valign="top" style="border-bottom:2px solid #ccc;"">
                    <asp:GridView ID="vcrdetails" runat="server" AutoGenerateColumns="false" ShowFooter="true" Font-Size="Small" Width="100%" GridLines="Both" CellSpacing="0" CellPadding="3" OnRowDataBound="vcrdetails_RowDataBound">
                        <Columns>
                             <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                   <asp:Label ID="SNO" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Receipt No.">
                                <ItemTemplate>
                                   <asp:Label ID="PCode" runat="server" Text='<%#Eval("ReceiptNo") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Receipt Date">
                                <ItemTemplate>
                                   <asp:Label ID="ItemName" runat="server" Text='<%#Eval("ReceiptDate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Payment Mode">
                                <ItemTemplate>
                                   <asp:Label ID="ItemName" runat="server" Text='<%#Eval("PaymentMode") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Recd. Amount">
                                <ItemTemplate>
                                   <asp:Label ID="lblitemtotal" runat="server" Text='<%#Eval("PaymentAmount","{0:n}") %>'></asp:Label>
                                </ItemTemplate>
                               <%-- <FooterTemplate>
                                   <asp:Label ID="lblGtotal" runat="server" Text="Label"></asp:Label>
                                </FooterTemplate>--%>
                                <ItemStyle HorizontalAlign="Right" />    
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>

                </td>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Cost of Vehicle</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblCostofVeh" runat="server" ForeColor="Blue"></asp:Label></td>
                
            </tr>

            <tr>
                <td width="12%" style="border-right:2px solid #ccc;">TCS Charges</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblTCSChrg" runat="server"  ForeColor="Blue" Text="0"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

            <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Invoice Amount</td>
                <td width="25%" style="border-right:1px solid #ccc;"><b><asp:Label ID="lblInvAmt" runat="server"  ForeColor="Blue" Text="0"></asp:Label></b></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>
            
             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Insurance&nbsp;<asp:Label ID="lblInsType" runat="server" Font-Size="12px" ForeColor="Blue"></asp:Label></td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblInsComm" runat="server" ForeColor="Blue"></asp:Label></td>
               <%-- <td colspan="4" width="63%"></td>--%>
            </tr>
            <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Acc Insurance&nbsp;<asp:Label ID="lblIsAccInsu" runat="server" Font-Size="12px" ForeColor="Blue"></asp:Label></td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblAccInsu" runat="server" ForeColor="Blue"></asp:Label></td>
               <%-- <td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="22%" style="border-right:2px solid #ccc;">EW&nbsp;<asp:Label ID="lblEWType" runat="server" Font-Size="12px" ForeColor="Blue"></asp:Label></td>
                <td width="15%" style="border-right:1px solid #ccc;"><asp:Label ID="lblExtdWarr" runat="server" ForeColor="Blue"></asp:Label></td>
               <%-- <td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Accessories</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblAccess" runat="server" ForeColor="Blue"></asp:Label></td>
               <%-- <td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">RTO&nbsp;<asp:Label ID="lblRTOType" runat="server" ForeColor="Blue" Font-Size="12px"></asp:Label></td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblRTOCharges" runat="server" ForeColor="Blue"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Loyalty Card</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblNexaAuto" runat="server" ForeColor="Blue"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Fast Tag</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblFastTag" runat="server" ForeColor="Blue"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">CCP Charges&nbsp;<asp:Label ID="lblCCPType" runat="server" Font-Size="12px" ForeColor="Blue"></asp:Label></td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblMCDcharge" runat="server" ForeColor="Blue"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

             <tr>
                <td width="12%" style="border-right:2px solid #ccc;">HPN Charges</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblHPNcharge" runat="server" ForeColor="Blue"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

            <tr>
                <td width="12%" style="border-right:2px solid #ccc;">Mela Transit Chrg.</td>
                <td width="25%" style="border-right:1px solid #ccc;"><asp:Label ID="lblMCPChrg" runat="server" ForeColor="Blue" Text="0"></asp:Label></td>
                <%--<td colspan="4" width="63%"></td>--%>
            </tr>

         

            <tr>
                <td width="12%" style="border-bottom:2px solid #ccc; border-right:2px solid #ccc;">Total Amount</td>
                <td width="25%" style="border-right:1px solid #ccc;border-bottom:2px solid #ccc;"><b><asp:Label ID="lblTotAmt" runat="server"></asp:Label></b></td>
                <%--<td colspan="4" width="63%" style="border-bottom:1px solid #ccc;"></td>--%>
            </tr>

            <tr height="30px">
                <td width="12%" style="border-bottom:2px solid #ccc; border-right:1px solid #ccc;">Difference Amount</td>
                <td width="88%" colspan="5"  style="border-bottom:2px solid #ccc; font-size:20px;"><b><asp:Label ID="lblDiffAmt" runat="server"></asp:Label></b></td>
            </tr>

             <tr height="30px">
                <td width="12%" style="border-bottom:2px solid #ccc; border-right:1px solid #ccc;">Ex-Showroom Price</td>
                <td width="88%" colspan="5" style="border-bottom:2px solid #ccc; font-size:20px;"><b><asp:Label ID="lblExShowroom" runat="server"></asp:Label></b></td>
            </tr>

        </table>
        <div style="margin-top:10px;"></div>   
        <table width="100%">
             <tr>
                <td width="18%" style="border-right:1px solid #ccc;">RM Name</td>
                <td width="32%"><asp:Label ID="lblExecutiveName" runat="server"></asp:Label></td>
                <td width="20%" style="border-right:1px solid #ccc;">2nd RM Name</td>
                <td width="30%" colspan="3"><asp:Label ID="lblSDSE" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td width="19%" style="border-bottom:1px solid #ccc; border-right:1px solid #ccc;">SRM Name</td>
                <td width="31%" style="border-bottom:1px solid #ccc;"><asp:Label ID="lblPreparedBy" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="20%" style="border-bottom:1px solid #ccc;">Accounts Signature</td>
                <td width="15%" style="border-bottom:1px solid #ccc;">SM Signature</td>
                <td width="15%" colspan="2" align="right" style="border-bottom:1px solid #ccc;">GM Signature</td>
                
            </tr>
       </table>
       <div style="margin-top:10px;"></div>
        <fieldset>  
            <legend style="font-family:Arial Black;color:navy;">Offer Details</legend>     
       <table>
           <tr>
                <td colspan ="6">
                    <asp:GridView ID="GrdOffer" runat="server" AutoGenerateColumns="false" ShowFooter="true" Font-Size="Small" Width="100%" GridLines="both" CellSpacing="0" CellPadding="3">
                        <Columns>
                             <asp:TemplateField HeaderText="Offer Type">
                                <ItemTemplate>
                                   <asp:Label ID="lblOffer_Header" runat="server" Text='<%#Eval("Offer_Header") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" Width="130px" />    
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="S.No.">
                                <ItemTemplate>
                                   <asp:Label ID="SNO" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />    
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Offer Amount">
                                <ItemTemplate>
                                   <asp:Label ID="lblTotal_Offer" runat="server" Text='<%#Eval("Total_Offer") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" Width="120px" />    
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Offer Description">
                                <ItemTemplate>
                                   <asp:Label ID="lblOfferDes" runat="server" Text='<%#Eval("Offer_Description") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" Width="480px" />    
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
       </table>
       </fieldset>
       <table>
           <tr>
               <td width="20%">Spl. Remarks</td>
               <td colspan="5" width="80%"><asp:Label ID="lblRemarks" runat="server" ForeColor="Blue"></asp:Label></td>
           </tr>
       </table>
        <div style="text-align:center;">THANKS FOR DOING BUSINESS WITH US</div>
    </div>
    </form>
</body>
</html>
