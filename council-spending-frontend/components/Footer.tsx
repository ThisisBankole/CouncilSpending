
import Link from 'next/link';
import Logo from './logo';

export default function Footer() {
    return (
        <footer className="border-t border-brand-gray-300 bg-[#C9BEB2]">
            <div className="max-w-5xl mx-auto px-6 py-8">
                <div className="flex flex-col md:flex-row md:justify-between gap-6">
                    <div>
                        {/* Logo */}
                        <Link href="/" className="text-stone-900">
                            <Logo className="h-18" />
                        </Link>
                    </div>
                    {/* Uncomment when needed
          <div className="flex flex-wrap gap-6 text-sm text-brand-gray-600">
            <Link href="/coverage" className="hover:text-brand-charcoal">Coverage</Link>
            <Link href="/about" className="hover:text-brand-charcoal">About</Link>
            <a href="mailto:banks@zendoworks.com" className="hover:text-brand-charcoal">Contact</a>
          </div>
          */}
                </div>
            </div>
        </footer>
    );
}