<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Sales_MonitoringRpt_Users.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Prem Motors Pvt. Ltd. - Sales Management System</title>
        <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.2/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.3.js"></script>
    <script src="http://code.jquery.com/ui/1.9.2/jquery-ui.js"></script>
    <style type="text/css">
        .vd-select1{
            margin:0;padding:6px 18px 6px 6px;
            width:300px;
            outline:0;
            border:1px solid #E5EAED;
            border-radius:3px;
            background-color:#FFF;
            box-shadow:none;
            color:#3A4953;
            word-break:normal;
            font-weight:400;
            font-size:15px;
            font-family:lato,"Helvetica Neue",Helvetica,Roboto,Arial,sans-serif;
            transition:all .2s;transition-property:border-color,box-shadow;
            -webkit-appearance:none;
            appearance:none;
             border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
            height: 40px;  
            background: #FFFAFA;
        }

         .vd-select2{
            margin:0;padding:6px 18px 6px 6px;
            width:133px;
            outline:0;
            border:1px solid #E5EAED;
            border-radius:3px;
            background-color:#FFF;
            box-shadow:none;
            color:#3A4953;
            word-break:normal;
            font-weight:400;
            font-size:11px;
            font-family:lato,"Helvetica Neue",Helvetica,Roboto,Arial,sans-serif;
            transition:all .2s;transition-property:border-color,box-shadow;
            -webkit-appearance:none;
            appearance:none;
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
            height: 35px;  
            background: #FFFAFA;
        }

    .textbox {  
            height: 40px;  
            padding: 0 10px;  
            border: 1px solid rgba(0, 0, 0, 0.1);  
            background: #FFFAFA;  
            background: #FFFAFA;  
            box-shadow: inset 0 0 10px rgba(255, 255, 255, 0.5);  
            font-family: 'Montserrat', sans-serif;  
            text-indent: 10px;  
            color: blue;  
            text-shadow: 0 1px 2px rgba(0, 0, 0, 0.3);  
            font-size: 15px;  
            width: 370px;  
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
}  

     .textboxprice {  
            height: 35px;  
            padding: 0 10px;  
            border: 1px solid rgba(0, 0, 0, 0.1);  
            background: #FFFAFA;  
            background: #FFFAFA;  
            box-shadow: inset 0 0 10px rgba(255, 255, 255, 0.5);  
            font-family: 'Montserrat', sans-serif;  
            text-indent: 10px;  
            color: blue;  
            text-shadow: 0 1px 2px rgba(0, 0, 0, 0.3);  
            font-size: 11px;  
            width: 90px;  
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
}

 .textbox:focus 
 {  
    box-shadow: 0 1px 0 rgba(255, 255, 255, 0.2), inset 0 1px 1px rgba(0, 0, 0, 0.1), 0 0 0 3px rgba(255, 255, 255, 0.15);  
    outline: none;  
    background: #F0E68C;  
    background: #F0E68C;  
}
 .textbox1
 {
    height: 30px; 
    width:90px; 
    padding: 0 10px;  
    border: none; 
    border:1px solid #ccc;
    background-color:#FFFFE0;
 }
 .button
 {
    background-color:#446A81;
    color:#FFF; 
    padding:12px 20px;
    cursor:pointer;
    
 }

 .button1
 {
    background-color:#446A81;
    color:#FFF; 
    padding:12px 20px;
    cursor:pointer;
   
 }
