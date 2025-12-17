<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="restro_management_system.Login" %>

<!DOCTYPE html>
<html>
<head>
<title>Admin Login</title>
   
<style>
    .login-box {
        width: 350px;
        margin: 80px auto;
        padding: 25px;
        background:white;
        border-radius: 6px;
        box-shadow: 0 0 10px #ccc;
        text-align: center;
        font-family:Poppins;
    }

    .txtbox {
        width: 90%;
        padding: 8px;
        margin-bottom: 12px;
        border-radius: 4px;
        border: 1px solid #999;
    }

    .btn {
        background:#00bfff;
        color:black;
        border:none;
        padding:8px 14px;
        border-radius:5px;
        font-weight:bold;
        cursor:pointer;
    }
    .btn:hover {
        background:#009acd;
        transform: translateY(-2px);
    }
</style>
</head>
<body style="background:#0d1b2a;">

<form runat="server">
    <div class="login-box">
        <h3>Admin Login</h3>

        <asp:TextBox ID="txtUsername" runat="server" CssClass="txtbox"
            placeholder="Username"></asp:TextBox>

        <asp:TextBox ID="txtPassword" runat="server" CssClass="txtbox"
            TextMode="Password" placeholder="Password"></asp:TextBox>

        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
        <br />

        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn"
            OnClick="btnLogin_Click" />

    </div>
</form>
</body>
</html>
