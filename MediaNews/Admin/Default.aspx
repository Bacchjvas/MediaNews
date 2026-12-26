<%@ Page Title="Tổng quan quản trị" Language="VB" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="MediaNews.AdminDashboard" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-heading">
        <div><h1>Tổng quan</h1><p>Theo dõi nội dung trên MediaNews.</p></div>
        <a class="admin-button admin-primary" href="ArticleEdit.aspx">+ Thêm bài viết</a>
    </div>
    <div class="admin-stats">
        <div class="stat-box"><strong><%: ArticleCount %></strong><span>Bài viết</span></div>
        <div class="stat-box"><strong><%: CategoryCount %></strong><span>Chuyên mục</span></div>
    </div>
    <div class="section-heading"><h2>Bài viết gần đây</h2><a class="admin-button" href="Articles.aspx">Tất cả bài viết</a></div>
    <div class="admin-box">
        <asp:Repeater ID="RecentArticles" runat="server">
            <ItemTemplate>
                <div class="admin-row">
                    <div><h2><%#: Eval("Title") %></h2><p><%#: Eval("Category") %> · <%#: Eval("DateText") %></p></div>
                    <a class="admin-button admin-secondary" href="ArticleEdit.aspx?id=<%#: Eval("Id") %>">Sửa</a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Literal ID="EmptyText" runat="server" Mode="Encode" />
    </div>
</asp:Content>
