<%@ Page Title="Payment" Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="restro_management_system.Payment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <style>
        body { background-color: #0d1b2a; color: #fff; }
        .cart-table th, .cart-table td { text-align: center; }
        .total-label { font-size: 1.2rem; font-weight: bold; }
        .card { border-radius: 15px; backdrop-filter: blur(15px); box-shadow: 0 0 20px rgba(0,191,255,0.5); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-4">
        <h2 class="text-center fw-bold">💳 Payment Page</h2>

        <asp:GridView ID="gvPayment" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered cart-table">
            <Columns>
                <asp:BoundField DataField="Item" HeaderText="Item" />
                <asp:BoundField DataField="Price" HeaderText="Price (₹)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Total" HeaderText="Total (₹)" DataFormatString="{0:N2}" />
            </Columns>
        </asp:GridView>

        <div class="mt-3 text-end">
            <span class="total-label">Total: ₹<asp:Label ID="lblTotalPayment" runat="server" Text="0"></asp:Label></span>
        </div>

        <div class="card p-4 mt-4 mx-auto" style="max-width:500px;">
            <h5>Select Payment Method:</h5>
            <asp:RadioButtonList ID="rblPayment" runat="server" CssClass="d-flex flex-column mb-3">
                <asp:ListItem Text="Cash " Value="Cash" />
                <asp:ListItem Text="Online / UPI" Value="Online" />
            </asp:RadioButtonList>

           <asp:Button ID="btnConfirmPay" runat="server" 
    CssClass="btn btn-success w-100"
    Text="Confirm & Pay ✅"
    OnClientClick="return confirm('Are you sure you want to confirm the payment?');"
    OnClick="btnConfirmPay_Click" />
        </div>
    </div>
</asp:Content>