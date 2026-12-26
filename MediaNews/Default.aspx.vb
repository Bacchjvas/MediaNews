Imports System.Linq

Public Class _Default
    Inherits Page

    Protected Property Featured As NewsArticle

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        MetaDescription = "MediaNews cung cấp tin mới và góc nhìn về thời sự, kinh tế, công nghệ, văn hóa và đời sống."
        Dim articles = NewsRepository.GetAll().OrderByDescending(Function(a) a.Published).ToList()
        Featured = articles.FirstOrDefault()

        ' Giữ các đường dẫn cũ đã được lưu trước đây.
        Dim id As String = Request.QueryString("id")
        Dim category As String = Request.QueryString("category")
        Dim query As String = Request.QueryString("q")
        If id IsNot Nothing Then
            GoToPage("Article.aspx?id=" & Server.UrlEncode(id))
            Return
        ElseIf category IsNot Nothing Then
            GoToPage("Category.aspx?key=" & Server.UrlEncode(category))
            Return
        ElseIf query IsNot Nothing Then
            GoToPage("Search.aspx?q=" & Server.UrlEncode(query))
            Return
        End If
        If Not IsPostBack Then LatestNews.BindArticles(articles.Skip(1))
    End Sub

    Protected Sub SearchButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        GoToPage("Search.aspx?q=" & Server.UrlEncode(SearchText.Text.Trim()))
    End Sub

    Private Sub GoToPage(ByVal url As String)
        Response.Redirect(url, False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
