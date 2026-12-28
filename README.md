<div align="center">

# 🚗 DVLD — Driving & Vehicle License Department

**A Windows desktop application for managing driving-license department records and workflows.**

![C#](https://img.shields.io/badge/C%23-Windows%20Forms-512BD4?style=flat-square&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-3--Tier-0078D4?style=flat-square)

[Overview](#-overview) · [Features](#-application-modules) · [Architecture](#-architecture) · [Screenshots](#-screenshots) · [Setup](#-getting-started) · [Author](#-author)

</div>

---

## 📖 Overview

**DVLD (Driving & Vehicle License Department)** is a C# Windows Forms desktop application built with **.NET Framework 4.8** and **Microsoft SQL Server**.

The application brings key driving-license department operations into one desktop system. Its solution is separated into presentation, business-logic, and data-access projects, following a **3-Tier Architecture**.

This repository includes the Visual Studio solution, the database script, and screenshots of the application's interface.

## ✨ Application Modules

The modules below are based on the screens included with this project:

| Module | What it covers |
|---|---|
| Authentication | Application login screen |
| Main Dashboard | Main application window and navigation |
| People Management | People records and person details |
| Drivers Management | Driver records |
| Local License Applications | Local driving-license application records |
| International Licenses | International license application records |
| Tests Management | Test-related screens and records |
| License Information | Driver-license information |
| Application Types | Application type configuration |
| Detained Licenses | Detained-license records |
| Users Management | System user administration |
| User Information | Individual user information |

## 🏛️ Architecture

The solution follows a 3-Tier structure:

```mermaid
flowchart TD
    UI["Presentation Layer<br/>DVLD — Windows Forms"]
    BLL["Business Logic Layer<br/>DVLD_Business"]
    DAL["Data Access Layer<br/>DVLD_DataAccess"]
    DB[("Microsoft SQL Server")]

    UI --> BLL
    BLL --> DAL
    DAL --> DB
```

| Layer | Project | Responsibility |
|---|---|---|
| Presentation | `DVLD` | Windows Forms interface and user interaction |
| Business Logic | `DVLD_Business` | Application logic and business operations |
| Data Access | `DVLD_DataAccess` | Database communication and data operations |
| Database | `Database` | Database assets and SQL setup script |

This separation helps keep the user interface, application logic, and database operations organized independently.

## 🧰 Technology Stack

- **Language:** C#
- **Desktop UI:** Windows Forms
- **Framework:** .NET Framework 4.8
- **Database:** Microsoft SQL Server
- **IDE:** Visual Studio
- **Database Tool:** SQL Server Management Studio (SSMS)
- **Version Control:** Git and GitHub

## 🖼️ Screenshots

The following gallery uses the 13 screenshot filenames prepared for this repository. Make sure the files are committed under `screenshots/` with these exact names.

### 1. Login & Main Dashboard

| Login | Main Dashboard |
|:---:|:---:|
| ![Login](screenshots/01-Login.png) | ![Main Dashboard](screenshots/02-MainDashboard.png) |

### 2. People Management

| People Management | Person Details |
|:---:|:---:|
| ![People Management](screenshots/03-PeopleManagement.png) | ![Person Details](screenshots/04-PersonDetails.png) |

### 3. Drivers Management

<p align="center">
  <img src="screenshots/05-DriversManagement.png" alt="Drivers Management" width="850">
</p>

### 4. Driving-License Applications

| Local License Applications | International License Applications |
|:---:|:---:|
| ![Local License Applications](screenshots/06-LocalLicenseApplications.png) | ![International License Applications](screenshots/09-InternationalLicenses.png) |

### 5. Tests & License Information

| Tests Management | License Information |
|:---:|:---:|
| ![Tests Management](screenshots/07-TestsManagement.png) | ![License Information](screenshots/08-LicenseInformation.png) |

### 6. Application Types & Detained Licenses

| Application Types | Detained Licenses |
|:---:|:---:|
| ![Application Types](screenshots/10-Application%20Types.jpg) | ![Detained Licenses](screenshots/11-Detained%20Licenses.jpg) |

### 7. System Users

| Users Management | User Information |
|:---:|:---:|
| ![Users Management](screenshots/12-ManageUsers.jpg) | ![User Information](screenshots/13-UsersInfo.jpg) |

## 🚀 Getting Started

### Prerequisites

Before running the project, make sure you have:

- Windows.
- Visual Studio with the **.NET desktop development** workload.
- .NET Framework 4.8 Developer Pack / targeting pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), recommended for database setup.

### 1. Clone the repository

```bash
git clone https://github.com/Mohamed-M-Abdulraouf2026/DVLD.git
cd DVLD
```

### 2. Create the database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open `Database/DVLD.sql`.
4. Execute the script.
5. Confirm that the database was created successfully.

> If the SQL script uses a different database name or requires a specific setup order, follow the statements and comments inside the script.

### 3. Configure the database connection

Make sure the connection string used by the data-access project points to your SQL Server instance and the database created in the previous step.

Example for Windows Authentication:

```text
Data Source=YOUR_SERVER_NAME;Initial Catalog=DVLD;Integrated Security=True;
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name. The actual connection-string location and database name should match the project configuration and SQL script.

**Security:** Never commit real passwords, private connection strings, or personal applicant data to a public repository.

### 4. Open and run the application

1. Open `DVLD.sln` in Visual Studio.
2. Allow Visual Studio to load the solution and restore any required packages.
3. Verify the database connection settings.
4. Set the `DVLD` Windows Forms project as the startup project.
5. Build the solution.
6. Run the application.

## 📁 Repository Structure

```text
DVLD/
│
├── DVLD/                  # Windows Forms application
├── DVLD_Business/         # Business Logic Layer
├── DVLD_DataAccess/       # Data Access Layer
├── Database/
│   └── DVLD.sql           # Database creation/setup script
│
├── screenshots/           # Application screenshots
├── DVLD.sln               # Visual Studio solution
├── LICENSE.txt
└── README.md
```

## 🎯 What This Project Demonstrates

- Building a desktop application with C# and Windows Forms.
- Organizing a solution using 3-Tier Architecture.
- Separating presentation, business logic, and data-access responsibilities.
- Integrating a desktop application with Microsoft SQL Server.
- Structuring a multi-project Visual Studio solution.
- Using Git and GitHub to manage and present a software project.

## 🤝 Contributions & Feedback

Suggestions, bug reports, and improvements are welcome.

- Open an [Issue](https://github.com/Mohamed-M-Abdulraouf2026/DVLD/issues) to report a problem or suggest an enhancement.
- If you would like to contribute, fork the repository and submit a pull request describing your changes.

## 📄 License

This project is distributed under the license included in [`LICENSE.txt`](LICENSE.txt).

## 👨‍💻 Author

**Mohamed Abdulraouf**

- GitHub: [@Mohamed-M-Abdulraouf2026](https://github.com/Mohamed-M-Abdulraouf2026)
- LinkedIn: [Mohamed Abdulraouf](https://www.linkedin.com/in/moahmedabdulraouf26/)

---

<div align="center">

**Built with C# · Windows Forms · .NET Framework 4.8 · SQL Server**

If you find this project useful or interesting, consider giving the repository a ⭐.

</div>
