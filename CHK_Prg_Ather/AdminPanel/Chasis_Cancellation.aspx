<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Chasis_Cancellation.aspx.cs" Inherits="Master_Items" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<%--<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="Server">
    <link href="../css/SpryTabbedPanels.css" rel="stylesheet" type="text/css" />
    <script src="../js/SpryTabbedPanels.js" type="text/javascript"></script>

</asp:Content>--%>

<script type="text/javascript" src="https://code.jquery.com/ui/1.11.4/jquery-ui.js"></script>
     <style type="text/css">
    .custom-DrpItem {
      position: relative;
      display: inline-block;
    }
    
    .trSpace
        {
            margin: 20px;
            padding: 20px;
        }
        
    .pay
    {
        background-color:#50be5a;
        color:#fff; 
        width:648px; 
        height:50px; 
        font-size:25px;
        padding-left:36px;
        padding-top: 7px;
    }
    .custom-DrpItem-toggle {
      position: absolute;
      top: 0;
      bottom: 0;
      margin-left: -1px;
      padding: 0;
    }
    .custom-DrpItem-input {
      margin: 0;
      padding: 5px 10px;
    }
    .ui-state-default,
    .ui-widget-content .ui-state-default,
    .ui-widget-header .ui-state-default {
      /*border: 1px solid #421D1D;*/
      width:420px;
      height:40px;
      background: #ffffff url("images/ui-bg_glass_75_e6e6e6_1x400.png") 50% 50% repeat-x !important;
      font-weight: normal;
      color: #555555;
    }
    /* Corner radius */
    .ui-corner-all,
    .ui-corner-top,
    .ui-corner-left,
    .ui-corner-tl {
      border-top-left-radius: 0px !important;
    }
    
    .ui-corner-all,
    .ui-corner-top,
    .ui-corner-right,
    .ui-corner-tr {
    border-top-right-radius: 0px !important;
      
    }
    .ui-corner-all,
    .ui-corner-bottom,
    .ui-corner-left,
    .ui-corner-bl {
      border-bottom-left-radius: 0px !important;
    }
    .ui-corner-all,
    .ui-corner-bottom,
    .ui-corner-right,
    .ui-corner-br {
      border-bottom-right-radius: 0px !important;
      width:30px;
    }
    
  </style>

  <%-- <script type="text/javascript">

       $(function () {
           var $cb = $("#<%=DrpItem.ClientID%>");
           $cb.DrpItem();
           $("#toggle").click(function () {
               $cb.toggle();
           });

       });
  </script>--%>

  <%--<script type="text/javascript">
      (function ($) {
          $.widget("custom.DrpItem", {
              _create: function () {
                  this.wrapper = $("<span>")
            .addClass("custom-DrpItem")
            .insertAfter(this.element);

                  this.element.hide();
                  this._createAutocomplete();
                  this._createShowAllButton();
              },

              _createAutocomplete: function () {
                  var selected = this.element.children(":selected"),
            value = selected.val() ? selected.text() : "";

                  this.input = $("<input>")
            .appendTo(this.wrapper)
            .val(value)
            .attr("title", "")
            .addClass("custom-DrpItem-input ui-widget ui-widget-content ui-state-default ui-corner-left")
            .autocomplete({
                delay: 0,
                minLength: 0,
                source: $.proxy(this, "_source")
            })
            .tooltip({
                tooltipClass: "ui-state-highlight"
            });

                  this._on(this.input, {
                      autocompleteselect: function (event, ui) {
                          ui.item.option.selected = true;
                          this._trigger("select", event, {
                              item: ui.item.option
                          });
                      },

                      autocompletechange: "_removeIfInvalid"
                  });
              },

              _createShowAllButton: function () {
                  var input = this.input,
            wasOpen = false;

                  $("<a>")
            .attr("tabIndex", -1)
                  //            .attr("title", "Show All Items")
            .tooltip()
            .appendTo(this.wrapper)
            .button({
                icons: {
                    primary: "ui-icon-triangle-1-s"

                },
                text: false
            })
            .removeClass("ui-corner-all")
            .addClass("custom-DrpItem-toggle ui-corner-right")
            .mousedown(function () {
                wasOpen = input.autocomplete("widget").is(":visible");
            })
            .click(function () {
                input.focus();

                // Close if already visible
                if (wasOpen) {
                    return;
                }

                // Pass empty string as value to search for, displaying all results
                input.autocomplete("search", "");
            });
              },

              _source: function (request, response) {
                  var matcher = new RegExp($.ui.autocomplete.escapeRegex(request.term), "i");
                  response(this.element.children("option").map(function () {
                      var text = $(this).text();
                      if (this.value && (!request.term || matcher.test(text)))
                          return {
                              label: text,
                              value: text,
                              option: this
                          };
                  }));
              },

              _removeIfInvalid: function (event, ui) {

                  // Selected an item, nothing to do
                  if (ui.item) {
                      return;
                  }

                  // Search for a match (case-insensitive)
                  var value = this.input.val(),
            valueLowerCase = value.toLowerCase(),
            valid = false;
                  this.element.children("option").each(function () {
                      if ($(this).text().toLowerCase() === valueLowerCase) {
                          this.selected = valid = true;
                          return false;
                      }
                  });

                  // Found a match, nothing to do
                  if (valid) {
                      return;
                  }

                  // Remove invalid value
                  this.input
            .val("")
            .attr("title", value + " didn't match any item")
            .tooltip("open");
                  this.element.val("");
                  this._delay(function () {
                      this.input.tooltip("close").attr("title", "");
                  }, 2500);
                  this.input.autocomplete("instance").term = "";
              },

              _destroy: function () {

                  this.wrapper.remove();
                  this.element.show();
              }
          });
      })(jQuery);

      $(function () {
          $("#DrpItem").DrpItem();
          $("#toggle").click(function () {
              $("#DrpItem").toggle();
          });
      });
  </script>--%>


  <style type="text/css">
  .vd-select
  {
      padding:10px;
      border:1px solid #D7D7D7;
     
  }
  .vd-select:focus
  {
     border-color:#1A95EA;
     box-shadow: #1A95EA 0 0 2px
  }
  
  </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <%--<script type="text/javascript">
     $(function () {
               
         $("#<%=txtGRNDate.ClientID %>").datepicker();
     });
 </script>--%>
