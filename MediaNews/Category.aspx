<%@ Page Title="Chuyên mục" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Category.aspx.vb" Inherits="MediaNews._Category" %>
<%@ Register Src="~/NewsList.ascx" TagPrefix="news" TagName="List" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <div class="section-heading listing-heading">
            <div><span class="section-kicker">CHUYÊN MỤC</span><h1><%: CategoryTitle %></h1></div>
        </div>
        <news:List ID="CategoryNews" runat="server" />
    </main>
</asp:Content>
