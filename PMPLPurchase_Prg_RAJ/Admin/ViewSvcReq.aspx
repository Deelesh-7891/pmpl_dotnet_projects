<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewSvcReq.aspx.cs" Inherits="Admin_ViewSvcReq" Title="View Service Request" %>
<%--<%@ Register Src="~/Admin/UserControls/ucTicketMenu.ascx" TagPrefix="my" TagName="uc" %>
--%>
<%@ Register assembly="IdeaSparx.CoolControls.Web" namespace="IdeaSparx.CoolControls.Web" tagprefix="cc1" %>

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
    <style type="text/css">
        .style2
        {
            width: 470px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
                <table style="width:100%;">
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
                    <tr>
                        <td align="right">
                            Request Status:</td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_ReqStatus" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Priority:</td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_Priority" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Department:</td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_Dept" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Assigned To:</td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_SvcEngineer" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            <asp:LinkButton ID="lbtn_Go" runat="server" CssClass="lnkSubmit" 
                                onclick="lbtn_Go_Click" Width="80px">Go</asp:LinkButton>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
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
            <div>
                <table style="width:100%;">
                    <tr>
                        <td align="right">
                            <asp:HiddenField ID="hdn_SRIDs" runat="server" />
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3">
                            <table cellpadding="0" cellspacing="0" class="style1">
                                <tr>
                                    <td align="center" class="style2">
                                        &nbsp;
                                        <asp:LinkButton ID="lbtn_NewReq" runat="server" CausesValidation="False" 
                                            CssClass="lnkSubmit" onclick="lbtn_NewReq_Click" Width="100px">New Request</asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:LinkButton ID="lbtn_DeleteReq" runat="server" CausesValidation="False" 
                                            CssClass="lnkSubmit" onclick="lbtn_DeleteReq_Click" Width="60px">Delete</asp:LinkButton>
                                        &nbsp; &nbsp;
                                        <asp:LinkButton ID="lbtn_CloseReq" runat="server" CausesValidation="False" 
                                            CssClass="lnkSubmit" Width="60px" onclick="lbtn_CloseReq_Click">Close</asp:LinkButton>
                                    </td>
                                    <td>
                                    <asp:Panel ID="hideass" runat="server">
                                        <table cellpadding="0" cellspacing="0" class="style1">
                                            <tr>
                                                <td align="right">
                                                    <table cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td align="right">
                                                                Assign To:&nbsp;&nbsp;
                                                            </td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_AssignTo" runat="server">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td>
                                                    &nbsp;&nbsp;
                                                    <asp:LinkButton ID="lbtn_Assign" runat="server" CausesValidation="False" 
                                                        CssClass="lnkSubmit" onclick="lbtn_Assign_Click" Width="60px">Assign</asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="3">
                            <asp:Label ID="lbl_Msg1" runat="server" SkinID="RedLableSkin"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="3">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3">          
                                                   
                            <cc1:CoolGridView ID="gv_SvcRequest" runat="server" 
                                Width="1000px" onrowcreated="gv_SvcRequest_RowCreated1" 
                                onrowdatabound="gv_SvcRequest_RowDataBound1" AutoGenerateColumns="False" 
                                DataKeyNames="SRID" onsorting="gv_SvcRequest_Sorting2" 
                                HorizontalAlign="Left" AllowPaging="True" AllowSorting="True" 
                                onpageindexchanging="gv_SvcRequest_PageIndexChanging" PageSize="25" 
                                Height="300px" >
                                
                                <HeaderStyle BackColor="#1D5978" HorizontalAlign="Left" 
                                    VerticalAlign="Middle" Font-Bold="False" Font-Size="13px" 
                                    ForeColor="White" />
                                
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="25px" HeaderStyle-Wrap="false" ItemStyle-HorizontalAlign="Left">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chk" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk" runat="server" TextAlign="Left" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="25px" Wrap="False" />
                                        <ItemStyle HorizontalAlign="Left" Width="25px" />
                                    </asp:TemplateField >
                                    <asp:HyperLinkField  HeaderStyle-Width="125px" DataNavigateUrlFields="SRID" 
                                        DataNavigateUrlFormatString="~/Admin/ServiceReq.aspx?srid={0}" 
                                        DataTextField="SRID" HeaderText="Request No" SortExpression="SRID" >
                                        <ControlStyle Font-Bold="True" />
                                        <HeaderStyle Font-Bold="False" />
                                        <ItemStyle HorizontalAlign="Left" Width="30px" />
                                    </asp:HyperLinkField>
                                    <asp:BoundField DataField="SRSubject" HeaderStyle-Width="125px" HeaderText="Subject" 
                                        SortExpression="SRSubject" >
                                        <HeaderStyle Width="125px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="UserID" HeaderStyle-Width="125px" 
                                        HeaderText="UserID" >
                                        <HeaderStyle Width="125px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="RequesterName" HeaderStyle-Width="125px"  HeaderText="Requester Name" 
                                        SortExpression="RequesterName" >
                                        <HeaderStyle Width="125px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="AssignedToName" HeaderStyle-Width="125px" HeaderText="Assigned To" 
                                        SortExpression="AssignedToName" >
                                        <HeaderStyle Width="125px" />
                                    </asp:BoundField>
                                    <asp:HyperLinkField DataNavigateUrlFields="SRID"  HeaderStyle-Width="100px"
                                        DataNavigateUrlFormatString="~/Admin/SvcReqDetails.aspx?srid={0}" 
                                        DataTextField="ReqStatusName" HeaderText="Status" >
                                        <HeaderStyle Width="100px" />
                                    </asp:HyperLinkField>
                                    <asp:BoundField DataField="DueByTime" HeaderStyle-Width="100px" 
                                        HeaderText="DueBy Time" >
                                        <HeaderStyle Width="100px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CreatedOn" HeaderStyle-Width="100px" HeaderText="Created Date" 
                                        SortExpression="CreatedOn" >
                                        <HeaderStyle Width="100px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PrName"  HeaderStyle-Width="100px" HeaderText="Priority" 
                                        SortExpression="PrName" >
                                        <HeaderStyle Width="100px" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Status" HeaderStyle-Width="80px" DataField="ReqStatusName" 
                                        SortExpression="ReqStatusName" >
                                        <HeaderStyle Width="100px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Performance" HeaderText="Duebytimeval" 
                                        HeaderStyle-Width="100px" >
                                    
                                        <HeaderStyle Width="100px" />
                                    </asp:BoundField>
                                    
                                    <asp:BoundField HeaderText="Performance" HeaderStyle-Width="25px"  >
                                        <HeaderStyle Width="25px" />
                                    </asp:BoundField>
                                     <asp:BoundField HeaderText="Time Taken" HeaderStyle-Width="100px" DataField="TimeTaken">
                                        <HeaderStyle Width="100px" />
                                    </asp:BoundField>
                                </Columns>
                                <BoundaryStyle BorderColor="Gray" BorderStyle="Solid" BorderWidth="1px" />
                            </cc1:CoolGridView>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

   <%--<%@ Register Src="~/Admin/UserControls/ucTicketMenu.ascx" TagPrefix="my" TagName="uc" %>
--%> 

<%--</asp:Content>--%>