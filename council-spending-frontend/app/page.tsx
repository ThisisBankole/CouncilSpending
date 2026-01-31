import Link from 'next/link';
import { Building2, FileText, BarChart3 } from 'lucide-react';
import Navigation from '@/components/Navigation';
import AnimatedDots from '@/components/AnimatedDots';

const features = [
    {
        title: 'Council Spending',
        description: 'Search spending records from UK local councils. Filter by council, supplier, date, and amount.',
        icon: Building2,
        href: '/council-spending',
        ready: true,
    },
    {
        title: 'Public Contracts',
        description: 'Browse awarded government contracts from Contract Finder. Search by title, supplier, or organization.',
        icon: FileText,
        href: '/public-spending',
        ready: true,
    },
    {
        title: 'Budget Analysis',
        description: 'Quarterly spending summaries, regional comparisons, and trend analysis across councils.',
        icon: BarChart3,
        href: '/analysis',
        ready: false,
    },
];

export default function HomePage() {
    return (
        <>
            <Navigation />
            <div className="min-h-screen bg-background">

                {/* Hero Section */}
                <section className="min-h-[70vh] flex items-start justify-center px-6 pt-24 md:pt-28">

                    <div className="max-w-6xl mx-auto flex flex-col md:flex-row items-center gap-12">
                        {/* Text */}
                        <div className="flex-1 text-center md:text-left">
                            <h1 className="text-4xl md:text-5xl lg:text-6xl font-bold text-brand-charcoal mb-6 leading-tight">
                                the public database for government spending
                            </h1>
                            <p className="text-lg md:text-xl text-brand-gray-600">
                                track how public money is spent
                            </p>
                        </div>

                        {/* Image */}
                        <div className="flex-1">
                            <AnimatedDots />
                        </div>
                    </div>
                </section >

               

                <div className="w-full max-w-4xl mx-auto h-px bg-brand-charcoal/30 my-16" />



                {/* Features Section */}
                < section className="max-w-5xl mx-auto px-6 pb-20" >
                    <div className="grid md:grid-cols-3 gap-8">
                        {features.map((feature) => (
                            <Link
                                key={feature.title}
                                href={feature.href}
                                className="group text-center"
                            >
                                <div className="flex justify-center mb-4">
                                    <feature.icon className="w-10 h-10 text-brand-charcoal" strokeWidth={1.5} />
                                </div>
                                <div className="flex items-center justify-center gap-2 mb-3">
                                    <h3 className="font-semibold text-lg text-brand-charcoal">{feature.title}</h3>
                                    {!feature.ready && (
                                        <span className="text-xs bg-stone-300 text-brand-gray-600 px-2 py-0.5 rounded">Soon</span>
                                    )}
                                </div>
                                <p className="text-sm text-brand-gray-600 leading-relaxed">{feature.description}</p>
                            </Link>
                        ))}
                    </div>
                </section >

                {/* Footer */}
                < footer className="border-t border-brand-gray-300 bg-[#C9BEB2]" >
                    <div className="max-w-5xl mx-auto px-6 py-8">
                        <div className="flex flex-col md:flex-row md:justify-between gap-6">
                            <div>
                                <span className="font-bold text-brand-charcoal">public listener</span>
                            </div>
                            {/* <div className="flex flex-wrap gap-6 text-sm text-brand-gray-600">
                                <Link href="/coverage" className="hover:text-brand-charcoal">Coverage</Link>
                                <Link href="/about" className="hover:text-brand-charcoal">About</Link>
                                <a href="mailto:banks@zendoworks.com" className="hover:text-brand-charcoal">Contact</a>
                            </div> */}
                        </div>
                    </div>
                </footer >
            </div >
        </>
    );
}