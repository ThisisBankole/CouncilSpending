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
          
          <div className="flex gap-6">
            <Link 
              href="/" 
              className={`text-sm transition-colors ${
                pathname === '/' 
                  ? 'text-brand-blue-500 font-semibold' 
                  : 'text-brand-gray-400 hover:text-brand-blue-400'
              }`}
            >
              Home
            </Link>
            <Link 
              href="/coverage" 
              className={`text-sm transition-colors ${
                pathname === '/coverage' 
                  ? 'text-brand-blue-500 font-semibold' 
                  : 'text-brand-gray-400 hover:text-brand-blue-400'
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