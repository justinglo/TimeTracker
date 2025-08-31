import React from 'react';

interface BreadcrumbItem {
  label: string;
  path?: string;
  isActive?: boolean;
}

interface BreadcrumbNavigationProps {
  items: BreadcrumbItem[];
  onNavigate?: (path: string) => void;
}

const BreadcrumbNavigation: React.FC<BreadcrumbNavigationProps> = ({ items, onNavigate }) => {
  return (
    <nav className="bg-white border-b border-gray-200 px-4 py-3">
      <div className="max-w-7xl mx-auto">
        <ol className="flex items-center space-x-2">
          {items.map((item, index) => (
            <li key={index} className="flex items-center">
              {index > 0 && (
                <svg className="w-4 h-4 text-gray-400 mx-2" fill="currentColor" viewBox="0 0 24 24">
                  <path d="M9 5l7 7-7 7" />
                </svg>
              )}
              {item.isActive ? (
                <span className="text-sm font-medium text-gray-900">{item.label}</span>
              ) : (
                <button
                  onClick={() => item.path && onNavigate?.(item.path)}
                  className="text-sm text-gray-500 hover:text-gray-700 hover:underline"
                >
                  {item.label}
                </button>
              )}
            </li>
          ))}
        </ol>
      </div>
    </nav>
  );
};

export default BreadcrumbNavigation;
