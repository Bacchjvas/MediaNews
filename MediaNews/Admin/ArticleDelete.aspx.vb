Public Class AdminArticleDelete
    Inherits Page

    Protected Property Article As NewsArticle

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim id As Integer
        If Integer.TryParse(Request.QueryString("id"), id) AndAlso id > 0 Then Article = NewsRepository.FindById(id)
        ConfirmPanel.Visible = Article IsNot Nothing
        If Article Is Nothing Then ErrorText.Text = "Không tìm thấy bài viết."
    End Sub

    Protected Sub DeleteButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Article Is Nothing Then Return
        If Not NewsAdminRepository.DeleteArticle(Article.Id) Then
            ErrorText.Text = "Bài viết không còn tồn tại."
            ConfirmPanel.Visible = False
            Return
        End If
        Response.Redirect("Articles.aspx?deleted=1", False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
