"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import { API_BASE } from '@/app/lib/config'

interface Council {
  id: number;
  slug: string;
  displayName: string;
}


const months = [
  "january", "february", "march", "april", "may", "june",
  "july", "august", "september", "october", "november", "december"
];

const currentYear = new Date().getFullYear();
const years = [currentYear, currentYear - 1, currentYear - 2];

export default function TriggerScrapeButton() {
  const { getToken } = useAuth();
  const [councils, setCouncils] = useState<Council[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedCouncil, setSelectedCouncil] = useState<number | null>(null);
  const [selectedMonth, setSelectedMonth] = useState<string>("january");
  const [selectedYear, setSelectedYear] = useState<number>(new Date().getFullYear());
  const [scraping, setScraping] = useState(false);
  const [result, setResult] = useState<string>("");


  useEffect(() => {
    fetchCouncils();
  }, []);


  const fetchCouncils = async () => {
    try {
      const response = await fetch(`${API_BASE}/councils`);
      const data = await response.json();
      setCouncils(data);
      if (data.length > 0) {
        setSelectedCouncil(data[0].id);
      }
    } catch (error) {
      console.error("Error fetching councils:", error);
    } finally {
      setLoading(false);
    }
  };

  const triggerScrape = async () => {
    if (!selectedCouncil) return;
    
    setScraping(true);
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
          year: selectedYear,
        }),
      });

      const data = await response.json();
      setResult(data.message || "Scrape triggered successfully");
    } catch (error) {
      console.error("Error triggering scrape:", error);
      setResult("Error triggering scrape");
    } finally {
      setScraping(false);
    }
  };

  if (loading) {
    return <div className="text-brand-gray-400">Loading councils...</div>;
  }

  return (
    <div className="space-y-4">
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
            <label className="block text-sm text-brand-gray-400 mb-2">Council</label>
            <select
            aria-label="Select council"
            value={selectedCouncil || ""}
            onChange={(e) => setSelectedCouncil(Number(e.target.value))}
            className="w-full px-3 py-2 bg-brand-gray-800 border border-brand-gray-700 text-foreground rounded-md"
            >
            {councils.map((council) => (
                <option key={council.id} value={council.id}>
                {council.displayName}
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
        disabled={scraping || !selectedCouncil}
        className="w-full bg-brand-blue-600 text-white px-6 py-3 rounded-md hover:bg-brand-blue-500 disabled:bg-brand-gray-700 disabled:cursor-not-allowed font-medium transition-colors"
      >
        {scraping ? "Triggering Scrape..." : "Trigger Scrape"}
      </button>
      
      {result && (
        <div className="p-4 bg-brand-gray-800 rounded-md border border-brand-gray-700">
          <pre className="text-sm whitespace-pre-wrap text-foreground">{result}</pre>
        </div>
      )}
    </div>
  );
}