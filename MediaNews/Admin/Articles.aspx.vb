Public Class AdminArticles
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If IsPostBack Then Return
        Dim query As String = If(Request.QueryString("q"), "").Trim()
        If query.Length > 100 Then query = query.Substring(0, 100)
        SearchText.Text = query
        Dim articles = If(query.Length = 0, NewsRepository.GetAll(), NewsRepository.Search(query))
        ArticleRows.DataSource = articles
        ArticleRows.DataBind()
        If articles.Count = 0 Then EmptyText.Text = "Không tìm thấy bài viết phù hợp."
        If Request.QueryString("saved") = "1" Then Notice.Text = "Đã lưu bài viết."
        If Request.QueryString("deleted") = "1" Then Notice.Text = "Đã xóa bài viết."
    End Sub

    Protected Sub SearchButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        Response.Redirect("Articles.aspx?q=" & Server.UrlEncode(SearchText.Text.Trim()), False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
