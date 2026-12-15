<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="RequestStatus.aspx.cs" Inherits="Admin_Masters_RequestStatus" Title="Admin: Request Status" %>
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
                <legend id="ld" runat="server" class="Literal-text">Add/Update RequestStatus </legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px" width="40%">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        Status:</td>
                    <td>
                        <asp:TextBox ID="txt_StatusName" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Status" runat="server" 
                            ControlToValidate="txt_StatusName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        Description:</td>
                    <td>
                        <asp:TextBox ID="txt_Desc" runat="server" MaxLength="100" Width="200px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Desc" runat="server" 
                            ControlToValidate="txt_Desc" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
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
                        <asp:LinkButton ID="lbtn_add" runat="server" onclick="lbtn_add_Click" 
                            BorderStyle="None" CssClass="lnkSubmit">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" 
                            onclick="lbtn_update_Click" BorderStyle="None" CssClass="lnkSubmit">Update</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_cancel" runat="server" CausesValidation="False" 
                            onclick="lbtn_cancel_Click" BorderStyle="None" CssClass="lnkSubmit">Cancel</asp:LinkButton>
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
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_NewReqStatus" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_NewReqStatus_Click" 
                            Width="130px">&nbsp;&nbsp;New Request Status</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteReqStatus" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteReqStatus_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Request Status Details</strong></td>
                </tr>
                <tr>
                    <td align="left" height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_ReqStatus" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        PageSize="25" 
                        Width="99%" DataKeyNames="StatusID" onrowcreated="gv_ReqStatus_RowCreated" 
                            onrowdatabound="gv_ReqStatus_RowDataBound" onsorting="gv_ReqStatus_Sorting" 
                            onselectedindexchanged="gv_ReqStatus_SelectedIndexChanged" AllowPaging="True" 
                            onpageindexchanging="gv_ReqStatus_PageIndexChanging" 
                            onrowdeleting="gv_ReqStatus_RowDeleting">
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
                            <asp:BoundField HeaderText="StatusID" DataField="StatusID"></asp:BoundField>
                            <asp:BoundField DataField="StatusName" HeaderText="Status" 
                                InsertVisible="False" ReadOnly="True" SortExpression="StatusName" />
                            <asp:BoundField DataField="StatusDesc" HeaderText="Description" 
                                SortExpression="StatusDesc" />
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