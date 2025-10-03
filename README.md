# Disaster Relief Web Application

A comprehensive ASP.NET Core web application for disaster management, incident reporting, resource donation, and volunteer coordination.

## 🌟 Features

### 🔐 User Authentication & Management
- Secure user registration and login system
- User profile management
- Role-based access control

### 🚨 Disaster Incident Reporting
- Report natural disasters and emergencies
- Categorize incidents by type and severity
- Geographic location tracking
- Real-time incident monitoring

### 🎁 Resource Donation Management
- Donate food, clothing, medical supplies, and funds
- Track donation status and distribution
- Urgent needs prioritization

### 👥 Volunteer Coordination
- Volunteer registration and profile management
- Task assignment and scheduling
- Hours tracking and contribution management
- Skills-based volunteer matching

## 🛠 Technology Stack

- **Backend**: ASP.NET Core 8.0 (Razor Pages)
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: Cookie-based authentication
- **Frontend**: Bootstrap 5, Razor syntax
- **Architecture**: MVC pattern with service layer

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB included with Visual Studio)

## 🚀 Installation & Setup

### 1. Clone and Navigate
```bash
cd DisasterRelief
```

### 2. Install Required NuGet Packages
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Authentication.Cookies
```

### 3. Database Setup
Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DisasterReliefDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 4. Run Database Migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Run the Application
```bash
dotnet run
```
Or press **F5** in Visual Studio.

## 📁 Project Structure

```
DisasterRelief/
├── Pages/                 # Razor Pages
│   ├── Account/          # Login, Register, Profile
│   ├── Incidents/        # Incident reporting and management
│   ├── Donations/        # Donation management
│   ├── Volunteers/       # Volunteer coordination
│   └── Shared/           # Layout and partial views
├── Models/               # Data models
│   ├── User.cs
│   ├── IncidentReport.cs
│   ├── Donation.cs
│   └── VolunteerProfile.cs
├── Services/             # Business logic
│   ├── AuthService.cs
│   ├── IncidentService.cs
│   ├── DonationService.cs
│   └── VolunteerService.cs
├── Data/                 # Data access layer
│   └── ApplicationDbContext.cs
└── Program.cs           # Application entry point
```

## 🔧 Configuration

### Database Connection
Modify `appsettings.json` for your SQL Server instance:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your-Connection-String-Here"
  }
}
```

### Authentication Settings
Configure authentication in `Program.cs`:
```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
    });
```

## 👤 Default User Roles

- **Regular Users**: Can report incidents and make donations
- **Volunteers**: Can register for tasks and track hours
- **Administrators**: Can manage all data and user accounts

## 🎯 Key Functionalities

### User Registration & Login
- Secure password hashing
- Email verification ready
- Profile management

### Incident Reporting
- Multiple disaster types (Earthquake, Flood, Hurricane, etc.)
- Severity level classification
- Geographic coordinates support
- Real-time status tracking

### Donation System
- Multiple donation types (Food, Clothing, Medical, Money)
- Status tracking (Pending, Approved, Delivered)
- Urgent needs flagging
- Distribution management

### Volunteer Management
- Skills inventory
- Availability scheduling
- Task assignment
- Hours tracking
- Performance metrics

## 🔒 Security Features

- Password hashing with SHA256
- Cookie-based authentication
- CSRF protection
- Input validation and sanitization
- SQL injection prevention with EF Core

## 🚦 Usage Guide

### For Disaster Victims:
1. **Register/Login** to your account
2. **Report Incidents** using the incident reporting form
3. **Request Assistance** by specifying immediate needs

### For Donors:
1. **Create an account**
2. **Submit donations** with item details and quantities
3. **Track donation status** from submission to delivery

### For Volunteers:
1. **Complete volunteer profile** with skills and availability
2. **Browse available tasks** in affected areas
3. **Register for tasks** and track your contributions

### For Administrators:
1. **Verify incident reports**
2. **Manage donation distribution**
3. **Coordinate volunteer assignments**
4. **Monitor system analytics**

## 🐛 Troubleshooting

### Common Issues:

1. **Database Connection Errors**
   - Verify SQL Server is running
   - Check connection string in appsettings.json
   - Ensure database exists

2. **Migration Errors**
   - Delete Migrations folder and run `dotnet ef migrations add InitialCreate` again
   - Ensure EF Core tools are installed

3. **Authentication Issues**
   - Clear browser cookies
   - Verify authentication configuration in Program.cs

### Debug Mode:
Run in development mode for detailed errors:
```bash
dotnet run --environment Development
```

## 📈 Future Enhancements

- [ ] Real-time notifications
- [ ] Mobile app companion
- [ ] GIS integration for mapping
- [ ] SMS alerts system
- [ ] Multi-language support
- [ ] Advanced reporting dashboard
- [ ] Integration with weather APIs
- [ ] Document upload for evidence
- [ ] Two-factor authentication
- [ ] API for third-party integrations

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Check documentation in `/docs` folder
- Review code comments for implementation details

## 🏗 Development Status

**Current Version**: 1.0.0  
**Status**: Production Ready  
**Last Updated**: December 2024

---

**Built with ❤️ for community disaster response and relief efforts.**
