<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Users.aspx.cs" Inherits="AdminPanel_Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="cv-main-body cv-main-body--v2">
        
<section class="vd-section">
  <div class="vd-section-wrap">
    <h1 class="vd-header vd-header--page">
      Users    </h1>
  </div>
</section>


<section class="vd-section vd-section--secondary cv-action-bar">
    <div class="vd-section-wrap">
        <div class="vd-flex vd-flex--forced-row vd-flex--row vd-flex--justify-between vd-flex--align-center ">
            <span>
                </span>
            <div class="vd-button-group">
                <asp:TextBox ID="txUserName" runat="server" Width="250px" placeholder ="User Name" CssClass="vd-input ac_input"></asp:TextBox>
                <asp:Button ID="BtnSubmit" runat="server" Text="Search" CssClass="vd-button vd-button--secondary" 
                                    ValidationGroup="txt" OnClick="BtnSubmit_Click" />&nbsp;                   
                <a class="vd-button vd-button--primary" href="add_user.aspx">Add User</a>                            

            </div>
        </div>
    </div>
</section>


<section class="vd-section vd-section--primary">
    <div>
        <table class="vd-table vd-table--fixed vd-table--compact" id="user-list">
             
                <tbody>
                    <tr>
                        <td colspan="5">
                            <div class="vd-flex vd-flex--align-center vd-flex--justify-start">
                            <asp:GridView ID="grduser" AutoGenerateColumns="false" GridLines="None" runat="server" OnRowCommand="grduser_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Photo">
                                        <ItemTemplate>
                                            <div class="vd-mrm cv-table-thumb--circle">
                                            <%--<img src="../upload/user/<%# Eval("Photo") %>" width="50px" alt="#" />--%>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Username">
                                        <ItemTemplate>
                                            <div>
                                            <%# Eval("UserName") %>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="180px" />
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Login Id">
                                        <ItemTemplate>
                                            <div class="cv-capitalise">
                                            <%# Eval("UserId")%>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Password">
                                        <ItemTemplate>
                                            <div class="cv-capitalise">
                                            <%# Eval("Pass")%>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                                                    

                                    <asp:TemplateField HeaderText="Outlet">
                                        <ItemTemplate>
                                            <%# Eval("LocationName")%>
                                        </ItemTemplate>
                                        <ItemStyle Width="139px" />
                                    </asp:TemplateField>

                                   

                          <%--  <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDetail" runat="server" CommandName="Ac" CommandArgument='<%#Eval("ProductId") %>'>
                                        <%# bool.Parse(Eval("IsActive").ToString()) == true ? "<img src='../images/show.gif' title='Make Hide' border='0'/>" : "<img src='../images/hide.gif' title='Make Show' border='0'/>"%>
                                    </asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Ed" CommandArgument='<%#Eval("RLoginId") %>'><img src="../images/edit.jpg" title="Edit This" border="0"/></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                                
                                </Columns>
                            
                            </asp:GridView>
                            </div>
                        </td>
                    </tr>


                </tbody>
               
        </table>
        
        
        <section class="vd-section">
            
<div class="cv-paginator vd-flex vd-flex--justify-between vd-text--secondary">
    <div class="vd-text--sub">
        Displaying <span class="nb-results">1 – 1</span> of 1.    </div>
    <div>
        <span class="cv-icon fa fa-angle-double-left vd-mrl disabled"></span><span class="cv-icon fa fa-angle-left vd-mrl disabled"></span><span class="cv-page-number cv-page-number--current vd-text--sub vd-mrl">1</span><span class="cv-icon fa fa-angle-right disabled"></span><span class="cv-icon fa fa-angle-double-right vd-mll disabled"></span>    </div>
    <!-- This third element is provided to make page numbers be center-aligned (vd-flex--justify-between) -->
    <div class="vd-mrl vd-mll">&nbsp;</div>
</div>
        </section>
    </div>
</section>
    </div>
</asp:Content>

