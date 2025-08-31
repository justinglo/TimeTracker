import { useState, useCallback } from 'react';
import { apiClient, ApiError } from '../services/apiClient';

interface UseApiState<T> {
  data: T | null;
  loading: boolean;
  error: string | null;
}

interface UseApiReturn<T> extends UseApiState<T> {
  execute: (...args: any[]) => Promise<void>;
  reset: () => void;
}

export function useApi<T>(
  apiFunction: (...args: any[]) => Promise<T>
): UseApiReturn<T> {
  const [state, setState] = useState<UseApiState<T>>({
    data: null,
    loading: false,
    error: null,
  });

  const execute = useCallback(async (...args: any[]) => {
    setState(prev => ({ ...prev, loading: true, error: null }));
    
    try {
      const result = await apiFunction(...args);
      setState({ data: result, loading: false, error: null });
    } catch (error) {
      const errorMessage = error instanceof ApiError 
        ? error.message 
        : 'An unexpected error occurred';
      setState({ data: null, loading: false, error: errorMessage });
    }
  }, [apiFunction]);

  const reset = useCallback(() => {
    setState({ data: null, loading: false, error: null });
  }, []);

  return { ...state, execute, reset };
}

// Specific hooks for common operations
export function useUsers() {
  return useApi(apiClient.getUsers);
}

export function useProjects(userId?: string) {
  return useApi(() => apiClient.getProjects(userId));
}

export function useTasks(userId?: string, projectId?: string) {
  return useApi(() => apiClient.getTasks(userId, projectId));
}

export function useTimeLogs(userId?: string, date?: string) {
  return useApi(() => apiClient.getTimeLogs(userId, date));
}

export function useDashboardData(userId: string) {
  return useApi(() => apiClient.getDashboardData(userId));
}
