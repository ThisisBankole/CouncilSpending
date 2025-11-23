'use client';

import { useEffect, useState } from 'react';
import Navigation from '@/components/Navigation';

interface CouncilCoverage {
  council: string;
  from: string;
  to: string;
  transactionCount: number;
}

interface CoverageData {
  councils: CouncilCoverage[];
  totalCouncils: number;
  overallFrom: string;
  overallTo: string;
}

export default function CoveragePage() {
  const [data, setData] = useState<CoverageData | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const API_BASE = process.env.NEXT_PUBLIC_API_BASE ??
    (process.env.NODE_ENV === 'development'
      ? process.env.NEXT_PUBLIC_API_BASE_LOCAL
      : process.env.NEXT_PUBLIC_API_BASE_PROD
    ) ?? 'https://api.councillistener.uk/api';
    fetch(`${API_BASE}/councils/coverage`)
      .then(res => res.json())
      .then(setData)
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="p-8 bg-brand-black text-white">Loading...</div>;
  if (!data) return <div className="p-8 bg-brand-black text-white">Failed to load coverage data</div>;

  const formatDate = (dateStr: string) => {
    const date = new Date(dateStr);
    return date.toLocaleDateString('en-GB', { month: 'short', year: 'numeric' });
  };

  const formatCouncilName = (name: string) => {
    return name
      .replace(' Metropolitan Borough Council', '')
      .replace(' City Council', '')
      .replace(' Borough Council', '');
  };

  return (
    <>
      <Navigation />
      <div className="min-h-screen bg-brand-gray-900 py-12 px-4">
        <div className="max-w-4xl mx-auto">
          
          <div className="mb-8">
            <h1 className="text-2xl font-bold text-white mb-3">Data Coverage</h1>
          </div>

          {/* Desktop Table */}
          <div className="hidden md:block bg-brand-gray-900 rounded-lg shadow overflow-hidden border border-brand-gray-800">
            <table className="min-w-full divide-y divide-brand-gray-800">
              <thead className="bg-brand-gray-800">
                <tr className='font-slab'>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    Council
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    From
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase tracking-wider">
                    To
                  </th>
                </tr>
              </thead>
              <tbody className="bg-brand-gray-900 divide-y divide-brand-gray-800">
                {data.councils.map((council, idx) => (
                  <tr key={idx} className="hover:bg-brand-gray-800 transition-colors">
                    <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-white">
                      {formatCouncilName(council.council)}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                      {formatDate(council.from)}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-gray-400">
                      {formatDate(council.to)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {/* Mobile Cards */}
          <div className="md:hidden space-y-3">
            {data.councils.map((council, idx) => (
              <div key={idx} className="bg-brand-gray-900 rounded-lg p-4 border border-brand-gray-800">
                <div className="text-sm font-medium text-white mb-2">
                  {formatCouncilName(council.council)}
                </div>
                <div className="flex justify-between text-xs text-brand-gray-400">
                  <span>{formatDate(council.from)}</span>
                  <span>→</span>
                  <span>{formatDate(council.to)}</span>
                </div>
              </div>
            ))}
          </div>

          <div className="mt-8 bg-brand-gray-900 rounded-lg shadow p-6 border border-brand-gray-800">
            <h2 className="text-xl font-bold text-white mb-4">About</h2>
            <p className="text-brand-gray-400 mb-2 text-sm font-mono">
              Council Listener tracks public spending across UK local councils.
            </p>
            <p className="text-brand-gray-400 mb-3 text-sm">
              New councils are being added regularly. Check back soon for expanded coverage.
            </p>
            <p className="text-brand-gray-400 mb-3 text-sm">
              Contact: banks@zendoworks.com
            </p>
          </div>

        </div>
      </div>
    </>
  );
}