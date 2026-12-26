Imports System.Data.SqlClient
Imports System.Linq

Public Class AdminCategories
    Inherits Page

    Protected Property FormTitle As String = "Thêm chuyên mục"

    Private Function CategoryId() As Integer
        Dim raw As String = Request.QueryString("id")
        If raw Is Nothing Then Return 0
        Dim id As Integer
        If Integer.TryParse(raw, id) AndAlso id > 0 Then Return id
        Return -1
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim categories = NewsRepository.GetCategories()
        CategoryRows.DataSource = categories
        CategoryRows.DataBind()
        If categories.Count = 0 Then EmptyText.Text = "Chưa có chuyên mục."
        If Request.QueryString("saved") = "1" Then Notice.Text = "Đã lưu chuyên mục."

        Dim id As Integer = CategoryId()
        If id <> 0 Then
            Dim category = categories.FirstOrDefault(Function(c) c.Id = id)
            If category Is Nothing Then
                ErrorText.Text = "Không tìm thấy chuyên mục."
                SaveButton.Enabled = False
                Return
            End If
            FormTitle = "Chỉnh sửa chuyên mục"
            If Not IsPostBack Then NameInput.Text = category.Name
        End If
    End Sub

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As Integer = CategoryId()
        Dim nameValue As String = NameInput.Text.Trim()
        If id < 0 Then
            ErrorText.Text = "Không tìm thấy chuyên mục."
            Return
        End If
        If nameValue.Length = 0 OrElse nameValue.Length > 80 Then
            ErrorText.Text = "Nhập tên chuyên mục, tối đa 80 ký tự."
            Return
        End If
        If NewsAdminRepository.CategoryNameExists(nameValue, id) Then
            ErrorText.Text = "Tên chuyên mục đã tồn tại."
            Return
        End If
        Try
            If NewsAdminRepository.SaveCategory(id, nameValue) = 0 Then
                ErrorText.Text = "Chuyên mục không còn tồn tại."
                Return
            End If
        Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627
            ErrorText.Text = "Mã chuyên mục tương ứng đã tồn tại. Vui lòng chọn tên khác."
            Return
        End Try
        Response.Redirect("Categories.aspx?saved=1", False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
