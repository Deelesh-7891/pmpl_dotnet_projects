<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewAMC.aspx.cs" Inherits="Admin_ViewAMC" Title="View AMC" %>

<script runat="server">
  </script>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div id="Div1" runat="server">
            <table  width=100% class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="left" colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="left" colspan="2" class="td-bg">
                        &nbsp; AMC Details&nbsp;</td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        <asp:LinkButton ID="lbtn_NewAMC" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_NewAMC_Click" Width="60px">NEW AMC</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="gdv_AMC" runat="server" AutoGenerateColumns="False" 
                            Width="100%" onrowdatabound="gdv_AMC_RowDataBound" 
                            onselectedindexchanged="gdv_AMC_SelectedIndexChanged" 
                            onsorting="gdv_AMC_Sorting" AllowPaging="True" 
                            onpageindexchanging="gdv_AMC_PageIndexChanging" 
                            onrowcreated="gdv_AMC_RowCreated" PageSize="25" DataKeyNames="AMCID" 
                            onrowdeleting="gdv_AMC_RowDeleting">
                            <Columns>
                                <asp:BoundField HeaderText="Sr.No" />
                                <asp:BoundField DataField="AMCID" HeaderText="AMCGroupID" 
                                    SortExpression="AMCID" />
                                <asp:HyperLinkField DataTextField="AMC_Code" HeaderText="AMC Group Name" 
                                    SortExpression="AMC_Code" DataNavigateUrlFields="AMCID,AMC_Code" 
                                    
                                    DataNavigateUrlFormatString="~/Admin/ViewAMCGroupDetails.aspx?AMCID={0}&amp;AMC_Code={1}" 
                                    Target="_blank" />
                                <asp:BoundField DataField="AMC_From" HeaderText="AMC From" 
                                    SortExpression="AMC_From" />
                                <asp:BoundField DataField="AMC_To" HeaderText="AMC To" 
                                    SortExpression="AMC_To" />
                                <asp:BoundField DataField="Total_System" HeaderText="Total Items"/>
                                <asp:BoundField DataField="amount" HeaderText="Total Amount"/>
                                <asp:ButtonField Text="Edit" CommandName="Select" />
                                <asp:ButtonField CommandName="Delete" Text="Delete Group" />
                                <asp:TemplateField HeaderText="Delete Group Details">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtn_DeleteGr" runat="server" onclick="lbtn_DeleteGr_Click">Delete 
                                        Group Details</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>                                
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>

        </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

