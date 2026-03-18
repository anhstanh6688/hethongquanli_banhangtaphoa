# Hệ Thống Quản Lý Bán Hàng Tạp Hóa Tại Gia

## 1. Giới thiệu
Đây là phần mềm quản lý cửa hàng tạp hóa tại gia, được thiết kế chuyên biệt cho các hộ kinh doanh gia đình nhỏ gọn, dễ thao tác, nhanh chóng. 
Phần mềm sử dụng mô hình kiến trúc 3 lớp (GUI - BLL - DAL) bằng ngôn ngữ **C# WinForms (.NET 9)** và cơ sở dữ liệu **MySQL**.

## 2. Các module đã hoàn thiện trong phiên bản này:
1. **Kiến trúc & Database**: Hoàn thiện toàn bộ thiết kế cơ sở dữ liệu (các bảng sản phẩm, nhóm hàng, khách hàng, nhà cung cấp, hóa đơn, nhập hàng, công nợ, thu chi...).
2. **Xác thực (Đăng nhập)**: Bảo mật phân quyền tĩnh với các role từ CSDL (MD5).
3. **Dashboard Màn Hình Chính**: Bảng điều khiển phẳng (Flat UI), không viền, đẹp mắt và trực quan.
4. **POS (Bán Hàng Tại Quầy)**: Hỗ trợ quét mã vạch, tự động thêm sản phẩm, tính tổng tiền, tiền thối lại cho khách. Dùng phím tắt `F9` để thanh toán nhanh. Áp dụng transaction trừ tồn kho tự động.
5. **Nhập Hàng (Purchase)**: Nhập sản phẩm từ nhà cung cấp, cộng trực tiếp vào tồn kho, tính toán lại giá nhập trung bình. Tự động ghi nhận transaction vào lịch sử kho.
6. **Danh sách Sản Phẩm**: Hiển thị lưới dữ liệu sản phẩm, tìm kiếm từ khóa hiện đại.

*(Các module Công Nợ, Thu Chi, Kiểm Kê đã có sẵn DTO và khung Model/DAL đầy đủ để mở rộng trong các Phase tiếp theo).*

## 3. Hướng dẫn Cài Đặt và Chạy Project

### Bắt buộc:
1. Máy tính phải cài đặt **XAMPP** (để chạy MySQL).
2. Tải và cài đặt **.NET 9.0 SDK** (nếu chưa có).

### Bước 1: Khởi tạo Database MySQL
1. Bật **XAMPP Control Panel**, nhấn `Start` cho module **MySQL**.
2. Mở Command Prompt hoặc PowerShell tại thư mục dự án và chạy lệnh sau để import cơ sở dữ liệu mẫu:
   ```bash
   C:\xampp\mysql\bin\mysql.exe -u root < grocery_store.sql
   ```
   *(Hoặc bạn có thể mở phpMyAdmin tại `http://localhost/phpmyadmin`, tạo database tên `grocery_store` dạng `utf8mb4_unicode_ci` rồi Import file `grocery_store.sql` vào).*

### Bước 2: Build và chạy ứng dụng C#
1. Mở Terminal / PowerShell tại thư mục `C:\xampp\htdocs\hethongquanliBanHangTapHoa`.
2. (Tùy chọn) Chạy lệnh Khôi phục package:
   ```bash
   dotnet restore
   ```
3. Chạy phần mềm:
   ```bash
   dotnet run
   ```
   Hoặc mở file `GroceryStore.csproj` bằng **Visual Studio 2022** và nhấn `F5` để chạy.

### Bước 3: Tài khoản Đăng Nhập
Sử dụng tài khoản có sẵn trong Database mẫu:
- **Tên đăng nhập:** `admin`
- **Mật khẩu:** `123456`

*(Role: Chủ cửa hàng)*

---
**Lưu ý Phát Triển:**
Kiến trúc đã được chia file rõ ràng thành các thư mục `DAL`, `BLL`, `DTO`, `GUI`. Bạn có thể dễ dàng mở rộng form mới bằng cách copy template code từ `ProductListForm.cs` hoặc `POSForm.cs`. 
Thiết kế tập trung vào "Flat UI", không gradient, không shadow, đảm bảo tốc độ rendering trên WinForms là nhanh và nhẹ nhất.
