<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Chk_Print.aspx.cs" Inherits="Transaction_Voucher_Print" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Prem Motors Pvt. ltd.</title>
    <style type="text/css">
        .blink {
            animation: blinker 1.0s linear infinite;
            color: red;
            font-family: sans-serif;
        }
        @keyframes blinker {
            50% {
                opacity: 0;
            }
  
        }
                  .block{
  display:inline-block;
  padding:6px 8px;
  background:#ED1C24;
  border-radius:10px;
}
    </style>
    
   
</head>
<body>
    <form id="form1" runat="server">
    <div style="float:right; padding-right:80px;">
        <span>
            <%--<a href="https://web.whatsapp.com/send?phone="><img src="images/whatsapp.jpg" width="80px" alt="#" /></a>--%>
            <%--<a href="whatsapp://send?phone=9694131225&text=hello"><img src="images/whatsapp.jpg" width="80px" alt="whatsapp://send?phone=9694131225&text=hello" /></a>--%>
            <asp:Button ID="btnWhatsapp" runat="server" Text="whatsapp" OnClick="btn_Whatsapp_click" />

        </span>
            </div>

           <div style="float: right; width: 270px; ">
                        <a href="Reports/CheckList_Details.aspx">
                            <%--<img src="../images/close.gif" alt="" border="0" />--%></a>
            </div>
        <div style="margin:0 auto;">
    <div style="width:760px; padding-left:10px; padding-right:1px; margin: 0 auto; font-size:14px; font-family:'Times New Roman'; margin-top:10px; border: 2px solid #000000; margin-bottom:auto;">
        <table width="100%">
        <tr>
                <td align="left">
                <img src="images/Arena.jpg"  width="250px" alt="#" />
                </td>
                <td colspan="4" width="90%" align="center">
                </td>
                <td align="right">
                <img src="images/pmpllogo.png" width="140px" alt="#" /><br />
                </td>
            </tr>
            <tr>
                <td width="10%" align="left">
                </td>
                <td colspan="4" width="90%" align="center" style="padding-right:25px;">
                    <span style=" font-size:20px; color:#ED1C24;"><b> PREM MOTORS PVT. LTD.</b></span><br />
                    <span style=" font-size:15px; color:#2E51AE;">&nbsp;<b>(Authorised Maruti Suzuki Dealer)</b></span><br />
                    <span style=" font-size:12px; color:#2E51AE;">&nbsp;<b>Location: <%= Session["LocationCode"] %></b></span>
                </td>
                <td align="right">
                </td>
            </tr>
             <tr >
                <td style="border-top:2px solid #000000;font-family:Arial Black;color:#231F20; font-size:19px; font-style:oblique;" colspan="6" align="center"> VEHICLE PERFORMA INVOICE</td>
            </tr>
            <tr height="30px;">
                <td colspan="3" width="40%" style=" text-align:left; border-top:2px solid #000000; border-right:2px solid #000000; ">
                <br />Location Address:
                <asp:Label ID="lblAdd1" runat="server" ForeColor="Blue"></asp:Label>
                <asp:Label ID="lblAdd2" runat="server" ForeColor="Blue"></asp:Label><br />
                 City:
                <asp:Label ID="lblLocCity" runat="server" ForeColor="Blue"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;Pincode:
                <asp:Label ID="lblPincode" runat="server" ForeColor="Blue"></asp:Label><br />
                Contact No. <asp:Label ID="lblContactNo" runat="server" ForeColor="Blue"></asp:Label>&nbsp;&nbsp;Email :
                <asp:Label ID="lblLocEmail" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td colspan="3" width="60%" style="border-top:2px solid #000000;" align="center">Valid Till:
                <asp:Label ID="lblvaliddays" runat="server" Text="7 Days (From Quation Date)" ForeColor="Blue"></asp:Label>
               </td>
            </tr>
                      <tr height="30px;">
                <td colspan="3" width="40%" style=" text-align:center; border-right:2px solid #000000; padding-left:230px;">
                <asp:Label ID="lblphoneno" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td colspan="2" width="30%" style="border-bottom:2px solid #000000; border-top:2px solid #000000; border-right:2px solid #000000;">Hypothecated to:
                <asp:Label ID="lblHypothecated" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="30%" style="border-bottom:2px solid #000000; border-top:2px solid #000000; background-color:#92D050">
                <asp:Label ID="lblName" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>
            <tr height="30px;">
                <td colspan="3" width="40%" style=" text-align:center; border-right:2px solid #000000; padding-left:230px;">
                <asp:Label ID="lblCEmailaddress" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td colspan="3" width="60%" style="border-bottom:2px solid #000000; font-style:italic;">(To Validate Any Correction, Changes, Addition,
                <asp:Label ID="lbltovalidcorrection" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>
             <tr height="30px;">
                <td colspan="3" width="40%" style=" text-align:left; border-top:2px solid #000000; border-right:2px solid #000000;"">
                <asp:Label ID="lblcomwebside" runat="server" ForeColor="Blue"></asp:Label>
                <p style="font-size:15px; color:#2E51B6;">For Finance:&nbsp;&nbsp;&nbsp;<span class="block"><a class="blink" style="font-size:13px; color:white; " href="https://www.marutisuzuki.com/more-from-us/finance/"><b>Click Here.</b></a></span></p>
                </td>
                <td colspan="3" width="60%" style="border-bottom:2px solid #000000;">Deletion should be stamped and signed by,
                <asp:Label ID="lblsignby" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>
              <tr height="30px;">
                <td colspan="3" width="40%" style=" text-align:center;border-bottom:2px solid #000000; border-right:2px solid #000000; padding-left:230px;">
                <asp:Label ID="Label1" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td colspan="3" width="60%" style="border-bottom:2px solid #000000;">AuthorisedSignatoryof:
                <asp:Label ID="lblAuthorisedSign" runat="server" ForeColor="Blue">Prem Motors Pvt. Ltd.</asp:Label>
                </td>
            </tr>
            <tr height="30px;">
                <td colspan="3" width="40%" style=" text-align:center; border-bottom:2px solid #000000; padding-left:230px; font-style:oblique;"><span><b>Date:-</b></span>
                </td>
                <td colspan="2" width="30%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;">
                <asp:Label ID="lbl" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="30%" style="border-bottom:2px solid #000000;">
                <asp:Label ID="lblDate" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>
            
            <tr height="30px;">
                <td style="border-bottom:2px solid #000000;font-family:Arial Black;color:#231F20" colspan="6" align="center">CUSTOMER INFORMATION</td>
            </tr>
            <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Customer Name:</span><br /><asp:Label ID="lblFtitle" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-right:2px solid #000000; border-bottom:2px solid #000000;"><b><asp:Label ID="lblCustName" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lblFName" runat="server" ForeColor="Blue"></asp:Label>
                </td>
               
                <td width="25%" style="border-bottom:2px solid #000000;">Financier:
                <asp:Label ID="lblFinancier" runat="server" ForeColor="Blue"></asp:Label>
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Mobile No:</span><br /><asp:Label ID="Label2" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-right:2px solid #000000; border-bottom:2px solid #000000;"><b><asp:Label ID="lblmobile" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl24" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Email ID:</span><br /><asp:Label ID="Label5" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-right:2px solid #000000; border-bottom:2px solid #000000;"><b><asp:Label ID="lblEmailID" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl23" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>City:</span><br /><asp:Label ID="Label7" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-right:2px solid #000000; border-bottom:2px solid #000000;"><b><asp:Label ID="lblCity" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl22" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Address:</span><br /><asp:Label ID="Label9" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-right:2px solid #000000; border-bottom:2px solid #000000;"><b><asp:Label ID="lblAddress" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl21" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
            <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Model With Fuel:</span><br /><asp:Label ID="Label11" runat="server"></asp:Label></td>
                <td colspan="4" width="65%"style=" border-bottom:2px solid #000000; border-right:2px solid #000000; background-color:#FFFF00;"><b><asp:Label ID="lblModel" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl20" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Variant:</span><br /><asp:Label ID="Label13" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-bottom:2px solid #000000; border-right:2px solid #000000; background-color:#FFFF00;"><b><asp:Label ID="lblVariant" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl19" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Color:</span><br /><asp:Label ID="Label15" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style="border-bottom:2px solid #000000; border-right:2px solid #000000; background-color:#FFFF00;"><b><asp:Label ID="lblColour" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl18" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
             <tr>
                <td width="10%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Profession Type:</span><br /><asp:Label ID="Label18" runat="server"></asp:Label></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000; border-right:2px solid #000000;"><b><asp:Label ID="lblfueltype" runat="server" ForeColor="Blue"></asp:Label></b>
                    <br /><asp:Label ID="lbl2" runat="server" ForeColor="Blue"></asp:Label>
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
                </td>
            </tr>
        
        </table>
            </fieldset> 
        
        <table width="100%">
         <tr height="3px;">
                <td width="50%" style="border-bottom:2px solid #000000; font-style:oblique; font-family:Arial Black;color:#231F20"><b>PARTICULARS</b></td>
                <td width="50%" style="border-bottom:2px solid #000000; border-left:2px solid #000000; font-style:oblique; font-family:Arial Black;color:#231F20" align="center"><b>COSTING</b></td>
            </tr>
            </table>
            <table width="100%">
         <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Ex-Showroom Price:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblexshowroomprice" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
            <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>ConsumerOffer:</span><br /><span>ExchangeOffer:</span><br /><span>CorporateOffer:</span><br /><span><b>Total Discount:</b></span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblConsOffer" runat="server" ForeColor="Blue"></asp:Label><br /><asp:Label ID="lblExchangeoffer" runat="server" ForeColor="Blue"></asp:Label><br /><asp:Label ID="lblCorporoffer" runat="server" ForeColor="Blue"></asp:Label><br /><asp:Label ID="lbldiscount" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
            <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Cost Of Vehicle:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblcostofVehicle" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Insurance:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblinsurance" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Extended Warranty:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblextendedwarranty" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Accessories:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblAccessories" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>RTO:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblRTO" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Loyalty Card:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblloyaltyCard" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>Fast Tag:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lblFastTag" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><span>TCS Charges:</span></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lbltcscharges" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
             <tr>
                <td width="21%" style="border-bottom:2px solid #000000; border-right:2px solid #000000;"><b><span>Total Amount:</span></b></td>
                <td colspan="4" width="65%" style=" border-bottom:2px solid #000000;">
                </td>
                <td width="25%" style="border-bottom:2px solid #000000;">
              <b><asp:Label ID="lbltotalamount" runat="server" ForeColor="Blue"></asp:Label></b>
                </td>
            </tr>
            </table>
            <div>
            <table>
            <tr>
            <td style="font-size:14px;">
            <b>Terms & Condition.</b><br />
            1. Mode of payment:By DD/pay order in favour of <b>PREM MOTORS PVT. LTD,</b> payable at Gwalior.<br />
            2.Prices & Schemes ruling at the time of delivery will be applicable.<br />
            3.Change in Prices are at the direction of <b>MARUTI/PREM MOTORS PVT.LTD</b><br />
            4.Prices are inclusive of Taxes Wherever applicable.TCS@ 1% is applicable as per Government Norms. <br />
            5.<b>RTO</b>Tax inclusive.<br />
            6.Price subject to change without notice if there is a change in Govt.taxes.<br />
            7.This performa is valid till month end from the date of issue.<br />
            8.Vehicle delivery after receipt of full payment, RTO passing and RegistrationNumber Only.<br />
            9.The delivery of the Vehicle is subject to the Right of MSIL to change Model, Specification & Features without prior Notice.<br />
            10.Our rest terms and Condition will be the same as mentioned in Our Booking Form.<br />
            11.All disputes are subject to Gwalior Jurisdiction only/-<br />
            12.<b>RTGS DETAILS:</b>

            </td>
            </tr>
            </table>
            </div>
        <div style="margin-top:10px;"></div>   
        <table width="100%">
           <tr>
               <td width="18%"><b><span>RM Name:</span></b></td>
                <td width="82%" colspan="5"><asp:Label ID="lblExecutiveName" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td width="19%"><b><span>SRM Name:</span></b></td>
                <td width="31%"><asp:Label ID="lblPreparedBy" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="50%" colspan="2" align="left"><b>for(Prem Motors Pvt. Ltd.)</b></td>
            </tr>
            <tr>
                <td width="19%"></td>
                <td width="31%"><asp:Label ID="Label3" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>
            <tr>
                <td width="19%"></td>
                <td width="31%"><asp:Label ID="Label4" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>
       <%--     <tr>
                <td width="50%" style="border-right:solid 2px #000000;"></td>
                <td width="31%"><asp:Label ID="Label6" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>--%>
       <%--      <tr>
                <td width="50%" style="border-right:solid 2px #000000;"></td>
                <td width="31%"><asp:Label ID="Label8" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>--%>
             <tr>
                <td width="50%">
                <br />
                </td>
                <td width="31%"><asp:Label ID="Label10" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>
             <tr>
                <td width="50%"></td>
                <td width="31%"><asp:Label ID="Label12" runat="server" Text='<%# Session["UserId"]%>'></asp:Label></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>
             <tr>
                <td width="50%"></td>
                <td width="31%"></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>
            <tr>
                <td width="50%" style="border-right:solid 2px #000000; padding-left:260px; font-size:12px; color:#2E51AE; font-family: red serif;"><img src="images/www.jpg" width="30px" alt="#" />Visit us at: <b>WWW.</b><b style="color:#ED1C24;">Prem</b><b>Motors.Com</b></td>
                <td width="31%"><span style="color:#2E51AE; font-size:12px; padding-left:15px;"><img src="images/phone.jpg" width="20px" alt="#" />Call Us at:</span></br><span style="padding-left:25px; color:#2E51AE"><b>77338-00000</b></span></td>
                <td width="15%" colspan="2" align="right"></td>
            </tr>
       </table>
       <table width="100%">
       <tr>
       <td style="font-family:inherit; font-style:italic; color:#2E3192"><b>D E L H I-</b><b> H A R Y A N A-</b><b> M A D H Y A P R A D E S H-</b><b>R A J A S T H A N-</b><b> U T T A R A K H A N D-</b><b> U T T A R P R A D E S H</b></td>
       </tr>
       </table>
       <div style="margin-top:10px;"></div>
     </div>
        <div style="float:left;">
     
            </div>
        </div>
        
    </form>
</body>
</html>
