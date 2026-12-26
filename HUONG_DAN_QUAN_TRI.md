# MediaNews — Giai đoạn 4

## Mở khu vực quản trị

1. Mở `MediaNews.sln` trong Visual Studio.
2. Kiểm tra `MediaNews/Web.config` đang trỏ đến instance SQL Server chứa database `MediaNews`.
3. Chọn **Build → Rebuild Solution** rồi nhấn **Ctrl+F5** từ `Default.aspx`.
4. Ở cuối trang độc giả, bấm **Quản trị**. Bạn cũng có thể mở đường dẫn `/Admin/Default.aspx` trên địa chỉ website đang chạy.

## Các màn hình

- **Tổng quan** hiển thị số bài, số chuyên mục và các bài gần đây.
- **Bài viết** hiển thị danh sách. Nhập từ khóa rồi bấm **Tìm**. Các nút **Thêm bài viết**, **Sửa**, **Xóa** mở màn hình tương ứng.
- **Thêm / sửa bài** dùng chung một biểu mẫu. Khi sửa, đường dẫn có thêm `id` của bài. Nhập tiêu đề, tóm tắt, nội dung, chuyên mục, đường dẫn ảnh và ngày đăng rồi bấm **Lưu bài viết**.
- **Xóa** mở trang xác nhận. Chỉ khi bấm **Xác nhận xóa**, bài mới bị xóa khỏi SQL Server. Nút **Hủy** quay về danh sách.
- **Chuyên mục** có biểu mẫu thêm và nút sửa tên. Mã đường dẫn được tạo khi thêm và giữ nguyên khi đổi tên.

## Thử bằng một bài mẫu riêng

1. Mở **Chuyên mục**, thêm một tên mới để thử.
2. Mở **Bài viết → Thêm bài viết**. Chọn chuyên mục vừa tạo và nhập các trường.
3. Đường dẫn ảnh mẫu là `~/Content/Images/city.svg`. Muốn dùng ảnh khác, hãy đặt file ảnh trong `MediaNews/Content/Images/` rồi nhập đường dẫn tương ứng. Biểu mẫu hiện dùng đường dẫn ảnh.
4. Lưu bài. Mở trang độc giả, chọn chuyên mục và tìm tiêu đề để đối chiếu.
5. Sửa tiêu đề trong quản trị, lưu rồi tìm lại ở trang độc giả.
6. Bấm **Xóa**, đọc trang xác nhận và chọn **Hủy** để thử quay lại. Mở lại và bấm **Xác nhận xóa** nếu bạn muốn xóa bài thử.
7. Trong SSMS, kết nối `.\SQLEXPRESS` nếu bạn đang dùng cấu hình mặc định. Mở **Databases → MediaNews → Tables**, nhấp phải `dbo.Articles` hoặc `dbo.Categories` rồi chọn **Select Top 1000 Rows**.

## File quan trọng

| File | Vai trò |
|---|---|
| `Admin/Admin.Master` | Khung và menu chung của quản trị |
| `Admin/admin.css` | Màu sắc, biểu mẫu và bố cục trên máy tính, điện thoại |
| `Admin/Default.aspx` | Tổng quan |
| `Admin/Articles.aspx` | Danh sách và tìm bài |
| `Admin/ArticleEdit.aspx` | Biểu mẫu thêm và sửa |
| `Admin/ArticleDelete.aspx` | Trang xác nhận xóa |
| `Admin/Categories.aspx` | Thêm và sửa chuyên mục |
| Các file `.aspx.vb` | Xử lý nút bấm và dữ liệu phía server |
| Các file `.designer.vb` | Khai báo control cho mã VB |
| `NewsAdminRepository.vb` | Các lệnh thêm, sửa, xóa trong SQL Server |
| `NewsRepository.vb` | Các hàm đọc dữ liệu cho cả hai khu vực |

## Luồng lưu bài

1. Người dùng nhập dữ liệu trên trang quản trị rồi bấm Lưu.
2. Mã VB đọc biểu mẫu và kiểm tra các trường bắt buộc.
3. `NewsAdminRepository.SaveArticle` ghi vào bảng `Articles`. Mã chuyên mục liên kết với bảng `Categories`.
4. Website chuyển về danh sách. Trang độc giả đọc lại SQL Server nên thấy dữ liệu mới khi tải lại.

Luồng sửa dùng mã bài để cập nhật bản ghi. Luồng xóa mở trang xác nhận trước, sau đó gọi `DeleteArticle` khi người dùng xác nhận.

## Ghi chú phạm vi

Giai đoạn này tập trung vào quản lý nội dung. Trang đăng nhập và phân quyền quản trị chưa được triển khai. Khu vực quản trị hiện phù hợp để chạy bài tập trên máy phát triển.
