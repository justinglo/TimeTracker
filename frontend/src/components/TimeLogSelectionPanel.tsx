import React from 'react';

interface TimeLogEntry {
  id: string;
  description: string;
  project: string;
  task: string;
  duration: string;
  interval: string;
  isSelected?: boolean;
}

interface TimeLogSelectionPanelProps {
  timeLogs: TimeLogEntry[];
  selectedIds: string[];
  onSelectionChange: (selectedIds: string[]) => void;
  onItemClick: (entry: TimeLogEntry) => void;
  activeEntryId?: string;
}

const TimeLogSelectionPanel: React.FC<TimeLogSelectionPanelProps> = ({
  timeLogs,
  selectedIds,
  onSelectionChange,
  onItemClick,
  activeEntryId,
}) => {
  const handleSelectAll = (checked: boolean) => {
    if (checked) {
      const allIds = timeLogs.map(log => log.id);
      onSelectionChange(allIds);
    } else {
      onSelectionChange([]);
    }
  };

  const handleSelectEntry = (id: string, checked: boolean) => {
    let newSelectedIds: string[];
    if (checked) {
      newSelectedIds = [...selectedIds, id];
    } else {
      newSelectedIds = selectedIds.filter(selectedId => selectedId !== id);
    }
    onSelectionChange(newSelectedIds);
  };

  const formatDuration = (duration: string) => {
    const hours = parseFloat(duration);
    const h = Math.floor(hours);
    const m = Math.floor((hours - h) * 60);
    return `${h.toString().padStart(2, '0')}:${m.toString().padStart(2, '0')}:00`;
  };

  return (
    <div className="w-80 bg-gray-50 border-r border-gray-200 flex flex-col">
      {/* Header */}
      <div className="p-4 border-b border-gray-200 bg-white">
        <div className="flex items-center space-x-2">
          <input
            type="checkbox"
            checked={selectedIds.length === timeLogs.length && timeLogs.length > 0}
            onChange={(e) => handleSelectAll(e.target.checked)}
            className="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
          />
          <span className="text-sm font-medium text-gray-700">Description</span>
        </div>
      </div>

      {/* Time Log List */}
      <div className="flex-1 overflow-y-auto">
        {timeLogs.map((entry) => (
          <div
            key={entry.id}
            className={`p-4 border-b border-gray-100 cursor-pointer transition-colors ${
              activeEntryId === entry.id
                ? 'bg-blue-50 border-l-4 border-l-blue-500'
                : 'hover:bg-gray-100'
            }`}
            onClick={() => onItemClick(entry)}
          >
            <div className="flex items-start space-x-3">
              <input
                type="checkbox"
                checked={selectedIds.includes(entry.id)}
                onChange={(e) => {
                  e.stopPropagation();
                  handleSelectEntry(entry.id, e.target.checked);
                }}
                className="mt-1 rounded border-gray-300 text-blue-600 focus:ring-blue-500"
              />
              <div className="flex-1 min-w-0">
                <div className="text-sm font-medium text-gray-900 truncate">
                  {entry.description}
                </div>
                <div className="mt-1 flex items-center space-x-2 text-xs text-gray-500">
                  <span>{entry.interval}</span>
                  <span>•</span>
                  <span className="font-mono">{formatDuration(entry.duration)}</span>
                </div>
                <div className="mt-1 flex space-x-1">
                  <span className="inline-flex items-center px-1.5 py-0.5 rounded text-xs font-medium bg-blue-100 text-blue-800">
                    <svg className="w-3 h-3 mr-1" fill="currentColor" viewBox="0 0 24 24">
                      <path d="M20 6h-4V4c0-1.11-.89-2-2-2h-4c-1.11 0-2 .89-2 2v2H4c-1.11 0-1.99.89-1.99 2L2 19c0 1.11.89 2 2 2h16c1.11 0 2-.89 2-2V8c0-1.11-.89-2-2-2zm-6 0h-4V4h4v2z" />
                    </svg>
                    {entry.project}
                  </span>
                  <span className="inline-flex items-center px-1.5 py-0.5 rounded text-xs font-medium bg-green-100 text-green-800">
                    <svg className="w-3 h-3 mr-1" fill="currentColor" viewBox="0 0 24 24">
                      <path d="M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z" />
                    </svg>
                    {entry.task}
                  </span>
                </div>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Footer with selection info */}
      {selectedIds.length > 0 && (
        <div className="p-3 bg-blue-50 border-t border-blue-200">
          <div className="text-sm text-blue-700">
            {selectedIds.length} item{selectedIds.length !== 1 ? 's' : ''} selected
          </div>
        </div>
      )}
    </div>
  );
};

export default TimeLogSelectionPanel;
