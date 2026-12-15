<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="SwDetails.aspx.cs" Inherits="Admin_SwDetails" Title="Software Details" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script src="../js/jquery.datepick.js" type="text/javascript"></script>
    <link href="../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../styles/style.css" rel="stylesheet" type="text/css" />


    <link media="screen" href="../Css/dhtmlcalendar.css" rel="stylesheet" />  
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src="../js/calendar.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        function hello() {
            alert("hello");
        }
        function noofInstall_Changes() {
//            var installlic = parseInt($get("<%= txt_NoOfInstall.ClientID %>").value);
//            if (isNaN(installlic)) installlic = 0;

            var totallic = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            if (isNaN(totallic)) totallic = 0;

            var installlic = parseInt($get("<%= txt_NoOfInstall.ClientID %>").value);
            if (isNaN(installlic)) installlic = 0;

            //$get('<%= txt_TotalLicense.ClientID %>').value = totallic - installlic + '';
            $get("<%= txt_RemLicense.ClientID %>").value = totallic - installlic + '';
        }
        function computeNo_License(v)
        {
            if (v == 'n') {
                var noofLicense = parseInt($get("<%= txt_NoOfLicense.ClientID %>").value);
                if (isNaN(noofLicense)) noofLicense = 0;
                $get("<%= txt_TotalLicense.ClientID %>").value = noofLicense + '';
                $get("<%= txt_RemLicense.ClientID %>").value = noofLicense + '';
                computeRemainLic();
            }
            else if (v == 'rn') {
            var totalCurrLic = parseInt($get('<%= hdnTotalCurrLic.ClientID %>').value);
                if (isNaN(totalCurrLic)) totalCurrLic = 0;
                var currLic = parseInt($get('<%= hdnCurrLic.ClientID %>').value);
                if (isNaN(currLic)) currLic = 0;
                var noLicense = parseInt($get('<%= txt_NoOfLicense.ClientID %>').value);
                if (isNaN(noLicense)) noLicense = 0;
                $get('<%= txt_TotalLicense.ClientID %>').value = (totalCurrLic + noLicense - currLic) + '';
            }
        }
        function computeRemainLic()
        {
//            var totalLic = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
//            if (isNaN(totalLic)) totalLic = 0;
//            var totalInstall = parseInt($get("<%= txt_NoOfInstall.ClientID %>").value);
//            if (isNaN(totalInstall)) totalInstall = 0;
//            $get("<%= txt_RemLicense.ClientID %>").value  =(totalLic - totalInstall) + '';
            //            var xlic= (totalLic - totalInstall)
            var purcharlic = parseInt($get("<%= txt_NoOfLicense.ClientID %>").value);
            if (isNaN(purcharlic)) purcharlic = 0;
            //alert(purcharlic);

            var installlic = parseInt($get("<%= txt_NoOfInstall.ClientID %>").value);
            if (isNaN(installlic)) installlic = 0;
            //alert(installlic);

            var remaininglic = parseInt($get("<%= txt_RemLicense.ClientID %>").value);
            if (isNaN(remaininglic)) remaininglic = 0;
            //alert(remaininglic);

            var totallic = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            if (isNaN(totallic)) totallic = 0;
            //alert(totallic);

            $get("<%= txt_TotalLicense.ClientID %>").value = totallic + (purcharlic - (installlic + remaininglic)) + '';
            noofInstall_Changes();
        }
        function TotalLic_Change() {
            var totallic = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            if (isNaN(totallic)) totallic = 0;

            $get("<%= txt_TotalLicense.ClientID %>").value = (totallic - 1)  + '';
        }
        function noOfPurchase_Changes() {
            var purcharlic = parseInt($get("<%= txt_NoOfLicense.ClientID %>").value);
            if (isNaN(purcharlic)) purcharlic = 0;

            var installlic = parseInt($get("<%= txt_NoOfInstall.ClientID %>").value);
            if (isNaN(installlic)) installlic = 0;

            var remaininglic = parseInt($get("<%= txt_RemLicense.ClientID %>").value);
            if (isNaN(remaininglic)) remaininglic = 0;

            var totallic = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            if (isNaN(totallic)) totallic = 0;


            $get("<%= txt_TotalLicense.ClientID %>").value = totallic + (purcharlic - (installlic + remaininglic)) + '';
            $get("<%= txt_NoOfInstall.ClientID %>").value = installlic + '';
            var calc = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            $get("<%= txt_RemLicense.ClientID %>").value = (calc - installlic) + '';

            //$get("<%= txt_RemLicense.ClientID %>").value = totallic + (purcharlic - (installlic + remaininglic)) - installlic + '';
        }
        function noOfPurchase_Changes_temp() {
            var purcharlic = parseInt($get("<%= txt_NoOfLicense_temp.ClientID %>").value);
            if (isNaN(purcharlic)) purcharlic = 0;

            var installlic = parseInt($get("<%= txt_NoOfInstall.ClientID %>").value);
            if (isNaN(installlic)) installlic = 0;

            var remaininglic = parseInt($get("<%= txt_RemLicense.ClientID %>").value);
            if (isNaN(remaininglic)) remaininglic = 0;

            var totallic = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            if (isNaN(totallic)) totallic = 0;


            $get("<%= txt_TotalLicense.ClientID %>").value = totallic + (purcharlic - (installlic + remaininglic)) + '';
            $get("<%= txt_NoOfInstall.ClientID %>").value = installlic + '';
            var calc = parseInt($get("<%= txt_TotalLicense.ClientID %>").value);
            $get("<%= txt_RemLicense.ClientID %>").value = (calc - installlic) + '';

            //$get("<%= txt_RemLicense.ClientID %>").value = totallic + (purcharlic - (installlic + remaininglic)) - installlic + '';
        }
        
    </script>   
    
    
    <script type="text/javascript">

        $(function() {
        $('#<%= txt_PurchDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_RenewDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_ExpDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        });


        function load() {

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);

        }

        function EndRequest() {

            $(function() {

            $('#<%= txt_PurchDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
            $('#<%= txt_RenewDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
            $('#<%= txt_ExpDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });

            });

        }

        
        
    </script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
     <script type="text/javascript" language="javascript">
         Sys.Application.add_load(load);

            </script>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
               <legend class="Literal-text">
                   <asp:Literal ID="ltl_Head" Text="Add Software" runat="server"/></legend>
            <div id="divSw" runat="server">
                <table class="text-font" bgcolor="#E8E8E8" width="100%">
                    <tr>
                        <td align="left" width="25%">
                            Software Name:</td>
                        <td align="left" width="30%">
                                                    <asp:TextBox ID="txt_SwName" runat="server" 
                                MaxLength="50"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_SwName" runat="server" 
                                                        ControlToValidate="txt_SwName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                </td>
                        <td align="left" width="22%">
                            Total No Of Licenses:</td>
                        <td align="left">
                                                    <asp:TextBox ID="txt_TotalLicense" runat="server" MaxLength="5" 
                                                        style="width:50px"></asp:TextBox>
                                                </td>
                    </tr>
                    <tr>
                        <td align="left">
                            Software Description:</td>
                        <td align="left">
                                                    <asp:TextBox ID="txt_SwDesc" runat="server" 
                                MaxLength="100" Width="200px"></asp:TextBox>
                                                </td>
                        <td align="left">
                            No Of Installations:</td>
                        <td align="left">
                                                    <asp:TextBox ID="txt_NoOfInstall" runat="server" MaxLength="5" 
                                                        style="width:50px"></asp:TextBox>
                                                </td>
                    </tr>
                    <tr>
                        <td align="left">
                            Version:</td>
                        <td align="left">
                                                    <asp:TextBox ID="txt_Version" runat="server" MaxLength="10" style="width:90px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_SwVersion" runat="server" 
                                                        ControlToValidate="txt_Version" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                </td>
                        <td align="left">
                                                    Remaining No of License:</td>
                        <td align="left">
                                                    <asp:TextBox ID="txt_RemLicense" runat="server" MaxLength="5" 
                                                        style="width:50px"></asp:TextBox>
                                                    &nbsp;<asp:TextBox ID="txt_NoOfLicense_temp" runat="server" MaxLength="5" 
                                                        style="width:50px"></asp:TextBox>
                                                </td>
                    </tr>
                    <tr>
                        <td align="left">
                            Software Type:</td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_SwType" runat="server" style="width:90px" 
                                AutoPostBack="True" onselectedindexchanged="ddl_SwType_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="0">---- Select ----</asp:ListItem>
                                <asp:ListItem>Freeware</asp:ListItem>
                                <asp:ListItem>Licensed</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_SwType" runat="server" 
                                ControlToValidate="ddl_SwType" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    </table>

            </div>

            <div id="divSwL" runat="server">
              <table class="text-font" bgcolor="#E8E8E8" width="100%">
                <tr>
                    <td align="left" width="25%">
                        Vendor:</td>
                    <td align="left" width="30%">
                                                <asp:DropDownList ID="ddl_Vendor" runat="server">
                                                </asp:DropDownList>
                                            </td>
                    <td align="left" width="22%">
                        No Of License Purchased:</td>
                    <td align="left">
                                                <asp:TextBox ID="txt_NoOfLicense" runat="server" MaxLength="5" 
                                                    style="width:50px"></asp:TextBox>
                                                &nbsp;</td>
                </tr>
                <tr>
                    <td align="left">
                                                Purchase Date:</td>
                    <td align="left">
                                                <asp:TextBox ID="txt_PurchDate" runat="server" MaxLength="15" 
                                                    style="width:90px"></asp:TextBox>
                                                <img ID="img_PurchDate" runat="server" alt="" src="~/images/Calendar1.jpg" 
                                                    visible="False" /></td>
                    <td align="left">
                        Expiry Date:</td>
                    <td align="left">
                                                <asp:TextBox ID="txt_ExpDate" runat="server" MaxLength="15" style="width:90px"></asp:TextBox>
                                                <img ID="img_ExpDate" runat="server" alt="" src="~/images/Calendar1.jpg" 
                                                    visible="False" /></td>
                </tr>
                <tr>
                    <td align="left">
                        Renew Date:</td>
                    <td align="left">
                                                <asp:TextBox ID="txt_RenewDate" runat="server" MaxLength="15" 
                                                    style="width:90px"></asp:TextBox>
                                                <img ID="img_RenewDate" runat="server" alt="" src="~/images/Calendar1.jpg" 
                                                    visible="False" /></td>
                    <td align="left">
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
                    <td>
                        &nbsp;</td>
                </tr>
                </table>
            </div>
            </fieldset>
            <table class="text-font" bgcolor="#E8E8E8" width="100%">
                <tr>
                    <td align="center">
                        <asp:LinkButton ID="lbtn_Add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Add_Click">Add</asp:LinkButton>
                        <asp:LinkButton ID="lbtn_Renew" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Renew_Click">Renew</asp:LinkButton>
                        <asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>
                        <asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:HiddenField ID="hdnTotalCurrLic" runat="server" />
                        <asp:HiddenField ID="hdnCurrLic" runat="server" />
                    </td>
                </tr>
                <tr>
                     <td align="left">
                        <asp:LinkButton ID="lbtn_NewSw" runat="server" CausesValidation="False" 
                            CssClass="lnkSubmit" Height="20px" onclick="lbtn_NewSw_Click" 
                            Width="110px">New Software</asp:LinkButton></td>
                </tr>
            </table>

            <div id="divGV" runat="server">
            <table align="left"  class="text-font" bgcolor="#E8E8E8" width="100%">
                <tr>
                    <td class="td-header">
                        &nbsp;Vendor wise Software License Details</td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="gv_SwDetails" runat="server" AllowSorting="True" 
                            AutoGenerateColumns="False" CellPadding="0" DataKeyNames="ProdID" 
                            onrowcreated="gv_SwDetails_RowCreated" 
                            onrowdatabound="gv_SwDetails_RowDataBound" 
                            onrowdeleting="gv_SwDetails_RowDeleting" 
                            onselectedindexchanged="gv_SwDetails_SelectedIndexChanged" PageSize="25" 
                            Width="100%">
                            <Columns>
                                <asp:BoundField HeaderText="S. No" />
                                <asp:BoundField DataField="SwLicID" HeaderText="SwLicID" />
                                <asp:BoundField DataField="VendID" HeaderText="VendID" />
                                <asp:BoundField DataField="VendName" HeaderText="VendName"
                                    SortExpression="V.VendName" />
                                <asp:BoundField DataField="No_License" HeaderText="No of License" />
                                <asp:BoundField DataField="PurchDate" HeaderText="Purchase Date" 
                                    SortExpression="S.PurchDate" />
                                <asp:BoundField DataField="RenewDate" HeaderText="Renew Date" 
                                    SortExpression="S.RenewDate" />
                                <asp:BoundField DataField="ExpDate" HeaderText="Expiry Date" 
                                    SortExpression="S.ExpDate" />
                                <asp:BoundField DataField="IsExpired" HeaderText="IsExpired" />
                                <asp:ButtonField Text="Renew" CommandName="Select">
                                    <ControlStyle Font-Underline="True" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>        
        </div>
    </div>
    </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>