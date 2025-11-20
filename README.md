# Lecturer Claims Management System  
**ASP.NET Core MVC — Part 3**

## 📋 Project Overview  
The **Lecturer Claims Management System** is a web-based platform that streamlines the submission, verification, and approval of monthly claims for part-time lecturers.  
Part 3 introduces major enhancements based on lecturer feedback, including HR administration, secure document handling, professional reporting, and a complete four-role workflow.

---

## 👥 User Roles & Features

### 👥 HR Administrator  
- Manage all system users (lecturers, coordinators, managers)  
- Set and update lecturer hourly rates  
- Generate PDF reports with financial summaries  
- Monitor system activity and claim statistics  

### 👨‍🏫 Lecturer  
- Submit monthly claims with automatic amount calculation  
- Upload supporting documents (PDF, Word, Excel, images)  
- Track claim status with visual progress indicators  
- View complete claim history and submission details  

### 🧾 Programme Coordinator  
- Review and verify submitted claims  
- Access uploaded documents for validation  
- Forward approved claims to academic managers  
- Reject incomplete or incorrect submissions  

### 🎓 Academic Manager  
- Provide final approval on verified claims  
- Oversee complete approval workflow  
- Ensure institutional compliance  
- Access approval history and records  

---

## 🚀 Enhancements from Part 2 to Part 3

### 🔧 Fixed Critical Issues
- **Document Upload System**: Fixed encryption errors that prevented file uploads
- **Error Handling**: Added clear user feedback for validation issues  
- **User Management**: Introduced complete HR administration capabilities

### 🆕 New Features
- **HR Role**: Complete user management and system configuration
- **PDF Reporting**: Professional financial reports with claim summaries
- **Enhanced Security**: Binary file encryption for all document types
- **Professional UI**: Consistent color scheme and responsive design

### 📊 System Improvements
- **Database Upgrade**: SQL Server with enhanced data relationships
- **Real-time Calculations**: Automatic claim amount computation
- **Role-based Access**: Four distinct user roles with separate permissions
- **Mobile Responsive**: Works seamlessly across all devices

---

## 🛠️ Technical Implementation

### Built With
- **ASP.NET Core MVC** - Web framework
- **SQL Server** - Database management  
- **Entity Framework** - Data access layer
- **Bootstrap 5** - Responsive frontend
- **PdfSharpCore** - PDF report generation

### Security Features
- Role-based access control
- AES-128 file encryption
- Session-based authentication
- Input validation and sanitization

---

## 🎨 Design System

### Color Palette
- **Baby Blue** `#bfd7ed` - Backgrounds and highlights
- **Blue Grotto** `#60a3d9` - Interactive elements
- **Royal Blue** `#0074b7` - Primary actions
- **Navy Blue** `#003b73` - Navigation and headers

### User Experience
- Intuitive navigation per user role
- Clear visual hierarchy and typography
- Responsive design for all screen sizes
- Accessible form controls and feedback

---

## 📁 Installation & Setup

### Prerequisites
- .NET 6.0 SDK or later
- SQL Server Express
- Visual Studio 2022

### Quick Start
1. Clone the repository:
   ```bash
   git clone https://github.com/IIEMSA/prog6212-part1-MachogaKhumo.git
   ```

2. Update database connection in `appsettings.json`

3. Build and run the application:
   ```bash
   dotnet build
   dotnet run
   ```

4. Access the system and login with demo credentials

---

## 📊 Development Approach

### Project Timeline
- **Weeks 1-2**: HR management system development
- **Weeks 3-4**: Document upload system enhancement  
- **Weeks 5-6**: User interface refinement
- **Weeks 7-8**: Reporting and advanced features
- **Weeks 9-10**: Testing and final polish

### Quality Assurance
- User acceptance testing across all roles
- Security validation and performance testing
- Cross-browser compatibility checks
- Mobile responsiveness verification

---

## 🎥 Demonstration

**Watch the complete system walkthrough:**  
[YouTube Demonstration Video](https://www.youtube.com/watch?v=sFD5by3YE6Y)

The video demonstrates:
- HR user management and system setup
- Lecturer claim submission process
- Coordinator verification workflow
- Manager final approval steps
- PDF report generation

---

## 🎓 Academic Context

This project completes the **PROG6212** module requirements for Semester 2, 2025, demonstrating advanced web application development, database design, and user-centered design principles.

---

*Last Updated: 20 November 2025*  
*Version: 3.0 - Professional Release*
