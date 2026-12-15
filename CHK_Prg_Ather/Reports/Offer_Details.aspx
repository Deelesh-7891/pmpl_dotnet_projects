<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Offer_Details.aspx.cs" Inherits="Master_Items" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
       <script type="text/javascript">
     $(function () {
         $("#<%=txtFromDate.ClientID %>").datepicker();
         $("#<%=txtToDate.ClientID %>").datepicker();
        
     });
    </script>
<div style="min-height: 540px;">

        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                    <div class="divhead" style="width: 140px; float: left;">
                        Offer Details
                    </div>
                    <div style="float: right; width: 40px;">
                        <a href="../adminpanel/Default.aspx">
                            <img src="../images/close.gif" alt="" border="0" /></a>
                    </div>
                </td>
            </tr>
           
            <tr>
                <td align="left" style="font-size: 12px; color: #666;">
                </td>
            </tr>

            <tr>
                <td>
                <asp:DropDownList ID="DrpRegion" runat="server" AutoPostBack="true" CssClass="txtbox" OnSelectedIndexChanged="DrpRegion_SelectedIndexChanged"></asp:DropDownList>
                <asp:DropDownList ID="DrpLocation" runat="server" CssClass="txtbox"></asp:DropDownList>
                <asp:DropDownList ID="DrpOfferType" runat="server" CssClass="txtbox"></asp:DropDownList>
                
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total Products :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>
             <tr>
                <td colspan="2">
                      <asp:TextBox ID="txtprdcode" runat="server" placeholder="Model Group" CssClass="txtbox" Width="200px"></asp:TextBox>&nbsp;&nbsp;
                      <asp:TextBox ID="txtItemName" runat="server" placeholder="Varient Code" CssClass="txtbox" Width="200px"></asp:TextBox>&nbsp;&nbsp;
                      From Date:&nbsp;<asp:TextBox ID="txtFromDate" runat="server" CssClass="txtbox" Width="120px"></asp:TextBox>&nbsp;
                      To :&nbsp;<asp:TextBox ID="txtToDate" runat="server" CssClass="txtbox" Width="120px"></asp:TextBox>
                      <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn" onclick="btnsearch_Click"/>
                      <asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" 
                           CssClass="btn" onclick="btnExporttoExcel_Click"/>
                </td>
            </tr>
              <tr>
                
            </tr>
            <tr>
                <td colspan="2">      
                       <asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False" Width="100%" 
                           AllowPaging="true" PageSize="25" GridLines="Both" CellSpacing="0" 
                           CellPadding="3" OnPageIndexChanging="Grd_PageIndexChanging" 
                           onrowdatabound="Grd_RowDataBound" OnRowCommand="Grd_RowCommand">
                        <HeaderStyle CssClass="grdheading" />
                        <RowStyle CssClass="grdsubheading" />
                        <AlternatingRowStyle CssClass="grdsubheadingalter" />
                        <Columns>
                           <%-- <asp:TemplateField>
                                <HeaderTemplate>
                                    <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" type="checkbox" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" ToolTip="Select Which you want to delete" /><asp:Label
                                        ID="lblid" Visible="false" runat="server" Text='<%# Eval("ProductId") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20px" HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                           <%-- <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <a rel="example_group" href='<%#"../upload/"+Eval("PictureUrl")%>'><img id="imgProd1" src="../upload/<%# Eval("PictureUrl")%>" onerror="this.onerror=null; this.src='../images/noimages.jpg';" height="50" /></a>
                                </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                             <asp:TemplateField HeaderText="Location_Code">
                                <ItemTemplate>
                                    <%# Eval("Location_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center"  Width="100px"/>
                            </asp:TemplateField>
                            

                            <asp:TemplateField HeaderText="Model_Code">
                                <ItemTemplate>
                                    <%# Eval("Model_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Model_Description">
                                <ItemTemplate>
                                    <%# Eval("Model_Description")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total_Offer">
                                <ItemTemplate>
                                    <%# Eval("Total_Offer")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Offer_Header">
                                <ItemTemplate>
                                    <%# Eval("Offer_Header")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Offer_Description">
                                <ItemTemplate>
                                    <%# Eval("Offer_Description")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="From Date">
                                <ItemTemplate>
                                    <%# Eval("Valid_From","{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="To Date">
                                <ItemTemplate>
                                    <%# Eval("Valid_UPTO","{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="De" OnClientClick="return confirm('Are you sure to want to delete this ?');"
                                        CommandArgument='<%#Eval("C_OfferId") %>'><img src="../images/delete.gif" title="Delete ?" border="0" /></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                           
                           <%-- <asp:TemplateField HeaderText="Total Amount">
                                <ItemTemplate>
                                    <%# Eval("ChassisNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="80px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Barcode">
                                <ItemTemplate>
                                    <%# Eval("EngineNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="80px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                     <asp:Label ID="lblBalQty" runat="server" Text='<%# Eval("CHKDescription") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

