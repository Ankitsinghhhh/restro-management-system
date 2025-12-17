<%@ Page Title="" Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="restro_management_system.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <style>
        body { background-color: #0d1b2a; color: #fff; }
        .cart-table th, .cart-table td { text-align: center; }
        .total-label { font-size: 1.2rem; font-weight: bold; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-4">
        <h2 class="text-center fw-bold">🛒 Your Cart</h2>

        <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered cart-table"
                      DataKeyNames="CartID">
            <Columns>
                <asp:BoundField DataField="Item" HeaderText="Item" />
                <asp:BoundField DataField="Price" HeaderText="Price (₹)" DataFormatString="{0:N2}" />

                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <div class="d-flex justify-content-center align-items-center">
                            <asp:Button ID="btnMinus" runat="server" Text="-" CssClass="btn btn-sm btn-secondary me-1"
                                        CommandArgument='<%# Eval("CartID") %>' OnClick="DecreaseQuantity_Click" />
                            <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Quantity") %>' CssClass="mx-1" Width="30px" />
                            <asp:Button ID="btnPlus" runat="server" Text="+" CssClass="btn btn-sm btn-secondary ms-1"
                                        CommandArgument='<%# Eval("CartID") %>' OnClick="IncreaseQuantity_Click" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="Total" HeaderText="Total (₹)" DataFormatString="{0:N2}" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:Button ID="btnRemove" runat="server" Text="Remove ❌" CssClass="btn btn-sm btn-danger"
                                    CommandArgument='<%# Eval("CartID") %>' OnClick="RemoveItem_Click" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <div class="mt-3 text-end">
            <span class="total-label">Total: ₹<asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></span>
        </div>

        <asp:Button ID="btnProceedPay" runat="server" CssClass="btn btn-warning mt-3 float-end"
                    Text="Proceed to Pay 💰" OnClick="btnProceedPay_Click" />
    </div>
</asp:Content>
