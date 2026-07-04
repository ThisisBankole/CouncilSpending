import fs from 'node:fs';
import path from 'node:path';
import Navigation from '@/components/Navigation';
import DocsRenderer from '@/components/docs/DocsRenderer';

export const metadata = {
  title: 'API Docs — Public Listener',
  description: 'REST API for UK council spending data: transactions, councils and awarded contracts.',
};

export default function DocsPage() {
  const dir = path.join(process.cwd(), 'content', 'docs');
  const docs = fs
    .readdirSync(dir)
    .filter((f) => f.endsWith('.md'))
    .sort()
    .map((f) => fs.readFileSync(path.join(dir, f), 'utf-8'));

  return (
    <div className="min-h-screen bg-[#F5F1ED]">
      <Navigation />
      <DocsRenderer docs={docs} />
    </div>
  );
}
