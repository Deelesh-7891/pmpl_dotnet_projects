<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true"
    CodeFile="SystemDetail.aspx.cs" Inherits="Admin_SystemDetail" Title="Untitled Page" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
      <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE6" >  
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>    
    <link href="../Css/dhtmlcalendar.css" rel="stylesheet" type="text/css" />  
    <script src="../js/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script src="../js/jquery-ui-1.8.1.custom.min.js" type="text/javascript"></script>
    <link href="../Css/ui-lightness/jquery-ui-1.8.1.custom.css" rel="stylesheet" type="text/css" />
    <%--<script src="<%=ResolveUrl("../js/jquery-1.4.2.min.js") %>" type="text/javascript"></script>
    <script src="<%=ResolveUrl("../js/jquery-ui-1.8.1.custom.min.js") %>" type="text/javascript"></script>--%>
    
    <style type="text/css">
        .Div-Style
        {
        	display: none;
            width: 300px;
            height: 300px;
            background-color: #FAAFBE;
            font-family: Arial;
            font-weight: bold;
            font-style: normal;
            color: Black;
            border: solid 2px #000000;
            position: absolute;
            top: 150px;
            left: 350px;
        }
        .Div-Style-Hw
        {
            display: none;
            width: 300px;
            height: 300px;
            background-color: #FAAFBE;
            font-family: Arial;
            font-weight: bold;
            font-style: normal;
            color: Black;
            border: solid 2px #000000;
            position: absolute;
            top: 200px;
            left: 350px;
        }
        .Div-Main
        {
            background-color: Gray;
        }
    </style>
    <script type="text/javascript">
			$(function(){
                $('#tabs').tabs();
                });
		</script>
    <script type="text/javascript">
    function showPopUp() 
    {
        $.blockUI({ message : $('#divConfirmBox') });
    }
    function showPopUp1() 
    {
        $.blockUI({ message : $('#ConfirmSw') });
    }
    function hidePopUp2()
    {
        $('#gvdiv').hide();
        $('#maindiv').show();
    }
    function hidePopUp3()
    {
        $('#gvhw').hide();
        $('#maindiv').show();
    }
    function showPopUp2() 
    {
        $('#maindiv').hide();
        $('#gvdiv').show(1000);
    }
    function showPopUp_hw() 
    {
        $('#maindiv').hide();        
        $('#gvhw').show(1000);
    }
    function showDetail() 
    {
        $('#showtab').show();
    }
    
    function SetUniqueRadioButton(strGroupName, current,txt1)
    {
        $("input[name$='" + strGroupName + "']").attr('checked', false);
        current.checked = true;
        $('#hdn_code').value= txt1;
        var HiddenValue = document.getElementById("<%= hdn_code.ClientID %>").value
        document.getElementById("<%= hdn_code.ClientID %>").value=txt1;    
    }
    function SetUniqueRadioButton1(strGroupName, current)
    {
        $("input[name$='" + strGroupName + "']").attr('checked', false);
        current.checked = true;          
    }  
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" runat="Server">
    <%--<my:uc ID="uc1" runat="server" />--%>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional"  runat="server">
        <ContentTemplate>
           <div id="maindiv">
           <%--<asp:UpdatePanel ID="up_upper" runat="server"><ContentTemplate>--%>
           <fieldset id="fldSetAddUpdate" runat="server">
                    <legend class="Literal-text" id="ld" runat="server">
                        <asp:Literal ID="ltl_Head" Text="Add System" runat="server" /></legend>
                    <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                        <tr>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="35%" height="10px">
                                &nbsp;
                            </td>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="29%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="td-bg" width="18%">
                                System Info&nbsp;&nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="29%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                System ID:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_SystemID" runat="server" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_SysID" runat="server" ControlToValidate="txt_SystemID"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                System Name:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_SystemName" runat="server" MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_SysName" runat="server" ControlToValidate="txt_SystemName"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                System Type:&nbsp;
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddl_SystemType" runat="server" Width="129px">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_SysType" runat="server" ControlToValidate="ddl_SystemType"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                Location:
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddl_SystemLoc" AutoPostBack="true" runat="server" 
                                    Width="129px" onselectedindexchanged="ddl_SystemLoc_SelectedIndexChanged"
                                    >
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_SysLoc" runat="server" ControlToValidate="ddl_SystemLoc"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <%--</ContentTemplate></asp:UpdatePanel>--%>
            <table style="width: 100%;" class="text-font">
            <tr>
                <td align="center" height="20px">
                    <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td height="20px" align="center" bgcolor="#CCCCFF">
                    <strong>System Details</strong>
                </td>
            </tr>
            <tr>
                <td align="left" height="10px">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td align="left" height="25px">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="left" height="10px">
                <asp:Panel ID="pnl_hide" runat="server">
                    <div id="tabs">
			            <ul>
				            <li><a href="#tabs-1">Hardware</a></li>
				            <li><a href="#tabs-2">Software</a></li>
			            </ul>
			            <div id="tabs-1">
			            <asp:UpdatePanel ID="uphw" UpdateMode="Conditional" runat="server"><ContentTemplate>
			            <asp:Panel ID="scroll_panel" ScrollBars="Both" Width="700px" Height="150px" runat="server">
                        <asp:GridView ID="gv_HwDetail" runat="server" AutoGenerateColumns="False" Width="100%"
                            OnRowDataBound="gv_HwDetail_RowDataBound" 
                            onrowcreated="gv_HwDetail_RowCreated" 
                            onselectedindexchanged="gv_HwDetail_SelectedIndexChanged" ShowFooter="True">
                            <Columns>
                                <asp:ButtonField CommandName="Select" Text="Delete" />
                                <asp:BoundField HeaderText="sno" />
                                <asp:BoundField HeaderText="SysHwID" DataField="SysHwID" />
                                <asp:TemplateField HeaderText="Item Code">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_ItemCode" Text='<%# Eval("ItemCode") %>' runat="server"></asp:TextBox><%--<input
                                            id="btn_d" type="button" value="button" onclick="showPopUp_hw()" />--%><img ID="imgpopup" onclick="showPopUp_hw()" runat="server" alt="" src="~/Admin/images/sb.JPG"/>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:LinkButton ID="lbnt_AddNew" runat="server" CausesValidation="False">Add New Row</asp:LinkButton>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="ItemName" DataField="ItemName" />
                                <asp:BoundField HeaderText="ItemGroup" DataField="ItemGroup" />
                                <asp:BoundField HeaderText="ManageBySerNo" DataField="ManageBySerNo" />         
                                <asp:TemplateField HeaderText="From Store">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddl_Store" AutoPostBack="true" runat="server" 
                                            onselectedindexchanged="ddl_Store_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>                                                                               
                                <asp:BoundField HeaderText="AvailQty" DataField="AvailQty" />                                                                                
                                <asp:TemplateField HeaderText="UsedQuantity">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_Quantity" Text='<%# Eval("UsedQuantity") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                                                                      
                                <asp:TemplateField HeaderText="SerialNum">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddl_SerialNum" AutoPostBack="true" runat="server" 
                                            onselectedindexchanged="ddl_SerialNum_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </ItemTemplate>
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
                                <asp:TemplateField HeaderText="To Store">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddl_StoreTo" AutoPostBack="false" runat="server">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>                                
                            </Columns>
                            <FooterStyle Font-Bold="True" />
                        </asp:GridView>
                        </asp:Panel>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lbtn_Submit" />
                            <asp:PostBackTrigger ControlID="btn_gdselect" />
                            <asp:PostBackTrigger ControlID="btn_hwSelect" />
                            <asp:PostBackTrigger ControlID="ddl_SystemLoc" />
                        </Triggers>
                        </asp:UpdatePanel>
			            </div>
			            <div id="tabs-2">
			            <table>
			            <tr>
			            <td>
			            <input id="btn_s" type="button" value="Click Here" onclick="showPopUp2()" />
			            </td>
			            </tr>
			            <tr>
			            <td>
		                    <asp:GridView ID="Gv_SwDetails" runat="server" AutoGenerateColumns="False" 
                            Width="100%" onrowcreated="Gv_SwDetails_RowCreated" 
                            onrowdatabound="Gv_SwDetails_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="sno" />
                                <asp:BoundField HeaderText="SysSwID" DataField="SysSwID" />
                                <asp:BoundField HeaderText="ProdID" DataField="ProdID" />
                                <asp:BoundField HeaderText="ProdName" DataField="ProdName" />
                                <asp:BoundField HeaderText="Version" DataField="Version" />
                                <asp:BoundField HeaderText="SwType" DataField="SwType" />
                            </Columns>
                            <FooterStyle Font-Bold="True" />
                            </asp:GridView>
                    </td>
                    </tr>
                    </table>
			            </div>			            
		            </div>
		            </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btn_submit" Text="Submit" runat="server" /> 
                    &nbsp;<asp:LinkButton ID="lbtn_Submit" runat="server" BorderStyle="None" 
                        CssClass="lnkSubmit" onclick="lbtn_Submit_Click">Submit</asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:HiddenField ID="hdn_code" runat="server" />
                </td>
            </tr>
            </table>
           </div> 
        <%--</ContentTemplate>--%>
        <%--<Triggers>
            <asp:PostBackTrigger ControlID="btn_submit" />
            <asp:PostBackTrigger ControlID="btn_gdselect" />
            <asp:PostBackTrigger ControlID="btn_hwSelect" />
            <asp:PostBackTrigger ControlID="ddl_SystemLoc" />
        </Triggers>--%>
    <%--</asp:UpdatePanel>--%>
    <div id="gvhw" class="Div-Style-Hw">
    <asp:UpdatePanel ID="Upt2" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <table cellpadding="0" cellspacing="0" class="style1"> 
    <tr><td height="20px" align="center" bgcolor="#FFF380"><strong>Item Details</strong></td></tr>                   
                    <tr><td height="20px"></td></tr>
                    <tr><td></td></tr>   
        <tr>
            <td>
            <div style='width: 200px; height: 250px; overflow: auto;'>
                <asp:GridView ID="gv_Hw" runat="server" AutoGenerateColumns="false" 
                    Width="80%" onrowdatabound="gv_Hw_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:RadioButton ID="rbt_hw" GroupName="MyGroupName" runat="server" />
                            </ItemTemplate>                            
                        </asp:TemplateField>
                        <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" />
                        <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
                        <asp:BoundField DataField="ItemGroup" HeaderText="ItemGroup" />
                        <asp:BoundField DataField="ManageBySerNo" HeaderText="ManageBySerNo" />
                        <asp:BoundField DataField="AvailQty" HeaderText="Quantity" />
                    </Columns>
                </asp:GridView>
            </div>
            </td>
        </tr>
        <tr>
            <td>
            <asp:Button ID="btn_hwSelect" runat="server" UseSubmitBehavior="false" 
                    CausesValidation="false" Text="Select Item" OnClientClick="hidePopUp3()" 
                    onclick="btn_hwSelect_Click" /> <input id="Button1" type="button" value="Close" onclick="hidePopUp3()" />
            </td>
        </tr>
    </table>
    </ContentTemplate>
    </asp:UpdatePanel>
    </div>
    <div id="gvdiv" class="Div-Style">
    <asp:UpdatePanel ID="upd1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <table cellpadding="0" cellspacing="0" class="style1"> 
                    <tr><td height="20px" align="center" bgcolor="#FFF380"><strong>Software Details</strong></td></tr>                   
                    <tr><td height="20px"></td></tr>
                    <tr><td></td></tr>
                        <tr>
                            <td align="center">
                            <div style='width: 200px; height: 250px; overflow: auto;'>
                                <asp:GridView ID="gv_Sw" runat="server" AutoGenerateColumns="False" 
                                    Width="80%" onrowcreated="gv_Sw_RowCreated" 
                                    onrowdatabound="gv_Sw_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_sw" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ProdID" HeaderText="ProdID" />
                                        <asp:BoundField DataField="ProdName" HeaderText="Software" />
                                        <asp:BoundField DataField="Version" HeaderText="Version" />
                                        <asp:BoundField DataField="SwType" HeaderText="Type" />
                                    </Columns>
                                </asp:GridView>
                                </div>    
                            </td>
                        </tr>
                        <tr><td height="20px"></td></tr>                        
                        <tr>
                            <td height="30px" align="center" bgcolor="#FFF380">
                                <asp:Button ID="btn_gdselect" SkinId="btn_popup" runat="server" UseSubmitBehavior="false" CausesValidation="false" Text="Select Item" OnClientClick="hidePopUp2()"  
                                    onclick="btn_gdselect_Click" /> <input id="btn_SwClose" type="button" value="Close" onclick="hidePopUp2()" />
                            </td>
                        </tr>
                        <tr><td></td></tr>                   
                        <tr><td height="20px"></td></tr>
                        <tr><td></td></tr>
                    </table>
    </ContentTemplate>
    </asp:UpdatePanel>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
