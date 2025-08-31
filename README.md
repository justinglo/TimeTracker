# Time Tracking & Project Management Application

A full-stack web application built with .NET 8 Minimal API backend and React frontend for time tracking and project management.

## Features

- **User Management**: Preloaded users (justin, jesu, xavier) + dynamic user creation
- **Project Management**: Create and manage projects with descriptions
- **Task Management**: Create tasks with status tracking (Todo, In Progress, Completed)
- **Time Logging**: Log work hours against specific projects and tasks
- **User-Project Associations**: Assign users to projects (many-to-many)
- **Dashboard**: Overview of projects, tasks, and time logs
- **Responsive UI**: Modern interface built with Tailwind CSS

## Tech Stack

### Backend
- .NET 8 Minimal API
- C# with in-memory data storage
- RESTful API endpoints
- CORS enabled

### Frontend
- React 18 with TypeScript
- React Router for navigation
- Tailwind CSS for styling
- Context API for state management
- Functional components with hooks

## Project Structure

```
├── backend/                 # .NET 8 Minimal API Backend (SOLID Architecture)
│   ├── Program.cs          # Main application entry point with DI
│   ├── backend.csproj      # Project file
│   ├── backend.Tests.csproj # Test project file
│   ├── Interfaces/         # Service interfaces (SOLID principles)
│   │   ├── IUserService.cs
│   │   ├── IProjectService.cs
│   │   ├── ITaskService.cs
│   │   ├── ITimeLogService.cs
│   │   ├── IAssociationService.cs
│   │   ├── IDashboardService.cs
│   │   └── IDataRepository.cs
│   ├── Services/           # Service implementations
│   │   ├── UserService.cs
│   │   ├── ProjectService.cs
│   │   ├── TaskService.cs
│   │   ├── TimeLogService.cs
│   │   ├── AssociationService.cs
│   │   └── DashboardService.cs
│   ├── Models/             # Data models and DTOs
│   │   ├── User.cs
│   │   ├── Project.cs
│   │   ├── Task.cs
│   │   ├── TimeLog.cs
│   │   ├── UserProject.cs
│   │   ├── DashboardData.cs
│   │   └── Requests/       # Request models
│   │       ├── CreateUserRequest.cs
│   │       ├── CreateProjectRequest.cs
│   │       ├── CreateTaskRequest.cs
│   │       └── CreateTimeLogRequest.cs
│   ├── Data/               # Data access layer
│   │   └── InMemoryDataRepository.cs
│   └── Tests/              # API test files
│       ├── UsersControllerTests.cs
│       ├── ProjectsControllerTests.cs
│       ├── TasksControllerTests.cs
│       ├── TimeLogsControllerTests.cs
│       ├── AssociationsControllerTests.cs
│       └── DashboardControllerTests.cs
├── frontend/                # React TypeScript Frontend
│   ├── src/
│   │   ├── components/     # React components
│   │   ├── context/        # React context (authentication)
│   │   ├── services/       # API service functions
│   │   ├── types/          # TypeScript interfaces
│   │   ├── App.tsx         # Main app component
│   │   └── index.tsx       # Entry point
│   ├── public/             # Static assets
│   ├── package.json        # Frontend dependencies
│   └── tailwind.config.js  # Tailwind CSS configuration
└── README.md               # This file
```

## Architecture

This project follows **SOLID principles** and implements a clean architecture pattern:

### SOLID Principles Applied:
- **Single Responsibility Principle (SRP)**: Each service has one responsibility
- **Open/Closed Principle (OCP)**: Services are open for extension, closed for modification
- **Liskov Substitution Principle (LSP)**: Services can be substituted with their interfaces
- **Interface Segregation Principle (ISP)**: Clients depend only on interfaces they use
- **Dependency Inversion Principle (DIP)**: High-level modules depend on abstractions

### Architecture Layers:
- **Interfaces**: Define contracts for services
- **Services**: Implement business logic
- **Models**: Data transfer objects and domain models
- **Data**: Repository pattern for data access
- **Program.cs**: Minimal API with dependency injection

## Prerequisites

- .NET 8 SDK
- Node.js 16+ and npm
- Modern web browser

## Getting Started

### 1. Backend Setup

