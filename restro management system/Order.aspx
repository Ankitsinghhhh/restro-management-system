<%@ Page Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true"
    CodeBehind="Order.aspx.cs" Inherits="restro_management_system.Order" %>

<asp:Content ID="MainBody" ContentPlaceHolderID="MainContent" runat="server">

<style>
body {
    background:#0d1b2a;
    color:white;
   
}

</style>

<div class="container my-4">

  
    <div class="d-flex align-items-center mb-4">
        <asp:TextBox ID="txtOrderID" runat="server" Placeholder="Enter Order ID"
            CssClass="form-control bg-dark text-white" style="max-width:250px;"></asp:TextBox>

        <asp:Button ID="btnCheck" runat="server" Text="Check Status" OnClick="btnCheck_Click"
            CssClass="btn btn-info ms-2"/>
    </div>


    <div class="status-box">

        <div class="mb-3">
            <span class="fs-6">Order ID:</span>
            <asp:Label ID="lblOrderId" runat="server" Text="-" CssClass="ms-2 text-info fs-5"></asp:Label>
        </div>

        <div class="mb-3">
            <span class="fs-6">Current Status:</span>
            <asp:Label ID="lblOrderStatus" runat="server" Text="-" CssClass="badge bg-warning text-dark ms-2 fs-6"></asp:Label>
        </div>

        <div class="mb-2">
            <span>Order Date:</span>
            <asp:Label ID="lblOrderDate" runat="server" Text="-" CssClass="text-light"></asp:Label>
        </div>

        <div class="mb-2">
            <span>Total Amount:</span> ₹
            <asp:Label ID="lblTotalAmount" runat="server" Text="-" CssClass="text-light"></asp:Label>
        </div>

        <div class="mb-2">
            <span>Payment Method:</span>
            <asp:Label ID="lblPaymentMethod" runat="server" Text="-" CssClass="text-light"></asp:Label>
        </div>

        <div class="mb-2">
            <span>Items:</span>
            <asp:Label ID="lblItems" runat="server" Text="-" CssClass="text-light fs-6"></asp:Label>
        </div>

        <div class="fw-bold">
            <span>Remaining Time:</span>
            <asp:Label ID="lblRemaining" runat="server" Text="-" CssClass="text-warning"></asp:Label>
        </div>

    </div>

    
    <asp:GridView ID="GridOrders" runat="server" CssClass="d-none"
        AutoGenerateColumns="true"></asp:GridView>

</div>

</asp:Content>