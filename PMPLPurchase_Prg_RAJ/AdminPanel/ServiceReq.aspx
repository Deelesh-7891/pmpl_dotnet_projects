<%@ Page Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true"
    CodeFile="ServiceReq.aspx.cs" ValidateRequest="false" EnableEventValidation="false"
    Inherits="Admin_ServiceReq" Title="Create Service Request" %>

<%--<%@ Register Src="~/Admin/UserControls/ucTicketMenu.ascx" TagPrefix="my" TagName="uc" %>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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

    <script type="text/javascript">


    function setHourglass() {
        document.body.style.cursor = 'wait';
        var t = setTimeout("myFunction()", 400000);
    }
    function myFunction() {
        document.body.style.cursor = 'default';
    }

//    // Get the instance of PageRequestManager.
//    var prm = Sys.WebForms.PageRequestManager.getInstance();  
//    // Add initializeRequest and endRequest
//    prm.add_initializeRequest(prm_InitializeRequest);
//    prm.add_endRequest(prm_EndRequest);

//    // Called when async postback begins
//    function prm_InitializeRequest(sender, args) {
//        // get the divImage and set it to visible
//        var panelProg = $get('divImage');
//        panelProg.style.display = '';
//        // reset label text
//        

//        // Disable button that caused a postback
//        $get(args._postBackElement.id).disabled = true;
//    }

//    // Called when async postback ends
//    function prm_EndRequest(sender, args) {
//        // get the divImage and hide it again
//        var panelProg = $get('divImage');
//        panelProg.style.display = 'none';

