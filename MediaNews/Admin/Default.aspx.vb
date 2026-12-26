Imports System.Linq

Public Class AdminDashboard
    Inherits Page

    Protected Property ArticleCount As Integer
    Protected Property CategoryCount As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim articles = NewsRepository.GetAll()
        ArticleCount = articles.Count
        CategoryCount = NewsRepository.GetCategories().Count
        RecentArticles.DataSource = articles.Take(5)
        RecentArticles.DataBind()
        If ArticleCount = 0 Then EmptyText.Text = "Chưa có bài viết."
    End Sub
End Class
