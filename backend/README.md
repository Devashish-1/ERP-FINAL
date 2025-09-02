# Master Admin ERP - Backend API

This is the backend API for the Master Admin ERP system, built with .NET Core 8.0.

## 🏗️ Architecture

The backend follows a clean architecture pattern with the following layers:

- **Controllers** - Handle HTTP requests and responses
- **Services** - Business logic and data processing
- **Models** - Entity models and data structures
- **DTOs** - Data transfer objects for API communication
- **Data** - Database context and data access
- **Configuration** - Application configuration and setup

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MasterAdminERP/backend/MasterAdminERP.API
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Set up the database**
   ```bash
   # Run the SQL script to create the database
   sqlcmd -S (localdb)\\mssqllocaldb -i ../../database/schema.sql
   ```

4. **Configure connection string**
   Update `appsettings.json` with your database connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MasterAdminERP;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:7001`

## 📚 API Documentation

Once the application is running, visit `https://localhost:7001/swagger` to explore the interactive API documentation.

## 🔐 Authentication

The API uses JWT (JSON Web Token) authentication. To authenticate:

1. **Login** - POST `/api/auth/login`
   ```json
   {
     "username": "admin",
     "password": "Admin@123"
   }
   ```

2. **Use the token** - Include the JWT token in the Authorization header:
   ```
   Authorization: Bearer <your-jwt-token>
   ```

## 🛠️ Available Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `GET /api/auth/me` - Get current user
- `POST /api/auth/register` - Register new user (Admin only)
- `POST /api/auth/change-password` - Change password

### Dashboard
- `GET /api/dashboard` - Get dashboard data and KPIs

### Users Management
- `GET /api/users` - Get all users (Admin only)
- `GET /api/users/{id}` - Get user by ID (Admin only)
- `POST /api/users` - Create new user (Admin only)
- `PUT /api/users/{id}` - Update user (Admin only)
- `DELETE /api/users/{id}` - Delete user (Admin only)
- `GET /api/users/roles` - Get all roles

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create new category
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

### Vendors
- `GET /api/vendors` - Get all vendors
- `GET /api/vendors/{id}` - Get vendor by ID
- `POST /api/vendors` - Create new vendor
- `PUT /api/vendors/{id}` - Update vendor
- `DELETE /api/vendors/{id}` - Delete vendor

### Purchase Orders
- `GET /api/purchaseorders` - Get all purchase orders
- `GET /api/purchaseorders/{id}` - Get purchase order by ID
- `POST /api/purchaseorders` - Create new purchase order
- `PUT /api/purchaseorders/{id}` - Update purchase order
- `POST /api/purchaseorders/{id}/approve` - Approve purchase order

## 🔧 Configuration

### JWT Settings
```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "MasterAdminERP",
    "Audience": "MasterAdminERP-Users",
    "ExpiryHours": 8
  }
}
```

### Database Configuration
The application uses Entity Framework Core with SQL Server. The connection string should be configured in `appsettings.json`.

### CORS Configuration
CORS is configured to allow requests from the frontend application running on `http://localhost:3000`.

## 🗄️ Database Models

### Core Entities
- **User** - System users with role-based access
- **Role** - User roles and permissions
- **Product** - Product catalog items
- **Category** - Product categories
- **Inventory** - Stock levels and tracking
- **Vendor** - Supplier information
- **PurchaseOrder** - Purchase order management
- **SalesOrder** - Sales order management
- **Invoice** - Billing and invoicing
- **Payment** - Payment tracking
- **Expense** - Expense management
- **Notification** - System notifications
- **AuditLog** - Activity audit trail

## 🔒 Security Features

- **JWT Authentication** - Secure token-based authentication
- **Role-Based Access Control** - Granular permissions
- **Password Hashing** - BCrypt for secure password storage
- **Input Validation** - Comprehensive data validation
- **SQL Injection Prevention** - Parameterized queries
- **CORS Configuration** - Controlled cross-origin requests
- **Audit Logging** - Complete activity tracking

## 📊 Logging

The application uses Serilog for structured logging. Logs are written to:
- Console (development)
- File (production)
- Database (optional)

## 🧪 Testing

Run the test suite:
```bash
dotnet test
```

## 🚀 Deployment

### Development
```bash
dotnet run
```

### Production
```bash
dotnet publish -c Release
```

### Docker
```bash
docker build -t master-admin-erp-api .
docker run -p 5000:80 master-admin-erp-api
```

## 🔧 Development Tools

- **Swagger UI** - API documentation and testing
- **Entity Framework Migrations** - Database versioning
- **Serilog** - Structured logging
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation

## 📝 Code Style

The project follows C# coding conventions:
- PascalCase for public members
- camelCase for private members
- Async/await for asynchronous operations
- Dependency injection for services
- Repository pattern for data access

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.
