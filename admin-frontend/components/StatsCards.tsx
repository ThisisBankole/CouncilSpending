"use client";

interface Stats {
  last24Hours: PeriodStats;
  last7Days: PeriodStats;
  last30Days: PeriodStats;
  lastRun: LastRunStats | null;
}

interface PeriodStats {
  total: number;
  completed: number;
  failed: number;
  pending: number;
  processing: number;
  successRate: number;
}

interface LastRunStats {
  timestamp: string;
  status: string;
  duration: number | null;
}

interface StatsCardsProps {
  stats: Stats | null;
}

export default function StatsCards({ stats }: StatsCardsProps) {
  if (!stats) return null;

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      {/* Last 24 Hours */}
      <StatCard
        title="Last 24 Hours"
        total={stats.last24Hours.total}
        completed={stats.last24Hours.completed}
        failed={stats.last24Hours.failed}
        successRate={stats.last24Hours.successRate}
      />

      {/* Last 7 Days */}
      <StatCard
        title="Last 7 Days"
        total={stats.last7Days.total}
        completed={stats.last7Days.completed}
        failed={stats.last7Days.failed}
        successRate={stats.last7Days.successRate}
      />

      {/* Last 30 Days */}
      <StatCard
        title="Last 30 Days"
        total={stats.last30Days.total}
        completed={stats.last30Days.completed}
        failed={stats.last30Days.failed}
        successRate={stats.last30Days.successRate}
      />

      {/* Last Run */}
      <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800 p-6">
        <h3 className="text-sm font-medium text-brand-gray-400 mb-3">Last Run</h3>
        {stats.lastRun ? (
          <div className="space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-2xl font-bold text-foreground">
                {new Date(stats.lastRun.timestamp).toLocaleTimeString()}
              </span>
              <span className={`px-2 py-1 rounded text-xs ${
                stats.lastRun.status === 'Completed' 
                  ? 'bg-green-500/20 text-green-400'
                  : stats.lastRun.status === 'Failed'
                  ? 'bg-red-500/20 text-red-400'
                  : 'bg-brand-gray-700 text-brand-gray-400'
              }`}>
                {stats.lastRun.status}
              </span>
            </div>
            <div className="text-sm text-brand-gray-500">
              {stats.lastRun.duration ? `${stats.lastRun.duration.toFixed(1)}s` : 'N/A'}
            </div>
          </div>
        ) : (
          <div className="text-brand-gray-500">No runs yet</div>
        )}
      </div>
    </div>
  );
}

function StatCard({ 
  title, 
  total, 
  completed, 
  failed, 
  successRate 
}: { 
  title: string; 
  total: number; 
  completed: number; 
  failed: number; 
  successRate: number;
}) {
  return (
    <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800 p-6">
      <h3 className="text-sm font-medium text-brand-gray-400 mb-3">{title}</h3>
      <div className="flex items-baseline gap-2 mb-3">
        <span className="text-3xl font-bold text-foreground">{total}</span>
        <span className="text-brand-gray-500">jobs</span>
      </div>
      <div className="space-y-1">
        <div className="flex justify-between text-sm">
          <span className="text-brand-gray-400">Completed</span>
          <span className="text-green-400">{completed}</span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-brand-gray-400">Failed</span>
          <span className="text-red-400">{failed}</span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-brand-gray-400">Success Rate</span>
          <span className="text-brand-blue-400">{successRate}%</span>
        </div>
      </div>
    </div>
  );
}