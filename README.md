

\# EduTrack — ADO.NET Edition



A full-stack Learning Management System developed using

ASP.NET Core Web API, ADO.NET, Microsoft SQL Server

and AngularJS.



\## Project Overview



EduTrack provides a centralized learning platform where

Teachers can manage courses and learning resources,

while Students can browse courses and access educational

materials.



The project demonstrates layered architecture, REST API

communication, database connectivity, authentication,

authorization, automated testing and local web hosting.



\## Technology Stack



| Layer | Technology |

|---|---|

| Frontend | AngularJS 1.8.3 |

| UI | HTML5, CSS3, JavaScript |

| Backend | ASP.NET Core Web API (.NET 9) |

| Data Access | ADO.NET |

| Database | Microsoft SQL Server |

| Authentication | JWT Bearer Authentication |

| Authorization | Role-Based Access Control |

| API Testing | Swagger |

| Backend Testing | xUnit and Moq |

| Frontend Testing | Jasmine and Karma |

| Hosting | Kestrel and IIS Express |

| Version Control | Git and GitHub |

| IDE | Visual Studio 2022 |



\## Features



\### Authentication and Authorization



\- User registration and login

\- Secure password hashing

\- JWT token generation and validation

\- Teacher and Student roles

\- Protected REST API endpoints

\- Automatic JWT attachment through HTTP interceptors

\- Session management and logout



\### Teacher Portal



\- Interactive dashboard

\- Course creation, retrieval, updating and deletion

\- Learning resource management

\- Course and category filtering

\- Search functionality

\- User profile

\- Dynamic database statistics



\### Student Portal



\- Student dashboard

\- Browse available courses

\- Search and filter courses

\- Access learning resources

\- Read-only permissions

\- User profile



\## System Architecture



AngularJS Frontend

&#x20;   |

&#x20;   | REST API / JSON / JWT

&#x20;   |

ASP.NET Core Controllers

&#x20;   |

Business Logic Services

&#x20;   |

Repository Layer

&#x20;   |

ADO.NET

&#x20;   |

SQL Server Database



\## ADO.NET Implementation



\### Connected Architecture



\- SqlConnection

\- SqlCommand

\- SqlParameter

\- SqlDataReader

\- ExecuteReaderAsync

\- ExecuteScalarAsync

\- ExecuteNonQueryAsync



Used for authentication, course management,

category retrieval and resource management.



\### Disconnected Architecture



\- SqlDataAdapter

\- DataSet

\- DataTable

\- DataRow



Used for dashboard statistics and reporting.



\## Database Design



Database Name: EduTrack\_ADONET\_DB



Tables:



\- Users

\- Categories

\- Courses

\- Resources



Relationships:



\- Users to Courses: One-to-Many

\- Categories to Courses: One-to-Many

\- Courses to Resources: One-to-Many



Database constraints include primary keys, foreign keys,

unique constraints, check constraints and cascade deletion.



\## REST API Endpoints



| Method | Endpoint | Purpose |

|---|---|---|

| POST | /api/Auth/register | Register user |

| POST | /api/Auth/login | Authenticate user |

| GET | /api/Auth/me | Retrieve user profile |

| GET | /api/Auth/teacher-check | Verify Teacher access |

| GET | /api/Categories | Retrieve categories |

| GET | /api/Courses | Retrieve all courses |

| GET | /api/Courses/{id} | Retrieve course |

| POST | /api/Courses | Create course |

| PUT | /api/Courses/{id} | Update course |

| DELETE | /api/Courses/{id} | Delete course |

| GET | /api/Resources | Retrieve resources |

| GET | /api/Resources?courseId=1 | Filter resources |

| GET | /api/Resources/{id} | Retrieve resource |

| POST | /api/Resources | Create resource |

| PUT | /api/Resources/{id} | Update resource |

| DELETE | /api/Resources/{id} | Delete resource |

| GET | /api/Dashboard | Dashboard statistics |

| GET | /api/Health | Application health |

| GET | /api/Health/database | Database connectivity |



\## Project Structure



EduTrack.ADONET.API/

├── EduTrack.ADONET.API/

│   ├── Configuration/

│   ├── Constants/

│   ├── Controllers/

│   ├── Data/

│   ├── DTOs/

│   ├── Exceptions/

│   ├── Interfaces/

│   ├── Middleware/

│   ├── Models/

│   ├── Repositories/

│   ├── Services/

│   └── wwwroot/

├── EduTrack.ADONET.Tests/

├── FrontEnd/

├── DataBase/

├── Documentation/

├── README.md

└── .gitignore



\## Setup Instructions



\### Prerequisites



\- Visual Studio 2022

\- .NET 9 SDK

\- Microsoft SQL Server

\- SQL Server Management Studio

\- Node.js and npm

\- Git



\### Database Setup



Execute the following SQL scripts in SSMS:



1\. DataBase/EduTrack\_ADONET\_DB.sql

2\. DataBase/SeedCategories.sql



\### Backend Configuration



Configure ConnectionStrings:DefaultConnection

using the local SQL Server instance.



Configure Jwt:Key using .NET User Secrets.



Do not commit passwords, JWT signing keys or other

sensitive credentials to source control.



Restore dependencies using:



&#x20;   dotnet restore



\### Frontend Setup



Navigate to the FrontEnd directory:



&#x20;   cd FrontEnd

&#x20;   npm ci

&#x20;   npm run build



The frontend build generates static files inside the

API project's wwwroot/edutrack directory.



\### Run the Application



1\. Open the solution in Visual Studio.

2\. Set EduTrack.ADONET.API as the startup project.

3\. Select HTTPS or IIS Express.

4\. Press F5.



\## Application URLs



Kestrel:



\- https://localhost:7100/edutrack/

\- https://localhost:7100/swagger



IIS Express:



\- https://localhost:44371/edutrack/

\- https://localhost:44371/swagger



\## Automated Testing



\### Backend Testing



&#x20;   dotnet test



\### Frontend Testing



&#x20;   cd FrontEnd

&#x20;   npm test



\### Verified Test Results



| Test Module | Total | Passed | Failed |

|---|---:|---:|---:|

| Authentication Service | 5 | 5 | 0 |

| Course Service | 6 | 6 | 0 |

| Resource Service | 3 | 3 | 0 |

| Dashboard Service | 2 | 2 | 0 |

| AngularJS Frontend | 6 | 6 | 0 |

| Total | 22 | 22 | 0 |



Automated test pass rate: 100%



\## Security Implementation



\- Parameterized SQL queries

\- Secure password hashing

\- JWT authentication

\- Role-based authorization

\- DTO input validation

\- Database constraints

\- Global exception handling

\- HTTPS communication

\- Secret management using .NET User Secrets



\## Hosting



The application has been successfully executed using

both Kestrel and IIS Express.



The AngularJS frontend and ASP.NET Core REST API

are hosted together using same-origin communication.



\## Learning Outcomes



\- Full-stack application development

\- Connected and disconnected ADO.NET

\- SQL Server relational database design

\- RESTful API development

\- Dependency Injection

\- Repository and Service patterns

\- JWT authentication and authorization

\- AngularJS application development

\- Frontend and backend integration

\- Automated unit testing

\- IIS Express hosting

\- Git and GitHub source control



\## Project Status



Full-stack development and automated unit testing

completed. Local hosting verified.



\## Purpose



This project was developed as a practical learning

assignment to understand end-to-end application

development using ADO.NET.



AngularJS is used to satisfy the educational technology

requirements of this project. This application is not

intended as a production-ready deployment.



