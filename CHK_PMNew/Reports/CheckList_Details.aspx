<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CheckList_Details.aspx.cs" Inherits="Reports_CheckList_Details1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PREM MOTORS PVT. LTD. - Billing CheckList System</title>
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.2/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.3.js"></script>
    <script src="http://code.jquery.com/ui/1.9.2/jquery-ui.js"></script>
    <style type="text/css">
        .vd-select1{
            margin:0;padding:6px 18px 6px 6px;
            width:200px;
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
            width: 150px;  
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
</head>
<body>
    <form id="form1" runat="server">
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
                    <div class="divhead" style="width: 300px; font-size:25px; float: left;">
                        <b></b>Customer Check List Details</b>
                    </div>
                    <div style="float: right; width: 40px;">
                            <a href="../Check_List_Add.aspx">
                            <img src="../images/close.gif" alt="" border="0" /></a>
                    </div>
                </td>
            </tr>
           
            <tr>
                <td align="left" style="font-size: 12px; color: #666;"></td>
            </tr>

            <tr>
                <td>
                <%--<asp:DropDownList ID="DrpRegion" runat="server" AutoPostBack="true" CssClass="vd-select1" OnSelectedIndexChanged="DrpRegion_SelectedIndexChanged"></asp:DropDownList>
                <asp:DropDownList ID="DrpLocation" runat="server" CssClass="vd-select1"></asp:DropDownList>
                    <asp:DropDownList ID="DrpVehGroupCode" runat="server" CssClass="vd-select1" AutoPostBack="True" onselectedindexchanged="drpcat_SelectedIndexChanged"></asp:DropDownList>--%>
                    <%--<asp:DropDownList ID="DrpMonthName" Width="300px" Height="40px" runat="server" CssClass="vd-select1"></asp:DropDownList>
                    <asp:DropDownList ID="DrpMonthCode" Width="300px" Height="40px" runat="server" Visible="false"></asp:DropDownList>--%>
                     From Date:&nbsp;<asp:TextBox ID="txtFromDate" runat="server" CssClass="vd-select1" Width="100px"></asp:TextBox>&nbsp;
                     To Date:&nbsp;<asp:TextBox ID="txtToDate" runat="server" CssClass="vd-select1" Width="100px"></asp:TextBox>
                    <asp:TextBox ID="txtprdcode" runat="server" placeholder="Chassis No" CssClass="textbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:TextBox ID="txtItemName" runat="server" placeholder="Customer Id" CssClass="textbox" Width="120px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:TextBox ID="txtChkListNo" runat="server" placeholder="Checklist No" CssClass="textbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                      <%--<asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="button" OnClick="btnPrint_Click"/>--%>
                      <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="button" onclick="btnsearch_Click"/>
                      <%--<asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" CssClass="button" onclick="btnExporttoExcel_Click"/>--%>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total CheckList :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>
             <tr>
                <td colspan="2">
                      
                </td>
            </tr>
            <tr>
                <td colspan="2">      
                      <asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False" Width="100%" 
                           AllowPaging="True" PageSize="25" GridLines="None" 
                           CellPadding="4" OnPageIndexChanging="Grd_PageIndexChanging" ForeColor="#333333" OnRowCommand="Grd_RowCommand1">
                           <EditRowStyle BackColor="#999999" />
                           <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle CssClass="grdheading" BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                           <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle CssClass="grdsubheading" BackColor="#F7F6F3" ForeColor="#333333" />
                        <AlternatingRowStyle CssClass="grdsubheadingalter" BackColor="White" ForeColor="#284775" />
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

                             <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex+1 %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Loc_Cd">
                                <ItemTemplate>
                                    <%# Eval("Location_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Chk List No">
                                <ItemTemplate>
                                    <%# Eval("CHKListNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Chk List Date">
                                <ItemTemplate>
                                    <%# Eval("CHKListDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer Id">
                                <ItemTemplate>
                                    <%# Eval("CustId")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Customer Name">
                                <ItemTemplate>
                                    <%# Eval("CUSTOMER_NAME")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="300px"/>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="DMS Inv No">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="Inv Date">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Chassis">
                                <ItemTemplate>
                                    <%# Eval("ChassisNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Engine">
                                <ItemTemplate>
                                    <%# Eval("EngineNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                           <%-- <asp:TemplateField HeaderText="KeyNumber">
                                <ItemTemplate>
                                    <%# Eval("KeyNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>--%>

                           <%-- <asp:TemplateField HeaderText="ColorCode">
                                <ItemTemplate>
                                    <%# Eval("ColorDescription")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <%# Eval("CHKStatus")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                           <%--<asp:TemplateField HeaderText="Active">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDetail" runat="server" CommandName="Ac" CommandArgument='<%#Eval("CHKId") %>'>
                                        <%# bool.Parse(Eval("IsActive").ToString()) == true ? "<img src='../images/show.gif' title='Make Hide' border='0'/>" : "<img src='../images/hide.gif' title='Make Show' border='0'/>"%>
                                    </asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                          <%--  <asp:TemplateField HeaderText="View">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkView" runat="server" CommandName="Vd" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/view.jpg" title="View Set" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Ed" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/edit.jpg" title="Edit This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Print">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server" CommandName="Pn" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/print.png" title="Print This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cancel">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkCancel" runat="server" CommandName="Cn" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/delete.gif" title="Cancel" border="0"/></asp:LinkButton>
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
    </div>
    </form>
</body>
</html>
