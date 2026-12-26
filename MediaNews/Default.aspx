<%@ Page Title="Trang chủ" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="MediaNews._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <asp:Panel ID="HomePanel" runat="server">
            <section class="hero" aria-labelledby="hero-title">
                <div class="hero-content">
                    <span class="eyebrow hero-label"><span class="live-dot"></span> TIÊU ĐIỂM</span>
                    <h1 id="hero-title"><%: Featured.Title %></h1>
                    <p><%: Featured.Summary %></p>
                    <a class="hero-link" href="Default.aspx?id=<%: Featured.Id %>">Đọc bài viết <span aria-hidden="true">→</span></a>
                </div>
            </section>
            <div class="section-heading">
                <div><span class="section-kicker">BẢN TIN</span><h2><%: SectionTitle %></h2></div>
                <asp:Panel ID="SearchPanel" runat="server" CssClass="search-box" DefaultButton="SearchButton">
                    <asp:TextBox ID="SearchText" runat="server" MaxLength="100" placeholder="Tìm bài viết..." aria-label="Tìm bài viết" />
                    <asp:Button ID="SearchButton" runat="server" Text="Tìm" OnClick="SearchButton_Click" />
                </asp:Panel>
            </div>
            <asp:Repeater ID="NewsRepeater" runat="server">
                <HeaderTemplate><div class="news-grid"></HeaderTemplate>
                <ItemTemplate>
                    <article class="news-card">
                        <a class="card-image" href="Default.aspx?id=<%#: Eval("Id") %>" tabindex="-1" aria-hidden="true">
                            <img src="<%#: ResolveUrl(CStr(Eval("ImagePath"))) %>" alt="" />
                        </a>
                        <div class="card-body">
                            <div class="card-meta"><span class="category"><%#: Eval("Category") %></span><span class="meta-divider"></span><time><%#: Eval("DateText") %></time></div>
                            <h3><a href="Default.aspx?id=<%#: Eval("Id") %>"><%#: Eval("Title") %></a></h3>
                            <p><%#: Eval("Summary") %></p>
                        </div>
                    </article>
                </ItemTemplate>
                <FooterTemplate></div></FooterTemplate>
            </asp:Repeater>
            <asp:Panel ID="EmptyPanel" runat="server" Visible="false" CssClass="empty-state">
                Không tìm thấy bài viết phù hợp. <a href="Default.aspx">Xem tất cả tin</a>
            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="ArticlePanel" runat="server" Visible="false" CssClass="article-view">
            <a class="back-link" href="Default.aspx">← Trở về trang chủ</a>
            <div class="card-meta"><span class="category"><%: SelectedArticle.Category %></span><span class="meta-divider"></span><time><%: SelectedArticle.DateText %></time></div>
            <h1><%: SelectedArticle.Title %></h1>
            <p class="article-lead"><%: SelectedArticle.Summary %></p>
            <img class="article-image" src="<%: ResolveUrl(SelectedArticle.ImagePath) %>" alt="Minh họa bài viết" />
            <p><%: SelectedArticle.Body %></p>
        </asp:Panel>
        <asp:Panel ID="MissingPanel" runat="server" Visible="false" CssClass="empty-state">
            Không tìm thấy bài viết. <a href="Default.aspx">Trở về trang chủ</a>
        </asp:Panel>
    </main>
</asp:Content>
