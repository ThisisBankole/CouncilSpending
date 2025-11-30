"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import LogoutButton from "./LogoutButton";

export default function AdminNav() {
  const pathname = usePathname();

  return (
    <div className="bg-brand-gray-900 border-b border-brand-gray-800">
      <div className="max-w-7xl mx-auto px-8 py-4 flex justify-between items-center">
        <div className="flex items-center gap-6">
          <h1 className="text-2xl font-bold text-foreground">Westeros</h1>
          <nav className="flex gap-4">
            <Link 
              href="/dashboard" 
              className={pathname === '/dashboard' 
                ? "text-foreground hover:text-brand-blue-400 transition-colors" 
                : "text-brand-gray-400 hover:text-brand-blue-400 transition-colors"
              }
            >
              Dashboard
            </Link>
            <Link 
              href="/dashboard/schemas" 
              className={pathname === '/dashboard/schemas'
                ? "text-foreground hover:text-brand-blue-400 transition-colors" 
                : "text-brand-gray-400 hover:text-brand-blue-400 transition-colors"
              }
            >
              Schemas
            </Link>
            <Link href="/dashboard/background-scraping" className="text-brand-gray-400 hover:text-brand-blue-400 transition-colors">
                    Schedule
            </Link>
            <Link 
              href="/dashboard/councils" 
              className={pathname.startsWith('/dashboard/councils')
                ? "text-foreground hover:text-brand-blue-400 transition-colors" 
                : "text-brand-gray-400 hover:text-brand-blue-400 transition-colors"
              }
            >
              Councils
            </Link>
          </nav>
        </div>
        <LogoutButton />
      </div>
    </div>
  );
}