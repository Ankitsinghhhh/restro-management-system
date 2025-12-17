<%@ Page Title="Menu" Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="restro_management_system.Menu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
<style>
body {
    margin: 0;
    padding: 0;
    background-color: #0d1b2a;
    font-family: Poppins, sans-serif;
}

.menu-container {
    max-width: 1000px; 
    margin: 40px auto;
    padding: 0 15px;
}

.menu-heading {
    margin-bottom: 25px;
    text-align: center;
    font-size: 2rem;
    font-weight: bold;
    color: white;
}

.menu-row {
    display: flex;
    flex-wrap: wrap;
    gap: 20px; 
    justify-content: center;
}


.menu-card {
    background: #ffffff;
    border-radius: 12px;
    padding: 15px;
    flex: 0 0 calc(33.33% - 20px); 
    display: flex;
    flex-direction: column;
    align-items: center;
    transition: 0.3s;
    box-sizing: border-box;
}

.menu-card:hover {
    transform: translateY(-3px);
    box-shadow: 0 5px 15px rgba(0,0,0,0.2);
}

.menu-img-container {
    width: 100%;
    height: 180px;
    margin-bottom: 10px;
}

.menu-img {
    width: 100%;
    height: 100%;
    border-radius: 12px;
    object-fit: cover;
}

.menu-img.blurred {
    filter: blur(4px) grayscale(70%);
    opacity: 0.5;
}

.menu-details {
    text-align: center;
}

.price {
    color: #007b00;
    font-size: 1.2rem;
    font-weight: bold;
    margin-top: 8px;
}

.btn-add-cart {
    margin-top: 12px;
    width: auto;
    padding: 8px 14px;
    font-size: 14px;
    border-radius: 30px;
}


@media screen and (max-width: 900px) {
    .menu-card {
        flex: 0 0 calc(50% - 20px); /* 2 cards per row */
    }
}

@media screen and (max-width: 600px) {
    .menu-card {
        flex: 0 0 100%; /* 1 card per row */
    }
}

</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="menu-container">

    <div class="menu-heading">🍽 Restaurant Menu</div>

    <div class="menu-row">
        <asp:Repeater ID="rptMenu" runat="server" OnItemCommand="rptMenu_ItemCommand">
        <ItemTemplate>
            <div class="menu-card">

                <div class="menu-img-container">
                  <img src='<%# string.IsNullOrEmpty(Eval("image_url")?.ToString()) 
            ? ResolveUrl("~/MenuImages/default.jpg") 
            : ResolveUrl(Eval("image_url").ToString()) %>'
     class='<%# "menu-img " + (Convert.ToBoolean(Eval("is_available")) ? "" : "blurred") %>' />
                </div>

                <div class="menu-details">
                    <h5><%# Eval("name") %></h5>
                    <p><%# string.IsNullOrEmpty(Eval("description").ToString()) ? "No description available" : Eval("description") %></p>

                    <div>
                        <%# Convert.ToBoolean(Eval("is_available")) ?
                        "<span class='badge bg-success'>✅ Available</span>" :
                        "<span class='badge bg-danger'>❌ Not Available</span>" %>
                    </div>

                    <div class="price">₹ <%# Eval("price") %></div>

                    <asp:Button runat="server" Text="Add to Cart 🛒"
                        CssClass="btn btn-success btn-add-cart"
                        CommandName="AddToCart"
                        CommandArgument='<%# Eval("name") + "|" + Eval("price") %>'
                        Enabled='<%# Convert.ToBoolean(Eval("is_available")) %>' />
                </div>

            </div>
        </ItemTemplate>
        </asp:Repeater>
    </div>

</div>
</asp:Content>