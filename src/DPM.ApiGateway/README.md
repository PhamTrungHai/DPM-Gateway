# DPM API Gateway
## 1. Tổng quan

`DPM.ApiGateway` là **API Gateway trung tâm** của hệ thống DPM, đóng vai trò:

* **Single Entry Point** cho toàn bộ client
* **Security Boundary** (Authentication / Authorization)
* **Tenant & User Context Adapter**
* **HTTP Reverse Proxy** cho backend services

Gateway **không chứa business logic** và **không truy cập database nghiệp vụ**.

Kiến trúc được xây dựng theo mô hình **Claims-based Routing for SaaS** của Microsoft và sử dụng **YARP Reverse Proxy**.

---

## 2. Mục tiêu thiết kế

* Tách biệt rõ ràng giữa:

  * Security
  * Routing
  * Business
* Đảm bảo backend services:

  * Chỉ nhận HTTP request
  * Không xử lý JWT
  * Không phụ thuộc Identity Provider
* Đảm bảo tenant **không thể bị giả mạo từ client**

---

## 3. Responsibility (Gateway chịu trách nhiệm)

### 3.1 Single Entry Point

* Mọi request từ client **phải đi qua Gateway**
* Backend services không được expose public

---

### 3.2 JWT Authentication

* Gateway validate JWT:

  * Signature
  * Issuer (`Authority`)
  * Audience
  * Expiry
* Request không hợp lệ bị reject **trước khi routing**

> Backend **không validate JWT** và **không biết Identity Provider**

---

### 3.3 Hybrid Tenant Resolution (Subdomain + JWT)

* Primary Resolution (Định danh): Tenant được xác định bởi Subdomain ({tenant}.api.dpm.com).
* Security Check (Bảo mật):
  * Nếu request có JWT (Authenticated), Gateway BẮT BUỘC so sánh Subdomain Tenant và JWT Tenant Claim.
  * Nếu sai lệch -> Reject 403.
* Mục đích: Đảm bảo tính toàn vẹn, user không thể dùng Token của Tenant A để gọi vào đường dẫn của Tenant B.

---

### 3.4 Inject User & Tenant Context

Gateway chuyển đổi **Security Context → Transport Context** cho backend thông qua HTTP Header:

| Header             | Nguồn           | Mục đích             |
| ------------------ | --------------- | -------------------- |
| `X-User-Id`        | JWT `sub`       | Định danh user       |
| `X-Tenant`         | JWT `tenant_id` | Định danh tenant     |
| `X-Roles`          | JWT `roles`     | Authorization nội bộ |
| `X-Correlation-Id` | Generated       | Tracing              |

> Backend chỉ đọc header, **không đọc JWT**

---

### 3.5 HTTP Routing bằng YARP

* Gateway dùng **YARP Reverse Proxy**
* Thực hiện:

  * Routing
  * Header transformation
* Không xử lý nghiệp vụ

---

## 4. Kiến trúc xử lý request

```
Client
  ↓
DPM API Gateway
  ├─ Exception Handling
  ├─ CorrelationId
  ├─ JWT Authentication
  ├─ Claims Extraction
  ├─ Header Injection (YARP Transform)
  ├─ Claims-based Routing
  ↓
Backend Service (HTTP only)
```

---

## 5. Middleware vs Transform (QUAN TRỌNG)

### 5.1 Middleware dùng cho gì?

Middleware chỉ dùng cho **cross-cutting concern**:

* Exception handling
* CorrelationId
* Authentication / Authorization

---

### 5.2 Vì sao KHÔNG có Tenant/User Middleware?

Tenant & User context:

* Chỉ cần khi **forward request**
* Không cần cho `/health` hoặc controller nội bộ

➡️ Vì vậy:

* Tenant/User context được xử lý ở **YARP Transform**
* Không dùng `TenantResolutionMiddleware`
* Không dùng `UserContextMiddleware`

Đây là **chủ đích kiến trúc**, không phải thiếu sót.

---

## 6. Cấu trúc thư mục

```
DPM.ApiGateway
│
├── Security/        # JWT, Claims
├── Tenant/          # Tenant resolution (claims-based)
├── Routing/         # YARP transforms & routing
├── Middleware/      # Cross-cutting concerns
├── Controllers/     # Health / Infra endpoints
└── Observability/   # Logging, tracing
```

Mỗi folder **chỉ có 1 trách nhiệm**.

---

## 7. Nguyên tắc bảo mật

| Nguyên tắc                          | Áp dụng |
| ----------------------------------- | ------- |
| Zero-Trust Client                   | ✔       |
| Trust JWT only                      | ✔       |
| Gateway as Policy Enforcement Point | ✔       |
| Backend isolated                    | ✔       |

---

## 8. Quy tắc phát triển (BẮT BUỘC)

### 8.1 KHÔNG được làm

* Không thêm business logic vào Gateway
* Không đọc JWT trong backend
* Không lấy tenant từ header client

### 8.2 ĐƯỢC phép làm

* Thêm transform
* Thêm routing policy
* Thêm observability

---

## 11. Kết luận

`DPM.ApiGateway` là:

* **Security & Routing Boundary**
* **Anti-corruption Layer** giữa client và backend
* **Trung tâm kiểm soát SaaS multi-tenant**

Backend services:

* Đơn giản
* HTTP-only
* Tập trung nghiệp vụ
