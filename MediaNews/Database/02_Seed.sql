-- Chạy sau 01_CreateDatabase.sql. Có thể chạy lại mà không chèn trùng.
USE [MediaNews];
GO

-- Danh mục
INSERT INTO dbo.Categories (Name, CategoryKey)
SELECT N'Thời sự', 'Thoi-su'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryKey = 'Thoi-su');

INSERT INTO dbo.Categories (Name, CategoryKey)
SELECT N'Công nghệ', 'Cong-nghe'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryKey = 'Cong-nghe');

INSERT INTO dbo.Categories (Name, CategoryKey)
SELECT N'Kinh tế', 'Kinh-te'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryKey = 'Kinh-te');

INSERT INTO dbo.Categories (Name, CategoryKey)
SELECT N'Văn hóa', 'Van-hoa'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryKey = 'Van-hoa');

INSERT INTO dbo.Categories (Name, CategoryKey)
SELECT N'Đời sống', 'Doi-song'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryKey = 'Doi-song');

-- Bài viết mẫu
INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published)
SELECT 'do-thi-xanh', c.Id,
       N'Đô thị xanh và hành trình đổi mới không gian sống',
       N'Những ý tưởng quy hoạch mới đang mở ra hướng phát triển bền vững cho các thành phố Việt Nam.',
       N'Không gian xanh, giao thông công cộng và các khu dân cư kết nối là những yếu tố được quan tâm trong hành trình đổi mới đô thị. Việc lắng nghe người dân giúp các ý tưởng quy hoạch gần hơn với nhu cầu thực tế.',
       N'~/Content/Images/city.svg', '2026-12-26'
FROM dbo.Categories AS c
WHERE c.CategoryKey = 'Thoi-su'
  AND NOT EXISTS (SELECT 1 FROM dbo.Articles WHERE Slug = 'do-thi-xanh');

INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published)
SELECT 'cong-nghe-so', c.Id,
       N'Công nghệ số thay đổi cách chúng ta làm việc',
       N'Các công cụ cộng tác đang giúp đội ngũ kết nối linh hoạt và hiệu quả hơn.',
       N'Từ tài liệu dùng chung đến các cuộc họp trực tuyến, công cụ số tạo điều kiện cho nhóm làm việc ở nhiều địa điểm. Quy trình rõ ràng giúp mọi người sử dụng các công cụ này hiệu quả hơn.',
       N'~/Content/Images/tech.svg', '2026-12-25'
FROM dbo.Categories AS c
WHERE c.CategoryKey = 'Cong-nghe'
  AND NOT EXISTS (SELECT 1 FROM dbo.Articles WHERE Slug = 'cong-nghe-so');

INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published)
SELECT 'doanh-nghiep-tre', c.Id,
       N'Doanh nghiệp trẻ tìm cơ hội từ thị trường nội địa',
       N'Sự thấu hiểu người tiêu dùng trở thành lợi thế của nhiều thương hiệu mới.',
       N'Nhiều nhóm khởi nghiệp tập trung vào sản phẩm đáp ứng nhu cầu hằng ngày. Việc thử nghiệm quy mô nhỏ và thu thập phản hồi giúp họ điều chỉnh sản phẩm trước khi mở rộng.',
       N'~/Content/Images/economy.svg', '2026-12-24'
FROM dbo.Categories AS c
WHERE c.CategoryKey = 'Kinh-te'
  AND NOT EXISTS (SELECT 1 FROM dbo.Articles WHERE Slug = 'doanh-nghiep-tre');

INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published)
SELECT 'khong-gian-sang-tao', c.Id,
       N'Không gian sáng tạo đưa nghệ thuật đến gần cộng đồng',
       N'Những địa điểm giao lưu mới mang đến nhiều trải nghiệm văn hóa cho người trẻ.',
       N'Các buổi triển lãm và workshop tạo cơ hội để nghệ sĩ gặp gỡ công chúng. Những hoạt động nhỏ cũng góp phần nuôi dưỡng thói quen thưởng thức nghệ thuật trong cộng đồng.',
       N'~/Content/Images/art.svg', '2026-12-23'
FROM dbo.Categories AS c
WHERE c.CategoryKey = 'Van-hoa'
  AND NOT EXISTS (SELECT 1 FROM dbo.Articles WHERE Slug = 'khong-gian-sang-tao');

INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published)
SELECT 'khoang-xanh', c.Id,
       N'Một ngày chậm rãi giữa những khoảng xanh',
       N'Công viên và vườn cộng đồng mang lại những phút nghỉ ngơi giữa nhịp sống đô thị.',
       N'Một buổi đi bộ trong công viên là cách đơn giản để dành thời gian ngoài trời. Các vườn cộng đồng còn là nơi hàng xóm cùng chăm cây và chia sẻ kinh nghiệm.',
       N'~/Content/Images/green.svg', '2026-12-22'
FROM dbo.Categories AS c
WHERE c.CategoryKey = 'Doi-song'
  AND NOT EXISTS (SELECT 1 FROM dbo.Articles WHERE Slug = 'khoang-xanh');

INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published)
SELECT 'giao-thong-cong-cong', c.Id,
       N'Giao thông công cộng hướng đến trải nghiệm thuận tiện',
       N'Kết nối các tuyến và cải thiện điểm dừng là những ưu tiên đáng chú ý.',
       N'Thông tin tuyến rõ ràng và điểm dừng dễ tiếp cận giúp hành khách lập kế hoạch di chuyển. Kết nối giữa các phương thức vận tải cũng góp phần tạo hành trình liền mạch.',
       N'~/Content/Images/city.svg', '2026-12-21'
FROM dbo.Categories AS c
WHERE c.CategoryKey = 'Thoi-su'
  AND NOT EXISTS (SELECT 1 FROM dbo.Articles WHERE Slug = 'giao-thong-cong-cong');


