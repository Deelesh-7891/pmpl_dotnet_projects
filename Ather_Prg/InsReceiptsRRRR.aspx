<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InsReceiptsRRRR.aspx.cs" Inherits="Wizard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
</head>
<body>
    <div class="container">
     <form id="form1" runat="server"> 

    <div style="text-align:center;"><img src="images/ddmotorslogo.png" alt="DD Motors" width="120px" /></div>
    <div style="text-align:center;font-size:30px; color:navy;">Insurance Receipt Entry</div>
    <div style="text-align:center; ">
    <div style="padding-bottom:10px;max-width:600px;">  
        <asp:Wizard ID="Wizard1" runat="server" DisplaySideBar="false" ActiveStepIndex="0" BorderColor="#FFDFAD" BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" Height="100%" Width="100%" OnNextButtonClick="Wizard1_NextButtonClick" >  
            <HeaderStyle BackColor="#FFCC66" BorderColor="#FFFBD6" BorderStyle="Solid" BorderWidth="2px" Font-Bold="True" Font-Size="0.9em" ForeColor="#333333" HorizontalAlign="Center" />  
            <NavigationButtonStyle BackColor="White" BorderColor="#CC9966" BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#990000" />  
            <SideBarButtonStyle ForeColor="White" />  
            <SideBarStyle BackColor="#990000" Font-Size="0.9em" VerticalAlign="Top" />  
            <WizardSteps>  
                <asp:WizardStep ID="WizardStep1" runat="server" Title="Customers Details1"> 
                      <div class="row">
                        <div class="col-25">
                        <label for="fname">Vehicle Reg No.:</label>
                          </div>
                          <div class="col-75">
                            <asp:TextBox ID="txt_CustId" runat="server" CssClass="form-control"></asp:TextBox>
                          </div>
                          </div> 

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Request ID:</label>
                          </div>
                          <div class="col-75">
                            <asp:TextBox ID="txtReq_Id" runat="server" CssClass="form-control"></asp:TextBox>
                          </div>
                        </div> 
                  
                </asp:WizardStep>  
                <asp:WizardStep ID="WizardStep2" runat="server" Title="Insurance Detail">  

                      <div class="row">
                          <div class="col-25">
                            <label for="fname">Customers Name:</label>
                          </div>
                          <div class="col-75">
                            <asp:TextBox ID="txt_CustName" runat="server"></asp:TextBox>
                          </div>
                        </div> 

                    <div class="row">
                          <div class="col-25">
                            <label for="fname">Insurance Detail</label>
                          </div>
                          <div class="col-75">
                            <asp:DropDownList ID="DrpInsuComp" runat="server"></asp:DropDownList>
                          </div>
                        </div> 

                     <div class="row">
                          <div class="col-25">
                            <label for="fname">Policy Number:</label>
                          </div>
                          <div class="col-75">
                            <asp:TextBox ID="txtPolicyNo" runat="server"></asp:TextBox>
                          </div>
                        </div> 
                </asp:WizardStep>  

                 <asp:WizardStep ID="WizardStep3" runat="server" Title="Payment Detail">  

                      <div class="row">
                          <div class="col-25">
                            <label for="fname">Payment Mode:</label>
                          </div>
                          <div class="col-75">
                                    <asp:DropDownList ID="ddl_PaymentMode" runat="server" CssClass="dropdown3">
                                          <asp:ListItem Value="0">SELECT PAYMENT MODE</asp:ListItem>
                                          <asp:ListItem>CASH</asp:ListItem>
                                          <asp:ListItem>CHEQUE</asp:ListItem>
                                          <asp:ListItem>RTGS/NEFT</asp:ListItem>
                                          <asp:ListItem>UPI</asp:ListItem>
                                          <asp:ListItem>CREDIT/DEBIT CARD</asp:ListItem>
                                          <asp:ListItem>PAYTM</asp:ListItem>
                                          <asp:ListItem>INSTA MOJO</asp:ListItem>
                                          </asp:DropDownList> 
                          </div>
                        </div> 

                        <div class="row">
                          <div class="col-25">
                            <asp:Label ID="lblTransNo" runat="server" Text="Trans No" Visible="true"></asp:Label>
                          </div>
                          <div class="col-75">
                            <asp:TextBox ID="txt_TransNum" runat="server" placeholder="CARD NO" Visible="true"></asp:TextBox>
                          </div>
                        </div>
                     
                         <div class="row">
                          <div class="col-25">
                            <label for="fname">Insu. Type:</label>
                          </div>
                          <div class="col-75">
                                 <asp:RadioButton ID="RadioButton1" runat="server" Text="HSBC Auto Debit" GroupName="Type" />  
                                 <asp:RadioButton ID="RadioButton2" runat="server" Text="ICICI Credit Card" GroupName="Type" />   
                          </div>
                        </div>
                     
                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Amount:</label>
                          </div>
                          <div class="col-75">
                             <asp:TextBox ID="txtAmount" runat="server" placeholder="CARD NO" Visible="true"></asp:TextBox>   
                          </div>
                        </div>    
 
              </asp:WizardStep>  
  
              <asp:WizardStep ID="WizardStep5" runat="server" Title="Receipt Summary Preview">  
                       
                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Vehicle Reg. No.</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_CustId" runat="server" Text=""></asp:Label> 
                          </div>
                        </div>

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Receipt Date:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_Date" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Customers Name:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_CustName" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Insurer:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_InsuName" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Policy No:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_PolicyNo" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                         <div class="row">
                          <div class="col-25">
                            <label for="fname">Payment Mode:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_PaymentMode" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Trans Number:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_TransNo" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                        <div class="row">
                          <div class="col-25">
                            <label for="fname">Amount:</label>
                          </div>
                          <div class="col-75">
                            <asp:Label ID="Lbl_Amount" runat="server" Text=""></asp:Label>  
                          </div>
                        </div>

                </asp:WizardStep>  
            </WizardSteps>  
        </asp:Wizard>  
    </div>  
    </div>
    </form> 
     </div> 
</body>
</html>
