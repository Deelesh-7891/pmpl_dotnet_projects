<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewReqTemplate.aspx.cs" Inherits="Admin_ViewReqTemplate"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="upd1" runat="server"><ContentTemplate>
    <div>
    <table style="width:100%;" class="text-font">
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:LinkButton ID="lbtn_NewRequest" 
                            runat="server" CausesValidation="False" 
                            CssClass="lnkSubmit" Height="20px" 
                            Width="100px" PostBackUrl="~/Admin/RequestTemplate.aspx?mode=N" 
                   >New Template</asp:LinkButton>
                    </td>
        </tr>
        <tr>
            <td>            
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td align="left" height="20px" bgcolor="#D8D8D8"><strong>RequsetTemplate Details</strong></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_ReqTemp" SkinID="NewGrid" runat="server" AutoGenerateColumns="False" 
                    Width="100%" onpageindexchanging="gv_ReqTemp_PageIndexChanging"  DataKeyNames="TempID"
                    onrowcreated="gv_ReqTemp_RowCreated" onrowdatabound="gv_ReqTemp_RowDataBound" 
                    onrowdeleting="gv_ReqTemp_RowDeleting" onsorting="gv_ReqTemp_Sorting" 
                    AllowPaging="True" AllowSorting="True" PageSize="25">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:BoundField DataField="TempID" HeaderText="TempID" />
                        <asp:HyperLinkField DataNavigateUrlFields="TempID" 
                            DataNavigateUrlFormatString="RequestTemplate.aspx?mode=E&amp;tid={0}" 
                            DataTextField="TempName" HeaderText="Template Name" 
                            SortExpression="TempName" />
                        <asp:BoundField DataField="TempComment" HeaderText="Description" />
                        <asp:BoundField DataField="TempSubject" HeaderText="Subject" 
                            SortExpression="TempSubject" />
                        <asp:BoundField DataField="TempStatus" HeaderText="Template Status" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:ButtonField CommandName="Delete" Text="Delete" />
                        <asp:ButtonField CommandName="Delete" Text="Put In" />
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align="center">
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
        </tr>
        <tr>
            <td align="center">
                &nbsp;</td>
        </tr>
    </table>
</div>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

