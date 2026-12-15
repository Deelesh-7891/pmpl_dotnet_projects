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
        <%--<div id="getting_started" class="box-3" style="">
    <a href="#" id="close_welcome" class="right toggle-guide">
        Hide Setup Guide
    </a>

    <div class="top-content">
        <h2 class="box-3-header">Getting Started</h2>
                    <div class="line margin-bottom-30">
                <div class="size2of3 left">
                                        <p class="font-large margin-bottom-20">
                        Complete the steps below to set up your store, or jump right in and
                        start                        using the demo products we’ve added for you. Learn how to get started with
                        Vend the easy way, by watching our quick, fun &amp; friendly video guide.
                    </p>
                    <p class="font-large">
                        <a href="http://www.my-estore.in/university/getting-started?utm_source=vend-app&amp;utm_medium=referral&amp;utm_campaign=trial-dashboard" data-event-name="Clicked: View our Getting Started Guide" target="_blank">
                            <i class="icon-glyphicons-new-window"></i>
                            View our Getting Started Guide
                        </a>
                    </p>
                </div>
                <div class="size1of3 right">
                    <p class="text-center">
                        <a href="http://www.my-estore.in/university/getting-started?utm_source=vend-app&amp;utm_medium=referral&amp;utm_campaign=trial-dashboard" target="_blank">
                            <img class="video-image" src="../css/AP_files/getting-started-video.png" width="160">
                        </a>
                    </p>
                </div>
            </div>
            </div>

                <div class="box-section collapsible collapsed">
    <div class="box-section-wrapper">
                <p class=" js-show-on-completion right box-section-completed-links">
            <a href="https://indianastore.my-estore.in/">Go to Register</a>        </p>
        <h4 class="box-section-title strong is-completed">
            1. Make your first sale
        </h4>
        <div class="clearer"></div>
        <div class="box-section-content hr-top">
            <p>
                Let us take you through the basics of making a sale in Register, our beautiful web point of
                sale.
            </p>
        </div>
    </div>
