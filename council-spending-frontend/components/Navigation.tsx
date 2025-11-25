'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';

export default function Navigation() {
  const pathname = usePathname();

  return (
    <nav className="bg-brand-gray-900 border-b border-brand-gray-800">
      <div className="max-w-7xl mx-auto px-4 py-4">
        <div className="flex items-center justify-between">
          <Link href="/" className="text-2xl font-black text-white hover:text-brand-blue-400 transition-colors">
            Council Listener
          </Link>
          
          <div className="flex space-x-4">
            <Link 
              href="/" 
              className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                pathname === '/' 
                  ? 'text-teal-400 font-semibold'
                  : 'text-brand-gray-300 hover:text-teal-300'
              }`}
            >
              Transactions
            </Link>
            <Link 
              href="/coverage" 
              className={`px-3 py-2 rounded-md font-medium text-sm transition-colors ${
                pathname === '/coverage' 
                  ? 'text-teal-400 font-semibold' 
                  : 'text-brand-gray-400 hover:text-teal-300'
              }`}
            >
              Coverage
            </Link>
          </div>
        </div>
      </div>
    </nav>
  );
}