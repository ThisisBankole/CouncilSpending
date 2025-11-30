"use client";

import { useAuth } from "@clerk/nextjs";
import { useState, useEffect } from "react";
import { API_BASE } from '@/app/lib/config';
import ScheduleCard from "./ScheduleCard";
import StatsCards from "./StatsCards";
import JobHistory from "./JobHistory";
import CouncilStatsTable from "./CouncilStatsTable";
import ManualTrigger from "./ManualTrigger";


interface Schedule {
  enabled: boolean;
  time: string;
  frequency: string;
  timezone: string;
  nextRun: string;
}



export default function BackgroundScrapingDashboard() {
  const { getToken } = useAuth();
  const [schedule, setSchedule] = useState<Schedule | null>(null);
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  const [stats, setStats] = useState<any>(null);
  const [loading, setLoading] = useState(true);
  const [refreshKey, setRefreshKey] = useState(0);


  const fetchData = async () => {
    setLoading(true);
    try {
      const token = await getToken();
      
      const [scheduleRes, statsRes] = await Promise.all([
        fetch(`${API_BASE}/admin/background-scraping/schedule`, {
          headers: { "Authorization": `Bearer ${token}` },
        }),
        fetch(`${API_BASE}/admin/background-scraping/stats`, {
          headers: { "Authorization": `Bearer ${token}` },
        })
      ]);

      const scheduleData = await scheduleRes.json();
      const statsData = await statsRes.json();

      setSchedule(scheduleData);
      setStats(statsData);
    } catch (error) {
      console.error("Error fetching background scraping data:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, [refreshKey]);

  const handleRefresh = () => {
    setRefreshKey(prev => prev + 1);
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <div className="text-brand-gray-400">Loading...</div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Schedule and Manual Trigger */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <ScheduleCard schedule={schedule} />
        <ManualTrigger onComplete={handleRefresh} />
      </div>

      {/* Stats Cards */}
      <StatsCards stats={stats} />

      {/* Council Stats Table */}
      <CouncilStatsTable stats={stats?.councilStats || []} />

      {/* Job History */}
      <JobHistory refreshTrigger={refreshKey} />
    </div>
  );
}