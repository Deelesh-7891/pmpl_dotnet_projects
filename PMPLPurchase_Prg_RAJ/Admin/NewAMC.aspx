<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true"
    CodeFile="NewAMC.aspx.cs" Inherits="Admin_NewAMC" Title="New AMC" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<script runat="server">

</script>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src="../js/JS_Utility.js" type="text/javascript">function j_onclick() {

}

</script>

    <%--<script type="text/javascript" language ="javascript">
         function getKeyCode(e)
          {
             if (window.event)
                 return window.event.keyCode;
             else if (e)
                 return e.which;
             else
                 return null;
         }
         function calculateAmt(a, b, c ) 
         {
            // var qty = document.getElementById(a).value;
             var price = document.getElementById(b).value;
             document.getElementById(c).value =price;
             
                             
             var grd = document.getElementById('<%=gv_AMC.ClientID %>');
             var rowcount = grd.rows.length-2;
             var rowindex;
             var tot = 0;
             for (rowindex = 1; rowindex <= rowcount-1; rowindex++) {
                 if (grd.rows[rowindex].cells[4].children[0].value == "" || grd.rows[rowindex].cells[4].children[0].value == null || grd.rows[rowindex].cells[4].children[0].value == NaN) 
                 {

                 }
                 else 
                 {
                   //tot = parseFloat(parseFloat(tot) + parseFloat(grd.rows[rowindex].cells[7].children[0].value));
                     tot = parseFloat(parseFloat(tot) + parseFloat(grd.rows[rowindex].cells[4].children[0].value));
                     
                 }
               
             }
             document.getElementById('<%=txt_amount.ClientID %>').value = parseFloat(tot);         
                   }
