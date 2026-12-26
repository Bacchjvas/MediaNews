# MediaNews — Giai đoạn 3 với SQL Server

## Máy hiện tại

- SQL Server Express `.\SQLEXPRESS` đang chạy, phiên bản 16 (SQL Server 2022).
- `SQLEXPRESS01` cũng đang chạy. Dự án đang dùng `SQLEXPRESS`.
- Công cụ LocalDB có phiên bản `MSSQLLocalDB`.
- Có SSMS 20 tại `C:\Program Files (x86)\Microsoft SQL Server Management Studio 20\Common7\IDE\Ssms.exe`.
- Cơ sở dữ liệu `MediaNews` đã được tạo trên `SQLEXPRESS` và đã nạp 6 bài mẫu, 5 danh mục.

## Database nằm ở đâu?

SQL Server quản lý tệp dữ liệu và tệp nhật ký. Trên máy này, khi kiểm tra, chúng nằm tại

- `C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\MediaNews.mdf`
- `C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\MediaNews_log.ldf`

Các file này thuộc SQL Server. Bạn xem dữ liệu trong SSMS và không cần chép chúng vào dự án. Hai script tạo và nạp dữ liệu nằm trong `MediaNews/Database/` để có thể dựng lại trên máy khác.

## Hai bảng

| Bảng | Công dụng |
|---|---|
| `Categories` | Lưu mã `Id`, tên `Name` và tên ngắn `CategoryKey` dùng trên đường dẫn. |
| `Articles` | Lưu mã, tên đường dẫn `Slug`, tiêu đề, tóm tắt, nội dung, ảnh và ngày đăng. `CategoryId` chỉ danh mục của bài. |

Một danh mục có nhiều bài. Mỗi bài trỏ đến một danh mục qua `Articles.CategoryId` và `Categories.Id`. SQL Server giữ mối liên hệ này bằng khóa ngoại.

## Xem dữ liệu trong SSMS

1. Mở **SQL Server Management Studio 20**.
2. Trong cửa sổ kết nối, nhập tên máy chủ `.\SQLEXPRESS`, chọn **Windows Authentication** rồi bấm **Connect**.
3. Trong **Object Explorer**, mở **Databases**. Nếu chưa thấy `MediaNews`, nhấp phải **Databases → Refresh**.
4. Mở **MediaNews → Tables**. Nhấp phải `dbo.Articles` rồi chọn **Select Top 1000 Rows**. Làm tương tự với `dbo.Categories`.

## Tạo lại trên máy khác

Nếu đã có `MediaNews` trên máy này, bạn có thể bỏ qua bước tạo.

1. Mở SSMS và kết nối vào SQL Server Express của máy đó.
2. Chọn **File → Open → File**, mở `MediaNews/Database/01_CreateDatabase.sql`.
3. Bấm **Execute**. Script tạo database và hai bảng nếu chúng chưa có.
4. Mở `MediaNews/Database/02_Seed.sql` và bấm **Execute** để thêm dữ liệu mẫu. Script bỏ qua các khóa mẫu đã tồn tại.
5. Làm mới **Databases** và xem hai bảng như hướng dẫn trên. Chỉ chạy script trên instance bạn muốn dùng cho dự án.

## Kết nối website

Mở `MediaNews/Web.config`. Trong `connectionStrings`, mục `MediaNewsDb` chỉ đến `.\SQLEXPRESS` và database `MediaNews`.

Nếu bạn dùng LocalDB thay cho SQL Express, hãy kết nối SSMS đến `(localdb)\MSSQLLocalDB`, chạy hai script ở trên trên instance đó, rồi đổi `Data Source` trong `Web.config` thành `(localdb)\MSSQLLocalDB`. Giữ `Initial Catalog=MediaNews`. LocalDB và SQL Express có dữ liệu riêng.

## Website lấy dữ liệu như thế nào?

1. Trình duyệt yêu cầu một trang, ví dụ `Article.aspx?id=2`.
2. Mã VB của trang gọi `NewsRepository.FindById(2)`.
3. `NewsRepository.vb` đọc kết nối từ `Web.config`, mở kết nối và truy vấn SQL Server.
4. Kết quả được chuyển thành đối tượng `NewsArticle`. ASPX dùng đối tượng này để hiển thị bài.

Trang chủ gọi `GetAll`, chuyên mục gọi `ByCategory`, tìm kiếm gọi `Search`. Menu lấy danh mục từ `GetCategories`. Các hàm đóng kết nối sau khi đọc xong.

## Chạy thử trong Visual Studio

1. Mở `MediaNews.sln`, chọn **Build → Rebuild Solution**.
2. Nhấp phải `Default.aspx → Set as Start Page`, nhấn **Ctrl+F5**.
3. Bấm bài tiêu điểm, mở chuyên mục **Công nghệ**, tìm `cong nghe` và thử một từ không có kết quả.
4. Đối chiếu tiêu đề và ngày với bảng `dbo.Articles` trong SSMS. Có thể sửa một tiêu đề mẫu trong SSMS rồi tải lại trang để thấy dữ liệu mới.
5. Nếu không kết nối được, kiểm tra tên instance trong SSMS và `Data Source` trong `Web.config`, đồng thời kiểm tra database đã được tạo trên đúng instance.

## File đã thay đổi

- `Database/01_CreateDatabase.sql` và `02_Seed.sql` tạo bảng và nạp dữ liệu mẫu.
- `NewsRepository.vb` đọc dữ liệu SQL bằng ADO.NET.
- `Web.config` lưu tên kết nối `MediaNewsDb`.
- `Site.Master`, `Site.Master.vb` và designer lấy menu từ bảng danh mục.
- `Default.aspx` và mã VB xử lý trường hợp chưa có bài. `Article.aspx.vb` lấy tin liên quan từ SQL.
- `Category.aspx.vb` nhận biết cả danh mục chưa có bài. `MediaNews.vbproj` đưa script vào dự án.

Giai đoạn này chưa có màn hình quản trị. Dữ liệu đang được quản lý qua SQL Server và các script mẫu.
