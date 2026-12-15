<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Policy_Table.aspx.cs" Inherits="Policy_Table" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PremMotors Pvt.Ltd</title>
     <style>
      body  {
          background-color: lightblue;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div align="center">
    <table style="text-align:center; padding-top:150px; margin-left:20px; margin-right:20px;">
        <tr>
                    <td>
                       <b>Description+Month:</b>
                        <asp:TextBox ID="txt_Desc" runat="server" Width="200px"></asp:TextBox>
                    </td>
                    <td>
                       <b>Component:</b>
                        <asp:DropDownList ID="Drp_PComponent" runat="server" Width="200px"></asp:DropDownList>
                    </td>
                    <td>
                        <b>Calculation:</b>
                        <asp:DropDownList ID="Drp_Calculation" runat="server" Width="200px"></asp:DropDownList>
                    </td>
                    <td>
                       <b>ConditionType:</b>
                        <asp:DropDownList ID="Drp_ConditionType" runat="server" Width="200px"></asp:DropDownList>
                    </td>
                 <td>
                    <b>Amount:</b>
                     <asp:TextBox ID="txt_Amount" runat="server" Width="200px"></asp:TextBox>
                 </td>
                </tr>
        <tr>
            <td style="padding-top:30px;">
            <asp:Button ID="btn_Submit" runat="server" Text="Submit" OnClick="btn_Submit_Click"/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btn_Cancel" runat="server" Text="Cancel" />
                </td>
        </tr>
            <asp:GridView ID="Gv_Policy" runat="server" Width="60%" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" GridLines="None">
                <AlternatingRowStyle BackColor="PaleGoldenrod"/>
                <FooterStyle BackColor="Tan" />
                <HeaderStyle BackColor="Tan" Font-Bold="True" />
                <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                <SortedAscendingCellStyle BackColor="#FAFAE7" />
                <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                <SortedDescendingCellStyle BackColor="#E1DB9C" />
                <SortedDescendingHeaderStyle BackColor="#C2A47B" />
                <Columns>
                   <%--  <asp:TemplateField HeaderText="DescriptionMonth" SortExpression="DescriptionMonth">
                        <ItemTemplate>
                                </ItemTemplate> 
                        </asp:TemplateField>
                             <asp:TemplateField HeaderText="Component" SortExpression="Component">
                        <ItemTemplate>
                                </ItemTemplate> 
                        </asp:TemplateField>
                             <asp:TemplateField HeaderText="Calculation" SortExpression="Calculation">
                        <ItemTemplate>
                                </ItemTemplate> 
                        </asp:TemplateField>
                             <asp:TemplateField HeaderText="ConditionType" SortExpression="ConditionType">
                        <ItemTemplate>
                                </ItemTemplate> 
                        </asp:TemplateField>
                             <asp:TemplateField HeaderText="Amount" SortExpression="Amount">
                        <ItemTemplate>
                                </ItemTemplate> 
                             </asp:TemplateField>--%>
                           <%--  <asp:TemplateField HeaderText="Condition" SortExpression="Condition">
                        <ItemTemplate>
                                </ItemTemplate> 
                           </asp:TemplateField>
                             <asp:TemplateField HeaderText="SaleType" SortExpression="SaleType">
                        <ItemTemplate>
                                </ItemTemplate> 
                           </asp:TemplateField>--%>
                </Columns>
        </asp:GridView>
        </table>
    </div> 
    </form>
</body>
</html>
