Imports System.Globalization
Imports System.Linq

Public Class NewsArticle
    Public Property Id As Integer
    Public Property Category As String
    Public Property CategoryKey As String
    Public Property Title As String
    Public Property Summary As String
    Public Property Body As String
    Public Property ImagePath As String
    Public Property Published As DateTime

    Public ReadOnly Property DateText As String
        Get
            Return Published.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        End Get
    End Property
End Class

Public Class _Default
    Inherits Page

    Protected Property Featured As NewsArticle
    Protected Property SelectedArticle As NewsArticle
    Protected Property SectionTitle As String = "Tin mới nhất"

    ' Dữ liệu mẫu. Sau này có thể thay bằng dữ liệu từ cơ sở dữ liệu.
    Private Function GetArticles() As List(Of NewsArticle)
        Dim today As DateTime = DateTime.Today
        Return New List(Of NewsArticle) From {
            New NewsArticle With {.Id = 1, .Category = "Thời sự", .CategoryKey = "Thoi-su", .Title = "Đô thị xanh và hành trình đổi mới không gian sống", .Summary = "Những ý tưởng quy hoạch mới đang mở ra hướng phát triển bền vững cho các thành phố Việt Nam.", .Body = "Không gian xanh, giao thông công cộng và các khu dân cư kết nối là những yếu tố được quan tâm trong hành trình đổi mới đô thị. Việc lắng nghe người dân giúp các ý tưởng quy hoạch gần hơn với nhu cầu thực tế.", .ImagePath = "~/Content/Images/city.svg", .Published = today},
            New NewsArticle With {.Id = 2, .Category = "Công nghệ", .CategoryKey = "Cong-nghe", .Title = "Công nghệ số thay đổi cách chúng ta làm việc", .Summary = "Các công cụ cộng tác đang giúp đội ngũ kết nối linh hoạt và hiệu quả hơn.", .Body = "Từ tài liệu dùng chung đến các cuộc họp trực tuyến, công cụ số tạo điều kiện cho nhóm làm việc ở nhiều địa điểm. Quy trình rõ ràng giúp mọi người sử dụng các công cụ này hiệu quả hơn.", .ImagePath = "~/Content/Images/tech.svg", .Published = today.AddDays(-1)},
            New NewsArticle With {.Id = 3, .Category = "Kinh tế", .CategoryKey = "Kinh-te", .Title = "Doanh nghiệp trẻ tìm cơ hội từ thị trường nội địa", .Summary = "Sự thấu hiểu người tiêu dùng trở thành lợi thế của nhiều thương hiệu mới.", .Body = "Nhiều nhóm khởi nghiệp tập trung vào sản phẩm đáp ứng nhu cầu hằng ngày. Việc thử nghiệm quy mô nhỏ và thu thập phản hồi giúp họ điều chỉnh sản phẩm trước khi mở rộng.", .ImagePath = "~/Content/Images/economy.svg", .Published = today.AddDays(-2)},
            New NewsArticle With {.Id = 4, .Category = "Văn hóa", .CategoryKey = "Van-hoa", .Title = "Không gian sáng tạo đưa nghệ thuật đến gần cộng đồng", .Summary = "Những địa điểm giao lưu mới mang đến nhiều trải nghiệm văn hóa cho người trẻ.", .Body = "Các buổi triển lãm và workshop tạo cơ hội để nghệ sĩ gặp gỡ công chúng. Những hoạt động nhỏ cũng góp phần nuôi dưỡng thói quen thưởng thức nghệ thuật trong cộng đồng.", .ImagePath = "~/Content/Images/art.svg", .Published = today.AddDays(-3)},
            New NewsArticle With {.Id = 5, .Category = "Đời sống", .CategoryKey = "Doi-song", .Title = "Một ngày chậm rãi giữa những khoảng xanh", .Summary = "Công viên và vườn cộng đồng mang lại những phút nghỉ ngơi giữa nhịp sống đô thị.", .Body = "Một buổi đi bộ trong công viên là cách đơn giản để dành thời gian ngoài trời. Các vườn cộng đồng còn là nơi hàng xóm cùng chăm cây và chia sẻ kinh nghiệm.", .ImagePath = "~/Content/Images/green.svg", .Published = today.AddDays(-4)},
            New NewsArticle With {.Id = 6, .Category = "Thời sự", .CategoryKey = "Thoi-su", .Title = "Giao thông công cộng hướng đến trải nghiệm thuận tiện", .Summary = "Kết nối các tuyến và cải thiện điểm dừng là những ưu tiên đáng chú ý.", .Body = "Thông tin tuyến rõ ràng và điểm dừng dễ tiếp cận giúp hành khách lập kế hoạch di chuyển. Kết nối giữa các phương thức vận tải cũng góp phần tạo hành trình liền mạch.", .ImagePath = "~/Content/Images/city.svg", .Published = today.AddDays(-5)}
        }
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        MetaDescription = "MediaNews cung cấp tin mới và góc nhìn về thời sự, kinh tế, công nghệ, văn hóa và đời sống."
        Dim articles As List(Of NewsArticle) = GetArticles()
        Featured = articles(0)
        If IsPostBack Then Return

        Dim idText As String = Request.QueryString("id")
        If idText IsNot Nothing Then
            Dim articleId As Integer
            If Integer.TryParse(idText, articleId) Then
                SelectedArticle = articles.FirstOrDefault(Function(a) a.Id = articleId)
            End If
            HomePanel.Visible = False
            ArticlePanel.Visible = SelectedArticle IsNot Nothing
            MissingPanel.Visible = SelectedArticle Is Nothing
            If SelectedArticle IsNot Nothing Then
                Title = SelectedArticle.Title
                MetaDescription = SelectedArticle.Summary
            End If
            Return
        End If

        Dim category As String = Request.QueryString("category")
        Dim query As String = If(Request.QueryString("q"), "").Trim()
        SearchText.Text = query
        Dim results As IEnumerable(Of NewsArticle) = articles
        If Not String.IsNullOrEmpty(category) Then
            results = results.Where(Function(a) String.Equals(a.CategoryKey, category, StringComparison.OrdinalIgnoreCase))
            Dim first As NewsArticle = results.FirstOrDefault()
            SectionTitle = If(first Is Nothing, "Chuyên mục", "Tin " & first.Category)
        ElseIf query.Length = 0 Then
            results = articles.Skip(1)
        End If
        If query.Length > 0 Then
            results = results.Where(Function(a) a.Title.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0 OrElse a.Summary.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
            SectionTitle = "Kết quả tìm kiếm"
        End If
        Dim list = results.ToList()
        NewsRepeater.DataSource = list
        NewsRepeater.DataBind()
        EmptyPanel.Visible = list.Count = 0
    End Sub

    Protected Sub SearchButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        Response.Redirect("Default.aspx?q=" & Server.UrlEncode(SearchText.Text.Trim()), False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class
