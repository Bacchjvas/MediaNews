Public Class NewsList
    Inherits UserControl

    Public Sub BindArticles(ByVal articles As IEnumerable(Of NewsArticle), Optional ByVal message As String = "Không có bài viết.")
        Dim items = articles.ToList()
        ArticlesRepeater.DataSource = items
        ArticlesRepeater.DataBind()
        EmptyPanel.Visible = items.Count = 0
        EmptyText.Text = message & " "
    End Sub
End Class
