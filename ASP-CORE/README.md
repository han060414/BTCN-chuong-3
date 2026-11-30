# MovieStore – Bài tập cá nhân ASP.NET Core MVC

## 1. Mục tiêu
MovieStore là website cửa hàng trực tuyến giới thiệu và bán phim, xây dựng bằng ASP.NET Core MVC (.NET 10), C#, Entity Framework Core và SQL Server.

## 2. Chức năng
- Quản lý phim: thêm, xem danh sách, xem chi tiết, chỉnh sửa, xóa.
- Quản lý thể loại: thêm, xem, sửa, xóa; chặn xóa thể loại đang được phim sử dụng.
- Tìm kiếm phim theo tiêu đề/tóm tắt và lọc theo thể loại.
- Upload ảnh phim (JPG, JPEG, PNG, GIF, WEBP; tối đa 5 MB), lưu đường dẫn trong CSDL và giữ ảnh cũ khi sửa mà không upload ảnh mới.
- Giỏ hàng lưu trong Session: thêm phim, cập nhật số lượng, xóa dòng hàng và tính tổng tiền.
- Checkout: nhập thông tin người nhận, lưu hóa đơn và chi tiết hóa đơn trong SQL Server.
- Gửi email xác nhận qua Gmail SMTP khi đã cấu hình App Password.
- Đăng ký/đăng nhập bằng ASP.NET Core Identity.

## 3. Công nghệ
.NET 10 SDK, ASP.NET Core MVC/Razor, Entity Framework Core 10, SQL Server, ASP.NET Core Identity, Session, Bootstrap 5.

## 4. Cấu trúc
```text
ASP-CORE/
├── README.md
├── SourceCode/
│   └── MovieStore/
│       ├── Controllers/
│       ├── Data/
│       ├── Extension/ Extensions/
│       ├── Models/
│       ├── Validation/
│       ├── Views/
│       ├── Migrations/       # Sinh sau khi chạy lệnh EF Core
│       ├── wwwroot/
│       ├── MovieStore.csproj
│       └── Program.cs
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/
```

## 5. Chuẩn bị
Cài VS Code, C# Dev Kit, .NET 10 SDK và SSMS hoặc extension MSSQL. Kiểm tra:
```powershell
dotnet --version
dotnet --list-sdks
```
Đảm bảo có SDK 10.0.xxx.

## 6. Cấu hình CSDL

### LocalDB
`appsettings.json` đang dùng LocalDB:
```text
Server=(localdb)\MSSQLLocalDB;Database=MovieStoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

### SQL Server trên Somee
Tạo database trên Somee theo các bước trong tài liệu đề. Không commit connection string có mật khẩu. Trong PowerShell tại thư mục dự án:
```powershell
$env:ConnectionStrings__DefaultConnection = "workstation id=YOUR_DB.mssql.somee.com;packet size=4096;user id=YOUR_LOGIN;pwd=YOUR_PASSWORD;data source=YOUR_DB.mssql.somee.com;persist security info=False;initial catalog=YOUR_DB;TrustServerCertificate=True"
```
Thay YOUR_* bằng thông tin DB cá nhân. Không đưa giá trị thật lên GitHub.

## 7. Khôi phục package, tạo CSDL và chạy
Mở Terminal tại `ASP-CORE/SourceCode/MovieStore`:
```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Nếu đã cài dotnet-ef thì dùng `dotnet tool update --global dotnet-ef --version 10.0.*`. Mở URL HTTPS ở dòng `Now listening on`.

## 8. Dữ liệu kiểm thử
Đề yêu cầu sinh viên tự nhập ít nhất 5 phim và 3 thể loại. Đăng ký/đăng nhập, tạo 3 thể loại trước, sau đó nhập ít nhất 5 phim. Ngày phát hành phải từ hôm nay trở đi, giá từ 5.000 đồng và xếp hạng từ 1 đến 5. Dùng poster phim có quyền sử dụng phù hợp.

## 9. Email (không bắt buộc để lưu đơn)
Bật xác minh 2 bước Google, tạo App Password, rồi đặt biến môi trường:
```powershell
$env:Email__Address = "your-email@gmail.com"
$env:Email__AppPassword = "YOUR_GOOGLE_APP_PASSWORD"
```
Không commit App Password. Việc gửi email cần kiểm thử thực tế.

## 10. Kiểm thử theo đề
Kiểm tra đăng ký/đăng nhập; thêm/xem/sửa/xóa phim và thể loại; tìm kiếm/lọc; upload ảnh; giỏ hàng (số lượng, đơn giá, tổng tiền); Checkout và dữ liệu trong các bảng HoaDons, ChiTietHoaDons, ShippingDetails; email nếu đã cấu hình. Publish và triển khai Somee theo đề, chỉ ghi URL khi đã kiểm tra website chạy thực tế.

## 11. An toàn
Không commit mật khẩu SQL Server, Gmail App Password hoặc dữ liệu cá nhân/thanh toán thật. Dùng biến môi trường hoặc secrets. Không đưa bin, obj, publish hoặc file tạm lên repository.

## 12. Triển khai trực tuyến

MovieStore đã được triển khai và kiểm tra trên nền tảng Somee.

- **Website:** http://han-moviestore.somee.com
- **Hosting:** Somee (IIS)
- **Ứng dụng:** ASP.NET Core MVC, .NET 10
- **Cơ sở dữ liệu:** SQL Server trên Somee
- **Môi trường triển khai:** Production

Sau khi publish ở cấu hình Release và tải nội dung thư mục publish lên thư mục gốc của website, hệ thống đã truy cập được qua tên miền trên. Các trang và danh sách phim cùng hình ảnh poster đã được kiểm tra hiển thị.

**Lưu ý bảo mật:** Không đưa `appsettings.Production.json`, mật khẩu SQL Server, thông tin FTP hoặc thông tin đăng nhập email lên GitHub. File cấu hình Production chỉ được lưu trên môi trường triển khai; sử dụng `appsettings.example.json` làm mẫu cấu hình.
