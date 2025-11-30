"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import { API_BASE } from '@/app/lib/config';

interface Job {
  id: number;
  councilId: number;
  councilName: string;
  councilSlug: string;
  month: string;
  year: number;
  status: string;
  createdAt: string;
  startedAt: string | null;
  completedAt: string | null;
  duration: number | null;
  fileId: number | null;
  errorMessage: string | null;
  triggeredBy: string;
}

interface JobHistoryProps {
  refreshTrigger: number;
}

export default function JobHistory({ refreshTrigger }: JobHistoryProps) {
  const { getToken } = useAuth();
  const [jobs, setJobs] = useState<Job[]>([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [statusFilter, setStatusFilter] = useState("");
  const [councilFilter, setCouncilFilter] = useState("");

  const fetchJobs = async () => {
    setLoading(true);
    try {
      const token = await getToken();
      
      const params = new URLSearchParams({
        page: page.toString(),
        pageSize: "20",
      });

      if (statusFilter) params.append("status", statusFilter);
      if (councilFilter) params.append("councilSlug", councilFilter);

      const response = await fetch(
        `${API_BASE}/admin/background-scraping/history?${params}`,
        {
          headers: { "Authorization": `Bearer ${token}` },
        }
      );

      const data = await response.json();
      setJobs(data.jobs);
      setTotalPages(data.pagination.totalPages);
    } catch (error) {
      console.error("Error fetching job history:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchJobs();
  }, [page, statusFilter, councilFilter, refreshTrigger]);

  return (
    <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800">
      <div className="p-6 border-b border-brand-gray-800">
        <div className="flex items-center justify-between mb-4">
          <div>
            <h2 className="text-xl font-semibold text-foreground">Job History</h2>
            <p className="text-brand-gray-400 text-sm mt-1">
              All background scraping jobs
            </p>
          </div>
          <button
            onClick={() => fetchJobs()}
            className="px-4 py-2 bg-brand-gray-800 hover:bg-brand-gray-700 text-brand-gray-300 rounded-lg text-sm transition-colors"
          >
            Refresh
          </button>
        </div>

        {/* Filters */}
        <div className="flex gap-4">
          <select
            aria-label="Filter"
            value={statusFilter}
            onChange={(e) => {
              setStatusFilter(e.target.value);
              setPage(1);
            }}
            className="px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
          >
            <option value="">All Statuses</option>
            <option value="completed">Completed</option>
            <option value="failed">Failed</option>
            <option value="processing">Processing</option>
            <option value="pending">Pending</option>
          </select>

          <input
            type="text"
            placeholder="Filter by council..."
            value={councilFilter}
            onChange={(e) => {
              setCouncilFilter(e.target.value);
              setPage(1);
            }}
            className="px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
          />
        </div>
      </div>

      {loading ? (
        <div className="p-8 text-center text-brand-gray-400">Loading...</div>
      ) : jobs.length === 0 ? (
        <div className="p-8 text-center text-brand-gray-400">No jobs found</div>
      ) : (
        <>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-brand-gray-800/50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    Council
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    Period
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    Status
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    Created
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    Duration
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    File
                  </th>
                </tr>
              </thead>
              <tbody className="divide-y divide-brand-gray-800">
                {jobs.map((job) => (
                  <tr key={job.id} className="hover:bg-brand-gray-800/30">
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="text-sm font-medium text-foreground">
                        {job.councilName}
                      </div>
                      <div className="text-xs text-brand-gray-500">
                        {job.councilSlug}
                      </div>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                      {job.month} {job.year}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <span className={`px-2 py-1 rounded text-xs ${
                        job.status === 'Completed'
                          ? 'bg-green-500/20 text-green-400'
                          : job.status === 'Failed'
                          ? 'bg-red-500/20 text-red-400'
                          : job.status === 'Processing'
                          ? 'bg-brand-blue-500/20 text-brand-blue-400'
                          : 'bg-brand-gray-700 text-brand-gray-400'
                      }`}>
                        {job.status}
                      </span>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                      {new Date(job.createdAt).toLocaleString()}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                      {job.duration ? `${job.duration.toFixed(1)}s` : '-'}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm">
                      {job.fileId ? (
                        <span className="text-brand-blue-400">#{job.fileId}</span>
                      ) : (
                        <span className="text-brand-gray-500">-</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {/* Pagination */}
          {totalPages > 1 && (
            <div className="px-6 py-4 border-t border-brand-gray-800 flex items-center justify-between">
              <div className="text-sm text-brand-gray-400">
                Page {page} of {totalPages}
              </div>
              <div className="flex gap-2">
                <button
                  onClick={() => setPage(p => Math.max(1, p - 1))}
                  disabled={page === 1}
                  className="px-3 py-1 bg-brand-gray-800 hover:bg-brand-gray-700 disabled:bg-brand-gray-800 disabled:text-brand-gray-600 text-brand-gray-300 rounded text-sm transition-colors"
                >
                  Previous
                </button>
                <button
                  onClick={() => setPage(p => Math.min(totalPages, p + 1))}
                  disabled={page === totalPages}
                  className="px-3 py-1 bg-brand-gray-800 hover:bg-brand-gray-700 disabled:bg-brand-gray-800 disabled:text-brand-gray-600 text-brand-gray-300 rounded text-sm transition-colors"
                >
                  Next
                </button>
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}