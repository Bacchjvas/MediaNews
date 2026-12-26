<%@ Page Title="Quản lý chuyên mục" Language="VB" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.vb" Inherits="MediaNews.AdminCategories" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-heading"><div><h1>Chuyên mục</h1><p>Thêm hoặc đổi tên chuyên mục của MediaNews.</p></div></div>
    <div class="admin-success"><asp:Literal ID="Notice" runat="server" Mode="Encode" /></div>
    <div class="admin-box admin-form">
        <h2><%: FormTitle %></h2>
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="NameInput" Text="Tên chuyên mục" />
            <asp:TextBox ID="NameInput" runat="server" MaxLength="80" />
        </div>
        <div class="admin-message" role="alert"><asp:Literal ID="ErrorText" runat="server" Mode="Encode" /></div>
        <div class="admin-actions">
            <asp:Button ID="SaveButton" runat="server" Text="Lưu chuyên mục" CssClass="admin-submit admin-primary" OnClick="SaveButton_Click" />
            <a class="admin-button admin-secondary" href="Categories.aspx">Thêm mới / Hủy</a>
        </div>
    </div>
    <div class="admin-box">
        <h2>Danh sách chuyên mục</h2>
        <asp:Repeater ID="CategoryRows" runat="server">
            <ItemTemplate>
                <div class="admin-row">
                    <div><h2><%#: Eval("Name") %></h2><p>Mã: <%#: Eval("CategoryKey") %></p></div>
                    <a class="admin-button admin-secondary" href="Categories.aspx?id=<%#: Eval("Id") %>">Sửa</a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Literal ID="EmptyText" runat="server" Mode="Encode" />
    </div>
</asp:Content>
