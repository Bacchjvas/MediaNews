# MediaNews

Website tin tức viết bằng **ASP.NET Web Forms (.NET Framework 4.7.2), VB.NET và SQL Server**. Dự án chạy trên Windows bằng Visual Studio và IIS Express.

Hướng dẫn này đi từ lúc tải mã nguồn đến khi mở website trên máy của bạn.

## 1. Cài phần mềm

Bạn cần các phần mềm sau

1. **Visual Studio 2022**. Tải từ [Microsoft](https://visualstudio.microsoft.com/downloads/). Trong Visual Studio Installer, chọn **ASP.NET and web development**. Trong **Individual components**, kiểm tra có **.NET Framework 4.7.2 targeting pack** và **SDK**.
2. **SQL Server Express** để chạy cơ sở dữ liệu. Có thể dùng [SQL Server 2022 Express](https://www.microsoft.com/en-us/download/details.aspx?id=108838). Ghi lại tên instance khi cài. Hướng dẫn bên dưới dùng `.\SQLEXPRESS`.
3. **SQL Server Management Studio (SSMS)** để chạy script và xem bảng. Xem [hướng dẫn cài SSMS của Microsoft](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms). SSMS là công cụ quản lý, cần có SQL Server hoặc LocalDB để lưu dữ liệu.
4. **GitHub Desktop** nếu bạn muốn tải dự án bằng giao diện. Có thể dùng Git để tải mã nguồn nếu đã quen.

Nếu đã có các thành phần trên thì không cần cài lại. Đây là dự án .NET Framework, hãy mở bằng Visual Studio trên Windows.

## 2. Tải mã nguồn

1. Mở GitHub Desktop, chọn **File → Clone repository**.
2. Chọn repository MediaNews bạn có quyền truy cập hoặc dán URL của repository vào tab **URL**.
3. Chọn thư mục lưu trên máy, ví dụ `D:\GitHub\MediaNews`, rồi bấm **Clone**.
4. Mở thư mục vừa tải. Bạn cần thấy `MediaNews.sln` và thư mục `MediaNews`.

## 3. Tạo cơ sở dữ liệu

Nếu máy đã có database MediaNews của dự án trên đúng instance, hãy dùng database đó và bỏ qua bước tạo. Không chạy script trên database khác mà bạn muốn giữ nguyên.

1. Mở **SSMS** và kết nối SQL Server. Với cấu hình mặc định của dự án, nhập `.\SQLEXPRESS` vào **Server name**, chọn **Windows Authentication** và bấm **Connect**.
2. Chọn **File → Open → File**, mở `MediaNews/Database/01_CreateDatabase.sql` trong thư mục dự án.
3. Bấm **Execute** hoặc **F5**. Script tạo database `MediaNews` và hai bảng `Categories`, `Articles` nếu chưa có.
4. Mở `MediaNews/Database/02_Seed.sql`, bấm **Execute** để thêm dữ liệu mẫu.
5. Trong **Object Explorer**, nhấp phải **Databases → Refresh**. Mở **MediaNews → Tables**. Nhấp phải `dbo.Articles` hoặc `dbo.Categories` rồi chọn **Select Top 1000 Rows** để xem dữ liệu.

Script mẫu bỏ qua các khóa mẫu đã tồn tại. Nếu bạn đã chỉnh sửa hoặc xóa bài mẫu, chạy lại script seed có thể thêm lại bài đã xóa. Database do SQL Server quản lý, không nằm sẵn trong thư mục mã nguồn.

## 4. Kiểm tra kết nối

Mở `MediaNews/Web.config`. Dự án mặc định dùng kết nối sau.

```xml
<connectionStrings>
  <add name="MediaNewsDb" connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=MediaNews;Integrated Security=True;" providerName="System.Data.SqlClient" />
</connectionStrings>
```

Nếu tên instance trên máy khác, thay phần `Data Source` bằng đúng tên bạn dùng trong SSMS. Giữ `Initial Catalog=MediaNews` nếu bạn tạo database theo bước 3.

Nếu dùng **LocalDB**, kết nối SSMS đến `(localdb)\MSSQLLocalDB`, chạy hai script trên instance đó và đổi `Data Source` thành `(localdb)\MSSQLLocalDB`. LocalDB và SQL Express có database riêng. Hướng dẫn chính dùng SQL Express.

## 5. Mở website

1. Nhấp đúp `MediaNews.sln` để mở Visual Studio.
2. Trong **Solution Explorer**, nhấp phải solution và chọn **Restore NuGet Packages** nếu Visual Studio chưa tự khôi phục gói.
3. Chọn **Build → Rebuild Solution**. Chờ thông báo build thành công.
4. Trong project MediaNews, nhấp phải `Default.aspx` rồi chọn **Set as Start Page**.
5. Nhấn **Ctrl+F5**. IIS Express sẽ mở website trong trình duyệt. Địa chỉ localhost và cổng có thể khác trên mỗi máy.
6. Dùng **Shift+F5** trong Visual Studio để dừng khi đang chạy bằng chế độ gỡ lỗi. Nếu chạy bằng Ctrl+F5, bạn có thể dừng IIS Express từ biểu tượng của nó ở khay hệ thống.

## 6. Thử các trang

- Trang chủ hiển thị tin nổi bật và tin mới từ SQL Server.
- Bấm một bài để mở chi tiết. Chọn chuyên mục trên menu hoặc tìm từ khóa, ví dụ `cong nghe`.
- Bấm **Quản trị** ở góc trên bên phải để mở giao diện đăng nhập mẫu. Nút đăng nhập hiện chưa xử lý tài khoản.
- Khi chạy bài tập trên máy, có thể mở trực tiếp `/Admin/Default.aspx` trên cùng địa chỉ localhost để xem phần quản lý nội dung. Các trang quản trị hiện chưa có đăng nhập và phân quyền hoạt động.
- Trong quản trị, bạn có thể thêm/sửa/xóa bài và thêm/sửa chuyên mục. Ảnh bài viết dùng đường dẫn như `~/Content/Images/city.svg`. Muốn dùng ảnh mới, đặt file vào `MediaNews/Content/Images/` rồi nhập đường dẫn tương ứng.

## 7. Nếu gặp lỗi

| Hiện tượng | Cách kiểm tra |
|---|---|
| Visual Studio không mở được Web Forms hoặc thiếu bộ công cụ Web Application | Mở Visual Studio Installer, bổ sung **ASP.NET and web development** và bộ công cụ .NET Framework 4.7.2. |
| Báo thiếu package hoặc file trong thư mục `packages` | Nhấp phải solution, chọn **Restore NuGet Packages**, sau đó **Rebuild Solution**. |
| Website không kết nối được SQL Server | Kiểm tra SQL Server đang chạy, thử kết nối trong SSMS và đối chiếu tên instance với `Data Source` trong `Web.config`. |
| Báo không tìm thấy database MediaNews | Kiểm tra bạn đã chạy script tạo database trên đúng instance đang dùng trong `Web.config`. |
| Trang mở nhưng chưa có bài | Kiểm tra bảng `dbo.Articles` trong SSMS. Với database mới, chạy `02_Seed.sql`. |
| Chưa thấy thay đổi giao diện | Nhấn **Ctrl+F5** trong trình duyệt để tải lại CSS. |

## Cấu trúc chính

```text
MediaNews.sln                  Solution mở bằng Visual Studio
MediaNews/
  Default.aspx                 Trang chủ
  Site.Master                  Khung chung của trang độc giả
  Article.aspx                 Chi tiết bài viết
  Category.aspx                Tin theo chuyên mục
  Search.aspx                  Kết quả tìm kiếm
  NewsRepository.vb            Đọc dữ liệu SQL Server
  NewsAdminRepository.vb       Thêm, sửa, xóa dữ liệu
  Web.config                   Cấu hình kết nối
  Database/                    Script tạo và nạp dữ liệu
  Content/Site.css             CSS chung
  Content/Images/              Ảnh minh họa
  Admin/                       Giao diện và trang quản lý
```

Mã `.aspx` mô tả giao diện. File `.aspx.vb` đi kèm xử lý sự kiện và dữ liệu phía server.

## Tài liệu thêm

- [Hướng dẫn trang chủ và tiến độ](HUONG_DAN_TRANG_CHU.md)
- [Hướng dẫn SQL Server](HUONG_DAN_SQL_SERVER.md)
- [Hướng dẫn quản trị nội dung](HUONG_DAN_QUAN_TRI.md)