```bash
cd backend

# Restore .NET packages
dotnet restore

# Run the backend
dotnet run
```

The backend will start on `http://localhost:5000`

**Note**: The backend now uses Dependency Injection and follows SOLID principles. All services are automatically registered and injected where needed.

### 2. Frontend Setup

```bash
cd frontend

# Install dependencies
npm install

# Start the development server
npm start
```

The frontend will start on `http://localhost:3000`

### 3. Access the Application

Open your browser and navigate to `http://localhost:3000`

### 4. Running Tests

To run the backend API tests:

```bash
cd backend
dotnet test
```

The tests cover all API endpoints including:
- User management (CRUD operations, validation)
- Project management (CRUD operations, validation)
- Task management (CRUD operations, validation)
- Time logging (CRUD operations, validation)
- User-project associations (assign/remove, validation)
- Dashboard data retrieval (validation)

## Default Data

The application comes with preloaded data:

### Users
- justin (ID: 1)
- jesu (ID: 2)  
- xavier (ID: 3)

### Projects
- Website Redesign (shared between justin and xavier)
- Mobile App Development (shared between justin and jesu)
- Database Migration (jesu only)
- API Integration (xavier only)
- Justin's Special Project (justin only)
- Jesu's Research (jesu only)
- Xavier's Analytics (xavier only)

### Tasks
Each project has multiple tasks with different statuses (Todo, In Progress, Completed)

## API Endpoints

### Users
- `GET /api/users` - Get all users
- `POST /api/users` - Create new user
- `GET /api/users/{id}` - Get user by ID

### Projects
- `GET /api/projects` - Get all projects or user's projects
- `POST /api/projects` - Create new project

### Tasks
- `GET /api/tasks` - Get all tasks, user's tasks, or project's tasks
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update task

### User-Project Associations
- `POST /api/user-projects` - Assign user to project
- `DELETE /api/user-projects` - Remove user from project

### Time Logs
- `GET /api/time-logs` - Get time logs with optional filtering
- `POST /api/time-logs` - Create new time log
- `PUT /api/time-logs/{id}` - Update time log

### Dashboard
- `GET /api/dashboard/{userId}` - Get dashboard data for user

## Usage

1. **Login**: Select your username from the login page
2. **Dashboard**: View overview of your projects, tasks, and time logs
3. **Time Logs**: Log your work hours against specific projects and tasks
4. **Projects**: Create new projects and assign users
5. **Tasks**: Create and manage tasks with status updates
6. **Users**: Add new users to the system

## Features in Detail

### Time Logging
- Log hours for multiple tasks/projects in a single day
- Track work descriptions
- Filter logs by date
- View total hours per day

### Project Management
- Create projects with names and descriptions
- Assign users to projects
- View project progress and task completion

### Task Management
- Create tasks within projects
- Update task status (Todo → In Progress → Completed)
- Edit task details and reassign to different projects

### User Associations
- Many-to-many relationship between users and projects
- Users can be assigned to multiple projects
- Projects can have multiple users

## Development

### Backend Development
- The backend uses in-memory collections for data storage
- All data is reset when the application restarts
- API endpoints follow RESTful conventions
- CORS is enabled for frontend communication

### Frontend Development
- React components are functional with hooks
- TypeScript provides type safety
- Tailwind CSS for responsive design
- Context API for global state management

## Customization

### Adding New Features
- Backend: Add new endpoints in `Program.cs`
- Frontend: Create new components and add routes in `App.tsx`

### Styling
- Modify `tailwind.config.js` for theme customization
- Update component classes for visual changes

### Data Models
- Extend data models in `Program.cs` (backend)
- Update TypeScript interfaces in `frontend/src/types/index.ts`

## Troubleshooting

### Common Issues

1. **Backend won't start**: Ensure .NET 8 SDK is installed
2. **Frontend won't start**: Check Node.js version and run `npm install`
3. **API calls fail**: Verify backend is running on port 5000
4. **CORS errors**: Backend CORS is configured to allow all origins

### Port Conflicts
- Backend: Change port in `Program.cs` (line 5)
- Frontend: Change port in `package.json` scripts or use `PORT=3001 npm start`

## License

This project is open source and available under the MIT License.
