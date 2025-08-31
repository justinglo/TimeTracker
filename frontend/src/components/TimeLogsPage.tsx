import React, { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { apiClient } from '../services/apiClient';
import { TimeLog, Project, Task, CreateTimeLogRequest } from '../types';

const TimeLogsPage: React.FC = () => {
  const { currentUser } = useAuth();
  const [timeLogs, setTimeLogs] = useState<TimeLog[]>([]);
  const [projects, setProjects] = useState<Project[]>([]);
  const [tasks, setTasks] = useState<Task[]>([]);
  const [selectedDate, setSelectedDate] = useState(new Date().toISOString().split('T')[0]);
  const [showAddForm, setShowAddForm] = useState(false);
  const [newLog, setNewLog] = useState<Partial<CreateTimeLogRequest>>({
    projectId: '',
    taskId: '',
    duration: 0,
    description: '',
    startTime: '',
    endTime: '',
    date: new Date().toISOString().split('T')[0],
    color: '#3B82F6'
  });

  useEffect(() => {
    if (currentUser) {
      loadData();
    }
  }, [currentUser, selectedDate]);

  const loadData = async () => {
    if (!currentUser) return;

    try {
      const [logsData, projectsData] = await Promise.all([
        apiClient.getTimeLogs(currentUser.id, selectedDate),
        apiClient.getProjects(currentUser.id)
      ]);
      
      setTimeLogs(logsData);
      setProjects(projectsData);
      
      // Load tasks for user's projects
      const tasksData = await apiClient.getTasks(currentUser.id);
      setTasks(tasksData);
    } catch (error) {
      console.error('Error loading time logs:', error);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!currentUser || !newLog.projectId || !newLog.taskId || !newLog.description) return;

    try {
      const createRequest: CreateTimeLogRequest = {
        userId: currentUser.id,
        projectId: newLog.projectId,
        taskId: newLog.taskId,
        description: newLog.description,
        duration: newLog.duration || 0,
        startTime: newLog.startTime || new Date().toISOString(),
        endTime: newLog.endTime || new Date().toISOString(),
        date: selectedDate,
        color: newLog.color || '#3B82F6',
        interval: newLog.interval || '',
        notes: newLog.notes || '',
        isWorkFromHome: newLog.isWorkFromHome || false
      };

      await apiClient.createTimeLog(createRequest);
      
      setNewLog({
        projectId: '',
        taskId: '',
        duration: 0,
        description: '',
        startTime: '',
        endTime: '',
        date: new Date().toISOString().split('T')[0],
        color: '#3B82F6'
      });
      setShowAddForm(false);
      loadData();
    } catch (error) {
      console.error('Error creating time log:', error);
    }
  };

  const getTotalHours = () => {
    return timeLogs.reduce((total, log) => total + log.duration, 0);
  };

  const availableTasks = tasks.filter(task => task.projectId === newLog.projectId);

  return (
    <div className="space-y-6">
      <div className="bg-white rounded-lg shadow-sm p-6">
        <div className="flex items-center justify-between mb-6">
          <div className="flex items-center space-x-3">
            <div className="w-8 h-8 bg-blue-100 rounded-lg flex items-center justify-center">
              <svg className="w-5 h-5 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" stroke-linejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
            <h1 className="text-2xl font-bold text-gray-900">Time Logs</h1>
          </div>
          <button
            onClick={() => setShowAddForm(true)}
            className="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md shadow-sm text-white bg-blue-600 hover:bg-blue-700 transition-colors duration-200"
          >
            <svg className="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" stroke-linejoin="round" strokeWidth={2} d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
            </svg>
            Log Time
          </button>
        </div>

        <div className="flex items-center space-x-4 mb-6">
          <div className="flex items-center space-x-2">
            <svg className="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" stroke-linejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
            </svg>
            <input
              type="date"
              value={selectedDate}
              onChange={(e) => setSelectedDate(e.target.value)}
              className="border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>
          <div className="text-sm text-gray-600">
            Total Hours: <span className="font-semibold">{getTotalHours().toFixed(2)}</span>
          </div>
        </div>

        {/* Add Time Log Form */}
        {showAddForm && (
          <div className="bg-gray-50 rounded-lg p-6 mb-6">
            <h3 className="text-lg font-medium text-gray-900 mb-4">Add Time Log</h3>
            <form onSubmit={handleSubmit} className="space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Project
                  </label>
                  <select
                    value={newLog.projectId}
                    onChange={(e) => setNewLog({ ...newLog, projectId: e.target.value, taskId: '' })}
                    className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
                    required
                  >
                    <option value="">Select Project</option>
                    {projects.map((project) => (
                      <option key={project.id} value={project.id}>
                        {project.name}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Task
                  </label>
                  <select
                    value={newLog.taskId}
                    onChange={(e) => setNewLog({ ...newLog, taskId: e.target.value })}
                    className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
                    required
                    disabled={!newLog.projectId}
                  >
                    <option value="">Select Task</option>
                    {availableTasks.map((task) => (
                      <option key={task.id} value={task.id}>
                        {task.title}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Duration (hours)
                  </label>
                  <input
                    type="number"
                    step="0.25"
                    min="0"
                    value={newLog.duration}
                    onChange={(e) => setNewLog({ ...newLog, duration: parseFloat(e.target.value) || 0 })}
                    className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
                    required
                  />
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Color
                  </label>
                  <input
                    type="color"
                    value={newLog.color}
                    onChange={(e) => setNewLog({ ...newLog, color: e.target.value })}
                    className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Description
                </label>
                <textarea
                  value={newLog.description}
                  onChange={(e) => setNewLog({ ...newLog, description: e.target.value })}
                  className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
                  rows={3}
                  required
                />
              </div>

              <div className="flex items-center space-x-4">
                <label className="flex items-center">
                  <input
                    type="checkbox"
                    checked={newLog.isWorkFromHome}
                    onChange={(e) => setNewLog({ ...newLog, isWorkFromHome: e.target.checked })}
                    className="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  />
                  <span className="ml-2 text-sm text-gray-700">Work from Home</span>
                </label>
              </div>

              <div className="flex justify-end space-x-3">
                <button
                  type="button"
                  onClick={() => setShowAddForm(false)}
                  className="px-4 py-2 border border-gray-300 rounded-md text-sm font-medium text-gray-700 hover:bg-gray-50"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  className="px-4 py-2 bg-blue-600 text-white rounded-md text-sm font-medium hover:bg-blue-700"
                >
                  Add Time Log
                </button>
              </div>
            </form>
          </div>
        )}

        {/* Time Logs List */}
        <div className="space-y-4">
          {timeLogs.length === 0 ? (
            <div className="text-center py-8">
              <svg className="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" stroke-linejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <h3 className="mt-2 text-sm font-medium text-gray-900">No time logs</h3>
              <p className="mt-1 text-sm text-gray-500">Get started by logging your first time entry.</p>
            </div>
          ) : (
            timeLogs.map((log) => {
              const project = projects.find(p => p.id === log.projectId);
              const task = tasks.find(t => t.id === log.taskId);
              
              return (
                <div
                  key={log.id}
                  className="bg-white border border-gray-200 rounded-lg p-4 hover:shadow-md transition-shadow"
                >
                  <div className="flex items-center justify-between">
                    <div className="flex-1">
                      <div className="flex items-center space-x-3">
                        <div
                          className="w-4 h-4 rounded-full"
                          style={{ backgroundColor: log.color }}
                        />
                        <h3 className="text-lg font-medium text-gray-900">{log.description}</h3>
                        {log.isWorkFromHome && (
                          <span className="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800">
                            WFH
                          </span>
                        )}
                      </div>
                      <div className="mt-2 flex items-center space-x-4 text-sm text-gray-500">
                        <span>{project?.name || 'Unknown Project'}</span>
                        <span>•</span>
                        <span>{task?.title || 'Unknown Task'}</span>
                        <span>•</span>
                        <span>{log.duration} hours</span>
                        <span>•</span>
                        <span>{log.interval}</span>
                      </div>
                      {log.notes && (
                        <p className="mt-2 text-sm text-gray-600">{log.notes}</p>
                      )}
                    </div>
                    <div className="flex items-center space-x-2">
                      <button className="text-gray-400 hover:text-gray-600">
                        <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" stroke-linejoin="round" strokeWidth={2} d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                        </svg>
                      </button>
                      <button className="text-gray-400 hover:text-red-600">
                        <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" stroke-linejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                        </svg>
                      </button>
                    </div>
                  </div>
                </div>
              );
            })
          )}
        </div>
      </div>
    </div>
  );
};

export default TimeLogsPage;
