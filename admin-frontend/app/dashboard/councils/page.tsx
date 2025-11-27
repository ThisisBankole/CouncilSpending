"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import Link from "next/link";
import { Plus, Edit, Eye } from "lucide-react";
import { API_BASE } from '@/app/lib/config';
import AdminNav from "@/components/AdminNav";

interface Council {
  id: number;
  slug: string;
  displayName: string;
  temporalPattern: number;
  fileFormat: number;
  accessPattern: number;
  population: number | null;
  lastScraped: string | null;
  transactionCount: number;
  schemaCount: number;
  fileCount: number;
}

export default function CouncilsPage() {
  const { getToken } = useAuth();
  const [councils, setCouncils] = useState<Council[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchCouncils();
  }, []);

  const fetchCouncils = async () => {
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/councils`, {
        headers: { "Authorization": `Bearer ${token}` }
      });
      const data = await response.json();
      setCouncils(data);
    } catch (error) {
      console.error("Error fetching councils:", error);
    } finally {
      setLoading(false);
    }
  };

  const getTemporalPatternLabel = (pattern: number) => {
    const labels: Record<number, string> = { 1: 'Monthly', 2: 'Quarterly', 3: 'Rolling' };
    return labels[pattern] || 'Unknown';
  };

  const getFileFormatLabel = (format: number) => {
    const labels: Record<number, string> = { 1: 'CSV', 2: 'Excel', 3: 'HTML' };
    return labels[format] || 'Unknown';
  };

  if (loading) {
    return (
      <div className="p-8 bg-brand-gray-900 min-h-screen flex items-center justify-center">
        <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-teal-500"></div>
      </div>
    );
  }

  return (

    <div className="min-h-screen bg-brand-black">
        <AdminNav />
    <div className="p-8 bg-brand-gray-900 min-h-screen">

      <div className="max-w-7xl mx-auto">
        {/* Header */}
        <div className="flex justify-between items-center mb-8">
          <div>
            <h1 className="text-3xl font-bold text-gray-100 mb-2">Councils</h1>
            <p className="text-brand-gray-400 text-sm">
              Manage council records and data source configurations
            </p>
          </div>
          <Link
            href="/dashboard/councils/new"
            className="flex items-center gap-2 px-4 py-2 bg-teal-600 hover:bg-teal-500 text-white rounded-lg transition-colors"
          >
            <Plus className="w-5 h-5" />
            Add Council
          </Link>
        </div>

        {/* Stats Cards */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-6">
          <div className="bg-brand-gray-800 rounded-lg p-4 border border-brand-gray-700">
            <div className="text-xs text-brand-gray-400 uppercase mb-1">Total Councils</div>
            <div className="text-2xl font-bold text-teal-400">{councils.length}</div>
          </div>
          <div className="bg-brand-gray-800 rounded-lg p-4 border border-brand-gray-700">
            <div className="text-xs text-brand-gray-400 uppercase mb-1">Total Transactions</div>
            <div className="text-2xl font-bold text-teal-400">
              {councils.reduce((sum, c) => sum + c.transactionCount, 0).toLocaleString()}
            </div>
          </div>
          <div className="bg-brand-gray-800 rounded-lg p-4 border border-brand-gray-700">
            <div className="text-xs text-brand-gray-400 uppercase mb-1">Total Schemas</div>
            <div className="text-2xl font-bold text-teal-400">
              {councils.reduce((sum, c) => sum + c.schemaCount, 0)}
            </div>
          </div>
        </div>

        {/* Councils Table */}
        <div className="bg-brand-gray-800 rounded-lg shadow-md overflow-hidden border border-brand-gray-700">
          <table className="min-w-full divide-y divide-brand-gray-700">
            <thead className="bg-brand-gray-900">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                  Council
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                  Pattern
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                  Format
                </th>
                <th className="px-6 py-3 text-right text-xs font-medium text-brand-gray-400 uppercase">
                  Transactions
                </th>
                <th className="px-6 py-3 text-right text-xs font-medium text-brand-gray-400 uppercase">
                  Schemas
                </th>
                <th className="px-6 py-3 text-center text-xs font-medium text-brand-gray-400 uppercase">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody className="bg-brand-gray-800 divide-y divide-brand-gray-700">
              {councils.map((council) => (
                <tr key={council.id} className="hover:bg-brand-gray-700 transition-colors">
                  <td className="px-6 py-4">
                    <div className="text-sm font-medium text-gray-100">{council.displayName}</div>
                    <div className="text-xs text-brand-gray-400 font-mono">{council.slug}</div>
                  </td>
                  <td className="px-6 py-4 text-sm text-brand-gray-300">
                    {getTemporalPatternLabel(council.temporalPattern)}
                  </td>
                  <td className="px-6 py-4 text-sm text-brand-gray-300">
                    {getFileFormatLabel(council.fileFormat)}
                  </td>
                  <td className="px-6 py-4 text-sm text-teal-400 font-mono text-right font-semibold">
                    {council.transactionCount.toLocaleString()}
                  </td>
                  <td className="px-6 py-4 text-sm text-teal-400 font-mono text-right font-semibold">
                    {council.schemaCount}
                  </td>
                  <td className="px-6 py-4">
                    <div className="flex items-center justify-center gap-2">
                      <Link
                        href={`/dashboard/councils/${council.id}`}
                        className="p-2 text-brand-gray-400 hover:text-teal-400 transition-colors"
                        title="View details"
                      >
                        <Eye className="w-4 h-4" />
                      </Link>
                      <Link
                        href={`/dashboard/councils/${council.id}/edit`}
                        className="p-2 text-brand-gray-400 hover:text-teal-400 transition-colors"
                        title="Edit council"
                      >
                        <Edit className="w-4 h-4" />
                      </Link>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
    </div>
  );
}