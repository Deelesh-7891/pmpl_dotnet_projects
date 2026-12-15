<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SignIn.aspx.cs" Inherits="SignIn" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <meta charset="UTF-8">
      <meta name="viewport" content="width=device-width, initial-scale=1.0">
      <title>Ather - Prem Motors (Jaipur) Pvt. Ltd.</title>
      <link rel="icon" href="images/Ather_ico.png" />
    
   <style>
    body {
      margin: 0;
      height: 100vh;
      display: flex;
      justify-content: center; /* center horizontally */
      align-items: center;     /* center vertically */
      background: #f0f2f5;
      font-family: Arial, sans-serif;
    }

    .container {
      display: flex;
      background: white;
      border-radius: 12px;
      box-shadow: 0 4px 12px rgba(0,0,0,0.2);
      overflow: hidden;
      width: 700px;
      max-width: 95%;
    }

    .left-panel, .right-panel {
      padding: 40px;
      flex: 1;
    }

    .left-panel {
      /*background: #3f51b5;*/
      color: white;
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;
    }

    .left-panel h2 {
      margin-bottom: 10px;
    }

    .right-panel h2 {
      margin-bottom: 20px;
      color: #333;
    }
    .right-panelTxtBox {
      width: 90%;
      padding: 10px;
      margin: 10px 0;
      border: 1px solid #ccc;
      border-radius: 6px;
    }

    .right-panelbt {
      width: 100%;
      padding: 12px;
      border: none;
      background: #3f51b5;
      color: white;
      font-size: 16px;
      border-radius: 6px;
      cursor: pointer;
    }

    .right-panel button:hover {
      background: #303f9f;
    }

    .dropdown-container {
      width: 250px;
    }

    select {
      width: 100%;
      padding: 12px;
      border: 1px solid #ccc;
      border-radius: 6px;
      background-color: #fff;
      font-size: 16px;
      appearance: none; /* remove default arrow */
      -webkit-appearance: none;
      -moz-appearance: none;
      background-image: url("data:image/svg+xml;utf8,<svg fill='gray' height='20' viewBox='0 0 24 24' width='20' xmlns='http://www.w3.org/2000/svg'><path d='M7 10l5 5 5-5z'/></svg>");
      background-repeat: no-repeat;
      background-position: right 12px center;
      background-size: 20px;
      cursor: pointer;
      transition: border-color 0.3s ease;
    }

    select:focus {
      border-color: #3f51b5;
      outline: none;
      box-shadow: 0 0 5px rgba(63, 81, 181, 0.5);
    }

    option {
      padding: 10px;
    }

  </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
  <div class="container">
    <!-- Left side -->
    <div class="left-panel">
     <%-- <h2>Welcome Back!</h2>
      <p>Please login to continue</p>--%>
        <img src="images/ather.png" alt="DD Prem P. Ltd." />
    </div>

    <!-- Right side -->
    <div class="right-panel">
        <img src="images/premmotors.png" width="120px" alt="Prem Motors" />
        <h2>Customer Receipts</h2>
      
        <asp:DropDownList ID="DrpSalePoint" runat="server" CssClass="dropdown-container"></asp:DropDownList>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="DrpSalePoint" Display="Dynamic" ErrorMessage="*" ForeColor="#FF0000" InitialValue="Select Location"></asp:RequiredFieldValidator>

       <asp:TextBox ID="txtUserName" runat="server" CssClass="right-panelTxtBox" placeholder="Enter Username"  required />
            <br />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="right-panelTxtBox" placeholder="Enter Password" required />
           <%-- <div class="checkbox">
                <asp:CheckBox ID="chkRememberMe" Text="Remember Me" runat="server" />
            </div>--%>
            <asp:Button ID="BtnSubmit" Text="Login" runat="server" CssClass ="right-panelbt" OnClick="BtnSubmit_Click" />
      
    </div>
  </div>
  </div>
  </form>
</body>
</html>
