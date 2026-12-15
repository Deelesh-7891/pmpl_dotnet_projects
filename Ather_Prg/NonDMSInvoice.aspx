<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NonDMSInvoice.aspx.cs" Inherits="CounterSale" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .textbox {
            width: 100%;
            height: 8px;
            padding: 10px 15px;
            border: 1px solid #ccc;
            border-radius: 4px;
            background-color: #CDEB95;
            font-size: 16px;
            resize: none;
        }
    </style>
    <style type="text/css">
      .Dropdown {
             width: 100%;
            height: 8px;
            padding: 10px 15px;
            border: 1px solid #ccc;
            border-radius: 4px;
            background-color: #FEF461;
            font-size: 12px;
            resize: none;
        }
    </style>
     <style type="text/css">
        .button {
            width: 100%;
            height: 8px;
            padding: 10px 15px;
            border: 1px solid #ccc;
            border-radius: 4px;
            background-color: #f8f8f8;
            font-size: 16px;
            resize: none;
        }
    </style>
       <style type="text/css">
        .special {
            width: 70px;
            height: 15px;
            /*padding: 12px 20px;*/
            border: 1px solid #ccc;
            border-radius: 4px;
            background-color: #D0C1C4;
            font-size: 16px;
            resize: none;
        }
    </style>
    <style>
.new {
  display: inline-block;
  padding: 5px 10px;
  font-size: 18px;
  cursor: pointer;
  text-align: center;
  text-decoration: none;
  outline: none;
  color: #fff;
  background-color: #FEF461;
  border: none;
  border-radius: 15px;
  box-shadow: 0 9px #999;
}

