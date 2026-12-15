<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InsReceiptsR.aspx.cs" Inherits="NewEntryScreen" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/jquery-3.0.0.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>


   

</head>
<body>

    <form id="form1" runat="server">
        <div>
        <div id="div1" runat="server" visible="true" class="jumbotron text-center">
            <div>VEh Reg No</div>
            <div><asp:TextBox ID="txt_CustId" runat="server" CssClass="form-control"></asp:TextBox></div>
             <div><asp:TextBox ID="txtReq_Id" runat="server" CssClass="form-control"></asp:TextBox></div>
             
        </div>

        <div id="div2" runat="server" visible="false" class="jumbotron text-center">
            <div>VEh Reg No1</div>
            <div><asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox></div>
             <div><asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox></div>
             <div><asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox></div>
        </div>

         <div id="div3" runat="server" visible="true" class="jumbotron text-center">
            <div>Customers Name:</div>
            <div><asp:TextBox ID="txt_CustName" runat="server" CssClass="form-control"></asp:TextBox></div>
             <div><asp:DropDownList ID="DrpInsuComp" runat="server"></asp:DropDownList></div>
             <div><asp:TextBox ID="txtPolicyNo" runat="server" CssClass="form-control"></asp:TextBox>

             </div>
        </div>

        <div id="div4" runat="server" visible="false" class="jumbotron text-center">
            <div>VEh Reg No1</div>
            <div><asp:DropDownList ID="ddl_PaymentMode" runat="server" CssClass="dropdown3">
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
             <div><asp:Label ID="lblTransNo" runat="server" Text="Trans No" Visible="true"></asp:Label></div>
             <div><asp:TextBox ID="txt_TransNum" runat="server" placeholder="CARD NO" Visible="true"></asp:TextBox></div>
            <div>
                <asp:RadioButton ID="RadioButton1" runat="server" Text="HSBC Auto Debit" GroupName="Type" />  
                                 <asp:RadioButton ID="RadioButton2" runat="server" Text="ICICI Credit Card" GroupName="Type" />   

            </div>
            <div><asp:TextBox ID="txtAmount" runat="server" placeholder="CARD NO" Visible="true"></asp:TextBox>   </div>
        </div>
            <div>
        <asp:Button ID="btnNext" runat="server" Text="Next" class="jumbotron text-center"  />
        <asp:Button ID="brnPrev" runat="server" Text="Previous" class="jumbotron text-center"  />
        <asp:Button ID="btnNext1" runat="server" Text="Next" class="jumbotron text-center"  />
        <asp:Button ID="btnNext2" runat="server" Text="Next" class="jumbotron text-center"  />
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="jumbotron text-center"  />
            </div>
        </div>
        <%--<div class="jumbotron text-center">
            <h1>prem motors pvt ltd.</h1>
            <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
        </div>
        <div class="container">
            <div class="row">
                <div class="col-sm-4">
                    <h3>Column1</h3>
                    <asp:TextBox ID="txt_CustId" runat="server" CssClass="form-control"></asp:TextBox>
                    <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
                    <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
                </div>
                <div class="col-sm-4">
                    <h3>Column1</h3>
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                    <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
                    <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
                </div>
                <div class="col-sm-4">
                    <h3>Column1</h3>
                    <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                    <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
                    <p>sdfdsfsdfdsfdsfdsfsddddddddddddddddddddddddddddd</p>
                </div>
            </div>

        </div>--%>




    </form>
 
</body>
</html>
