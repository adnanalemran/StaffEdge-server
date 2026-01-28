# StaffEdge Backend API

A comprehensive ASP.NET Core Web API for staff management system with JWT authentication, Entity Framework Core, and SQL Server.

## 🚀 Features

### Core Modules
- **Authentication & Authorization** - JWT-based auth with role-based access control
- **User Management** - Complete CRUD operations for employees and admins
- **Leave Management** - Leave requests, approvals, rejections, and balance tracking
- **Attendance Tracking** - Clock in/out with location and hours tracking
- **WorkSheet Management** - Daily work task and hours tracking with CSV import/export
- **Task Management** - Task creation, assignment, and status tracking
- **Performance Reviews** - Employee performance evaluation system
- **Announcements** - Company-wide announcements
- **Notifications** - In-app notifications system
- **Overtime Management** - Overtime requests and approvals
- **Holiday Management** - Company holiday calendar
- **Department Management** - Organizational structure
- **AI Analysis** - Data analysis and insights from database
- **Reports** - Comprehensive reporting endpoints

### Technical Features
- 🔐 **JWT Authentication** - Secure token-based authentication
- 🗄️ **Entity Framework Core** - Code-first database approach
- 📊 **SQL Server** - Relational database
- 📧 **Email Notifications** - SMTP email integration
- 🌐 **CORS Support** - Cross-origin resource sharing
- 🛡️ **Global Exception Handling** - Centralized error handling
- 📝 **API Documentation** - Scalar API documentation
- 🔒 **Role-Based Authorization** - Admin and Employee roles

## 🛠️ Tech Stack

### Core Framework
- **.NET 10.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **C#** - Programming language

### Data Access
- **Entity Framework Core 10.0** - ORM
- **SQL Server** - Database
- **Entity Framework Tools** - Migrations

### Authentication & Security
- **JWT Bearer Authentication** - Token-based auth
- **BCrypt.Net** - Password hashing

### Additional Packages
- **Scalar.AspNetCore 2.9** - API documentation
- **MailKit** - Email sending (via SMTP)

## 📦 Installation

### Prerequisites
- .NET 10.0 SDK
- SQL Server (Express, LocalDB, or full instance)
- Visual Studio 2022 or VS Code (recommended)

### Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd StaffEdge-server
   ```

2. **Configure database connection**
   
   Update `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ServerSide;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. **Configure JWT settings**
   ```json
   {
     "Jwt": {
       "Key": "YourSuperSecretKeyForJwtTokenGenerationMustBeAtLeast32CharactersLong",
       "Issuer": "ServerSideAPI",
       "Audience": "ServerSideClient",
       "ExpirationMinutes": 120
     }
   }
   ```

4. **Configure email settings** (optional)
   ```json
   {
     "Email": {
       "SmtpHost": "smtp.gmail.com",
       "SmtpPort": "587",
       "SmtpUsername": "your-email@gmail.com",
       "SmtpPassword": "your-app-password",
       "FromEmail": "your-email@gmail.com",
       "FromName": "StaffEdge"
     }
   }
   ```

5. **Run database migrations**
   ```bash
   dotnet ef database update --project src/ServerSide.DAL/ServerSide.DAL.csproj --startup-project ServerSide.csproj
   ```

6. **Run the application**
   ```bash
   dotnet run
   ```

   The API will be available at `http://localhost:5063`

## 🏗️ Project Structure

```
StaffEdge-server/
├── Controllers/              # API Controllers
│   ├── AuthController.cs
│   ├── UsersController.cs
│   ├── LeaveController.cs
│   ├── AttendanceController.cs
│   ├── WorkSheetController.cs
│   └── ...
├── Middleware/               # Custom middleware
│   └── GlobalExceptionHandlerMiddleware.cs
├── Program.cs                # Application entry point
├── appsettings.json          # Configuration
└── src/
    ├── ServerSide.DAL/       # Data Access Layer
    │   ├── Data/            # DbContext
    │   ├── Domain/          # Entity models
    │   ├── Repository/      # Repository pattern
    │   └── Interface/       # Repository interfaces
    ├── ServerSide.BLL/       # Business Logic Layer
    │   ├── Services/        # Business services
    │   ├── DTO/             # Data Transfer Objects
    │   └── Interface/       # Service interfaces
    └── ServerSide.BLL/      # Extensions
        └── Extensions/       # Service collection extensions
```

## 📡 API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/forgot-password` - Password reset request
- `POST /api/auth/reset-password` - Reset password

### Users
- `GET /api/Users` - Get all users (Admin only)
- `GET /api/Users/{id}` - Get user by ID
- `POST /api/Users` - Create user (Admin only)
- `PUT /api/Users/{id}` - Update user
- `DELETE /api/Users/{id}` - Delete user (Admin only)