</div>
    
                
    <div class="box-section collapsible collapsed">
        <div class="box-section-wrapper">
                                            <p class=" js-show-on-completion right box-section-completed-links">
                    <a href="https://indianastore.my-estore.in/payment_type/new?return=dashboard">Add another payment type</a>                    &nbsp;&nbsp;|&nbsp;&nbsp;
                    <a href="https://indianastore.my-estore.in/setup/payments?return=dashboard">View all payment types</a>                </p>
                <h4 class="box-section-title strong is-completed">
                    2. Edit your payment types.
                </h4>
                <div class="clearer"></div>
                <div class="box-section-content hr-top">
                    <p>
                        Before you can start selling, you need to set up the types of payments that your store
                        accepts.<br>
                        We've added some payment types to help you get started.<br>
                        You currently have these payment types available:
                        <a href="https://indianastore.my-estore.in/payment_type/edit/id/02d59481-b67d-11e5-f667-d2430efcd46b" class="inline-block margin-bottom-5 font-12">Cash</a> and <a href="https://indianastore.my-estore.in/payment_type/edit/id/02d59481-b67d-11e5-f667-d2430efd0286" class="inline-block margin-bottom-5 font-12">Credit Card</a>.
                    </p>
                                    </div>
                    </div>
    </div>
    
                <div class="box-section collapsible">
            <div class="box-section-wrapper">
                                    <div class="js-remove-on-completion">
                        <a class="btn btn--primary btn--pointer-events right js-add-sales-tax" href="https://indianastore.my-estore.in/tax/new">Add a Sales Tax</a>                        <button type="button" class="btn btn--link right font-large js-mark-as-complete right mts mrs" data-href="/default/markAsCompleted" data-completion-type="created_tax" title="Mark as complete">
                            Mark as complete
                        </button>
                    </div>
                                <p class="hidden js-show-on-completion right box-section-completed-links">
                    <a class="js-add-sales-tax" href="https://indianastore.my-estore.in/tax/new">Add another sales tax</a>                    &nbsp;&nbsp;|&nbsp;&nbsp;
                    <a href="https://indianastore.my-estore.in/setup/taxes">View all sales taxes</a>                </p>
                <h4 class="box-section-title strong ">
                    3. Add your sales taxes.
                </h4>

                <div class="clearer"></div>
                <div class="box-section-content hr-top">
                    <p>Set the sales tax for the region(s) you sell in.
                        <br>
                                                    We've included
                            <a class="inline-block margin-bottom-5 font-12" href="https://indianastore.my-estore.in/setup/taxes">No Tax (0%)</a>                            to help you get started.
                                            </p>
                </div>

            </div>
        </div>
    
                <div class="box-section collapsible collapsed">
            <div class="box-section-wrapper">
                                    <div class="js-remove-on-completion">
                        <a class="btn btn--primary btn--pointer-events right" href="https://indianastore.my-estore.in/product/add">Add a Product</a>                        <button type="button" class="btn btn--link right font-large js-mark-as-complete right mts mrs" data-href="/default/markAsCompleted" data-completion-type="created_product" title="Mark as complete">
                            Mark as complete
                        </button>
                    </div>
                                <p class="hidden js-show-on-completion right box-section-completed-links">
                    <a href="https://indianastore.my-estore.in/product/add?return=dashboard">Add another product</a>                    &nbsp;&nbsp;|&nbsp;&nbsp;
                    <a href="https://indianastore.my-estore.in/product/all?return=dashboard">View all products</a>                </p>
                <h4 class="box-section-title strong">
                    4. Add your products.
                </h4>

                <div class="clearer"></div>
                <div class="box-section-content hr-top">
                    <p>You can add products manually, or you can import products from a CSV file or your web store.<br>
                                                    To help you get started, we've added the
                                                            <a href="https://indianastore.my-estore.in/product/all">T-shirt (Demo)</a>                                 and                                                             <a href="https://indianastore.my-estore.in/product/all">Coffee (Demo)</a>                                                                                        sample products.
                                            </p>
                </div>
            </div>
        </div>
    
                        <div class="box-section collapsible collapsed">
            <div class="box-section-wrapper">
                                    <div class="js-remove-on-completion">
                        <a class="btn btn--primary btn--pointer-events right" href="https://indianastore.my-estore.in/customer/add?return=dashboard">Add a Customer</a>                        <button type="button" class="btn btn--link right font-large js-mark-as-complete right mts mrs" data-href="/default/markAsCompleted" data-completion-type="created_customer" title="Mark as complete">
                            Mark as complete
                        </button>
                    </div>
                                <p class="hidden js-show-on-completion right box-section-completed-links">
                    <a href="https://indianastore.my-estore.in/customer/add?return=dashboard">Add another customer</a>                    &nbsp;&nbsp;|&nbsp;&nbsp;
                    <a href="https://indianastore.my-estore.in/customer/import?return=dashboard">View all customers</a>                </p>
                <h4 class="box-section-title strong">
                    5. Add your customers.
                </h4>

                <div class="clearer"></div>
                <div class="box-section-content hr-top">
                    <p>
                        You can add customers manually, or import them
                        <a href="https://indianastore.my-estore.in/customer/import?return=dashboard">from a CSV file</a>                                                .
                    </p>
                </div>
            </div>
        </div>
    
                <div class="box-section collapsible collapsed">
        <div class="box-section-wrapper">
            <h4 class="box-section-title strong">6. Explore Vend add-ons.</h4>
            <div class="box-section-content hr-top">
                <p>These services integrate beautifully with Vend to help you streamline your business.
                    <a href="https://indianastore.my-estore.in/setup/add-ons">See more Vend add-ons</a>.
                </p>
                                    <div class="feature-addon-wrap">
                        <div class="feature-addon">
    <div class="media">
        <div class="media-image">
            <img class="feature-addon-img" src="../css/AP_files/xero-50.png" height="50" width="50">
        </div>
        <div class="media-body">
            <h5>Xero - Online Accounting</h5>
            <p>See your cashflow in real-time with integrated online 
