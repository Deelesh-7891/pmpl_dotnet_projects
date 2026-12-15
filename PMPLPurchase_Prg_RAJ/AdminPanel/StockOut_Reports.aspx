<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" EnableEventValidation="false"  AutoEventWireup="true" CodeFile="StockOut_Reports.aspx.cs" Inherits="AdminPanel_QOH_Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
    width:100px;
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
         <%--  $("#<%=txtFromDate.ClientID %>").datepicker({ dateFormat: 'dd/mm/yy' });
         $("#<%=txtToDate.ClientID %>").datepicker({ dateFormat: 'dd/mm/yy' });--%>
         $("#<%=txtFromDate.ClientID %>").datepicker();
         $("#<%=txtToDate.ClientID %>").datepicker();
     });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                    <div class="divhead" style="width: 140px; float: left;">
                        Stock Out Reports 
                    </div>
                    <div style="float: right; width: 40px;">
                        <a href="../Check_List_Add.aspx">
                            <img src="../images/close.gif" alt="" border="0" /></a>
                    </div>
                </td>
            </tr>

            <tr>
            <td>
                <asp:DropDownList ID="DrpLocation" runat="server" Width="180px" CssClass="vd-select1"></asp:DropDownList>
                From Date:&nbsp;<asp:TextBox ID="txtFromDate" runat="server" CssClass="txtbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                To Date:&nbsp;<asp:TextBox ID="txtToDate" runat="server" CssClass="txtbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
             </td>
            </tr>

            <tr>
                <td>
                <asp:DropDownList ID="ddl_ProductCategory" runat="server" Width="250px" CssClass="vd-select1" OnSelectedIndexChanged="ddl_ProductCategory_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                <asp:DropDownList ID="ddl_ProductCode" runat="server" Width="250px" CssClass="vd-select1"></asp:DropDownList>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="button" onclick="btnsearch_Click"/>
                <asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" CssClass="button" onclick="btnExporttoExcel_Click"/>
             </td>
            </tr>
          
         <%--   <tr>
                <td>
                <asp:DropDownList ID="DrpLocation" runat="server" Width="250px" CssClass="vd-select1"></asp:DropDownList>
                <asp:DropDownList ID="DropDownVendor" runat="server" Width="250px" CssClass="vd-select1"></asp:DropDownList>
                 <asp:TextBox ID="txtprdcode" runat="server" placeholder="Stock Code" CssClass="textbox" Width="270px"></asp:TextBox>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                   <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="button" onclick="btnsearch_Click"/>
                   <asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" CssClass="button" onclick="btnExporttoExcel_Click"/>
                   <span>Total No. of Records:</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>--%>


             <tr>
                 <td>
                     
                 </td>
                <td>
                      <%--&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:TextBox ID="txtItemName" runat="server" placeholder="Varient Code" CssClass="textbox" Width="270px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:TextBox ID="txtChkListNo" runat="server" placeholder="Checklist No" CssClass="textbox" Width="270px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="button" OnClick="btnPrint_Click"/>--%>
                      
                </td>
            </tr>
            <tr>
                <td align="left" style="font-size: 12px; color: #666;"></td>
            </tr>

            <tr>
                <td colspan="2">      
                       <asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False" Width="100%" 
                           AllowPaging="True" PageSize="25" GridLines="None" 
                           CellPadding="4" OnPageIndexChanging="Grd_PageIndexChanging" 
                           onrowdatabound="Grd_RowDataBound" ForeColor="#333333" OnRowCommand="Grd_RowCommand1">
                           <EditRowStyle BackColor="#999999" />
                           <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle CssClass="grdheading" BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                           <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle CssClass="grdsubheading" BackColor="#F7F6F3" ForeColor="#333333" />
                        <AlternatingRowStyle CssClass="grdsubheadingalter" BackColor="White" ForeColor="#284775" />
                        <Columns>
                             <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex+1 %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <%--<asp:TemplateField HeaderText="Source Location">
                                <ItemTemplate>
                                    <%# Eval("loc_name")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                             <asp:TemplateField HeaderText="Destination Location">
                                <ItemTemplate>
                                    <%# Eval("loc_name")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="180px"/>
                            </asp:TemplateField>

                    <%--        <asp:TemplateField HeaderText="Chk List Date">
                                <ItemTemplate>
                                    <%# Eval("CHKListDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="Product Category">
                                <ItemTemplate>
                                    <%# Eval("cat_name")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Product Code">
                                <ItemTemplate>
                                    <%# Eval("stock_code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Product Name">
                                <ItemTemplate>
                                    <%# Eval("name")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="300px"/>
                            </asp:TemplateField>
                           
                           <%-- <asp:TemplateField HeaderText="Bill Date">
                                <ItemTemplate>
                                    <%# Eval("bill_date", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>--%>

                             <asp:TemplateField HeaderText="Issue Date">
                                <ItemTemplate>
                                     <%# Eval("added_on", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Avaliable Qty">
                                <ItemTemplate>
                                    <%# Eval("prev_qty")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Issued Qty">
                                <ItemTemplate>
                                    <%# Eval("qty")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Price Of Item">
                                <ItemTemplate>
                                   <%# Eval("price")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="GST%">
                                <ItemTemplate>
                                   <%# Eval("GST")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Value">
                                <ItemTemplate>
                                   <%# Eval("TotValue")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="GatePass">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server" CommandName="Pn" CommandArgument='<%#Eval("Id") %>'><img src="../images/print.png" title="Print This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            

                        </Columns>
                           <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                           <SortedAscendingCellStyle BackColor="#E9E7E2" />
                           <SortedAscendingHeaderStyle BackColor="#506C8C" />
                           <SortedDescendingCellStyle BackColor="#FFFDF8" />
                           <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                    </asp:GridView>
                </td>
            </tr>
        </table>

</asp:Content>

