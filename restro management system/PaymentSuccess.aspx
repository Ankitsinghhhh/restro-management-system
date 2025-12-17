<%@ Page Title="" Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true" CodeBehind="PaymentSuccess.aspx.cs" Inherits="restro_management_system.PaymentSuccess" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <style>
        body { background-color:#0d1b2a; color:#fff; text-align:center; padding-top:50px; }
        .success-card { max-width:400px; margin:auto; padding:30px; background:rgba(0,0,0,0.6); border-radius:15px; box-shadow:0 0 20px rgba(0,191,255,0.5); }
        
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="success-card">
        <h2>✅ Payment Successful!</h2>
        <p>Your Order has been placed successfully.</p>
        <p>Order ID: <asp:Label ID="lblOrderID" runat="server" Text=""></asp:Label></p>
        <asp:HyperLink ID="hlCheckOrder" runat="server" CssClass="btn btn-info" NavigateUrl="Order.aspx">Check Order Status</asp:HyperLink>
          <asp:Button ID="btnDownloadBill" runat="server" CssClass="btn btn-success" Text="Download Bill / Receipt" OnClick="btnDownloadBill_Click" />
    </div>
   
</asp:Content>