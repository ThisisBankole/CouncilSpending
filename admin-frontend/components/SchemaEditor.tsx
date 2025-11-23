"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import AddSchemaModal from "./AddSchemaModal";
import EditSchemaModal from "./EditSchemaModal";
import { API_BASE } from '@/app/lib/config'

interface Schema {
  id: number;
  columnName: string;
  displayName: string;
  columnType: string;
  isVendorField: boolean;
  isAmountField: boolean;
  isDateField: boolean;
  isCategoryField: boolean;
  isPurposeField: boolean;
}

interface Council {
  id: number;
  slug: string;
  displayName: string;
  temporalPattern: string;
  fileFormat: string;
  accessPattern: string;
  schemas: Schema[];
}

export default function SchemaEditor() {
  const { getToken } = useAuth();
  const [councils, setCouncils] = useState<Council[]>([]);
  const [selectedCouncil, setSelectedCouncil] = useState<Council | null>(null);
  const [loading, setLoading] = useState(true);
  const [showAddModal, setShowAddModal] = useState(false);
  const [editingSchema, setEditingSchema] = useState<Schema | null>(null);
  const [deleting, setDeleting] = useState<number | null>(null);

  const fetchCouncils = async () => {
    setLoading(true);
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/schema/councils`, {
        headers: {
          "Authorization": `Bearer ${token}`,
        },
      });

      const data = await response.json();
      setCouncils(data);
      
    
      if (!selectedCouncil && data.length > 0) {
        setSelectedCouncil(data[0]);
      }
    } catch (error) {
      console.error("Error fetching councils:", error);
    } finally {
      setLoading(false);
    }
  };

  const deleteSchema = async (schemaId: number) => {
    if (!confirm("Are you sure you want to delete this schema field?")) {
      return;
    }

    setDeleting(schemaId);
    try {
      const token = await getToken();
      const response = await fetch(`${API_BASE}/admin/schema/schemas/${schemaId}`, {
        method: "DELETE",
        headers: {
          "Authorization": `Bearer ${token}`,
        },
      });

      if (response.ok) {
        alert("Schema field deleted successfully");
        await fetchCouncils();
       
        if (selectedCouncil) {
          const updated = councils.find(c => c.id === selectedCouncil.id);
          if (updated) {
            setSelectedCouncil(updated);
          }
        }
      } else {
        alert("Failed to delete schema field");
      }
    } catch (error) {
      console.error("Error deleting schema:", error);
      alert("Error deleting schema field");
    } finally {
      setDeleting(null);
    }
  };

  useEffect(() => {
    fetchCouncils();
  }, []);

  const getFieldTypeLabel = (schema: Schema) => {
    const types = [];
    if (schema.isVendorField) types.push("Vendor");
    if (schema.isAmountField) types.push("Amount");
    if (schema.isDateField) types.push("Date");
    if (schema.isCategoryField) types.push("Category");
    if (schema.isPurposeField) types.push("Purpose");
    return types.join(", ") || "None";
  };

  const getFieldTypeBadges = (schema: Schema) => {
    const badges = [];
    if (schema.isVendorField) badges.push({ label: "Vendor", color: "bg-blue-900/20 text-blue-400" });
    if (schema.isAmountField) badges.push({ label: "Amount", color: "bg-green-900/20 text-green-400" });
    if (schema.isDateField) badges.push({ label: "Date", color: "bg-purple-900/20 text-purple-400" });
    if (schema.isCategoryField) badges.push({ label: "Category", color: "bg-yellow-900/20 text-yellow-400" });
    if (schema.isPurposeField) badges.push({ label: "Purpose", color: "bg-orange-900/20 text-orange-400" });
    return badges;
  };

  if (loading) {
    return <div className="text-center py-8 text-brand-gray-400">Loading councils...</div>;
  }

  return (
    <div className="grid grid-cols-12 gap-6">
      {/* Council List Sidebar */}
      <div className="col-span-3">
        <div className="bg-brand-gray-900 rounded-lg border border-brand-gray-800 p-4">
          <h2 className="text-lg font-semibold text-foreground mb-4">Councils</h2>
          <div className="space-y-2">
            {councils.map((council) => (
              <button
                key={council.id}
                onClick={() => setSelectedCouncil(council)}
                className={`w-full text-left px-3 py-2 rounded transition-colors ${
                  selectedCouncil?.id === council.id
                    ? "bg-brand-blue-600 text-white"
                    : "bg-brand-gray-800 text-brand-gray-300 hover:bg-brand-gray-700"
                }`}
              >
                <div className="font-medium">{council.displayName}</div>
                <div className="text-xs opacity-75">{council.schemas.length} fields</div>
              </button>
            ))}
          </div>
        </div>
      </div>

      {/* Schema Details */}
      <div className="col-span-9">
        {selectedCouncil ? (
          <div className="bg-brand-gray-900 rounded-lg border border-brand-gray-800">
            {/* Header */}
            <div className="p-6 border-b border-brand-gray-800">
              <div className="flex justify-between items-start">
                <div>
                  <h2 className="text-2xl font-bold text-foreground">{selectedCouncil.displayName}</h2>
                  <div className="mt-2 flex gap-4 text-sm text-brand-gray-400">
                    <span>Format: {selectedCouncil.fileFormat}</span>
                    <span>Pattern: {selectedCouncil.temporalPattern}</span>
                    <span>Access: {selectedCouncil.accessPattern}</span>
                  </div>
                </div>
                <button
                  onClick={() => setShowAddModal(true)}
                  className="px-4 py-2 bg-brand-blue-600 hover:bg-brand-blue-700 text-white rounded-md transition-colors"
                >
                  Add Field
                </button>
              </div>
            </div>

            {/* Schema Table */}
            <div className="p-6">
              {selectedCouncil.schemas.length === 0 ? (
                <div className="text-center py-8 text-brand-gray-400">
                  No schema fields defined. Click Add Field to create one.
                </div>
              ) : (
                <table className="w-full">
                  <thead className="bg-brand-gray-800 border-b border-brand-gray-700">
                    <tr>
                      <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Column Name</th>
                      <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Display Name</th>
                      <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Type</th>
                      <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Field Mappings</th>
                      <th className="px-4 py-3 text-left text-sm font-medium text-brand-gray-300">Actions</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-brand-gray-800">
                    {selectedCouncil.schemas.map((schema) => (
                      <tr key={schema.id} className="hover:bg-brand-gray-900/50">
                        <td className="px-4 py-3 text-sm text-foreground font-mono">{schema.columnName}</td>
                        <td className="px-4 py-3 text-sm text-foreground">{schema.displayName}</td>
                        <td className="px-4 py-3 text-sm text-brand-gray-400">{schema.columnType}</td>
                        <td className="px-4 py-3 text-sm">
                          <div className="flex flex-wrap gap-1">
                            {getFieldTypeBadges(schema).map((badge, idx) => (
                              <span
                                key={idx}
                                className={`px-2 py-1 rounded text-xs font-medium ${badge.color}`}
                              >
                                {badge.label}
                              </span>
                            ))}
                            {getFieldTypeBadges(schema).length === 0 && (
                              <span className="text-brand-gray-500 text-xs">No mappings</span>
                            )}
                          </div>
                        </td>
                        <td className="px-4 py-3 text-sm">
                          <div className="flex gap-2">
                            <button
                              onClick={() => setEditingSchema(schema)}
                              className="px-3 py-1 bg-brand-gray-700 hover:bg-brand-gray-600 text-white text-xs rounded transition-colors"
                            >
                              Edit
                            </button>
                            <button
                              onClick={() => deleteSchema(schema.id)}
                              disabled={deleting === schema.id}
                              className="px-3 py-1 bg-red-900/20 hover:bg-red-900/30 text-red-400 text-xs rounded transition-colors disabled:opacity-50"
                            >
                              {deleting === schema.id ? "Deleting..." : "Delete"}
                            </button>
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>
          </div>
        ) : (
          <div className="bg-brand-gray-900 rounded-lg border border-brand-gray-800 p-12 text-center">
            <p className="text-brand-gray-400">Select a council to view its schema</p>
          </div>
        )}
      </div>

      {/* Modals */}
      {showAddModal && selectedCouncil && (
        <AddSchemaModal
          councilId={selectedCouncil.id}
          councilName={selectedCouncil.displayName}
          onClose={() => setShowAddModal(false)}
          onSuccess={() => {
            setShowAddModal(false);
            fetchCouncils();
          }}
        />
      )}

      {editingSchema && selectedCouncil && (
        <EditSchemaModal
          schema={editingSchema}
          councilName={selectedCouncil.displayName}
          onClose={() => setEditingSchema(null)}
          onSuccess={() => {
            setEditingSchema(null);
            fetchCouncils();
          }}
        />
      )}
    </div>
  );
}