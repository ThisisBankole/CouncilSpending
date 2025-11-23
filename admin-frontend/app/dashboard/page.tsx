import { auth } from "@clerk/nextjs/server";
import { redirect } from "next/navigation";
import TriggerScrapeButton from "@/components/TriggerScrapeButton";
import JobStatusViewer from "@/components/JobStatusViewer";
import LogoutButton from "@/components/LogoutButton";
import Link from "next/link";

export default async function DashboardPage() {
  const { userId } = await auth();
  
  if (!userId) {
    redirect("/sign-in");
  }

  return (
    <div className="min-h-screen bg-brand-black p-8">

        <div className="bg-brand-gray-900 border-b border-brand-gray-800">
            <div className="max-w-6xl mx-auto px-8 py-4 flex justify-between items-center">
            < div className="flex items-center gap-6">
            <h2 className="text-2xl font-bold text-foreground">Westeros</h2>
                        <nav className="flex gap-4">
              <Link 
                href="/dashboard" 
                className="text-foreground hover:text-brand-blue-400 transition-colors"
              >
                Dashboard
              </Link>
              <Link 
                href="/dashboard/schemas" 
                className="text-brand-gray-400 hover:text-brand-blue-400 transition-colors"
              >
                Schemas
              </Link>
            </nav>
          </div>
            <LogoutButton />
            </div>
        </div>
        
        <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800 p-6">
          <h2 className="text-xl font-semibold mb-4 text-foreground">Manual Scraping</h2>
          <p className="text-brand-gray-400 mb-6">
            Trigger a scraping job for any council. The system will download the latest data and process it automatically.
          </p>
          <TriggerScrapeButton />
        </div>

        <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800 p-6">
          <JobStatusViewer />
        </div>
    </div>

    );
}