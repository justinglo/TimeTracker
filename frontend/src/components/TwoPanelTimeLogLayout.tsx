import React, { useState, useEffect } from 'react';
import TimeLogSelectionPanel from './TimeLogSelectionPanel';
import TimeLogDetailView from './TimeLogDetailView';
import ControlPanel from './ControlPanel';
import BreadcrumbNavigation from './BreadcrumbNavigation';
import { apiClient } from '../services/apiClient';
import { TimeLog, Project, Task } from '../types';

interface TimeLogEntry {
  id: string;
  description: string;
  project: string;
  task: string;
  duration: string;
  interval: string;
  startTime: string;
  endTime: string;
  color: string;
  notes?: string;
}

const TwoPanelTimeLogLayout: React.FC = () => {
  const [isTimerRunning, setIsTimerRunning] = useState(false);
  const [selectedDate, setSelectedDate] = useState(new Date());
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedIds, setSelectedIds] = useState<string[]>([]);
  const [activeEntry, setActiveEntry] = useState<TimeLogEntry | null>(null);
  const [timeLogs, setTimeLogs] = useState<TimeLog[]>([]);
  const [projects, setProjects] = useState<Project[]>([]);
  const [tasks, setTasks] = useState<Task[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const breadcrumbItems = [
    { label: 'Home', path: '/' },
    { label: 'Apps', path: '/apps' },
    { label: 'ClockWork', isActive: true },
  ];

  // Load data from API
  useEffect(() => {
    loadData();
  }, [selectedDate]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      
      // Load time logs for the selected date
      const dateString = selectedDate.toISOString().split('T')[0];
      const timeLogsData = await apiClient.getTimeLogs(undefined, dateString);
      setTimeLogs(timeLogsData);

      // Load projects and tasks for dropdowns
      const projectsData = await apiClient.getProjects();
      const tasksData = await apiClient.getTasks();
      setProjects(projectsData);
      setTasks(tasksData);
    } catch (err) {
      setError('Failed to load time logs. Please try again.');
      console.error('Error loading data:', err);
    } finally {
      setLoading(false);
    }
  };

  // Convert TimeLog to TimeLogEntry for the UI
  const convertToTimeLogEntry = (timeLog: TimeLog): TimeLogEntry => {
    const project = projects.find(p => p.id === timeLog.projectId);
    const task = tasks.find(t => t.id === timeLog.taskId);
    
    return {
      id: timeLog.id,
      description: timeLog.description,
      project: project?.name || 'Unknown Project',
      task: task?.title || 'Unknown Task',
      duration: timeLog.duration.toString(),
      interval: timeLog.interval,
      startTime: timeLog.startTime,
      endTime: timeLog.endTime,
      color: timeLog.color,
      notes: timeLog.notes,
    };
  };

  const timeLogEntries = timeLogs.map(convertToTimeLogEntry);

  // Control Panel Handlers
  const handleStartTimer = () => {
    setIsTimerRunning(true);
    console.log('Timer started');
  };

  const handleStopTimer = () => {
    setIsTimerRunning(false);
    console.log('Timer stopped');
  };

  const handleDateChange = (date: Date) => {
    setSelectedDate(date);
    console.log('Date changed to:', date);
  };

  const handleSearch = (query: string) => {
    setSearchQuery(query);
    console.log('Search query:', query);
  };

  const handleViewChange = (view: string) => {
    console.log('View changed to:', view);
  };

  // Selection Panel Handlers
  const handleSelectionChange = (selectedIds: string[]) => {
    setSelectedIds(selectedIds);
    console.log('Selected IDs:', selectedIds);
  };

  const handleRowClick = (entry: TimeLogEntry) => {
    setActiveEntry(entry);
    console.log('Row clicked:', entry);
  };

  // Detail View Handlers
  const handleAssociateProjectTask = async () => {
    if (!activeEntry) return;
    
    try {
      // This would open a modal to select project and task
      console.log('Associate project & task for:', activeEntry.id);
    } catch (err) {
      console.error('Error associating project & task:', err);
    }
  };

  const handleAdjust = async () => {
    if (!activeEntry) return;
    
    try {
      // This would open an edit modal
      console.log('Adjust time log:', activeEntry.id);
    } catch (err) {
      console.error('Error adjusting time log:', err);
    }
  };

  const handleSplit = async () => {
    if (!activeEntry) return;
    
    try {
      // This would open a split modal
      console.log('Split time log:', activeEntry.id);
    } catch (err) {
      console.error('Error splitting time log:', err);
    }
  };

  const handleDefaultProjectTask = async () => {
    if (!activeEntry) return;
    
    try {
      // This would set as default for future time logs
      console.log('Set as default project & task:', activeEntry.id);
    } catch (err) {
      console.error('Error setting default:', err);
    }
  };

  const handleSetAsWFH = async () => {
    if (!activeEntry) return;
    
    try {
      await apiClient.setAsWorkFromHome(activeEntry.id, true);
      await loadData(); // Reload data to reflect changes
      console.log('Set as WFH:', activeEntry.id);
    } catch (err) {
      console.error('Error setting as WFH:', err);
    }
  };

  const handleRestart = async () => {
    if (!activeEntry) return;
    
    try {
      await apiClient.restartTimeLog(activeEntry.id);
      await loadData(); // Reload data to reflect changes
      console.log('Restart time log:', activeEntry.id);
    } catch (err) {
      console.error('Error restarting time log:', err);
    }
  };

  const handleDelete = async () => {
    if (!activeEntry) return;
    
    try {
      await apiClient.deleteTimeLog(activeEntry.id);
      await loadData(); // Reload data to reflect changes
      setActiveEntry(null);
      console.log('Delete time log:', activeEntry.id);
    } catch (err) {
      console.error('Error deleting time log:', err);
    }
  };

  const handleCloseDetail = () => {
    setActiveEntry(null);
  };

  if (loading) {
    return (
      <div className="bg-gray-50 min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto"></div>
          <p className="mt-4 text-gray-600">Loading time logs...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-gray-50 min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="text-red-600 text-lg mb-2">Error</div>
          <p className="text-gray-600 mb-4">{error}</p>
          <button 
            onClick={loadData}
            className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
          >
            Retry
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-gray-50 min-h-screen">
      {/* Breadcrumb Navigation */}
      <BreadcrumbNavigation items={breadcrumbItems} />

      {/* Control Panel */}
      <ControlPanel
        isTimerRunning={isTimerRunning}
        selectedDate={selectedDate}
        searchQuery={searchQuery}
        onStartTimer={handleStartTimer}
        onStopTimer={handleStopTimer}
        onDateChange={handleDateChange}
        onSearch={handleSearch}
        onViewChange={handleViewChange}
      />

      {/* Two Panel Layout */}
      <div className="flex h-[calc(100vh-140px)]">
        {/* Left Panel - Selection */}
        <TimeLogSelectionPanel
          timeLogs={timeLogEntries}
          selectedIds={selectedIds}
          onSelectionChange={handleSelectionChange}
          onRowClick={handleRowClick}
          activeEntryId={activeEntry?.id}
        />

        {/* Right Panel - Detail View */}
        {activeEntry && (
          <TimeLogDetailView
            timeLog={activeEntry}
            onAssociateProjectTask={handleAssociateProjectTask}
            onAdjust={handleAdjust}
            onSplit={handleSplit}
            onDefaultProjectTask={handleDefaultProjectTask}
            onSetAsWFH={handleSetAsWFH}
            onRestart={handleRestart}
            onDelete={handleDelete}
            onClose={handleCloseDetail}
          />
        )}
      </div>
    </div>
  );
};

export default TwoPanelTimeLogLayout;
