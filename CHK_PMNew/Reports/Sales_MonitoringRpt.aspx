<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Sales_MonitoringRpt.aspx.cs" Inherits="Master_Items" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script type="text/javascript">
     $(function () {
         $("#<%=txtFromDate.ClientID %>").datepicker();
         $("#<%=txtToDate.ClientID %>").datepicker();
        
     });
    </script>
<div style="min-height: 540px;">

        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                    <div class="divhead" style="width: 140px; float: left;">
                        Sales Monitoring Report
                    </div>
                    <div style="float: right; width: 40px;">
                        <a href="../adminpanel/Default.aspx">
                            <img src="../images/close.gif" alt="" border="0" /></a>
                    </div>
                </td>
            </tr>
           
            <tr>
                <td align="left" style="font-size: 12px; color: #666;">
                </td>
            </tr>

            <tr>
                <td>
                <asp:DropDownList ID="DrpRegion" runat="server" AutoPostBack="true" CssClass="txtbox" OnSelectedIndexChanged="DrpRegion_SelectedIndexChanged"></asp:DropDownList>
                <asp:DropDownList ID="DrpLocation" runat="server" CssClass="txtbox"></asp:DropDownList>
                    <asp:DropDownList ID="DrpVehGroupCode" runat="server" CssClass="txtbox" AutoPostBack="True" onselectedindexchanged="drpcat_SelectedIndexChanged"></asp:DropDownList>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total Products :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>
             <tr>
                <td colspan="2">
                       <asp:TextBox ID="txtCustId" runat="server" placeholder="Customer Id" CssClass="txtbox" Width="220px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                       <asp:TextBox ID="txtChassisNumber" runat="server" placeholder="Chassis Number" CssClass="txtbox" Width="220px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                               From Date:&nbsp;<asp:TextBox ID="txtFromDate" runat="server" CssClass="txtbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                               To Date:&nbsp;<asp:TextBox ID="txtToDate" runat="server" CssClass="txtbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                        
                      <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn" onclick="btnsearch_Click"/>
                      <asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" CssClass="btn" onclick="btnExporttoExcel_Click"/>
                </td>
            </tr>
            <tr>
                <td colspan="2">      
                       <asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False" Width="100%" 
                           AllowPaging="true" PageSize="25" GridLines="Both" CellSpacing="0" 
                           CellPadding="3" OnPageIndexChanging="Grd_PageIndexChanging" 
                           onrowdatabound="Grd_RowDataBound" ForeColor="White">
                        <HeaderStyle CssClass="grdheading" />
                        <%--<RowStyle CssClass="grdsubheading" />--%>
                        <%--<AlternatingRowStyle CssClass="grdsubheadingalter" />--%>
                        <Columns>
                           <%-- <asp:TemplateField>
                                <HeaderTemplate>
                                    <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" type="checkbox" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" ToolTip="Select Which you want to delete" /><asp:Label
                                        ID="lblid" Visible="false" runat="server" Text='<%# Eval("ProductId") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20px" HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                           <%-- <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <a rel="example_group" href='<%#"../upload/"+Eval("PictureUrl")%>'><img id="imgProd1" src="../upload/<%# Eval("PictureUrl")%>" onerror="this.onerror=null; this.src='../images/noimages.jpg';" height="50" /></a>
                                </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                             <asp:TemplateField HeaderText="Loc. Code">
                                <ItemTemplate>
                                    <%# Eval("Location_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CHKListNo">
                                <ItemTemplate>
                                    <%# Eval("CHKListNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CHKListDate">
                                <ItemTemplate>
                                     <%# Eval("CHKListDate","{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CustomerType">
                                <ItemTemplate>
                                    <%# Eval("CustomerType")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="DMSInvoiceNo">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DMSInvoiceDate">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Model_Group">
                                <ItemTemplate>
                                    <%# Eval("Model_Group")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="VariantCode">
                                <ItemTemplate>
                                    <%# Eval("VariantCode")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Color Des.">
                                <ItemTemplate>
                                    <%# Eval("ColorDescription")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                                
                            <asp:TemplateField HeaderText="VIN">
                                <ItemTemplate>
                                    <%# Eval("VIN")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Chassis No.">
                                <ItemTemplate>
                                    <%# Eval("ChassisNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Engine No.">
                                <ItemTemplate>
                                    <%# Eval("EngineNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CustId">
                                <ItemTemplate>
                                    <%# Eval("CustId")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CUSTOMER_NAME">
                                <ItemTemplate>
                                    <%# Eval("CUSTOMER_NAME")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="MobileNo">
                                <ItemTemplate>
                                    <%# Eval("MobileNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DSE_1">
                                <ItemTemplate>
                                    <%# Eval("DSE_1")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="DSE_2">
                                <ItemTemplate>
                                    <%# Eval("DSE_2")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Team_Leader">
                                <ItemTemplate>
                                    <%# Eval("Team_Leader")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="FINANCER">
                                <ItemTemplate>
                                    <%# Eval("FINANCER")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="FINANCERBranch">
                                <ItemTemplate>
                                    <%# Eval("FINANCERBranch")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="LoanType">
                                <ItemTemplate>
                                    <%# Eval("LoanType")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="DOAmount">
                                <ItemTemplate>
                                    <%# Eval("DOAmount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PayoutAmount">
                                <ItemTemplate>
                                    <%# Eval("PayoutAmount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Corp_Description">
                                <ItemTemplate>
                                    <%# Eval("Corp_Description")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Ex_Showroom">
                                <ItemTemplate>
                                    <%# Eval("Ex_Showroom")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Corp_Amount">
                                <ItemTemplate>
                                    <%# Eval("Corp_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cons_Offer">
                                <ItemTemplate>
                                    <%# Eval("Cons_Offer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Exch_Offer">
                                <ItemTemplate>
                                    <%# Eval("Exch_Offer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Addnl_Offer">
                                <ItemTemplate>
                                    <%# Eval("Addnl_Offer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="MSSF Offer">
                                <ItemTemplate>
                                    <%# Eval("MSSFOffer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Cost_OfVehicle">
                                <ItemTemplate>
                                    <%# Eval("Cost_OfVehicle")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="TCS_Deduction">
                                <ItemTemplate>
                                    <%# Eval("TCS_Deduction")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Insu_Type">
                                <ItemTemplate>
                                    <%# Eval("Insu_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Insu_Amount">
                                <ItemTemplate>
                                    <%# Eval("Insu_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="EW_Type">
                                <ItemTemplate>
                                    <%# Eval("EW_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="EW_Amount">
                                <ItemTemplate>
                                    <%# Eval("EW_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="RTP_Type">
                                <ItemTemplate>
                                    <%# Eval("RTP_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="RTO_Amount">
                                <ItemTemplate>
                                    <%# Eval("RTO_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="MGA_Scheme">
                                <ItemTemplate>
                                    <%# Eval("MGA_Scheme")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="MGA_Amount">
                                <ItemTemplate>
                                    <%# Eval("MGA_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Loyalty Card">
                                <ItemTemplate>
                                    <%# Eval("AutoCard_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Mela Transit Chrg">
                                <ItemTemplate>
                                    <%# Eval("MCP_Charges")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="CCP Chrg">
                                <ItemTemplate>
                                    <%# Eval("MCDParkChrg")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="HPN Charges">
                                <ItemTemplate>
                                    <%# Eval("HPNChrg")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="FastTag_Amount">
                                <ItemTemplate>
                                    <%# Eval("FastTag_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="OnRoad_Amount">
                                <ItemTemplate>
                                    <%# Eval("OnRoad_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                    <%# Eval("CHKDescription")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Chk Status">
                                <ItemTemplate>
                                    <%# Eval("CHKStatus")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tot Recd Payment">
                                <ItemTemplate>
                                    <%# Eval("totrecd")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="BalAmt">
                                <ItemTemplate>
                                    <%# Eval("BalAmt")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                           <%-- <asp:TemplateField HeaderText="Total Amount">
                                <ItemTemplate>
                                    <%# Eval("ChassisNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="80px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Barcode">
                                <ItemTemplate>
                                    <%# Eval("EngineNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="80px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                     <asp:Label ID="lblBalQty" runat="server" Text='<%# Eval("CHKDescription") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

