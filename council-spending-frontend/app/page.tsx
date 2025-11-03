import Link from 'next/link';
import { getCouncils } from '@/lib/api';

export default async function Home() {
  const councils = await getCouncils();

  return (
    <main className="min-h-screen bg-gray-50 py-12 px-4">
      <div className="max-w-7xl mx-auto">
        <div className="text-center mb-12">
          <h1 className="text-4xl font-bold text-gray-900 mb-2">
            Council Spending Tracker
          </h1>
          <p className="text-gray-600">
            Transparency in local government spending
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {councils.map((council) => (
            <Link
              key={council.id}
              href={`/councils/${council.slug}`}
              className="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow"
            >
              <h2 className="text-xl font-semibold text-gray-900 mb-4">
                {council.displayName}
              </h2>
              
              <div className="space-y-2">
                <p className="text-3xl font-bold text-blue-600">
                  £{(council.totalSpending / 1000000).toFixed(1)}M
                </p>
                
                <p className="text-gray-600">
                  {council.transactionCount.toLocaleString()} payments
                </p>
                
                <p className="text-sm text-gray-500">
                  {new Date(council.dateRange.start).toLocaleDateString('en-GB', { month: 'short' })} - {new Date(council.dateRange.end).toLocaleDateString('en-GB', { month: 'short', year: 'numeric' })}
                </p>
              </div>

              <div className="mt-4 text-blue-600 font-medium">
                View details →
              </div>
            </Link>
          ))}
        </div>
      </div>
    </main>
  );
}