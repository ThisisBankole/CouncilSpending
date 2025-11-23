"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import JobDetailsModal from "./JobDetailsModal";
import { API_BASE } from '@/app/lib/config'

interface ScrapeJob {
  id: number;
  councilId: number;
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
}

export default function JobStatusViewer() {
  const { getToken } = useAuth();
  const [jobs, setJobs] = useState<ScrapeJob[]>([]);
  const [loading, setLoading] = useState(true);
  const [statusFilter, setStatusFilter] = useState<string>("all");
  const [selectedJob, setSelectedJob] = useState<ScrapeJob | null>(null);
  const [retrying, setRetrying] = useState<number | null>(null);

  const fetchJobs = async () => {
    setLoading(true);
    try {
      const token = await getToken();
      
   
      const params = new URLSearchParams();
      if (statusFilter !== "all") {
        params.append("status", statusFilter);
      }
      
      const url = `${API_BASE}/admin/scrape/jobs${params.toString() ? `?${params.toString()}` : ''}`;
      
      const response = await fetch(url, {
        headers: {
          "Authorization": `Bearer ${token}`,
        },
      });

      const data = await response.json();
      setJobs(data);
    } catch (error) {
      console.error("Error fetching jobs:", error);
    } finally {
      setLoading(false);
    }
  };

  const retryJob = async (job: ScrapeJob) => {
    setRetrying(job.id);
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/scrape/trigger`, {
        method: "POST",
        headers: {
          "Authorization": `Bearer ${token}`,
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          councilId: job.councilId,
          month: job.month,
          year: job.year,
        }),
      });

      if (response.ok) {
        alert(`Retry triggered for ${job.councilName} ${job.month} ${job.year}`);
        await fetchJobs();
      } else {
        alert("Failed to retry job");
      }
    } catch (error) {
      console.error("Error retrying job:", error);
      alert("Error retrying job");
    } finally {
      setRetrying(null);
    }
  };

    useEffect(() => {
    fetchJobs();
    }, [statusFilter]);

  const getStatusColor = (status: string) => {
    switch (status) {
      case "completed": return "text-green-400 bg-green-900/20";
      case "running": return "text-blue-400 bg-blue-900/20";
      case "failed": return "text-red-400 bg-red-900/20";
      case "pending": return "text-yellow-400 bg-yellow-900/20";
      default: return "text-brand-gray-400 bg-brand-gray-800";
    }
  };

  const formatDate = (dateString: string | null) => {
    if (!dateString) return "-";
    return new Date(dateString).toLocaleString();
  };

  const getDuration = (start: string | null, end: string | null) => {
    if (!start || !end) return "-";
    const duration = new Date(end).getTime() - new Date(start).getTime();
    const seconds = Math.floor(duration / 1000);
    return `${seconds}s`;
  };

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-xl font-semibold text-foreground">Recent Jobs</h2>
        
        <div className="flex gap-2">
          <select
            aria-label="Filter by status"
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            className="px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
          >
            <option value="all">All Status</option>
            <option value="pending">Pending</option>
            <option value="running">Running</option>
            <option value="completed">Completed</option>
            <option value="failed">Failed</option>
          </select>
          
          <button
            onClick={fetchJobs}
            className="px-4 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md hover:bg-brand-gray-700 transition-colors"
          >
            Refresh
          </button>
        </div>
      </div>

      {loading ? (
        <div className="text-center py-8 text-brand-gray-400">Loading jobs...</div>
      ) : jobs.length === 0 ? (
        <div className="text-center py-8 text-brand-gray-400">No jobs found</div>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-brand-gray-800 border-b border-brand-gray-700">
              <tr>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">ID</th>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Council</th>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Period</th>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Status</th>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Duration</th>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Created</th>
                <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-brand-gray-800">
              {jobs.map((job) => (
                <tr 
                  key={job.id} 
                  className="hover:bg-brand-gray-900/50 cursor-pointer"
                  onClick={() => setSelectedJob(job)}
                >
                  <td className="px-4 py-3 text-sm text-foreground">{job.id}</td>
                  <td className="px-4 py-3 text-sm text-foreground">{job.councilName}</td>
                  <td className="px-4 py-3 text-sm text-foreground">
                    {job.month.charAt(0).toUpperCase() + job.month.slice(1)} {job.year}
                  </td>
                  <td className="px-4 py-3 text-sm">
                    <span className={`px-2 py-1 rounded text-xs font-medium ${getStatusColor(job.status)}`}>
                      {job.status}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-sm text-brand-gray-400">
                    {getDuration(job.startedAt, job.completedAt)}
                  </td>
                  <td className="px-4 py-3 text-sm text-brand-gray-400">
                    {formatDate(job.createdAt)}
                  </td>
                  <td className="px-4 py-3 text-sm" onClick={(e) => e.stopPropagation()}>
                    {job.status === "failed" && (
                      <button
                        onClick={() => retryJob(job)}
                        disabled={retrying === job.id}
                        className="px-3 py-1 bg-blue-600 hover:bg-blue-700 disabled:bg-brand-gray-700 text-white text-xs rounded transition-colors"
                      >
                        {retrying === job.id ? "Retrying..." : "Retry"}
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {selectedJob && (
        <JobDetailsModal 
          job={selectedJob} 
          onClose={() => setSelectedJob(null)} 
        />
      )}
    </div>
  );
}