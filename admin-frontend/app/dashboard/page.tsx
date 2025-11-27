import { auth } from "@clerk/nextjs/server";
import { redirect } from "next/navigation";
import TriggerScrapeButton from "@/components/TriggerScrapeButton";
import JobStatusViewer from "@/components/JobStatusViewer";
import AdminNav from "@/components/AdminNav";

export default async function DashboardPage() {
  const { userId } = await auth();
  
  if (!userId) {
    redirect("/sign-in");
  }

  return (
    <div className="min-h-screen bg-brand-black">
       <AdminNav />

        <div className="p-8">
        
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
    </div>

    );
}