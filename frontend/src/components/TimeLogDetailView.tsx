import React from 'react';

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

interface TimeLogDetailViewProps {
  entry: TimeLogEntry | null;
  onClose: () => void;
  onAssociateProjectTask: (entry: TimeLogEntry) => void;
  onAdjust: (entry: TimeLogEntry) => void;
  onSplit: (entry: TimeLogEntry) => void;
  onDefaultProjectTask: (entry: TimeLogEntry) => void;
  onSetAsWFH: (entry: TimeLogEntry) => void;
  onRestart: (entry: TimeLogEntry) => void;
  onDelete: (entry: TimeLogEntry) => void;
}

const TimeLogDetailView: React.FC<TimeLogDetailViewProps> = ({
  entry,
  onClose,
  onAssociateProjectTask,
  onAdjust,
  onSplit,
  onDefaultProjectTask,
  onSetAsWFH,
  onRestart,
  onDelete,
}) => {
  if (!entry) {
    return (
      <div className="flex-1 bg-white flex items-center justify-center">
        <div className="text-center text-gray-500">
          <svg className="w-12 h-12 mx-auto mb-4 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
          <p className="text-lg font-medium">Select a time log to view details</p>
          <p className="text-sm">Choose an entry from the list to see its full information</p>
        </div>
      </div>
    );
  }

  const formatDuration = (duration: string) => {
    const hours = parseFloat(duration);
    const h = Math.floor(hours);
    const m = Math.floor((hours - h) * 60);
    return `${h.toString().padStart(2, '0')}:${m.toString().padStart(2, '0')}:00`;
  };

  return (
    <div className="flex-1 bg-white flex flex-col">
      {/* Header */}
      <div className="p-6 border-b border-gray-200">
        <div className="flex items-center justify-between">
          <h2 className="text-xl font-semibold text-gray-900">{entry.description}</h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>

        {/* Project & Task Tags */}
        <div className="mt-4 flex space-x-2">
          <span className="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-gray-100 text-gray-800">
            <svg className="w-4 h-4 mr-2" fill="currentColor" viewBox="0 0 24 24">
              <path d="M20 6h-4V4c0-1.11-.89-2-2-2h-4c-1.11 0-2 .89-2 2v2H4c-1.11 0-1.99.89-1.99 2L2 19c0 1.11.89 2 2 2h16c1.11 0 2-.89 2-2V8c0-1.11-.89-2-2-2zm-6 0h-4V4h4v2z" />
            </svg>
            {entry.project}
          </span>
          <span className="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-gray-100 text-gray-800">
            <svg className="w-4 h-4 mr-2" fill="currentColor" viewBox="0 0 24 24">
              <path d="M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z" />
            </svg>
            {entry.task}
          </span>
        </div>

        {/* Time Information */}
        <div className="mt-4 flex items-center space-x-4">
          <div className="text-lg font-medium text-gray-900">
            {entry.interval}
          </div>
          <div className="text-gray-400">|</div>
          <div className="text-lg font-mono text-gray-900">
            {formatDuration(entry.duration)}
          </div>
          <div className="ml-auto">
            <div className="w-8 h-8 bg-gray-200 rounded-full flex items-center justify-center">
              <svg className="w-4 h-4 text-gray-600" fill="currentColor" viewBox="0 0 24 24">
                <path d="M19 3H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm-5 14H7v-2h7v2zm3-4H7v-2h10v2zm0-4H7V7h10v2z" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      {/* Action Buttons */}
      <div className="p-6 flex-1">
        <div className="grid grid-cols-2 gap-3">
          <button
            onClick={() => onAssociateProjectTask(entry)}
            className="px-4 py-3 border border-blue-300 text-blue-700 bg-white rounded-lg hover:bg-blue-50 hover:border-blue-400 transition-colors text-sm font-medium"
          >
            Associate Project & Task
          </button>
          <button
            onClick={() => onAdjust(entry)}
            className="px-4 py-3 border border-blue-300 text-blue-700 bg-white rounded-lg hover:bg-blue-50 hover:border-blue-400 transition-colors text-sm font-medium"
          >
            Adjust
          </button>
          <button
            onClick={() => onSplit(entry)}
            className="px-4 py-3 border border-blue-300 text-blue-700 bg-white rounded-lg hover:bg-blue-50 hover:border-blue-400 transition-colors text-sm font-medium"
          >
            Split
          </button>
          <button
            onClick={() => onDefaultProjectTask(entry)}
            className="px-4 py-3 border border-blue-300 text-blue-700 bg-white rounded-lg hover:bg-blue-50 hover:border-blue-400 transition-colors text-sm font-medium"
          >
            Default Project & Task
          </button>
          <button
            onClick={() => onSetAsWFH(entry)}
            className="px-4 py-3 border border-blue-300 text-blue-700 bg-white rounded-lg hover:bg-blue-50 hover:border-blue-400 transition-colors text-sm font-medium"
          >
            Set as WFH
          </button>
          <button
            onClick={() => onRestart(entry)}
            className="px-4 py-3 border border-blue-300 text-blue-700 bg-white rounded-lg hover:bg-blue-50 hover:border-blue-400 transition-colors text-sm font-medium"
          >
            Restart
          </button>
          <button
            onClick={() => onDelete(entry)}
            className="px-4 py-3 border border-red-300 text-red-700 bg-white rounded-lg hover:bg-red-50 hover:border-red-400 transition-colors text-sm font-medium col-span-2"
          >
            Delete
          </button>
        </div>

        {/* Additional Details */}
        {entry.notes && (
          <div className="mt-6">
            <h3 className="text-sm font-medium text-gray-700 mb-2">Notes</h3>
            <div className="p-3 bg-gray-50 rounded-lg text-sm text-gray-600">
              {entry.notes}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default TimeLogDetailView;
