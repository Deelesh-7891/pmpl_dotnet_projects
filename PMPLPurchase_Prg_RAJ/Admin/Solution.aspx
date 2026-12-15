<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="Solution.aspx.cs" Inherits="Admin_Solution" Title="New Solution" %>

<%--<%@ Register src="UserControls/ucKBMenu.ascx" tagname="ucKBMenu" tagprefix="uc1" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
    <uc1:ucKBMenu ID="ucKBMenu1" runat="server" />
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">  
   
        <ContentTemplate>
           
            <table align="right" class="text-font" bgcolor="#E8E8E8" width="100%"  >
                <tr>
                    <td align="left" class="td-bg" colspan="3">
                        &nbsp;
                        <asp:Literal ID="ltl_Head" runat="server" Text="New Solution" />
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;</td>
                    <td align="left">
                        Title:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_Title" runat="server" MaxLength="100" Width="80%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Title" runat="server" BorderStyle="None" 
                            ControlToValidate="txt_Title" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;</td>
                    <td align="left">
                        Topic:</td>
                    <td align="left">
                        <asp:DropDownList ID="ddl_Topic"  runat="server" Width="25%">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Topic" runat="server" 
                            ControlToValidate="ddl_Topic" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;</td>
                    <td align="left" valign="top">
                        Contents:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_Content" runat="server" MaxLength="3000" 
                            TextMode="MultiLine" Width="80%" SkinID="TxtEdit"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Content" runat="server" 
                            ControlToValidate="txt_Content" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;</td>
                    <td align="left">
                        Keywords:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_Keywords" runat="server" MaxLength="150" Width="80%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Keyword" runat="server" 
                            ControlToValidate="txt_Keywords" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;</td>
                    <td align="left">
                        Comments:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_Comments" runat="server" MaxLength="500" Width="80%"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pubrow" runat="server">
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                    </td>
                    <td align="left">
                        <asp:CheckBox ID="chk_Publish" runat="server" 
                            Text="Publish this solution in self-service portal also" />
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        Attacments:</td>
                    <td align="left">
                        <asp:FileUpload ID="fu_Attach" runat="server" Width="72%" />
                        <asp:LinkButton ID="lbtn_Attach" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Attach_Click" Width="50px" CausesValidation="False">Attach</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        <asp:GridView ID="gv_Solution" runat="server" AutoGenerateColumns="False" 
                            onrowcreated="gv_Solution_RowCreated" onrowdatabound="gv_Solution_RowDataBound" 
                            onrowdeleting="gv_Solution_RowDeleting" Width="80%" 
                            onselectedindexchanged="gv_Solution_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField HeaderText="S.No" />
                                <asp:BoundField DataField="AttachID" HeaderText="AttachID" />
                                <asp:BoundField DataField="AttachName" HeaderText="AttachName" />
                                <asp:BoundField DataField="FileName" HeaderText="FileName" />
                                <asp:BoundField DataField="Size" HeaderText="Size" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:ButtonField CommandName="Delete" Text="Delete" />
                                <asp:ButtonField CommandName="Select" Text="Download" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        &nbsp;</td>
                </tr>
                <tr id="statrow" runat="server">
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        Status:</td>
                    <td align="left">
                        <asp:DropDownList ID="ddl_Status" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Status" runat="server" 
                            ControlToValidate="ddl_Status" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="right">
                        &nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_Add" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Add_Click" Width="60px">Add</asp:LinkButton>
                        &nbsp;
                        <asp:LinkButton ID="lbtn_Cancel" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Cancel_Click" Width="60px" CausesValidation="False">Cancel</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td align="left">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
           
        </ContentTemplate>
       <Triggers>
        <asp:PostBackTrigger ControlID="gv_Solution" />
            <%--<asp:PostBackTrigger ControlID="gv_Attach" />--%>
            <%--<asp:PostBackTrigger ControlID="lbnt_SendSMS" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

