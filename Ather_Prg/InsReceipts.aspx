<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InsReceipts.aspx.cs" Inherits="Wizard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>DD MOTORS PVT. LTD. - A Division of DD Prem Pvt. Ltd.-INSURANCE RECEIPT</title>
     <link rel="shortcut icon" href="images/dd_icon.png" />
    <style type="text/css">  
        .auto-style1 {  
            width: 100%;  
        }  
    </style>
    <style>
input[type=text], select {
  
  padding: 12px 20px;
  margin: 8px 0;
  display: inline-block;
  border: 1px solid #ccc;
  border-radius: 4px;
  box-sizing: border-box;
}
input[type=submit] {
 
  background-color: #4CAF50;
  color: white;
  padding: 14px 20px;
  margin: 8px 0;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
input[type=submit]:hover {
  background-color: #45a049;
}

div {
  border-radius: 5px;
}

.container {
  border-radius: 5px;
  background-color: #f2f2f2;
  padding: 10px;
}

.row {
    width: 50%;
}

/* Floating column for labels: 25% width */
.col-25 {
  float: left;
  width: 50%;
  margin-top: 6px;
  margin-left: 10px;
}

/* Floating column for inputs: 75% width */
.col-75 {
  float: left;
  width: 20%;
  margin-top: 6px;
  margin-left: 10px;
}

/* Clear floats after the columns */
.row:after {
  content: "";
  display: table;
  clear: both;
}

/* Responsive layout - when the screen is less than 600px wide, make the two columns stack on top of each other instead of next to each other */
@media screen and (max-width: 600px) {
  .col-25, .col-75, input[type=submit] {
    width: 100%;
    margin-top: 0;
  }
}

</style>

<script>
    if ( window.history.replaceState ) {
        window.history.replaceState( null, null, window.location.href );
    }
</script>

</head>
<body>
     <form id="form1" runat="server"> 
         <table>
             <tr>
                 <td><div style="text-align:left; float:left;"><img src="images/ather.png" alt="DD Motors" width="120px" /></div></td>
                 <td><div style="text-align:center; font-size:25px;color:navy; float:left; width:500px;">Customer Receipts</div></td>
                 <td><div style="text-align:right; float:right;"><img src="images/premmotors.png" alt="Prem Motors" width="120px" /></div></td>
             </tr>
               <tr>
                 <td colspan="3">

                 </td>
                 
             </tr>
         </table>
    <div style="width:700px; min-height:65px; vertical-align:central; margin: 0 auto;">
    
    
    
     </div>
   
    <div style="text-align:right; border-bottom:1px solid #000;">
        
    <span>Welcome!&nbsp;<%= Session["recname"]%></span>&nbsp;<a href="User_Login.aspx?logout=logout">Logout</a></div>
 
    <div style="padding:10px;width:700px;margin:0 auto;text-align:left;background-color:antiquewhite;">  
        <div style="text-align:right;"><span><a href="InRect_Details.aspx">Show Receipts</a></span></div>
          <div>
                <fieldset>
                    <legend style="color:navy; text-align:left;">Select Insurance Type</legend>
                    <div style="text-align:center;">
                    <asp:RadioButton ID="RadioButton3" runat="server" Text="New" AutoPostBack="true" GroupName="InsType" OnCheckedChanged="RadioButton3_CheckedChanged" />  
                    <asp:RadioButton ID="RadioButton4" runat="server" Text="Renewal" AutoPostBack="true" GroupName="InsType" OnCheckedChanged="RadioButton4_CheckedChanged" />   
                        
                    </div>
                </fieldset>
            </div>
        <fieldset>
                <legend style="color:navy; text-align:left;">Customer Details</legend>
                <table style="margin:0 auto;">
                    <tr>
                        <td>
                            <div><asp:TextBox ID="txt_CustId" runat="server" MaxLength="20" Visible="false" placeholder="Customer Id" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate ="txt_CustId" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                        </td>
                         <td>
                              <div><asp:TextBox ID="txtVehRegNo" runat="server" style="text-transform:uppercase;" MaxLength="11" placeholder="Vehicle Reg. No." CssClass="form-control"></asp:TextBox>
                              <asp:RequiredFieldValidator ID="Req2" runat="server" ControlToValidate ="txtVehRegNo" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div><asp:TextBox ID="txtReq_Id" runat="server" placeholder="Request Id/Reference No." CssClass="form-control"></asp:TextBox></div>
                        </td>
                        <td>
                            <div><asp:TextBox ID="txt_CustName" runat="server" placeholder="Customer Name" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate ="txt_CustName" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                        </td>
                    </tr>
                </table>
        </fieldset>

        <fieldset>
                    <legend style="color:navy; text-align:left;">Insurer Details</legend>
                    <table style="margin:0 auto;">
                        <tr>
                            <td colspan="2">
                                <div><asp:DropDownList ID="DrpInsuComp" runat="server" Width="425px"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator29" runat="server" ControlToValidate ="DrpInsuComp" InitialValue ="SELECT INSURER" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                </div>
                                
                            </td>
                        </tr>
                        <tr>
                           <td>
                                <div><asp:TextBox ID="txtPolicyNo" runat="server" placeholder="Policy Number" CssClass="form-control"></asp:TextBox></div>
                            </td>
                            <td>
                                <div><asp:TextBox ID="txtEndorsement" runat="server" Visible="true" placeholder="Remarks" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="lblEndRemarks" runat="server" ForeColor="Red"></asp:Label>
                                <%--<asp:RequiredFieldValidator ID="Req3" runat="server" ControlToValidate ="txtEndorsement" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                </div>
                            </td>
                        </tr>
                    </table>
        </fieldset>

        <fieldset>
                    <legend style="color:navy; text-align:left;">Payment Details</legend>
            <table style="margin:0 auto;">
                <tr>
                    <td colspan="2">
                    <div><asp:DropDownList ID="ddl_PaymentMode" runat="server" CssClass="dropdown3" Width="438px" AutoPostBack="true" OnSelectedIndexChanged="ddl_PaymentMode_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate ="ddl_PaymentMode" InitialValue ="SELECT PAYMENT MODE" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>

                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txt_TransNum" runat="server" placeholder="TRANS NO" CssClass="form-control" Visible="false"></asp:TextBox>
                 <asp:RequiredFieldValidator ID="Req4" runat="server" ControlToValidate ="txt_TransNum" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        <asp:TextBox ID="txtChqDate" runat="server" Visible="false" placeholder="DATE DD/MM/YYYY" CssClass="form-control"></asp:TextBox>
                        <asp:TextBox ID="txtCCdigit" runat="server" Visible="false" placeholder="CARD NO" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblDrawerBank" runat="server" Visible="false" Text="Drawer Bank"></asp:Label>
                        <asp:DropDownList ID="DrpBankName" runat="server" Visible="false" Width="219px"  CssClass="dropdown3"></asp:DropDownList>
                    </td>
                    <td>
                       <asp:Label ID="lblDepositBank" runat="server" Visible="false" Text="Deposit Bank"></asp:Label>
                        <asp:DropDownList ID="DrpBankName2" runat="server" Visible="false" Width="219px" CssClass="dropdown3"></asp:DropDownList>
                    </td>
                </tr>
            </table>

            <div>
                <fieldset>
                    <legend style="color:navy; text-align:left;">Account Details</legend>
                    <div style="text-align:center;">
                    <asp:RadioButton ID="RadioButton1" runat="server" Text="HSBC Auto Debit" AutoPostBack="true" GroupName="Type" OnCheckedChanged="RadioButton1_CheckedChanged" />  
                    <asp:RadioButton ID="RadioButton2" runat="server" Text="ICICI Credit Card" AutoPostBack="true" GroupName="Type" OnCheckedChanged="RadioButton2_CheckedChanged" /><br />
                    <asp:DropDownList ID="DrpBankAccountNo" runat="server" Visible="true"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate ="DrpBankAccountNo" InitialValue ="Select Account No" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </fieldset>
            </div>
            <div style="text-align:center;">
                <asp:TextBox ID="txtAmount" runat="server" placeholder="Enter Amount" Visible="true"></asp:TextBox>   
                <asp:RequiredFieldValidator ID="Req5" runat="server" ControlToValidate ="txtAmount" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator><br />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtAmount" ErrorMessage="Please Enter Only Numbers" ForeColor="Red" ValidationExpression="^\d+$"></asp:RegularExpressionValidator>
            </div>
      
        </fieldset>
        <div style="text-align:center;">
             <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="jumbotron text-center" OnClick="btnSubmit_Click"  />
             <asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Reset" class="jumbotron text-center" OnClick="btnCancel_Click" />
        </div>
        </div>
    </div>  

    <div style="width=100%;background-color:aliceblue; min-height:50px;"></div>
    </form> 
    
</body>
</html>
