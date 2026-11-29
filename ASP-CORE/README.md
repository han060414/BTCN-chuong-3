# ASP-CORE – Bài tập cá nhân ASP.NET Core MVC

## SalonCare – Cửa hàng sản phẩm và thiết bị salon
Ứng dụng thương mại điện tử xây dựng bằng ASP.NET Core MVC (.NET 10), C#, Entity Framework Core và SQL Server.

### Chức năng
- Trang chủ, danh sách sản phẩm, tìm kiếm và lọc theo thể loại.
- Xem chi tiết sản phẩm.
- Đăng ký/đăng nhập bằng ASP.NET Core Identity.
- Quản lý sản phẩm và thể loại: thêm, xem, sửa, xóa (yêu cầu đăng nhập).
- Upload ảnh sản phẩm (JPG, PNG, WEBP, GIF, tối đa 5 MB).
- Giỏ hàng Session: thêm, cập nhật số lượng, xóa, tính tổng.
- Checkout: kiểm tra thông tin, tồn kho, lưu đơn hàng và chi tiết vào SQL Server.
- Gửi email xác nhận nếu đã cấu hình Gmail App Password.

### Công nghệ và yêu cầu
- .NET 10 SDK, VS Code, C# Dev Kit.
- SQL Server (LocalDB/Express hoặc SQL Server trên Somee).
- Entity Framework Core 10, ASP.NET Core Identity, Session.

### Cách chạy trên Windows
Mở Terminal tại thư mục `ASP-CORE/SourceCode/SalonCare`:
```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Mở địa chỉ HTTPS được in ở dòng `Now listening on`.

Mặc định, dự án dùng LocalDB:
`Server=(localdb)\MSSQLLocalDB;Database=SalonCareDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

### Dùng SQL Server trên Somee
Không ghi thông tin đăng nhập thật vào GitHub. Đặt biến môi trường trong Terminal (thay các giá trị bằng thông tin của riêng bạn):
```powershell
$env:ConnectionStrings__DefaultConnection = "workstation id=YOUR_DB.mssql.somee.com;packet size=4096;user id=YOUR_LOGIN;pwd=YOUR_PASSWORD;data source=YOUR_DB.mssql.somee.com;persist security info=False;initial catalog=YOUR_DB;TrustServerCertificate=True"
```
Sau đó chạy migration và cập nhật CSDL trong thư mục dự án.

### Email (không bắt buộc để lưu đơn)
Đặt biến môi trường `Email__Address` và `Email__AppPassword`. Tạo Google App Password riêng; không dùng mật khẩu Gmail thường và không commit mật khẩu.

### Dữ liệu mẫu
Lần chạy đầu sau khi tạo migration, hệ thống thêm 3 thể loại và 6 sản phẩm salon mẫu nếu CSDL chưa có thể loại.

### Cấu trúc
- `SourceCode/SalonCare`: mã nguồn MVC.
- `Report`: báo cáo Word và ảnh minh chứng thực tế.

**Lưu ý:** Ảnh minh chứng phải do sinh viên tự chụp khi chạy website. Chỉ ghi nhận hosting/email đã hoạt động sau khi kiểm thử thực tế.
