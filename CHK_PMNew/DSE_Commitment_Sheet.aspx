<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DSE_Commitment_Sheet.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
             border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
            height: 40px;  
            background: #FFFAFA;
        }

         .vd-select2{
            margin:0;padding:6px 18px 6px 6px;
            width:133px;
            outline:0;
            border:1px solid #E5EAED;
            border-radius:3px;
            background-color:#FFF;
            box-shadow:none;
            color:#3A4953;
            word-break:normal;
            font-weight:400;
            font-size:11px;
            font-family:lato,"Helvetica Neue",Helvetica,Roboto,Arial,sans-serif;
            transition:all .2s;transition-property:border-color,box-shadow;
            -webkit-appearance:none;
            appearance:none;
             border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
            height: 35px;  
            background: #FFFAFA;
        }

    .textbox {  
            height: 40px;  
            padding: 0 10px;  
            border: 1px solid rgba(0, 0, 0, 0.1);  
            background: #FFFAFA;  
            background: #FFFAFA;  
            box-shadow: inset 0 0 10px rgba(255, 255, 255, 0.5);  
            font-family: 'Montserrat', sans-serif;  
            text-indent: 10px;  
            color: blue;  
            text-shadow: 0 1px 2px rgba(0, 0, 0, 0.3);  
            font-size: 15px;  
            width: 370px;  
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
}  

     .textboxprice {  
            height: 35px;  
            padding: 0 10px;  
            border: 1px solid rgba(0, 0, 0, 0.1);  
            background: #FFFAFA;  
            background: #FFFAFA;  
            box-shadow: inset 0 0 10px rgba(255, 255, 255, 0.5);  
            font-family: 'Montserrat', sans-serif;  
            text-indent: 10px;  
            color: blue;  
            text-shadow: 0 1px 2px rgba(0, 0, 0, 0.3);  
            font-size: 11px;  
            width: 90px;  
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
}
        

 .textbox:focus 
 {  
    box-shadow: 0 1px 0 rgba(255, 255, 255, 0.2), inset 0 1px 1px rgba(0, 0, 0, 0.1), 0 0 0 3px rgba(255, 255, 255, 0.15);  
    outline: none;  
    background: #F0E68C;  
    background: #F0E68C;  
}
 .textbox1
 {
    height: 30px; 
    width:90px; 
    padding: 0 10px;  
    border: none; 
    border:1px solid #ccc;
    background-color:#FFFFE0;
 }
 .button
 {
    background-color:#446A81;
    color:#FFF; 
    padding:12px 20px;
    cursor:pointer;
    
 }

 .button1
 {
    background-color:#446A81;
    color:#FFF; 
    padding:12px 20px;
    cursor:pointer;
   
 }
</style>
    <script language="javascript">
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
    <script src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css"/>
    <script type="text/javascript">
     $(function () {
        <%-- $("#<%=txtChkDate.ClientID %>").datepicker();--%>

    
         dateFormat: 'dd/mm/yy'
     });
    </script>
    
   <%--  <script src="fancybox/jquery.fancybox-1.3.4.pack.js" type="text/javascript"></script>
     <link href="fancybox/jquery.fancybox-1.3.4.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $("a#example2").fancybox({
                type: 'iframe',
                'width': 680,
                'height': 470,
                'autoDimensions': false
            });

            $("a[rel=example_group]").fancybox({
                'transitionIn': 'none',
                'transitionOut': 'none',
                'titlePosition': 'over',
                'titleFormat': function (title, currentArray, currentIndex, currentOpts) {
                    return '<span id="fancybox-title-over">Image ' + (currentIndex + 1) + ' / ' + currentArray.length + (title.length ? ' &nbsp; ' + title : '') + '</span>';
                }
            });

            $("a#example3").fancybox({
                type: 'iframe',
                'width': 720,
                'height': 460,
                'autoDimensions': false
            });
            $("a#example4").fancybox({
                type: 'iframe',
                'width': 680,
                'height': 390,
                'autoDimensions': false
            });
            $("a#acon").fancybox({

                type: 'iframe',
                'width': 680,
                'height': 490,
                'autoDimensions': false
            });
            $("a#aother").fancybox({

                type: 'iframe',
                'width': 680,
                'height': 490,
                'autoDimensions': false
            });
            $("a#asub").fancybox({

                type: 'iframe',
                'width': 680,
                'height': 490,
                'autoDimensions': false
            });
            $("a#awhy").fancybox({

                type: 'iframe',
                'width': 680,
                'height': 490,
                'autoDimensions': false
            });
            $("a#awhynot").fancybox({

                type: 'iframe',
                'width': 680,
                'height': 490,
                'autoDimensions': false
            });

        });
    </script>--%>

     <style type="text/css">
        .btnrefresh
        {
            vertical-align:bottom;
        }

        .csspager a
        {
            margin-left:8px;
            margin-right:8px;
        }

        .modal
        {
            position: fixed;
            z-index: 999;
            height: 100%;
            width: 100%;
            top: 0;
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
            -moz-opacity: 0.8;
        }

       .center
            {
                z-index: 1000;
                margin: 300px auto;
                padding: 10px;
                width: 130px;
                background-color: White;
                border-radius: 10px;
                filter: alpha(opacity=100);
                opacity: 1;
                -moz-opacity: 1;
            }



    </style>

   <!--Fancy Box-->