</script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="right" class="text-font" bgcolor="#E8E8E8" width="100%">
                <tr>
                    <td align="center" bgcolor="#3366CC" class="td-bg" colspan="4">
                        New AMC
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;&nbsp;&nbsp;</td>
                    <td align="left" colspan="2">
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="right" colspan="3">
                        <fieldset ID="fset" >
                        <legend id="j" runat="server" class="Literal-text">Search AMC              
                        </legend>
                        
                            <table class="style1">
                                <tr>
                                    <td>
                                        System ID:</td>
                                    <td align="left">
                                        <asp:TextBox ID="txt_SysID" runat="server" AutoPostBack="True" MaxLength="50" 
                                            ontextchanged="txt_SysID_TextChanged" Width="150px"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="txt_SysID_AutoCompleteExtender" runat="server" 
                                            CompletionInterval="50" CompletionListHighlightedItemCssClass="HighlightRow" 
                                            CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                                            Enabled="True" FirstRowSelected="True" MinimumPrefixLength="1" 
                                            ServiceMethod="GetSystemList" ServicePath="~/wsHelpDesk.asmx" 
                                            TargetControlID="txt_SysID">
                                        </cc1:AutoCompleteExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Serial No:</td>
                                    <td align="left">
                                        <asp:TextBox ID="txt_SerNum" runat="server" AutoPostBack="True" MaxLength="50" 
                                            ontextchanged="txt_SerNum_TextChanged" Width="150px"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="txt_SerNum_AutoCompleteExtender" runat="server" 
                                            CompletionInterval="50" CompletionListHighlightedItemCssClass="HighlightRow" 
                                            CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                                            Enabled="True" FirstRowSelected="True" MinimumPrefixLength="1" 
                                            ServiceMethod="GetSerialNum" ServicePath="~/wsHelpDesk.asmx" 
                                            TargetControlID="txt_SerNum">
                                        </cc1:AutoCompleteExtender>
                                        <asp:LinkButton ID="lbtn_Go" runat="server" CssClass="Border_Div" 
                                            Font-Underline="True" ForeColor="#003399" onclick="lbtn_Go_Click" 
                                            CausesValidation="False">Go</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        
                           </fieldset></td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        AMC Group:
                    </td>
                    <td align="left" colspan="2">
                        <asp:DropDownList ID="ddl_AMCGroup" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_AMCGroup_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_amcgrp" runat="server" ControlToValidate="ddl_AMCGroup"
                            ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;<asp:Label ID="lbl_FDate" runat="server" Text="From Date:" ForeColor="#000099"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFromdate" runat="server" Text="Date" Font-Bold="True"
                            ForeColor="Black"></asp:Label>
                    </td>
                    <td align="left" colspan="2">
                        <asp:Label ID="lbl_Todate" runat="server" ForeColor="#000099" Text="To Date:"></asp:Label>
                        &nbsp; &nbsp;<asp:Label ID="lblTodate" runat="server" Font-Bold="True" ForeColor="Black"
                            Text="Date"></asp:Label>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <asp:GridView ID="gv_AMC" runat="server" AutoGenerateColumns="False" OnRowCreated="gv_AMC_RowCreated"
                            OnRowDataBound="gv_AMC_RowDataBound" ShowFooter="True" Width="80%">
                            <FooterStyle HorizontalAlign="Center" />
                            <Columns>
                                <asp:BoundField DataField="systemid" HeaderText="System ID">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField DataField="systemname" HeaderText="System Name" />
                                <asp:BoundField DataField="locname" HeaderText="Location" />
                                <asp:TemplateField HeaderText="AMC">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_Amc" runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Amount">
                                    <FooterTemplate>
                                        <%-- Total Amount :
                                        <asp:TextBox ID="txt_amount" runat="server"></asp:TextBox>--%>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_Amount" onkeypress="return keyRestrict(event,'1234567890.')"
                                            runat="server" Text='<%# Eval("Amc_Amount") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="isamc" HeaderText="ISAMC" />
                                <asp:BoundField DataField="AMCID" HeaderText="AMCID" />
                                <asp:BoundField DataField="SerialNum" HeaderText="SerialNum" />
                                <asp:BoundField DataField="MakeType" HeaderText="Product No" />
                                <asp:BoundField DataField="AID" HeaderText="AID" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="img_Delete" ImageUrl="~/images/imgdelete.jpg" 
                                            runat="server" onclick="img_Delete_Click" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="4">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="right" class="style3">
                        Attachment :
                    </td>
                    <td align="left" class="style3" colspan="2">
                        <asp:FileUpload ID="fu_AMC" runat="server" />
                        <asp:LinkButton ID="lbtn_attch" runat="server" CssClass="lnkSubmit" OnClick="lbtn_attch_Click"
                            Width="50px">Attach</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="4">
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                        <asp:Label ID="Label1" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="4">
                        <asp:GridView ID="gv_Attach" runat="server" AutoGenerateColumns="False" OnRowCreated="gv_Attach_RowCreated"
                            OnRowDataBound="gv_Attach_RowDataBound" OnRowDeleting="gv_Attach_RowDeleting"
                            Width="80%" OnSelectedIndexChanged="gv_Attach_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField HeaderText="S.No" />
                                <asp:BoundField DataField="AttachID" HeaderText="AttachID" />
                                <asp:BoundField DataField="AttachName" HeaderText="AttachName" />
                                <asp:BoundField DataField="FileName" HeaderText="FileName" />
                                <asp:BoundField DataField="Size" HeaderText="Size" />
                                <asp:ButtonField CommandName="Delete" Text="Delete" />
                                <asp:ButtonField CommandName="Select" Text="Download" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center" height="20px">
                        &nbsp;<asp:LinkButton ID="lbtn_Submit" runat="server" CssClass="lnkSubmit" Width="60px"
                            OnClick="lbtn_Submit_Click">Submit</asp:LinkButton>
                        &nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" CausesValidation="False" CssClass="lnkSubmit"
                            OnClick="lbtn_Cancel_Click" Width="60px">Cancel</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="gv_Attach" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
