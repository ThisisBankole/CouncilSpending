import { Metadata } from 'next';
import { notFound } from 'next/navigation';
import Link from 'next/link';
import Navigation from '@/components/Navigation';
import Footer from '@/components/Footer';
import {
  getCouncilBySlug,
  getCouncilTopVendors,
  getCouncilTransactions,
} from '@/lib/api';

type Props = {
  params: Promise<{ council: string }>;
};

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  const { council: councilSlug } = await params;
  try {
    const council = await getCouncilBySlug(councilSlug);
    return {
      title: `${council.displayName} Council Spending | Public Spending Database`,
      description: `Explore ${council.displayName} council spending data. Search ${council.transactionCount.toLocaleString()} transactions showing payments to suppliers and vendors.`,
    };
  } catch {
    return { title: 'Public Spending' };
  }
}

export default async function CouncilPage({ params }: Props) {
  const { council: councilSlug } = await params;
  let council, topVendors: Awaited<ReturnType<typeof getCouncilTopVendors>> = [], recentTransactions;


 try {
  [council, recentTransactions] = await Promise.all([
    getCouncilBySlug(councilSlug),
    getCouncilTransactions(councilSlug, { pageSize: 10, sortBy: 'date', sortOrder: 'desc' }),
  ]);

  try {
    topVendors = await getCouncilTopVendors(councilSlug);
  } catch {
    topVendors = [];
  }
} catch {
  notFound();
}

  const formatCurrency = (n: number) =>
    new Intl.NumberFormat('en-GB', { style: 'currency', currency: 'GBP', maximumFractionDigits: 0 }).format(n);

  const formatDate = (s: string) =>
    new Date(s).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });

  return (
    <>
      <Navigation />
      <div className="min-h-screen bg-background py-10 px-4">
        <div className="max-w-5xl mx-auto">

          {/* Breadcrumb */}
          <nav className="text-sm text-brand-gray-500 mb-6">
            <Link href="/council-spending" className="hover:underline">Council Spending</Link>
            <span className="mx-2">/</span>
            <span>{council.displayName}</span>
          </nav>

          {/* Header */}
          <h1 className="text-3xl font-bold text-brand-charcoal mb-2">
            {council.displayName} Council Spending
          </h1>
          <p className="text-brand-gray-600 mb-8 max-w-2xl">
            {council.displayName} has published {council.transactionCount.toLocaleString()} spending transactions
            {council.totalSpending
              ? `, totalling ${formatCurrency(council.totalSpending)} in payments to suppliers and service providers`
              : ''}.
            {council.dateRange?.start && council.dateRange?.end
              ? ` Data covers ${formatDate(council.dateRange.start)} to ${formatDate(council.dateRange.end)}.`
              : ''}
          </p>

          {/* Stats */}
          <div className="grid grid-cols-2 md:grid-cols-3 gap-4 mb-10">
            <div className="bg-[#F5F1ED] border border-brand-gray-300 rounded-lg p-4">
              <div className="text-2xl font-bold text-brand-charcoal">
                {council.transactionCount.toLocaleString()}
              </div>
              <div className="text-sm text-brand-gray-600">Total transactions</div>
            </div>
            {council.totalSpending && (
              <div className="bg-[#F5F1ED] border border-brand-gray-300 rounded-lg p-4">
                <div className="text-2xl font-bold text-brand-charcoal">
                  {formatCurrency(council.totalSpending)}
                </div>
                <div className="text-sm text-brand-gray-600">Total spending</div>
              </div>
            )}
          </div>

          {/* Top Suppliers */}
          {topVendors?.length > 0 && (
            <section className="mb-10">
              <h2 className="text-xl font-semibold text-brand-charcoal mb-4">
                Top Suppliers
              </h2>
              <div className="bg-[#F5F1ED] border border-brand-gray-300 rounded-lg overflow-hidden">
                <table className="min-w-full divide-y divide-brand-gray-300">
                  <thead className="bg-brand-gray-100">
                    <tr>
                      <th className="px-5 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Supplier</th>
                      <th className="px-5 py-3 text-right text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Total Paid</th>
                      <th className="px-5 py-3 text-right text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Payments</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-brand-gray-300">
                    {topVendors.map((v) => (
                      <tr key={v.name}>
                        <td className="px-5 py-3 text-sm text-brand-charcoal">{v.name}</td>
                        <td className="px-5 py-3 text-sm text-right text-brand-charcoal">{formatCurrency(v.totalAmount)}</td>
                        <td className="px-5 py-3 text-sm text-right text-brand-gray-600">{v.paymentCount}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </section>
          )}

          {/* Recent Transactions */}
          {recentTransactions?.transactions?.length > 0 && (
            <section className="mb-10">
              <h2 className="text-xl font-semibold text-brand-charcoal mb-4">
                Recent Transactions
              </h2>
              <div className="bg-[#F5F1ED] border border-brand-gray-300 rounded-lg overflow-hidden">
                <table className="min-w-full divide-y divide-brand-gray-300">
                  <thead className="bg-brand-gray-100">
                    <tr>
                      <th className="px-5 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Date</th>
                      <th className="px-5 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Supplier</th>
                      <th className="px-5 py-3 text-right text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Amount</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-brand-gray-300">
                    {recentTransactions.transactions.map((t) => (
                      <tr key={t.id}>
                        <td className="px-5 py-3 text-sm text-brand-gray-600 whitespace-nowrap">{formatDate(t.date)}</td>
                        <td className="px-5 py-3 text-sm text-brand-charcoal">{t.vendor}</td>
                        <td className="px-5 py-3 text-sm text-right text-brand-charcoal">{formatCurrency(t.amount)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </section>
          )}

          {/* CTA */}
          <div className="text-center py-6 border-t border-brand-gray-300">
            <p className="text-brand-gray-600 mb-4">
              Search all {council.transactionCount.toLocaleString()} transactions from {council.displayName}
            </p>
            <Link
              href={`/council-spending?council=${councilSlug}`}
              className="inline-block px-6 py-3 bg-brand-charcoal text-white rounded-lg font-medium hover:opacity-90 transition"
            >
              Search {council.displayName} Transactions
            </Link>
          </div>

        </div>
      </div>
      <Footer />
    </>
  );
}