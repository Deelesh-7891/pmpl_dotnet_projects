<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="AdminPanel_Default" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <div>
         <div class="vd-nav-rest-of-page-content vd-nav-rest-of-page-content--centered cv-page-content">
            <div id="main-body" class="cv-page-body">
                <div class="content-inner">
                                                                        
    <div class="extra-top-margin" id="dashboard">
    <div class="show-getting-started-link-container" style="display: none;">
    <a href="#" id="getting-started-toggle" class="toggle-guide">
    Getting Started Guide
    </a>
        <div id="subheading">
            <h1>Home</h1>
        </div>
    </div>
    
    <div class="dashboard-container">
            <div id="sample_store_wrapper">
            </div>
    <div class="clearer"></div>
    <div id="getting_started_wrapper">
      </div>
    <div class="clearer"></div>
<div class="button-bar">
            <a href="#" class="btn btn--pill right modal">Custom Widgets</a>
    
    
    <form class="ng-pristine ng-valid">
        <div class="right cv-outlet-switcher-replacement mrs">
                    </div>
    </form>

           <%-- <a class="btn btn--pill" href="#">Add Product</a>    --%>
            
            </div>
<div class="clearer"></div>
        <div style="margin-left:120px;">
          <%--  <asp:Image ID="Image1" runat="server" 
                            ImageUrl="../images/main.jpg" />--%>
                            <ul>
                            <li>
                              <b>1.</b> This purchase ERP software has been designed in-house at <b>Prem Motors Pvt. Ltd.</b>
                            </li>
                            <li>
                           <b>2</b> The software has been designed to facilitate in the following areas :-
                            </li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(a).</b>Standardize all items and their category.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(b).</b>Identify stock position of all centrally purchased items at IDC at any given time.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(c).</b>Issue items location wise with computerized gate pass.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(d).</b>To generate report giving details and value of the items issued to various locations category<br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; wise and date wise/between given dates.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(e).</b>Generate report giving bill tracking details.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(f).</b>To generate on line monthly purchase requisitions for all categorized items from all authorized PMPL locations.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(g).</b>To enable all users to see various items issued to them for analysis.</li>
                            <li><b>&nbsp;&nbsp;&nbsp;</b><b>(h).</b>To enable all dept/outlet heads to keep a track of all transactions in respect of all items issued from the store.</li>
                            </ul>
        </div>
<hr>
<script id="google-analtyics-tracking" type="text/javascript">
    (function (i, s, o, g, r, a, m) {
        i['GoogleAnalyticsObject'] = r; i[r] = i[r] || function () {
            (i[r].q = i[r].q || []).push(arguments)
        }, i[r].l = 1 * new Date(); a = s.createElement(o),
        m = s.getElementsByTagName(o)[0]; a.async = 1; a.src = g; m.parentNode.insertBefore(a, m)
    })(window, document, 'script', '//www.google-analytics.com/analytics.js', 'ga');

    ga('create', 'UA-11266779-15', 'auto');
    ga('send', 'pageview');

</script>
    </div>
</div>
<div class="ajax-popup-content-holder"><div class="ajax-popup-content"></div></div>
</div>
<div id="main-footer" class="cv-layout-body-footer">
</div>
</div>
</div>
</div>

</asp:Content>

