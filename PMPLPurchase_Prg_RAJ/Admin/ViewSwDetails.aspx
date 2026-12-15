<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewSwDetails.aspx.cs" Inherits="Admin_ViewSwDetails" Title="Software Details" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
<script src="../js/jquery.datepick.js" type="text/javascript"></script>
    <link href="../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../styles/style.css" rel="stylesheet" type="text/css" />
 
<link media="screen" href="../Css/dhtmlcalendar.css" rel="stylesheet" />  
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src="../js/calendar.js" type="text/javascript"></script>
    
    <script type="text/javascript">

        $(function() {
        $('#<%= txt_RenewDateFrom.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_RenewDateTo.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        });


        function load() {

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);

        }

        function EndRequest() {

            $(function() {

            $('#<%= txt_RenewDateFrom.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
            $('#<%= txt_RenewDateTo.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });

            });

        }

        
        
    </script>
    
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
<script type="text/javascript" language="javascript">
    Sys.Application.add_load(load);

            </script>
   <div>
    <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
        <tr>
            <td colspan="4" class="td-bg">
                &nbsp;Software List&nbsp;</td>
        </tr>
        <tr>
            <td colspan="4">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                Software Name:</td>
            <td colspan="3">
                <asp:DropDownList ID="ddl_prodName" runat="server">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="right">
                Vendor Name:</td>
            <td colspan="3">
                <asp:DropDownList ID="ddl_Vendor" runat="server">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="right">
                Renewal Date&nbsp; From:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_RenewDateFrom" runat="server" style="width :90px" 
                   ></asp:TextBox>
                <img ID="img_RenDateFrom" runat="server" alt="" 
                                src="~/images/Calendar1.jpg" __designer:mapid="697" 
                    visible="False" /> TO:<asp:TextBox ID="txt_RenewDateTo" runat="server"  style="width :90px" ></asp:TextBox>
                            <img ID="img_RenDateTo" runat="server" alt="" 
                                src="~/images/Calendar1.jpg" __designer:mapid="697" 
                    visible="False" /></td>
        </tr>
        <tr>
            <td align="right">
                Software Category:</td>
            <td colspan="3">
                <asp:DropDownList ID="ddl_SwCate" runat="server">
                    <asp:ListItem Value="0" Selected="True">---- Select ----</asp:ListItem>
                    <asp:ListItem>Freeware</asp:ListItem>
                    <asp:ListItem>Licensed</asp:ListItem>
                </asp:DropDownList>
                        <asp:CustomValidator ID="CV_RenewDateTo" runat="server" 
                            onservervalidate="CV_RenewDateTo_ServerValidate"></asp:CustomValidator>
            </td>
        </tr>
        <tr>
            <td align="right">
                Expired Items:</td>
            <td colspan="3">
                <asp:CheckBox ID="chk_ExpItem" runat="server" Text="Expired" />
            </td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td colspan="3">
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td colspan="3">
                            <asp:LinkButton ID="lbtn_Search" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Search_Click">Search</asp:LinkButton>
                            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td colspan="3">
                            <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td colspan="3">
                            &nbsp;</td>
        </tr>
        <tr>
            <td>
                        &nbsp;<asp:LinkButton ID="lbtn_New" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_New_Click" 
                            Width="100px">New Software</asp:LinkButton>
                    </td>
            <td colspan="3">
                            &nbsp;</td>
        </tr>
        <tr>
            <td>
                </td>
            <td colspan="3">
                            </td>
        </tr>
        <tr>
            <td colspan="4">
                   <asp:GridView ID="gv_ViewSwDetails" runat="server" AutoGenerateColumns="False" 
                       Width="100%" onrowcreated="gv_ViewSwDetails_RowCreated" 
                       onrowdatabound="gv_ViewSwDetails_RowDataBound" DataKeyNames="ProdID" 
                       onrowdeleting="gv_ViewSwDetails_RowDeleting">
                       <Columns>
                           <asp:TemplateField>
                               <ItemTemplate>
                                   <asp:CheckBox ID="chk_Select" runat="server" />
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:BoundField DataField="ProdID" HeaderText="ProdID" />
                           <asp:ButtonField DataTextField="ProdName" HeaderText="Software Name" 
                               SortExpression="ProdName" >
                           <HeaderStyle HorizontalAlign="Left" />
                           </asp:ButtonField>
                           <asp:BoundField DataField="ProdDesc" HeaderText="Description" >
                           <HeaderStyle HorizontalAlign="Left" />
                           </asp:BoundField>
                           <asp:BoundField DataField="Version" HeaderText="Version" />
                           <asp:BoundField DataField="SwType" HeaderText="Type" />
                           <asp:BoundField DataField="No_License" HeaderText="No of License" />
                           <asp:BoundField DataField="No_Installation" HeaderText="No Of Installation" />
                           <asp:BoundField DataField="Status" HeaderText="Status" />
                           <asp:HyperLinkField DataNavigateUrlFields="ProdID" 
                               DataNavigateUrlFormatString="~/Admin/SwDetails.aspx?type=E&amp;prodid={0}" 
                               Text="Edit">
                               <ControlStyle Font-Underline="True" />
                               <ItemStyle Font-Underline="True" />
                           </asp:HyperLinkField>
                           <asp:HyperLinkField DataNavigateUrlFields="ProdID" 
                               DataNavigateUrlFormatString="~/Admin/SwDetails.aspx?type=rn&amp;prodid={0}" 
                               Text="Renew">
                               <ControlStyle Font-Underline="True" />
                               <ItemStyle Font-Underline="True" Font-Italic="False" />
                           </asp:HyperLinkField>
                           <asp:ButtonField CommandName="Delete" Text="Delete" />
                           <asp:ButtonField CommandName="Delete" Text="Putin" />
                       </Columns>
                   </asp:GridView>
               </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
   </div>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>