accounting. Post daily sales reports, generate invoices and sync 
customers.<br>
            <a href="https://indianastore.my-estore.in/setup/xero">Link your existing Xero account</a>                or <a href="http://www.xero.com/" target="_blank">sign up now</a>.</p>
         </div>
     </div>
</div>
<div class="feature-addon">
    <div class="media">
        <div class="media-image">
            <img class="feature-addon-img" src="../css/AP_files/vortex-50.png" height="50" width="50">
        </div>
        <div class="media-body">
        <h5>Vortex - Magento Integration</h5>
            <p>Integrates Magento with Vend for easy centralized inventory management. Sync products, pricing, stock and orders.<br>
            <a href="http://www.vortexhq.com/" target="_blank">Sign up now</a>.</p>
         </div>
    </div>
</div>
<div class="feature-addon">
    <div class="media">
        <div class="media-image">
            <img class="feature-addon-img" src="../css/AP_files/collect-50.jpg" height="50" width="50">
        </div>
        <div class="media-body">
            <h5>Collect - Customer Rewards</h5>
            <p>
                Collect helps retailers reward &amp; engage customers on
 the device they use the most, their smartphones. Try it for free!<br>
                                    <a href="https://indianastore.my-estore.in/setup/add-ons">Sign up now</a>.
                            </p>
        </div>
    </div>
</div>
                    </div>
                            </div>
        </div>
    </div>
    
    <p class="hidden setup-complete please-wait">
                    Now you're all set up!
            </p>
