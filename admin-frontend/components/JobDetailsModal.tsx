"use client";

interface JobDetailsModalProps {
  job: {
    id: number;
    councilName: string;
    month: string;
    year: number;
    status: string;
    triggeredBy: string;
    startedAt: string | null;
    completedAt: string | null;
    errorMessage: string | null;
    fileId: number | null;
    createdAt: string;
  };
  onClose: () => void;
}

export default function JobDetailsModal({ job, onClose }: JobDetailsModalProps) {
  const formatDate = (dateString: string | null) => {
    if (!dateString) return "N/A";
    return new Date(dateString).toLocaleString();
  };

  const getDuration = (start: string | null, end: string | null) => {
    if (!start || !end) return "N/A";
    const duration = new Date(end).getTime() - new Date(start).getTime();
    const seconds = Math.floor(duration / 1000);
    return `${seconds}s`;
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case "completed": return "text-green-400 bg-green-900/20";
      case "running": return "text-blue-400 bg-blue-900/20";
      case "failed": return "text-red-400 bg-red-900/20";
      case "pending": return "text-yellow-400 bg-yellow-900/20";
      default: return "text-brand-gray-400 bg-brand-gray-800";
    }
  };

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50" onClick={onClose}>
      <div 
        className="bg-brand-gray-900 rounded-lg shadow-xl border border-brand-gray-700 max-w-2xl w-full mx-4 max-h-[90vh] overflow-y-auto"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Header */}
        <div className="p-6 border-b border-brand-gray-800 flex justify-between items-center">
          <h2 className="text-2xl font-bold text-foreground">Job Details #{job.id}</h2>
          <button
            aria-label="Close"
            onClick={onClose}
            className="text-brand-gray-400 hover:text-foreground transition-colors"
          >
            <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>

        {/* Content */}
        <div className="p-6 space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-sm text-brand-gray-400">Council</label>
              <p className="text-foreground font-medium">{job.councilName}</p>
            </div>
            <div>
              <label className="text-sm text-brand-gray-400">Period</label>
              <p className="text-foreground font-medium">
                {job.month.charAt(0).toUpperCase() + job.month.slice(1)} {job.year}
              </p>
            </div>
          </div>

          <div>
            <label className="text-sm text-brand-gray-400">Status</label>
            <div className="mt-1">
              <span className={`px-3 py-1 rounded text-sm font-medium ${getStatusColor(job.status)}`}>
                {job.status}
              </span>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-sm text-brand-gray-400">Created At</label>
              <p className="text-foreground">{formatDate(job.createdAt)}</p>
            </div>
            <div>
              <label className="text-sm text-brand-gray-400">Triggered By</label>
              <p className="text-foreground font-mono text-sm">{job.triggeredBy}</p>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-sm text-brand-gray-400">Started At</label>
              <p className="text-foreground">{formatDate(job.startedAt)}</p>
            </div>
            <div>
              <label className="text-sm text-brand-gray-400">Completed At</label>
              <p className="text-foreground">{formatDate(job.completedAt)}</p>
            </div>
          </div>

          <div>
            <label className="text-sm text-brand-gray-400">Duration</label>
            <p className="text-foreground">{getDuration(job.startedAt, job.completedAt)}</p>
          </div>

          {job.fileId && (
            <div>
              <label className="text-sm text-brand-gray-400">File ID</label>
              <p className="text-foreground">#{job.fileId}</p>
            </div>
          )}

          {job.errorMessage && (
            <div>
              <label className="text-sm text-brand-gray-400">Error Message</label>
              <div className="mt-1 p-3 bg-red-900/20 border border-red-800 rounded text-red-400 text-sm font-mono whitespace-pre-wrap">
                {job.errorMessage}
              </div>
            </div>
          )}
        </div>

        {/* Footer */}
        <div className="p-6 border-t border-brand-gray-800 flex justify-end">
          <button
            onClick={onClose}
            className="px-4 py-2 bg-brand-gray-800 hover:bg-brand-gray-700 text-foreground rounded-md transition-colors"
          >
            Close
          </button>
        </div>
      </div>
    </div>
  );
}