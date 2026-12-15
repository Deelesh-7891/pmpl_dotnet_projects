<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustRect_Details.aspx.cs" Inherits="Reports_CheckList_Details1" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ather - Prem Motors (Jaipur) Pvt. Ltd.</title>
    <link rel="icon" href="images/Ather_ico.png" />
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
            width: 170px;  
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
                    <div class="divhead" style="font-size:25px; float: left;">
                        <b>Customer Receipt Details</b>
                    </div>
                    <div style="float: right; width: 40px;">
                            <a href="Customer_Receipts.aspx">
                            <img src="images/close.gif" alt="" border="0" /></a>
                    </div>
                </td>
            </tr>
           
            <tr>
                <td align="left" style="font-size: 12px; color: #666;"></td>
            </tr>

            <tr>
                <td>
                     From Date:&nbsp;<asp:TextBox ID="txtFromDate" runat="server" CssClass="vd-select1" Width="100px"></asp:TextBox>&nbsp;
                     To Date:&nbsp;<asp:TextBox ID="txtToDate" runat="server" CssClass="vd-select1" Width="100px"></asp:TextBox>
                     <asp:TextBox ID="txtRctNo" runat="server" placeholder="Receipt No" CssClass="textbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:TextBox ID="txtCustomerId" runat="server" placeholder="Customer Id" CssClass="textbox" Width="100px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:DropDownList ID="DrpPaymentMode" runat="server" CssClass="vd-select1"></asp:DropDownList>
                     <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="button" onclick="btnsearch_Click"/>
                     <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="button" OnClick="btnCancel_Click"/>
                     <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="button" OnClick="btnExport_Click" />
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total Receipts :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <%--<span>Total Receipts Amount :</span>
                    <asp:Label ID="lblTotAmt" runat="server"></asp:Label>--%>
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
                                    <%# Eval("LocationId")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                           <%--  <asp:TemplateField HeaderText="Veh Reg No.">
                                <ItemTemplate>
                                    <%# Eval("VehRegNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                             <asp:TemplateField HeaderText="RectNo">
                                <ItemTemplate>
                                    <%# Eval("RectNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Receipt Date">
                                <ItemTemplate>
                                    <%# Eval("RecDate", "{0:dd/MM/yyyy}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer Id">
                                <ItemTemplate>
                                   <%-- <%# Eval("CustId")%><%# Eval("VINNo").ToString().ToUpper() %>--%>
                                   <%# Eval("CustId").ToString().ToUpper() %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="VIN NO">
                                <ItemTemplate>
                                    <%# Eval("VINNo").ToString().ToUpper() %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Customer Name">
                                <ItemTemplate>
                                    <%# Eval("CustomerName").ToString().ToUpper() %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="400px"/>
                            </asp:TemplateField>

                            <%--  <asp:TemplateField HeaderText="InsurerName">
                                <ItemTemplate>
                                    <%# Eval("InsurerName")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>--%>
                             <asp:TemplateField HeaderText="ModeOfPayment">
                                <ItemTemplate>
                                    <%# Eval("ModeOfPayment")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="250px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Trans No.">
                                <ItemTemplate>
                                    <%# Eval("TransNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="250px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="RecAmount">
                                <ItemTemplate>
                                    <%# Eval("RecAmount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Open" : "Cancel" %>
                                   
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

                          <%--  <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Ed" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/edit.jpg" title="Edit This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="Print">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server" CommandName="Pn" CommandArgument='<%#Eval("TransId") %>'><img src="images/print.png" title="Print This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>




                            <asp:TemplateField HeaderText="Cancel">
                                <ItemTemplate>
                                    

                                    <asp:LinkButton ID="btnCancel" runat="server"
    CommandName="Cn"
    CommandArgument='<%# Eval("TransId") %>'
    OnClientClick="return confirm('Are you sure you want to cancel this receipt?');">

    <asp:Image ID="imgCancel" runat="server"
        ImageUrl="~/Images/cancel.png" />

</asp:LinkButton>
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
