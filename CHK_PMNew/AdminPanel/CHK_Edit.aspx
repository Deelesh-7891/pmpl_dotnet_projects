<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="CHK_Edit.aspx.cs" Inherits="AdminPanel_Product_Add" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" type="text/css" media="screen" href="../Newjs/combined-global-v2.css">
  
<%--    <script type="text/javascript" src="../Newjs/jquery-1.js"></script>
    <script type="text/javascript" src="../Newjs/bignumber.js"></script>
    <script type="text/javascript" src="../Newjs/tinymce-full-min.js"></script>
    <script type="text/javascript" src="../Newjs/jquery_004.js"></script>
    <script type="text/javascript" src="../Newjs/jquery.js"></script>
    <script type="text/javascript" src="../Newjs/combined-renegade.js"></script>
    <script type="text/javascript" src="../Newjs/date-format.js"></script>
    <script type="text/javascript" src="../Newjs/combined-vendito.js"></script>
    <script type="text/javascript" src="../Newjs/ui-base.js"></script>--%>
    <script type="text/javascript" src="../Newjs/combined-classic-vend.js"></script>


<%--    <script type="text/javascript">
        function myFunction() {
            src = document.getElementById('<%= txtMarkup.ClientID %>').value;
            dest = document.getElementById('<%= txtPrice.ClientID %>').value;
            '<%= txtPrice.ClientID %>'.value = src.value;
        }
    </script>--%>

    <style type="text/css">
        .vd-select1{
            margin:0;padding:6px 18px 6px 6px;
            width:300px;
            outline:0;
            border:1px solid #E5EAED;
            border-radius:3px;
            background-color:#FFF;
            box-shadow:none;
            color:#3A4953;
            word-break:normal;
            font-weight:400;
            font-size:15px;
            font-family:lato,"Helvetica Neue",Helvetica,Roboto,Arial,sans-serif;
            transition:all .2s;transition-property:border-color,box-shadow;
            -webkit-appearance:none;
            appearance:none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%--<asp:ScriptManager ID="scr" runat="server"></asp:ScriptManager>--%>
<div ng-app="classicVend" ng-controller="vvNavigationCtrl" class="landscape has-receipt-80  product-page--new ng-scope" id="products" 1="">
  <div class="vd-body">
    

    
    <div id="container" class="vd-main-content-container ">
        <div class="vd-main-content-inner-container">
            <div class="vd-main-content">
                <div class="cv-main-body cv-main-body--v2-min-width">
                    
<div class="cv-page-content">
	<div id="subheading">
			<h1>
				Edit Check List			</h1>
	</div>

	<div class="clearer"></div>
    <div style="text-align:right;"> 
        
        <asp:Button ID="btnupdate" runat="server" CssClass="vd-button vd-button--secondary" Text="Update" 
            onclick="btnupdate_Click" />
        <asp:Button ID="btnBack" runat="server" CssClass="vd-button vd-button--secondary" Text="Back to List" 
            onclick="btnBack_Click" />
     </div>

<div class="product-form ng-valid ng-scope ng-valid-required ng-valid-pattern ng-dirty ng-valid-parse ng-valid-valid-characters ng-valid-valid-min-value ng-valid-valid-max-value" ng-controller="newProductCtrl" name="productForm" ng-init="initProductForm('%7B%22defaultLoyaltyRatio%22%3A0%2C%22outlets%22%3A%5B%7B%22id%22%3A%2202dcd191-ae2b-11e7-f130-a51022250aad%22%2C%22retailer_id%22%3A%2202dcd191-ae2b-11e7-f130-a51022133f33%22%2C%22tax_id%22%3A%2202dcd191-ae2b-11e7-f130-a510221abf8d%22%2C%22name%22%3A%22Main+Outlet%22%2C%22time_zone%22%3A%22Asia%5C%2FCalcutta%22%2C%22contact_id%22%3A%2202dcd191-ae2b-11e7-f130-a51022252b7b%22%2C%22deleted_at%22%3Anull%2C%22created_at%22%3A%222017-09-29+12%3A17%3A16%22%2C%22updated_at%22%3A%222017-09-29+12%3A17%3A16%22%2C%22latitude%22%3Anull%2C%22longitude%22%3Anull%7D%5D%2C%22taxes%22%3A%5B%7B%22id%22%3A%2202dcd191-ae2b-11e7-f130-a510221abf8d%22%2C%22name%22%3A%22No+Tax%22%2C%22rate%22%3A0%2C%22default%22%3Atrue%2C%22active%22%3Atrue%2C%22rates%22%3A%5B%7B%22id%22%3A%22221b50ef-a510-11e7-9130-02dcd191ae2b%22%2C%22rate%22%3A0%2C%22name%22%3A%22No+Tax%22%7D%5D%7D%5D%2C%22useSkuSequence%22%3Atrue%2C%22skuSequence%22%3A%2210000%22%2C%22isTaxInclusive%22%3Afalse%2C%22loyaltyEnabled%22%3A0%2C%22variantOptions%22%3A%5B%7B%22id%22%3A%224a4b25f0-eb8c-11df-9f08-4040f540b50a%22%2C%22name%22%3A%22Colour%22%7D%2C%7B%22id%22%3A%224a4fcaba-eb8c-11df-9f08-4040f540b50a%22%2C%22name%22%3A%22Season%22%7D%2C%7B%22id%22%3A%226b8f11e2-5188-11e0-9d7a-4040f540b50a%22%2C%22name%22%3A%22Fabric%22%7D%2C%7B%22id%22%3A%229a924dd2-3b53-102e-b60f-4abbcbc88955%22%2C%22name%22%3A%22Title%22%7D%2C%7B%22id%22%3A%229a93727a-3b53-102e-b60f-4abbcbc88955%22%2C%22name%22%3A%22Size%22%7D%2C%7B%22id%22%3A%229a9858b2-3b53-102e-b60f-4abbcbc88955%22%2C%22name%22%3A%22Style%22%7D%2C%7B%22id%22%3A%229a997152-3b53-102e-b60f-4abbcbc88955%22%2C%22name%22%3A%22Material%22%7D%5D%2C%22isAdmin%22%3Atrue%7D')" ng-submit="saveProduct()" novalidate="">
    
    
    
    
    <!-- Details -->
    <asp:UpdatePanel ID="upd1" runat="server">
        <ContentTemplate>
    <div class="box box--cv light collapsible split size1of1">
		<div class="head box-gradient-4">
		    <a href="#" class="text"><h2 class="h4 strong sl-collapsible-header"></h2></a>
            <span>Check List Number : <asp:Label ID="lblChkListNo" runat="server"></asp:Label></span>
		</div>
		<div class="content line">
		    <div class="split-left size3of4 unit">
				<div class="subcontent padded-20">
				    <div class="remove-margin">
				        <div class="input-row line">
                        <table border="0" style="margin-top:20px;" width="100%">
                        
                          <tr>
                            <td width="25%">
                                Customer Name : *
                            </td>
                            <td align="left" width="75%">
                               <asp:TextBox ID="txtName" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                            </td>
                        </tr>
                             <tr style="height:10px;"><td></td><td></td></tr>

                        <tr>
                            <td width="25%">
                                Customer Id : *
                               
                            </td>
                            <td align="left" width="75%">
                                 <asp:TextBox ID="txtCustId" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               
                            </td>
                        </tr>
                             <tr style="height:10px;"><td></td><td></td></tr>

                             <tr>
                            <td width="25%">
                                Father Name : *
                               
                            </td>
                            <td align="left" width="75%">
                                 <asp:TextBox ID="txtFatherName" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               
                            </td>
                        </tr>
                             <tr style="height:10px;"><td></td><td></td></tr>

                             <tr>
                            <td width="25%">
                              Address : *
                               
                            </td>
                            <td align="left" width="75%">
                                 <asp:TextBox ID="txtAddress" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               
                            </td>
                        </tr>
                             <tr style="height:10px;"><td></td><td></td></tr>

                             <tr>
                            <td width="25%">
                                PAN No. : *
                               
                            </td>
                            <td align="left" width="75%">
                                 <asp:TextBox ID="txtPANNo" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               
                            </td>
                        </tr>
                             <tr style="height:10px;"><td></td><td></td></tr>

                           <tr>
                            <td width="25%">
                               Invoice No. : *
                               
                            </td>
                            <td align="left" width="75%">
                                
                                <asp:TextBox ID="txtInvNo" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                            </td>
                        </tr>
                             <tr style="height:10px;"><td></td><td></td></tr>

                        <tr>
                            <td width="25%">
                                Financer : *
                            </td>
                            <td align="left" width="75%">
                                <asp:DropDownList ID="DrpFinancer" runat="server" CssClass="vd-select1" Width="500px" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="DrpFinancer"
                                    ErrorMessage="Select Product Type" runat="server" InitialValue="Select Category" ValidationGroup="txt">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                             <tr style="height:10px;"><td></td><td></td></tr>

                           <tr>
                            <td width="25%">
                               Financer Branch : *
                               
                            </td>
                            <td align="left" width="75%">
                                
                                <asp:TextBox ID="txtFinBranch" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                            </td>
                        </tr>

                         <tr>
                            <td width="25%">
                                Loan Type : *
                            </td>
                            <td align="left" width="75%">
                                <asp:DropDownList ID="DrpLoanType" runat="server" CssClass="vd-select1" Width="300px" AutoPostBack="true">
                                </asp:DropDownList>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="DrpLoanType"
                                    ErrorMessage="Select Product Type" runat="server" InitialValue="Select Loan" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                         <tr>
                            <td width="25%">
                                DSE Name : *
                            </td>
                            <td align="left" width="75%">
                                <asp:DropDownList ID="DrpDSEName" runat="server" CssClass="vd-select1" Width="300px" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="DrpDSEName"
                                    ErrorMessage="Select Product Type" runat="server" InitialValue="Select Category" ValidationGroup="txt">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                           <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 TL NAme : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtTLName" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Ex-Showroom : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtEXShowroom" runat="server" BackColor="#ffff99" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                         <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                Corp-Code : *
                            </td>
                            <td align="left" width="75%">
                                <asp:TextBox ID="txtCorpCode" runat="server" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                          <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                Corp-Description : *
                            </td>
                            <td align="left" width="75%">
                                <asp:DropDownList ID="DrpCorpDes" runat="server" CssClass="vd-select1" Width="300px" AutoPostBack="true" OnSelectedIndexChanged="DrpCorpDes_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="DrpCorpDes"
                                    ErrorMessage="Select Category Name !" runat="server" InitialValue="Select Category" ValidationGroup="txt">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Corp-Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtCorpAmount" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtCorpAmount_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>

                        <tr>
                            <td width="25%">
                                 DO Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtDoAmount" runat="server" AutoPostBack="true" Text="0.00" CssClass="vd-select1" Width="300px" OnTextChanged="txtCorpAmount_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>

                        <tr>
                            <td width="25%">
                                 Consumer Offer : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtConsOffer" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtConsOffer_TextChanged"></asp:TextBox>
                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Exchange Offer : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtExchOffer" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtExchOffer_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Addnl Offer : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtAddnlOffer" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtAddnlOffer_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 MSSF Offer : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtMssfOffer" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtMssfOffer_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>


                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Cost of Vehicle : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtCostofVeh" runat="server" Enabled="false" BackColor="#ffff99" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                Inurance Type : *
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="DrpInsuType" runat="server" CssClass="vd-select1" Width="300px">
                                </asp:DropDownList>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ControlToValidate="DrpSubCategory"
                                    ErrorMessage="Select Sub Category Name !" runat="server" InitialValue="Select SubCategory" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Insu Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtInsuAmt" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtInsuAmt_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>


                        <tr style="height:10px;"><td></td><td></td></tr>

                           <tr>
                            <td width="25%">
                                 Acc. Insurance : *
                           </td>
                            <td align="left">
                                <asp:TextBox ID="txtAccInsu" runat="server" AutoPostBack="true" Text="0.00" CssClass="vd-select1" Width="300px" OnTextChanged="txtInsuAmt_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                EW_Type : *
                            </td>
                            <td align="left" width="75%">
                                <asp:DropDownList ID="DrpEWType" runat="server" CssClass="vd-select1" Width="300px" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ControlToValidate="DrpEWType"
                                    ErrorMessage="Select Category Name !" runat="server" InitialValue="Select Category" ValidationGroup="txt">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                          <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 EW Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtEWAmt" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtEWAmt_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>


                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                RTO_Type : *
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="DrpRTOType" runat="server" CssClass="vd-select1" Width="300px" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ControlToValidate="DrpRTOType"
                                    ErrorMessage="Select Sub Category Name !" runat="server" InitialValue="Select SubCategory" ValidationGroup="txt">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                          <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 RTO Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtRTO" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtRTO_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        
                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                MGA_Type : *
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="DrpMGAType" runat="server" CssClass="vd-select1" Width="300px" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ControlToValidate="DrpRTOType"
                                    ErrorMessage="Select Sub Category Name !" runat="server" InitialValue="Select SubCategory" ValidationGroup="txt">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 MGA Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtMGAAmt" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtMGAAmt_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                             <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Loyalty Card : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtAutoCard" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtAutoCard_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>

                          <tr>
                            <td width="25%">
                                 CCP charges: *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtMCDParkCharges" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtMCDParkCharges_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                            <tr style="height:10px;"><td></td><td></td></tr>

                                  <tr>
                            <td width="25%">
                                 HPN Charges: *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtHPNCharges" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtHPNCharges_TextChanged" ></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                             <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Fast Tag Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtFastTagAmt" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtFastTagAmt_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                              <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Mela Transit Chrg. : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtMCPCharges" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtMCPCharges_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                              <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 TCS Deduction : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtTCS" runat="server" AutoPostBack="true" CssClass="vd-select1" Width="300px" OnTextChanged="txtTCS_TextChanged"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                             <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 On Road Amount : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtOnRoadAmt" runat="server" Enabled="false" BackColor="#ffff99" CssClass="vd-select1" Width="300px"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr style="height:10px;"><td></td><td></td></tr>
                        <tr>
                            <td width="25%">
                                 Remarks : *
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="vd-select1" Width="500px"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtName"
                                    ErrorMessage="Product Name Name can not be Blank !" runat="server" ValidationGroup="txt">*</asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                    </table>
</div>
				    </div>
				   

		
				</div>
		    </div>
          
        </div>
    </div>

    <!-- Pricing -->
    
    <div class="box box--cv light collapsible size1of1">
		<div class="head box-gradient-4">
		    <a href="#" class="text"><h3 class="h4 strong sl-collapsible-header">Payment Details</h3></a>
		</div>
		<div class="content padded-20">
          <div style="background-color:#f6f6f6; padding:12px; min-height:100px;">

               <div class="input-row line">
<div class="unit"></div>
<div class="unit field">

</div>
</div>
              <div>
                <asp:TextBox ID="txtRctNo" runat="server" placeholder="Receipt No."></asp:TextBox>
                <asp:TextBox ID="txtRctDate" runat="server" placeholder="Receipt Date"></asp:TextBox>
                <asp:DropDownList ID="DrpPaymentMode" runat="server"></asp:DropDownList>
                  
                <asp:TextBox ID="txtRctAmount" runat="server" placeholder="Receipt Amount"></asp:TextBox>
                <asp:LinkButton ID="LinkButton2" runat="server" ValidationGroup="txt1" OnClick="LinkButton2_Click" >Add</asp:LinkButton>
                </div>

            <div class="error clear strong">
 <asp:GridView ID="Grd" runat="server" Width="99%" EmptyDataText="No Category Exists!"
                                    AutoGenerateColumns="False" AllowPaging="True" PageSize="10" CellPadding="4" GridLines="None" OnRowCommand="Grd_RowCommand" >
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                         <asp:TemplateField HeaderText="S.No.">
                                            <ItemTemplate>
                                                <asp:Label ID="SNo" runat="server" Text='<%# Container.DataItemIndex +1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ReceiptNo">
                                            <ItemTemplate>
                                                <asp:Label ID="ReceiptNo" runat="server" Text='<%#Eval("ReceiptNo") %>'></asp:Label>
                                                <asp:Label ID="PaymentId" runat="server" Text='<%#Eval("PaymentId") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ReceiptDate">
                                            <ItemTemplate>
                                                <asp:Label ID="ReceiptDate" runat="server" Text='<%#Eval("ReceiptDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PaymentMode">
                                            <ItemTemplate>
                                                <asp:Label ID="PaymentMode" runat="server" Text='<%#Eval("PaymentMode") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PaymentAmount">
                                            <ItemTemplate>
                                                <asp:Label ID="PaymentAmount" runat="server" Text='<%#Eval("PaymentAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    
                                   
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="De" OnClientClick="return confirm('Are you sure to want to delete this ?');"
                                        CommandArgument='<%#Eval("PaymentId") %>'><img src="../images/delete.gif" title="Delete ?" border="0" /></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="left" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                </asp:GridView>

</div>

         

</div>

<table id="tax-by-outlet-table" class="minimal-table table-fixed mbl" style="display:none;">
    <thead class="txtT">
        <tr><th width="180">Outlet</th>
        <th width="500">Sales tax</th>
        <th class="txtR" width="120">Tax amount</th>
        <th class="txtR" width="120">
            Retail price<br>
            <span class="help font-12 normal">Including tax</span>
        </th>
    </tr></thead>
    <tbody>
                    <tr>
                <td>
                                            <!-- Outlet name is the label -->
                        <label class="normal" for="vend_product_02dcd191-ae2b-11e7-f130-a51022250aad">Main Outlet</label>                                    </td>
                <td>
                                                                        <select data-outlet-default-tax-id="02dcd191-ae2b-11e7-f130-a510221abf8d" name="vend_product[02dcd191-ae2b-11e7-f130-a51022250aad]" class="js-row-tax-rate-select js-select-or-add-input" data-addition-route="/tax/new" data-addition-label="Add sales tax" data-addition-namespace="tax-rate" id="vend_product_02dcd191-ae2b-11e7-f130-a51022250aad">
<option value="Default tax" selected="selected">Default tax for this outlet</option>
<option value="-----------" disabled="true">-----------</option>
<option value="02dcd191-ae2b-11e7-f130-a510221abf8d">No Tax (0%)</option>
<option value="0" disabled="true">---------------------------</option>
<option value="add-new">+ Add sales tax</option>
</select>                                                <span class="help font-12 mls">Currently, No Tax (0%)</span>
                                    </td>
                <td><input readonly="readonly" class="input--readonly txtR js-row-tax-component" value="0.00" type="text"></td>
                <td><input readonly="readonly" class="input--readonly txtR strong js-row-final-price" value="0.00" type="text"></td>
            </tr>
            </tbody>
</table>

		</div>
    </div>
    

    </ContentTemplate>
    </asp:UpdatePanel>
	  <!-- Loyalty -->
    


        <input name="_csrf_token" value="fUC9Bol5X8ky03kNvguUf4nsrwmdrYGmRJxfSuDG2W8" type="hidden">

    <%--<div class="form-button-bar">
                <button class="btn btn--primary" type="submit">Add Product</button>
        <a href="#" class="btn">Cancel</a>
  	</div>--%>
    <!-- ngInclude: 'product/vv-legacy-spinner.html' --><div ng-include="'product/vv-legacy-spinner.html'" ng-show="submitting" class="ng-scope ng-hide"><div id="please-wait" class="loader-please-wait ng-scope">
   <%-- <div class="loader-content">
        <h2>Please wait...</h2>
        <p><img src="Productsadd%20_%20Vend_files/loader.gif"></p>
    </div>--%>
</div>
</div>
</div>

</div>

                </div>
            </div>
        </div>
    </div>


<%--<script type="text/javascript">
    // Unless already set, define debug verbosity as per environment settings
    window.verbose_debug = false || window.verbose_debug;

    $(function () {
        Renegade.util.locale.init('en-US');
        (function () {
            'use strict';

            // @todo would be good not to have to require php for setting this. Tis ok in the meantime...
            var provider = {
                name: "Nishiva",
                supportEmail: "support@nishiva.com",
                supportUrl: "#"
            };

            Vendito.config.provider = provider;
        } ());

        UI.bindSignin({
            // Position to right corner
            my: 'top right',
            at: 'bottom right',
            adjust: {
                // Hardcoded adjustments to counteract styles applied to new nav dropdowns
                x: -28,
                y: 2
            }
        });
        UI.bindOutletChange({
            // Position to right corner
            my: 'top right',
            at: 'bottom right',
            adjust: {
                // Hardcoded adjustments to counteract styles applied to new nav dropdowns
                x: -28,
                y: 2
            }
        });
        Renegade.behaviours.ui.bindPleaseWait();
        UI.bindAlerts();
        UI.bindAreYouSure();
        UI.overrideEnterToTabs();
        UI.clickToSelect();
        UI.messageHider();
        UI.datepicker.init();
        UI.bindTips();
        UI.bindTipsImmediate();


        Renegade.behaviours.ui.helpToggle();
        Renegade.behaviours.ui.accordion();
        Renegade.behaviours.ui.formatDatesForBrowser();

        var holder = $('#plan-error-message');
        holder.show();

        holder.find('.btn-cancel').on('click', function () {
            holder.hide();
            return false;
        });
        (function () {
            var args = {
                isNew: true,
                taxes: [{ "id": "02dcd191-ae2b-11e7-f130-a510221abf8d", "name": "No Tax", "rate": 0, "default": true, "active": true, "rates": [{ "id": "221b50ef-a510-11e7-9130-02dcd191ae2b", "rate": 0, "name": "No Tax"}]}]
            };

            Templates.product.formPricing(args);
        } ());

        (function () {
            var args = {
                canEnableComposite: true,
                hasVariants: false,
                disableComposite: false,
                newVariantSku: '',
                usesSkuSequence: true,
                isVariant: false,
                vendProductId: '',
                loyaltyEnabled: false,
                retailerTaxInclusive: false
            };

            Templates.product.form(args);
        } ());

        var tracking = Renegade.util.tracking,
        module = 'product',
        action = 'new';

        module = module.charAt(0).toUpperCase() + module.slice(1);
        action = action.charAt(0).toUpperCase() + action.slice(1);

        tracking.trackVendEvent('Layout V2', module + ': ' + action);

        Renegade.behaviours.ui.bindWait();
    });
</script>--%>
            
</div>


</div>




</asp:Content>

