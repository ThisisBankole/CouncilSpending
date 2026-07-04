import Link from 'next/link';
import Navigation from '@/components/Navigation';

export const metadata = {
  title: 'Coverage — Public Listener API',
  description: 'Which councils are connected and how much spending data each one has.',
};

export const revalidate = 3600;

interface CouncilCoverage {
  council: string;
  from: string;
  to: string;
  transactionCount: number;
}

interface CoverageData {
  councils: CouncilCoverage[];
  totalCouncils: number;
}

const API_BASE =
  process.env.NEXT_PUBLIC_API_BASE ??
  (process.env.NODE_ENV === 'development'
    ? process.env.NEXT_PUBLIC_API_BASE_LOCAL
    : process.env.NEXT_PUBLIC_API_BASE_PROD) ??
  'https://council-api.arrakis.house/api';

const formatMonth = (iso: string) =>
  new Date(iso).toLocaleDateString('en-GB', { month: 'short', year: 'numeric' });

export default async function CoveragePage() {
  let data: CoverageData | null = null;
  try {
    const res = await fetch(`${API_BASE}/councils/coverage`, { next: { revalidate: 3600 } });
    if (res.ok) data = await res.json();
  } catch {
    data = null;
  }

  return (
    <div className="min-h-screen bg-[#F5F1ED]">
      <Navigation />
      <div className="mx-auto max-w-4xl px-4 py-8">
        <p className="text-sm">
          <Link href="/docs" className="text-stone-500 hover:text-stone-900">
            ← API Docs
          </Link>
        </p>
        <h1 className="mb-2 mt-4 text-3xl font-bold text-stone-900">Coverage</h1>
        <p className="mb-8 leading-7 text-stone-600">
          The councils connected to Public Listener and the spending data available for
          each, straight from the live database. Gaps generally reflect what a council
          has published rather than missing collection.
        </p>

        {!data ? (
          <p className="rounded-lg border border-stone-300 bg-white p-6 text-stone-600">
            Coverage data is temporarily unavailable — try again shortly.
          </p>
        ) : (
          <>
            <p className="mb-4 text-sm text-stone-500">
              {data.totalCouncils} councils connected
            </p>
            <div className="overflow-x-auto">
              <table className="w-full border-collapse text-sm">
                <thead>
                  <tr>
                    <th className="border border-stone-300 bg-stone-100 p-2 text-left font-semibold text-stone-700">Council</th>
                    <th className="border border-stone-300 bg-stone-100 p-2 text-left font-semibold text-stone-700">Data from</th>
                    <th className="border border-stone-300 bg-stone-100 p-2 text-left font-semibold text-stone-700">Data to</th>
                    <th className="border border-stone-300 bg-stone-100 p-2 text-right font-semibold text-stone-700">Transactions</th>
                  </tr>
                </thead>
                <tbody>
                  {data.councils.map((c) => (
                    <tr key={c.council}>
                      <td className="border border-stone-300 p-2 font-medium text-stone-800">{c.council}</td>
                      <td className="border border-stone-300 p-2 text-stone-600">{formatMonth(c.from)}</td>
                      <td className="border border-stone-300 p-2 text-stone-600">{formatMonth(c.to)}</td>
                      <td className="border border-stone-300 p-2 text-right text-stone-600">
                        {c.transactionCount.toLocaleString('en-GB')}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        )}
      </div>
    </div>
  );
}
