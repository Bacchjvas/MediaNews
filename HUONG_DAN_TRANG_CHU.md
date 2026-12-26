# MediaNews — Hướng dẫn và tiến độ

## Tiến độ

- Giai đoạn 1 đã có trang chủ responsive, menu và dữ liệu mẫu.
- Giai đoạn 2 đã tách trang chi tiết, chuyên mục và tìm kiếm. Các trang dùng chung dữ liệu trong `NewsRepository.vb`.
- Giai đoạn 3 đã chuyển dữ liệu bài viết và danh mục sang SQL Server. Xem [hướng dẫn SQL Server](HUONG_DAN_SQL_SERVER.md).
- Giai đoạn 4 đã có tổng quan, danh sách, thêm/sửa/xóa bài và thêm/sửa chuyên mục. Xem [hướng dẫn quản trị](HUONG_DAN_QUAN_TRI.md).
- Quản trị, lưu dữ liệu lâu dài và tài khoản vẫn thuộc giai đoạn tiếp theo.

## Chạy bằng Visual Studio

1. Mở `MediaNews.sln` trên Windows.
2. Dùng bộ công cụ **ASP.NET and web development** và **.NET Framework 4.7.2 targeting pack**. Nếu thiếu gói, chọn **Restore NuGet Packages** trên solution.
3. Chọn **Build → Rebuild Solution**. Đặt `Default.aspx` làm trang bắt đầu rồi nhấn **Ctrl+F5**.
4. Bấm bài tiêu điểm và một thẻ tin. Kiểm tra tiêu đề, ngày, chuyên mục, ảnh và nội dung. Thử các liên kết tin liên quan.
5. Bấm **Công nghệ** trên menu. Trang chuyên mục chỉ hiển thị các bài thuộc chuyên mục đó.
6. Tìm `cong nghe` hoặc `đô thị`. Thử thêm một từ không có trong dữ liệu để xem thông báo rỗng.
7. Thu hẹp cửa sổ trình duyệt để kiểm tra menu và lưới tin. Quan sát dấu tiếng Việt trên các tiêu đề lớn.

## Các file và luồng hoạt động

- `Site.Master` chứa khung chung, logo và menu. `Site.Master.vb` đánh dấu chuyên mục đang mở và thêm tên MediaNews vào tiêu đề trang.
- `Default.aspx` chứa giao diện trang chủ. `Default.aspx.vb` lấy bài mới nhất làm tiêu điểm và gửi từ khóa sang trang tìm kiếm.
- `NewsRepository.vb` chứa các lớp dữ liệu và hàm đọc SQL Server. `FindById` tìm theo mã, `ByCategory` lọc theo chuyên mục, `Search` tìm theo tiêu đề, tóm tắt và chuyên mục. Tìm kiếm hỗ trợ nhập không dấu.
- `NewsList.ascx` và các file `.vb` đi kèm tạo thẻ tin dùng chung. Mã VB gọi `BindArticles` để đưa danh sách vào Repeater.
- `Article.aspx` và `Article.aspx.vb` đọc tham số `id`, tìm bài và hiển thị nội dung. Tin liên quan ưu tiên cùng chuyên mục, sau đó lấy thêm bài mới nếu cần.
- `Category.aspx` và `Category.aspx.vb` đọc tham số `key` để lọc bài. Ví dụ `Category.aspx?key=Cong-nghe`.
- `Search.aspx` và `Search.aspx.vb` đọc tham số `q` và hiển thị kết quả. Ví dụ `Search.aspx?q=cong%20nghe`.
- Các file `.designer.vb` khai báo control để mã VB truy cập được.
- `Content/Site.css` định dạng giao diện. Tiêu đề dùng font serif với khoảng cách chữ bình thường và dòng cao hơn để dấu tiếng Việt có thêm chỗ hiển thị.
- `Scripts/home.js` mở và đóng menu trên điện thoại.

Các đường dẫn cũ dạng `Default.aspx?id=2` được chuyển sang trang mới.

## Hồ sơ thiết kế

Giao diện giữ nền sáng, màu xanh đậm và màu đỏ nhấn của trang báo. Phần tiêu điểm dùng ảnh thành phố và tiêu đề lớn. Lưới chuyển từ ba cột xuống hai hoặc một cột khi màn hình nhỏ.

Nguồn bố cục nằm trong các file ASPX, Master và CSS. Hình vector có thể chỉnh sửa trong `Content/Images/*.svg`. Bản mẫu có hỗ trợ của AI. Khi nộp bài, hãy lưu các lần tự chỉnh sửa và ghi lại lý do lựa chọn thiết kế theo yêu cầu môn học.

## Kiểm tra kỹ thuật

Mã VB của các trang đã được biên dịch riêng với thư viện .NET Framework 4.7.2. Các trang ASPX, Master và ASCX đã được kiểm tra bằng công cụ biên dịch ASP.NET trên bản sao tối giản. Vẫn cần chạy solution đầy đủ trong Visual Studio để xác nhận các gói NuGet và hiển thị thực tế trên trình duyệt.