</div>--%>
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


            
<div class="size1of2small unit box light chart-sales">
    <div class="head box-gradient-2">
        <h4 class="text">Sales</h4>
    </div>

    <div class="subhead box-gradient-2">
        <ul class="filter action line">
            <li class="unit">
                Sales History
            </li>
            <li class="unit">
                <a class="selected" data-days="7" href="#">7 Days</a>
            </li>
            <li class="unit">
                <a data-days="14" href="#">14 Days</a>
            </li>
            <li class="unit">
                <a data-days="30" href="#">30 Days</a>
            </li>
        </ul>
    </div>

    <div class="content">
        <div class="stats sales_history right" style="">
            <div class="stat stat-total">
                <label>Total sales</label>
                <span>Rs. <asp:Label ID="lblTotSales" runat="server"></asp:Label></span>
            </div>
            <div class="stat stat-average-day">
                <label>Average day total</label>
                <span>Rs. 0.00</span>
            </div>
            <div class="stat stat-average-sale">
                <label>Average sale value</label>
                <span>Rs. <asp:Label ID="lblAvgSales" runat="server"></asp:Label></span>
            </div>
        </div>

        <div data-highcharts-chart="0" class="chart" style="width: 320px; height: 220px;" data-url="/chart/data/sales?retailer_id=02d59481-b67d-11e5-f667-d2430ee360d7"><div style="position: relative; overflow: hidden; width: 320px; height: 220px; text-align: left; line-height: normal; z-index: 0; font-family: &quot;Lucida Grande&quot;,&quot;Lucida Sans Unicode&quot;,Verdana,Arial,Helvetica,sans-serif; font-size: 12px; left: 0.5px; top: 0.0333252px;" id="highcharts-0" class="highcharts-container"><svg height="220" width="320" version="1.1" xmlns="http://www.w3.org/2000/svg"><defs><linearGradient id="highcharts-1" gradientUnits="userSpaceOnUse" y2="250" x2="0" y1="0" x1="0"><stop stop-opacity="1" stop-color="rgb(255, 255, 255)" offset="0"></stop><stop stop-opacity="1" stop-color="rgb(231, 241, 230)" offset="1"></stop></linearGradient><clipPath id="highcharts-2"><rect height="154" width="281" y="0" x="0" fill="none"></rect></clipPath></defs><rect stroke-width="0" height="220" width="320" y="0" x="0" fill="#FFFFFF" ry="5" rx="5"></rect><rect stroke-width="0" height="154" width="281" y="10" x="29" fill="url(#highcharts-1)" ry="0" rx="0"></rect><g zIndex="1" class="highcharts-grid"><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 77.5 10 L 77.5 164" fill="none"></path><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 123.5 10 L 123.5 164" fill="none"></path><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 169.5 10 L 169.5 164" fill="none"></path><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 214.5 10 L 214.5 164" fill="none"></path><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 260.5 10 L 260.5 164" fill="none"></path><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 306.5 10 L 306.5 164" fill="none"></path><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 31.5 10 L 31.5 164" fill="none"></path></g><g zIndex="1" class="highcharts-grid"><path zIndex="1" stroke-width="1" stroke="#d7d7d7" d="M 29 87.5 L 310 87.5" fill="none"></path></g><g zIndex="2" class="highcharts-axis"><path stroke-width="1" stroke="#d7d7d7" d="M 77.5 164 L 77.5 169" fill="none"></path><path stroke-width="1" stroke="#d7d7d7" d="M 123.5 164 L 123.5 169" fill="none"></path><path stroke-width="1" stroke="#d7d7d7" d="M 169.5 164 L 169.5 169" fill="none"></path><path stroke-width="1" stroke="#d7d7d7" d="M 214.5 164 L 214.5 169" fill="none"></path><path stroke-width="1" stroke="#d7d7d7" d="M 260.5 164 L 260.5 169" fill="none"></path><path stroke-width="1" stroke="#d7d7d7" d="M 306.5 164 L 306.5 169" fill="none"></path><path stroke-width="1" stroke="#d7d7d7" d="M 31.5 164 L 31.5 169" fill="none"></path><path visibility="visible" zIndex="7" stroke-width="1" stroke="#C0D0E0" d="M 29 164.5 L 310 164.5" fill="none"></path></g><g zIndex="2" class="highcharts-axis"><path stroke-width="1" stroke="#a0a29f" d="M 29 87.5 L 24 87.5" fill="none"></path><path visibility="visible" zIndex="7" stroke-width="1" stroke="#a0a29f" d="M 28.5 10 L 28.5 164" fill="none"></path></g><g zIndex="3" class="highcharts-series-group"><g clip-path="url(#highcharts-2)" transform="translate(29,10)" zIndex="0.1" visibility="visible" class="highcharts-series"><path zIndex="1" stroke-width="2" stroke="#3e9b33" d="M 2.7549019607843137 77 L 48.669934640522875 77 L 94.58496732026144 77 L 140.5 77 L 186.41503267973857 77 L 232.33006535947712 77 L 278.2450980392157 77" fill="none"></path></g><g clip-path="none" transform="translate(29,10)" zIndex="0.1" visibility="visible" class="highcharts-markers"><path stroke-width="0" stroke="#FFFFFF" d="M 278.2450980392157 73 C 283.57309803921567 73 283.57309803921567 81 278.2450980392157 81 C 272.9170980392157 81 272.9170980392157 73 278.2450980392157 73 Z" fill="#3e9b33"></path><path stroke-width="0" stroke="#FFFFFF" d="M 232.33006535947712 73 C 237.65806535947712 73 237.65806535947712 81 232.33006535947712 81 C 227.00206535947711 81 227.00206535947711 73 232.33006535947712 73 Z" fill="#3e9b33"></path><path stroke-width="0" stroke="#FFFFFF" d="M 186.41503267973857 73 C 191.74303267973858 73 191.74303267973858 81 186.41503267973857 81 C 181.08703267973857 81 181.08703267973857 73 186.41503267973857 73 Z" fill="#3e9b33"></path><path stroke-width="0" stroke="#FFFFFF" d="M 140.5 73 C 145.828 73 145.828 81 140.5 81 C 135.172 81 135.172 73 140.5 73 Z" fill="#3e9b33"></path><path stroke-width="0" stroke="#FFFFFF" d="M 94.58496732026144 73 C 99.91296732026144 73 99.91296732026144 81 94.58496732026144 81 C 89.25696732026144 81 89.25696732026144 73 94.58496732026144 73 Z" fill="#3e9b33"></path><path stroke-width="0" stroke="#FFFFFF" d="M 48.669934640522875 73 C 53.99793464052288 73 53.99793464052288 81 48.669934640522875 81 C 43.34193464052287 81 43.34193464052287 73 48.669934640522875 73 Z" fill="#3e9b33"></path><path stroke-width="0" stroke="#FFFFFF" d="M 2.7549019607843137 73 C 8.082901960784314 73 8.082901960784314 81 2.7549019607843137 81 C -2.5730980392156866 81 -2.5730980392156866 73 2.7549019607843137 73 Z" fill="#3e9b33"></path></g></g><g zIndex="7" class="highcharts-axis-labels"><text transform="rotate(-45 0 0)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="-9999" x="0"><tspan x="0">7. Feb</tspan></text><text transform="rotate(-45 77.66993464052288 194)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="194" x="77.66993464052288"><tspan x="77.66993464052288">8. Feb</tspan></text><text transform="rotate(-45 123.58496732026144 194)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="194" x="123.58496732026144"><tspan x="123.58496732026144">9. Feb</tspan></text><text transform="rotate(-45 169.5 194)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="194" x="169.5"><tspan x="169.5">10. Feb</tspan></text><text transform="rotate(-45 215.41503267973857 194)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="194" x="215.41503267973857"><tspan x="215.41503267973857">11. Feb</tspan></text><text transform="rotate(-45 261.3300653594771 194)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="194" x="261.3300653594771"><tspan x="261.3300653594771">12. Feb</tspan></text><text transform="rotate(-45 0 0)" text-anchor="middle" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;color:#aeaeae;line-height:14px;size:10px;fill:#aeaeae;" y="-9999" x="0"><tspan x="0">13. Feb</tspan></text></g><g zIndex="7" class="highcharts-axis-labels"><text text-anchor="end" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:11px;width:121px;color:#aeaeae;line-height:14px;size:9px;fill:#aeaeae;" y="92.1" x="21"><tspan x="21">0</tspan></text></g><g visibility="hidden" style="padding:0;white-space:nowrap;" zIndex="8" class="highcharts-tooltip"><rect transform="translate(1, 1)" stroke-opacity="0.049999999999999996" stroke="black" isShadow="true" fill-opacity="0.85" stroke-width="5" height="10" width="10" y="0" x="0" fill="none" ry="5" rx="5"></rect><rect transform="translate(1, 1)" stroke-opacity="0.09999999999999999" stroke="black" isShadow="true" fill-opacity="0.85" stroke-width="3" height="10" width="10" y="0" x="0" fill="none" ry="5" rx="5"></rect><rect transform="translate(1, 1)" stroke-opacity="0.15" stroke="black" isShadow="true" fill-opacity="0.85" stroke-width="1" height="10" width="10" y="0" x="0" fill="none" ry="5" rx="5"></rect><rect fill-opacity="0.85" stroke-width="2" height="10" width="10" y="0" x="0" fill="rgb(255,255,255)" ry="5" rx="5"></rect><text zIndex="1" style="font-family:&quot;Lucida Grande&quot;, &quot;Lucida Sans Unicode&quot;, Verdana, Arial, Helvetica, sans-serif;font-size:12px;color:#333333;fill:#333333;" y="18" x="5"></text></g><g zIndex="9" class="highcharts-tracker"><g clip-path="url(#highcharts-2)" transform="translate(29,10)" zIndex="1" visibility="visible"><path style="" stroke-width="22" stroke="rgb(192,192,192)" stroke-opacity="0.0001" visibility="visible" stroke-linejoin="round" isTracker="true" d="M -7.245098039215686 77 L 2.7549019607843137 77 L 48.669934640522875 77 L 94.58496732026144 77 L 140.5 77 L 186.41503267973857 77 L 232.33006535947712 77 L 278.2450980392157 77 L 288.2450980392157 77" fill="none"></path></g></g></svg></div></div>

        <div class="clearer"></div>
    </div>
