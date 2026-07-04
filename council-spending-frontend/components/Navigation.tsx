'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useState } from 'react';
import { Menu, X } from 'lucide-react';
import Logo from './logo';
import InfoBanner from './InfoBanner';

export default function Navigation() {
  const pathname = usePathname();
  const [isOpen, setIsOpen] = useState(false);

  return (
    <>
      <nav className="bg-[#C9BEB2] border-b border-stone-300 shadow-sm">
        <div className="max-w-7xl mx-auto px-4">
          <div className="flex items-center justify-between h-16">
            {/* Logo */}
            <Link href="/" className="text-stone-900">
              <Logo className="h-18" />
            </Link>

            {/* Desktop Navigation */}
            <div className="hidden md:flex space-x-4">
              <Link
                href="/council-spending"
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${pathname === '/council-spending'
                  ? 'text-stone-950 font-semibold bg-stone-200'
                  : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                  }`}
              >
                Council Spending Database
              </Link>

              <Link
                href="/public-spending"
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${pathname === '/public-spending'
                  ? 'text-stone-950 font-semibold bg-stone-200'
                  : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                  }`}
              >
                Public Spending Database
              </Link>

              {/* <Link
              href="/coverage"
              className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                pathname === '/coverage'
                  ? 'text-stone-950 font-semibold bg-stone-200'
                  : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
              }`}
            >
              Coverage
            </Link> */}

              <Link
                href="/docs"
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${pathname.startsWith('/docs')
                  ? 'text-stone-950 font-semibold bg-stone-200'
                  : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                  }`}
              >
                API Docs
              </Link>
            </div>

            {/* Mobile Hamburger Button */}
            <button
              onClick={() => setIsOpen(!isOpen)}
              className="md:hidden p-2 rounded-md text-stone-600 hover:text-stone-950 hover:bg-stone-200 transition-colors"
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
                  href="/council-spending"
                  onClick={() => setIsOpen(false)}
                  className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${pathname === '/council-spending'
                    ? 'text-stone-950 font-semibold bg-stone-200'
                    : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                    }`}
                >
                  Council Spending Database
                </Link>

                <Link
                  href="/public-spending"
                  onClick={() => setIsOpen(false)}
                  className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${pathname === '/public-spending'
                    ? 'text-stone-950 font-semibold bg-stone-200'
                    : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                    }`}
                >
                  Public Spending Database
                </Link>

                {/* <Link
                href="/coverage"
                onClick={() => setIsOpen(false)}
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                  pathname === '/coverage'
                    ? 'text-stone-950 font-semibold bg-stone-200'
                    : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                }`}
              >
                Coverage
              </Link> */}

                <Link
                  href="/docs"
                  onClick={() => setIsOpen(false)}
                  className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${pathname.startsWith('/docs')
                    ? 'text-stone-950 font-semibold bg-stone-200'
                    : 'text-stone-600 hover:text-stone-950 hover:bg-stone-200'
                    }`}
                >
                  API Docs
                </Link>
              </div>
            </div>
          )}
        </div>
      </nav>
      <InfoBanner />
    </>

  );
}