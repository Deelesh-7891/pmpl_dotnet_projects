<%@ Page Title="" Language="C#" MasterPageFile="~/adminpanel/MasterPage.master" AutoEventWireup="true" CodeFile="LocationMaster.aspx.cs" Inherits="Master_CategoryMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
         
    <div style="width:100%; margin:0 auto;">         
    <table border="0" width="100%" cellspacing="0">
        <tr>
            <td style="height: 8px;">
                <div class="divcenter" style="width: 1050px; background-color: #fff; float:left; padding: 10px; min-height: 400px; margin: 0 auto; margin-top: 3px;">
                    <table border="0" cellspacing="0" width="100%">
                        <tr>
                            <td colspan="4" style="border-bottom: solid 1px #4676C5;" class="lblheading">
                                Add Location
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>

                        <tr>
                            <td align="left">
                              Region :
                            </td>
                              <td align="left">
                               <asp:DropDownList ID="DrpRegion" Width="250px" runat="server" CssClass="vd-select" AutoPostBack="true" onselectedindexchanged="DrpCategory_SelectedIndexChanged"                               ></asp:DropDownList>

                                       <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="Select Category" ErrorMessage="Category Name can not be Blank!"
                                    ValidationGroup="txt" ControlToValidate="DrpRegion">*</asp:RequiredFieldValidator>
                                    
                            </td>
                            <td>
                                DMS Location Code :
                            
                            </td>
                                
                              <td>
                            <asp:TextBox ID="txtDMSCode" runat="server" Width="250px" CssClass="vd-input ac_input"></asp:TextBox>
                            
                            </td>
                            <td>
                                 <asp:Button ID="BtnSubmit" runat="server" Text="Submit" CssClass="vd-button vd-button--secondary" 
                                    ValidationGroup="txt" onclick="BtnSubmit_Click"/>&nbsp;
                                <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="vd-button vd-button--secondary" 
                                    onclick="BtnCancel_Click" />

                            </td>
                        </tr>

                        <tr>
                            <td align="left" >
                                Location Name :
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtName" runat="server" Width="250px" CssClass="vd-input ac_input"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="Required1" runat="server" ErrorMessage="Sub Category Name can not be Blank!"
                                    ValidationGroup="txt" ControlToValidate="txtName">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="Regular1" runat="server" ValidationGroup="txt"
                                    ControlToValidate="txtName" ErrorMessage="Special Characters are not Allowed in Category Name!"
                                    ValidationExpression="^[a-zA-Z0-9()_+=[\]/\.: -]*$">*</asp:RegularExpressionValidator>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td align="left" >
                               ERP Location Code :
                            </td>
                            <td align="left">
                               <asp:TextBox ID="txtLERPLocCode" runat="server" Width="250px" CssClass="vd-input ac_input"></asp:TextBox>
                            </td>
                            <td></td>
                        </tr>

                        <tr>
                        <td>
                           
                        </td>
                        <td>
                        <%--<asp:TextBox ID="txtTax" runat="server" Width="100px" CssClass="txtbx"></asp:TextBox>--%>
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
                            <td colspan="4" style="border-bottom: solid 1px #4676C5;" class="lblheading">
                                Location List
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="right">
                                <asp:TextBox ID="txtSearch" placeholder="Sub Category Name" runat="server" Width="250px" CssClass="vd-input ac_input"></asp:TextBox>
                                <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="vd-button vd-button--secondary" 
                                    onclick="BtnSearch_Click"  />&nbsp;
                                <asp:Button ID="BtnReset" runat="server" Text="Reset" CssClass="vd-button vd-button--secondary" 
                                    onclick="BtnReset_Click"  />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:GridView ID="Grd" runat="server" Width="99%" EmptyDataText="No Sub Category Exists!"
                                    AutoGenerateColumns="False" AllowPaging="True" PageSize="8" 
                                    onpageindexchanging="Grd_PageIndexChanging" onrowcommand="Grd_RowCommand" 
                                    CellPadding="4" ForeColor="#333333" GridLines="None">
                                    <RowStyle CssClass="grdsubheading" />
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="S#">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                            <ItemStyle Width="50px" />
                                        </asp:TemplateField>
                                         <%--<asp:TemplateField HeaderText="SubCatId">
                                            <ItemTemplate>
                                                <%# Eval("SubCatId")%>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign = "Center" />
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Location Name">
                                            <ItemTemplate>
                                                <%# Eval("LocationName")%>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign = "Center" />
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="DMS Code">
                                            <ItemTemplate>
                                                <%# Eval("DMS_Code")%>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign = "Center" />
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="ERP Code">
                                            <ItemTemplate>
                                                <%# Eval("ERP_Code")%>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign = "Center" />
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LnkEdit" runat="server" CssClass="grdedit" CommandName="Ed" CommandArgument='<%# Eval("LocationId")%>'
                                                    Text="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign = "Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="#333" />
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