</div>
    <div class="size1of2small unit box light">
<div class="head box-gradient-2">
  <h4 class="text">Sales </h4>
</div>
<div class="subhead box-gradient-2">
  <ul class="old-filter filter action line">
    <li class="unit">All Outlets Sales Analysis</li>
    <li class="unit">
      <a class="selected" target="filter_target_popular_products" href="#">7 Days</a>
    </li>
    <li class="unit">
      <a target="filter_target_popular_products" href="#">14 Days</a>
    </li>
    <li class="unit">
      <a target="filter_target_popular_products" href="#">30 Days</a>
    </li>
  </ul>
</div>
<div class="content" id="filter_target_popular_products">
        <div class="chart" id="popular-products-chart" style="width: 100%; height: 220px;" rel="/chart/data/popular-products?start_date=2016-02-07&amp;end_date=2016-02-13">
                     <asp:GridView ID="Grd" runat="server" EmptyDataText="No Record Found!" AutoGenerateColumns="False" Width="100%" 
                         GridLines="Both" CellSpacing="0" CellPadding="3">
                        <HeaderStyle CssClass="grdheading" />
                        <RowStyle CssClass="grdsubheading" />
                        <AlternatingRowStyle CssClass="grdsubheadingalter" />
                        <Columns>
                        <asp:TemplateField HeaderText="S.No.">
                                <ItemTemplate>
                                  <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Store Name">
                                <ItemTemplate>
                                    <%# Eval("LocationName")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Sale Value">
                                <ItemTemplate>
                                    Rs.&nbsp;<%# Convert.ToInt32(Eval("TotInvValue"))%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Sale Return">
                                <ItemTemplate>
                                    Rs.&nbsp;   <%# Eval("TotSR")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                           <%-- <asp:TemplateField HeaderText="Total Net Sales">
                                <ItemTemplate>
                                  <%#  Convert.ToInt32(Eval("TotInvValue"))-Convert.ToInt32(Eval("TotSR"))%> 
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                           
                        </Columns>
                    </asp:GridView>
        </div>
    <div class="clearer"></div>
    
                
