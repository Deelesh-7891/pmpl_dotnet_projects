<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="NewSystem.aspx.cs" Inherits="Admin_NewSystem" Title="New System" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script src="../js/jquery-1.4.2.min.js" type="text/javascript"></script>
<style type="text/css">
        .modalBackground 
        {
	        background-color:Gray;
	        filter:alpha(opacity=70);
	        opacity:0.7;
        }
</style>
<script type="text/javascript">

function showPopUp_hw()
 {
     $find("financeCompanyDetailModalBehaviour").show();   
    //$('#pnlPopup').show();
 }
 function showPopUp_Sw() {
     $find("financeCompanyDetailModalBehaviour1").show();
     //$('#pnlPopup').show();
 }
 function SetUniqueRadioButton1(strGroupName, current) {
     $("input[name$='" + strGroupName + "']").attr('checked', false);
     current.checked = true;
 }
</script>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="upt_main" runat="server"><ContentTemplate>
    <div id="maindiv">
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
        <tr>
            <td colspan="4" height="20px" align="left" bgcolor="#D8D8D8"><strong>System Creation</strong></td>
        </tr>
        <tr>
            <td align="right">System ID:</td>
            <td align="left">
                <asp:TextBox ID="txt_SystemID" runat="server" MaxLength="20"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_sysid" runat="server" 
                    ControlToValidate="txt_SystemID" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
            <td align="right">Location:</td>
            <td align="left">
                <asp:DropDownList ID="ddl_SystemLocation" AutoPostBack="true" runat="server" Width="129px" 
                    onselectedindexchanged="ddl_SystemLocation_SelectedIndexChanged"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfv_loc" runat="server" 
                    ControlToValidate="ddl_SystemLocation" Display="Dynamic" ErrorMessage="*" 
                    InitialValue="0"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="right">System Name:</td>
            <td align="left">
                <asp:TextBox ID="txt_SystemName" runat="server" MaxLength="20"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_sysname" runat="server" 
                    ControlToValidate="txt_SystemName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
            <td align="right">Store:</td>
            <td align="left">
                <asp:DropDownList ID="ddl_Store" runat="server" AutoPostBack="true" Width="129px" 
                    onselectedindexchanged="ddl_Store_SelectedIndexChanged"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfv_store" runat="server" 
                    ControlToValidate="ddl_Store" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="right">System Type:</td>
            <td align="left">
                <asp:DropDownList ID="ddl_SystemType" runat="server" Width="129px"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfv_systype" runat="server" 
                    ControlToValidate="ddl_SystemType" Display="Dynamic" ErrorMessage="*" 
                    InitialValue="0"></asp:RequiredFieldValidator>
            </td>
            <td align="right">
                <asp:CheckBox ID="chk_id" runat="server" AutoPostBack="True" 
                    oncheckedchanged="chk_id_CheckedChanged" />
            </td>
            <td align="left">
                <asp:LinkButton ID="lbtn_chgsys" runat="server" BorderStyle="None" 
                    CssClass="lnkSubmit" onclick="lbtn_chgsys_Click" Width="100px">Update Header</asp:LinkButton>
                &nbsp;&nbsp;&nbsp;
                <asp:LinkButton ID="lbtn_chid" runat="server" BorderStyle="None" 
                    CssClass="lnkSubmit" onclick="lbtn_chid_Click" Width="100px">Update ID</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
            </td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td colspan="4">
            <div id="SwHwDetails" runat="server">
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td height="20px" align="left" bgcolor="#A9D0F5"><strong>Hardware/Software Description</strong></td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <cc1:TabContainer ID="Tab_Details" Style="z-index: -1" ActiveTabIndex="0" 
                                runat="server" Width="100%">
                                <cc1:TabPanel ID="TabPanel_Hw" runat="server" HeaderText="Hardware">
                                    <HeaderTemplate>Hardware</HeaderTemplate>
                                    <ContentTemplate>
                                     <asp:Panel runat="server" ID="h" Height="300px" ScrollBars="Both">
                                        <table style="width:100%;" class="text-font">
                                            <tr>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="gv_HwDetail" runat="server" AutoGenerateColumns="False" 
                                                        Width="100%" onrowcreated="gv_HwDetail_RowCreated" SkinID="NewGrid" 
                                                        onrowdatabound="gv_HwDetail_RowDataBound" 
                                                        onselectedindexchanged="gv_HwDetail_SelectedIndexChanged">
                                                        <Columns>
                                                            <asp:ButtonField CommandName="Select" Text="Delete" />
                                                            <asp:TemplateField>
                                                                <ItemTemplate><img ID="imgpopup" onclick="showPopUp_hw()" runat="server" alt="" src="~/Admin/images/sb.JPG"/></ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="SysHwID" HeaderText="SysHwID" />
                                                            <asp:TemplateField HeaderText="ItemCode">
                                                                <ItemTemplate>
                                                                    <asp:HyperLink ID="hlnk_ItemCode" runat="server" Text='<%# Eval("ItemCode") %>' 
                                                                        ForeColor="Blue">
                                                                    </asp:HyperLink>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
                                                            <asp:BoundField DataField="ItemGroup" HeaderText="ItemGroup" />
                                                            <asp:BoundField HeaderText="ManageBySerNo" DataField="ManageBySerNo" />
                                                            <asp:BoundField HeaderText="AvailQty" DataField="AvailQty" />
                                                            <asp:TemplateField HeaderText="Used">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txt_Quantity" Text='<%# Eval("UsedQuantity") %>' Width="30px" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                                <ItemStyle Width="30px" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="SerialNum">
                                                                <ItemTemplate>
                                                                    <asp:HyperLink ID="hlnk_SerialNum" runat="server" Text='<%# Eval("SerialNum") %>' 
                                                                        ForeColor="Blue">
                                                                    </asp:HyperLink>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Center" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField HeaderText="MfrSerialNum" DataField="MfrSerialNum" />                                                                                
                                                            <asp:BoundField HeaderText="MfrDate" DataField="MfrDate" />
                                                            <asp:BoundField HeaderText="ExpireDate" DataField="ExpireDate" />
                                                            <asp:BoundField HeaderText="MfrWarantyStartDt" DataField="MfrWarantyStartDt" />
                                                            <asp:BoundField HeaderText="MfrWarantyEndDt" DataField="MfrWarantyEndDt" />
                                                            <asp:BoundField HeaderText="Manufacturer" DataField="Manufacturer" />
                                                            <asp:BoundField HeaderText="MakeType" DataField="MakeType" />
                                                            <asp:BoundField HeaderText="PurchaseDate" DataField="PurchaseDate" />
                                                            <asp:BoundField HeaderText="InvoiceNo" DataField="InvoiceNo" />
                                                            <asp:BoundField HeaderText="Invoicedate" DataField="Invoicedate" />
                                                            <asp:BoundField HeaderText="Remarks" DataField="Remarks" /> 
                                                            <asp:BoundField HeaderText="ModelNo" DataField="ModelNo" /> 
                                                            <asp:BoundField HeaderText="ConfigDetail" DataField="ConfigDetail" /> 
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                </td>
                                            </tr>
                                        </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </cc1:TabPanel>
                                <cc1:TabPanel ID="TabPanel_Sw" runat="server" HeaderText="Software">
                                    <HeaderTemplate>Software</HeaderTemplate>
                                    <ContentTemplate>
                                    <table style="width:100%;" class="text-font">
                                    <tr>
                                        <td><img ID="imgpopup1" onclick="showPopUp_Sw()" runat="server" 
                                                src="~/Admin/images/sb.JPG"/>
                                                <asp:LinkButton ID="lbtn_cgnsw" runat="server" BorderStyle="None" 
                                                CssClass="lnkSubmit" onclick="lbtn_cgnsw_Click" Width="100px">Change 
                                            Software</asp:LinkButton> 
                                                </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        <asp:Panel ID="s" runat="server" Height="300px" ScrollBars="Both">
                                            <asp:GridView ID="gv_SwDetail" runat="server" AutoGenerateColumns="False" 
                                                SkinID="NewGrid" Width="100%" onrowcreated="gv_SwDetail_RowCreated">
                                                <Columns>
                                                    <asp:BoundField HeaderText="SysSwID" DataField="SysSwID" />
                                                    <asp:BoundField HeaderText="ProdID" DataField="ProdID" />
                                                    <asp:BoundField HeaderText="ProdName" DataField="ProdName" />
                                                    <asp:BoundField HeaderText="Version" DataField="Version" />
                                                    <asp:BoundField HeaderText="SwType" DataField="SwType" />
                                                </Columns>
                                            </asp:GridView>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                    </tr>
                                    </table>
                                    </ContentTemplate>
                                </cc1:TabPanel>
                                <cc1:TabPanel ID="TabPanel_Config" runat="server" HeaderText="Configuration">
                                <HeaderTemplate>Configuration</HeaderTemplate>
                                <ContentTemplate>
                                <table style="width:100%;" class="text-font">
                                <tr>
                                <td></td>
                                </tr>
                                <tr>
                                <td><asp:TextBox ID="txt_CofigDetails" runat="server" Height="50px" MaxLength="250" 
                    SkinID="TxtMulti_Rem" TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_config" runat="server" 
                    ControlToValidate="txt_CofigDetails" Display="Dynamic" 
                    ErrorMessage="*(manadatory)" EnableClientScript="False" Enabled="False" 
                                        EnableViewState="False"></asp:RequiredFieldValidator></td>
                                </tr>
                                <tr>
                                <td></td>
                                </tr>
                                </table>
                                </ContentTemplate>
                                </cc1:TabPanel>
                            </cc1:TabContainer>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" height="40px" bgcolor="#D8D8D8">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Submit</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_Close" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Close_Click" CausesValidation="False">Close</asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                </table>
            </div>
            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
        <tr>
            <td colspan="4">
            <asp:Panel ID="pnlPopup" runat="server" Width="500px" style="display:none;" class="detail">
                <table style="width:100%;" class="text-font">
                    <tr>
                        <td height="20px" align="center" bgcolor="#A9D0F5"><strong>Hardware Selection</strong></td>
                    </tr>
                    <tr>
                        <td>
                        <asp:Button id="btnShowPopup" runat="server" style="display:none" />
                        <cc1:ModalPopupExtender ID="mdlPopup" runat="server" TargetControlID="btnShowPopup" PopupControlID="pnlPopup" BehaviorID ="financeCompanyDetailModalBehaviour" CancelControlID="btnClose" BackgroundCssClass="modalBackground">
                        </cc1:ModalPopupExtender>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        <asp:Panel ID="scroll_panel" Width="600px" Height="400px" ScrollBars="Both" runat="server">
                            <asp:GridView ID="gv_hw" runat="server" AutoGenerateColumns="False" 
                                Width="100%" onrowdatabound="gv_hw_RowDataBound" 
                                onrowcreated="gv_hw_RowCreated">
                            <Columns>
                                <%--<asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:RadioButton ID="rbt_hw" GroupName="MyGroupName" runat="server" />
                                    </ItemTemplate>                            
                                </asp:TemplateField>--%>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_hw" runat="server"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" />
                                <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
                                <asp:BoundField DataField="ItemGroup" HeaderText="ItemGroup" />
                                <asp:BoundField DataField="ManageBySerNo" HeaderText="ManageBySerNo" />
                                <asp:BoundField DataField="AvailQty" HeaderText="Quantity" />
                                <asp:BoundField DataField="SerialNum" HeaderText="SerialNum" />
                                <asp:BoundField HeaderText="MfrSerialNum" DataField="MfrSerialNum" />                                                                                
                                <asp:BoundField HeaderText="MfrDate" DataField="MfrDate" />
                                <asp:BoundField HeaderText="ExpireDate" DataField="ExpireDate" />
                                <asp:BoundField HeaderText="MfrWarantyStartDt" DataField="MfrWarantyStartDt" />
                                <asp:BoundField HeaderText="MfrWarantyEndDt" DataField="MfrWarantyEndDt" />
                                <asp:BoundField HeaderText="Manufacturer" DataField="Manufacturer" />
                                <asp:BoundField HeaderText="MakeType" DataField="MakeType" />
                                <asp:BoundField HeaderText="PurchaseDate" DataField="PurchaseDate" />
                                <asp:BoundField HeaderText="InvoiceNo" DataField="InvoiceNo" />
                                <asp:BoundField HeaderText="Invoicedate" DataField="Invoicedate" />
                                <asp:BoundField HeaderText="Remarks" DataField="Remarks" /> 
                                <asp:BoundField HeaderText="Model No" DataField="ModelNo" /> 
                                <asp:BoundField HeaderText="Configuration" DataField="ConfigDetail" /> 
                                
                            </Columns>
                            </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:LinkButton ID="btnSave" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" CausesValidation="false"  onclick="btnSave_Click">Submit</asp:LinkButton>
                            &nbsp;&nbsp;
                            <asp:LinkButton ID="btnClose" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" CausesValidation="false">Close</asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </asp:Panel>
            </td>
        </tr>
        <tr>
            <td colspan="4">
            <asp:Panel ID="pnlPopup1" runat="server" Width="500px" Height="400px" ScrollBars="Both" style="display:none;" class="detail">
                <table style="width:100%;" class="text-font">
                    <tr>
                        <td height="20px" align="center" bgcolor="#A9D0F5"><strong>Software Selection</strong></td>
                    </tr>
                    <tr>
                        <td>
                        <asp:Button id="btnShowPopup1" runat="server" style="display:none" />
                        <cc1:ModalPopupExtender ID="mdlPopup1" runat="server" TargetControlID="btnShowPopup1" PopupControlID="pnlPopup1" BehaviorID ="financeCompanyDetailModalBehaviour1" CancelControlID="btnClose1" BackgroundCssClass="modalBackground">
                        </cc1:ModalPopupExtender>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="gv_Sw" Width="100%" runat="server" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_sw" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="ProdID" DataField="ProdID" />
                                <asp:BoundField HeaderText="ProdName" DataField="ProdName" />
                                <asp:BoundField HeaderText="ProdDesc" DataField="ProdDesc" />
                                <asp:BoundField HeaderText="Version" DataField="Version" />
                                <asp:BoundField HeaderText="SwType" DataField="SwType" />
                                <asp:BoundField HeaderText="No_License" DataField="No_License" />
                                <asp:BoundField HeaderText="No_Installation" DataField="No_Installation" />
                            </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:LinkButton ID="btnSaveSw" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="btnSaveSw_Click">Submit</asp:LinkButton>
                            &nbsp;&nbsp;
                            <asp:LinkButton ID="btnClose1" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" CausesValidation="false">Close</asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
        </tr>
    </table>
</div>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

