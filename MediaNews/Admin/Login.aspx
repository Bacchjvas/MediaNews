<%@ Page Title="Đăng nhập quản trị" Language="VB" MasterPageFile="~/Site.Master" Inherits="System.Web.UI.Page" %>

<script runat="server">
    Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim account As String = txtAccount.Text.Trim()
        Dim password As String = txtPassword.Text

        If account = "admin" AndAlso password = "123" Then
            Session("AdminUser") = account
            Session("AdminRole") = "Admin"
            Response.Redirect("~/Admin/Default.aspx", False)
            Context.ApplicationInstance.CompleteRequest()
        Else
            lblMessage.Text = "Sai tài khoản hoặc mật khẩu."
        End If
    End Sub
</script>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="login-page">
        <section class="login-card" aria-labelledby="login-title">
            <div class="brand login-brand" aria-label="MediaNews">
                <span class="brand-mark" aria-hidden="true"><i></i><i></i><i></i></span>
                <span>Media<span class="brand-accent">News</span></span>
            </div>
            <h1 id="login-title">Đăng nhập quản trị</h1>
            <p class="login-intro">Giao diện dành cho quản trị viên MediaNews.</p>
            <div class="login-field">
                <label for="<%= txtAccount.ClientID %>">Tài khoản</label>
                <asp:TextBox ID="txtAccount" runat="server" CssClass="form-control" placeholder="Nhập tài khoản" />
            </div>
            <div class="login-field">
                <label for="<%= txtPassword.ClientID %>">Mật khẩu</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Nhập mật khẩu" />
            </div>
            <asp:Button ID="btnLogin" runat="server" CssClass="login-submit" Text="Đăng nhập" OnClick="btnLogin_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="login-note"  />
            <a class="login-back" runat="server" href="~/Default.aspx">← Quay về trang chủ</a>
        </section>
    </main>
</asp:Content>