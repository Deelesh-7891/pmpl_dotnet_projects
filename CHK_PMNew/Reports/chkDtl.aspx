<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="chkDtl.aspx.cs" Inherits="Master_Items" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div style="min-height: 540px;">

        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td colspan="2" style="border-bottom: solid 2px #ccc;">
                    <div class="divhead" style="width: 140px; float: left;">
                        CheckList Details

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
                    <%--<asp:DropDownList ID="DrpVehGroupCode" runat="server" CssClass="txtbox" AutoPostBack="True" onselectedindexchanged="drpcat_SelectedIndexChanged"></asp:DropDownList>--%>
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
                     <%-- <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn" onclick="btnsearch_Click"/>--%>
                      <%--<asp:Button ID="btnExporttoExcel" runat="server" Text="Export to Excel" --%>
                           CssClass="btn" onclick="btnExporttoExcel_Click"/>
                </td>
            </tr>
            <tr>
                <td colspan="2">      
                       <asp:GridView ID="Grd" runat="server" AutoGenerateColumns="False" Width="100%" 
                           AllowPaging="true" PageSize="25" GridLines="Both" CellSpacing="0" 
                           CellPadding="3" OnRowCommand="Grd_RowCommand1" 
                           >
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

                             <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex+1 %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Location_Code">
                                <ItemTemplate>
                                    <%# Eval("Location_Code")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Chk List No">
                                <ItemTemplate>
                                    <%# Eval("CHKListNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Chk List Date">
                                <ItemTemplate>
                                    <%# Eval("CHKListDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer Id">
                                <ItemTemplate>
                                    <%# Eval("CustId")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="DMS Inv No">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceNo")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="DMS Inv Date">
                                <ItemTemplate>
                                    <%# Eval("DMSInvoiceDate", "{0:d}")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px"/>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ChassisNumber">
                                <ItemTemplate>
                                    <%# Eval("ChassisNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="EngineNumber">
                                <ItemTemplate>
                                    <%# Eval("EngineNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="KeyNumber">
                                <ItemTemplate>
                                    <%# Eval("KeyNumber")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="70px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ColorCode">
                                <ItemTemplate>
                                    <%# Eval("ColorDescription")%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                            </asp:TemplateField>

                           <asp:TemplateField HeaderText="Active">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDetail" runat="server" CommandName="Ac" CommandArgument='<%#Eval("CHKId") %>'>
                                        <%--<%# bool.Parse(Eval("IsActive").ToString()) == true ? "<img src='../images/show.gif' title='Make Hide' border='0'/>" : "<img src='../images/hide.gif' title='Make Show' border='0'/>"%>--%>
                                    </asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="View">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkView" runat="server" CommandName="Vd" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/view.jpg" title="View Set" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Ed" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/edit.jpg" title="Edit This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Print">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server" CommandName="Pn" CommandArgument='<%#Eval("CHKId") %>'><img src="../images/print.png" title="Print This" border="0"/></asp:LinkButton>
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

