<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewSystem.aspx.cs" Inherits="Admin_ViewSystem" Title="View System" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <%--<script src="js/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function() {
            $("tr").filter(function() {
                return $('td', this).length && !$('table', this).length
            }).css({ background: "ffffff" }).hover(
                function() { $(this).css({ background: "#C1DAD7" }); },
                function() { $(this).css({ background: "#ffffff" }); }
                );
        });
    </script>--%>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
<my:uc ID="uc1" runat="server" />
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="updatepanel1" runat="server"><ContentTemplate>
<div>
<div><asp:Label ID="lbl_Msg" runat="server"></asp:Label></div>
    <asp:GridView ID="gv_ViewSystem" runat="server" AutoGenerateColumns="False" 
        Width="100%" onrowcreated="gv_ViewSystem_RowCreated" 
        onrowdatabound="gv_ViewSystem_RowDataBound">
        <Columns>
            <asp:BoundField HeaderText="Sno" />
            <asp:BoundField DataField="SystemID" HeaderText="System ID" />
            <asp:BoundField DataField="SystemName" HeaderText="System Name" />
            <asp:BoundField DataField="SystemType" HeaderText="SystemTypeID" />
            <asp:BoundField DataField="TypeDesc" HeaderText="System Type" />
            <asp:BoundField DataField="LocID" HeaderText="LocID" />
            <asp:BoundField DataField="LocName" HeaderText="Location" />
            <asp:BoundField DataField="StoreName" HeaderText="StoreName" />
            <asp:BoundField DataField="SystemStatus" HeaderText="Status" />
            <asp:BoundField DataField="StoreID" HeaderText="StoreID" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:ImageButton ID="img_edit" ImageUrl="~/Admin/images/edit.jpg" runat="server" 
                        onclick="img_edit_Click" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</div>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