</div>
</div><div class="clearer"></div>

<div class="widgets-container">
</div>

<div class="size1of2small unit box light">
    <div class="head box-gradient-2">
        <h4 class="text">Sales Reports</h4>
    </div>
    <div class="content">
        <ul class="line">
                                                <li class="size1of2small unit padded"><a href="#">Sales Totals by Period</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Sales Totals by Month</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Sales Totals by Day</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Sales Activity by Hour</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Sales by Tag</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Payment Types by Month</a></li>
                                    </ul>
    </div>
</div>
<div class="size1of2small unit box light">
    <div class="head box-gradient-2">
        <h4 class="text">MIS Reports</h4>
    </div>
    <div class="content">
        <ul class="line">
                                                                <li class="size1of2small unit padded"><a href="#">Stock Summary</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Stock In Hand</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Customer Dues Report</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Vendor Balance Status</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Bank Status</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Cash Sheet</a></li>
                                                                <li class="size1of2small unit padded"><a href="#">Customer/Vendor open Transaction</a></li>
                                    </ul>
    </div>
</div>
            <div class="size1of2small unit box light">
            <div class="head box-gradient-2">
                <h4 class="text">Stock Reports</h4>
            </div>
            <div class="content">
                <ul class="line">
                                            <li class="size1of2small unit padded"><a href="#">Stock Levels</a></li>
                                            <li class="size1of2small unit padded"><a href="#">Stock On Hand</a></li>
                                            <li class="size1of2small unit padded"><a href="#">Low Stock</a></li>
                                    </ul>
            </div>
        </div>
    <div class="size1of2small unit box light">
    <div class="head box-gradient-2">
        <h4 class="text">Purchase Reports</h4>
    </div>
    <div class="content">
        <ul class="line">
                            <li class="size1of2small unit padded"><a href="#">GRN Details</a></li>
                    </ul>
    </div>
</div>
<hr>
<script id="google-analtyics-tracking">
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

