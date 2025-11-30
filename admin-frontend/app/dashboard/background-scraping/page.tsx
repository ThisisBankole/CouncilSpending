import { auth } from "@clerk/nextjs/server";
import { redirect } from "next/navigation";
import AdminNav from "@/components/AdminNav";


import BackgroundScrapingDashboard from "@/components/BackgroundScrapingDashboard";

export default async function BackgroundScrapingPage() {
  const { userId } = await auth();
  
  if (!userId) {
    redirect("/sign-in");
  }

  return (
    
    <div className="min-h-screen bg-brand-black">
      
      <AdminNav />
      <div className="max-w-7xl mx-auto p-8">
        <div className="mb-6">
          <h1 className="text-3xl font-bold text-foreground">Background Scraping</h1>
          <p className="text-brand-gray-400 mt-2">
            Monitor and manage automated council data scraping
          </p>
        </div>
        
        <BackgroundScrapingDashboard />
      </div>
    </div>
  );
}