<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Wizard.aspx.cs" Inherits="Wizard" %>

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
  width: 80%;
  padding: 12px 20px;
  margin: 8px 0;
  display: inline-block;
  border: 1px solid #ccc;
  border-radius: 4px;
  box-sizing: border-box;
}
input[type=submit] {
  width: 80%;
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
</style>
</head>
<body>
     <form id="form1" runat="server"> 
 
    <div style="text-align:left;"><img src="images/ddmotorslogo.png" alt="DD Motors" width="120px" />
        <span style="padding-left:350px; font-size:30px; color:navy;">Insurance Receipt Entry</span>
    </div>
    <div align="center" style="padding-bottom:10px;">  
        <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" BackColor="#FFFBD6" BorderColor="#FFDFAD" BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" Height="500px" OnNextButtonClick="Wizard1_NextButtonClick" Width="996px">  
            <HeaderStyle BackColor="#FFCC66" BorderColor="#FFFBD6" BorderStyle="Solid" BorderWidth="2px" Font-Bold="True" Font-Size="0.9em" ForeColor="#333333" HorizontalAlign="Center" />  
            <NavigationButtonStyle BackColor="White" BorderColor="#CC9966" BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#990000" />  
            <SideBarButtonStyle ForeColor="White" />  
            <SideBarStyle BackColor="#990000" Font-Size="0.9em" VerticalAlign="Top" />  
            <WizardSteps>  
                <asp:WizardStep ID="WizardStep1" runat="server" Title="Customers Details">  
     
                    <table style="width: 100%;">  
                        <tr>  
                            <td><strong>Customer Details:</strong></td>  
                        </tr>  
                        <tr>  
                            <td>Vehicle Reg No.:</td>  
                            <td><asp:TextBox ID="txt_CustId" runat="server"></asp:TextBox></td>  
                            <td></td>  
                        </tr> 
                       <%--  <tr>
                            <td>
                                Date:
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Date" runat="server"></asp:TextBox>
                            </td>
                        </tr> --%>
                        <tr>
                            <td>
                                Request ID:
                            </td>
                            <td>
                                <asp:TextBox ID="txtReq_Id" runat="server"></asp:TextBox>
                            </td>
                        </tr> 
                    </table>  
                </asp:WizardStep>  
                <asp:WizardStep ID="WizardStep2" runat="server" Title="Insurance Detail">  
                     <table style="width: 100%;">  
                    <tr>  
                        <td><strong>Insurance Detail</strong></td>  
                         
                    </tr>  
                    <tr>  
                        <td>Customers Name:</td>  
                        <td><asp:TextBox ID="txt_CustName" runat="server"></asp:TextBox></td>  
                         
                    </tr>  
                    <tr>  
                        <td>Insurer Name:</td>  

                        <td><asp:DropDownList ID="DrpInsuComp" runat="server"></asp:DropDownList></td>  
                          
                    </tr> 
                     <tr>  
                        <td>Policy Number:</td>  

                        <td><asp:TextBox ID="txtPolicyNo" runat="server"></asp:TextBox></td>  
                          
                    </tr>   
                </table>  
  
                </asp:WizardStep>  
                 <asp:WizardStep ID="WizardStep3" runat="server" Title="Payment Detail">  
                <table style="width: 100%;">  
                    <tr>  
                        <td><strong>Payment Detail:</strong></td>  
                        
                    </tr>  
                    <tr>  
                        <td>Payment Mode:</td> 
                        <td>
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
                          </td> 
                    </tr>  
                    <tr>  
                        <td><asp:Label ID="lblTransNo" runat="server" Text="Trans No" Visible="true"></asp:Label></td>  
                        <td><asp:TextBox ID="txt_TransNum" runat="server" placeholder="CARD NO" Visible="true"></asp:TextBox></td>  
                    </tr>
                    <tr>  
                        <td>Amount:</td>  
                        <td><asp:TextBox ID="txtAmount" runat="server"></asp:TextBox></td>  
                    </tr>
                    <tr>
                             <td>Insurance Type:</td>  
                             <td>  
                                 <asp:RadioButton ID="RadioButton3" runat="server" Text="HSBC Auto Debit" GroupName="Type" />  
                                 <asp:RadioButton ID="RadioButton4" runat="server" Text="ICICI Credit Card" GroupName="Type" />   
                             </td> 
                    </tr>
                      
                    
                </table>  
              </asp:WizardStep>  
                <%--<asp:Wizardstep ID="WizardStep4" runat="server" Title="Customer Account Detail">
                    <table style="width:100%">
                        <tr>  
                        <td><strong>Customer Account Detail:</strong></td>  
                    </tr>  
                    <tr>  
                        <td>Policy No:</td>  
                        <td><asp:TextBox ID="txt_PolicyNo" runat="server"></asp:TextBox></td>  
                    </tr>  
                    <tr>  
                        <td>Customer Bank A/c No:</td>  
                        <td><asp:TextBox ID="txt_BankAC" runat="server"></asp:TextBox></td>  
                    </tr>
                        <tr>  
                        <td>Amount:</td>  
                        <td><asp:TextBox ID="txt_Amount" runat="server"></asp:TextBox></td>  
                         
                    </tr>
                    </table>
                    </asp:Wizardstep>--%>
  
                 <asp:WizardStep ID="WizardStep5" runat="server" Title="Receipt Summary Preview">  
                       
                     <table class="auto-style1">  
                         <tr>  
                             <td><strong><u>Receipt Details:</u></strong></td>  
                             <td></td>  
                         </tr> 
                             <tr>  
                             <td>  
                                 Customer ID:</td>  
                             <td>  
                                 <asp:Label ID="Lbl_CustId" runat="server" Text=""></asp:Label>  
                                 </td>  
                             <td> </td>  
                               
                         </tr>   
                         <tr>
                             <td>
                                 Date:
                             </td>
                             <td>
                            <asp:Label ID="Lbl_Date" runat="server" Text=""></asp:Label> 
                             </td>
                         </tr>
                     
                         <tr>  
                             <td></td>  
                             <td> </td>  
                         </tr>  
                         <tr>  
                             <td><strong>Customers Personal Detail</strong></td>  
                             <td> </td>  
                         </tr>  
                           
                         <tr>  
                             <td>Customers Name:</td>  
                             <td>  
                                 <asp:Label ID="Lbl_CustName" runat="server" Text=""></asp:Label>  
                             </td>  
                         </tr>
                         <tr>
                              <td>Policy No:</td>  
                             <td>  
                                 <asp:Label ID="Lbl_PolicyNo" runat="server" Text=""></asp:Label>  
                             </td> 
                         </tr>  
                          <tr>  
                             <td>Insurer Name:</td>  
                             <td>  
                                 <asp:Label ID="Lbl_InsuName" runat="server" Text=""></asp:Label>  
                              </td>  
                         </tr>  
                           
                         <tr>  
                             <td> </td>  
                             <td> </td>  
                         </tr>  
                         <tr>  
                             <td><strong>Payment Detail:</strong></td>  
                             <td> </td>  
                         </tr>  
                         <tr>  
                             <td>Payment Mode:</td>  
                             <td>  
                                 <asp:Label ID="Lbl_PaymentMode" runat="server" Text=""></asp:Label>  
                             </td>  
                         </tr>  
                         <tr>  
                             <td>Trans Number:</td>  
                             <td>  
                                 <asp:Label ID="Lbl_TransNo" runat="server" Text=""></asp:Label>  
                             </td>  
                         </tr>  
                         <tr>
                              <td>Amount:</td>  
                              <td>  
                                 <asp:Label ID="Lbl_Amount" runat="server" Text=""></asp:Label>  
                              </td> 
                         </tr>
                         
                         </table>  
                </asp:WizardStep>  
            </WizardSteps>  
        </asp:Wizard>  
    </div>  
    </form>  
</body>
</html>
