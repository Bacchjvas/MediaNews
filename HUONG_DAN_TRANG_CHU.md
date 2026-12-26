# Học trang chủ MediaNews

## Chạy trong Visual Studio

1. Mở `MediaNews.sln` bằng Visual Studio trên Windows.
2. Cần có bộ công cụ **ASP.NET and web development** và **.NET Framework 4.7.2 targeting pack**. Nếu thiếu, cài bằng Visual Studio Installer.
3. Nếu Visual Studio báo thiếu gói, nhấp phải solution và chọn **Restore NuGet Packages**.
4. Nhấp phải `Default.aspx`, chọn **Set as Start Page**, rồi nhấn **Ctrl+F5**.

## 1. Cấu trúc giao diện

- `MediaNews/Site.Master` là khung chung của website. Nó chứa logo, thanh chuyên mục, chân trang và `ContentPlaceHolder` tên `MainContent`.
- `MediaNews/Default.aspx` là nội dung trang chủ. Thẻ `asp:Content` đưa nội dung vào vị trí `MainContent` của khung chung.
- `MediaNews/Content/Site.css` định dạng màu sắc, chữ, bố cục và kích thước trên điện thoại.
- `MediaNews/Content/Images/` chứa các hình minh họa SVG mẫu. Có thể thay bằng ảnh của bạn và sửa đường dẫn trong dữ liệu VB.

Ví dụ, lớp CSS `news-grid` tạo lưới ba cột trên màn hình rộng. Các quy tắc `@media` giảm còn hai hoặc một cột khi màn hình nhỏ.

## 2. Dữ liệu và VB.NET

Trong `Default.aspx.vb`, lớp `NewsArticle` mô tả một bài viết. Mỗi đối tượng có mã `Id`, tiêu đề `Title`, chuyên mục `Category`, tóm tắt `Summary`, nội dung `Body` và đường dẫn ảnh `ImagePath`.

Hàm `GetArticles()` trả về danh sách bài mẫu. Ngày đăng được tính tương đối theo ngày chạy để tiện thử giao diện. Dữ liệu chưa lưu trong cơ sở dữ liệu.

`Page_Load` chạy khi trang được tải. Nếu URL có `id`, chương trình tìm bài tương ứng và hiển thị phần đọc bài. Ví dụ `Default.aspx?id=2` mở bài số 2. Nếu không có mã bài, chương trình chọn bài đầu làm tiêu điểm và đưa các bài còn lại vào danh sách.

Tham số `category` lọc theo `CategoryKey`. Ví dụ `Default.aspx?category=Cong-nghe` hiển thị tin Công nghệ. Tham số `q` chứa từ tìm kiếm và được so với tiêu đề, tóm tắt.

## 3. Hiển thị danh sách

`asp:Repeater` lặp qua danh sách bài. `ItemTemplate` là mẫu HTML cho một thẻ tin. `Eval("Title")` lấy tiêu đề của bài đang lặp.

Trong VB, `DataSource` nhận danh sách và `DataBind()` yêu cầu Repeater tạo các thẻ. Cú pháp `<%: ... %>` và `<%#: ... %>` hiển thị giá trị dưới dạng văn bản HTML đã mã hóa.

## 4. Tìm kiếm và sự kiện

`asp:TextBox` nhận từ khóa. Khi bấm nút `asp:Button`, trình duyệt gửi yêu cầu về trang và Web Forms gọi `SearchButton_Click`. Hàm này chuyển đến URL có tham số `q`. Lần tải tiếp theo, `Page_Load` đọc từ khóa và lọc danh sách.

`IsPostBack` cho biết trang đang được gửi lại từ một thao tác Web Forms. Điều kiện đầu hàm giúp giữ giá trị người dùng vừa nhập khi xử lý nút.

## 5. Tệp designer

`Default.aspx.designer.vb` khai báo các control có `runat="server"` để mã VB truy cập được. Khi thêm control bằng Visual Studio, công cụ thường cập nhật tệp này. Nếu khai báo chưa xuất hiện, có thể dùng **Convert to Web Application** trên dự án.

## 6. Thử chỉnh sửa

1. Đổi `Title` của bài có `Id = 1` trong `GetArticles()` rồi chạy lại để thấy tiêu đề tiêu điểm thay đổi.
2. Đổi màu `#c44132` trong `Site.css` để thay màu nhấn.
3. Thử bấm chuyên mục, tìm một từ trong tiêu đề và mở một bài viết.
4. Thêm một `NewsArticle` với `Id` chưa dùng để có thêm thẻ tin.

## 7. Menu và SEO

- `Scripts/home.js` mở và đóng menu chuyên mục trên điện thoại. JavaScript chạy trong trình duyệt. Khi JavaScript không chạy, các liên kết vẫn hiển thị.
- `Site.Master.vb` xác định liên kết chuyên mục đang chọn và thêm tên MediaNews vào tiêu đề trang.
- `MetaDescription` trong `Default.aspx.vb` cung cấp mô tả trang. Khi mở bài, mô tả lấy từ tóm tắt bài đó.
- Trang dùng một tiêu đề chính `h1`, các tiêu đề phần `h2` và tiêu đề thẻ tin `h3` để nội dung dễ theo dõi.

## 8. Hồ sơ thiết kế

### Ý tưởng

Giao diện lấy cảm hứng từ trang báo điện tử. Màu xanh đậm tạo nền cho phần tiêu điểm và chân trang. Màu đỏ dùng cho logo, chuyên mục và nút đọc bài. Nền sáng và chữ tối giúp đọc các thẻ tin dễ hơn.

### Bố cục

1. Đầu trang gồm thông tin bản tin, tên MediaNews và menu.
2. Khối tiêu điểm làm nổi bật bài đầu tiên bằng hình thành phố và tiêu đề lớn.
3. Phần tin mới dùng các thẻ có ảnh, chuyên mục, ngày và tóm tắt.
4. Trên màn hình nhỏ, lưới chuyển về một cột và menu có nút mở.

### File nguồn

- `MediaNews/Content/Site.css` chứa màu sắc và bố cục có thể chỉnh sửa.
- `MediaNews/Content/Images/*.svg` là file nguồn hình minh họa vector, có thể mở bằng trình soạn thảo hoặc ứng dụng vẽ vector.
- `MediaNews/Default.aspx` và `MediaNews/Site.Master` chứa bố cục trang.

Các hình và bố cục mẫu được tạo với sự hỗ trợ của công cụ AI. Khi làm hồ sơ nộp bài, hãy ghi rõ phần bạn tự chỉnh sửa, lý do lựa chọn và lưu các phiên bản thiết kế của mình theo quy định môn học.
