import Navigation from '@/components/Navigation';
import Footer from '@/components/Footer';
import FlowingDotsPattern from '@/components/FlowingDotsPattern';

export default function AboutPage() {
    return (
        <>
            <Navigation />
            <div className="min-h-screen bg-background py-12 px-4">
                <div className="max-w-4xl mx-auto">
                    <h1 className="text-4xl font-bold text-brand-charcoal mb-6">
                        About Us - Public Listener
                    </h1>

                    <hr className='border-brand-gray-400 mb-10' />

                    <div className="mb-10">
                        <FlowingDotsPattern />
                    </div>

                     <hr className='border-brand-gray-400 mb-10' />
                    
                    <div className="flex flex-col md:flex-row items-center gap-8">
                        <div className="flex-1">
                            <p className="text-lg text-brand-charcoal leading-relaxed">
                                Public Listener is an open platform that makes UK local and central government spending more transparent. We take raw data from multiple spreadsheets and databases across siloed systems and transform it for you.
                            </p>
                        </div>
                        
                       
                    </div>
                </div>
            </div>
            <Footer />
        </>
    );
}