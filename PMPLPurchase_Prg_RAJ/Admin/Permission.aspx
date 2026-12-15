<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="Permission.aspx.cs" Inherits="Admin_Permission" Title="Permission" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script type="text/javascript">
function ValidateCheckBox(cbox1name,cbox2name) 
{ 
       var checkbox1=document.getElementById(cbox1name);
       var checkbox2=document.getElementById(cbox2name);
       if(checkbox1.checked == true)
          checkbox2.checked=false;
          else if(checkbox2.checked == true)
           checkbox1.checked=false;
                    
}
</script>
    <style type="text/css">
        .style2
        {
            background-color: #000066;
            font-family: Arial, Helvetica, sans-serif;
            font-size: 12px;
            font-weight: bold;
            color: #ffffff;
        }
    </style>   
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="style1">
                <tr>
                    <td align="left" class="style2" colspan="2">
                        Permission</td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        <asp:HiddenField ID="hdn_RoleID" runat="server"/>
                    </td>
                </tr>
                <tr>
                    <td align="left" width="8%">
                        &nbsp;
                Role:<span style="color: #FF0000" >*</span></td>
                    <td align="left" id="Rol">
                        <asp:Label ID="lbl_Role" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="Gdv_Permission" runat="server" AutoGenerateColumns="False" 
                    Width="100%" onrowcreated="Gdv_Permission_RowCreated" 
                    onrowdatabound="Gdv_Permission_RowDataBound" AllowPaging="True" PageSize="50">
                            <Columns>
                                <asp:BoundField DataField="RoleID" HeaderText="RoleID" />
                                <asp:BoundField DataField="ModId" HeaderText="ModId" />
                                <asp:BoundField DataField="ModItemID" HeaderText="ModItemID" />
                                <asp:BoundField HeaderText="Module" DataField="ModName">
                                    <ItemStyle BackColor="LightPink"/>
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Item" DataField="ModuleItemName" >
                                    <ItemStyle BackColor="Lavender"/>
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="View Only">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_ViewOnly" Checked ='<%# Eval("ViewOnly") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Full Control">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_FullCtrl" Checked ='<%# Eval("FullControl") %>'  runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:LinkButton ID="lbtn_Add" runat="server" CssClass="lnkSubmit" 
                    onclick="lbtn_Add_Click" Width="40px">Update</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        &nbsp;</td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

