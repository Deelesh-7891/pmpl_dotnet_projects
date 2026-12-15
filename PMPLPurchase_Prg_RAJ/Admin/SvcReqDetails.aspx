<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="SvcReqDetails.aspx.cs" Inherits="Admin_SvcReqDetails" EnableEventValidation="false" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />

    <script src="../js/JS_Utility.js" type="text/javascript">function j_onclick() {

}</script>
<style type="text/css">
        .absolute
        {
            position: absolute;
            bottom: 50px;
            left: 500px;
        }
        #bgDiv
        {
            position: absolute;
            top: 0px;
            bottom: 0px;
            left: 0px;
            right: 0px;
            overflow: hidden;
            padding: 0;
            margin: 0;
            height: 900px;
            background-color: black;
            filter: alpha(opacity=50);
            opacity: 0.5;
            z-index: 500;
        }
        #Progress
        {
            position: absolute;
            bottom: 50px;
            left: 450px;
            z-index: 600;
        }
    </style>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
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
            <td align="left">
                Ticket No:</td>
            <td align="left">
                <asp:Label runat="server" ID="lbl_SrId"></asp:Label>
            </td>
            <td align="left">
                Priority:</td>
            <td align="left">
                <asp:Label runat="server" ID="lbl_Priority"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="left">
                Due By Time:</td>
            <td align="left">
                <asp:Label runat="server" ID="lbl_DuebyTime"></asp:Label>
            </td>
            <td align="left">
                Status</td>
            <td align="left">
                <asp:Label runat="server" ID="lbl_Status"></asp:Label>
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
        <tr>
            <td colspan="4" align="left">
                             
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>
                        <cc1:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
                    Width="100%">
                            <cc1:TabPanel runat="server" HeaderText="Request" ID="TabPanel1"><HeaderTemplate>Request</HeaderTemplate><ContentTemplate><asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate><table class="text-font" style="width:100%;"><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr><tr><td align="left" width="18%">Subject:</td><td colspan="3"><asp:TextBox ID="txt_Subject" runat="server" MaxLength="100" Width="80%"></asp:TextBox></td></tr><tr><td align="left" valign="top">Description:</td><td colspan="3"><asp:TextBox ID="txt_Desc" runat="server" MaxLength="1000" SkinID="TxtEdit" 
                                                TextMode="MultiLine" Width="80%"></asp:TextBox></td></tr><tr><td valign="top">Attachments:</td><td colspan="3"><asp:GridView ID="gv_attach" runat="server" AutoGenerateColumns="False" 
                                                onrowdatabound="gv_attach_RowDataBound" 
                                                onselectedindexchanged="gv_attach_SelectedIndexChanged" Width="80%"><Columns><asp:BoundField HeaderText="Sr.No" /><asp:BoundField DataField="FileName" HeaderText="File Name" /><asp:BoundField DataField="AttachName" HeaderText="Attach Name" /><asp:ButtonField CommandName="Select" Text="Download"><ItemStyle Font-Underline="True" /></asp:ButtonField></Columns></asp:GridView></td></tr><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr><tr><td align="left">Category:</td><td><asp:Label ID="lbl_cat" runat="server"></asp:Label></td><td>Level:</td><td><asp:Label ID="lbl_Level" runat="server"></asp:Label></td></tr><tr><td align="left">Sub Category:</td><td><asp:Label ID="lbl_SubCat" runat="server"></asp:Label></td><td>Mode:</td><td><asp:Label ID="lbl_Mode" runat="server"></asp:Label></td></tr><tr><td>Item:</td><td><asp:Label ID="lbl_Item" runat="server"></asp:Label></td><td>Created On:</td><td><asp:Label ID="lbl_CreatedOn" runat="server"></asp:Label></td></tr><tr><td>Template:</td><td><asp:Label ID="lbl_Template" runat="server"></asp:Label></td><td>Created By:</td><td><asp:Label ID="lbl_CreatedBy" runat="server"></asp:Label></td></tr><tr><td>SLA Name:</td><td><asp:Label ID="lbl_SLA" runat="server"></asp:Label></td><td>Assigned To:</td><td><asp:Label ID="lbl_AssignTo" runat="server"></asp:Label></td></tr><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr><tr><td>Requester Name:</td><td><asp:Label ID="lbl_ReqName" runat="server"></asp:Label></td><td>Mobile No:</td><td><asp:Label ID="lbl_Mobile" runat="server"></asp:Label></td></tr><tr><td>Designation:</td><td><asp:Label ID="lbl_Desgn" runat="server"></asp:Label></td><td>Phone No:</td><td><asp:Label ID="lbl_Phone" runat="server"></asp:Label><asp:Label ID="lbl_Extn" runat="server"></asp:Label></td></tr><tr><td>Department:</td><td><asp:Label ID="lbl_Dept" runat="server"></asp:Label></td><td>E-mail:</td><td><asp:Label ID="lbl_Email" runat="server"></asp:Label></td></tr><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr></table></ContentTemplate><Triggers><asp:PostBackTrigger ControlID="gv_attach"/></Triggers></asp:UpdatePanel></ContentTemplate></cc1:TabPanel>
                           
                            <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Resolution"><ContentTemplate><asp:UpdatePanel ID="UpdatePanel2" runat="server"><ContentTemplate><table class="text-font" style="width:100%;"><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr><tr><td>Configuration Updates:</td><td><asp:CheckBox ID="chk_Config" runat="server" AutoPostBack="True" 
                            oncheckedchanged="chk_Config_CheckedChanged" /></td><td>&#160;</td></tr><tr><td>Config Details:</td><td><asp:Label ID="lbl_Config" runat="server"></asp:Label></td><td>&#160;</td></tr><tr><td align="left" valign="top">Resolution:</td><td><asp:TextBox ID="txt_Resolution" runat="server" Height="100px" 
                                SkinID="MultiLineText" TextMode="MultiLine" Width="400px"></asp:TextBox><asp:RequiredFieldValidator ID="rfv_Resolution" runat="server" Display="Dynamic" 
                                                ErrorMessage="(mandatory)" ControlToValidate="txt_Resolution"></asp:RequiredFieldValidator></td><td>&#160;</td></tr><tr><td align="left">Change Status:</td><td><asp:DropDownList ID="ddl_Status" runat="server"></asp:DropDownList><asp:RequiredFieldValidator ID="rfv_Status" runat="server" 
                            ControlToValidate="ddl_Status" Display="Dynamic" ErrorMessage="(mandatory)" 
                            InitialValue="0"></asp:RequiredFieldValidator></td><td>&#160;</td></tr><tr><td>&#160;</td><td><asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label></td><td>&#160;</td></tr><tr><td>&#160;</td><td>
                                <asp:LinkButton ID="lbtn_Save" runat="server" CssClass="lnkSubmit" 
                            OnClick="lbtn_Save_Click" Width="60px">Save</asp:LinkButton>&#160;&#160;<asp:LinkButton ID="lbtn_CallTransfer" runat="server" 
                            CausesValidation="False" CssClass="lnkSubmit" OnClick="lbtn_CallTransfer_Click" 
                            Width="110px">Call Transfer</asp:LinkButton>&#160;&#160;<asp:LinkButton ID="lbtn_AddToSolun" runat="server" CausesValidation="False" 
                            CssClass="lnkSubmit" OnClick="lbtn_AddToSolution_Click" Width="110px">Add To Solution</asp:LinkButton></td><td>&#160;</td></tr><tr><td>&#160;</td><td>&#160;</td><td>&#160;</td></tr></table></ContentTemplate><Triggers><asp:PostBackTrigger ControlID="chk_Config" /></Triggers></asp:UpdatePanel></ContentTemplate></cc1:TabPanel>
                            <cc1:TabPanel ID="TabPanel3" runat="server" HeaderText="History"><ContentTemplate><asp:UpdatePanel ID="UpdatePanel3" runat="server"><ContentTemplate><table class="text-font" style="width:100%;"><tr><td>&#160;</td><td>&#160;</td></tr><tr><td><asp:GridView ID="gv_ReqHistory" runat="server" AutoGenerateColumns="False" 
                                                OnRowDataBound="gv_ReqHistory_RowDataBound" 
                            Width="100%"><Columns><asp:BoundField HeaderText="S.NO" /><asp:TemplateField HeaderText="Call History"><ItemTemplate><table class="style1"><tr><td align="left" bgcolor="#CCCCFF" width="15%">Updated By:</td><td align="left" bgcolor="#CCCCFF" width="25%"><asp:Label ID="lbl_UpdatedBy" runat="server" Text='<%# Eval("UpdatedBy") %>'></asp:Label></td><td align="left" bgcolor="#CCCCFF" width="15%">Updated On:</td><td align="left" bgcolor="#CCCCFF"><asp:Label ID="lbl_UpdatedOn" runat="server" Text='<%# Eval("UpdatedOn") %>'></asp:Label></td></tr><tr><td align="left">Action:</td><td align="left" colspan="3"><asp:Label ID="lbl_Reason" runat="server" Text='<%#Eval("Reason")%>'></asp:Label></td></tr></table></ItemTemplate><HeaderStyle HorizontalAlign="Left" /><ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" /></asp:TemplateField></Columns></asp:GridView></td><td>&#160;</td></tr><tr><td>&#160;</td><td>&#160;</td></tr></table></ContentTemplate></asp:UpdatePanel></ContentTemplate></cc1:TabPanel>
                        </cc1:TabContainer>
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                            <ProgressTemplate>
                                                <div id="Progress">
                                                    <%--<asp:Panel ID="pnlProgress" runat="server" style="background-color:#ffffff;width:400px">--%>
                                                    <asp:Image ID="Image2" runat="server" ImageUrl="~/images/waiting.gif" Width="100px"
                                                        Height="100px" />
                                                    <%--</asp:Panel>--%>
                                                </div>
                                                <div id="bgDiv">
                                                </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                    </ContentTemplate>                   
                </asp:UpdatePanel>
                 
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
</asp:Content>

