import Link from 'next/link';
import Navigation from '@/components/Navigation';

export default function CouncilNotFound() {
  return (
    <>
      <Navigation />
      <div className="min-h-screen bg-background flex items-center justify-center px-4">
        <div className="text-center">
          <h1 className="text-3xl font-bold text-brand-charcoal mb-3">Council not found</h1>
          <p className="text-brand-gray-600 mb-6">
            We couldn't find spending data for that council.
          </p>
          <Link
            href="/council-spending"
            className="px-6 py-3 bg-brand-charcoal text-white rounded-lg hover:opacity-90 transition"
          >
            Browse all councils
          </Link>
        </div>
      </div>
    </>
  );
}