### Leave Management
- `GET /api/Leave` - Get all leave requests
- `GET /api/Leave/{id}` - Get leave by ID
- `POST /api/Leave` - Create leave request
- `PUT /api/Leave/{id}` - Update leave request
- `POST /api/Leave/{id}/approve` - Approve leave (Admin only)
- `POST /api/Leave/{id}/reject` - Reject leave (Admin only)
- `POST /api/Leave/{id}/cancel` - Cancel leave

### Attendance
- `GET /api/Attendance` - Get attendance records
- `POST /api/Attendance/clock-in` - Clock in
- `POST /api/Attendance/clock-out` - Clock out

### WorkSheet
- `GET /api/WorkSheet` - Get all worksheets
- `GET /api/WorkSheet/{id}` - Get worksheet by ID
- `POST /api/WorkSheet` - Create worksheet
- `POST /api/WorkSheet/bulk` - Bulk create worksheets (API integration)
- `POST /api/WorkSheet/import` - Import from CSV (Admin only)
- `GET /api/WorkSheet/export` - Export to CSV (Admin only)

### AI Analysis
- `GET /api/AIAnalysis/overview` - Get AI analysis overview
- `GET /api/AIAnalysis/employees` - Employee analytics
- `GET /api/AIAnalysis/leaves` - Leave analytics

### And more...
See API documentation at `/swagger` or `/scalar` when running

## 🔐 Authentication Flow

1. User sends credentials to `/api/auth/login`
2. Backend validates credentials
3. JWT token is generated and returned
4. Client includes token in `Authorization: Bearer <token>` header
5. Backend validates token on each request

## 🗄️ Database

### Entity Framework Migrations

**Create a new migration:**
```bash
dotnet ef migrations add MigrationName --project src/ServerSide.DAL/ServerSide.DAL.csproj --startup-project ServerSide.csproj
```

**Apply migrations:**
```bash
dotnet ef database update --project src/ServerSide.DAL/ServerSide.DAL.csproj --startup-project ServerSide.csproj
```

**Rollback migration:**
```bash
dotnet ef database update PreviousMigrationName --project src/ServerSide.DAL/ServerSide.DAL.csproj --startup-project ServerSide.csproj
```

## 🔧 Configuration

### appsettings.json

Key configuration sections:

- **ConnectionStrings** - Database connection
- **Jwt** - JWT token settings
- **Cors** - Allowed origins for CORS
- **Email** - SMTP email configuration
- **Logging** - Logging levels

### Environment Variables

For production, use environment variables or Azure Key Vault:

```bash
# Example: Set connection string
export ConnectionStrings__DefaultConnection="Server=prod-server;Database=StaffEdge;..."
```

## 🚢 Building for Production

1. **Build the application**
   ```bash
   dotnet build --configuration Release
   ```

2. **Publish the application**
   ```bash
   dotnet publish --configuration Release --output ./publish
   ```

3. **Deploy**
   - Copy `publish/` folder to server
   - Update `appsettings.json` with production values
   - Run database migrations
   - Start the application

## 🧪 Testing

### Manual Testing
- Use Swagger UI at `/swagger` or Scalar at `/scalar`
- Use Postman or similar tools
- Test with frontend application

### Unit Testing (Recommended)
Consider adding:
- xUnit for unit tests
- Moq for mocking
- FluentAssertions for assertions

## 🐛 Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string format
- Ensure database exists
- Check firewall rules

### Migration Issues
- Ensure database is accessible
- Check migration history: `SELECT * FROM __EFMigrationsHistory`
- Verify entity configurations

### JWT Token Issues
- Verify JWT key is at least 32 characters
- Check token expiration settings
- Verify issuer and audience match

### Email Issues
- Verify SMTP credentials
- Check firewall/network settings
- For Gmail, use App Password (not regular password)

## 📝 Code Style

- Follow C# coding conventions
- Use async/await for I/O operations
- Implement repository pattern
- Use DTOs for data transfer
- Follow SOLID principles

## 🔒 Security Best Practices

- ✅ Password hashing with BCrypt
- ✅ JWT token authentication
- ✅ Role-based authorization
- ✅ Parameterized queries (EF Core)
- ✅ CORS configuration
- ✅ Input validation
- ⚠️ Change JWT key in production
- ⚠️ Use HTTPS in production
- ⚠️ Store secrets in secure vault

## 📊 Performance

- Entity Framework query optimization
- Indexed database columns
- Async/await for I/O operations
- Connection pooling (default)

## 📄 License

Licensed under the MIT License

## 👥 Authors

StaffEdge Development Team

## 🔗 Related

- [Frontend README](../StaffEdge-frontend/README.md)
- [Deployment Checklist](../DEPLOYMENT_CHECKLIST.md)
