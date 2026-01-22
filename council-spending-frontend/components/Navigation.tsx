'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useState } from 'react';
import { Menu, X } from 'lucide-react';

export default function Navigation() {
  const pathname = usePathname();
  const [isOpen, setIsOpen] = useState(false);

  return (
    <nav className="bg-brand-gray-800 border-b border-brand-gray-700">
      <div className="max-w-7xl mx-auto px-4">
        <div className="flex items-center justify-between h-16">
          {/* Logo */}
          <Link href="/" className="text-xl font-bold text-gray-100">
            Council Listener
          </Link>

          {/* Desktop Navigation */}
          <div className="hidden md:flex space-x-4">
            <Link
              href="/"
              className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                pathname === '/'
                  ? 'text-teal-400 font-semibold'
                  : 'text-brand-gray-300 hover:text-teal-300'
              }`}
            >
              Spending Database
            </Link>
            <Link
              href="/coverage"
              className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                pathname === '/coverage'
                  ? 'text-teal-400 font-semibold'
                  : 'text-brand-gray-300 hover:text-teal-300'
              }`}
            >
              Coverage
            </Link>
          </div>

          {/* Mobile Hamburger Button */}
          <button
            onClick={() => setIsOpen(!isOpen)}
            className="md:hidden p-2 rounded-md text-brand-gray-300 hover:text-teal-400 hover:bg-brand-gray-700 transition-colors"
            aria-label="Toggle menu"
          >
            {isOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
          </button>
        </div>

        {/* Mobile Menu */}
        {isOpen && (
          <div className="md:hidden pb-4">
            <div className="flex flex-col space-y-2">
              <Link
                href="/"
                onClick={() => setIsOpen(false)}
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                  pathname === '/'
                    ? 'text-teal-400 font-semibold bg-brand-gray-700'
                    : 'text-brand-gray-300 hover:text-teal-300 hover:bg-brand-gray-700'
                }`}
              >
                Transactions
              </Link>
              <Link
                href="/coverage"
                onClick={() => setIsOpen(false)}
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                  pathname === '/coverage'
                    ? 'text-teal-400 font-semibold bg-brand-gray-700'
                    : 'text-brand-gray-300 hover:text-teal-300 hover:bg-brand-gray-700'
                }`}
              >
                Coverage
              </Link>
            </div>
          </div>
        )}
      </div>
    </nav>
  );
}