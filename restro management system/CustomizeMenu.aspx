<%@ Page Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true"
    CodeBehind="CustomizeMenu.aspx.cs" Inherits="restro_management_system.CustomizeMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
.cardContainer {
    display: flex;
    gap: 20px;
    justify-content: center;
    flex-wrap: wrap;
}

.menuCard {
    width: 260px;
    border: 1px solid #ccc;
    border-radius: 10px;
    padding: 15px;
    background: #fff;
    box-shadow: 2px 2px 8px rgba(0,0,0,0.2);
    text-align: center;
}
</style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<h2 class="text-center">Customize Menu</h2>

<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false"
    CssClass="table table-bordered" DataKeyNames="menu_id"
    OnRowCommand="GridView1_RowCommand" OnRowDataBound="GridView1_RowDataBound">

    <Columns>

        <asp:TemplateField HeaderText="Image">
            <ItemTemplate>
                <asp:Image ID="imgItem" runat="server"
                    ImageUrl='<%# ResolveUrl(Eval("image_url").ToString()) %>'
                    Width="80" Height="80" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="name" HeaderText="Item Name" />
        <asp:BoundField DataField="price" HeaderText="Price (₹)" DataFormatString="₹ {0}" />
        <asp:BoundField DataField="description" HeaderText="Description" />
        <asp:BoundField DataField="priority" HeaderText="Priority" />

        <asp:TemplateField HeaderText="Available">
            <ItemTemplate>
                <asp:CheckBox ID="chkAvailable" runat="server"
                    Checked='<%# Convert.ToBoolean(Eval("is_available")) %>'
                    AutoPostBack="true"
                    OnCheckedChanged="chkAvailable_CheckedChanged" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                <asp:Button ID="btnEdit" runat="server" Text="Edit ✏"
                    CssClass="btn btn-dark" CommandName="EditMenu"
                    CommandArgument='<%# Eval("menu_id") %>' />

                <asp:Button ID="btnDelete" runat="server" Text="Delete 🗑"
                    CssClass="btn btn-danger" CommandName="DeleteMenu"
                    CommandArgument='<%# Eval("menu_id") %>' />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>

<br />

<div class="text-center">
    <asp:Button ID="btnNewItem" runat="server" Text="Add New Item ➕"
        CssClass="btn btn-info" OnClick="btnNewItem_Click" />
</div>

<br />

<asp:Panel ID="pnlForm" runat="server" Visible="false">
    <div class="card p-4" style="width:50%; margin:auto;">

      
        <div class="mb-3 text-center">
            <asp:Image ID="imgPreview" runat="server" Width="180px" Height="120px"
                Style="border:2px solid #00bfff; border-radius:8px; object-fit:cover; display:none;" />
        </div>

        <h4 class="text-center">Add / Edit Menu Item</h4>
        <asp:HiddenField ID="hfMenuID" runat="server" />

       <div class="mb-2">
    <label>Item Name</label>
    <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
    <asp:Label ID="lblNameError" runat="server" ForeColor="Red"></asp:Label>
</div>
        <<div class="mb-2">
    <label>Price</label>
    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control"></asp:TextBox>
    <asp:Label ID="lblPriceError" runat="server" ForeColor="Red"></asp:Label>
</div>


        <div class="mb-2">
    <label>Description</label>
    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
    <asp:Label ID="lblDescError" runat="server" ForeColor="Red"></asp:Label>
</div>


     <div class="mb-2">
    <label>Priority</label>
    <asp:TextBox ID="txtPriority" runat="server" CssClass="form-control"></asp:TextBox>
    <asp:Label ID="lblPriorityError" runat="server" ForeColor="Red"></asp:Label>
</div>


      
        <div class="mb-2">
            <label>Image URL</label>
            <asp:TextBox ID="txtImageURL" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

     <div class="mb-2">
    <label>Or Upload Image</label>
    <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" />
    <asp:Label ID="lblImageError" runat="server" ForeColor="Red"></asp:Label>
</div>


        <div class="text-center">
            <asp:CheckBox ID="chkIsAvailable" runat="server" /> Available
        </div>

        <div class="text-center mt-3">
            <asp:Label ID="lblError" runat="server" CssClass="text-danger"></asp:Label>
            <br />
            <asp:Button ID="btnSave" runat="server" Text="Save ✅" CssClass="btn btn-success"
                OnClick="btnSave_Click"></asp:Button>
        </div>

    </div>
</asp:Panel>


<script type="text/javascript">
    
    function previewFile(input, previewId) {
        var file = input.files[0];
        if (file) {
            var reader = new FileReader();
            reader.onload = function (e) {
                var img = document.getElementById(previewId);
                img.src = e.target.result;
                img.style.display = 'block';
            }
            reader.readAsDataURL(file);
        }
    }

    
    document.addEventListener("DOMContentLoaded", function () {
        var fu = document.getElementById('<%= fuImage.ClientID %>');
        fu.addEventListener('change', function () {
            previewFile(this, '<%= imgPreview.ClientID %>');
        });

     
        var txtUrl = document.getElementById('<%= txtImageURL.ClientID %>');
        txtUrl.addEventListener('input', function () {
            var url = this.value;
            var img = document.getElementById('<%= imgPreview.ClientID %>');
            if (url) {
                img.src = url;
                img.style.display = 'block';
            } else {
                img.style.display = 'none';
            }
        });
    });
</script>

</asp:Content>

