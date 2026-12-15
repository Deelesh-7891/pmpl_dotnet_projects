<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NewPage.aspx.cs" Inherits="NewPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ather - Prem Motors (Jaipur) Pvt. Ltd.</title>

    <!-- ✅ Bootstrap 5 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <style>
        body {
            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            font-family: 'Segoe UI', sans-serif;
        }

        .login-card {
            background: rgba(255, 255, 255, 0.9);
            backdrop-filter: blur(10px);
            border-radius: 20px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
            padding: 40px 50px;
            max-width: 420px;
            width: 100%;
            text-align: center;
        }

        .brand-logo img {
            width: 90px;
            margin-bottom: 15px;
        }

        .company-logo img {
            width: 120px;
            margin-bottom: 25px;
        }

        .form-control {
            border-radius: 10px;
            padding: 10px 15px;
        }

        .btn-login {
            border-radius: 10px;
            padding: 10px;
            background: #334ac0;
            color: white;
            font-weight: 600;
            transition: all 0.3s;
        }

        .btn-login:hover {
            background: #2539a3;
        }

        h4 {
            font-weight: 700;
            color: #333;
        }

        .footer-text {
            margin-top: 15px;
            font-size: 0.85rem;
            color: #555;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <div class="company-logo">
                <img src="https://upload.wikimedia.org/wikipedia/commons/7/7b/Prem_Motors_logo.png" alt="Prem Motors" />
            </div>

            <div class="brand-logo">
                <img src="https://upload.wikimedia.org/wikipedia/commons/3/3b/Ather_Energy_Logo.png" alt="Ather Logo" />
            </div>

            <h4>Customer Receipts</h4>
            <hr />

            <!-- Dropdown -->
            <div class="mb-3">
                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-select" />
            </div>

            <!-- Username -->
            <div class="mb-3">
                <asp:TextBox ID="txtUser" runat="server" CssClass="form-control" Placeholder="Username"></asp:TextBox>
            </div>

            <!-- Password -->
            <div class="mb-4">
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" Placeholder="Password"></asp:TextBox>
            </div>

            <!-- Button -->
            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-login w-100" />

            <div class="footer-text">© Prem Motors Jaipur | Powered by Ather</div>
        </div>
    </form>
</body>
</html>
