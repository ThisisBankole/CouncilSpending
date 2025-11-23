"use client";

import { useAuth } from "@clerk/nextjs";
import { useState } from "react";
import { API_BASE } from '@/app/lib/config'

interface Council {
  id: number;
  name: string;
}

const councils: Council[] = [
  { id: 12, name: "Salford" },
  { id: 1, name: "Manchester" },
  { id: 2, name: "Bolton" },
  { id: 3, name: "Bury" },
  { id: 15, name: "Oldham" },
  { id: 18, name: "Rochdale" },
  { id: 20, name: "Stockport" },
  { id: 16, name: "Tameside" },
  { id: 5, name: "Trafford" },
  { id: 4, name: "Wigan" },
];

const months = [
  "january", "february", "march", "april", "may", "june",
  "july", "august", "september", "october", "november", "december"
];

const currentYear = new Date().getFullYear();
const years = [currentYear, currentYear - 1, currentYear - 2];

export default function TriggerScrapeButton() {
  const { getToken } = useAuth();
  const [selectedCouncil, setSelectedCouncil] = useState<number>(1);
  const [selectedMonth, setSelectedMonth] = useState<string>("january");
  const [selectedYear, setSelectedYear] = useState<number>(currentYear);
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<string>("");




  const triggerScrape = async () => {
    setLoading(true);
    setResult("");
    
    try {
      const token = await getToken();
      
      const response = await fetch(`${API_BASE}/admin/scrape/trigger`, {
        method: "POST",
        headers: {
          "Authorization": `Bearer ${token}`,
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ 
          councilId: selectedCouncil,
          month: selectedMonth,
          year: selectedYear
        }),
      });

      const responseText = await response.text();
      const data = JSON.parse(responseText);
      
      if (data.success) {
        setResult(`✅ ${data.message}\nJob ID: ${data.jobId}`);
      } else {
        setResult(`❌ ${data.message}`);
      }
    } catch (error) {
      setResult(`❌ Error: ${error}`);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="space-y-4">
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
          <label className="block text-sm font-medium text-brand-gray-300 mb-2">
            Council
          </label>
          <select
            value={selectedCouncil}
            onChange={(e) => setSelectedCouncil(Number(e.target.value))}
            aria-label="Select council"
            className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
          >
            {councils.map((council) => (
              <option key={council.id} value={council.id}>
                {council.name}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label className="block text-sm font-medium text-brand-gray-300 mb-2">
            Month
          </label>
          <select
            value={selectedMonth}
            onChange={(e) => setSelectedMonth(e.target.value)}
            aria-label="Select month"
            className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
          >
            {months.map((month) => (
              <option key={month} value={month}>
                {month.charAt(0).toUpperCase() + month.slice(1)}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label className="block text-sm font-medium text-brand-gray-300 mb-2">
            Year
          </label>
          <select
            value={selectedYear}
            onChange={(e) => setSelectedYear(Number(e.target.value))}
            aria-label="Select year"
            className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md focus:outline-none focus:ring-2 focus:ring-brand-blue-500"
          >
            {years.map((year) => (
              <option key={year} value={year}>
                {year}
              </option>
            ))}
          </select>
        </div>
      </div>

      <button
        onClick={triggerScrape}
        disabled={loading}
        className="w-full bg-brand-blue-600 text-white px-6 py-3 rounded-md hover:bg-brand-blue-500 disabled:bg-brand-gray-700 disabled:cursor-not-allowed font-medium transition-colors"
      >
        {loading ? "Triggering Scrape..." : "Trigger Scrape"}
      </button>
      
      {result && (
        <div className="p-4 bg-brand-gray-800 rounded-md border border-brand-gray-700">
          <pre className="text-sm whitespace-pre-wrap text-foreground">{result}</pre>
        </div>
      )}
    </div>
  );
}