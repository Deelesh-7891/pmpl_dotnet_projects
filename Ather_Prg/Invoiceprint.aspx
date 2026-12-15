<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Invoiceprint.aspx.cs" Inherits="Invoiceprint" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div >
            <table>
                <tr>
                         <td style="padding-left:40px;">
                <h5>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    ORIGINAL FOR RECIPIENT/DUPLICATE FOR TRANSPORTER/TRIPLICATE FOR SUPPLIER <br />
             &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     DD MOTORS PVT. LTD.<br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    MAYAPURI DELHI, <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    DELHI <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    PIN:    CIN: <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    Contact No:      <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    GST Registration No:         <br />
              </h5>
            </td>
                   
                </tr>
            </table>
        </div>
        <div>
    <table>
        <tr>
           <%-- <td>
                <h5>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    ORIGINAL FOR RECIPIENT/DUPLICATE FOR TRANSPORTER/TRIPLICATE FOR SUPPLIER <br />
             &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     DD MOTORS PVT. LTD.<br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    MAYAPURI DELHI, <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    DELHI <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    PIN:    CIN: <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    Contact No:      <br />
                      &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                     &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    GST Registration No:         <br />
              </h5>
            </td>--%>
        </tr>
        <tr>
            
            <td style="border-style:initial; border-color:#CCCCCC; background-color:#CCCCCC; height:5px; width:750px; font-size:20px; text-align:center;">
                <%--<h2 align="center"> Counter Sale Tax Invoice</h2>--%>
                Counter Sale Tax Invoice
            </td>
        </tr>
    </table>
            </div>
        <table>
            <tr>
                <td>
                    Customer Code:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_CustomerId" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Invoice No:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_InvoiceNo" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
             <tr>
                <td>
                    Customer Name:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_Custname" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Date:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_Date" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
             <tr>
                <td>
                    Address:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_Address" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Sale Type:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_SaleType" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
              <tr>
                <td>
                   <%-- Address:--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <%--<asp:Label ID="Label1" runat="server" Text="XXXX" Width="300px"></asp:Label>--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Place Of Supply:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_placeofsupply" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
             <tr>
                <td>
                   <%-- Address:--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <%--<asp:Label ID="Label1" runat="server" Text="XXXX" Width="300px"></asp:Label>--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Cust.Ref:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_CustRef" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
             <tr>
                <td>
                    Contact No:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_contno" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    GatePass No:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_Gatepassno" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    State:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_statename" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    GatePass Date :
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_GatePassDate" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    State Code:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_statecode" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    PAN No:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_panno" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    GST No:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_gstno" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                   <%-- Invoice No:--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <%--<asp:Label ID="Label2" runat="server" Text="XXXX" Width="300px"></asp:Label>--%>
                </td>
            </tr>
             <tr>
                <td>
                    IRN:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_irn" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <%--Invoice No:--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                   <%-- <asp:Label ID="Label2" runat="server" Text="XXXX" Width="300px"></asp:Label>--%>
                </td>
            </tr>
             <tr>
                <td>
                    VIN NO:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_vinno" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Vehicle Model:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <asp:Label ID="lbl_vehiclemodel" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Vehicle Variant:
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_vehiclevariant" runat="server" Text="XXXX" Width="300px"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                   <%-- Invoice No:--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>

                <td>
                    <%--<asp:Label ID="Label2" runat="server" Text="XXXX" Width="300px"></asp:Label>--%>
                </td>
            </tr>
        </table>
        <table style=" border-style:initial; border-color:#CCCCCC; background-color:#CCCCCC; height:5px; width:900px;">
            <tr>
                <th>
                    Srl.
                </th>
             <th>
                 Part Number
             </th>
                <th>
                Batch
                </th>
                <th>
                    Description
                </th>
                <th>
                    HSN
                </th>
                <th>
                    CGST 
                </th>
                <th>
                    SGST <br />
                    /UTGST
                </th>
                <th>
                    Qty
                </th>
                <th>
                    Rate
                </th>
                <th>
                    Taxable <br />
                     Amount
                </th>
            </tr>
            </table>
        <table>
            <tr>
                <td>
                    <asp:Label ID="lbl_srno" runat="server" Text="XXXX"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_partno" runat="server" Text="XXXX"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_batch" runat="server" Text="XXXX"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                   <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_desc" runat="server" Text="XXXX"></asp:Label>
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_hsn" runat="server" Text="XXXX"></asp:Label>
                </td>
                 <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                <%-- <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>--%>
                 <td>
                    <asp:Label ID="lbl_cgst" runat="server" Text="XXX"></asp:Label>
                </td>
                 <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                  <td>
                    &nbsp;
                </td>
                 <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_Sgst" runat="server" Text="XXXX"></asp:Label>
                </td>
                    <td>
                    &nbsp;
                </td>
                    <td>
                    &nbsp;
                </td>
                    <td>
                    &nbsp;
                </td>
                    <td>
                    &nbsp;
                </td>
                <td>
                   &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_qty" runat="server" Text="XXX"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lbl_rate" runat="server" Text="XXX"></asp:Label>
                </td>
                 <td>
                   &nbsp;
                </td>
                 <td>
                   &nbsp;
                </td>
                 <td>
                   &nbsp;
                </td>
                  <td>
                   &nbsp;
                </td>
                <td>
                    <asp:Label ID="lbl_taxamount" runat="server" Text="XXXX"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp
                </td>
            </tr>
        </table>
        <table style="width:100%; border:1px solid #000;">