</style>

       <script type="text/javascript">
     $(function () {
         $("#<%=txtFromDate.ClientID %>").datepicker();
         $("#<%=txtToDate.ClientID %>").datepicker();
        
     });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div style="width: 100%; float: left; border-bottom: solid 2px #ccc;">
    <div class="divhead" style="width: 260px; float: left;">
                        <h2>Sales Monitoring Report</h2>
                    </div>
                    <div style="float: right; width: 40px;">
                            <a href="Check_List_Add.aspx">
                            <img src="../images/close.gif" alt="" border="0" /></a>
                    </div>
     </div>

    <div>
        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td align="left" style="font-size: 12px; color: #666;">
                </td>
            </tr>

            <tr>
                <td>
                <%--<asp:DropDownList ID="DrpRegion" runat="server" AutoPostBack="true" CssClass="vd-select1" OnSelectedIndexChanged="DrpRegion_SelectedIndexChanged"></asp:DropDownList>
                <asp:DropDownList ID="DrpLocation" runat="server" CssClass="vd-select1"></asp:DropDownList>
                <asp:DropDownList ID="DrpVehGroupCode" runat="server" CssClass="vd-select1" AutoPostBack="True" onselectedindexchanged="drpcat_SelectedIndexChanged"></asp:DropDownList>--%>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total Products :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                       <asp:TextBox ID="txtCustId" runat="server" placeholder="Customer Id" CssClass="textbox" Width="220px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                       <asp:TextBox ID="txtChassisNumber" runat="server" placeholder="Chassis No" CssClass="textbox" Width="220px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                       From Date:&nbsp;<asp:TextBox ID="txtFromDate" runat="server" CssClass="textbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                       To Date:&nbsp;<asp:TextBox ID="txtToDate" runat="server" CssClass="textbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                        
                      <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="button" onclick="btnsearch_Click"/>
                      <asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" CssClass="button" onclick="btnExporttoExcel_Click"/>
                </td>
            </tr>
            <tr>
               
            </tr>
        </table>
        
    </div>
        <div>
            <table width="100%">
            <tr>
                 <td>      
                       <asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False"  
                           AllowPaging="false" GridLines="Both" CellSpacing="0" 
                           CellPadding="3" OnPageIndexChanging="Grd_PageIndexChanging" 
                           onrowdatabound="Grd_RowDataBound" ForeColor="White">
                           <EditRowStyle BackColor="#999999" />
                           <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle CssClass="grdheading" BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                           <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle CssClass="grdsubheading" BackColor="#F7F6F3" ForeColor="#333333" />
                        <AlternatingRowStyle CssClass="grdsubheadingalter" BackColor="White" ForeColor="#284775" />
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

                             <asp:TemplateField ItemStyle-Width="200px" HeaderText="Location ">
                                <ItemTemplate>
                                    <%# Eval("Location_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CHK List No">
                                <ItemTemplate>
                                    <%# Eval("CHKListNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CHK List Date">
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

                            <asp:TemplateField HeaderText="DMS Invoice Date">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Model Group">
                                <ItemTemplate>
                                    <%# Eval("Model_Group")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Variant Code">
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

                            <asp:TemplateField HeaderText="Chassis No">
                                <ItemTemplate>
                                    <%# Eval("ChassisNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Engine No">
                                <ItemTemplate>
                                    <%# Eval("EngineNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer Id">
                                <ItemTemplate>
                                    <%# Eval("CustId")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CUSTOMER NAME">
                                <ItemTemplate>
                                    <%# Eval("CUSTOMER_NAME")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Mobile No">
                                <ItemTemplate>
                                    <%# Eval("MobileNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DSE 1">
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

                            <asp:TemplateField HeaderText="Team Leader">
                                <ItemTemplate>
                                    <%# Eval("Team_Leader")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Financier">
                                <ItemTemplate>
                                    <%# Eval("FINANCER")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Financier Branch">
                                <ItemTemplate>
                                    <%# Eval("FINANCERBranch")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Loan Type">
                                <ItemTemplate>
                                    <%# Eval("LoanType")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DO Amount">
                                <ItemTemplate>
                                    <%# Eval("DOAmount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Payout Amount">
                                <ItemTemplate>
                                    <%# Eval("PayoutAmount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Corp. Description">
                                <ItemTemplate>
                                    <%# Eval("Corp_Description")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Ex-Showroom">
                                <ItemTemplate>
                                    <%# Eval("Ex_Showroom")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Corp. Amount">
                                <ItemTemplate>
                                    <%# Eval("Corp_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Consumer Offer">
                                <ItemTemplate>
                                    <%# Eval("Cons_Offer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Exchange Offer">
                                <ItemTemplate>
                                    <%# Eval("Exch_Offer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Additional Offer">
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

                             <asp:TemplateField HeaderText="Cost Of Vehicle">
                                <ItemTemplate>
                                    <%# Eval("Cost_OfVehicle")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="TCS Deduction">
                                <ItemTemplate>
                                    <%# Eval("TCS_Deduction")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Insurance Type">
                                <ItemTemplate>
                                    <%# Eval("Insu_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Insurance Amount">
                                <ItemTemplate>
                                    <%# Eval("Insu_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="EW Type">
                                <ItemTemplate>
                                    <%# Eval("EW_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="EW Amount">
                                <ItemTemplate>
                                    <%# Eval("EW_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="RTO Type">
                                <ItemTemplate>
                                    <%# Eval("RTP_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="RTO Amount">
                                <ItemTemplate>
                                    <%# Eval("RTO_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Accessories">
                                <ItemTemplate>
                                    <%# Eval("MGA_Scheme")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Accessories Amount">
                                <ItemTemplate>
                                    <%# Eval("MGA_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Loyalty Amount">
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

                             <asp:TemplateField HeaderText="FastTag Amount">
                                <ItemTemplate>
                                    <%# Eval("FastTag_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="MCDParkChrg">
                                <ItemTemplate>
                                    <%# Eval("MCDParkChrg")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="HPNchrg">
                                <ItemTemplate>
                                    <%# Eval("HPNchrg")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="FastTag Amount">
                                <ItemTemplate>
                                    <%# Eval("FastTag_Amount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="OnRoad Amount">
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

                             <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <%# Eval("CHKStatus")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Recd. Amount">
                                <ItemTemplate>
                                    <%# Eval("totrecd")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Balance Amount">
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
    </form>
</body>
</html>
