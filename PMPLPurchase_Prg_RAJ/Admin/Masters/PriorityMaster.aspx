<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="PriorityMaster.aspx.cs" Inherits="Admin_Masters_PriorityMaster" Title="Admin: Priority Master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<%@ Register src="../UserControls/ucAdmin.ascx" tagname="ucAdmin" tagprefix="uc1" %>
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
            var confirmed = window.confirm("Some Records Deletion may not be possible due to in Use ?");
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
                   <asp:Literal ID="ltl_Head" Text="Add Priority" runat="server"/></legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="15px" width="40%">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        Priority Name:</td>
                    <td>
                        <asp:TextBox ID="txt_PrName" runat="server" MaxLength="30"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_PrName" runat="server" 
                            ControlToValidate="txt_PrName" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        Priority Description :</td>
                    <td>
                        <asp:TextBox ID="txt_PriDesc" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        Priority Color:</td>
                    <td>
                        <asp:TextBox ID="txt_PriColor" runat="server"></asp:TextBox>
                        <cc1:ColorPickerExtender ID="txt_PriColor_ColorPickerExtender" runat="server" 
                            Enabled="True" PopupButtonID="lbtn_Color" TargetControlID="txt_PriColor">
                        </cc1:ColorPickerExtender>
                        <asp:LinkButton ID="lbtn_Color" runat="server" CssClass="lnkSubmit" 
                        Width="70px" CausesValidation="False">Pick Color</asp:LinkButton>
                    </td>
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
                        <asp:LinkButton ID="lbtn_Add" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Add_Click" Width="80px">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton>&nbsp;
                    </td>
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
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_NewPriority" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_NewPriority_Click" 
                            Width="95px">&nbsp;&nbsp;&nbsp;&nbsp;New Priority</asp:LinkButton>&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeletePriority" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeletePriority_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Priority&nbsp; Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Priority" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        Width="99%" DataKeyNames="PrID" 
                        onrowdatabound="gv_Priority_RowDataBound" 
                        onrowcreated="gv_Priority_RowCreated" onsorting="gv_Priority_Sorting" 
                            onrowdeleting="gv_Priority_RowDeleting" 
                            onselectedindexchanged="gv_Priority_SelectedIndexChanged" 
                            AllowPaging="True" onpageindexchanging="gv_Priority_PageIndexChanging" 
                            PageSize="25">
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
                            <asp:BoundField HeaderText="PrID" DataField="PrID"></asp:BoundField>
                            <asp:BoundField DataField="PrName" HeaderText="Priority Name" 
                                InsertVisible="False" ReadOnly="True" SortExpression="PrName" />
                            <asp:BoundField DataField="PrDesc" HeaderText="Description" />
                            <asp:BoundField DataField="PrColor" HeaderText="Priority Color" />
                            <asp:BoundField HeaderText="ViewColor">
                                <ItemStyle Width="90px" />
                            </asp:BoundField>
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

    <uc1:ucAdmin ID="ucAdmin1" runat="server" />

    </asp:Content>--%>