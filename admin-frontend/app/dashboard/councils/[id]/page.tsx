"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect, use } from "react";
import Link from "next/link";
import { Edit, ArrowLeft } from "lucide-react";
import { API_BASE } from '@/app/lib/config';
import AdminNav from "@/components/AdminNav";

interface Council {
  id: number;
  slug: string;
  displayName: string;
  websiteUrl: string;
  temporalPattern: number;
  fileFormat: number;
  accessPattern: number;
  population: number | null;
  lastScraped: string | null;
  transactionCount: number;
  schemaCount: number;
  fileCount: number;
  schemas: Array<{
    id: number;
    columnName: string;
    displayName: string;
    isVendorField: boolean;
    isAmountField: boolean;
    isDateField: boolean;
  }>;
  createdAt: string;
  updatedAt: string | null;
}



export default function ViewCouncilPage({ params }: { params: Promise<{ id: string }> }) {
  const { getToken } = useAuth();
  const resolvedParams = use(params);
  const [council, setCouncil] = useState<Council | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetchCouncil();
  }, []);

    const fetchCouncil = async () => {
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/councils/${resolvedParams.id}`, {
        headers: { 'Authorization': `Bearer ${token}` }
      });
      
      if (!response.ok) {
        throw new Error('Failed to fetch council');
      }
      
      const data = await response.json();
      setCouncil(data);
    } catch (err) {
      console.error('Error fetching council:', err);
      setError('Failed to load council details');
    } finally {
      setLoading(false);
    }
  };

  const getTemporalPatternLabel = (pattern: number) => {
    const labels: Record<number, string> = { 1: 'Monthly', 2: 'Quarterly', 3: 'Rolling Cumulative' };
    return labels[pattern] || 'Unknown';
  };

  const getFileFormatLabel = (format: number) => {
    const labels: Record<number, string> = { 1: 'CSV', 2: 'Excel', 3: 'HTML' };
    return labels[format] || 'Unknown';
  };

  const getAccessPatternLabel = (pattern: number) => {
    const labels: Record<number, string> = { 1: 'Direct Download', 2: 'Two-Step Navigation', 3: 'External API' };
    return labels[pattern] || 'Unknown';
  };

  if (loading) {
    return (
      <div className="min-h-screen bg-brand-black">
        <AdminNav />
        <div className="p-8 flex items-center justify-center">
          <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-teal-500"></div>
        </div>
      </div>
    );
  }

  if (error || !council) {
    return (
      <div className="min-h-screen bg-brand-black">
        <AdminNav />
        <div className="p-8">
          <div className="bg-red-900 border border-red-700 text-red-200 px-4 py-3 rounded-lg">
            {error || 'Council not found'}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-brand-black">
      <AdminNav />
      
      <div className="p-8 bg-brand-gray-900 min-h-screen">
        <div className="max-w-5xl mx-auto">
          {/* Header */}
          <div className="flex items-center justify-between mb-8">
            <div className="flex items-center gap-4">
              <Link
                href="/dashboard/councils"
                className="p-2 text-brand-gray-400 hover:text-teal-400 transition-colors"
              >
                <ArrowLeft className="w-5 h-5" />
              </Link>
              <div>
                <h1 className="text-3xl font-bold text-gray-100">{council.displayName}</h1>
                <p className="text-brand-gray-400 text-sm font-mono mt-1">{council.slug}</p>
              </div>
            </div>
            <Link
              href={`/dashboard/councils/${council.id}/edit`}
              className="flex items-center gap-2 px-4 py-2 bg-teal-600 hover:bg-teal-500 text-white rounded-lg transition-colors"
            >
              <Edit className="w-4 h-4" />
              Edit Council
            </Link>
          </div>

          {/* Stats Cards */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-6">
            <div className="bg-brand-gray-800 rounded-lg p-4 border border-brand-gray-700">
              <div className="text-xs text-brand-gray-400 uppercase mb-1">Transactions</div>
              <div className="text-2xl font-bold text-teal-400">{council.transactionCount.toLocaleString()}</div>
            </div>
            <div className="bg-brand-gray-800 rounded-lg p-4 border border-brand-gray-700">
              <div className="text-xs text-brand-gray-400 uppercase mb-1">Schemas</div>
              <div className="text-2xl font-bold text-teal-400">{council.schemaCount}</div>
            </div>
            <div className="bg-brand-gray-800 rounded-lg p-4 border border-brand-gray-700">
              <div className="text-xs text-brand-gray-400 uppercase mb-1">Files</div>
              <div className="text-2xl font-bold text-teal-400">{council.fileCount}</div>
            </div>
          </div>

          {/* Basic Information */}
          <div className="bg-brand-gray-800 rounded-lg shadow-md p-6 border border-brand-gray-700 mb-6">
            <h2 className="text-xl font-bold text-gray-100 mb-4">Basic Information</h2>
            <div className="space-y-3">
              <div>
                <div className="text-xs text-brand-gray-400 uppercase mb-1">Website URL</div>
                <a 
                  href={council.websiteUrl} 
                  target="_blank" 
                  rel="noopener noreferrer"
                  className="text-teal-400 hover:text-teal-300 break-all"
                >
                  {council.websiteUrl}
                </a>
              </div>
              <div>
                <div className="text-xs text-brand-gray-400 uppercase mb-1">Population</div>
                <div className="text-gray-100">
                  {council.population ? council.population.toLocaleString() : 'Not specified'}
                </div>
              </div>
              <div>
                <div className="text-xs text-brand-gray-400 uppercase mb-1">Last Scraped</div>
                <div className="text-gray-100">
                  {council.lastScraped 
                    ? new Date(council.lastScraped).toLocaleString() 
                    : 'Never'}
                </div>
              </div>
            </div>
          </div>

          {/* Data Source Configuration */}
          <div className="bg-brand-gray-800 rounded-lg shadow-md p-6 border border-brand-gray-700 mb-6">
            <h2 className="text-xl font-bold text-gray-100 mb-4">Data Source Configuration</h2>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <div className="text-xs text-brand-gray-400 uppercase mb-1">Temporal Pattern</div>
                <div className="text-gray-100">{getTemporalPatternLabel(council.temporalPattern)}</div>
              </div>
              <div>
                <div className="text-xs text-brand-gray-400 uppercase mb-1">File Format</div>
                <div className="text-gray-100">{getFileFormatLabel(council.fileFormat)}</div>
              </div>
              <div>
                <div className="text-xs text-brand-gray-400 uppercase mb-1">Access Pattern</div>
                <div className="text-gray-100">{getAccessPatternLabel(council.accessPattern)}</div>
              </div>
            </div>
          </div>

          {/* Schema Mappings */}
          <div className="bg-brand-gray-800 rounded-lg shadow-md p-6 border border-brand-gray-700">
            <div className="flex items-center justify-between mb-4">
              <h2 className="text-xl font-bold text-gray-100">Schema Mappings</h2>
              <Link
                href="/dashboard/schemas"
                className="text-sm text-teal-400 hover:text-teal-300"
              >
                Edit Schemas →
              </Link>
            </div>
            {council.schemas.length === 0 ? (
              <p className="text-brand-gray-400 text-sm">No schema mappings configured yet.</p>
            ) : (
              <div className="overflow-x-auto">
                <table className="min-w-full divide-y divide-brand-gray-700">
                  <thead className="bg-brand-gray-900">
                    <tr>
                      <th className="px-4 py-2 text-left text-xs font-medium text-brand-gray-400 uppercase">Column</th>
                      <th className="px-4 py-2 text-left text-xs font-medium text-brand-gray-400 uppercase">Display Name</th>
                      <th className="px-4 py-2 text-left text-xs font-medium text-brand-gray-400 uppercase">Type</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-brand-gray-700">
                    {council.schemas.map((schema) => (
                      <tr key={schema.id} className="hover:bg-brand-gray-700">
                        <td className="px-4 py-3 text-sm text-gray-100 font-mono">{schema.columnName}</td>
                        <td className="px-4 py-3 text-sm text-brand-gray-300">{schema.displayName}</td>
                        <td className="px-4 py-3 text-sm">
                          <div className="flex gap-1">
                            {schema.isVendorField && (
                              <span className="px-2 py-1 bg-blue-900 text-blue-200 text-xs rounded">Vendor</span>
                            )}
                            {schema.isAmountField && (
                              <span className="px-2 py-1 bg-green-900 text-green-200 text-xs rounded">Amount</span>
                            )}
                            {schema.isDateField && (
                              <span className="px-2 py-1 bg-purple-900 text-purple-200 text-xs rounded">Date</span>
                            )}
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>

          {/* Timestamps */}
          <div className="mt-6 text-xs text-brand-gray-500">
            <p>Created: {new Date(council.createdAt).toLocaleString()}</p>
            {council.updatedAt && (
              <p>Last Updated: {new Date(council.updatedAt).toLocaleString()}</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}