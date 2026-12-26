# GuideTar — Web Hỗ Trợ Học Guitar

## 👨‍💻 Thông tin đồ án

- **Học phần:** Đồ án cơ sở ngành
- **Sinh viên thực hiện:** Võ Lê Hoàng Phúc
- **Mã số sinh viên (MSSV):** 66132892
- **Lớp:** 66.CNPM
- **Giảng viên hướng dẫn:** Ths.GV Nguyễn Hải Triều
- **Repository:** [WebHoTroHocGuitar](https://github.com/Eiskart/WebHoTroHocGuitar)

[![Live Demo](https://img.shields.io/badge/Live%20Demo-Azure%20App%20Service-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white)](https://guidetar-d9dxcyfga7fbcdbj.eastasia-01.azurewebsites.net/)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/Database-Azure%20SQL-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://azure.microsoft.com/en-us/products/azure-sql/database/)
[![CI/CD](https://img.shields.io/badge/CI%2FCD-GitHub%20Actions-2088FF?style=for-the-badge&logo=githubactions&logoColor=white)](https://github.com/Eiskart/WebHoTroHocGuitar/actions)

**GuideTar** là ứng dụng web ASP.NET Core MVC được xây dựng cho **Đồ án cơ sở ngành**. Việc tìm các bản tab thang âm đầy đủ cho từng nốt nhạc thường khá khó và dễ gây rối mắt — GuideTar giải quyết vấn đề đó bằng một cần đàn guitar tương tác theo cách lên dây chuẩn, cho phép người học xem và bấm nghe nốt nhạc trực tiếp trên trình duyệt, kết hợp cùng tính năng ghi chú học tập cá nhân.

> **Trang web trực tuyến:** [guidetar-d9dxcyfga7fbcdbj.eastasia-01.azurewebsites.net](https://guidetar-d9dxcyfga7fbcdbj.eastasia-01.azurewebsites.net/)

---

## Tính năng nổi bật

- **Cần đàn Guitar tương tác:** Mô phỏng cần đàn guitar với **cách lên dây chuẩn (E–A–D–G–B–E)**. Mỗi nút trên cần đàn đều hiển thị tên nốt và phát ra âm thanh tương ứng khi bấm.
- **Chuyển đổi ký hiệu nốt:** Khi chuyển sang tiếng Việt, tên nốt có thể đổi giữa ký hiệu chữ cái và ký hiệu xướng âm solfège.
- **Ghi chú học tập:** Tab ghi chú riêng để lưu lại bài tập, hợp âm hoặc nhắc nhở trong quá trình luyện tập — hỗ trợ đầy đủ các thao tác **Danh sách (Index), Thêm (Create), Sửa (Edit) và Xóa (Delete)**.
- **Tài khoản người dùng:** Đăng ký, đăng nhập và quản lý phiên làm việc tại tab **User** cùng nút đăng xuất.

---

## Hình ảnh minh họa

<img width="959" height="444" alt="Screenshot 2026-12-26 203946" src="https://github.com/user-attachments/assets/8f57e517-ac40-4350-895b-c3d4569c3345" /> 
<img width="959" height="444" alt="Screenshot 2026-12-26 204011" src="https://github.com/user-attachments/assets/a3bfe0d0-20c8-4c01-b676-e45f3556071b" /> 

---

## Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| **Framework** | ASP.NET Core MVC (.NET 10) |
| **Cơ sở dữ liệu** | SQL Server / Azure SQL Database |
| **Triển khai** | Azure App Service |

---

## Chạy dự án trên máy cá nhân

1. **Tải mã nguồn (Clone repository)**
   ```bash
   git clone [https://github.com/Eiskart/WebHoTroHocGuitar.git](https://github.com/Eiskart/WebHoTroHocGuitar.git)
   cd WebHoTroHocGuitar
