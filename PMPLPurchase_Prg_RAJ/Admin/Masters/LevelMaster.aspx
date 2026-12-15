<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="LevelMaster.aspx.cs" Inherits="Admin_Masters_LevelMaster" Title="Admin: Level Master" %>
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
                <legend class="Literal-text"><asp:Literal ID="ltl_Head" Text="Add Level" runat="server"/></legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px" width="40%" >
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        Level Name :</td>
                    <td>
                        <asp:TextBox ID="txt_LevelName" runat="server" MaxLength="15"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_LevelName" 
                            runat="server" ControlToValidate="txt_LevelName" Display="Dynamic" 
                            ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        Level Desc :</td>
                    <td>
                        <asp:TextBox ID="txt_LevelDesc" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_LevelDesc" runat="server" 
                            ControlToValidate="txt_LevelDesc" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        </td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_Add" runat="server" onclick="lbtn_Add_Click" 
                            BorderStyle="None" CssClass="lnkSubmit">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" 
                            onclick="lbtn_Update_Click" BorderStyle="None" CssClass="lnkSubmit">Update</asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" CausesValidation="False" 
                            onclick="lbtn_Cancel_Click" BorderStyle="None" CssClass="lnkSubmit">Cancel</asp:LinkButton>&nbsp;</td>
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
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                
                <tr>
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_NewLevel" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_NewLevel_Click" 
                            Width="80px">&nbsp;&nbsp;&nbsp;New Level</asp:LinkButton>&nbsp;<asp:LinkButton ID="lbtn_DeleteLevel" runat="server" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_DeleteLevel_Click" 
                            Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton></td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Level Details</strong></td>
                </tr>
                <tr>
                    <td align="left" height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Level" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        PageSize="25" 
                        Width="100%" DataKeyNames="LevelID" onrowcreated="gv_Level_RowCreated" 
                            onrowdatabound="gv_Level_RowDataBound" onsorting="gv_Level_Sorting" 
                            onselectedindexchanged="gv_Level_SelectedIndexChanged" 
                            onrowdeleting="gv_Level_RowDeleting" AllowPaging="True" 
                            onpageindexchanging="gv_Level_PageIndexChanging">
                        <FooterStyle BackColor="#5D7B9D" ForeColor="White" />
                        <RowStyle Height="20px" HorizontalAlign="Left" />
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
                            <asp:BoundField HeaderText="LevelID" DataField="LevelID"></asp:BoundField>
                            <asp:BoundField DataField="LevelName" HeaderText="Level Name" 
                                InsertVisible="False" ReadOnly="True" SortExpression="LevelName" />
                            <asp:BoundField DataField="LevelDesc" HeaderText="Level Description" 
                                SortExpression="LevelDesc" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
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