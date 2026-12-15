<%@ Page Title="" Language="C#" MasterPageFile="~/adminpanel/MasterPage.master" AutoEventWireup="true" CodeFile="Item_Category_Master.aspx.cs" Inherits="Master_CategoryMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
       <div style="width:100%; margin:0 auto;">
         
    <table border="0" width="100%" cellspacing="0">
       
        <tr>
            <td style="height: 8px;">
                <div class="divcenter" style="width: 100%; background-color: #fff; float:left; padding: 10px;
                    min-height: 400px; margin: 0 auto; margin-top: 3px;">
                    <table border="0" cellspacing="0" width="100%">
                        <tr>
                            <td colspan="2" style="border-bottom: solid 1px #4676C5;" class="lblheading">
                                Add Category
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="left" width="20%">
                                Category Name :
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtName" runat="server" Width="250px" CssClass="vd-input ac_input"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="Required1" runat="server" ErrorMessage="Category Name can not be Blank!"
                                    ValidationGroup="txt" ControlToValidate="txtName">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="Regular1" runat="server" ValidationGroup="txt"
                                    ControlToValidate="txtName" ErrorMessage="Special Characters are not Allowed in Category Name!"
                                    ValidationExpression="^[a-zA-Z0-9()_+=[\]/\.: -]*$">*</asp:RegularExpressionValidator>
                                <asp:Button ID="BtnSubmit" runat="server" Text="Submit" CssClass="vd-button vd-button--secondary" 
                                    ValidationGroup="txt" onclick="BtnSubmit_Click"
                                     />&nbsp;
                                <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="vd-button vd-button--secondary" 
                                    onclick="BtnCancel_Click" />
                                <asp:HiddenField ID="hd" runat="server" />
                                <asp:ValidationSummary ID="Val" runat="server" ShowMessageBox="true" ShowSummary="false"
                                    ValidationGroup="txt" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="border-bottom: solid 1px #4676C5;" class="lblheading">
                                Category List
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="right">
                                <asp:TextBox ID="txtSearch" placeholder="Category Name" runat="server" Width="250px" CssClass="vd-input ac_input"></asp:TextBox>
                                <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="vd-button vd-button--secondary" 
                                    onclick="BtnSearch_Click"  />&nbsp;
                                <asp:Button ID="BtnReset" runat="server" Text="Reset" CssClass="vd-button vd-button--secondary" 
                                    onclick="BtnReset_Click"  />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <asp:GridView ID="Grd" runat="server" Width="99%" EmptyDataText="No Category Exists!"
                                    AutoGenerateColumns="False" AllowPaging="True" PageSize="15" 
                                    onpageindexchanging="Grd_PageIndexChanging" onrowcommand="Grd_RowCommand" 
                                    CellPadding="4" ForeColor="#333333" GridLines="None" 
                                    onselectedindexchanged="Grd_SelectedIndexChanged" BorderStyle="none">
                                    <RowStyle CssClass="grdsubheading" />
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="S#">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                            <ItemStyle Width="50px" />
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="CatId">
                                            <ItemTemplate>
                                                <%# Eval("CatId")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Category Name">
                                            <ItemTemplate>
                                                <%# Eval("CategoryName")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LnkEdit" runat="server" CssClass="grdedit" CommandName="Ed" CommandArgument='<%# Eval("ID")%>'
                                                    Text="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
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
            </td>
        </tr>
    </table>

    </div>  

</asp:Content>

