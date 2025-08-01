# Combined CMS - Sports Gear & Library Management System

A unified web application that combines Sports Gear CMS and Library CMS functionality, allowing users to manage both equipment and book inventories while creating meaningful relationships between them.

## 🚀 Features

### Core Functionality
- **Sports Gear Management**: Add, view, edit, and delete sports equipment
- **Library Management**: Manage books, manuals, and instructional materials
- **Cross-Entity Relationships**: Link books/manuals to specific gear items or sports categories
- **User Authentication**: Secure login/registration system with role-based access
- **Modern UI**: Responsive, user-friendly interface with real-time updates

### Security & Access Control
- **Anonymous Users**: Can view all sports gear and books
- **Authenticated Users**: Can create, edit, and manage relationships
- **Administrators**: Full CRUD access including deletion capabilities
- **Session Management**: Secure login/logout with persistent sessions

### Technical Stack
- **Backend**: ASP.NET Core 9.0 with Entity Framework Core
- **Database**: SQLite for easy deployment and development
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Modern HTML5, CSS3, and JavaScript (Vanilla)
- **UI Framework**: Custom responsive design with Font Awesome icons

## 📋 Prerequisites

- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- SQLite (included with EF Core)

## 🛠️ Installation & Setup

### 1. Clone and Navigate
```bash
cd CombinedCMS
```

### 2. Install Dependencies
```bash
dotnet restore
```

### 3. Create Database
```bash
dotnet ef database update
```

### 4. Initialize Database with Default Data
```bash
# Start the application
dotnet run

# In a new terminal or browser, make a POST request to:
POST http://localhost:5197/api/seed/initialize
```

### 5. Run the Application
```bash
dotnet run
```

The application will be available at: `http://localhost:5197`

## 👤 Default Admin Account

After running the seed initialization:
- **Username**: `admin`
- **Password**: `Admin123!`
- **Email**: `admin@combinedcms.com`

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user
- `POST /api/auth/logout` - Logout user
- `GET /api/auth/user-info` - Get current user info
- `POST /api/auth/create-admin` - Create admin user (Admin only)

### Database Seeding
- `POST /api/seed/initialize` - Initialize database with roles and admin user

### Sports Gear
- `GET /api/sportsgear` - List all gear (public)
- `GET /api/sportsgear/{id}` - Get specific gear (public)
- `POST /api/sportsgear` - Create gear (authenticated)
- `PUT /api/sportsgear/{id}` - Update gear (authenticated)
- `DELETE /api/sportsgear/{id}` - Delete gear (admin only)
- `POST /api/sportsgear/{id}/books/{bookId}` - Link book to gear (authenticated)
- `DELETE /api/sportsgear/{id}/books/{bookId}` - Unlink book from gear (authenticated)

### Books
- `GET /api/books` - List all books (public)
- `GET /api/books/{id}` - Get specific book (public)
- `POST /api/books` - Create book (authenticated)
- `PUT /api/books/{id}` - Update book (authenticated)
- `DELETE /api/books/{id}` - Delete book (admin only)
- `POST /api/books/{id}/gear/{gearId}` - Link gear to book (authenticated)
- `DELETE /api/books/{id}/gear/{gearId}` - Unlink gear from book (authenticated)

## 🎯 Usage Examples

### Scenario 1: Sports Equipment with Instructional Materials
1. Add a "Soccer Ball" to Sports Gear
2. Add "Soccer Training Manual" to Books
3. Link the manual to the soccer ball
4. Users can now see related instructional materials when viewing equipment

### Scenario 2: Category-Based Relationships
1. Add multiple tennis rackets to Sports Gear
2. Add "Tennis Fundamentals" book to Books
3. Link the book to all tennis rackets
4. Users can find relevant training materials for specific sports categories

### Scenario 3: Equipment Booking with Resources
1. User books a "Basketball" from Sports Gear
2. System automatically suggests "Basketball Training Guide" from Books
3. User can borrow both equipment and instructional materials simultaneously

## 🏗️ Project Structure

```
CombinedCMS/
├── Controllers/
│   ├── AuthController.cs          # Authentication endpoints
│   ├── BooksController.cs         # Book CRUD operations
│   ├── SportsGearController.cs    # Sports gear CRUD operations
│   └── SeedController.cs          # Database seeding
├── Models/
│   ├── Book.cs                    # Book entity
│   ├── SportsGear.cs              # Sports gear entity
│   └── BookGearLink.cs            # Many-to-many relationship
├── wwwroot/
│   ├── index.html                 # Main application page
│   ├── styles.css                 # Modern responsive styles
│   └── script.js                  # Frontend functionality
├── Program.cs                     # Application configuration
└── AppDbContext.cs                # Database context
```

## 🔐 Security Features

- **Password Requirements**: Minimum 6 characters, uppercase, lowercase, digit
- **Session Management**: Secure cookie-based authentication
- **Role-Based Authorization**: User and Admin roles with different permissions
- **CSRF Protection**: Built-in ASP.NET Core security features
- **Input Validation**: Server-side validation for all user inputs

## 🎨 UI Features

- **Responsive Design**: Works on desktop, tablet, and mobile
- **Modern Interface**: Clean, professional design with smooth animations
- **Real-time Updates**: Dynamic content loading without page refreshes
- **Modal Dialogs**: User-friendly forms for data entry
- **Status Indicators**: Visual feedback for availability and actions
- **Error Handling**: User-friendly error messages and success notifications

## 🚀 Deployment

### Local Development
```bash
dotnet run
```

### Production Deployment
1. Update connection string in `appsettings.json`
2. Run database migrations: `dotnet ef database update`
3. Initialize database: `POST /api/seed/initialize`
4. Deploy to your preferred hosting platform

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📝 License

This project is open source and available under the MIT License.

## 🆘 Support

For issues or questions:
1. Check the API documentation above
2. Review the console logs for error messages
3. Ensure the database is properly initialized
4. Verify all dependencies are installed

---

**Combined CMS** - Where Sports Gear meets Library Management! 🏃‍♂️📚 