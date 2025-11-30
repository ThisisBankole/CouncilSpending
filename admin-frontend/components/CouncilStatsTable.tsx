"use client";

interface CouncilStat {
  councilId: number;
  councilName: string;
  councilSlug: string;
  lastScraped: string | null;
  lastJobStatus: string | null;
  last30DaysSuccess: number;
  totalJobs: number;
}

interface CouncilStatsTableProps {
  stats: CouncilStat[];
}

export default function CouncilStatsTable({ stats }: CouncilStatsTableProps) {
  if (!stats || stats.length === 0) {
    return null;
  }

  return (
    <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800">
      <div className="p-6 border-b border-brand-gray-800">
        <h2 className="text-xl font-semibold text-foreground">Council Statistics</h2>
        <p className="text-brand-gray-400 text-sm mt-1">
          Performance metrics for each council over the last 30 days
        </p>
      </div>

      <div className="overflow-x-auto">
        <table className="w-full">
          <thead className="bg-brand-gray-800/50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                Council
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                Last Scraped
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                Last Status
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                30-Day Success
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                Total Jobs
              </th>
            </tr>
          </thead>
          <tbody className="divide-y divide-brand-gray-800">
            {stats.map((stat) => (
              <tr key={stat.councilId} className="hover:bg-brand-gray-800/30">
                <td className="px-6 py-4 whitespace-nowrap">
                  <div className="text-sm font-medium text-foreground">
                    {stat.councilName}
                  </div>
                  <div className="text-xs text-brand-gray-500">
                    {stat.councilSlug}
                  </div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                  {stat.lastScraped 
                    ? new Date(stat.lastScraped).toLocaleDateString()
                    : 'Never'}
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  {stat.lastJobStatus ? (
                    <span className={`px-2 py-1 rounded text-xs ${
                      stat.lastJobStatus === 'Completed'
                        ? 'bg-green-500/20 text-green-400'
                        : stat.lastJobStatus === 'Failed'
                        ? 'bg-red-500/20 text-red-400'
                        : stat.lastJobStatus === 'Processing'
                        ? 'bg-brand-blue-500/20 text-brand-blue-400'
                        : 'bg-brand-gray-700 text-brand-gray-400'
                    }`}>
                      {stat.lastJobStatus}
                    </span>
                  ) : (
                    <span className="text-brand-gray-500 text-xs">No jobs</span>
                  )}
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <div className="flex items-center">
                    <div className="text-sm font-medium text-foreground">
                      {stat.last30DaysSuccess}%
                    </div>
                    <div className="ml-2 w-16 bg-brand-gray-700 rounded-full h-2">
                      <div
                        className={`h-2 rounded-full ${
                          stat.last30DaysSuccess >= 80
                            ? 'bg-green-500'
                            : stat.last30DaysSuccess >= 50
                            ? 'bg-yellow-500'
                            : 'bg-red-500'
                        }`}
                        style={{ width: `${stat.last30DaysSuccess}%` }}
                      />
                    </div>
                  </div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                  {stat.totalJobs}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}