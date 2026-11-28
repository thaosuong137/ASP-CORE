# CINESTORE – WEBSITE BÁN PHIM ASP.NET CORE MVC

## 1. Thông tin sinh viên

- **Họ và tên:** Đặng Thị Thảo Sương
- **MSSV:** 31241023887
- **Trường:** Đại học Kinh tế Thành phố Hồ Chí Minh (UEH)
- **Học phần:** Phát triển ứng dụng Thương mại điện tử
- **Giảng viên:** TS. Nguyễn Mạnh Tuấn

## 2. Giới thiệu dự án

CineStore là website bán phim được xây dựng bằng ASP.NET Core MVC, hỗ trợ người dùng tìm hiểu thông tin phim, lựa chọn sản phẩm, quản lý giỏ hàng và thực hiện đặt hàng trực tuyến.

Dự án được thực hiện nhằm vận dụng kiến thức về phát triển ứng dụng web, xây dựng mô hình MVC, kết nối cơ sở dữ liệu, quản lý người dùng và triển khai ứng dụng trên môi trường hosting thực tế.

**Website trực tuyến:** 
http://uehptudw31241023887.somee.com hoặc http://www.uehptudw31241023887.somee.com

## 3. Công nghệ sử dụng

| Công nghệ | Mục đích sử dụng |
|---|---|
| ASP.NET Core MVC (.NET 10) | Xây dựng ứng dụng web |
| C# | Xử lý nghiệp vụ |
| Entity Framework Core | Truy vấn và quản lý dữ liệu |
| Microsoft SQL Server | Lưu trữ cơ sở dữ liệu |
| ASP.NET Core Identity | Đăng ký và đăng nhập |
| Razor View | Xây dựng giao diện |
| HTML, CSS, JavaScript, Bootstrap | Thiết kế giao diện website |
| Session và Newtonsoft.Json | Quản lý giỏ hàng |
| Gmail SMTP | Gửi email xác nhận đơn hàng |
| Somee | Hosting website và cơ sở dữ liệu |
| GitHub | Quản lý và lưu trữ mã nguồn |

## 4. Các chức năng chính

- Đăng ký và đăng nhập tài khoản.
- Hiển thị danh sách và thông tin chi tiết phim.
- Thêm, xem, chỉnh sửa và xóa phim (CRUD).
- Quản lý thể loại phim.
- Tải lên và hiển thị hình ảnh sản phẩm.
- Kiểm tra tính hợp lệ của dữ liệu nhập.
- Thêm sản phẩm vào giỏ hàng.
- Quản lý số lượng, xóa sản phẩm và tính tổng tiền.
- Nhập thông tin giao hàng và xác nhận đặt hàng.
- Lưu thông tin hóa đơn và chi tiết hóa đơn.
- Gửi email xác nhận đơn hàng.
- Triển khai website trên hosting Somee.

## 5. Cấu trúc thư mục

| Thư mục/File | Nội dung |
|---|---|
| SourceCode/ | Toàn bộ mã nguồn dự án |
| SourceCode/Areas/ | Quản lý chức năng Identity |
| SourceCode/Controllers/ | Xử lý yêu cầu và nghiệp vụ |
| SourceCode/Models/ | Các mô hình dữ liệu |
| SourceCode/Views/ | Giao diện website |
| SourceCode/Data/ | DbContext và Migrations |
| SourceCode/Extension/ | Xử lý Session và gửi email |
| SourceCode/Validation/ | Kiểm tra dữ liệu |
| SourceCode/wwwroot/ | CSS, JavaScript và hình ảnh |
| SourceCode/Program.cs | Cấu hình ứng dụng |
| SourceCode/appsettings.example.json | Mẫu cấu hình kết nối |
| Report/ | Báo cáo bài tập và hình ảnh minh chứng |
| README.md | Tài liệu giới thiệu dự án |
| .gitignore | Danh sách file không đưa lên GitHub |

## 6. Hướng dẫn cài đặt và chạy dự án

### Yêu cầu môi trường

- .NET 10 SDK.
- Visual Studio Code hoặc Visual Studio.
- Microsoft SQL Server hoặc cơ sở dữ liệu SQL Server trên hosting.

### Các bước thực hiện

**Bước 1:** Clone hoặc tải mã nguồn từ repository GitHub.

**Bước 2:** Mở thư mục SourceCode bằng Visual Studio Code.

**Bước 3:** Sao chép file appsettings.example.json thành appsettings.json và điền thông tin kết nối SQL Server, địa chỉ email và Gmail App Password của cá nhân.

**Bước 4:** Khôi phục các thư viện bằng lệnh:

`dotnet restore`

**Bước 5:** Cài đặt công cụ Entity Framework Core nếu chưa có:

`dotnet tool install --global dotnet-ef --version 10.0.*`

**Bước 6:** Khởi tạo hoặc cập nhật cơ sở dữ liệu:

`dotnet ef database update`

**Bước 7:** Chạy ứng dụng:

`dotnet run --launch-profile https`

**Bước 8:** Truy cập địa chỉ localhost được hiển thị trong Terminal để sử dụng website.

## 7. Triển khai website

Website được triển khai trên hosting Somee và kết nối với cơ sở dữ liệu Microsoft SQL Server trực tuyến.

Trong quá trình triển khai, dung lượng bản Publish ban đầu vượt giới hạn lưu trữ 150 MB của hosting. Để khắc phục, một bản sao Publish dành riêng cho Windows Server được tạo và tối ưu bằng cách loại bỏ các thư viện dành riêng cho Linux và macOS.

Sau khi kiểm tra khả năng hoạt động của bản sao trên máy tính, website được tải lên và triển khai thành công trên Somee. Toàn bộ mã nguồn và các package của dự án gốc được giữ nguyên.

## 8. Bảo mật thông tin

Repository không công khai mật khẩu cơ sở dữ liệu, Gmail App Password hoặc các thông tin kết nối cá nhân.

File appsettings.example.json được cung cấp để hỗ trợ cấu hình ứng dụng. Các file chứa thông tin bảo mật và thư mục build, publish được loại trừ thông qua .gitignore.

## 9. Kết luận

Thông qua bài tập, sinh viên đã thực hành xây dựng một ứng dụng thương mại điện tử bằng ASP.NET Core MVC, kết nối cơ sở dữ liệu SQL Server, phát triển các chức năng quản lý sản phẩm, giỏ hàng, đặt hàng và gửi email xác nhận.

Dự án cũng giúp củng cố kiến thức về tổ chức mã nguồn, xử lý lỗi, bảo mật thông tin và triển khai website trên môi trường thực tế.
