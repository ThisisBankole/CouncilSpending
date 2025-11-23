import { auth } from "@clerk/nextjs/server";
import { redirect } from "next/navigation";
import Link from "next/link";
import SchemaEditor from "@/components/SchemaEditor";
import LogoutButton from "@/components/LogoutButton";

export default async function SchemasPage() {
  const { userId } = await auth();
  
  if (!userId) {
    redirect("/sign-in");
  }

  return (
    <div className="min-h-screen bg-brand-black">


    <div className="bg-brand-gray-900 border-b border-brand-gray-800">
    <div className="max-w-7xl mx-auto px-8 py-4 flex justify-between items-center">
        <div className="flex items-center gap-6">
        <h1 className="text-2xl font-bold text-foreground">Westeros</h1>
        <nav className="flex gap-4">
            <Link 
            href="/dashboard" 
            className="text-brand-gray-400 hover:text-brand-blue-400 transition-colors"
            >
            Dashboard
            </Link>
            <Link 
            href="/dashboard/schemas" 
            className="text-foreground hover:text-brand-blue-400 transition-colors"
            >
            Schemas
            </Link>
        </nav>
        </div>
        <LogoutButton />
    </div>
    </div>    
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