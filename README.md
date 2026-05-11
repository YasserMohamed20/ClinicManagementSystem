# 🏥 Clinic Management System

## Enterprise-Level Healthcare Management API Built with ASP.NET Core

A modern and scalable **Clinic Management System** developed using **ASP.NET Core Web API** following clean architecture principles and real-world healthcare workflows.

The system provides secure management for clinics, doctors, nurses, patients, appointments, schedules, invoices, and real-time communication using **SignalR**.

---

# ✨ Key Features

- 🔐 JWT Authentication & Role-Based Authorization
- 🔔 Real-Time Notifications using SignalR
- 👨‍⚕️ Doctor & Nurse Management
- 📅 Appointment & Scheduling System
- 🧾 Invoice Management
- 👤 Doctor Profile Management
- 🏥 Clinic Management
- 📄 Swagger API Documentation
- 🧱 Clean Architecture
- ⚡ RESTful API Design

---

# 🛠️ Tech Stack

| Technology | Usage |
|---|---|
| ASP.NET Core Web API | Backend Development |
| Entity Framework Core | ORM |
| SQL Server | Database |
| SignalR | Real-Time Notifications |
| JWT | Authentication |
| Swagger | API Documentation |
| LINQ | Query Optimization |
| Dependency Injection | Service Management |

---

# 🧱 Project Architecture

```bash
ClinicManagementSystem
│
├── Clinic.Api
├── Clinic.Core
├── Clinic.Repository
├── Clinic.Service

```

---

# 🔐 Authentication & Authorization

The system uses **JWT Bearer Authentication** with **Role-Based Authorization**.

## Supported Roles
- Admin
- Doctor
- Nurse

## Security Features
- Password Hashing
- JWT Token Validation
- Protected Endpoints
- Role-Based Access Control

---

# 👨‍💼 Admin Module

### Features
- Create Clinics
- Assign Doctors To Clinics
- Assign Nurses To Clinics
- Retrieve Clinics Information

### Endpoints

| Method | Endpoint |
|---|---|
| POST | `/api/Admin/Create-Clinic` |
| GET | `/api/Admin/GetClinic` |
| POST | `/api/Admin/AssignDoctorToClinic` |
| POST | `/api/Admin/AssignNurseToClinic` |

---

# 👨‍⚕️ Doctor Module

### Features
- Switch Between Clinics
- Access Doctor Dashboard
- Receive Notifications
- Mark Notifications As Read

### Endpoints

| Method | Endpoint |
|---|---|
| POST | `/api/doctor/switch-clinic` |
| GET | `/api/doctor/dashboard/{clinicId}` |
| PUT | `/api/doctor/mark-as-read/{id}` |

---

# 👤 Doctor Profile Module

### Features
- Get Profile Information
- Update Profile
- Change Password
- Upload Profile Image

### Endpoints

| Method | Endpoint |
|---|---|
| GET | `/api/DctorProfile/profile` |
| PUT | `/api/DctorProfile/update-profile` |
| POST | `/api/DctorProfile/change-password` |
| POST | `/api/DctorProfile/upload-image` |

---

# 📅 Doctor Schedule Module

### Features
- Set Doctor Schedule
- Retrieve Available Slots

### Endpoints

| Method | Endpoint |
|---|---|
| POST | `/api/DoctorSchedule/set-schedule` |
| GET | `/api/DoctorSchedule/available-slots` |

---

# 👩‍⚕️ Nurse Module

### Features
- Manage Patients
- Create Appointments
- Cancel Appointments
- Create Invoices

### Endpoints

| Method | Endpoint |
|---|---|
| GET | `/api/nurse/GetAllPatient` |
| GET | `/api/nurse/GetPatient/{id}` |
| POST | `/api/nurse/create-patient` |
| POST | `/api/nurse/create-appointment` |
| POST | `/api/nurse/create-invoice` |
| PUT | `/api/nurse/CancelAppointment/{id}` |
| GET | `/api/nurse/GetAllAppointment` |
| GET | `/api/nurse/GetAppointment/{id}` |

---

# 🔔 Real-Time Notifications with SignalR

The system uses **SignalR** to send real-time notifications to doctors whenever a new patient is added.

## Workflow

1. Nurse creates a new patient
2. Patient data is stored in SQL Server
3. SignalR Hub broadcasts notification
4. Assigned doctor receives the notification instantly

---


# 📸 Swagger Screenshots

## Authentication & Admin APIs

![Swagger](https://github.com/YasserMohamed20/ClinicManagementSystem/blob/master/Clinic.Repository/images/1.png)

---

## Doctor & Schedule APIs

![Swagger](https://github.com/YasserMohamed20/ClinicManagementSystem/blob/master/Clinic.Repository/images/2.png)

---

## Nurse APIs

![Swagger](https://github.com/YasserMohamed20/ClinicManagementSystem/blob/master/Clinic.Repository/images/2.png)

---

# ⚙️ Getting Started

## Prerequisites

Before running the project, make sure you have:

- .NET 8 SDK
- SQL Server
- Visual Studio 2022

---

# 📥 Installation

## Clone Repository

```bash
git clone [https://github.com/your-username/clinic-management-system.git](https://github.com/YasserMohamed20/ClinicManagementSystem)
```

---

## Navigate To Project

```bash
cd clinic-management-system
```

---

## Configure Database

Update `appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ClinicDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```
---

# 📌 Why This Project?

- Real-world healthcare workflow
- Scalable backend architecture
- Real-time communication using SignalR
- Production-ready API design
- Strong separation of concerns
- Clean and maintainable codebase

---

# 👨‍💻 Author

## Yasser Mohamed

Backend .NET Developer

### Skills
- ASP.NET Core
- RESTful APIs
- Entity Framework Core
- SignalR
- SQL Server
- Clean Architecture

---

# 📄 License

This project is licensed under the MIT License.
