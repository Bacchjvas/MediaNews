Imports System.Linq

Public Class _Article
    Inherits Page

    Protected Property Article As NewsArticle

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim id As Integer
        If Integer.TryParse(Request.QueryString("id"), id) Then Article = NewsRepository.FindById(id)
        ArticleContent.Visible = Article IsNot Nothing
        MissingPanel.Visible = Article Is Nothing
        If Article Is Nothing Then
            Response.StatusCode = 404
            Response.TrySkipIisCustomErrors = True
            Return
        End If
        Title = Article.Title
        MetaDescription = Article.Summary
        Dim others = NewsRepository.GetAll().Where(Function(a) a.Id <> Article.Id)
        Dim related = others.OrderByDescending(Function(a) a.CategoryKey = Article.CategoryKey).
            ThenByDescending(Function(a) a.Published).Take(3)
        RelatedNews.BindArticles(related, "Chưa có tin liên quan.")
    End Sub
End Class
