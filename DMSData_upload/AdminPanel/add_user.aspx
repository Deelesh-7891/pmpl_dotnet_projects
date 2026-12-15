<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="add_user.aspx.cs" Inherits="AdminPanel_add_user" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="vd-nav-rest-of-page-content vd-nav-rest-of-page-content--centered cv-page-content">

            
            <div id="main-body" class="cv-page-body">
                <div class="content-inner">
                                            <div class="line" id="breadcrumbs">
                            	<a href="Default.aspx">Home</a> &gt; <a href="Users.aspx">Users</a> &gt; Add User
                        </div>
                                                                                    <div id="subheading">
                            <h1>	Add User
</h1>
                        </div>
                        <div class="clearer"></div>
        
    <div class="box split light size1of1">
        <div style="height:30px;" class="head box-gradient-4">
            
        </div>
        <div class="content line">
            <div class="split-left unit size1of2">
                <div class="subcontent padded-20">
                    <div class="input-row line">
<div class="unit"><label for="vend_user_name">Username</label></div>
<div class="unit field">
<asp:TextBox ID="txtUserName" runat="server" CssClass="wide"></asp:TextBox>
 

</div><div class="error clear strong"></div>
</div>
                    <div class="input-row line">
<div class="unit"><label for="vend_user_display_name">Login Id</label></div>
<div class="unit field">
 <asp:TextBox ID="txtLoginId" runat="server" CssClass="wide"></asp:TextBox>

</div><div class="error clear strong"></div>
</div>

                                            <div class="input-row line">
<div class="unit"><label for="vend_user_password">Password</label></div>
<div class="unit field">
 <asp:TextBox ID="txtPass" runat="server" CssClass="wide"></asp:TextBox>

</div><div class="error clear strong"></div>
</div>
                        <div class="input-row line">
<div class="unit"><label for="vend_user_password_again">Password again</label></div>
<div class="unit field">
 <asp:TextBox ID="txtPassAgain" runat="server" CssClass="wide"></asp:TextBox>

</div><div class="error clear strong"></div>
</div>
                                                                <div class="input-row line">
<div class="unit"><label for="vend_user_group_id">User account type</label></div>
<div class="unit field">
 <asp:DropDownList ID="drpUserType" runat="server"></asp:DropDownList>

</div><div class="error clear strong"></div>
</div>
                                                                <div class="cv-outlets ">
                            <div class="input-row line">
<div class="unit"><label for="vend_user_outlet_id">Outlet</label></div>
<div class="unit field">
 <asp:DropDownList ID="drpOutlet" runat="server"></asp:DropDownList>

</div><div class="error clear strong"></div>
</div>
                        </div>
                        
                                    </div>
            </div>
            <div class="split-right unit size1of2 hidden-in-embedded-app">
                <div class="subcontent padded-20">
                                                                        <div class="input-row line">
<div class="unit"><label for="vend_user_vend_image_user_new_image">Profile image</label></div>
<div class="unit field">
 <asp:FileUpload ID="FlpUpload1" runat="server" Width="185px" />

</div><div class="error clear strong"></div>
</div>
    </div>
            </div>
        </div>
    </div>
    
  <!-- Buttons -->  
  <div class="form-button-bar">
        <asp:Button ID="btnSave" runat="server" CssClass="btn btn--primary" 
            Text="Save User" onclick="btnSave_Click" />
      
            <a href="#" class="btn">Cancel</a>
  </div>


                </div>

                
<div id="main-footer" class="cv-layout-body-footer">
    </div>
            </div>
        </div>
</asp:Content>

