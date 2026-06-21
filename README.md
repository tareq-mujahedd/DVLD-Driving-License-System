# DVLD Driving License System

DVLD is a C# Windows Forms desktop application for managing driving license services.

The project was built as a training project to practice C#, SQL Server, ADO.NET, and 3-Layer Architecture.

## Technologies Used

* C#
* Windows Forms
* SQL Server
* ADO.NET
* 3-Layer Architecture
* .NET Framework

## Project Structure

```text
DVLD-Driving-License-System
│
├── DVLD
│   └── Main Windows Forms application
│
├── DVLD_Business
│   └── Business logic layer
│
├── DVLD_DataAccess
│   └── Data access layer using ADO.NET
│
└── .gitignore
```

## Features

* Login system
* Manage people
* Manage users
* Manage drivers
* Manage local driving license applications
* Manage international driving license applications
* Manage test appointments
* Manage driving tests
* Issue driving licenses
* Renew driving licenses
* Replace lost or damaged licenses
* Detain and release licenses

## Architecture

The project follows a 3-Layer Architecture:

```text
Presentation Layer  →  DVLD
Business Layer      →  DVLD_Business
Data Access Layer   →  DVLD_DataAccess
Database            →  SQL Server
```

## How to Run

1. Download or clone the repository.

```bash
git clone https://github.com/tareq-mujahedd/DVLD-Driving-License-System.git
```

2. Open the solution file using Visual Studio:

```text
DVLD/DVLD.sln
```

3. Make sure SQL Server is installed.

4. Restore or create the required database.

5. Update the connection string if needed.

6. Build the solution.

7. Press `F5` or click `Start` to run the application.

## Requirements

* Windows
* Visual Studio
* SQL Server
* .NET Framework
* .NET desktop development workload

## Notes

This project is a desktop application, so it cannot run directly from GitHub.
To test it, download the project and open the `.sln` file using Visual Studio.
