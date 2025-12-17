<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="MenuHistory.aspx.cs" Inherits="restro_management_system.MenuHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="text-center text-dark mb-4">📜 Menu Changes History</h2>

 <div class="mb-3" style="overflow-x:auto;">
    <label for="txtFromDate">From:</label>
    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control" 
                 style="display:inline-block; width:150px;"></asp:TextBox>

    <label for="txtToDate" style="margin-left:10px;">To:</label>
    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control" 
                 style="display:inline-block; width:150px;"></asp:TextBox>

    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-dark" 
                OnClick="btnFilter_Click" style="margin-left:10px;" />
    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" 
                OnClick="btnClear_Click" style="margin-left:5px;" />
</div>

<div style="overflow-x:auto; width:100%; border:1px solid #ccc; padding:5px;">
    <asp:GridView ID="gridHistory" runat="server" AutoGenerateColumns="false"
        GridLines="Both" BorderStyle="None" CellPadding="5" CssClass="table table-bordered">
        <HeaderStyle Font-Bold="True" BackColor="#f2f2f2" />
        <RowStyle BackColor="#fff" />

        <Columns>
            <asp:BoundField DataField="history_id" HeaderText="ID" />
            <asp:BoundField DataField="menu_id" HeaderText="Menu ID" />
            <asp:BoundField DataField="name" HeaderText="Item Name" />
            <asp:BoundField DataField="old_price" HeaderText="Old Price (₹)" />
            <asp:BoundField DataField="new_price" HeaderText="New Price (₹)" />
            <asp:BoundField DataField="description" HeaderText="Description" />
            <asp:BoundField DataField="image_url" HeaderText="Image Path/URL" />
            <asp:BoundField DataField="action_type" HeaderText="Action" />
            <asp:BoundField DataField="changed_on" HeaderText="Changed On" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
            <asp:BoundField DataField="changed_by" HeaderText="Changed By" />
        </Columns>
    </asp:GridView>
</div>
</asp:Content>