<tr>
    <td  style="width:8%;">
        Remarks
        <%-- <asp:TextBox ID="TextBox1" runat="server" Width="20px" Text=""></asp:TextBox>--%>
    </td>
    <td style="width:8%;">
        <asp:Label ID="lbl_remark" runat="server" Width="20px" Text="XXX"></asp:Label>
    </td>
    <td style="width:8%;">
        <%--Part Sub Total Amount--%>
    </td>
    <td style="width:8%; border-right:1px solid #000;">
        
    </td>
    <td>
        Part Sub Total Amount
    </td>
    <td>
        <asp:Label ID="lbl_partsubtotal" runat="server" Width="20px" Text="XXX"></asp:Label>
    </td>
</tr>
     <tr>
<td></td>
 <td></td>
 <td></td>
 <td style=" border-right:1px solid #000;"></td>
         <td>
             Part Total Taxable Amount:
         </td>
         <td>
             <asp:Label ID="lbl_totaltaxableamount" runat="server" Width="20px" Text="XXX"></asp:Label>
         </td>
  </tr>
            <tr>
                <td style=" border-bottom:1px solid #000;">
                    No Of Items
                </td>
                <td style=" border-bottom:1px solid #000;">
                    <asp:Label ID="lbl_noofitem" runat="server" Width="20px" Text="XXXX"></asp:Label>
                </td>
                <td style=" border-bottom:1px solid #000;">
                    Total Qty.
                </td>
                <td style=" border-right:1px solid #000; border-bottom:1px solid #000;">
                    <asp:Label ID="lbl_totalQty" runat="server" Width="20px" Text="XXXX"></asp:Label>
                </td>
                <td style="border-top:1px solid #000;">
                      CGST@14% <br />
                      CGST@6% <br />
                      CGST@9% <br />
                      SGST@14% <br />
                      SGST@6% <br />
                      SGST@9% <br />
                </td>
                <td style="border-top:1px solid #000;">
                   <asp:Label ID="lbl_cgst14" runat="server" Width="20px" Text="XXX"></asp:Label> <br />
                     <asp:Label ID="lbl_cgst6" runat="server" Width="20px" Text="XXX"></asp:Label> <br />
                    <asp:Label ID="lbl_cgst9" runat="server" Width="20px" Text="XXX"></asp:Label> <br />
                     <asp:Label ID="lbl_sgst14" runat="server" Width="20px" Text="XXX"></asp:Label> <br />
                     <asp:Label ID="lbl_sgst6" runat="server" Width="20px" Text="XXX"></asp:Label> <br />
                     <asp:Label ID="lbl_sgst9" runat="server" Width="20px" Text="XXX"></asp:Label> <br />
                </td>
            </tr>
            <tr>
               <td style="width:12%;">
                   Customer Signature 
               </td>
                <td>
                </td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td style="width:16%; border-bottom:1px solid #000;">

                    <%--For DD MOTORS PVT. LTD.--%>
                </td>
                <td style="border-bottom:1px solid #000;"></td>
                <td style="border-bottom:1px solid #000;"></td>
                <td style="border-right:1px solid #000; border-bottom:1px solid #000;">
                </td>
                <td style="border-top:1px solid #000; border-bottom:1px solid #000;">
                     Sub Total Amount
                  
                </td>
                <td style="border-top:1px solid #000; border-bottom:1px solid #000;">
                     <asp:Label ID="lbl_subtotalamount" runat="server" Width="20px" Text="XXX"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width:16%;">
                    For DD MOTORS PVT. LTD.
                </td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td>
                    Net Bill Amount
                </td>
                <td>
                    <asp:Label ID="lbl_netamount" runat="server" Width="20px" Text="XXX"></asp:Label>
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td>
                    <asp:Label ID="lbl_showingchar" runat="server" Width="20px" Text="XXX"></asp:Label>
                </td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td></td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
             <tr>
                <td>
                    (Authorised Signature)
                </td>
                <td></td>
                <td></td>
                <td style="border-right:1px solid #000;"></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td>
                     Printed By:
                </td>
                <td style="border-right:1px solid #000;"></td>
                <td style="padding-left:60px;">
                   Created By:
                </td>
                <td style="padding-right:60px;"> Printed On:</td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
