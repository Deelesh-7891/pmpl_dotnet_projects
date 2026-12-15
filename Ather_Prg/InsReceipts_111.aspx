<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InsReceipts_111.aspx.cs" Inherits="Wizard" %>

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
    
     <form id="form1" runat="server"> 

    <div style="text-align:center;"><img src="images/ddmotorslogo.png" alt="DD Motors" width="120px" /></div>
    <div style="text-align:center;font-size:30px; border-bottom:1px solid #000; color:navy;">Insurance Receipt Entry</div>
  
    <div style="padding:10px;width:600px;margin:0 auto;text-align:center;background-color:antiquewhite; min-height:450px;">  
        
          <div style="margin-top:50px;">
        <div id="div1" runat="server" visible="true" class="jumbotron text-center">
            
            <div><asp:TextBox ID="txt_CustId" runat="server" placeholder="Vehicle Reg. No." CssClass="form-control"></asp:TextBox></div>
             <div><asp:TextBox ID="txtReq_Id" runat="server" placeholder="Request Id" CssClass="form-control"></asp:TextBox></div>
             
        </div>

         <div id="div2" runat="server" visible="false" class="jumbotron text-center">
            <div><asp:TextBox ID="txt_CustName" runat="server" placeholder="Customer Name" CssClass="form-control"></asp:TextBox></div>
             <div><asp:DropDownList ID="DrpInsuComp" runat="server"></asp:DropDownList></div>
             <div><asp:TextBox ID="txtPolicyNo" runat="server" placeholder="Policy Number" CssClass="form-control"></asp:TextBox>

             </div>
        </div>

        <div id="div3" runat="server" visible="false" class="jumbotron text-center">
           
            <div><asp:DropDownList ID="ddl_PaymentMode" runat="server" CssClass="dropdown3" AutoPostBack="true" OnSelectedIndexChanged="ddl_PaymentMode_SelectedIndexChanged">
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
             <%--<div><asp:Label ID="lblTransNo" runat="server" Text="Trans No" Visible="true"></asp:Label></div>--%>
             <div><asp:TextBox ID="txt_TransNum" runat="server" placeholder="CARD NO" Visible="true"></asp:TextBox></div>
            <div>
                <fieldset>
                    <legend style="color:navy; text-align:left;">Insurance Type</legend>
                    <asp:RadioButton ID="RadioButton1" runat="server" Text="HSBC Auto Debit" GroupName="Type" />  
                    <asp:RadioButton ID="RadioButton2" runat="server" Text="ICICI Credit Card" GroupName="Type" />   
                </fieldset>
            </div>
            <div><asp:TextBox ID="txtAmount" runat="server" placeholder="Enter Amount" Visible="true"></asp:TextBox>   </div>
        </div>
            <div>
                 <asp:Button ID="btnPrev" runat="server" Text="Previous" Visible="false" class="jumbotron text-center" OnClick="btnPrev_Click"  />
        <asp:Button ID="btnNext" runat="server" Text="Next" Visible="true" class="jumbotron text-center" OnClick="btnNext_Click"  />
        <asp:Button ID="btnNext1" runat="server" Text="Next" Visible="false" class="jumbotron text-center" OnClick="btnNext1_Click"  />
        <%--<asp:Button ID="btnNext2" runat="server" Text="Next" Visible="false" class="jumbotron text-center" OnClick="btnNext2_Click"  />--%>
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Visible="false" class="jumbotron text-center" OnClick="btnSubmit_Click"  />
            </div>
        </div>
    </div>  

         <div style="width=100%;background-color:aliceblue; min-height:50px;"></div>
    
    </form> 
    
</body>
</html>
