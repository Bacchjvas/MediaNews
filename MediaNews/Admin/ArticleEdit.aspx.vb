Imports System.Globalization
Imports System.Linq

Public Class AdminArticleEdit
    Inherits Page

    Protected Property EditorTitle As String = "Thêm bài viết"

    Private Function ArticleId() As Integer
        Dim raw As String = Request.QueryString("id")
        If raw Is Nothing Then Return 0
        Dim id As Integer
        If Integer.TryParse(raw, id) AndAlso id > 0 Then Return id
        Return -1
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim id As Integer = ArticleId()
        Dim article As NewsArticle = Nothing
        If id > 0 Then article = NewsRepository.FindById(id)
        If id < 0 OrElse (id > 0 AndAlso article Is Nothing) Then
            ErrorText.Text = "Không tìm thấy bài viết."
            EditorPanel.Visible = False
            Return
        End If
        If id > 0 Then EditorTitle = "Chỉnh sửa bài viết"
        If IsPostBack Then Return

        CategoryInput.DataSource = NewsRepository.GetCategories()
        CategoryInput.DataTextField = "Name"
        CategoryInput.DataValueField = "Id"
        CategoryInput.DataBind()
        CategoryInput.Items.Insert(0, New ListItem("Chọn chuyên mục", ""))
        If article Is Nothing Then
            DateInput.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            ImageInput.Text = "~/Content/Images/city.svg"
        Else
            TitleInput.Text = article.Title
            SummaryInput.Text = article.Summary
            BodyInput.Text = article.Body
            ImageInput.Text = article.ImagePath
            DateInput.Text = article.Published.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            CategoryInput.SelectedValue = article.CategoryId.ToString(CultureInfo.InvariantCulture)
        End If
    End Sub

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As Integer = ArticleId()
        If id < 0 Then
            ErrorText.Text = "Không tìm thấy bài viết."
            Return
        End If
        Dim titleValue As String = TitleInput.Text.Trim()
        Dim summaryValue As String = SummaryInput.Text.Trim()
        Dim bodyValue As String = BodyInput.Text.Trim()
        Dim imageValue As String = ImageInput.Text.Trim()
        Dim categoryId As Integer
        Dim published As DateTime
        If titleValue.Length = 0 OrElse titleValue.Length > 250 OrElse summaryValue.Length = 0 OrElse summaryValue.Length > 1000 OrElse bodyValue.Length = 0 Then
            ErrorText.Text = "Nhập tiêu đề, tóm tắt và nội dung. Tiêu đề tối đa 250 ký tự, tóm tắt tối đa 1000 ký tự."
            Return
        End If
        If Not Integer.TryParse(CategoryInput.SelectedValue, categoryId) OrElse Not NewsRepository.GetCategories().Any(Function(c) c.Id = categoryId) Then
            ErrorText.Text = "Vui lòng chọn chuyên mục."
            Return
        End If
        If Not imageValue.StartsWith("~/Content/Images/", StringComparison.OrdinalIgnoreCase) OrElse imageValue.Length > 300 Then
            ErrorText.Text = "Nhập đường dẫn ảnh bắt đầu bằng ~/Content/Images/."
            Return
        End If
        If Not DateTime.TryParseExact(DateInput.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, published) Then
            ErrorText.Text = "Vui lòng chọn ngày đăng hợp lệ."
            Return
        End If
        Dim article As New NewsArticle With {
            .Id = id, .Title = titleValue, .Summary = summaryValue, .Body = bodyValue,
            .ImagePath = imageValue, .CategoryId = categoryId, .Published = published
        }
        If NewsAdminRepository.SaveArticle(article) = 0 Then
            ErrorText.Text = "Bài viết không còn tồn tại."
            Return
        End If
        Response.Redirect("Articles.aspx?saved=1", False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
