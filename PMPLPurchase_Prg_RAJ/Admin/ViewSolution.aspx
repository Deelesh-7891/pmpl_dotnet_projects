<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewSolution.aspx.cs" Inherits="Admin_ViewSolution" Title="Solution List" %>

<%--<%@ Register src="UserControls/ucKBMenu.ascx" tagname="ucKBMenu" tagprefix="uc1" %>--%>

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
    </script>
</asp:Content>

<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
  <uc1:ucKBMenu ID="ucKBMenu1" runat="server" />
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div runat="server" id="divmain">
        <table runat="server" class="text-font" bgcolor="#E8E8E8" align="center" width="100%">
        <tr>
        <td class="td-bg">&nbsp; <asp:Literal ID="ltl_Head" Text="Solution List" 
                runat="server"/></td>
        </tr>
            <tr>
                <td>
                    <table style="width:100%;">
                        <tr>
                            <td width="12%" align="right">
                                <asp:Label ID="lbl_filtby" Font-Bold="false" runat="server">Filter By:</asp:Label></td>
                            <td>
                                <asp:DropDownList ID="ddl_Status" runat="server" AutoPostBack="True" 
                                    onselectedindexchanged="ddl_Status_SelectedIndexChanged">
                                </asp:DropDownList>
                                &nbsp;&nbsp;&nbsp;
                                <asp:TextBox ID="txt_keyword" runat="server"></asp:TextBox>
                                &nbsp;<asp:LinkButton ID="lbtn_Go" runat="server" CausesValidation="False" 
                                    CssClass="lnkSubmit" onclick="lbtn_Go_Click" Width="40px">Go</asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;<table style="width:100%;">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lbtn_NewSolution" runat="server" CssClass="lnkSubmit" 
                                    onclick="lbtn_NewSolution_Click" Width="100px" CausesValidation="False">New Solution</asp:LinkButton>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lbtn_Delete" runat="server" CssClass="lnkSubmit" 
                                    onclick="lbtn_Delete_Click" Width="60px" CausesValidation="False">Delete</asp:LinkButton>
                                &nbsp;
                                <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                            </td>
                            <td align="right" width="12%">
                                <asp:DropDownList ID="ddl_Approve" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td width="12%">
                                <asp:LinkButton ID="lbtn_Approve" runat="server" CssClass="lnkSubmit" 
                                    onclick="lbtn_Approve_Click1" Width="60px">Approve</asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
        <tr>
        <td>
            <asp:GridView ID="gv_Soln" runat="server" AutoGenerateColumns="False" 
                Width="100%" onselectedindexchanged="gv_Soln_SelectedIndexChanged" 
                DataKeyNames="SolID" onrowdatabound="gv_Soln_RowDataBound" 
                onrowcreated="gv_Soln_RowCreated" AllowPaging="True" 
                onpageindexchanging="gv_Soln_PageIndexChanging">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:CheckBox ID="chk_Select" runat="server" />
                            &nbsp;
                        </ItemTemplate>
                        <HeaderTemplate>
                            <asp:CheckBox ID="chk_SelectAll"  runat="server" />
                        </HeaderTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="SolID" HeaderText="ID">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Subject">
                        <ItemTemplate>
                            <table align="left" class="style1">
                                <tr>
                                    <td colspan="2">
                                        <asp:HyperLink ID="hlnk_Title" runat="server" ForeColor="Blue" 
                                            NavigateUrl="~/Admin/Solution.aspx" Text='<%# Eval("Title") %>'></asp:HyperLink>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" width="10%" style="color: #FF0000">
                                        Topic:</td>
                                    <td align="left">
                                        <asp:Label ID="lbl_Topic" runat="server" Text='<%# Eval("Topic") %>' 
                                            SkinID="GridLableSkin"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" colspan="2">
                                        <%--<asp:Label ID="lbl_Content" runat="server" SkinID="GridLableSkin" 
                                            Text='<%# Eval("Contents") %>'></asp:Label>--%>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="40%" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="No_Views" HeaderText="Views">
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Status" HeaderText="Status">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CreatedOn" HeaderText="Created On">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CreatedByName" HeaderText="Created By">
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:ButtonField Text="Edit" CommandName="Select" >
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:ButtonField>
                </Columns>
            </asp:GridView>
            </td>
        </tr>
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
        <tr>
            <td>
            </td>
        </tr>
        </table>
        </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

