export interface User {
  id: string;
  username: string;
  createdAt: string;
}

export interface Project {
  id: string;
  name: string;
  description: string;
  createdAt: string;
}

export interface Task {
  id: string;
  projectId: string;
  title: string;
  description: string;
  status: 'Todo' | 'InProgress' | 'Completed';
  createdAt: string;
}

export interface TimeLog {
  id: string;
  userId: string;
  projectId: string;
  taskId: string;
  date: string;
  hours: number;
  description: string;
  createdAt: string;
  project?: Project;
  task?: Task;
}

export interface DashboardData {
  user: User;
  projects: Project[];
  tasks: Task[];
  timeLogs: TimeLog[];
}

export interface CreateUserRequest {
  username: string;
}

export interface CreateProjectRequest {
  name: string;
  description: string;
}

export interface CreateTaskRequest {
  projectId: string;
  title: string;
  description: string;
  status?: 'Todo' | 'InProgress' | 'Completed';
}

export interface CreateTimeLogRequest {
  userId: string;
  projectId: string;
  taskId: string;
  date: string;
  hours: number;
  description: string;
}
