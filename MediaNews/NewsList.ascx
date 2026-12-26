<%@ Control Language="VB" AutoEventWireup="true" CodeBehind="NewsList.ascx.vb" Inherits="MediaNews.NewsList" %>
<asp:Repeater ID="ArticlesRepeater" runat="server">
    <HeaderTemplate><div class="news-grid"></HeaderTemplate>
    <ItemTemplate>
        <article class="news-card">
            <a class="card-image" href="<%#: ResolveUrl("~/Article.aspx?id=" & Eval("Id").ToString()) %>" tabindex="-1" aria-hidden="true">
                <img src="<%#: ResolveUrl(CStr(Eval("ImagePath"))) %>" alt="" loading="lazy" />
            </a>
            <div class="card-body">
                <div class="card-meta">
                    <a class="category" href="<%#: ResolveUrl("~/Category.aspx?key=" & Eval("CategoryKey").ToString()) %>"><%#: Eval("Category") %></a>
                    <span class="meta-divider"></span><time><%#: Eval("DateText") %></time>
                </div>
                <h3><a href="<%#: ResolveUrl("~/Article.aspx?id=" & Eval("Id").ToString()) %>"><%#: Eval("Title") %></a></h3>
                <p><%#: Eval("Summary") %></p>
            </div>
        </article>
    </ItemTemplate>
    <FooterTemplate></div></FooterTemplate>
</asp:Repeater>
<asp:Panel ID="EmptyPanel" runat="server" Visible="false" CssClass="empty-state">
    <asp:Literal ID="EmptyText" runat="server" Mode="Encode" />
    <a href="<%: ResolveUrl("~/Default.aspx") %>">Về trang chủ</a>
</asp:Panel>
