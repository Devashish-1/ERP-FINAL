# Master Admin ERP - Frontend

This is the frontend application for the Master Admin ERP system, built with React 18 and TypeScript.

## 🏗️ Architecture

The frontend follows a modern React architecture with the following structure:

- **Components** - Reusable UI components
- **Pages** - Route-based page components
- **Services** - API communication and data fetching
- **Contexts** - Global state management
- **Hooks** - Custom React hooks
- **Utils** - Utility functions and helpers

## 🚀 Getting Started

### Prerequisites
- Node.js 18+ and npm
- Backend API running (see backend README)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MasterAdminERP/frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Configure environment**
   ```bash
   cp env.example .env
   # Edit .env and set REACT_APP_API_URL=https://localhost:7001/api
   ```

4. **Start the development server**
   ```bash
   npm start
   ```

The application will be available at `http://localhost:3000`

## 🎨 UI Components

The application uses a modern design system with:

- **Tailwind CSS** - Utility-first CSS framework
- **shadcn/ui** - Modern, accessible UI components
- **Lucide React** - Beautiful, customizable icons
- **Custom Components** - Tailored for ERP functionality

### Available Components
- **Button** - Various button styles and sizes
- **Input** - Form input fields
- **Card** - Content containers
- **Label** - Form labels
- **Layout** - Page layout components
- **Sidebar** - Navigation sidebar
- **Header** - Top navigation bar

## 🔐 Authentication

The application uses JWT-based authentication:

1. **Login** - Users authenticate with username/password
2. **Token Storage** - JWT tokens are stored in localStorage
3. **Auto-refresh** - Tokens are automatically refreshed
4. **Route Protection** - Protected routes require authentication
5. **Role-based Access** - UI elements are shown based on user roles

## 📱 Pages

### Dashboard
- **KPIs** - Key performance indicators
- **Charts** - Sales trends and analytics
- **Alerts** - Low stock and system notifications
- **Quick Actions** - Common tasks and shortcuts

### Products
- **Product List** - Grid view of all products
- **Search & Filter** - Find products quickly
- **Product Details** - Detailed product information
- **Stock Management** - Inventory tracking

### Users (Admin Only)
- **User Management** - Create, edit, and manage users
- **Role Assignment** - Assign roles to users
- **Activity Tracking** - Monitor user activities

### Purchase Orders
- **Order Management** - Create and manage purchase orders
- **Vendor Selection** - Choose from available vendors
- **Approval Workflow** - Approve pending orders
- **Delivery Tracking** - Monitor order status

### Sales Orders
- **Order Creation** - Create new sales orders
- **Customer Management** - Manage customer information
- **Status Tracking** - Monitor order progress
- **Invoice Generation** - Generate invoices

### Finance
- **Payment Tracking** - Monitor payments and receipts
- **Expense Management** - Track business expenses
- **Financial Reports** - Generate financial reports
- **Profitability Analysis** - Analyze profit margins

### Reports
- **Inventory Reports** - Stock levels and movements
- **Sales Reports** - Sales performance and trends
- **Purchase Reports** - Vendor performance and costs
- **Financial Reports** - P&L, balance sheet, cash flow

## 🛠️ Development

### Available Scripts

- `npm start` - Start development server
- `npm build` - Build for production
- `npm test` - Run tests
- `npm run lint` - Run ESLint
- `npm run type-check` - Run TypeScript compiler

### Code Structure

```
src/
├── components/          # Reusable UI components
│   ├── ui/             # Base UI components
│   └── Layout/         # Layout components
├── pages/              # Page components
├── services/           # API services
├── contexts/           # React contexts
├── hooks/              # Custom hooks
├── lib/                # Utility functions
├── types/              # TypeScript type definitions
└── App.tsx             # Main app component
```

### State Management

The application uses React Context for global state management:

- **AuthContext** - Authentication state
- **ThemeContext** - UI theme state
- **NotificationContext** - System notifications

### Data Fetching

- **React Query** - Server state management
- **Axios** - HTTP client
- **Custom Hooks** - Reusable data fetching logic

## 🎨 Styling

### Tailwind CSS
The application uses Tailwind CSS for styling:

- **Utility Classes** - Rapid UI development
- **Responsive Design** - Mobile-first approach
- **Custom Colors** - Brand-specific color palette
- **Dark Mode** - Optional dark theme support

### Design System
- **Colors** - Consistent color palette
- **Typography** - Readable font hierarchy
- **Spacing** - Consistent spacing scale
- **Components** - Reusable component library

## 🔧 Configuration

### Environment Variables
```bash
REACT_APP_API_URL=https://localhost:7001/api
```

### Build Configuration
The application is configured for:
- **TypeScript** - Type safety
- **ESLint** - Code quality
- **Prettier** - Code formatting
- **PostCSS** - CSS processing

## 🧪 Testing

### Test Setup
- **Jest** - Test runner
- **React Testing Library** - Component testing
- **MSW** - API mocking

### Running Tests
```bash
npm test
```

## 🚀 Deployment

### Development Build
```bash
npm run build
```

### Production Deployment
1. Build the application: `npm run build`
2. Deploy the `build` folder to your hosting provider
3. Configure environment variables
4. Set up HTTPS and domain

### Docker
```bash
docker build -t master-admin-erp-frontend .
docker run -p 3000:80 master-admin-erp-frontend
```

## 📱 Responsive Design

The application is fully responsive and works on:
- **Desktop** - Full feature set
- **Tablet** - Optimized layout
- **Mobile** - Touch-friendly interface

## 🔒 Security

- **JWT Tokens** - Secure authentication
- **HTTPS** - Encrypted communication
- **Input Validation** - Client-side validation
- **XSS Protection** - Content Security Policy
- **CSRF Protection** - Cross-site request forgery prevention

## 🎯 Performance

- **Code Splitting** - Lazy loading of components
- **Image Optimization** - Optimized image loading
- **Caching** - React Query caching
- **Bundle Optimization** - Minimized bundle size

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.