//        // Enable button that caused a postback
//        $get(sender._postBackSettings.sourceElement.id).disabled = false;
//    }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div>
                <table style="width: 100%;" bgcolor="#E8E8E8" class="text-font  ">
                    <tr>
                        <td align="center">
                            <table bgcolor="#E8E8E8" class="text-font  " style="width: 90%;">
                                <tr>
                                    <td align="left" bgcolor="#719DDB" class="Literal-text" colspan="4" height="10%">
                                        &nbsp; Stock Information:&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" width="16%">
                                        &nbsp;
                                    </td>
                                    <td width="25%">
                                        &nbsp;
                                    </td>
                                    <td width="17%">
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                           <%--     <tr>
                                    <td align="left">
                                        &nbsp; Mode: <span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Mode" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_Mode" runat="server" ControlToValidate="ddl_Mode"
                                            Display="Dynamic" ErrorMessage="(mandatory)" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left">
                                        Status: <span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Status" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_Status" runat="server" ControlToValidate="ddl_Status"
                                            Display="Dynamic" ErrorMessage="(mandatory)" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp; Priority:
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Priority" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        Level:<span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Level" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_Level" runat="server" ControlToValidate="ddl_Level"
                                            Display="Dynamic" ErrorMessage="(mandatory)" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td align="left" colspan="4">
                                        <div>
                                            <table frame="border" style="width: 90%;" border="1">
                                                <tr>
                                                    <td align="left" width="18%">
                                                        &nbsp;
                                                    </td>
                                                    <td width="30%">
                                                        &nbsp;
                                                    </td>
                                                    <td width="22%">
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                 <td align="left">
                                        &nbsp; Location: <span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Mode" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_Mode" runat="server" ControlToValidate="ddl_Mode"
                                            Display="Dynamic" ErrorMessage="(mandatory)" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                                 <%--   <td align="left">
                                                        &nbsp; Requester Name: <span style="color: #FF0000">*</span>
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_ReqName" runat="server" AutoPostBack="True" OnTextChanged="txt_ReqName_TextChanged"
                                                            Width="150px"></asp:TextBox>
                                                        <cc1:AutoCompleteExtender ID="txt_ReqName_AutoCompleteExtender" runat="server" CompletionInterval="50"
                                                            CompletionListHighlightedItemCssClass="HighlightRow" CompletionListItemCssClass="AutoSearchItem"
                                                            DelimiterCharacters="" Enabled="True" MinimumPrefixLength="1" ServiceMethod="GetRequester"
                                                            ServicePath="~/wsHelpDesk.asmx" TargetControlID="txt_ReqName">
                                                        </cc1:AutoCompleteExtender>
                                                        <asp:RequiredFieldValidator ID="rfv_ReqName" runat="server" ControlToValidate="txt_ReqName"
                                                            Display="Dynamic" ErrorMessage="(mandatory)"></asp:RequiredFieldValidator>
                                                        <asp:HiddenField ID="hdn_Code" runat="server" EnableViewState="False" />
                                                    </td>--%>
                                                 <%--   <td align="left">
                                                        Mobile:
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_Mobile" runat="server"></asp:TextBox>
                                                        <asp:CheckBox ID="chk_mobile" runat="server" />
                                                    </td>--%>
                                                </tr>
                                                <tr>
                                                    <td align="left">
                                                        &nbsp; Designation:
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_Desig" runat="server" Width="150px"></asp:TextBox>
                                                    </td>
                                                    <td align="left">
                                                        Phone:
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_Phone" runat="server"></asp:TextBox>
                                                        <asp:TextBox ID="txt_Extn" runat="server" Width="45px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left">
                                                        &nbsp; Department:
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_Dept" runat="server" Width="150px"></asp:TextBox>
                                                    </td>
                                                    <td align="left">
                                                        E-mail ID:
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_EmailId" runat="server" Width="174px"></asp:TextBox>
                                                        <asp:CheckBox ID="chk_email" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left">
                                                        &nbsp; System Details:
                                                    </td>
                                                    <td align="left">
                                                        <asp:DropDownList ID="ddl_SysDetails" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_SysDetails_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                        &nbsp;<asp:HyperLink ID="hlnk_view" runat="server" Font-Underline="true" ForeColor="Blue">ViewDetails</asp:HyperLink>
                                                    </td>
                                                    <td align="left">
                                                        System Location:
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txt_Location" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left">
                                                        &nbsp;
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_Msg1" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp;Template&nbsp;
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Template" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_Template_SelectedIndexChanged"
                                            Width="150px">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        Service Engineer:
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_SvcEngineer" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_SvcEngineer_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        &nbsp;
                                        <asp:Label ID="lbl_empcode" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp; Category: <span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Cat" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_Cat_SelectedIndexChanged"
                                            Width="150px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_Cat" runat="server" ControlToValidate="ddl_Cat"
                                            Display="Dynamic" ErrorMessage="(mandatory)" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="lbl_svcdept" runat="server"></asp:Label>
                                        &nbsp;&nbsp;
                                        <asp:Label ID="lbl_svcdesig" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp; Sub Category:
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_SubCat" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_SubCat_SelectedIndexChanged"
                                            Width="150px">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp; Item:
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_Item" runat="server" Width="150px">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        Ticket No:
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="lbl_TicketNo" runat="server" ForeColor="#006600" Text="New Request"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp; Subject: <span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left" colspan="3">
                                        <asp:TextBox ID="txt_Subject" runat="server" Width="600px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_Subject" runat="server" ControlToValidate="txt_Subject"
                                            Display="Dynamic" ErrorMessage="(mandatory)"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                        &nbsp; Description: <span style="color: #FF0000">*</span>
                                    </td>
                                    <td align="left" colspan="3">
                                        <asp:TextBox ID="txt_Desc" runat="server" Height="250px" SkinID="TxtEdit" TextMode="MultiLine"
                                            Width="600px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_Desc" runat="server" ControlToValidate="txt_Desc"
                                            Display="Dynamic" ErrorMessage="(mandatory)"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                        &nbsp; Attachments:
                                    </td>
                                    <td align="left" colspan="3" valign="top">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td align="left" valign="top">
                                                    <asp:FileUpload ID="fu_Attach" runat="server" Width="420px" />
                                                    <asp:LinkButton ID="lbtn_Attach" runat="server" CausesValidation="False" CssClass="lnkSubmit"
                                                        OnClick="lbtn_Attach_Click" Width="50px">Attach</asp:LinkButton>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="gv_Attach" runat="server" AutoGenerateColumns="False" OnRowCreated="gv_Attach_RowCreated"
                                                        OnRowDataBound="gv_Attach_RowDataBound" OnRowDeleting="gv_Attach_RowDeleting"
                                                        OnSelectedIndexChanged="gv_Attach_SelectedIndexChanged">
                                                        <Columns>
                                                            <asp:BoundField HeaderText="S. No">
                                                                <ItemStyle Width="50px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="AttachID" HeaderText="AttachID" />
                                                            <asp:BoundField DataField="AttachName" HeaderText="AttachName" />
                                                            <asp:BoundField DataField="FileName" HeaderText="File Name">
                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                <ItemStyle Width="200px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Size" HeaderText="Size">
                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                <ItemStyle Width="100px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Status" HeaderText="Status" />
                                                            <asp:CommandField DeleteImageUrl="~/images/imgdelete.jpg" ShowDeleteButton="True" />
                                                            <asp:ButtonField CommandName="Select" Text="Download" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                    </td>
                                    <td>
                                        <%--<div class="absolute">--%>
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
                                        <%--</div>--%>
                                        <%--<asp:Panel ID="pnlProgress" runat="server" style="background-color:#ffffff;display:none;width:400px">
            <div style="padding:8px">
                <table border="0" cellpadding="2" cellspacing="0" style="width:100%">
                    <tbody>
                        <tr>
                            <td style="width:50%"></td>
                            <td style="text-align:right">
                                <asp:Image ID="Image2" runat="server" ImageUrl="~/images/waiting.gif" />
                            </td>
                            <td style="text-align:left;white-space:nowrap">
                                <span style="font-size:larger">Loading, Please wait ...</span>
                            </td>
                            <td style="width:50%"></td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </asp:Panel>
        <cc1:ModalPopupExtender ID="mpeProgress" runat="server" TargetControlID="pnlProgress" PopupControlID="pnlProgress" BackgroundCssClass="modalBackground" DropShadow="true" />--%>
                                    </td>
                                    <td>
                                    </td>
                                    <td align="left">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                    </td>
                                    <td align="left" colspan="3">
                                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                    </td>
                                    <td align="left">
                                        <asp:LinkButton ID="lbtn_Submit" runat="server" CssClass="lnkSubmit" OnClick="lbtn_Submit_Click"
                                            Width="120px">Submit Request</asp:LinkButton>
                                    </td>
                                    <td align="left">
                                        <asp:LinkButton ID="lbtn_Cancel" runat="server" CausesValidation="False" CssClass="lnkSubmit"
                                            OnClick="lbtn_Cancel_Click" Width="80px">Cancel</asp:LinkButton>
                                    </td>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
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
                        </td>
                    </tr>
                </table>
            </div>
            <%--<div id="divImage" style="display:none"><asp:Image ID="img1" runat="server" ImageUrl="~/images/waiting.gif" /></div>--%>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="gv_Attach" />
            <%--<asp:PostBackTrigger ControlID="gv_Attach" />--%>
            <%--<asp:PostBackTrigger ControlID="lbnt_SendSMS" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>