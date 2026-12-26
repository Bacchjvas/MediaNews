<%@ Page Title="Soạn bài viết" Language="VB" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ArticleEdit.aspx.vb" Inherits="MediaNews.AdminArticleEdit" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-heading"><div><h1><%: EditorTitle %></h1><p>Nhập thông tin bài viết và lưu vào MediaNews.</p></div></div>
    <div class="admin-message" role="alert"><asp:Literal ID="ErrorText" runat="server" Mode="Encode" /></div>
    <asp:Panel ID="EditorPanel" runat="server" CssClass="admin-box admin-form">
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="TitleInput" Text="Tiêu đề" />
            <asp:TextBox ID="TitleInput" runat="server" MaxLength="250" />
        </div>
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="SummaryInput" Text="Tóm tắt" />
            <asp:TextBox ID="SummaryInput" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" />
        </div>
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="BodyInput" Text="Nội dung" />
            <asp:TextBox ID="BodyInput" runat="server" TextMode="MultiLine" Rows="10" />
        </div>
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="CategoryInput" Text="Chuyên mục" />
            <asp:DropDownList ID="CategoryInput" runat="server" />
        </div>
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="ImageInput" Text="Đường dẫn ảnh" />
            <asp:TextBox ID="ImageInput" runat="server" MaxLength="300" />
            <small class="admin-hint">Ví dụ ~/Content/Images/city.svg. Đặt ảnh mới trong thư mục Content/Images của dự án.</small>
        </div>
        <div class="admin-field">
            <asp:Label runat="server" AssociatedControlID="DateInput" Text="Ngày đăng" />
            <asp:TextBox ID="DateInput" runat="server" TextMode="Date" />
        </div>
        <div class="admin-actions">
            <asp:Button ID="SaveButton" runat="server" Text="Lưu bài viết" CssClass="admin-submit admin-primary" OnClick="SaveButton_Click" />
            <a class="admin-button admin-secondary" href="Articles.aspx">Hủy</a>
        </div>
    </asp:Panel>
    <p><a class="back-link" href="Articles.aspx">← Về danh sách bài viết</a></p>
</asp:Content>
