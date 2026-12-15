<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="ProblemTypeMaster.aspx.cs" Inherits="Admin_Masters_ProblemTypeMaster" Title="Admin: Problem Type Master" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
                <legend id="ld" runat="server" class="Literal-text">Add/Update ProblemType </legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px" width="40%">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        ProblemType:</td>
                    <td>
                        <asp:TextBox ID="txt_ProbType" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_ProbType" runat="server" 
                            ControlToValidate="txt_ProbType" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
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
                        &nbsp; <asp:LinkButton ID="lbtn_Cancel" runat="server" CausesValidation="False" 
                            onclick="lbtn_Cancel_Click" BorderStyle="None" CssClass="lnkSubmit">Cancel</asp:LinkButton>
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
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_NewProbType" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_NewProbType_Click" 
                            Width="120px">&nbsp;&nbsp;New Problem Type</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Problem Details</strong></td>
                </tr>
                <tr>
                    <td align="left" height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_ProbType" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        PageSize="25" 
                        Width="99%" DataKeyNames="ProbID" onrowcreated="gv_ProbType_RowCreated" 
                            onrowdatabound="gv_ProbType_RowDataBound" onsorting="gv_ProbType_Sorting" 
                            onselectedindexchanged="gv_ProbType_SelectedIndexChanged" 
                            onrowdeleting="gv_ProbType_RowDeleting" AllowPaging="True" 
                            onpageindexchanging="gv_ProbType_PageIndexChanging">
                        <FooterStyle BackColor="#5D7B9D" ForeColor="White" />
                        <RowStyle Height="20px" 
                            HorizontalAlign="Left" />
                        <Columns>
                            <asp:BoundField HeaderText="S. No" />
                            <asp:BoundField HeaderText="ProbID" DataField="ProbID"></asp:BoundField>
                            <asp:BoundField DataField="ProbDesc" HeaderText="ProblemType" 
                                InsertVisible="False" ReadOnly="True" SortExpression="ProbDesc" />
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