<%@ Page Title="Danh sách bài viết" Language="VB" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Articles.aspx.vb" Inherits="MediaNews.AdminArticles" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-heading">
        <div><h1>Bài viết</h1><p>Quản lý danh sách bài đăng.</p></div>
        <a class="admin-button admin-primary" href="ArticleEdit.aspx">+ Thêm bài viết</a>
    </div>
    <asp:Panel ID="SearchPanel" runat="server" CssClass="admin-search" DefaultButton="SearchButton">
        <asp:TextBox ID="SearchText" runat="server" MaxLength="100" placeholder="Tìm bài viết..." aria-label="Tìm bài viết" />
        <asp:Button ID="SearchButton" runat="server" Text="Tìm" CssClass="admin-submit" OnClick="SearchButton_Click" />
        <a class="admin-button admin-secondary" href="Articles.aspx">Xem tất cả</a>
    </asp:Panel>
    <div class="admin-success"><asp:Literal ID="Notice" runat="server" Mode="Encode" /></div>
    <div class="admin-box">
        <asp:Repeater ID="ArticleRows" runat="server">
            <ItemTemplate>
                <div class="admin-row">
                    <div>
                        <h2><a href="<%#: ResolveUrl("~/Article.aspx?id=" & Eval("Id").ToString()) %>"><%#: Eval("Title") %></a></h2>
                        <p><%#: Eval("Category") %> · <%#: Eval("DateText") %></p>
                    </div>
                    <div class="admin-actions">
                        <a class="admin-button admin-secondary" href="ArticleEdit.aspx?id=<%#: Eval("Id") %>">Sửa</a>
                        <a class="admin-button admin-danger" href="ArticleDelete.aspx?id=<%#: Eval("Id") %>">Xóa</a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Literal ID="EmptyText" runat="server" Mode="Encode" />
    </div>
</asp:Content>
