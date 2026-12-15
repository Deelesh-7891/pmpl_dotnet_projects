<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Check_List_Add.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PREM MOTORS PVT. LTD. - Billing CheckList System</title>
    <link rel="shortcut icon" href="../images/dd_icon.png" />
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
    <link rel="stylesheet" href="css/ChkNew.css"/>
    <script type="text/javascript">
    function stopRKey(evt) {
        var evt = (evt) ? evt : ((event) ? event : null);
        var node = (evt.target) ? evt.target : ((evt.srcElement) ? evt.srcElement : null);
        if ((evt.keyCode == 13) && (node.type == "text")) {
            return false;
        }
    }
    document.onkeypress = stopRKey;
    </script>

    <script type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            // Added as ASPX uses SPAN for checkbox
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ?
        spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                //elm[i].click();

                if (elm[i].checked != xState)
                    elm[i].click();
               //elm[i].checked=xState;
            }
        }
    </script>

   

    <script src="http://code.jquery.com/jquery-1.8.3.js"></script>
    <script src="http://code.jquery.com/ui/1.9.2/jquery-ui.js"></script>
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.2/themes/base/jquery-ui.css" />



</head>

<body>
    <form id="form1" runat="server">
        <script type="text/javascript">
     $(function () {
         $("#<%=txtDMSInvDate.ClientID %>").datepicker();
     });
    </script>
      

        <asp:ScriptManager ID="scr" runat="server"></asp:ScriptManager>
          <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                <ProgressTemplate>
                <div class="modal">
                <div class="center" style="height:110px;width:150px;" >
                    Loading. Please wait.<br />
                    <img style="padding-left:30px;" src="../loader.gif" alt="" />
                </div>
                    </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

       <asp:UpdatePanel ID="upd1" runat="server">
           <ContentTemplate>

                 

    <div style="min-height:140px;">
    <div>
        <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
    </div>
	<div style="border-bottom:1px solid;height:78px;">
        <div style="float:left; width:500px;"><img src="images/ddmotorslogo.png" width="110px" /></div>
	    <div style="font-size:25px;"><u>BILLING-CHECKLIST</u></div>
	</div>
    <div style="float:left;">
            <table>
                <tr>
                    <td align="left" colspan="2"><span>ChkList No.</span>&nbsp;&nbsp;<asp:TextBox ID="txtChkListNo" runat="server" CssClass="textbox1"></asp:TextBox></td>
                    <td><span>ChekList Date</span>&nbsp;&nbsp;<asp:TextBox ID="txtChkDate" runat="server" Enabled="false" CssClass="textbox1"></asp:TextBox></td>
                    <td><span>File No.</span>&nbsp;&nbsp;<asp:TextBox ID="txtFileNo" runat="server" CssClass="textbox1" TabIndex="80"></asp:TextBox></td>
                    <td><span>Customer Id</span>&nbsp;&nbsp;<asp:TextBox ID="txtCustId" runat="server" AutoPostBack="true" CssClass="textbox1" OnTextChanged="txtCustId_TextChanged" TabIndex="3"></asp:TextBox></td>
                    <td><span>DMS Inv. No.</span>&nbsp;&nbsp;<asp:TextBox ID="txtDMSInvNo" runat="server" MaxLength="16" CssClass="textbox1" TabIndex="4"></asp:TextBox></td>
                    <td><span>DMS Inv. Date</span>&nbsp;&nbsp;<asp:TextBox ID="txtDMSInvDate" runat="server" MaxLength="10" CssClass="textbox1" TabIndex="5"></asp:TextBox>
                     <%-- <asp:RegularExpressionValidator runat="server" ForeColor = "Red" ControlToValidate="txtDMSInvDate"
            ValidationExpression="(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
            ErrorMessage="Invalid date format."/>--%>
                    </td>
                    <td><asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" TabIndex="101" OnClick="btnSave_Click"/></td>
                    <td><%--<asp:Button ID="btnCancel" runat="server" CssClass="button" CausesValidation="false" TabIndex="102" Text="Cancel"/>--%></td>
                    <td><asp:Button ID="btnReset" runat="server" CssClass="button" CausesValidation="false" TabIndex="103" Text="Reset" OnClick="btnReset_Click"/></td>
                    <td><asp:Button ID="btnSearch" runat="server" CssClass="button" CausesValidation="false" TabIndex="104" Text="Search" OnClick="btnSearch_Click"/></td>
                    <td><asp:Button ID="btnTransfer" runat="server" CssClass="button" CausesValidation="false" TabIndex="105" Text="Report" OnClick="btnTransfer_Click"/></td>
                    <td><asp:Button ID="btnGenGatePass" runat="server" CssClass="button" CausesValidation="false" TabIndex="105" Text="Gate Pass" OnClick="btnGenGatePass_Click"/></td>
                    <td><asp:Button ID="btnClose" runat="server" CssClass="button" CausesValidation="false" TabIndex="107" Text="Exit" OnClick="btnClose_Click"/></td>
                </tr>
            </table>
    </div>
    </div>
   
    <div style="min-height:1100px; width:100%;">
        <div style="width:78%; float:left;">
    <div style="width:99%;">
       <fieldset>  
            <legend style="font-family:Arial Black;color:navy;">Customer Details</legend>  
            <table align="left" cellpadding="4" cellspacing="4">  
                <tr>
                    <td align="left">
                        <asp:DropDownList ID="DrpTitle" runat="server" Width="50px" CssClass="vd-select1" TabIndex="6"></asp:DropDownList>
                        <asp:TextBox ID="txtname" Width="400px" BackColor="#ffff99" class="textbox" runat="server" placeholder="Customer Name" TabIndex="7"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate ="txtname" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td align="left">
                        <asp:DropDownList ID="DrpFTitle" runat="server" Width="55px" CssClass="vd-select1" TabIndex="8"></asp:DropDownList>
                        <asp:TextBox ID="txtFatherName" class="textbox" runat="server" Width="405px" BackColor="#ffff99" placeholder="Enter Name" TabIndex="9"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="req2" runat="server" ControlToValidate ="txtFatherName" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>  

                <tr>
                    <td align="left"> 
                        <asp:TextBox ID="txtAddress" Width="455px" class="textbox" runat="server" BackColor="#ffff99" placeholder="Address" TabIndex="10" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="req3" runat="server" ControlToValidate ="txtAddress" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        <asp:TextBox ID="txtCity" class="textbox" runat="server" Width="90px" BackColor="#ffff99" placeholder="City" TabIndex="11"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate ="txtCity" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtState" class="textbox" runat="server" Width="90px" BackColor="#ffff99" placeholder="State" TabIndex="12"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate ="txtState" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtPincode" class="textbox" runat="server" MaxLength="6" Width="80px" BackColor="#ffff99" placeholder="Pincode" TabIndex="13"></asp:TextBox>
                        <asp:DropDownList ID="DrpCustomerType" runat="server" Width="130px" CssClass="vd-select1" TabIndex="14"></asp:DropDownList>
                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator30" runat="server" ControlToValidate ="DrpCustomerType" InitialValue ="Individual" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>

                <tr>
                    <td align="left"> 
                        <asp:TextBox ID="txtEmail" class="textbox" runat="server" Width="298px" placeholder="Email" TabIndex="15" ></asp:TextBox>
                        <asp:TextBox ID="txtMobile" class="textbox" runat="server" MaxLength="20" Width="130px" BackColor="#ffff99" placeholder="Mobile No." TabIndex="16"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate ="txtMobile" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        
                   <%--     <asp:TextBox ID="txtDOB" class="textbox" runat="server" Enabled="false" MaxLength="10" Width="100px" TabIndex="17"></asp:TextBox>
                         <asp:RegularExpressionValidator runat="server" ForeColor = "Red" ControlToValidate="txtDOB"
            ValidationExpression="(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"
            ErrorMessage="Invalid date format."/>--%>
                   
                        <asp:TextBox ID="txtPANNo" class="textbox" runat="server" MaxLength="10" Width="215px" BackColor="#ffff99" placeholder="PAN No." TabIndex="18"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator31" runat="server" ControlToValidate ="txtPANNo" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtGSTIN" class="textbox" runat="server" MaxLength="15" Width="215px" placeholder="GSTIN No." TabIndex="19"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td align="left"> 
                        <asp:TextBox ID="txtNominee" class="textbox" runat="server" Width="128px" placeholder="Nominee Name" TabIndex="20" ></asp:TextBox>
                        <asp:DropDownList ID="DrpRelation" runat="server" Width="165px" CssClass="textbox" TabIndex="21"></asp:DropDownList>
                        <asp:TextBox ID="txtNomineeDOB" CssClass="textbox" runat="server" MaxLength="2" Width="100px" placeholder="Nominee Age" ValidationGroup="Group2" TabIndex="22"></asp:TextBox>&nbsp;Years
                        <%--<asp:CustomValidator runat="server" ClientValidationFunction="ValidateDate" ControlToValidate="txtNomineeDOB" ErrorMessage="Invalid Date." ValidationGroup="Group2" />--%>
                    </td>
                    <td>
                        <asp:TextBox ID="txtRemarks" class="textbox" runat="server" Width="465px" placeholder="Remarks" TabIndex="23"></asp:TextBox>
                    </td>
                </tr>
            </table>  
       </fieldset> 
    </div>

    <div style="width:99%;">
       <fieldset>  
            <legend style="font-family:Arial Black;color:navy;">Chasis Details</legend>  
            <table align="left" cellpadding="4" cellspacing="4">  
                <tr>
                    <td align="left">
                        <asp:DropDownList ID="DrpVehGroupCode" runat="server" AutoPostBack="true" Width="170px" CssClass="textbox" OnSelectedIndexChanged="DrpVehGroupCode_SelectedIndexChanged" TabIndex="24"></asp:DropDownList>
                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate ="DrpVehGroupCode" InitialValue="Select VehGroup Code" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                        <asp:DropDownList ID="DrpModel" runat="server" AutoPostBack="true" Width="280px" CssClass="textbox" TabIndex="25"></asp:DropDownList>
                        
                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate ="DrpModel" InitialValue="Select Model" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                    </td>
                    <td>
                        <%--<asp:DropDownList ID="DrpChasisNo" runat="server" AutoPostBack="true" Width="100px" CssClass="textbox"></asp:DropDownList>--%>
                        <asp:DropDownList ID="DrpColorType" runat="server" Width="80px" CssClass="textbox"></asp:DropDownList>
                        <asp:TextBox ID="txtChasisNo" class="textbox" runat="server" AutoPostBack="true" Width="90px" BackColor="#ffff99" placeholder="Chassis No." OnTextChanged="txtChasisNo_TextChanged" TabIndex="26" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate ="txtChasisNo" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtEngineNo" runat="server" Width="90px" CssClass="textbox" BackColor="#ffff99" placeholder="Engine No." ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate ="txtEngineNo" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtKeyNumber" runat="server" Width="90px" CssClass="textbox" BackColor="#ffff99" placeholder="Key No." ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate ="txtKeyNumber" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>  
                <tr>
                    <td align="left"> 
                        <asp:TextBox ID="txtColorDes" runat="server" Width="270px" CssClass="textbox" BackColor="#ffff99" placeholder="Color Description" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate ="txtColorDes" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtCorpScheme" runat="server" AutoPostBack="true" Width="120px" CssClass="textbox" BackColor="#ffff99" placeholder="Corp. Code" TabIndex="30" OnTextChanged="txtCorpScheme_TextChanged" ></asp:TextBox>
                        <%--<asp:DropDownList ID="DrpCorpScheme" runat="server" Width="160px" AutoPostBack="true" CssClass="textbox" OnSelectedIndexChanged="DrpCorpScheme_SelectedIndexChanged"></asp:DropDownList>--%>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpCorpName" runat="server" Width="450px" AutoPostBack="true" CssClass="textbox" OnSelectedIndexChanged="DrpCorpName_SelectedIndexChanged" TabIndex="31"></asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>
                        <span>Corp. Offer</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <span>Cons. Offer</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <span>Exch. Offer</span>
                    </td>
                    <td>
                        <span>MSSF Offer</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                        <span>Addnl. Discount</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <span>Total. Offer</span>
                    </td>
                </tr>

                <tr>
                    <td align="left">
                        <asp:TextBox ID="txtCorpOffer" runat="server" Width="115px" Enabled="false" CssClass="textbox" BackColor="#ffff99" Text="0.00" TabIndex="32" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate ="txtCorpOffer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtConsOffer" runat="server" Width="115px" Enabled="false" CssClass="textbox" BackColor="#ffff99" Text="0.00" TabIndex="33" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate ="txtConsOffer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtExchOffer" runat="server" Enabled="false" Width="115px" BackColor="#ffff99" CssClass="textbox" Text="0.00" TabIndex="34" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate ="txtExchOffer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        <asp:TextBox ID="txtMSSFOffer" runat="server" Width="120px" BackColor="#ffff99" AutoPostBack="true" CssClass="textbox" Text="0.00" TabIndex="35" OnTextChanged="txtMSSFOffer_TextChanged" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator30" runat="server" ControlToValidate ="txtMSSFOffer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtAddnlOffer" runat="server" Width="120px" BackColor="#ffff99" AutoPostBack="true" CssClass="textbox" Text="0.00" OnTextChanged="txtAddnlOffer_TextChanged" TabIndex="35" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate ="txtAddnlOffer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtTotOffer" runat="server" Enabled="false" Width="120px" BackColor="#ffff99" CssClass="textbox" Text="0.00" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ControlToValidate ="txtExchOffer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td align="left"> 
                        <asp:DropDownList ID="DrpDSE1" runat="server" Width="280px" AutoPostBack="true" CssClass="textbox" OnSelectedIndexChanged="DrpDSE1_SelectedIndexChanged" TabIndex="36"></asp:DropDownList>
                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" ControlToValidate ="DrpDSE1" InitialValue ="Select DSE Name" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                        <asp:TextBox ID="txtDSEMobileNo" runat="server" Width="140px" CssClass="textbox" placeholder="DSE/RM Mobile No." TabIndex="37" ></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="txtTL" runat="server" Width="205px" CssClass="textbox" placeholder="Team Leader/SRM" TabIndex="38" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator33" runat="server" ControlToValidate ="txtTL" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtDSE2" runat="server" Width="190px" CssClass="textbox" placeholder="DSE - 2" TabIndex="39" ></asp:TextBox>
                    </td>
                </tr>
            </table>  
       </fieldset> 
    </div>

    <div style="width:99%;">
       <fieldset>  
            <legend style="font-family:Arial Black;color:navy;">Financer Details</legend>  
            <table align="left" cellpadding="4" cellspacing="4">  
                <tr>
                    <td align="left">
                        <asp:DropDownList ID="DrpFinancerName" runat="server" Width="320px" AutoPostBack="true" CssClass="textbox" TabIndex="40" OnSelectedIndexChanged="DrpFinancerName_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator29" runat="server" ControlToValidate ="DrpFinancerName" InitialValue ="Select Financer" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="DrpBranch" class="textbox" runat="server" placeholder ="Branch Name" Width="100px" BackColor="#ffff99" TabIndex="41"></asp:TextBox>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpTypeOfLoan" runat="server" Width="130px" CssClass="textbox" TabIndex="42"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator34" runat="server" ControlToValidate ="DrpTypeOfLoan" InitialValue ="Loan Type" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtPayoutAmount" class="textbox" runat="server" Text="0.00" Width="80px" BackColor="#ffff99" placeholder="Payout Amt" TabIndex="43"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate ="txtPayoutAmount" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtDONumber" class="textbox" runat="server"  Width="70px" placeholder="DO No" TabIndex="44"></asp:TextBox>
                        <asp:TextBox ID="txtDoAmount" class="textbox" runat="server" Text="0.00" Width="70px" BackColor="#ffff99" placeholder="DO Amt" TabIndex="45"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" ControlToValidate ="txtDoAmount" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>  
            </table>  
       </fieldset> 
    </div>
               
        </div>
        <div style="width:22%; min-height:610px; margin-top:10px; float:left; background-color:rgba(0, 0, 0, 0.1);">
            <div style="padding:10px; text-align:center;">
                 <asp:TextBox ID="txtNetSellPrice" runat="server" Width="180px" placeholder =" Net Sell Price" CssClass="textbox"></asp:TextBox>
            </div>
            <div style="width:100%; overflow:auto;">
         <asp:GridView ID="Offerdetails" runat="server" AutoGenerateColumns="false" Font-Size="Small" Width="100%" GridLines="Both" CellSpacing="0" CellPadding="3">
                        <Columns>
                           <asp:TemplateField>
                                <HeaderTemplate>
                                    <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" type="checkbox" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" ToolTip="Select Which you want to" />
                                    <asp:Label ID="lblid" Visible="false" runat="server" Text='<%# Eval("C_OfferId") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20px" HorizontalAlign="Center" />
                           </asp:TemplateField>

                           <asp:TemplateField HeaderText="Total Offer">
                                <ItemTemplate>
                                   <asp:Label ID="lblitemtotal" runat="server" Text='<%#Eval("Total_Offer","{0:n}") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Offer Header">
                                <ItemTemplate>
                                   <asp:Label ID="lblOffer_Header" runat="server" Text='<%#Eval("Offer_Header") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Valid_From">
                                <ItemTemplate>
                                   <asp:Label ID="Valid_From" runat="server" Text='<%#Eval("Valid_From","{0:d}") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valid_UPTO">
                                <ItemTemplate>
                                   <asp:Label ID="Valid_UPTO" runat="server" Text='<%#Eval("Valid_UPTO","{0:d}") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Offer Description">
                                <ItemTemplate>
                                   <asp:Label ID="Offer_Des" runat="server" Text='<%#Eval("Offer_Description") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />    
                            </asp:TemplateField>
                        </Columns>
         </asp:GridView>
    </div>
            <div style="padding:10px; text-align:center;">
                 <asp:Button ID="btnSubmit" runat="server" CausesValidation="false" Width="250px" CssClass="button" Visible="false" Text="Submit" OnClick="btnSubmit_Click"/>
            </div>
    </div>

         <div style="width:99%;">
       <fieldset>  
            <legend style="font-family:Arial Black;color:navy;">Price Details</legend>  
            <table align="left" cellpadding="4" cellspacing="4">  
                <tr>
                    <td width="100px" align="left">
                        <span>Ex-Showroom:</span>
                    </td>
                    <td width="114px" align="left"><asp:TextBox ID="txtExShowroom" runat="server" Enabled="false" Width="105px" BackColor="#ffff99" Text="0.00" CssClass="textboxprice"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate ="txtExShowroom" ErrorMessage="*" ForeColor="red"></asp:RequiredFieldValidator>

                    </td>
                    <td width="120px" align="left"><span><asp:DropDownList ID="drpTcs" runat="server" AutoPostBack ="true" CssClass="vd-select2" OnSelectedIndexChanged="drpTcs_SelectedIndexChanged"></asp:DropDownList></span>

                    </td>
                    <td width="100px" align="left" style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtTDSDeduction" runat="server" Enabled="false" BackColor="#ffff99" Text="0.00" CssClass="textboxprice"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate ="txtTDSDeduction" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    <td rowspan="9" valign="top">
                        <table>
                            <tr>
                                <td style="border-bottom:1px solid #ccc;">
                                    <span style="color:blue;"><b><u>Payment Details</u></b></span><br />
                                    <asp:TextBox ID="txtRecNo" runat="server" Width="120px" CssClass="textboxprice" placeholder="Receipt No" TabIndex="62" ></asp:TextBox>
                                    <asp:TextBox ID="txtRecDate" runat="server" Width="120px" MaxLength="10" CssClass="textboxprice" placeholder="DD/MM/YYYY" TabIndex="63" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate ="txtRecDate" ValidationGroup="val1" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="DrpPaymentMode" runat="server" Width="150px" CssClass="textboxprice" TabIndex="64"></asp:DropDownList>
                                    <%--<asp:DropDownList ID="DropDownList1" runat="server" Width="150px" CssClass="textboxprice" AutoPostBack="true" OnSelectedIndexChanged="DrpPaymentMode_SelectedIndexChanged" TabIndex="59"></asp:DropDownList>--%>
                                    <asp:TextBox ID="txtRecAmt" runat="server" Width="120px" CssClass="textboxprice" Text="0.00" TabIndex="65" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate ="txtRecAmt" ValidationGroup="val1" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    <asp:LinkButton ID="LinkButton1" runat="server" TabIndex="66" ValidationGroup="val1" CssClass="js-select-or-add-button mls" onclick="LinkButton1_Click">Add</asp:LinkButton>
                                </td>
                            </tr>
                             <tr>
                                <td><div style=";overflow:auto;">
                             <asp:GridView ID="Grd" runat="server" Width="100%" EmptyDataText="No Receipts Exists!"
                                    AutoGenerateColumns="False" AllowPaging="True" PageSize="10" onrowcommand="Grd_RowCommand" onpageindexchanging="Grd_PageIndexChanging" CellPadding="4" ForeColor="#333333" GridLines="None">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                          <asp:TemplateField HeaderText="SNO">
                                            <ItemTemplate>
                                                <asp:Label ID="SNO" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RECEIPT_NO">
                                            <ItemTemplate>
                                                <asp:Label ID="RecNo" runat="server" Text='<%#Eval("RECEIPT_NO") %>'></asp:Label>
                                                <%--<asp:Label ID="lblRecId" runat="server" Text='<%#Eval("PaymentId") %>' Visible="false"></asp:Label>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RECEIPT_DATE">
                                            <ItemTemplate>
                                                <asp:Label ID="RecDate" runat="server" Text='<%#Eval("RECEIPT_DATE", "{0:d}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PAYMENT_MODE">
                                            <ItemTemplate>
                                                <asp:Label ID="PaymentMode" runat="server" Text='<%#Eval("PAYMENT_MODE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RECEIPT_AMOUNT">
                                            <ItemTemplate>
                                                <asp:Label ID="RecAmt" runat="server" Text='<%#Eval("RECEIPT_AMOUNT") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LnkEdit" runat="server" CausesValidation="false" CssClass="grdedit" CommandName="De" CommandArgument='<%# Container.DataItemIndex %>'
                                                    Text="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                </asp:GridView>
                        </div></td>
                            </tr>
                            <tr>
                                <td></td>
                            </tr>
                        </table>
                        <div style="padding-top:20px;">
                                <span style="font-size:20px; padding-top:20px;">Rs.</span>&nbsp;&nbsp;<asp:TextBox ID="txtBalAmt" runat="server" Enabled="false" BackColor="#ff5050" ForeColor="White" Font-Size="20px" Width="120px" Text="0.00" CssClass="textboxprice" ></asp:TextBox>
                                <asp:Label ID="lblmsg" runat="server" Font-Size="20px"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <span style="font-size:20px; padding-top:20px;">Total Rct. Amt.</span>
                                <asp:TextBox ID="txtTotRecAmt" runat="server" Enabled="false" BackColor="#ffff99" Font-Size="20px" Width="120px"  Text="0.00" CssClass="textboxprice" ></asp:TextBox>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td width="100px" align="left"> 
                        <span>Insu. Type:&nbsp;</span>
                    </td>
                    <td width="114px" align="left"><asp:DropDownList ID="DrpInsType" runat="server" AutoPostBack ="true" CssClass="vd-select2" OnSelectedIndexChanged="DrpInsType_SelectedIndexChanged" TabIndex="45"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator35" runat="server" ControlToValidate ="DrpInsType" InitialValue ="Select" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td width="120px" align="left"><span>Insu. Amount:&nbsp;</span></td>
                    <td width="100px" align="left" style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtInsAmount" runat="server" AutoPostBack="true"  BackColor="#ffff99" CssClass="textboxprice" Text="0.00" TabIndex="46" OnTextChanged="txtInsAmount_TextChanged"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate ="txtInsAmount" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                   
                <tr>
                    <td width="100px" align="left">
                        <span>EW Type:&nbsp;</span>
                    </td>
                    <td><asp:DropDownList ID="DrpEWType" runat="server" CssClass="vd-select2" AutoPostBack="true" OnSelectedIndexChanged="DrpEWType_SelectedIndexChanged" TabIndex="47"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator36" runat="server" ControlToValidate ="DrpEWType" InitialValue ="Select" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                    <td><span>EW Amount:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtEWAmount" runat="server" AutoPostBack="true" BackColor="#ffff99" CssClass="textboxprice" Text="0.00" TabIndex="48" OnTextChanged="txtEWAmount_TextChanged"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate ="txtEWAmount" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>   
                </tr>

               <tr>
                    <td width="100px" align="left">
                        <span>CCP Type:&nbsp;</span>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpCCPtype" runat="server" CssClass="vd-select2" AutoPostBack="true" TabIndex="49" OnSelectedIndexChanged="DrpCCPtype_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator24" runat="server" ControlToValidate ="DrpCCPtype" InitialValue ="Select" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        
                    </td>
                    <td> <span>CCP Charges:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;">
                       <asp:TextBox ID="txtAntiTheft" runat="server" AutoPostBack="true" Text="0.00" BackColor="#ffff99" CssClass="textboxprice" TabIndex="50" OnTextChanged="txtAntiTheft_TextChanged"></asp:TextBox>
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator23" runat="server" ControlToValidate ="txtAntiTheft" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td width="100px" align="left">
                        <span>RTO Type:&nbsp;</span>
                    </td>
                    <td><asp:DropDownList ID="DrpRTOType" runat="server" CssClass="vd-select2" AutoPostBack="true" OnSelectedIndexChanged="DrpRTOType_SelectedIndexChanged" TabIndex="51"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator37" runat="server" ControlToValidate ="DrpRTOType" InitialValue ="Select" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

                    </td>
                    <td><span>RTO Amount:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtRTOAmount" runat="server" AutoPostBack="true" BackColor="#ffff99" CssClass="textboxprice" Text="0.00" TabIndex="52" OnTextChanged="txtRTOAmount_TextChanged" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ControlToValidate ="txtRTOAmount" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td width="120px" align="left">
                        <span>MSGA/GNA:&nbsp;</span>
                    </td>
                    <td width="114px" align="left"><asp:DropDownList ID="DrpMGAScheme" runat="server" CssClass="vd-select2" AutoPostBack="true" OnSelectedIndexChanged="DrpMGAScheme_SelectedIndexChanged" TabIndex="53"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator38" runat="server" ControlToValidate ="DrpMGAScheme" InitialValue ="Select" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td width="120px" align="left"><span>MGA Amount:&nbsp;</span></td>
                    <td width="100px" align="left" style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtMGAAmt" runat="server" AutoPostBack="true" BackColor="#ffff99" CssClass="textboxprice" Text="0.00" TabIndex="54" OnTextChanged="txtMGAAmt_TextChanged" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator20" runat="server" ControlToValidate ="txtMGAAmt" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td width="100px" align="left">
                        <span>Loyalty Card:&nbsp;</span>
                    </td>
                    <td>
                        <asp:CheckBox ID="CHKAutoCard" runat="server" AutoPostBack="true" TabIndex="55" OnCheckedChanged="CHKAutoCard_CheckedChanged1" />
                        <asp:TextBox ID="txtAutoCard" runat="server" Enabled="false" CssClass="textboxprice" BackColor="#ffff99" Text="0" TabIndex="56" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator21" runat="server" ControlToValidate ="txtAutoCard" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    <td><span>Mela Transit Chrg.:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;">
                        <asp:TextBox ID="txtMCPCharges" runat="server" AutoPostBack="true" CssClass="textboxprice" BackColor="#ffff99" Text="0" TabIndex="57" OnTextChanged="txtMCPCharges_TextChanged" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator22" runat="server" ControlToValidate ="txtMCPCharges" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>

         

                <tr>
                    <td width="100px" align="left">
                        <span>Fast Tag:&nbsp;</span>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkFastTag" runat="server" TabIndex="58" AutoPostBack="true" OnCheckedChanged="chkFastTag_CheckedChanged"/>
                        <asp:TextBox ID="txtTAGAmount" runat="server" CssClass="textboxprice"  Enabled="false" BackColor="#ffff99" Text="0.00" OnTextChanged="txtTAGAmount_TextChanged"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator25" runat="server" ControlToValidate ="txtTAGAmount" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    <%--<td><span>TAG Number:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtFastTag" runat="server" TabIndex="60" CssClass="textboxprice"></asp:TextBox></td>--%>
                      <td> <span>HPN Charges:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtHPNCharges" AutoPostBack="true" runat="server" TabIndex="59" BackColor="#ffff99" Text="0.00" CssClass="textboxprice" OnTextChanged="txtHPNCharges_TextChanged"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator40" runat="server" ControlToValidate ="txtHPNCharges" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                 <tr>
                    <td width="100px" align="left">
                        <span>Acc. Insurance:&nbsp;</span>
                    </td>
                    <td>
                       <asp:DropDownList ID="DrpAccInsu" runat="server" Width="130px" AutoPostBack="true" CssClass="vd-select2" TabIndex="60" OnSelectedIndexChanged="DrpAccInsu_SelectedIndexChanged"></asp:DropDownList>
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator39" runat="server" ControlToValidate ="DrpAccInsu" InitialValue ="Select" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        
                    </td>
                    <td><span>Amount:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtAccInsu" runat="server" Text="0.00" BackColor="#ffff99" TabIndex="61" CssClass="textboxprice"></asp:TextBox></td>
                </tr>

                <tr>
                    <td width="100px">
                        <span>Cost of Vehicle:&nbsp;</span>
                    </td>
                    <td><asp:TextBox ID="txtCostofVech" runat="server" Enabled="false" Width="114px" BackColor="#ffff99" CssClass="textboxprice" Text="0.00" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator26" runat="server" ControlToValidate ="txtCostofVech" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    <td> <span>On Road Price:&nbsp;</span></td>
                    <td style="border-right: 1px solid #ccc;"><asp:TextBox ID="txtOnRoadPrice" runat="server" Enabled="false" BackColor="#ffff99" CssClass="textboxprice" Text="0.00" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator27" runat="server" ControlToValidate ="txtOnRoadPrice" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table> 
       </fieldset> 
    </div>
    </div>
   </ContentTemplate>
    
   <Triggers>
           <asp:AsyncPostBackTrigger ControlID="LinkButton1" EventName="Click" />
           <asp:PostBackTrigger ControlID="btnSave" />
           <asp:PostBackTrigger ControlID="btnReset" />
           <asp:PostBackTrigger ControlID="btnClose" />
           <asp:PostBackTrigger ControlID="btnTransfer" />
    </Triggers>      
                    
   </asp:UpdatePanel>
       
   <div style="width:100%; background-color:gray; height:50px; margin-top:10px; text-align:right; color:white;">
        <%--<span>Developed & Designed By: IT Department Prem Motors Pvt. Ltd.</span>--%>
   </div>
        <asp:Literal runat="server" ID="Literal1" />
   </form>
</body>
</html>
