<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Import_Product.aspx.cs" Inherits="AdminPanel_Import_Product" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="cv-main-body cv-main-body--v2">
        <section class="vd-section vd-section--level-2">
  <div class="vd-section-wrap">
    <h1 class="vd-header vd-header--page">
        <a class="vd-section-back" href="#">
        </a>        Import Data            </h1>
  </div>
</section>
    
<section class="vd-section vd-section--secondary cv-action-bar">
    <div class="vd-section-wrap">
        <div class="vd-flex vd-flex--forced-row vd-flex--row vd-flex--justify-between vd-flex--align-center ">
            <span></span>
            <div class="vd-button-group">
            <a class="vd-button vd-button--secondary" href="Default.aspx">Back</a>                            
            <asp:Button ID="btnRemoveDup" runat="server" Width="150px" CssClass="vd-button vd-button--primary cv-wait" Text="Remove Duplicate" OnClick="btnRemoveDup_Click"/>
                <%--<asp:Button ID="btnIRNImport" runat="server" Width="140px" CssClass="vd-button vd-button--primary cv-wait" Text="Import IRN" OnClick="btnIRNImport_Click" />
                <asp:Button ID="btnAutoDebit" runat="server" Width="140px" CssClass="vd-button vd-button--primary cv-wait" Text="Import Auto Debit" OnClick="btnAutoDebit_Click" />
                <asp:Button ID="btnLLPImport" runat="server" Width="40px" CssClass="vd-button vd-button--primary cv-wait" Text="Import Siebel" OnClick="btnLLPImport_Click" />--%>
                <asp:Button ID="btnEwayBill" runat="server" Width="70px" CssClass="vd-button vd-button--primary cv-wait" Text="Import EwayBill" OnClick="btnEwayBill_Click" />
<%--                <asp:Button ID="btnBSClaim_Dtl" runat="server" Width="40px" CssClass="vd-button vd-button--primary cv-wait" Text="Job Card Dtl" OnClick="btnBSClaim_Dtl_Click"/>
                <asp:Button ID="btnPSFData" runat="server" Width="40px" CssClass="vd-button vd-button--primary cv-wait" Text="Import PSF" OnClick="btnPSFData_Click"/>--%>
            </div>
        </div>
    </div>
</section>

<vd-section class="vd-section" role="region"><div class="vd-section-wrap" ng-transclude="">
  <vd-csv-product-upload class="ng-scope ng-isolate-scope" url="/product/import" input-name="product_import[product_file]" csrf-name="product_import[_csrf_token]" csrf-token="Y45qtlPuIC0fe7GtCOwAUYAlk5ZObZqh94ejD_pQ1QM" retailer-domain-prefix="indianastore" retailer-id="02d59481-b67d-11e5-f667-d2430ee360d7" user-id="02d59481-b67d-11e5-f667-d2430efdc76f" system-version="2" system-name="vend/vend JS" environment="prod"><!-- ngInclude: PRODUCT_UPLOAD_TEMPLATES.ready -->


<div class="ng-scope ng-hide" ng-show="state === STATES.error || (state === STATES.warning &amp;&amp; showIssues)" ng-include="PRODUCT_UPLOAD_TEMPLATES.issues"><div role="region" class="vd-mtxl vd-mbxl vd-flex ng-scope" vd-flex="">
    <div class="vd-flex vd-flex--align-center" role="region" vd-flex="" vd-flex-align="center">
      <i class="fa fa-file-text vd-text--success vd-mrl vd-csv-upload-issue-file-icon"></i>
      <div class="vd-align-left" vd-align="left">
        <%--<div><asp:ListBox ID="DrpLocation"  Width="300px" Height="100px" runat="server" SelectionMode="Multiple"></asp:ListBox> </div><br />--%>
           <div style="width:300px; height:100px; overflow-y:auto; border:1px solid #ccc;">
               <asp:CheckBoxList ID="DrpLocation" RepeatDirection="Vertical" runat="server" ></asp:CheckBoxList> </div><br />
        <%--<div><asp:DropDownList ID="DrpLocation" Width="300px" Height="40px" runat="server"></asp:DropDownList> </div><br />--%>
        <div><asp:DropDownList ID="DrpMonthName" Width="300px" Height="40px" runat="server"></asp:DropDownList> </div><br />
        <div><asp:DropDownList ID="DrpMonthCode" Width="300px" Height="40px" runat="server" Visible="false"></asp:DropDownList> </div><br />
        <div style="background-color:lightyellow; color:blue;"><asp:DropDownList ID="DrpFile" Width="300px" Height="40px" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DrpFile_SelectedIndexChanged"></asp:DropDownList>&nbsp;<asp:Label ID="lbllastupd" runat="server"></asp:Label>&nbsp; Tot Rrds:&nbsp; <asp:Label ID="lblNOofRecord" runat="server"></asp:Label></div><br />
        <div><asp:DropDownList ID="DrpGSTIN" Width="300px" Height="40px" runat="server"></asp:DropDownList></div>
      <%--  <div>that shows issues to fix.</div>--%>
     </div>
    </div>
  
  
    <div class="vd-flex vd-flex--align-center ng-scope" role="region" vd-flex="" vd-flex-align="center">
      <i class="fa fa-cloud-upload vd-text--success vd-mrl vd-csv-upload-issue-upload-icon"></i>
      <div style="width:250px;" vd-align="left">
        <div>
        
        <strong>Upload updated xlsx File</strong> 
        <asp:FileUpload ID="FileUpload" runat="server" />
        
        </div>
      </div>
      <div>
        <%--<asp:Button ID="btImport" runat="server" Width="50px" CssClass="vd-button vd-button--primary cv-wait" Text="Import" onclick="btImport_Click" />--%>
        <asp:Label id="lblConfirm" runat="server"></asp:Label>
      </div>
      <div>
          <asp:Button ID="btnDMSImport" runat="server" Width="50px" CssClass="vd-button vd-button--primary cv-wait" Text="Import DMS" OnClick="btnDMSImport_Click" />
      </div>
    </div>
</div>

</div>
<div class="vd-csv-upload-hover-border vd-csv-upload-hover-border-top"></div>
<div class="vd-csv-upload-hover-border vd-csv-upload-hover-border-right"></div>
<div class="vd-csv-upload-hover-border vd-csv-upload-hover-border-bottom"></div>
<div class="vd-csv-upload-hover-border vd-csv-upload-hover-border-left"></div>
</vd-csv-product-upload>
</div></vd-section>

</div>
<div style="background-color:forestgreen; width:400px;">
    <asp:Label ID="lblmsg" runat="server" ForeColor="White"></asp:Label>

</div>
</asp:Content>

