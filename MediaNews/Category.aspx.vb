Public Class _Category
    Inherits Page

    Protected Property CategoryTitle As String = "Chuyên mục"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim articles = NewsRepository.ByCategory(If(Request.QueryString("key"), ""))
        If articles.Count > 0 Then
            CategoryTitle = "Tin " & articles(0).Category
            MetaDescription = "Các bài viết mới thuộc chuyên mục " & articles(0).Category & " trên MediaNews."
        Else
            CategoryTitle = "Không tìm thấy chuyên mục"
        End If
        Title = CategoryTitle
        CategoryNews.BindArticles(articles, "Chưa có bài viết trong chuyên mục này.")
    End Sub
End Class
