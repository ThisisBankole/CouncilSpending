"use client";

import { useAuth } from "@clerk/nextjs";
import { useState } from "react";
import { API_BASE } from '@/app/lib/config';

interface ManualTriggerProps {
  onComplete: () => void;
}

export default function ManualTrigger({ onComplete }: ManualTriggerProps) {
  const { getToken } = useAuth();
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<string>("");

  const runNow = async (councilSlug?: string) => {
    setLoading(true);
    setResult("");

    try {
      const token = await getToken();
      
      const body = councilSlug ? JSON.stringify({ councilSlug }) : null;
      
      const response = await fetch(`${API_BASE}/admin/background-scraping/run-now`, {
        method: "POST",
        headers: {
          "Authorization": `Bearer ${token}`,
          "Content-Type": "application/json",
        },
        body,
      });

      const data = await response.json();
      
      if (response.ok) {
        const completed = data.results.filter((r: { scrapeSuccess: boolean }) => r.scrapeSuccess).length;
        const total = data.results.length;
        setResult(`✓ Completed ${completed}/${total} councils successfully`);
        onComplete();
      } else {
        setResult(`✗ Error: ${data.message || 'Unknown error'}`);
      }
    } catch (error) {
      console.error("Error triggering scrape:", error);
      setResult(`✗ Error: ${error instanceof Error ? error.message : 'Unknown error'}`);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800 p-6">
      <h2 className="text-xl font-semibold text-foreground mb-4">Manual Trigger</h2>
      <p className="text-brand-gray-400 mb-6 text-sm">
        Run the background scraping process immediately instead of waiting for the scheduled time.
      </p>

      <div className="space-y-4">
        <button
          onClick={() => runNow()}
          disabled={loading}
          className="w-full bg-brand-blue-600 hover:bg-brand-blue-500 disabled:bg-brand-gray-700 disabled:text-brand-gray-500 text-white font-medium py-3 px-4 rounded-lg transition-colors"
        >
          {loading ? "Running..." : "Run All Councils Now"}
        </button>

        {result && (
          <div className={`p-3 rounded-lg text-sm ${
            result.startsWith('✓') 
              ? 'bg-green-500/10 text-green-400 border border-green-500/20' 
              : 'bg-red-500/10 text-red-400 border border-red-500/20'
          }`}>
            {result}
          </div>
        )}
      </div>
    </div>
  );
}