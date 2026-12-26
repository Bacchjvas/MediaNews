Imports System.Globalization
Imports System.Linq
Imports System.Text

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

' Nguồn dữ liệu mẫu dùng chung cho mọi trang.
Public Module NewsRepository
    Public Function GetAll() As List(Of NewsArticle)
        Return New List(Of NewsArticle) From {
            New NewsArticle With {.Id = 1, .Category = "Thời sự", .CategoryKey = "Thoi-su", .Title = "Đô thị xanh và hành trình đổi mới không gian sống", .Summary = "Những ý tưởng quy hoạch mới đang mở ra hướng phát triển bền vững cho các thành phố Việt Nam.", .Body = "Không gian xanh, giao thông công cộng và các khu dân cư kết nối là những yếu tố được quan tâm trong hành trình đổi mới đô thị. Việc lắng nghe người dân giúp các ý tưởng quy hoạch gần hơn với nhu cầu thực tế.", .ImagePath = "~/Content/Images/city.svg", .Published = New DateTime(2026, 12, 26)},
            New NewsArticle With {.Id = 2, .Category = "Công nghệ", .CategoryKey = "Cong-nghe", .Title = "Công nghệ số thay đổi cách chúng ta làm việc", .Summary = "Các công cụ cộng tác đang giúp đội ngũ kết nối linh hoạt và hiệu quả hơn.", .Body = "Từ tài liệu dùng chung đến các cuộc họp trực tuyến, công cụ số tạo điều kiện cho nhóm làm việc ở nhiều địa điểm. Quy trình rõ ràng giúp mọi người sử dụng các công cụ này hiệu quả hơn.", .ImagePath = "~/Content/Images/tech.svg", .Published = New DateTime(2026, 12, 25)},
            New NewsArticle With {.Id = 3, .Category = "Kinh tế", .CategoryKey = "Kinh-te", .Title = "Doanh nghiệp trẻ tìm cơ hội từ thị trường nội địa", .Summary = "Sự thấu hiểu người tiêu dùng trở thành lợi thế của nhiều thương hiệu mới.", .Body = "Nhiều nhóm khởi nghiệp tập trung vào sản phẩm đáp ứng nhu cầu hằng ngày. Việc thử nghiệm quy mô nhỏ và thu thập phản hồi giúp họ điều chỉnh sản phẩm trước khi mở rộng.", .ImagePath = "~/Content/Images/economy.svg", .Published = New DateTime(2026, 12, 24)},
            New NewsArticle With {.Id = 4, .Category = "Văn hóa", .CategoryKey = "Van-hoa", .Title = "Không gian sáng tạo đưa nghệ thuật đến gần cộng đồng", .Summary = "Những địa điểm giao lưu mới mang đến nhiều trải nghiệm văn hóa cho người trẻ.", .Body = "Các buổi triển lãm và workshop tạo cơ hội để nghệ sĩ gặp gỡ công chúng. Những hoạt động nhỏ cũng góp phần nuôi dưỡng thói quen thưởng thức nghệ thuật trong cộng đồng.", .ImagePath = "~/Content/Images/art.svg", .Published = New DateTime(2026, 12, 23)},
            New NewsArticle With {.Id = 5, .Category = "Đời sống", .CategoryKey = "Doi-song", .Title = "Một ngày chậm rãi giữa những khoảng xanh", .Summary = "Công viên và vườn cộng đồng mang lại những phút nghỉ ngơi giữa nhịp sống đô thị.", .Body = "Một buổi đi bộ trong công viên là cách đơn giản để dành thời gian ngoài trời. Các vườn cộng đồng còn là nơi hàng xóm cùng chăm cây và chia sẻ kinh nghiệm.", .ImagePath = "~/Content/Images/green.svg", .Published = New DateTime(2026, 12, 22)},
            New NewsArticle With {.Id = 6, .Category = "Thời sự", .CategoryKey = "Thoi-su", .Title = "Giao thông công cộng hướng đến trải nghiệm thuận tiện", .Summary = "Kết nối các tuyến và cải thiện điểm dừng là những ưu tiên đáng chú ý.", .Body = "Thông tin tuyến rõ ràng và điểm dừng dễ tiếp cận giúp hành khách lập kế hoạch di chuyển. Kết nối giữa các phương thức vận tải cũng góp phần tạo hành trình liền mạch.", .ImagePath = "~/Content/Images/city.svg", .Published = New DateTime(2026, 12, 21)}
        }
    End Function

    Public Function FindById(ByVal id As Integer) As NewsArticle
        Return GetAll().FirstOrDefault(Function(a) a.Id = id)
    End Function

    Public Function ByCategory(ByVal key As String) As List(Of NewsArticle)
        Return GetAll().Where(Function(a) String.Equals(a.CategoryKey, key, StringComparison.OrdinalIgnoreCase)).ToList()
    End Function

    Public Function Search(ByVal keyword As String) As List(Of NewsArticle)
        Dim term As String = NormalizeText(keyword)
        If term.Length = 0 Then Return New List(Of NewsArticle)()
        Return GetAll().Where(Function(a) NormalizeText(a.Title & " " & a.Summary & " " & a.Category).Contains(term)).ToList()
    End Function

    Private Function NormalizeText(ByVal value As String) As String
        Dim decomposed As String = If(value, "").Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD)
        Dim result As New StringBuilder()
        For Each ch As Char In decomposed
            If CharUnicodeInfo.GetUnicodeCategory(ch) <> UnicodeCategory.NonSpacingMark Then
                result.Append(If(ch = "đ"c, "d"c, ch))
            End If
        Next
        Return result.ToString().Normalize(NormalizationForm.FormC)
    End Function
End Module