</head>

<body>
    <form id="form1" runat="server">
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
	<div style="border-bottom:1px solid;">
        <div style="float:left; width:450px;"><img src="images/pmpllogo.png" /></div>
	    <div><h1><u>VEHICLE PROPOSAL FORM </u></h1></div>
	</div>

    <div style="width:800px; margin:0 auto; background-color:antiquewhite">
         <table width="100%">
        <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                         
                </td>
                <td colspan="2" style="text-align:right;" >
                        <a href="Check_List_Add.aspx">
                            <img src="../images/close.gif" border="0" />
                        </a>
                </td>
        </tr>

        <tr>
            <td colspan="2">
                 <div class="TabbedPanelsadmin" id="tp1">
                    <ul class="TabbedPanelsTabGroup">
                        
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
                <td>
                    <asp:TextBox ID="txtCustName" runat="server" placeholder="Customer Name" Width="500px" CssClass="textbox"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtCustName" ValidationGroup="val">*</asp:RequiredFieldValidator>
                       
                </td>
                <td>
                    <asp:TextBox ID="txtContactNo" runat="server" placeholder="Contact Number" Width="200px" CssClass="textbox"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtContactNo" ValidationGroup="val">*</asp:RequiredFieldValidator>
                </td>
            </tr>

            <tr>
                <td>
                    <asp:DropDownList ID="DrpModelGroup" runat="server" CssClass="textbox"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtCustName" ValidationGroup="val">*</asp:RequiredFieldValidator>
                       
                </td>
                <td>
                    <asp:TextBox ID="TextBox2" runat="server" placeholder="Contact Number" Width="200px" CssClass="textbox"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtContactNo" ValidationGroup="val">*</asp:RequiredFieldValidator>
                </td>
            </tr>


            <tr style="height:5px;">
                <td colspan="2"></td>
            </tr>

            <tr>
                <td colspan="2">
                  
                    <asp:TextBox ID="txtLocation" runat="server" placeholder="Location" Width="140px" CssClass="textbox"></asp:TextBox>
                    <asp:TextBox ID="txtVariantCode" runat="server" placeholder="Variant Code" Width="140px" CssClass="textbox"></asp:TextBox>
                    <asp:TextBox ID="txtEngineNumber" runat="server" placeholder="Engine Number" Width="130px" CssClass="textbox"></asp:TextBox>
                    <asp:TextBox ID="txtKeyNumber" runat="server" placeholder="Key Number" Width="130px" CssClass="textbox"></asp:TextBox>
                    
                </td>
            </tr>
            <tr style="height:5px;">
                <td colspan="2"></td>
            </tr>

            <tr>
                <td colspan ="2">
                    <asp:TextBox ID="txtColorCode" runat="server" placeholder="Color Code" Width="100px" CssClass="textbox"></asp:TextBox>&nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtColorCode" ValidationGroup="val">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtColorDescription" runat="server" placeholder="Color Description" Width="400px" CssClass="textbox"></asp:TextBox>&nbsp;
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Transaction Date can not be Blank!"
                                ControlToValidate="txtColorDescription" ValidationGroup="val">*</asp:RequiredFieldValidator>
                   
                </td>
                
            </tr>

           <tr style="height:5px;">
               <td colspan="2"></td>
           </tr>

            <tr>
              <td>
                 <asp:TextBox ID="txtREmarks" runat="server" placeholder="Remarks" Width="300px" CssClass="textbox" ></asp:TextBox>
                  <span>Transfer To:</span>
                 <asp:DropDownList ID="DrpToLocation" runat="server" Width="150px" CssClass="vd-select1"></asp:DropDownList>
                  </td>
                  <asp:Label ID="lblMsgnew" runat="server" ForeColor="#00cc00"></asp:Label>
                <td width="200px">
                <asp:Button ID="btnTransfer" runat="server" Text="SUBMIT" CssClass="button" ValidationGroup="val" OnClick="btnTransfer_Click"/>
                <asp:Button ID="brnRest" runat="server" Text="RESET" CssClass="button" ValidationGroup="val"/>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click"/>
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

   
    </div>
   
   
   
   </ContentTemplate>
    
   <Triggers>
         
    </Triggers>      
                    
   </asp:UpdatePanel>
       
   <div style="width:100%; background-color:gray; height:50px; margin-top:10px; text-align:right; color:white;">
        <%--<span>Developed & Designed By: IT Department Prem Motors Pvt. Ltd.</span>--%>
   </div>
        <a id="alogin" data-reveal-id="myModal" href="#"></a>
        <asp:Literal runat="server" ID="Literal1" />
   </form>
</body>
</html>
