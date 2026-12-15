<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="SystemType.aspx.cs" Inherits="Admin_Masters_SystemType" Title="Admin: System Type Master" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script type="text/javascript">
    function SelectAll(id)
      {
           var frm = document.forms[0];
            
            for (i=0;i<frm.elements.length;i++)
            {
                if (frm.elements[i].type == "checkbox")
                {
                   frm.elements[i].checked = document.getElementById(id).checked;
                }
            }
        }
        
        function ConfirmDelete()
        {
            var confirmed = window.confirm("Some Records may not be deleted due to in Use ?");
            return(confirmed);
        }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
               <legend class="Literal-text">
                   <asp:Literal ID="ltl_Head" Text="Add System Type" runat="server"/></legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="15px" width="40%">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        System Type Name:</td>
                    <td>
                        <asp:TextBox ID="txt_TypeDesc" runat="server" MaxLength="25"></asp:TextBox>
                        &nbsp;<asp:RequiredFieldValidator ID="rfv_TypeDesc" runat="server" 
                            ControlToValidate="txt_TypeDesc" ErrorMessage="*"></asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="right" height="10px">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                    </td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_add" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Add_Click" Width="80px">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton></td>
                </tr>
                <tr>
                    <td>
                        </td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
            </fieldset>
            <table style="width:100%;" class="text-font">
                <tr>
                    <td align="center" height="20px">
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_NewMode" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_NewMode_Click" 
                            Width="130px">&nbsp;&nbsp;&nbsp;&nbsp;New System Type</asp:LinkButton>&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteSystype" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteSystype_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>System Type Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_SysType" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        Width="99%" DataKeyNames="TypeID" 
                        onrowdatabound="gv_SysType_RowDataBound" 
                        onrowcreated="gv_SysType_RowCreated" onsorting="gv_SysType_Sorting" 
                            onrowdeleting="gv_SysType_RowDeleting" 
                            onselectedindexchanged="gv_SysType_SelectedIndexChanged" AllowPaging="True" 
                            onpageindexchanging="gv_SysType_PageIndexChanging" PageSize="25">
                        <FooterStyle BackColor="#5D7B9D" ForeColor="White" />
                        <RowStyle Height="20px" 
                            HorizontalAlign="Left" />
                        <Columns>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="TypeID" DataField="TypeID"></asp:BoundField>
                            <asp:BoundField DataField="TypeDesc" HeaderText="System Type" 
                                InsertVisible="False" ReadOnly="True" SortExpression="TypeDesc" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:ButtonField CommandName="Delete" Text="Put In" />
                        </Columns>
                        <PagerStyle Font-Bold="True" 
                            HorizontalAlign="Center" />
                        <HeaderStyle HorizontalAlign="Left" />
                        <AlternatingRowStyle Height="20px" />
                    </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>