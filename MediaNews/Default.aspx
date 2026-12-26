<%@ Page Title="Trang chủ" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="MediaNews._Default" %>
<%@ Register Src="~/NewsList.ascx" TagPrefix="news" TagName="List" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <% If Featured IsNot Nothing Then %>
        <section class="hero" aria-labelledby="hero-title">
            <img class="hero-image" src="<%: ResolveUrl(Featured.ImagePath) %>" alt="" />
            <div class="hero-content">
                <span class="eyebrow hero-label"><span class="live-dot"></span> TIÊU ĐIỂM</span>
                <h1 id="hero-title"><%: Featured.Title %></h1>
                <p><%: Featured.Summary %></p>
                <a class="hero-link" href="Article.aspx?id=<%: Featured.Id %>">Đọc bài viết <span aria-hidden="true">→</span></a>
            </div>
        </section>
        <% End If %>
        <div class="section-heading">
            <div><span class="section-kicker">BẢN TIN</span><h2>Tin mới nhất</h2></div>
            <asp:Panel ID="SearchPanel" runat="server" CssClass="search-box" DefaultButton="SearchButton">
                <asp:TextBox ID="SearchText" runat="server" MaxLength="100" placeholder="Tìm bài viết..." aria-label="Tìm bài viết" />
                <asp:Button ID="SearchButton" runat="server" Text="Tìm" OnClick="SearchButton_Click" />
            </asp:Panel>
        </div>
        <news:List ID="LatestNews" runat="server" />
    </main>
</asp:Content>
