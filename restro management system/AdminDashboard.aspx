<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="restro_management_system.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3>Order Summary (Today)</h3>
<div style="display:flex; gap:20px; margin-bottom:20px;">

    <div style="background:#1b263b; padding:15px; border-radius:10px; color:white; width:200px; text-align:center;">
        <p>⏳ Pending Orders</p>
        <h2><asp:Label ID="lblPending" runat="server">0</asp:Label></h2>
    </div>

    <div style="background:#1b263b; padding:15px; border-radius:10px; color:white; width:200px; text-align:center;">
        <p>✅ Completed Orders</p>
        <h2><asp:Label ID="lblCompleted" runat="server">0</asp:Label></h2>
    </div>

    <div style="background:#1b263b; padding:15px; border-radius:10px; color:white; width:200px; text-align:center;">
        <p>❌ Cancelled Orders</p>
        <h2><asp:Label ID="lblCancelled" runat="server">0</asp:Label></h2>
    </div>
<div class="d-flex gap-3">

    
    <div style="background:#1b263b; padding:15px; border-radius:10px; color:white; width:200px; text-align:center;">
        <p class="mb-1">💰 Revenue (Today)</p>
        <h3 class="fw-bold"><asp:Label ID="lblRevenueToday" runat="server">₹0</asp:Label></h3>
    </div>

    
    <div style="background:#1b263b; padding:15px; border-radius:10px; color:white; width:200px; text-align:center; border:1px solid #00bfff;">
        <p class="mb-1">💰 Revenue (Total)</p>
        <h3 class="fw-bold"><asp:Label ID="lblRevenueTotal" runat="server">₹0</asp:Label></h3>
    </div>

</div>

</div>


    <h3>Manage Orders</h3>
    <asp:Button ID="btnAll" runat="server" Text="All Orders" CssClass="btn btn-primary" OnClick="btnAll_Click"/>
    <asp:Button ID="btnToday" runat="server" Text="Today’s Orders" CssClass="btn btn-success" OnClick="btnToday_Click"/>
    <br/><br/>

    <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false"
        OnRowCommand="gvOrders_RowCommand" OnRowDataBound="gvOrders_RowDataBound">
        <Columns>
            <asp:BoundField DataField="OrderID" HeaderText="Order ID" />
            <asp:BoundField DataField="OrderDate" HeaderText="Order Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="{0:C}" />
            <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
            <asp:BoundField DataField="OrderStatus" HeaderText="Order Status" />
            <asp:BoundField DataField="Items" HeaderText="Items" />
            
            <asp:TemplateField HeaderText="Timer">
                <ItemTemplate>
                    <asp:Label ID="lblTimer" runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>


        <asp:TemplateField HeaderText="Actions">
   <ItemTemplate>

  

    <asp:Button ID="btnComplete" runat="server" Text="Complete" CssClass="btn btn-success"
    CommandName="CompleteOrder"
    CommandArgument='<%# Eval("OrderID") %>'
    Enabled='<%# Eval("OrderStatus") != null && 
        !Eval("OrderStatus").ToString().Equals("Completed", StringComparison.OrdinalIgnoreCase) &&
        !Eval("OrderStatus").ToString().Equals("Cancelled", StringComparison.OrdinalIgnoreCase) %>' />

<asp:Button ID="btnCancel" runat="server" Text="Cancel ❌" CssClass="btn btn-danger"
    CommandName="CancelOrder"
    CommandArgument='<%# Eval("OrderID") %>'
    Visible='<%# Eval("OrderStatus") != null && 
        !Eval("OrderStatus").ToString().Equals("Completed", StringComparison.OrdinalIgnoreCase) &&
        !Eval("OrderStatus").ToString().Equals("Cancelled", StringComparison.OrdinalIgnoreCase) %>' />

<%--  </ItemTemplate>
</asp:TemplateField>

        </Columns>
    </asp:GridView>--%>



         </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>
    </asp:Content>
