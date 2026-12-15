<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="SystemList.aspx.cs" Inherits="Admin_SystemList" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="upd1" runat="server">
<ContentTemplate>
    <div>
    <fieldset id="fldSetSearch" runat="server" >
                <legend class="Literal-text" id="Legend1" runat="server">
                    <asp:Literal ID="ltl_Head1" 
                        Text="Search System" runat="server"/></legend>
                <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                    <tr>
                        <td align="right" class="td-bg" width="18%">
                            &nbsp;System Info&nbsp;&nbsp;
                        </td>
                        <td align="left" width="35%">
                            &nbsp;</td>
                        <td align="right" width="10%">
                            &nbsp;</td>
                        <td align="left" width="35%">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Location:
                        </td>
                        <td align="left">
                            
                            <asp:DropDownList ID="ddl_Location" runat="server" AutoPostBack="True" 
                                OnSelectedIndexChanged="ddl_Location_SelectedIndexChanged">
                            </asp:DropDownList>
                            
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Store:&nbsp;
                        </td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_Store" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="ddl_Store_SelectedIndexChanged">
                            </asp:DropDownList>
                            
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            SystemID:</td>
                        <td align="left">
                            <asp:TextBox ID="txt_SysID" runat="server" AutoPostBack="True"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="txt_SysID_AutoCompleteExtender" runat="server" 
                                ContextKey="" DelimiterCharacters="" Enabled="True" 
                                MinimumPrefixLength="1" ServiceMethod="GetSystemListDetails1" 
                                ServicePath= "~/wsHelpDesk.asmx" TargetControlID="txt_SysID" 
                                UseContextKey="True">
                            </cc1:AutoCompleteExtender>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td align="left">
                            <asp:LinkButton ID="lbtn_Search" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Search_Click">Search</asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lbtn_SearchCancel" runat="server" BorderStyle="None" 
                                CausesValidation="False" CssClass="lnkSubmit" 
                                onclick="lbtn_SearchCancel_Click">Cancel</asp:LinkButton>
                            &nbsp;&nbsp;
                            </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </fieldset>
    <table style="width:100%;" class="text-font">
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:HyperLink ID="hln_NewSystem" runat="server" CssClass="lnkSubmit" 
                    NavigateUrl="~/Admin/NewSystem.aspx" Width="110px">New System</asp:HyperLink>
                &nbsp;&nbsp;&nbsp;
                <asp:LinkButton ID="lbtn_SearchSys" runat="server" BorderStyle="None" 
                    CssClass="lnkSubmit" onclick="lbtn_SearchSys_Click" Width="110px">Search System</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td>            
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td align="left" height="20px" bgcolor="#D8D8D8"><strong>System List</strong></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_SystemList" SkinID="NewGrid" runat="server" AutoGenerateColumns="False" 
                    Width="100%"  DataKeyNames="SystemID" 
                    onrowdatabound="gv_SystemList_RowDataBound" AllowPaging="True" 
                    AllowSorting="True" onrowcreated="gv_SystemList_RowCreated" PageSize="25" 
                    onpageindexchanging="gv_SystemList_PageIndexChanging">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:TemplateField HeaderText="SystemID">
                            <ItemTemplate>
                                <asp:HyperLink ID="hlnk_SystemID" runat="server" Text='<%# Eval("SystemID") %>' 
                                    ForeColor="Blue">
                                </asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SystemName" HeaderText="SystemName" />
                        <asp:BoundField DataField="SystemType" HeaderText="SystemType" />
                        <asp:BoundField DataField="TypeDesc" HeaderText="TypeDesc" />
                        <asp:BoundField DataField="LocID" HeaderText="LocID" />
                        <asp:BoundField DataField="LocName" HeaderText="LocName" />
                        <asp:BoundField DataField="StoreID" HeaderText="StoreID" />
                        <asp:BoundField DataField="StoreName" HeaderText="StoreName" />
                        <asp:BoundField DataField="SystemStatus" HeaderText="SystemStatus" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk_Remove" runat="server" ForeColor="#08088A" onclick="lnk_Remove_Click">Remove</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk_Scrap" runat="server" ForeColor="#08088A" onclick="lnk_Scrap_Click">Scrap</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk_edit" runat="server" ForeColor="#08088A" onclick="lnk_edit_Click">Add Items</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk_ret_scrap" runat="server" ForeColor="#08088A" 
                                    onclick="lnk_ret_scrap_Click">Add Scrap</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align="center">
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
        </tr>
        <tr>
            <td align="center">
                &nbsp;</td>
        </tr>
    </table>
</div>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

