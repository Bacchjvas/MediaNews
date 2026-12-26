<%@ Page Title="Xác nhận xóa bài" Language="VB" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ArticleDelete.aspx.vb" Inherits="MediaNews.AdminArticleDelete" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-heading"><h1>Xác nhận xóa bài</h1></div>
    <asp:Panel ID="ConfirmPanel" runat="server" CssClass="admin-box admin-form" Visible="false">
        <p>Bạn có muốn xóa bài <strong><%: Article.Title %></strong>?</p>
        <p class="admin-hint">Bài viết sẽ bị xóa khỏi danh sách MediaNews.</p>
        <div class="admin-actions">
            <asp:Button ID="DeleteButton" runat="server" Text="Xác nhận xóa" CssClass="admin-submit admin-danger" OnClick="DeleteButton_Click" />
            <a class="admin-button admin-secondary" href="Articles.aspx">Hủy</a>
        </div>
    </asp:Panel>
    <div class="admin-message"><asp:Literal ID="ErrorText" runat="server" Mode="Encode" /></div>
    <p><a class="back-link" href="Articles.aspx">← Về danh sách bài viết</a></p>
</asp:Content>
