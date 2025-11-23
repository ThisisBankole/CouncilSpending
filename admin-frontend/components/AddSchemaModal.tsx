"use client";

import { useAuth } from "@clerk/nextjs";
import { useState } from "react";
import { API_BASE } from '@/app/lib/config'

interface AddSchemaModalProps {
  councilId: number;
  councilName: string;
  onClose: () => void;
  onSuccess: () => void;
}

export default function AddSchemaModal({ councilId, councilName, onClose, onSuccess }: AddSchemaModalProps) {
  const { getToken } = useAuth();
  const [submitting, setSubmitting] = useState(false);
  const [formData, setFormData] = useState({
    columnName: "",
    displayName: "",
    columnType: "text",
    isVendorField: false,
    isAmountField: false,
    isDateField: false,
    isCategoryField: false,
    isPurposeField: false,
  });

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!formData.columnName || !formData.displayName) {
      alert("Column name and display name are required");
      return;
    }

    setSubmitting(true);
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/schema/councils/${councilId}/schemas`, {
        method: "POST",
        headers: {
          "Authorization": `Bearer ${token}`,
          "Content-Type": "application/json",
        },
        body: JSON.stringify(formData),
      });

      if (response.ok) {
        alert("Schema field added successfully");
        onSuccess();
      } else {
        const error = await response.text();
        alert(`Failed to add schema field: ${error}`);
      }
    } catch (error) {
      console.error("Error adding schema:", error);
      alert("Error adding schema field");
    } finally {
      setSubmitting(false);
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
          <h2 className="text-2xl font-bold text-foreground">Add Schema Field</h2>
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

        {/* Form */}
        <form onSubmit={handleSubmit} className="p-6 space-y-4">
          <div>
            <label className="text-sm text-brand-gray-400 mb-1 block">Council</label>
            <p className="text-foreground font-medium">{councilName}</p>
          </div>

          <div>
            <label className="text-sm text-brand-gray-400 mb-1 block">Column Name *</label>
            <input
              type="text"
              value={formData.columnName}
              onChange={(e) => setFormData({ ...formData, columnName: e.target.value })}
              placeholder="e.g., Supplier Name"
              className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
              required
            />
            <p className="text-xs text-brand-gray-500 mt-1">Exact column name as it appears in the CSV file</p>
          </div>

          <div>
            <label className="text-sm text-brand-gray-400 mb-1 block">Display Name *</label>
            <input
              type="text"
              value={formData.displayName}
              onChange={(e) => setFormData({ ...formData, displayName: e.target.value })}
              placeholder="e.g., Supplier Name"
              className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
              required
            />
            <p className="text-xs text-brand-gray-500 mt-1">Human-readable name for display</p>
          </div>

          <div>
            <label className="text-sm text-brand-gray-400 mb-1 block">Column Type</label>
            <select
              aria-label="Column Type"
              value={formData.columnType}
              onChange={(e) => setFormData({ ...formData, columnType: e.target.value })}
              className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
            >
              <option value="text">Text</option>
              <option value="number">Number</option>
              <option value="date">Date</option>
              <option value="currency">Currency</option>
            </select>
          </div>

          <div>
            <label className="text-sm text-brand-gray-400 mb-2 block">Field Mappings</label>
            <div className="space-y-2 bg-brand-gray-800 p-4 rounded-md">
              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={formData.isVendorField}
                  onChange={(e) => setFormData({ ...formData, isVendorField: e.target.checked })}
                  className="w-4 h-4 rounded border-brand-gray-600 text-brand-blue-600 focus:ring-brand-blue-500"
                />
                <span className="text-foreground">Vendor Field</span>
                <span className="text-xs text-brand-gray-500">(Supplier/Beneficiary name)</span>
              </label>

              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={formData.isAmountField}
                  onChange={(e) => setFormData({ ...formData, isAmountField: e.target.checked })}
                  className="w-4 h-4 rounded border-brand-gray-600 text-brand-blue-600 focus:ring-brand-blue-500"
                />
                <span className="text-foreground">Amount Field</span>
                <span className="text-xs text-brand-gray-500">(Transaction amount)</span>
              </label>

              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={formData.isDateField}
                  onChange={(e) => setFormData({ ...formData, isDateField: e.target.checked })}
                  className="w-4 h-4 rounded border-brand-gray-600 text-brand-blue-600 focus:ring-brand-blue-500"
                />
                <span className="text-foreground">Date Field</span>
                <span className="text-xs text-brand-gray-500">(Transaction date)</span>
              </label>

              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={formData.isCategoryField}
                  onChange={(e) => setFormData({ ...formData, isCategoryField: e.target.checked })}
                  className="w-4 h-4 rounded border-brand-gray-600 text-brand-blue-600 focus:ring-brand-blue-500"
                />
                <span className="text-foreground">Category Field</span>
                <span className="text-xs text-brand-gray-500">(Expense category)</span>
              </label>

              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={formData.isPurposeField}
                  onChange={(e) => setFormData({ ...formData, isPurposeField: e.target.checked })}
                  className="w-4 h-4 rounded border-brand-gray-600 text-brand-blue-600 focus:ring-brand-blue-500"
                />
                <span className="text-foreground">Purpose Field</span>
                <span className="text-xs text-brand-gray-500">(Transaction description/purpose)</span>
              </label>
            </div>
          </div>

          {/* Footer */}
          <div className="flex justify-end gap-3 pt-4">
            <button
              type="button"
              onClick={onClose}
              className="px-4 py-2 bg-brand-gray-800 hover:bg-brand-gray-700 text-foreground rounded-md transition-colors"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={submitting}
              className="px-4 py-2 bg-brand-blue-600 hover:bg-brand-blue-700 disabled:bg-brand-gray-700 text-white rounded-md transition-colors"
            >
              {submitting ? "Adding..." : "Add Field"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}