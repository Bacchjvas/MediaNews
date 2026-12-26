<%@ Page Title="Chi tiết bài viết" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Article.aspx.vb" Inherits="MediaNews._Article" %>
<%@ Register Src="~/NewsList.ascx" TagPrefix="news" TagName="List" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <asp:Panel ID="ArticleContent" runat="server" Visible="false">
            <article class="article-view">
                <a class="back-link" href="<%: ResolveUrl("~/Default.aspx") %>">← Trở về trang chủ</a>
                <div class="card-meta">
                    <a class="category" href="<%: ResolveUrl("~/Category.aspx?key=" & Article.CategoryKey) %>"><%: Article.Category %></a>
                    <span class="meta-divider"></span><time datetime="<%: Article.Published.ToString("yyyy-MM-dd") %>"><%: Article.DateText %></time>
                </div>
                <h1><%: Article.Title %></h1>
                <p class="article-lead"><%: Article.Summary %></p>
                <img class="article-image" src="<%: ResolveUrl(Article.ImagePath) %>" alt="Minh họa bài viết" />
                <p class="article-body"><%: Article.Body %></p>
            </article>
            <section class="related-news" aria-labelledby="related-title">
                <div class="section-heading"><h2 id="related-title">Tin liên quan</h2></div>
                <news:List ID="RelatedNews" runat="server" />
            </section>
        </asp:Panel>
        <asp:Panel ID="MissingPanel" runat="server" Visible="false" CssClass="empty-state">
            <h1>Không tìm thấy bài viết</h1>
            <a href="<%: ResolveUrl("~/Default.aspx") %>">Trở về trang chủ</a>
        </asp:Panel>
    </main>
</asp:Content>
