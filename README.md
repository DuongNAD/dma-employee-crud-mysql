# DMA - Employee - CRUD (MySQL)

Ứng dụng CRUD quản lý nhân viên (ASP.NET Core .NET 8 + MySQL + giao diện HTML/JS).

## Cài đặt CSDL

Chạy file `Database/setup.sql` trên MySQL (cập nhật `ConnectionStrings:Default` trong `appsettings.json` nếu mật khẩu khác rỗng).

## Chạy chương trình

```bash
dotnet run
```

Mở `http://localhost:5002` trên trình duyệt hoặc gọi trực tiếp API:

- `GET /api/employees`
- `GET /api/employees/{id}`
- `POST /api/employees`
- `PUT /api/employees/{id}`
- `DELETE /api/employees/{id}`