.new:hover {background-color: #20388E}

.new:active {
  background-color: #CDEB95;
  box-shadow: 0 5px #666;
  transform: translateY(4px);
}
</style>
</head>
<body>
    <form id="form1" runat="server">
    <div style="background-color:#FFFBDE; padding-left:35px; padding-right:35px; border-style:solid; background-color:#20388E; width:95%;">
    <div style=" background-color:#FFFBDE;">
        <div style=" border-style:inherit; width:100%; background-color:#20388E;">
            <asp:Label ID="lbl_msg" runat="server" ></asp:Label>
        <h1 style="text-align:left; font-size:15px; color: #2929a3; border-color:green; border-style: groove; width:180px; background-color:#ffb900;">COUNTER SALE DETAIL</h1>
            </div>
        <table style="color:#717EAA; background-color:#FFFBDE; width:100%;">
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    Bill Type:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_billtype" runat="server" CssClass="Dropdown" Width="130px" Height="10px">
                         <asp:ListItem Value="0">Select Bill Type</asp:ListItem>
                                          <asp:ListItem>Cash Sale</asp:ListItem>
                                          <asp:ListItem>CREDIT SALE</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Bill Number:
                </td>
                <td>
                    <asp:TextBox ID="txt_billNo" runat="server" CssClass="button" Width="100px" Height="5px"></asp:TextBox>
                </td>
                <td>
                    Date:
                </td>
                <td>
                    <asp:TextBox ID="txt_Date" runat="server" CssClass="textbox" placeholder="DD-MM-YYYY" Width="130px" Height="5px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                 <td>
                    &nbsp;
                </td>
                <td>
                    Payment Mode:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_paymentmode" runat="server" CssClass="Dropdown" Width="130px" Height="5px">
                         <asp:ListItem Value="0">Select Payment Mode</asp:ListItem>
                                          <asp:ListItem>CASH</asp:ListItem>
                                          <asp:ListItem>BEBIT/CREDIT CARD</asp:ListItem>
                                          <asp:ListItem>NEFT/RTGS</asp:ListItem>
                                          <asp:ListItem>IMPS</asp:ListItem>
                                          <asp:ListItem>INSTA MOZO</asp:ListItem>
                                          <asp:ListItem>CHEQUE</asp:ListItem>
                                          <asp:ListItem>PAYTM</asp:ListItem>
                                          <asp:ListItem>OTHER</asp:ListItem>
                    </asp:DropDownList>
                </td>
                 <td>
                    &nbsp;
                </td>
                <td>
                    Customer Segment:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_segment" runat="server" CssClass="Dropdown" Width="200px" Height="5px"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                 <td>
                    &nbsp;
                </td>
                <td>
                    Receipt No:
                </td>
                <td>
                    <asp:TextBox ID="txt_receiptno" runat="server" CssClass="button" Width="100px" Height="5px"></asp:TextBox>
                </td>
                 <td>
                    &nbsp;
                </td>
                <td>
                    Customer Name:
                </td>
                <td>
                    <asp:TextBox ID="txt_CustName" runat="server" CssClass="textbox" Width="250px" Height="5px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    Sale Type:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_Saletype" runat="server" CssClass="Dropdown" Width="130px" Height="5px">
                        <asp:ListItem Value="0">Select Payment Mode</asp:ListItem>
                                          <asp:ListItem>Local Sale</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Store:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_store" runat="server" CssClass="button" Width="130px" Height="5px"></asp:DropDownList>
                </td>
                <td>
                    Mobile Number:
                </td>
                <td>
                    <asp:TextBox ID="txt_mobno" runat="server" CssClass="textbox" Width="130px" Height="5px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    Customer ID
                </td>
                <td>
                    <asp:TextBox ID="txt_custid" runat="server" CssClass="button" Width="130px" Height="5px"></asp:TextBox>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Discount Value:
                </td>
                <td>
                <asp:TextBox ID="txt_discountvalue" runat="server" CssClass="button" Width="130px" Height="5px"></asp:TextBox>
               </td>
                <td>
                    Discount Amount:
                </td>
                <td>
                    <asp:TextBox ID="txt_discountamount" runat="server" CssClass="textbox" Width="130px" Height="5px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    Pick Ticket Number:
                </td>
                <td>
                    <asp:TextBox ID="txt_ticketno" runat="server" CssClass="textbox" Width="130px" Height="5px"></asp:TextBox>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    Discount Category:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_discountCategory" runat="server" CssClass="Dropdown" Width="130px" Height="5px"></asp:DropDownList>
                </td>
                <td>
                    Bill Value:
                </td>
                <td>
                    <asp:TextBox ID="txt_billvalue" runat="server" CssClass="textbox" Width="130px" Height="5px"></asp:TextBox>
                </td>
            </tr>
           <tr>
               <td>
                   &nbsp;
               </td>
               <td>
                   Discount Indicator:
               </td>
               <td>
                   <asp:DropDownList ID="ddl_discountindicator" runat="server" CssClass="Dropdown" Width="130px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   &nbsp;
               </td>
               <td>
                   Place of Supply:
               </td>
               <td>
                   <asp:TextBox ID="txt_placeofsupply" runat="server" CssClass="button" Width="130px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   VIN
               </td>
               <td>
                   <asp:TextBox ID="txt_vin" runat="server" CssClass="button" Width="130px" Height="5px"></asp:TextBox>
               </td>
           </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    Base Value
                </td>
                <td>
                    <asp:TextBox ID="txt_basevalue" runat="server" CssClass="textbox" Width="130px" Height="5px"></asp:TextBox>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    PAN NO:
                </td>
                <td>
                    <asp:TextBox ID="txt_panno" runat="server" CssClass="button" Width="130px" Height="5px"></asp:TextBox>
                </td>
                <td>
                    Model:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_model" runat="server" CssClass="Dropdown" Width="130px" Height="5px"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    Remarks:
                </td>
                <td>
                    <asp:TextBox ID="txt_remarks" runat="server" CssClass="button" Width="130px" Height="5px"></asp:TextBox>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    TCS
                </td>
                <td>
                   <asp:DropDownList ID="ddl_tcs" runat="server" CssClass="Dropdown" Width="130px" Height="5px"></asp:DropDownList>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:CheckBox ID="cbx_select" runat="server" Height="5px" /> Loyalty Points to be Awarded
                </td>
                <td>
                    <asp:Button ID="btn_creditcard" runat="server" Text="Credit Card Detail" Width="80px" />
                </td>
            </tr>
        </table>
        </div>
        <div>
            <div style=" border-style:inherit; width:100%; background-color:#20388E;">
            <h1 style="text-align:left; font-size:13px; color: #2929a3; border-color:green; border-style: groove; width:180px; background-color:#ffb900;">CUSTOMER ORDER DETAIL</h1>
                </div>
            <table style="color:#717EAA; background-color:#FFFBDE; width:100%;">
                <tr>
                    <td>

                    </td>
                </tr>
                <tr>
                    <th>
                        CO Number
                    </th>
                  <%--  <td>
                        &nbsp;
                    </td>--%>
                    <th>
                        CO Date
                    </th>
                   <%-- <td>
                        &nbsp;
                    </td>--%>
                    <th>
                        Customer Ref Number
                    </th>
                   <%-- <td>
                        &nbsp;
                    </td>--%>
                    <th>
                        Sales Consultant
                    </th>
                </tr>
               <tr>
                   <td>
                      <asp:TextBox ID="txt_Corow1" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                   <%--<td>
                       &nbsp;
                   </td--%>
                    <td>
                      <asp:TextBox ID="txt_codaterow1" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                  <%-- <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_coreferrow1" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                   <%--<td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_saleconrow1" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
               </tr>
                <tr>
                   <td>
                      <asp:TextBox ID="txt_Corow2" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                 <%--  <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_codaterow2" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                  <%-- <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_coreferrow2" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                  <%-- <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_saleconrow2" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
               </tr>
                <tr>
                   <td>
                      <asp:TextBox ID="txt_Corow3" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                  <%-- <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_codaterow3" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                  <%-- <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_coreferrow3" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
                 <%--  <td>
                       &nbsp;
                   </td>--%>
                    <td>
                      <asp:TextBox ID="txt_saleconrow3" runat="server" CssClass="textbox" Width="250px"></asp:TextBox>
                   </td>
               </tr>

            </table>
       </div>
   <div>
       <div style=" border-style:inherit; width:100%; background-color:#20388E;">
       <h1 style="text-align:left; font-size:13px; color: #2929a3; border-color:green; border-style: groove; width:100px; background-color:#ffb900;">PART DETAILS</h1>
           </div>
       <table style="color:#717EAA; background-color:#FFFBDE;">
           <tr>
               <td>Part Number</td>
               <td>
                   <asp:TextBox ID="txt_partNo" runat="server" Width="154px"></asp:TextBox>
               </td>
                <td>Selling Price</td>
               <td>
                   <asp:TextBox ID="txt_sellingprice" runat="server" Width="160px"></asp:TextBox>
               </td>
                <td>Bill Quantity</td>
               <td>
                   <asp:TextBox ID="txt_billQuantity" runat="server" Width="160px"></asp:TextBox>
               </td>
                <td>Bill Type</td>
               <td>
                   <asp:DropDownList ID="ddl_billtype2" runat="server" Width="160px">
                         <asp:ListItem Value="0">Select Bill Type</asp:ListItem>
                                          <asp:ListItem>Individual</asp:ListItem>
                                          <asp:ListItem>Local</asp:ListItem>
                   </asp:DropDownList>

               </td>
                <td>Disc %</td>
               <td>
                   <asp:TextBox ID="txt_disc" runat="server" Width="160px"></asp:TextBox>
               </td>
               <td>
                   <asp:Button ID="btn_Add" runat="server" Text="Add" OnClick="btn_Add_Click" />
               </td>
           </tr>
           <tr>
               <asp:GridView ID="GrdDetail" runat="server" Width="100px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" AutoGenerateColumns="false">
                       <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                       <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                       <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                       <RowStyle BackColor="White" ForeColor="#003399" />
                       <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                       <SortedAscendingCellStyle BackColor="#EDF6F6" />
                       <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                       <SortedDescendingCellStyle BackColor="#D6DFDF" />
                       <SortedDescendingHeaderStyle BackColor="#002876" />
                       <Columns>
                            <asp:TemplateField HeaderText="SNO">
                              <ItemTemplate>
                                  <%--<asp:Label ID="PartNumber" maxLength="50" Text='<%# Eval("PartNumber") %>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                          <asp:TemplateField HeaderText="PartNumber">
                              <ItemTemplate>
                                  <asp:Label ID="PartNumber" maxLength="50" Text='<%# Eval("PartNumber") %>' runat="server" Enabled="false"></asp:Label>
                              </ItemTemplate>
                          </asp:TemplateField>
                           <asp:TemplateField HeaderText="MRP">
                              <ItemTemplate>
                                  <%--<asp:Label ID="MRP" maxLength="50" Text='<%# Eval("MRP") %>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                           <asp:TemplateField HeaderText=" SellingPrice">
                              <ItemTemplate>
                                   <asp:Label ID="SellingPrice" maxLength="50" Text='<%# Eval("SellingPrice") %>' runat="server" Enabled="false"></asp:Label>
                              </ItemTemplate>
                          </asp:TemplateField>
                            <asp:TemplateField HeaderText="StoreBinLocation">
                              <ItemTemplate>
                                 <%-- <asp:Label ID="StoreBinLocation" maxLength="50" Text='<%# Eval("StoreBinLocation") %>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                            <asp:TemplateField HeaderText="BillQuantity">
                              <ItemTemplate>
                                  <asp:Label ID="BillQuantity" maxLength="50" Text='<%# Eval("BillQuantity") %>' runat="server" Enabled="false"></asp:Label>
                              </ItemTemplate>
                          </asp:TemplateField>
                            <asp:TemplateField HeaderText="BillType">
                              <ItemTemplate>
                                  <asp:Label ID="BillType" maxLength="50" Text='<%# Eval("BillType") %>' runat="server" Enabled="false"></asp:Label>
                              </ItemTemplate>
                          </asp:TemplateField>
                           <asp:TemplateField HeaderText="Disc%">
                              <ItemTemplate>
                                  <asp:Label ID="Disc" maxLength="50" Text='<%# Eval("Disc%")%>' runat="server" Enabled="false"></asp:Label>
                              </ItemTemplate>
                          </asp:TemplateField>
                            <asp:TemplateField HeaderText="Value">
                              <ItemTemplate>
                                 <%-- <asp:Label ID="Value" maxLength="50" Text='<%# Eval("Value")%>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                             <asp:TemplateField HeaderText="HSNNumber">
                              <ItemTemplate>
                              <%--     <asp:Label ID="HSNNumber" maxLength="50" Text='<%# Eval("HSNNumber")%>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                            <asp:TemplateField HeaderText="Identification Number">
                              <ItemTemplate>
                                   <%--<asp:Label ID="IdentificationNumber" maxLength="50" Text='<%# Eval("IdentificationNumber")%>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                            <asp:TemplateField HeaderText="WarrantyExpiryDate">
                              <ItemTemplate>
                                 <%-- <asp:Label ID="WarrantyExpiryDate" maxLength="50" Text='<%# Eval("Warranty Expiry Date")%>' runat="server" Enabled="false"></asp:Label>--%>
                              </ItemTemplate>
                          </asp:TemplateField>
                       </Columns>
                    </asp:GridView>
           </tr>
          <%-- <tr>
               <th>
                   Srl No
               </th>
               <th>
                   Part Number
               </th>
               <th>
                   MRP
               </th>
               <th>
                   Selling Price
               </th>
               <th>
                   Store Bin Location
               </th>
               <th>
                   Bill Quantity
               </th>
               <th>
                   Bill Type
               </th>
               <th>
                   Disc %
               </th>
               <th>
                   Disc Amt
               </th>
               <th>
                   Value
               </th>
               <th>
                   HSN Number
               </th>
               <th>
                   Identification Number
               </th>
               <th>
                   Warranty Expiry Date
               </th>
           </tr>
           <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow1" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow1" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow1" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow1" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow1" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow1" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow1" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow1" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow1" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow1" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow1" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow1" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow1" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>
            <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow2" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow2" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow2" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow2" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow2" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow2" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow2" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow2" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow2" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow2" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow2" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow2" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow2" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>
           <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow3" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow3" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow3" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow3" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow3" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow3" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow3" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow3" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow3" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow3" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow3" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow3" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow3" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>
           <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow4" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow4" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow4" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow4" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow4" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow4" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow4" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow4" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow4" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow4" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow4" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow4" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow4" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>
            <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow5" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow5" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow5" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow5" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow5" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow5" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow5" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow5" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow5" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow5" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow5" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow5" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow5" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>
             <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow6" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow6" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow6" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow6" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow6" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow6" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow6" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow6" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow6" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow6" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow6" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow6" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow6" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>
             <tr>
               <td>
                   <asp:TextBox ID="txt_SrNorow7" runat="server" CssClass="textbox" Width="5px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_partnorow7" runat="server" CssClass="Dropdown" Width="50px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_mrprow7" runat="server" CssClass="textbox" Width="30px" Height="5px"></asp:TextBox>
               </td>
               <td>
                  <asp:TextBox ID="txt_sellingpricerow7" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_storebinlocrow7" runat="server" CssClass="textbox" Width="100px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_billquantrow7" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:DropDownList ID="ddl_billtyperow7" runat="server" CssClass="Dropdown" Width="70px" Height="5px"></asp:DropDownList>
               </td>
               <td>
                   <asp:TextBox ID="txt_discrow7" runat="server" CssClass="button" Width="30px" Height="5px" ></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_discamountrow7" runat="server" CssClass="textbox" Width="40px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_Valuerow7" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_HSNNorow7" runat="server" CssClass="textbox" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_identificationnorow7" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
               <td>
                   <asp:TextBox ID="txt_warrantexpdarow7" runat="server" CssClass="button" Width="70px" Height="5px"></asp:TextBox>
               </td>
           </tr>--%>
       </table>
   </div>
        <div>
            <table style="width=100%; color:#717EAA; background-color:#FFFBDE;">
                  <tr>
               <td>
                   &nbsp;
               </td>
           </tr>
           <tr>
               <td>
                   Part Description
               </td>
               <td>
                   &nbsp;
               </td>
               <td>
                   <asp:TextBox ID="txt_partdescription" runat="server" CssClass="special" Width="200px" Height="15px"></asp:TextBox>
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
               <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;
                   Total Bill amount exclusive of all taxes & charges
               </td>
               <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:TextBox ID="txt_totalbillamount" runat="server" CssClass="textbox" Width="80px"></asp:TextBox>
               </td>
           </tr>
                <tr>
                    <td>
                        Margin Cateogry
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:TextBox ID="txt_marcategory" runat="server" CssClass="textbox" Width="70px"></asp:TextBox>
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
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        Current Stock
                    </td>
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txt_Currstock" runat="server" CssClass="textbox" Width="50px"></asp:TextBox>
                    </td>
                </tr>
              <%--  <tr>
                    <td>
                                  <b style="text-align:center; padding-left:200px;">@ 2022 Maruti Suzuki India Limited</b>
                    </td>
                </tr>--%>
       <%-- <tr style="margin-right:200px;">
            <td>
                Allocated Quantity
            </td>
            <td>
                <asp:TextBox ID="txt_allocqiantity" runat="server" Width="70px" CssClass="textbox"></asp:TextBox>
            </td>
        </tr>--%>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td>
                      <asp:Button ID="btn_Save" runat="server" CssClass="new" Text="Save" OnClick="btn_Save_Click" />
                     </td> <td>
                       <asp:Button ID="btn_Cancel" runat="server" CssClass="new" Text="Cancel" />
                    </td>
                    <td>
                        <asp:Button ID="btn_print" runat="server" CssClass="new" Text="Print" OnClick="btn_print_click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>
