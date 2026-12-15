<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Inventory_Details.aspx.cs" Inherits="Master_Items" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div style="min-height: 540px;">

        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                    <div class="divhead" style="width: 140px; float: left;">
                        Inventory Summary
                    </div>
                    <div style="float: right; width: 40px;">
                        <a href="../Default.aspx">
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
                    <asp:DropDownList ID="drpcat" runat="server" CssClass="txtbox" 
                          AutoPostBack="True" onselectedindexchanged="drpcat_SelectedIndexChanged"></asp:DropDownList>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total Products :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>
             <tr>
                <td colspan="2">
                       <asp:TextBox ID="txtprdcode" runat="server" placeholder="Make" CssClass="txtbox" Width="270px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtItemName" runat="server" placeholder="Item Name" CssClass="txtbox" Width="270px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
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
                           onrowdatabound="Grd_RowDataBound">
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

                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <a rel="example_group" href='<%#"../upload/"+Eval("PictureUrl")%>'><img id="imgProd1" src="../upload/<%# Eval("PictureUrl")%>" onerror="this.onerror=null; this.src='../images/noimages.jpg';" height="50" /></a>
                                </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Region">
                                <ItemTemplate>
                                    <%# Eval("Region")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Location">
                                <ItemTemplate>
                                    <%# Eval("Location")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sub Location">
                                <ItemTemplate>
                                    <%# Eval("SubLocation")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Category">
                                <ItemTemplate>
                                    <%# Eval("ItemCategory")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Make">
                                <ItemTemplate>
                                    <%# Eval("Make")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Item Description">
                                <ItemTemplate>
                                    <%# Eval("ItemDescription")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Qty">
                                <ItemTemplate>
                                    <%# Eval("Qty")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Rate">
                                <ItemTemplate>
                                    <%# Eval("ItemRate")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Amount">
                                <ItemTemplate>
                                    <%# Eval("CostAmount")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="80px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Barcode">
                                <ItemTemplate>
                                    <%# Eval("Barcode")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="80px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                     <asp:Label ID="lblBalQty" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

