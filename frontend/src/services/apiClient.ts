import { 
  User, 
  Project, 
  Task, 
  TimeLog, 
  DashboardData, 
  CreateUserRequest, 
  CreateProjectRequest, 
  CreateTaskRequest, 
  CreateTimeLogRequest,
  UpdateTimeLogRequest,
  SearchTimeLogRequest,
  BulkUpdateTimeLogRequest,
  AssignUserToProjectRequest
} from '../types';

const API_BASE = 'http://localhost:5000/api';

interface ApiResponse<T> {
  data?: T;
  error?: string;
}

class ApiError extends Error {
  constructor(message: string, public status: number) {
    super(message);
    this.name = 'ApiError';
  }
}

class ApiClient {
  private async request<T>(url: string, options?: RequestInit): Promise<T> {
    try {
      const response = await fetch(`${API_BASE}${url}`, {
        headers: {
          'Content-Type': 'application/json',
          ...options?.headers,
        },
        ...options,
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        throw new ApiError(errorData.error || `HTTP ${response.status}`, response.status);
      }

      return await response.json();
    } catch (error) {
      if (error instanceof ApiError) {
        throw error;
      }
      throw new ApiError('Network error', 0);
    }
  }

  // Users
  async getUsers(): Promise<User[]> {
    return this.request<User[]>('/users');
  }

  async createUser(request: CreateUserRequest): Promise<User> {
    return this.request<User>('/users', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async getUser(id: string): Promise<User> {
    return this.request<User>(`/users/${id}`);
  }

  async checkUserExists(username: string): Promise<boolean> {
    return this.request<boolean>(`/users/exists/${username}`);
  }

  // Projects
  async getProjects(userId?: string): Promise<Project[]> {
    const url = userId ? `/projects?userId=${userId}` : '/projects';
    return this.request<Project[]>(url);
  }

  async createProject(request: CreateProjectRequest): Promise<Project> {
    return this.request<Project>('/projects', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async getProject(id: string): Promise<Project> {
    return this.request<Project>(`/projects/${id}`);
  }

  async getUserProjects(userId: string): Promise<Project[]> {
    return this.request<Project[]>(`/projects/user/${userId}`);
  }

  // Tasks
  async getTasks(userId?: string, projectId?: string): Promise<Task[]> {
    const params = new URLSearchParams();
    if (userId) params.append('userId', userId);
    if (projectId) params.append('projectId', projectId);
    
    const url = params.toString() ? `/tasks?${params.toString()}` : '/tasks';
    return this.request<Task[]>(url);
  }

  async createTask(request: CreateTaskRequest): Promise<Task> {
    return this.request<Task>('/tasks', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async updateTask(id: string, request: Partial<CreateTaskRequest>): Promise<Task> {
    return this.request<Task>(`/tasks/${id}`, {
      method: 'PUT',
      body: JSON.stringify(request),
    });
  }

  async getTask(id: string): Promise<Task> {
    return this.request<Task>(`/tasks/${id}`);
  }

  async getProjectTasks(projectId: string): Promise<Task[]> {
    return this.request<Task[]>(`/tasks/project/${projectId}`);
  }

  async getUserTasks(userId: string): Promise<Task[]> {
    return this.request<Task[]>(`/tasks/user/${userId}`);
  }

  // Time Logs
  async getTimeLogs(userId?: string, date?: string): Promise<TimeLog[]> {
    const params = new URLSearchParams();
    if (userId) params.append('userId', userId);
    if (date) params.append('date', date);
    
    const url = params.toString() ? `/timelogs?${params.toString()}` : '/timelogs';
    return this.request<TimeLog[]>(url);
  }

  async createTimeLog(request: CreateTimeLogRequest): Promise<TimeLog> {
    return this.request<TimeLog>('/timelogs', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async updateTimeLog(id: string, request: UpdateTimeLogRequest): Promise<TimeLog> {
    return this.request<TimeLog>(`/timelogs/${id}`, {
      method: 'PUT',
      body: JSON.stringify(request),
    });
  }

  async deleteTimeLog(id: string): Promise<void> {
    return this.request<void>(`/timelogs/${id}`, {
      method: 'DELETE',
    });
  }

  async getTimeLog(id: string): Promise<TimeLog> {
    return this.request<TimeLog>(`/timelogs/${id}`);
  }

  async searchTimeLogs(request: SearchTimeLogRequest): Promise<TimeLog[]> {
    return this.request<TimeLog[]>('/timelogs/search', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async getTimelineData(date: string, userId?: string): Promise<TimeLog[]> {
    const url = userId ? `/timelogs/timeline/${date}?userId=${userId}` : `/timelogs/timeline/${date}`;
    return this.request<TimeLog[]>(url);
  }

  async bulkUpdateTimeLogs(request: BulkUpdateTimeLogRequest): Promise<void> {
    return this.request<void>('/timelogs/bulk-update', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async bulkDeleteTimeLogs(timeLogIds: string[]): Promise<void> {
    return this.request<void>('/timelogs/bulk-delete', {
      method: 'DELETE',
      body: JSON.stringify(timeLogIds),
    });
  }

  async associateProjectTask(timeLogId: string, projectId: string, taskId: string): Promise<TimeLog> {
    return this.request<TimeLog>(`/timelogs/${timeLogId}/associate?projectId=${projectId}&taskId=${taskId}`, {
      method: 'POST',
    });
  }

  async setAsWorkFromHome(timeLogId: string, isWorkFromHome: boolean): Promise<TimeLog> {
    return this.request<TimeLog>(`/timelogs/${timeLogId}/set-wfh?isWorkFromHome=${isWorkFromHome}`, {
      method: 'POST',
    });
  }

  async restartTimeLog(timeLogId: string): Promise<TimeLog> {
    return this.request<TimeLog>(`/timelogs/${timeLogId}/restart`, {
      method: 'POST',
    });
  }

  // Associations
  async assignUserToProject(request: AssignUserToProjectRequest): Promise<void> {
    return this.request<void>('/associations/assign', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async removeUserFromProject(request: AssignUserToProjectRequest): Promise<void> {
    return this.request<void>('/associations/remove', {
      method: 'DELETE',
      body: JSON.stringify(request),
    });
  }

  async getUsersForProject(projectId: string): Promise<User[]> {
    return this.request<User[]>(`/associations/project/${projectId}/users`);
  }

  async getProjectsForUser(userId: string): Promise<Project[]> {
    return this.request<Project[]>(`/associations/user/${userId}/projects`);
  }

  // Dashboard
  async getDashboardData(userId: string): Promise<DashboardData> {
    return this.request<DashboardData>(`/dashboard/${userId}`);
  }

  async getDashboardSummary(userId: string): Promise<any> {
    return this.request<any>(`/dashboard/${userId}/summary`);
  }

  async getRecentActivity(userId: string): Promise<any[]> {
    return this.request<any[]>(`/dashboard/${userId}/activity`);
  }
}

export const apiClient = new ApiClient();
export { ApiError };
