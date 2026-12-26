Public Class _Search
    Inherits Page

    Protected Property ResultSummary As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        MetaDescription = "Tìm bài viết theo từ khóa trên MediaNews."
        If IsPostBack Then Return
        Dim keyword As String = If(Request.QueryString("q"), "").Trim()
        If keyword.Length > 100 Then keyword = keyword.Substring(0, 100)
        SearchText.Text = keyword
        Dim articles = NewsRepository.Search(keyword)
        ResultSummary = If(keyword.Length = 0, "Nhập từ khóa để tìm bài viết.", "Từ khóa: " & keyword & " · " & articles.Count & " bài viết")
        SearchResults.BindArticles(articles, "Không tìm thấy bài viết phù hợp.")
    End Sub

    Protected Sub SearchButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        Response.Redirect("Search.aspx?q=" & Server.UrlEncode(SearchText.Text.Trim()), False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
