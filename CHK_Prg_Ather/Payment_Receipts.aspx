<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Payment_Receipts.aspx.cs" Inherits="quick_view" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href='http://fonts.googleapis.com/css?family=PT+Sans:400,400italic' rel='stylesheet' type='text/css'/>
        
    <style type="text/css">
        body
        {
            margin: 0;
            font-family: 'PT Sans' , sans-serif;
            font-size: 13px;
        }
        .txtbx
        {
            background: none repeat scroll 0 0 #F7F7F7;
            border: 1px solid #DBDBDB;
            border-radius: 4px;
            box-shadow: 0 1px 4px 0 rgba(176, 199, 221, 0.5) inset;
            font-size: 14px;
            font-weight: normal;
            margin-bottom: 2px;
            padding: 7px 11px;
            text-shadow: 1px 0 1px #FFFFFF;
            transition: all 0.4s linear 0s;
            width: 260px;
            font-family: 'PT Sans' , sans-serif;
        }
        .aforgot
        {
            text-decoration: none;
            color: #000;
            font-weight: bold;
        }
        .aforgot:hover
        {
            text-decoration: none;
            color: #ff7f1a;
        }
        .btn
        {
            background-color: #4986F0;
            padding: 5px 14px;
            color: #fff;
            font-weight: bold;
            border: none;
            cursor: pointer;
        }
        
        .qc-view
        {
            color:#990000;
            width:100%;
        }
        .qc-view h1
        {
            font-size:18px;
            height:20px;
            font-weight:normal;
        }
        .qc-view h3
        {
           font-size:12px;
           color:#191970;
           font-weight:normal;
        }
      
    </style>

    <link href="../css/AP_files/combined-global-sidenav.css" rel="Stylesheet" type="text/css" />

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
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
     <div>
        
          <div style="float:left;">
          
           </div>
        <div style="float: left; margin:16px;">
           <table border="0" width="100%" cellspacing="0">
       
        <tr>
            <td style="height: 8px;">
                <div class="divcenter" style="background-color: #fff;   padding: 10px;
                     margin: 0 auto; margin-top: 3px;">
                    <table border="0" cellspacing="0" width="100%">
                        <tr>
                            <td colspan="2" style="border-bottom: solid 1px #4676C5;" class="lblheading">
                                <div style="font-size:16px;color:darkslateblue;">Add Payment Details&nbsp;-&nbsp;<b>( Customer Voucher:&nbsp;<asp:Label ID="lblAccount" runat="server" Font-Size="Larger"></asp:Label>)</b></div>
                            </td>
                        </tr>
                         <tr style="height:10px;">
                            <td>
                                
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                
                            </td>
                        </tr>

                        <tr style="height:10px;">
                            <td>
                                
                            </td>
                        </tr>
                        
                        <tr>
                            <td colspan="2">
                               <asp:GridView ID="grdContact1" runat="server" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" DataKeyNames="Id,RLoginId" OnRowCancelingEdit="grdContact_RowCancelingEdit" OnRowDataBound="grdContact_RowDataBound" OnRowEditing="grdContact_RowEditing" OnRowUpdating="grdContact_RowUpdating" OnRowCommand="grdContact_RowCommand" ShowFooter="True" OnRowDeleting="grdContact_RowDeleting" CellPadding="4" ForeColor="#333333" GridLines="None"> 
                                    <EditRowStyle BackColor="#999999" />
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns> 
                                        <asp:TemplateField HeaderText="ID" Visible="false" HeaderStyle-HorizontalAlign="Left">
                                           <EditItemTemplate> 
                                                <asp:Label ID="Id" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Id" runat="server" Text='<%# Bind("Id") %>'></asp:Label> 
                                            </ItemTemplate>

<HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                                            </asp:TemplateField> 
                                            <asp:TemplateField HeaderStyle-VerticalAlign="Top" HeaderText="S.No">
<HeaderStyle VerticalAlign="Top"></HeaderStyle>

                                            <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                   <%#Container.DataItemIndex+1 %>    
                                                </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RecNo"  HeaderStyle-HorizontalAlign="Left" HeaderStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top"> 

