# 🚀 Smart Library Management System - Backend

## ASP.NET Core .NET 10 Enterprise-Grade Backend

A complete backend for a Smart Library Management SaaS Platform built with ASP.NET Core .NET 10 following Clean Architecture principles.

## 📁 Project Structure

### **LMS_Domain** - Domain Layer
- **Entities**: Core business entities
  - Institution, Branch, Library
  - User, Role, Permission
  - Student, Seat, Subscription
  - Payment, Attendance, Notification
  - Book, ActivityLog
- **Enums**: Business domain enumerations
  - RoleEnum, SeatStatusEnum, SubscriptionStatusEnum
  - AttendanceStatusEnum, PaymentStatusEnum, NotificationTypeEnum
- **Interfaces**: Domain interfaces (IRepository, IUnitOfWork)
- **Common**: Base classes and common utilities

### **LMS_Application** - Application Layer (Coming next)
- **DTOs**: Data Transfer Objects
- **Features**: CQRS handlers and commands/queries
- **Services**: Business logic services
- **Validators**: FluentValidation validators
- **MappingProfiles**: AutoMapper profiles

### **LMS_Infrastructure** - Infrastructure Layer (Coming next)
- **Data**: DbContext and database configuration
- **Repositories**: Repository implementations
- **UnitOfWork**: Unit of Work pattern implementation
- **ExternalServices**: Third-party integrations
- **Caching**: Redis caching implementation

### **LMS_API** - Presentation Layer (Coming next)
- **Controllers**: API endpoints
- **Middleware**: Custom middleware
- **Hubs**: SignalR hubs for real-time features
- **Security**: JWT authentication, authorization
- **Localization**: Multi-language support

### **LMS_Shared** - Shared/Common Layer
- **Constants**: Application constants
- **Exceptions**: Custom exceptions
- **Utilities**: Helper utilities and Result wrapper

## 🏗️ Architecture Highlights

✅ **Clean Architecture** - Separation of concerns
✅ **Multi-Tenant Support** - Institutional hierarchy
✅ **RBAC** - 11 built-in roles with custom role creation
✅ **Audit Logging** - Complete activity tracking
✅ **Entity Relationships** - Properly normalized database schema
✅ **Base Entity Pattern** - Consistent audit fields (CreatedAt, UpdatedAt, etc.)

## 📐 Multi-Tenant Hierarchy

```
Institution
├── Branch
│   └── Library
│       ├── Seat
│       └── Student
│           ├── Subscription
│           ├── Payment
│           └── Attendance
└── User
    ├── Role
    └── Permission
```

## 🔐 Roles

1. **SuperAdmin** - System-wide access
2. **InstitutionAdmin** - Institution-level admin
3. **InstitutionManager** - Institution manager
4. **BranchAdmin** - Branch-level admin
5. **BranchManager** - Branch manager
6. **LibrarianAdmin** - Library admin
7. **LibrarianManager** - Library manager
8. **Librarian** - Librarian operations
9. **Teacher** - Teacher access
10. **Member** - Member/Student access
11. **User** - Basic user access

## 📊 Core Entities

### Multi-Tenant
- **Institution** - Main tenant organization
- **Branch** - Sub-divisions
- **Library** - Sub-divisions of branches

### Access & Security
- **User** - System users with JWT tokens
- **Role** - User roles with custom permissions
- **Permission** - Module and action-based permissions
- **UserRole** - User-Role mapping
- **RolePermission** - Role-Permission mapping

### Student Management
- **Student** - Student members with enrollment
- **Seat** - Physical seat allocation and status tracking
- **Subscription** - Flexible subscription plans
- **Payment** - Payment transactions
- **Attendance** - QR-based attendance tracking

### Operational
- **Book** - Library inventory management
- **Notification** - Real-time notifications
- **ActivityLog** - Complete audit trail

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server
- Redis (optional, for caching)

### Installation

```bash
# Clone the repository
git clone https://github.com/ErYogeshYadav/SmartLibraryManagementSystem.git

# Navigate to project
cd SmartLibraryManagementSystem

# Restore packages
dotnet restore

# Build solution
dotnet build
```

## 📝 Next Steps

1. **Infrastructure Layer** - Database context, migrations, repositories
2. **Application Layer** - DTOs, services, validators
3. **API Layer** - Controllers, middleware, security
4. **Integration** - SignalR, Hangfire, Redis setup
5. **Testing** - Unit and integration tests

## 📚 Technology Stack

- **Framework**: ASP.NET Core .NET 10
- **ORM**: Entity Framework Core
- **Database**: SQL Server
- **Patterns**: CQRS, Repository, Unit of Work, Clean Architecture
- **Logging**: Serilog
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Real-time**: SignalR
- **Background Jobs**: Hangfire
- **Caching**: Redis
- **Authentication**: JWT

## 📄 License

This project is licensed under the MIT License.
