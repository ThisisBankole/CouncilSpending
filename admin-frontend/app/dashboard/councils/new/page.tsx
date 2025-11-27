"use client";

import { useAuth } from "@clerk/nextjs";
import { useState } from "react";
import { useRouter } from "next/navigation";
import { API_BASE } from '@/app/lib/config';

export default function NewCouncilPage() {
  const { getToken } = useAuth();
  const router = useRouter();
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [formData, setFormData] = useState({
    slug: '',
    displayName: '',
    websiteUrl: '',
    temporalPattern: 1,
    fileFormat: 1,
    accessPattern: 1,
    population: null as number | null,
  });

  // Auto-generate slug from display name
  const handleDisplayNameChange = (displayName: string) => {
    setFormData(prev => ({
      ...prev,
      displayName,
      slug: displayName
        .toLowerCase()
        .replace(/[^a-z0-9\s-]/g, '')
        .replace(/\s+/g, '-')
        .replace(/-+/g, '-')
        .trim()
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!formData.slug || !formData.displayName || !formData.websiteUrl) {
      setError("Slug, display name, and website URL are required");
      return;
    }

    setSubmitting(true);

    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/councils`, {
        method: 'POST',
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
        setError(errorData.message || 'Failed to create council');
      }
    } catch (err) {
      console.error('Error creating council:', err);
      setError('An error occurred while creating the council');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="p-8 bg-brand-gray-900 min-h-screen">
      <div className="max-w-2xl mx-auto">
        <h1 className="text-3xl font-bold text-gray-100 mb-8">Add New Council</h1>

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
              type="text"
              value={formData.displayName}
              onChange={(e) => handleDisplayNameChange(e.target.value)}
              placeholder="Manchester City Council"
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
              required
            />
          </div>

          {/* Slug (Auto-generated but editable) */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Slug <span className="text-red-400">*</span>
            </label>
            <input
              type="text"
              value={formData.slug}
              onChange={(e) => setFormData({ ...formData, slug: e.target.value })}
              placeholder="manchester-city-council"
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500 font-mono"
              required
            />
            <p className="text-xs text-brand-gray-500 mt-1">
              URL-friendly identifier (auto-generated from display name)
            </p>
          </div>

          {/* Website URL */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Website URL <span className="text-red-400">*</span>
            </label>
            <input
              type="url"
              value={formData.websiteUrl}
              onChange={(e) => setFormData({ ...formData, websiteUrl: e.target.value })}
              placeholder="https://manchester.gov.uk/spending-data"
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
              required
            />
            <p className="text-xs text-brand-gray-500 mt-1">
              URL where spending data is published
            </p>
          </div>

          {/* Temporal Pattern */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Temporal Pattern <span className="text-red-400">*</span>
            </label>
            <select
              aria-label="temporal pattern"
              value={formData.temporalPattern}
              onChange={(e) => setFormData({ ...formData, temporalPattern: parseInt(e.target.value) })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            >
              <option value={1}>Monthly</option>
              <option value={2}>Quarterly</option>
              <option value={3}>Rolling Cumulative</option>
            </select>
            <p className="text-xs text-brand-gray-500 mt-1">
              How frequently the council publishes data
            </p>
          </div>

          {/* File Format */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              File Format <span className="text-red-400">*</span>
            </label>
            <select
              aria-label="file format"
              value={formData.fileFormat}
              onChange={(e) => setFormData({ ...formData, fileFormat: parseInt(e.target.value) })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            >
              <option value={1}>CSV</option>
              <option value={2}>Excel</option>
              <option value={3}>HTML</option>
            </select>
            <p className="text-xs text-brand-gray-500 mt-1">
              Format of published spending data
            </p>
          </div>

          {/* Access Pattern */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Access Pattern <span className="text-red-400">*</span>
            </label>
            <select
              aria-label="access pattern"
              value={formData.accessPattern}
              onChange={(e) => setFormData({ ...formData, accessPattern: parseInt(e.target.value) })}
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            >
              <option value={1}>Direct Download</option>
              <option value={2}>Two-Step Navigation</option>
              <option value={3}>External API</option>
            </select>
            <p className="text-xs text-brand-gray-500 mt-1">
              How to access the spending data files
            </p>
          </div>

          {/* Population */}
          <div>
            <label className="block text-sm font-medium text-brand-gray-300 mb-2">
              Population
            </label>
            <input
              type="number"
              value={formData.population || ''}
              onChange={(e) => setFormData({ ...formData, population: e.target.value ? parseInt(e.target.value) : null })}
              placeholder="295000"
              className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-teal-500"
            />
            <p className="text-xs text-brand-gray-500 mt-1">
              Council area population (optional)
            </p>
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
              {submitting ? 'Creating...' : 'Create Council'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}