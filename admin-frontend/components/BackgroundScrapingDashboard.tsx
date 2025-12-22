
"use client";
import React from "react";
import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import { API_BASE } from '@/app/lib/config';

interface Job {
  id: number;
  councilId: number;
  councilName: string;
  month: string;
  year: number;
  status: string;
  detectionComment: string | null;
  startedAt: string | null;
  completedAt: string | null;
  duration: number | null;
  fileId: number | null;
  errorMessage: string | null;
}

interface BackgroundJobRun {
  id: number;
  startedAt: string;
  completedAt: string | null;
  status: string;
  totalCouncils: number;
  successfulCouncils: number;
  failedCouncils: number;
  triggeredBy: string;
  duration: number | null;
  jobs: Job[];
}

export default function BackgroundScrapingDashboard() {
  const { getToken } = useAuth();
  const [runs, setRuns] = useState<BackgroundJobRun[]>([]);
  const [loading, setLoading] = useState(true);
  const [triggering, setTriggering] = useState(false);
  const [expandedRunId, setExpandedRunId] = useState<number | null>(null);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const fetchRuns = async () => {
    setLoading(true);
    try {
      const token = await getToken();
      
      const response = await fetch(
        `${API_BASE}/admin/background-job-runs?page=${page}&pageSize=10`,
        {
          headers: { "Authorization": `Bearer ${token}` },
        }
      );

      const data = await response.json();
      setRuns(data.runs);
      setTotalPages(data.pagination.totalPages);
    } catch (error) {
      console.error("Error fetching background job runs:", error);
    } finally {
      setLoading(false);
    }
  };

  const triggerManualRun = async () => {
    setTriggering(true);
    try {
      const token = await getToken();
      await fetch(`${API_BASE}/admin/background-scraping/run-now`, {
        method: "POST",
        headers: {
          "Authorization": `Bearer ${token}`,
          "Content-Type": "application/json",
        },
      });
      await fetchRuns();
    } catch (error) {
      console.error("Error triggering run:", error);
    } finally {
      setTriggering(false);
    }
  };

  useEffect(() => {
    fetchRuns();
  }, [page]);

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleString('en-GB', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatDuration = (seconds: number | null) => {
    if (!seconds) return 'N/A';
    if (seconds < 60) return `${Math.round(seconds)}s`;
    return `${Math.round(seconds / 60)}m`;
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'completed':
        return 'bg-green-500/10 text-green-400 border-green-500/20';
      case 'running':
        return 'bg-blue-500/10 text-blue-400 border-blue-500/20';
      case 'failed':
        return 'bg-red-500/10 text-red-400 border-red-500/20';
      default:
        return 'bg-brand-gray-700 text-brand-gray-400';
    }
  };

  const toggleExpand = (runId: number) => {
    setExpandedRunId(expandedRunId === runId ? null : runId);
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <div className="text-brand-gray-400">Loading...</div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        
        <div className="flex gap-2">
          <button
            onClick={triggerManualRun}
            disabled={triggering}
            className="px-4 py-2 bg-brand-blue-600 hover:bg-brand-blue-500 disabled:bg-brand-gray-700 disabled:text-brand-gray-500 text-white rounded-lg text-sm transition-colors"
          >
            {triggering ? "Running..." : "Run Now"}
          </button>
          <button
            onClick={() => fetchRuns()}
            className="px-4 py-2 bg-brand-gray-800 hover:bg-brand-gray-700 text-brand-gray-300 rounded-lg text-sm transition-colors"
          >
            Refresh
          </button>
        </div>
      </div>

      {/* Runs Table */}
      <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800">
        {runs.length === 0 ? (
          <div className="p-8 text-center text-brand-gray-400">
            <p>No background job runs found. Click Run Now to create one.</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-brand-gray-800 border-b border-brand-gray-700">
                <tr>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Run Time</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Status</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Councils</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Success</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Failed</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Duration</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Triggered By</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300"></th>
                </tr>
              </thead>
              <tbody className="divide-y divide-brand-gray-800">
                {runs.map((run) => (
                    <React.Fragment key={run.id}>
                    <tr 
            
                      className="hover:bg-brand-gray-900/50 cursor-pointer"
                      onClick={() => toggleExpand(run.id)}
                    >
                      <td className="px-4 py-3 text-sm text-foreground">
                        {formatDate(run.startedAt)}
                      </td>
                      <td className="px-4 py-3 text-sm">
                        <span className={`px-2 py-1 rounded text-xs font-medium border ${getStatusColor(run.status)}`}>
                          {run.status}
                        </span>
                      </td>
                      <td className="px-4 py-3 text-sm text-brand-gray-400">{run.totalCouncils}</td>
                      <td className="px-4 py-3 text-sm text-green-400">{run.successfulCouncils}</td>
                      <td className="px-4 py-3 text-sm text-red-400">{run.failedCouncils}</td>
                      <td className="px-4 py-3 text-sm text-brand-gray-400">
                        {formatDuration(run.duration)}
                      </td>
                      <td className="px-4 py-3 text-sm text-brand-gray-400">{run.triggeredBy}</td>
                      <td className="px-4 py-3 text-sm text-brand-gray-400">
                        <svg 
                          className={`w-5 h-5 transition-transform ${expandedRunId === run.id ? 'rotate-180' : ''}`}
                          fill="none" 
                          stroke="currentColor" 
                          viewBox="0 0 24 24"
                        >
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 9l-7 7-7-7" />
                        </svg>
                      </td>
                    </tr>
                    
                    {/* Expanded Jobs */}
                    {expandedRunId === run.id && (
                      <tr>
                        <td colSpan={8} className="bg-brand-gray-950 p-4">
                          <div className="space-y-2">
                            <h3 className="text-sm font-semibold text-brand-gray-300 mb-3">
                              Council Results ({run.jobs.length})
                            </h3>
                            <div className="overflow-x-auto">
                              <table className="w-full">
                                <thead className="bg-brand-gray-900">
                                  <tr>
                                    <th className="px-3 py-2 text-left text-xs font-medium text-brand-gray-400">Council</th>
                                    <th className="px-3 py-2 text-left text-xs font-medium text-brand-gray-400">Period</th>
                                    <th className="px-3 py-2 text-left text-xs font-medium text-brand-gray-400">Detection Result</th>
                                    <th className="px-3 py-2 text-left text-xs font-medium text-brand-gray-400">Status</th>
                                    <th className="px-3 py-2 text-left text-xs font-medium text-brand-gray-400">Duration</th>
                                  </tr>
                                </thead>
                                <tbody className="divide-y divide-brand-gray-800">
                                  {run.jobs.map((job) => (
                                    <tr key={job.id} className="hover:bg-brand-gray-900/30">
                                      <td className="px-3 py-2 text-xs text-foreground">{job.councilName}</td>
                                      <td className="px-3 py-2 text-xs text-brand-gray-400">
                                        {job.month.charAt(0).toUpperCase() + job.month.slice(1)} {job.year}
                                      </td>
                                      <td className="px-3 py-2 text-xs">
                                        <span className={
                                          job.detectionComment?.includes('New month') 
                                            ? 'text-green-400' 
                                            : job.detectionComment?.includes('No new') 
                                            ? 'text-brand-gray-400'
                                            : 'text-yellow-400'
                                        }>
                                          {job.detectionComment || 'N/A'}
                                        </span>
                                      </td>
                                      <td className="px-3 py-2 text-xs">
                                        <span className={`px-2 py-0.5 rounded text-xs ${getStatusColor(job.status)}`}>
                                          {job.status}
                                        </span>
                                      </td>
                                      <td className="px-3 py-2 text-xs text-brand-gray-400">
                                        {formatDuration(job.duration)}
                                      </td>
                                    </tr>
                                  ))}
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </td>
                      </tr>
                    )}
                  </React.Fragment>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {/* Pagination */}
        {totalPages > 1 && (
          <div className="flex items-center justify-between px-4 py-3 border-t border-brand-gray-800">
            <button
              onClick={() => setPage(p => Math.max(1, p - 1))}
              disabled={page === 1}
              className="px-3 py-1 bg-brand-gray-800 hover:bg-brand-gray-700 disabled:bg-brand-gray-900 disabled:text-brand-gray-600 text-brand-gray-300 rounded text-sm transition-colors"
            >
              Previous
            </button>
            <span className="text-sm text-brand-gray-400">
              Page {page} of {totalPages}
            </span>
            <button
              onClick={() => setPage(p => Math.min(totalPages, p + 1))}
              disabled={page === totalPages}
              className="px-3 py-1 bg-brand-gray-800 hover:bg-brand-gray-700 disabled:bg-brand-gray-900 disabled:text-brand-gray-600 text-brand-gray-300 rounded text-sm transition-colors"
            >
              Next
            </button>
          </div>
        )}
      </div>
    </div>
  );
}