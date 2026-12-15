<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Price_List.aspx.cs" Inherits="Master_Items" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div style="min-height: 540px;">

        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                    <div class="divhead" style="width: 140px; float: left;">
                        Price List Details:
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
                    <asp:DropDownList ID="DrpVehGroupCode" runat="server" CssClass="txtbox" AutoPostBack="True" onselectedindexchanged="drpcat_SelectedIndexChanged"></asp:DropDownList>
                    <asp:DropDownList ID="DrpPLType" runat="server" Width="80px" CssClass="txtbox"></asp:DropDownList>
                </td>
             <td align="right" style="font-size: 12px; color: #666;">
                    <span>Total Products :</span>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </td>
            </tr>
             <tr>
                <td colspan="2">
                       <asp:TextBox ID="txtprdcode" runat="server" placeholder="Chassis No" CssClass="txtbox" Width="270px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtItemName" runat="server" placeholder="Varient Code" CssClass="txtbox" Width="270px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                        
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
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Model_Code">
                                <ItemTemplate>
                                    <%# Eval("Model_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Model Description">
                                <ItemTemplate>
                                    <%# Eval("Description")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Color_Type">
                                <ItemTemplate>
                                    <%# Eval("Color_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Model_with_Type">
                                <ItemTemplate>
                                    <%# Eval("Model_with_Type")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Model_Group">
                                <ItemTemplate>
                                    <%# Eval("Model_Group")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Ex_Showroom">
                                <ItemTemplate>
                                    <%# Eval("Ex_Showroom")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Insurance_1Plus3">
                                <ItemTemplate>
                                    <%# Eval("Insurance_1Plus3")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Insurance_1Plus3_withEPRT">
                                <ItemTemplate>
                                    <%# Eval("Insurance_1Plus3_withEPRT")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Commercial">
                                <ItemTemplate>
                                    <%# Eval("Commercial")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                         <%--  <asp:TemplateField HeaderText="Ins_3Plus3_withEPRT">
                                <ItemTemplate>
                                    <%# Eval("Insurance_3Plus3_withEPRT")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="EW_5th_Year">
                                <ItemTemplate>
                                    <%# Eval("EW_Royal_5th_Year")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CCPPlatinum">
                                <ItemTemplate>
                                    <%# Eval("CCPPlatinum")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="CCProyalPlatinum">
                                <ItemTemplate>
                                    <%# Eval("CCProyalPlatinum")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="RTO_Permanent">
                                <ItemTemplate>
                                    <%# Eval("RTO_Permanent")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="RTO_Temporary">
                                <ItemTemplate>
                                    <%# Eval("RTO_Temporary")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="MGA_Basic">
                                <ItemTemplate>
                                    <%# Eval("MGA_Basic")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="HPNCharge">
                                <ItemTemplate>
                                    <%# Eval("HPNCharge")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="FastTag">
                                <ItemTemplate>
                                    <%# Eval("FastTag")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Auto_card">
                                <ItemTemplate>
                                    <%# Eval("Auto_card")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="OtherStateRTO">
                                <ItemTemplate>
                                    <%# Eval("OtherStateRTO")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Delete">
                                 <ItemTemplate>
                                      <asp:LinkButton ID="lnkDelete" runat="server" CommandName="De" OnClientClick="return confirm('Are you sure to want to delete this ?');"
                                        CommandArgument='<%#Eval("PLId") %>'><img src="../images/delete.gif" title="Delete ?" border="0" /></asp:LinkButton>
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

