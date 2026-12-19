# Bookly — Professional SaaS Appointment Booking Platform

Bookly is a high-performance, multi-tenant appointment scheduling system built with ASP.NET Core 8. It provides a complete separation of concerns between administrative management and customer booking experiences, tailored for a professional graduation project or portfolio piece.

## 🚀 Key Features

### 🏢 Multi-Tenant Administrative Portal
- **Data Isolation**: Every admin has a completely private workspace. They only see their own categories, appointments, bookings, and waitlists.
- **Advanced Analytics**: Interactive dashboards using **Chart.js** to visualize booking trends and service distribution.
- **Management Suite**: Full CRUD operations for categories and appointments, with status toggles and availability controls.
- **Waitlist Intelligence**: Automatic promotion system that fills cancelled slots instantly from the queue.

### 👤 Premium User Experience
- **Discovery Hub**: A beautiful, categorized interface for finding and booking available services.
- **Modern Dashboard**: Tabbed interface to manage upcoming sessions, history, and waitlist positions with real-time countdown timers.
- **Real-Time Notifications**: Instant alerts for booking confirmations, cancellations, and waitlist promotions.
- **Profile Management**: Self-service profile updates, password changes, and avatar uploads.

### 🛡️ Security & Performance
- **Role-Based Access Control (RBAC)**: Strict enforcement of Admin and User roles using ASP.NET Identity.
- **Secure Registration**: Admin accounts are protected by a mandatory secret key system.
- **Radical UI Separation**: Distinct layouts for Admins (Sidebar) and Users (Consumer Top-Nav).
- **Anti-Forgery & Validation**: Global CSRF protection and robust server-side input validation.

## 🛠️ Technology Stack
- **Framework**: ASP.NET Core MVC (.NET 8)
- **Database**: SQL Server with Entity Framework Core (Code First)
- **Security**: ASP.NET Identity & Role-Based Authorization
- **Frontend**: Bootstrap 5, FontAwesome 6, jQuery, Chart.js
- **Services**: Custom File Storage Service, Waitlist Management Service

## 📦 Setup & Installation

1. **Clone the repository**:
   ```bash
   git clone [repository-url]
   ```

2. **Database Configuration**:
   Update the connection string in `appsettings.json` to point to your local SQL Server instance.

3. **Run Migrations**:
   ```bash
   dotnet ef database update
   ```

4. **Run the Application**:
   The database will be automatically seeded with professional test accounts on first run.

## 🧪 Demo Accounts

| Role  | Email | Password |
| ------------- | ------------- | ------------- |
| **Admin**  | `admin@test.com`  | `Password123!` |
| **User**  | `user@test.com`  | `Password123!` |

---
*Created as a Professional Graduation Project by Antigravity AI.*
