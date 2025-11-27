import { auth } from "@clerk/nextjs/server";
import { redirect } from "next/navigation";

import SchemaEditor from "@/components/SchemaEditor";

import AdminNav from "@/components/AdminNav";

export default async function SchemasPage() {
  const { userId } = await auth();
  
  if (!userId) {
    redirect("/sign-in");
  }

  return (
    <div className="min-h-screen bg-brand-black">

        <AdminNav />
   
      <div className="max-w-7xl mx-auto p-8">
        <div className="mb-6">
          <h1 className="text-3xl font-bold text-foreground">Schema Management</h1>
          <p className="text-brand-gray-400 mt-2">
            View and edit council data schema mappings
          </p>
        </div>
        
        <SchemaEditor />
      </div>
    </div>
  );
}