<div>
    <table width="100%">
        <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                         
                </td>
                <td colspan="2" style="text-align:right;" >
                        <a href="../Default.aspx">
                            <img src="../images/close.gif" border="0" />
                        </a>
                </td>
        </tr>

        <tr>
            <td colspan="2">
                 <div class="TabbedPanelsadmin" id="tp1">
                    <ul class="TabbedPanelsTabGroup">
                        <li class="TabbedPanelsTab" tabindex="0">Inventory Transfe</li>
                       <%-- <li class="TabbedPanelsTab" tabindex="0">By Purchase Order</li>--%>
                    </ul>
                    <div class="TabbedPanelsContentGroup">
                        <div class="TabbedPanelsContent">
                        <table width="100%">
            <tr>
                <td></td>
                <td style="text-align:right;"> </td>
            </tr>

            <tr>
                <td colspan ="2">
                    <%-- Inventory Acquisition Date: <asp:TextBox ID="txtGRNDate" runat="server" Width="120px" placeholder="DD/MM/YYYY" CssClass="vd-select"></asp:TextBox>&nbsp;&nbsp;&nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Transaction Date can not be Blank!" ControlToValidate="txtGRNDate" ValidationGroup="val">*</asp:RequiredFieldValidator>--%>
                    <%--<asp:RangeValidator ID ="rvDate" runat ="server" ControlToValidate="txtGRNDate" ErrorMessage="Invalid Date" Type="Date" MinimumValue="01/01/2015" MaximumValue="" Display="Dynamic" ValidationGroup="val"></asp:RangeValidator>--%>
                    <%--<asp:CustomValidator runat="server" ID="valDateRange" ControlToValidate="txtGRNDate" onservervalidate="valDateRange_ServerValidate" ValidationGroup="val" ErrorMessage="enter valid date" />--%>
                     <asp:TextBox ID="txtChasisNo" runat="server" placeholder="Chasis Number" Width="260px" CssClass="vd-select"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtChasisNo" ValidationGroup="val">*</asp:RequiredFieldValidator>
                       <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click"/>
                </td>
            </tr>
            <tr style="height:5px;">
                <td colspan="2"></td>
            </tr>

            <tr>
                <td colspan="2">
                  
                    <asp:TextBox ID="txtLocation" runat="server" placeholder="Location" Width="180px" CssClass="vd-select"></asp:TextBox>
                    <asp:TextBox ID="txtVariantCode" runat="server" placeholder="Variant Code" Width="180px" CssClass="vd-select"></asp:TextBox>
                    <asp:TextBox ID="txtEngineNumber" runat="server" placeholder="Engine Number" Width="180px" CssClass="vd-select"></asp:TextBox>
                    <asp:TextBox ID="txtKeyNumber" runat="server" placeholder="Key Number" Width="180px" CssClass="vd-select"></asp:TextBox>
                    
                </td>
            </tr>
            <tr style="height:5px;">
                <td colspan="2"></td>
            </tr>

            <tr>
                <td colspan ="2">
                    <asp:TextBox ID="txtColorCode" runat="server" placeholder="Color Code" Width="100px" CssClass="vd-select"></asp:TextBox>&nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtColorCode" ValidationGroup="val">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtColorDescription" runat="server" placeholder="Color Description" Width="400px" CssClass="vd-select"></asp:TextBox>&nbsp;
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtColorDescription" ValidationGroup="val">*</asp:RequiredFieldValidator>
                   
                </td>
                
            </tr>

           <tr style="height:5px;">
               <td colspan="2"></td>
           </tr>

            <tr>
              <td>
                 <asp:TextBox ID="txtREmarks" runat="server" placeholder="Remarks" Width="500px" CssClass="vd-select" ></asp:TextBox>
                  <span>Transfer To:</span>
                 <asp:DropDownList ID="DrpToLocation" runat="server" Width="150px" CssClass="vd-select"></asp:DropDownList>
                  </td>
                  <asp:Label ID="lblMsgnew" runat="server" ForeColor="#00cc00"></asp:Label>
                <td>
                <asp:Button ID="btnTransfer" runat="server" Text="Transfer" CssClass="btn" ValidationGroup="val" OnClick="btnTransfer_Click"/>
                      <%--<asp:Button ID="btnAdd" runat="server" Text="Add in GRN" CssClass="btn" 
                          onclick="btnAdd_Click1"/>--%>
                      <%--<asp:Button ID="btnclear" runat="server" Text="Clear" CssClass="btn" 
                          onclick="btnclear_Click"/>--%>
                            <%-- <span>Total Qty :</span>
                    <asp:Label ID="lblQty" runat="server"></asp:Label>
                             <span>Total Products :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>--%>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <%--<asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False" Width="100%" 
                         GridLines="Both" CellSpacing="0" CellPadding="3" 
                        OnRowCommand="Grd_RowCommand">
                        <HeaderStyle CssClass="grdheading" />
                        <RowStyle CssClass="grdsubheading" />
                        <AlternatingRowStyle CssClass="grdsubheadingalter" />
                        <Columns>
                            <asp:TemplateField HeaderText="S No">
                                <ItemTemplate>
                                     <asp:Label ID="lblNO" runat="server" Text='<%#Eval("SNO") %>' Visible="false"></asp:Label>
                                                <%=++SNO1 %>
                                </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    
                                </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Region">
                                <ItemTemplate>
                                   <asp:Label ID="lblRegion" runat="server" Text='<%#Eval("Region") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Location">
                                <ItemTemplate>
                                   <asp:Label ID="lblLocation" runat="server" Text='<%#Eval("Location") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Item Category">
                                <ItemTemplate>
                                   <asp:Label ID="lblItemCategory" runat="server" Text='<%#Eval("ItemCategory") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Item">
                                <ItemTemplate>
                                   <asp:Label ID="lblItem" runat="server" Text='<%#Eval("Item") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Item Description">
                                <ItemTemplate>
                                   <asp:Label ID="ItemDes" runat="server" Text='<%#Eval("ItemDes") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Qty">
                                <ItemTemplate>
                                   <asp:Label ID="lblQty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cost Amount">
                                <ItemTemplate>
                                   <asp:Label ID="lblCostAmount" runat="server" Text='<%#Eval("CostAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                   <asp:Label ID="lblRemarks" runat="server" Text='<%#Eval("Remarks") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                       
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="De" OnClientClick="return confirm('Are you sure to want to delete this ?');"
                                        CommandArgument='<%# Container.DataItemIndex %>'><img src="../images/delete.gif" title="Delete ?" border="0" /></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>--%>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID ="lblMsg" runat="server"  visible ="false" ForeColor ="Green" Font-Bold="true" Font-Size="Large"></asp:Label>
                </td>
            </tr>
        </table>
                        </div>

                         <div class="TabbedPanelsContent">

                        </div>
                    </div>
                 </div>
                       <script language="JavaScript" type="text/javascript">
                           var tp1 = new Spry.Widget.TabbedPanels("tp1", { defaultTab: <%=tpId %> });
                       </script>
            </td>    
        </tr>
    </table>


        
</div>

</asp:Content>

