# Medical-Record-Audit-System (MRAS)
A web-based Medical Record Audit System built with ASP.NET Core MVC and Microsoft SQL Server. It automates medical record completeness checks based on clinical documentation requirements. 
# Medical Record Audit System (MRAS)

A web-based medical record auditing and management application built with **ASP.NET Core MVC, C#, and Microsoft SQL Server**, featuring automated record completeness checks, role-based access control, task management, and AI-powered audit report generation.

## Overview

The Medical Record Audit System (MRAS) automates the process of evaluating patient medical records based on the completion of two required clinical forms:

- **VTE Assessment Form**
- **Multidisciplinary Assessment Form**

The system evaluates form completion and patient name completeness to classify each medical record into one of three statuses:

- **Complete**
- **Partially Complete**
- **Incomplete**

Audit statuses are calculated dynamically using C# backend logic rather than stored in the database, ensuring that results reflect the latest available records.

## Key Features

### 1. Automated Medical Record Auditing
- Retrieves and combines patient visit data using SQL queries and `LEFT JOIN`.
- Evaluates clinical form completion and patient name completeness.
- Automatically assigns audit statuses.
- Identifies missing documentation through a descriptive **Missing Parts** field.

### 2. User Authentication & Role-Based Access
- Secure login using cookie-based authentication.
- Two user roles: Administrator and Staff/Auditor.
- Role-based access restrictions across application features.

### 3. Home Dashboard
- Displays an overview of medical record audit statistics.
- Summarizes Complete, Partially Complete, and Incomplete records.
- Provides quick navigation to reports and assigned tasks.

### 4. Task Management
- Administrators can create, assign, edit, and delete follow-up tasks.
- Staff members can view and complete their assigned tasks.
- Tracks task completion status.

### 5. Medical Record Audit Reports
- Filter records by date range, patient type, doctor, specialty, and audit status.
- Interactive pie chart displaying audit statistics.
- Update VTE and Multidisciplinary form statuses directly from the report.
- Export filtered report data to Excel.

### 6. AI-Powered Audit Report Generation
- Integrates a locally hosted **Llama 3.2** language model through Ollama.
- Generates natural-language summaries from actual audit statistics.
- Highlights overall completion rates and identifies doctors and specialties with the highest numbers of incomplete records.
- Provides recommended follow-up actions.
- Exports generated summaries as Word documents.

The AI integration runs locally through Ollama, eliminating the need for external AI API keys and keeping audit statistics on the local server.

## Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core MVC | Web application architecture |
| C# | Backend development and audit logic |
| Microsoft SQL Server | Relational database |
| Entity Framework Core 9 | ORM and database access |
| LINQ / SQL LEFT JOIN | Data retrieval and querying |
| Ollama + Llama 3.2 | Local LLM integration and AI report generation |
| HttpClient | Backend communication with Ollama |
| Bootstrap 5 | Responsive user interface |
| Chart.js | Audit statistics visualization |
| SheetJS (xlsx) | Excel report export |
| Flatpickr | Date filtering |
| JavaScript | Client-side interactions |

## System Architecture

The application follows the ASP.NET Core MVC architecture:

- **Models:** Represent patient visits, clinical forms, users, and assigned tasks.
- **Views:** Provide the user interface for authentication, dashboards, reports, and task management.
- **Controllers:** Handle application workflows, database queries, audit calculations, and user interactions.
- **Services:** The `AiReportService` handles communication with the locally hosted Ollama model.

### Database Design

The system uses a SQL Server database named `MedicalRecordDb`, consisting of five main tables:

| Table | Description |
|---|---|
| Visits | Patient and visit information |
| VTE | VTE assessment form records |
| Multidisciplinary | Multidisciplinary assessment records |
| Users | User credentials and account information |
| AssignedTasks | Tasks assigned to staff members |

The audit tables are connected through `VISIT_ID`, while assigned tasks are linked to users through `USER_ID`.

## AI Report Generation Workflow

1. Retrieve patient visit and clinical form data.
2. Calculate overall audit statistics.
3. Identify doctors and specialties with the highest numbers of incomplete records.
4. Construct a structured prompt containing the calculated statistics.
5. Send the prompt to the local Llama 3.2 model through Ollama.
6. Display the generated narrative report.
7. Allow users to save the report as a Word document.

## Getting Started

### Prerequisites

- .NET SDK compatible with the project.
- Microsoft SQL Server.
- Visual Studio or Visual Studio Code.
- Ollama (required for AI report generation).

### Installation

1. Clone the repository:

   ```bash
   git clone <repository-url>
   ```

2. Open the solution in Visual Studio or Visual Studio Code.

3. Configure the SQL Server connection string in `appsettings.json`.

4. Create the `MedicalRecordDb` database and configure the required tables using the SQL scripts.

5. Restore the project dependencies and run the application:

   ```bash
   dotnet restore
   dotnet run
   ```

6. For AI report generation, install Ollama and pull the model:

   ```bash
   ollama pull llama3.2
   ```

7. Start the Ollama service:

   ```bash
   ollama serve
   ```

   The application communicates with Ollama through its local API at `http://localhost:11434`.

## Project Documentation

The repository includes technical documentation and a presentation covering the system architecture, database design, application workflow, features, and AI integration.

## Contributors

- Manar Khamees
- Shaden Alanazi

**Project:** Medical Record Audit System (MRAS)  
**Organization:** Balsam Medical Care  
**Date:** August 2026
