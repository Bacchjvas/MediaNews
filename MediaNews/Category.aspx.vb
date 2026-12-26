Public Class _Category
    Inherits Page

    Protected Property CategoryTitle As String = "Chuyên mục"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim key As String = If(Request.QueryString("key"), "")
        Dim category = NewsRepository.GetCategories().FirstOrDefault(Function(c) String.Equals(c.CategoryKey, key, StringComparison.OrdinalIgnoreCase))
        If category IsNot Nothing Then
            CategoryTitle = "Tin " & category.Name
            MetaDescription = "Các bài viết mới thuộc chuyên mục " & category.Name & " trên MediaNews."
        Else
            CategoryTitle = "Không tìm thấy chuyên mục"
        End If
        Title = CategoryTitle
        CategoryNews.BindArticles(NewsRepository.ByCategory(key), "Chưa có bài viết trong chuyên mục này.")
    End Sub
End Class