<HeaderStyle HorizontalAlign="Left" VerticalAlign="Top"></HeaderStyle>

                                             <ItemStyle Width="80px" />
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtRctNo" runat="server" CssClass="vd-select1" Width="100px" Text='<%# Bind("RctNo") %>'></asp:TextBox> 
                                                <asp:RequiredFieldValidator ID="req1" ControlToValidate="txtRctNo" runat="server" ValidationGroup="Edit" ErrorMessage="Required" ForeColor="White"></asp:RequiredFieldValidator>
                                                
                                            </EditItemTemplate> 
                                            <HeaderTemplate>
                                                <asp:TextBox ID="txtNewRctNo" runat="server" MaxLength="30" CssClass="vd-select1" Width="100px" placeholder= "Receipt No." ></asp:TextBox> 
                                                <asp:RequiredFieldValidator ID="req2" ControlToValidate="txtNewRctNo" runat="server" ValidationGroup="Add" ErrorMessage="Required" ForeColor="White"></asp:RequiredFieldValidator>
                                                
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRctNo" runat="server" Text='<%# Bind("RctNo") %>'></asp:Label> 
                                            </ItemTemplate>
                                        </asp:TemplateField> 

                                        

                                        <asp:TemplateField HeaderText="Reporting Date" HeaderStyle-HorizontalAlign="Left" HeaderStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top"> 

                                        <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top"></HeaderStyle>

                                            <ItemStyle Width="90px" />
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtRctDate" runat="server" CssClass="vd-select1" Width="90px" Text='<%# Bind("RctDate", "{0:dd/MM/yy}") %>'></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="req5" ControlToValidate="txtRctDate" runat="server" ValidationGroup="Edit" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                                
                                            </EditItemTemplate>
                                            <HeaderTemplate>
                                                <asp:TextBox ID="txtNewRctDate" runat="server" MaxLength="10" CssClass="vd-select1" Width="90px" placeholder= "Receipt Date" ></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="req6" ControlToValidate="txtNewRctDate" runat="server" ValidationGroup="Add" ErrorMessage="Required" ForeColor="White"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNewRctDate" ValidationExpression="(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$" ErrorMessage="(dd/mm/yy)" ForeColor="White" ValidationGroup="Add" />
                                            </HeaderTemplate>
                                            <ItemTemplate> 
                                                <asp:Label ID="lblRctDate" runat="server" Enabled="false" Text='<%# Bind("RctDate", "{0:dd/MM/yy}") %>'></asp:Label> 
                                            </ItemTemplate> 
                                        </asp:TemplateField> 

                                        <asp:TemplateField HeaderText="Rct Amt" HeaderStyle-HorizontalAlign="Left" HeaderStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top"> 

                                        <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top"></HeaderStyle>

                                             <ItemStyle Width="70px" />
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtRctAmt" runat="server" CssClass="vd-select1" Width="70px" Text='<%# Bind("RctAmt") %>'></asp:TextBox> 
                                                <asp:RequiredFieldValidator ID="req7" ControlToValidate="txtRctAmt" runat="server" ValidationGroup="Edit" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtRctAmt" runat="server" ValidationGroup="Edit" ErrorMessage="Number" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                            </EditItemTemplate>
                                            <HeaderTemplate> 
                                                <asp:TextBox ID="txtNewRctAmt" runat="server" CssClass="vd-select1" Width="70px" placeholder= "Recd Amt" ></asp:TextBox> 
                                                <asp:RequiredFieldValidator ID="req7" ControlToValidate="txtNewRctAmt" runat="server" ValidationGroup="Add" ErrorMessage="Required" ForeColor="White"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtNewRctAmt" runat="server" ValidationGroup="Add" ErrorMessage="Number" ForeColor="White" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                            </HeaderTemplate> 
                                            <ItemTemplate> 
                                                <asp:Label ID="lblRctAmt" runat="server" Text='<%# Bind("RctAmt") %>'></asp:Label> 
                                            </ItemTemplate> 
                                        </asp:TemplateField> 


                                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign="Left" HeaderStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top"> 

                                        <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top"></HeaderStyle>

                                             <ItemStyle Width="150px" />
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="vd-select1" Width="150px" Text='<%# Bind("Remarks") %>'></asp:TextBox> 
                                                <asp:RequiredFieldValidator ID="req8" ControlToValidate="txtRemarks" runat="server" ValidationGroup="Edit" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </EditItemTemplate>
                                            <HeaderTemplate>
                                                <asp:TextBox ID="txtNewRemarks" runat="server" CssClass="vd-select1" Width="150px" placeholder= "Remarks" ></asp:TextBox> 
                                                <%--<asp:RequiredFieldValidator ID="req8" ControlToValidate="txtNewRemarks" runat="server" ValidationGroup="Add" ErrorMessage="Required" ForeColor="White"></asp:RequiredFieldValidator>--%>
                                            </HeaderTemplate> 
                                            <ItemTemplate> 
                                                <asp:Label ID="lblRemarks" runat="server" Text='<%# Bind("Remarks") %>'></asp:Label> 
                                            </ItemTemplate> 
                                        </asp:TemplateField> 
                                                                    
                                  
                                          <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Right" HeaderStyle-VerticalAlign="Top"> 
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" ForeColor="white" CommandName="Update" ValidationGroup="Edit" Text="Update"></asp:LinkButton> 
                                                <asp:LinkButton ID="lnkCancel" runat="server" ForeColor="white" CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton> 
                                            </EditItemTemplate> 
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkAdd" runat="server" Width="50px" ForeColor="white" CausesValidation="True" CommandName="Insert" ValidationGroup="Add" Text="Add"></asp:LinkButton> 
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit"></asp:LinkButton> 
                                                 <asp:LinkButton ID="lnkDelete" runat="server" CommandName="De" OnClientClick="return confirm('Are you sure to want to Delete this receipt ?');" CommandArgument='<%#Eval("Id") %>' Text="Del"></asp:LinkButton>
                                               <%-- <img src="../images/delete.gif" title="Delete ?" border="0" />--%>
                                            </ItemTemplate>

<HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                                        </asp:TemplateField>
            

                                       
                                    </Columns> 
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                    </asp:GridView> 
                            </td>
                        </tr>

                        
                        
                      
          
                    </table>
                </div>
            </td>
        </tr>
    </table>
                                
           
        </div>

        
    </div>
    </form>
</body>
</html>
