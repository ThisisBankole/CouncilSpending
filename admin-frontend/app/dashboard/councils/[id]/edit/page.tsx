"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect, use } from "react";
import { useRouter } from "next/navigation";
import { API_BASE } from '@/app/lib/config';
import AdminNav from "@/components/AdminNav";


export default function EditCouncilPage({ params }: { params: Promise<{ id: string }> }) {
  const { getToken } = useAuth();
  const router = useRouter();
  const resolvedParams = use(params);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [formData, setFormData] = useState({
    displayName: '',
    websiteUrl: '',
    temporalPattern: 1,
    fileFormat: 1,
    accessPattern: 1,
    population: null as number | null,
  });

   useEffect(() => {
    fetchCouncil();
  }, []);


  const fetchCouncil = async () => {
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/councils/${resolvedParams.id}`, {
        headers: { 'Authorization': `Bearer ${token}` }
      });
      const data = await response.json();
      
      setFormData({
        displayName: data.displayName,
        websiteUrl: data.websiteUrl,
        temporalPattern: data.temporalPattern,
        fileFormat: data.fileFormat,
        accessPattern: data.accessPattern,
        population: data.population,
      });
    } catch (err) {
      console.error('Error fetching council:', err);
      setError('Failed to load council details');
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);

    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/councils/${resolvedParams.id}`, {
        method: 'PUT',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(formData),
      });

      if (response.ok) {
        router.push('/dashboard/councils');
      } else {
        const errorData = await response.json();
        setError(errorData.message || 'Failed to update council');
      }
    } catch (err) {
      console.error('Error updating council:', err);
      setError('An error occurred while updating the council');
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="p-8 bg-brand-gray-900 min-h-screen flex items-center justify-center">
        <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-teal-500"></div>
      </div>
    );
  }

  return (
    <div className="p-8 bg-brand-gray-900 min-h-screen">
      <div className="max-w-2xl mx-auto">
        <h1 className="text-3xl font-bold text-gray-100 mb-8">Edit Council</h1>

        {error && (
          <div className="mb-6 bg-red-900 border border-red-700 text-red-200 px-4 py-3 rounded-lg">
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit} className="bg-brand-gray-800 rounded-lg p-6 border border-brand-gray-700 space-y-6">
          {/* Display Name */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Display Name <span className="text-red-400">*</span>
            </label>
            <input
              aria-label="display-name"
              type="text"
              value={formData.displayName}
              onChange={(e) => setFormData({ ...formData, displayName: e.target.value })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
              required
            />
          </div>

          {/* Website URL */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Website URL <span className="text-red-400">*</span>
            </label>
            <input
              aria-label="website-url"
              type="url"
              value={formData.websiteUrl}
              onChange={(e) => setFormData({ ...formData, websiteUrl: e.target.value })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
              required
            />
          </div>

          {/* Temporal Pattern */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Temporal Pattern <span className="text-red-400">*</span>
            </label>
            <select
              aria-label="temporal-pattern"
              value={formData.temporalPattern}
              onChange={(e) => setFormData({ ...formData, temporalPattern: parseInt(e.target.value) })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            >
              <option value={1}>Monthly</option>
              <option value={2}>Quarterly</option>
              <option value={3}>Rolling Cumulative</option>
            </select>
          </div>

          {/* File Format */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              File Format <span className="text-red-400">*</span>
            </label>
            <select
              aria-label="file-format"
              value={formData.fileFormat}
              onChange={(e) => setFormData({ ...formData, fileFormat: parseInt(e.target.value) })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            >
              <option value={1}>CSV</option>
              <option value={2}>Excel</option>
              <option value={3}>HTML</option>
            </select>
          </div>

          {/* Access Pattern */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Access Pattern <span className="text-red-400">*</span>
            </label>
            <select
              aria-label="access-pattern"
              value={formData.accessPattern}
              onChange={(e) => setFormData({ ...formData, accessPattern: parseInt(e.target.value) })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            >
              <option value={1}>Direct Download</option>
              <option value={2}>Two-Step Navigation</option>
              <option value={3}>External API</option>
            </select>
          </div>

          {/* Population */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Population
            </label>
            <input
              aria-label="population"
              type="number"
              value={formData.population || ''}
              onChange={(e) => setFormData({ ...formData, population: e.target.value ? parseInt(e.target.value) : null })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            />
          </div>

          {/* Buttons */}
          <div className="flex justify-end gap-3 pt-4 border-t border-brand-gray-700">
            <button
              type="button"
              onClick={() => router.push('/dashboard/councils')}
              className="px-6 py-2 bg-brand-gray-700 text-gray-100 rounded-lg hover:bg-brand-gray-600 transition-colors"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={submitting}
              className="px-6 py-2 bg-teal-600 hover:bg-teal-500 disabled:bg-brand-gray-700 disabled:cursor-not-allowed text-white rounded-lg transition-colors"
            >
              {submitting ? 'Updating...' : 'Update Council'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}