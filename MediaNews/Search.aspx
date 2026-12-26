<%@ Page Title="Tìm kiếm" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Search.aspx.vb" Inherits="MediaNews._Search" %>
<%@ Register Src="~/NewsList.ascx" TagPrefix="news" TagName="List" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <div class="section-heading listing-heading">
            <div><span class="section-kicker">TRA CỨU</span><h1>Kết quả tìm kiếm</h1></div>
            <asp:Panel ID="SearchPanel" runat="server" CssClass="search-box" DefaultButton="SearchButton">
                <asp:TextBox ID="SearchText" runat="server" MaxLength="100" placeholder="Tìm bài viết..." aria-label="Từ khóa tìm kiếm" />
                <asp:Button ID="SearchButton" runat="server" Text="Tìm" OnClick="SearchButton_Click" />
            </asp:Panel>
        </div>
        <p class="search-summary"><%: ResultSummary %></p>
        <news:List ID="SearchResults" runat="server" />
    </main>
</asp:Content>
