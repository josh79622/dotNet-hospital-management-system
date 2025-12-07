# Hospital Management System

A comprehensive C# console application for managing hospital operations, including patient records, doctor schedules, appointments, and user authentication.

## Overview

This Hospital Management System provides a centralized platform for managing:
- Patient information and medical records
- Doctor profiles and availability
- Appointment scheduling and management
- User authentication and role-based access control
- Password management for all user roles

## Data Storage

The application stores persistent data in the following locations:

- **Members Data**: `bin/Debug/net8.0/Members.txt`
  - Contains all user profiles (Administrators, Doctors, Patients, Receptionists)
  - Stored in JSON format with user details (name, email, phone, address, password, etc.)

- **Appointments Data**: `bin/Debug/net8.0/Appointments.txt`
  - Contains all scheduled appointments
  - Includes appointment details (date, time, doctor, patient, status, etc.)

## User Roles

The system supports four distinct user roles, each with specific permissions and functionalities:

### 1. Administrator
- Full system access and control
- Manage all users (add, edit, delete)
- View system statistics and reports
- System configuration and maintenance

### 2. Doctor
- View assigned patients
- Manage personal appointment schedules
- Access patient medical records
- Update patient information

### 3. Patient
- View personal medical information
- Schedule appointments with doctors
- View appointment history
- Manage personal profile

### 4. Receptionist
- Schedule appointments on behalf of patients
- Manage appointment confirmations
- View doctor and patient information
- Handle patient inquiries

## Authentication & Password Management

### Initial Registration
- When a new user is created with any role, an initial password is generated
- The password is sent to the user's registered email address
- Users must retrieve their password from their email inbox before first login

### Password Change
- All users (Administrator, Doctor, Patient, Receptionist) can change their password
- Password change requires authentication with the current password
- New passwords are confirmed during the change process

## Building & Running

### Prerequisites
- .NET 8.0 or higher
- Windows, macOS, or Linux

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

## Project Structure

- `Program.cs` - Application entry point
- `LoginPage.cs` - User authentication
- `ChangePasswordPage.cs` - Password management
- `AdministratorMenuPage.cs` - Administrator interface
- `DoctorMenuPage.cs` - Doctor interface
- `PatientMenu.cs` - Patient interface
- `ReceptionistMenuPage.cs` - Receptionist interface
- `AppointmentDataHandler.cs` - Appointment data management
- `MemberDataHandler.cs` - User data management
- `*.cs` - Various page and utility classes

## Key Features

- **Secure Login System**: Role-based authentication
- **Email Notification**: Password delivery via email
- **Appointment Management**: Schedule, view, and cancel appointments
- **User Management**: Add new users with role assignment
- **Data Persistence**: All data stored locally in JSON format
- **Console UI**: User-friendly menu-driven interface

## Notes

- All passwords are managed securely and stored locally
- The system uses JSON format for data storage for simplicity and readability
- Each user session is authenticated based on their role
- Sensitive operations require role-based authorization
