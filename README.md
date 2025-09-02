# Master Admin ERP Portal

A comprehensive Enterprise Resource Planning (ERP) system built with modern technologies, featuring a complete admin portal for managing inventory, purchase orders, sales, finance, and more.

## 🚀 Features

### Core Modules
- **Authentication & User Management** - JWT-based authentication with role-based access control
- **Dashboard** - Real-time KPIs, charts, and notifications
- **Inventory Management** - Product catalog, stock tracking, and low-stock alerts
- **Purchase Management** - Purchase orders, vendor management, and delivery tracking
- **Sales & Order Management** - Sales orders, customer management, and status tracking
- **Financial Management** - Invoicing, payments, and expense tracking
- **Reporting & Analytics** - Comprehensive reports with Excel/PDF export
- **Security** - JWT authentication, RBAC, audit logs, and data encryption

### User Roles
- **Admin** - Full system access
- **Finance** - Financial management and reporting
- **Inventory Manager** - Product and inventory management
- **Sales** - Sales order management
- **Vendor/Supplier** - Purchase order access
- **Distributor/Dealer/Retailer** - Sales order access
- **Customer** - Basic order access

## 🛠️ Technology Stack

### Backend
- **.NET Core 8.0** - Web API framework
- **Entity Framework Core** - ORM with SQL Server
- **Dapper** - High-performance data access
- **JWT Authentication** - Secure token-based authentication
- **BCrypt** - Password hashing
- **Serilog** - Structured logging
- **Swagger** - API documentation
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation

### Frontend
- **React 18** - Modern UI framework
- **TypeScript** - Type-safe JavaScript
- **Tailwind CSS** - Utility-first CSS framework
- **shadcn/ui** - Modern UI components
- **React Router** - Client-side routing
- **React Query** - Data fetching and caching
- **Axios** - HTTP client
- **Lucide React** - Beautiful icons

### Database
- **SQL Server** - Primary database
- **Entity Framework Migrations** - Database versioning

## 📁 Project Structure

```
MasterAdminERP/
├── backend/
│   └── MasterAdminERP.API/
│       ├── Controllers/          # API controllers
│       ├── Models/              # Entity models
│       ├── DTOs/                # Data transfer objects
│       ├── Services/            # Business logic services
│       ├── Data/                # Database context
│       ├── Configuration/       # App configuration
│       └── Program.cs           # Application entry point
├── frontend/
│   └── src/
│       ├── components/          # Reusable UI components
│       ├── pages/               # Page components
│       ├── services/            # API services
│       ├── contexts/            # React contexts
│       ├── lib/                 # Utility functions
│       └── App.tsx              # Main app component
├── database/
│   └── schema.sql              # Database schema
└── README.md                   # This file
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Node.js 18+ and npm
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MasterAdminERP
   ```

2. **Set up the database**
   ```bash
   # Run the SQL script to create the database
   sqlcmd -S (localdb)\\mssqllocaldb -i database/schema.sql
   ```

3. **Configure the connection string**
   ```json
   // appsettings.json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MasterAdminERP;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Run the backend**
   ```bash
   cd backend/MasterAdminERP.API
   dotnet restore
   dotnet run
   ```

   The API will be available at `https://localhost:7001`

### Frontend Setup

1. **Install dependencies**
   ```bash
   cd frontend
   npm install
   ```

2. **Configure environment**
   ```bash
   cp env.example .env
   # Edit .env and set REACT_APP_API_URL=https://localhost:7001/api
   ```

3. **Start the development server**
   ```bash
   npm start
   ```

   The frontend will be available at `http://localhost:3000`

## 🔐 Default Credentials

- **Username:** `admin`
- **Password:** `Admin@123`

## 📊 API Documentation

Once the backend is running, visit `https://localhost:7001/swagger` to explore the API documentation.

## 🗄️ Database Schema

The system includes the following main entities:

- **Users & Roles** - Authentication and authorization
- **Products & Categories** - Inventory management
- **Vendors** - Supplier information
- **Purchase Orders** - Procurement management
- **Sales Orders** - Sales management
- **Invoices & Payments** - Financial tracking
- **Expenses** - Cost management
- **Notifications** - System alerts
- **Audit Logs** - Activity tracking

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

### CORS Configuration
The API is configured to allow requests from `http://localhost:3000` for development.

## 🚀 Deployment

### Backend Deployment
1. Build the application: `dotnet publish -c Release`
2. Deploy to your hosting provider (Azure, AWS, etc.)
3. Configure production connection strings
4. Set up SSL certificates

### Frontend Deployment
1. Build the application: `npm run build`
2. Deploy the `build` folder to your hosting provider
3. Configure environment variables for production

## 🧪 Testing

### Backend Testing
```bash
cd backend/MasterAdminERP.API
dotnet test
```

### Frontend Testing
```bash
cd frontend
npm test
```

## 📈 Performance Considerations

- **Database Indexing** - Optimized queries with proper indexes
- **Caching** - React Query for frontend caching
- **Pagination** - Efficient data loading
- **Lazy Loading** - On-demand component loading
- **Connection Pooling** - Optimized database connections

## 🔒 Security Features

- **JWT Authentication** - Secure token-based authentication
- **Role-Based Access Control** - Granular permissions
- **Password Hashing** - BCrypt for secure password storage
- **Input Validation** - Comprehensive data validation
- **SQL Injection Prevention** - Parameterized queries
- **CORS Configuration** - Controlled cross-origin requests
- **Audit Logging** - Complete activity tracking

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/new-feature`
3. Commit your changes: `git commit -am 'Add new feature'`
4. Push to the branch: `git push origin feature/new-feature`
5. Submit a pull request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Check the API documentation at `/swagger`
- Review the code comments and documentation

## 🗺️ Roadmap

- [ ] Advanced reporting with charts
- [ ] Email notifications
- [ ] Mobile app
- [ ] Multi-tenant support
- [ ] Advanced inventory tracking
- [ ] Integration with external systems
- [ ] Real-time notifications
- [ ] Advanced analytics dashboard

---

**Built with ❤️ using modern web technologies**
